using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace MonitoringTools.Core.WebStudio
{
    /// <summary>
    /// The AWS appliance image target: the boot-tested appliance image is uploaded to temporary storage the account owns
    /// (named before it is created), imported as a machine image through AWS's image import, and an instance is launched
    /// from it with a security group that opens only the site's port. The link is shown only after it answers; the
    /// temporary storage is listed under Manage and removed only when the person confirms.
    /// </summary>
    public static partial class SiteAws
    {
        public static readonly string[] ImageStageNames = { "Upload the appliance image to temporary storage", "Import it as a machine image", "Create the security group (the site's port only)", "Launch the instance", "Wait for boot and health", "The link answered" };
        public const string InstanceType = "t3.small";
        /// <summary>How long to wait between import checks and for a new role to be usable. Shortened by the self-test.</summary>
        internal static TimeSpan ImportPoll = TimeSpan.FromSeconds(15), RoleSettle = TimeSpan.FromSeconds(10);

        /// <summary>The newest boot-tested raw appliance image of the project, or null when none was built yet.</summary>
        public static string LatestApplianceImage(SiteProject p)
        {
            var root = Path.Combine(SiteStore.FolderOf(p), "appliance");
            if (!Directory.Exists(root)) return null;
            return Directory.EnumerateDirectories(root, "v*")
                .Select(d => (Dir: d, V: int.TryParse(Path.GetFileName(d).Substring(1), out var v) ? v : -1))
                .OrderByDescending(x => x.V)
                .Select(x => SiteAppliance.ReadSums(Path.Combine(x.Dir, "out")).FirstOrDefault(f => f.Path.EndsWith(".img", StringComparison.OrdinalIgnoreCase))?.Path)
                .FirstOrDefault(f => f != null);
        }

        /// <summary>The temporary storage's name, said before it is created: lower case, at most 63 characters.</summary>
        public static string ImportBucket(SiteProject p, string account)
        {
            var n = "mt-import-" + SiteGenerator.Slug(p.Name) + "-" + account;
            return n.Length > 63 ? n.Substring(0, 63).TrimEnd('-') : n;
        }

        /// <summary>The role AWS's image import uses to read the temporary storage, limited to that storage.</summary>
        public static string ImportRolePolicy(string bucket) =>
            "{\"Version\":\"2012-10-17\",\"Statement\":[" +
            "{\"Effect\":\"Allow\",\"Action\":[\"s3:GetBucketLocation\",\"s3:GetObject\",\"s3:ListBucket\"],\"Resource\":[\"arn:aws:s3:::" + bucket + "\",\"arn:aws:s3:::" + bucket + "/*\"]}," +
            "{\"Effect\":\"Allow\",\"Action\":[\"ec2:ModifySnapshotAttribute\",\"ec2:CopySnapshot\",\"ec2:RegisterImage\",\"ec2:Describe*\"],\"Resource\":\"*\"}]}";

        /// <summary>
        /// Deploys the appliance image to an EC2 instance. Needs a confirmed identity and a boot-tested appliance image:
        /// without either, nothing is created.
        /// </summary>
        public static async Task<SiteDeployment> DeployImageAsync(SiteProject p, AwsSettings a, AwsIdentity confirmed, Action<int, string> stage, Action<string> log, CancellationToken ct)
        {
            var started = DateTime.Now;
            var rec = new SiteDeployment { Version = p.Version, Target = SiteDeploy.AwsImage, At = started };
            int at = 0;
            if (confirmed == null || confirmed.Profile != a.Profile || confirmed.Region != a.Region || string.IsNullOrEmpty(confirmed.Account))
                return Fail(rec, started, "Confirm the signed-in account first. Nothing was created.");
            var img = LatestApplianceImage(p);
            if (img == null) return Fail(rec, started, "Build the appliance image first (Deploy, Appliance image, with the raw format). Nothing was created.");
            var (who, err) = Identity(a.Profile, a.Region);
            if (who == null || who.Account != confirmed.Account) return Fail(rec, started, (err ?? "The signed-in account changed since it was confirmed.") + " Nothing was created.");
            a.Account = who.Account;
            if (a.Scheme != "internet-facing") a.Scheme = "internal";
            var tmp = Path.Combine(Path.GetTempPath(), "mt-aws-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tmp);
            var s = new Step(a, log, tmp);
            var slug = SiteGenerator.Slug(p.Name);
            var name = BaseName(p);
            var tagSpec = "Tags=[{Key=" + TagKey + ",Value=" + slug + "}]";
            var bucket = ImportBucket(p, a.Account);
            var key = Path.GetFileName(img);
            try
            {
                return await Task.Run(async () =>
                {
                    // 0. temporary storage, private, then the upload
                    stage(at = 0, "running");
                    if (s.Has("import storage") == null)
                    {
                        s.Call("s3api create-bucket --bucket " + bucket + (a.Region == "us-east-1" ? "" : " --create-bucket-configuration LocationConstraint=" + a.Region));
                        s.Record("import storage", bucket, "s3://" + bucket);
                        s.Call("s3api put-public-access-block --bucket " + bucket + " --public-access-block-configuration BlockPublicAcls=true,IgnorePublicAcls=true,BlockPublicPolicy=true,RestrictPublicBuckets=true");
                        s.Call("s3api put-bucket-tagging --bucket " + bucket + " --tagging \"TagSet=[{Key=" + TagKey + ",Value=" + slug + "}]\"");
                    }
                    log("upload  " + key + " (" + new FileInfo(img).Length / (1024 * 1024) + " MB) to s3://" + bucket);
                    s.Call("s3 cp \"" + img + "\" s3://" + bucket + "/" + key + " --only-show-errors");
                    stage(at, "done");

                    // 1. import as a snapshot, then register the machine image
                    stage(at = 1, "running");
                    // the import reads the storage through a role of this app's own, so no existing role is changed
                    var role = ImportRole(p);
                    if (s.Has("image import role") == null)
                    {
                        var trust = s.File("vmie-trust.json", "{\"Version\":\"2012-10-17\",\"Statement\":[{\"Effect\":\"Allow\",\"Principal\":{\"Service\":\"vmie.amazonaws.com\"},\"Action\":\"sts:AssumeRole\",\"Condition\":{\"StringEquals\":{\"sts:Externalid\":\"vmimport\"}}}]}");
                        var roleArn = (string)s.Call("iam create-role --role-name " + role + " --assume-role-policy-document " + trust + " --tags Key=" + TagKey + ",Value=" + slug)["Role"]["Arn"];
                        s.Record("image import role", role, roleArn);
                        s.Call("iam put-role-policy --role-name " + role + " --policy-name import --policy-document " + s.File("vmie-policy.json", ImportRolePolicy(bucket)));
                        await Task.Delay(RoleSettle, ct);   // a new role takes a few seconds to be usable
                    }
                    var task = (string)s.Call("ec2 import-snapshot --role-name " + role + " --description \"" + name + " version " + p.Version + "\" --disk-container " +
                        s.File("disk.json", "{\"Description\":\"" + name + "\",\"Format\":\"RAW\",\"UserBucket\":{\"S3Bucket\":\"" + bucket + "\",\"S3Key\":\"" + key + "\"}}") +
                        " --tag-specifications \"ResourceType=import-snapshot-task," + tagSpec + "\"")["ImportTaskId"];
                    string snap = null;
                    var until = DateTime.Now.AddMinutes(60);
                    while (snap == null)
                    {
                        if (DateTime.Now > until) throw new AwsStepException("The image import did not finish within an hour.");
                        await Task.Delay(ImportPoll, ct);
                        var d = (s.Call("ec2 describe-import-snapshot-tasks --import-task-ids " + task)["ImportSnapshotTasks"] as JsonArray)?.FirstOrDefault()?["SnapshotTaskDetail"];
                        var status = (string)d?["Status"] ?? "";
                        log("import  " + status + " " + (string)d?["Progress"] + " " + (string)d?["StatusMessage"]);
                        if (status == "deleted" || status == "deleting") throw new AwsStepException("The image import stopped: " + (string)d?["StatusMessage"]);
                        if (status == "completed") snap = (string)d["SnapshotId"];
                    }
                    s.Record("snapshot", name + "-" + p.Version, snap);
                    s.Call("ec2 create-tags --resources " + snap + " --tags Key=" + TagKey + ",Value=" + slug, allowFail: true);
                    var ami = (string)s.Call("ec2 register-image --name " + name + "-" + p.Version + " --architecture x86_64 --virtualization-type hvm --ena-support --boot-mode uefi-preferred --root-device-name /dev/xvda " +
                        "--block-device-mappings \"DeviceName=/dev/xvda,Ebs={SnapshotId=" + snap + ",VolumeType=gp3,DeleteOnTermination=true}\" --tag-specifications \"ResourceType=image," + tagSpec + "\"")["ImageId"];
                    s.Record("machine image", name + "-" + p.Version, ami);
                    stage(at, "done");

                    // 2. the security group: only the site's port
                    stage(at = 2, "running");
                    var vpc = (s.Call("ec2 describe-vpcs --filters Name=isDefault,Values=true")["Vpcs"] as JsonArray)?.FirstOrDefault();
                    if (vpc == null) throw new AwsStepException("This region has no default network. Create one in the VPC console (Actions, Create default VPC), then try again.");
                    var vpcId = (string)vpc["VpcId"]; var cidr = (string)vpc["CidrBlock"];
                    var subnet = (string)(s.Call("ec2 describe-subnets --filters Name=vpc-id,Values=" + vpcId + " Name=default-for-az,Values=true")["Subnets"] as JsonArray)?.FirstOrDefault()?["SubnetId"];
                    if (subnet == null) throw new AwsStepException("The default network has no subnet.");
                    var sg = s.Has("security group (instance)")?.Id;
                    if (sg == null)
                    {
                        sg = (string)s.Call("ec2 create-security-group --group-name " + name + "-instance --description \"Appliance " + slug + ", the site's port only\" --vpc-id " + vpcId + " --tag-specifications \"ResourceType=security-group," + tagSpec + "\"")["GroupId"];
                        s.Record("security group (instance)", name + "-instance", sg);
                    }
                    s.Call("ec2 authorize-security-group-ingress --group-id " + sg + " --protocol tcp --port " + p.Port + " --cidr " + LoadBalancerSource(a.Scheme, cidr), allowFail: true);
                    stage(at, "done");

                    // 3. the instance
                    stage(at = 3, "running");
                    var old = s.Has("instance");
                    if (old != null) { s.Call("ec2 terminate-instances --instance-ids " + old.Id, allowFail: true); a.Resources.Remove(old); }
                    var inst = (s.Call("ec2 run-instances --image-id " + ami + " --instance-type " + InstanceType + " --count 1 --subnet-id " + subnet + " --security-group-ids " + sg +
                        (a.Scheme == "internet-facing" ? " --associate-public-ip-address" : " --no-associate-public-ip-address") +
                        " --metadata-options HttpTokens=required --tag-specifications \"ResourceType=instance," + tagSpec + "\"")["Instances"] as JsonArray)?.FirstOrDefault();
                    var id = (string)inst?["InstanceId"];
                    if (id == null) throw new AwsStepException("The instance did not start.");
                    s.Record("instance", name + "-" + p.Version, id);
                    stage(at, "done");

                    // 4. running, an address, bounded
                    stage(at = 4, "running");
                    s.Call("ec2 wait instance-running --instance-ids " + id);
                    var desc = (s.Call("ec2 describe-instances --instance-ids " + id)["Reservations"] as JsonArray)?.FirstOrDefault()?["Instances"]?[0];
                    var ip = a.Scheme == "internet-facing" ? (string)desc?["PublicIpAddress"] : (string)desc?["PrivateIpAddress"];
                    if (string.IsNullOrEmpty(ip)) throw new AwsStepException("The instance has no address yet.");
                    var url = "http://" + ip + ":" + p.Port + "/";
                    a.InstanceUrl = url;
                    log("address " + url);
                    stage(at, "done");

                    // 5. the link, from this computer, bounded at ten minutes for the first boot to load its images
                    stage(at = 5, "running");
                    using (var http = new HttpClient { Timeout = TimeSpan.FromSeconds(5) })
                    {
                        var end = DateTime.Now.AddMinutes(10);
                        while (DateTime.Now < end)
                        {
                            ct.ThrowIfCancellationRequested();
                            try
                            {
                                var r = await http.GetAsync(url + "health", ct);
                                log("health  GET " + url + "health  " + (int)r.StatusCode);
                                if (r.IsSuccessStatusCode)
                                {
                                    stage(at, "done");
                                    rec.Ok = true; rec.Url = url; rec.Seconds = (DateTime.Now - started).TotalSeconds;
                                    rec.Note = "booted from the imported image and answered";
                                    return rec;
                                }
                            }
                            catch (Exception ex) when (!ct.IsCancellationRequested) { log("health  waiting: " + ex.Message); }
                            await Task.Delay(10000, ct);
                        }
                    }
                    stage(at, "failed");
                    return Fail(rec, started, a.Scheme == "internal"
                        ? "The instance is running at " + url + ", which is reachable only inside its network. Connect through a VPN or Tailscale and check the link again."
                        : url + " did not answer within 10 minutes. The instance's console output in the EC2 console says why.");
                }, ct);
            }
            catch (OperationCanceledException) { stage(at, "failed"); return Fail(rec, started, "Cancelled. What was created so far is listed under Manage and can be removed."); }
            catch (AwsStepException ex) { stage(at, "failed"); return Fail(rec, started, ex.Message + " What was created so far is listed under Manage and can be removed."); }
            catch (Exception ex) { stage(at, "failed"); return Fail(rec, started, ex.Message); }
            finally { try { Directory.Delete(tmp, true); } catch { } }
        }

        /// <summary>This app's own role for AWS's image import, one per project, at most 64 characters.</summary>
        public static string ImportRole(SiteProject p)
        {
            var n = "mt-vmimport-" + SiteGenerator.Slug(p.Name);
            return n.Length > 64 ? n.Substring(0, 64).TrimEnd('-') : n;
        }
    }
}
