using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MonitoringTools.Core.WebStudio;

namespace MonitoringTools.UI
{
    public static partial class SelfTest
    {
        /// <summary>
        /// The AWS target without an AWS account: a stand-in AWS command line and docker answer each call, so the checks
        /// cover the validation and failure paths a real account cannot be used for here. Each would turn red if anything
        /// were created without a confirmed identity, the registry password reached the log, an internal load balancer
        /// were opened to the internet, or removal touched something in the wrong order or that it did not create.
        /// </summary>
        private static async Task WebAwsChecksAsync()
        {
            var realCli = SiteAws.Cli; var realDocker = SiteAws.DockerCli;
            try
            {
                Check("aws: names fit AWS's limits and only plain profile and region names reach the command line", () =>
                {
                    var p = SiteStore.Blank("a-very-long-project-name-that-goes-on-and-on-and-on");
                    if (SiteAws.BaseName(p).Length > 32 || !SiteAws.BaseName(p).StartsWith("mt-")) return "base name " + SiteAws.BaseName(p);
                    foreach (var ok in new[] { "default", "work-sandbox", "us-east-1", "prod_2" }) if (!SiteAws.SafeName(ok)) return "refused " + ok;
                    foreach (var bad in new[] { "", "a b", "-x", "x;y", "x&y", "$(id)" }) if (SiteAws.SafeName(bad)) return "accepted " + bad;
                    return null;
                });

                Check("aws: the task runs the image by digest on Fargate with no environment or secret, and internal stays internal", () =>
                {
                    var p = SiteStore.Blank("selftest-aws");
                    var td = SiteAws.TaskDefinition(p, "1.dkr.ecr.ca-central-1.amazonaws.com/mt-site-selftest-aws@sha256:abc", "arn:aws:iam::1:role/r", "ca-central-1");
                    foreach (var need in new[] { "\"FARGATE\"", "\"awsvpc\"", "@sha256:abc", "\"containerPort\": 80", "/mt/selftest-aws", "monitoring-tools:site" })
                        if (!td.Contains(need)) return "task definition lacks " + need;
                    if (td.Contains("\"environment\"") || td.Contains("\"secrets\"")) return "the task definition carries environment or secrets";
                    if (SiteAws.LoadBalancerSource("internal", "172.31.0.0/16") != "172.31.0.0/16") return "internal opened beyond the network";
                    if (SiteAws.LoadBalancerSource("internet-facing", "172.31.0.0/16") != "0.0.0.0/0") return "internet-facing";
                    if (SiteAws.LoadBalancerSource("anything else", "172.31.0.0/16") != "172.31.0.0/16") return "an unknown reach was not treated as internal";
                    var wf = SiteAws.Workflow(p, new AwsSettings { Region = "ca-central-1" });
                    if (!wf.Contains("${{ secrets.AWS_ROLE_ARN }}") || !wf.Contains("id-token: write")) return "the workflow does not assume a role";
                    if (wf.ToLowerInvariant().Contains("aws_access_key") || wf.ToLowerInvariant().Contains("secret_access")) return "the workflow uses a stored key";
                    return null;
                });

                var calls = new List<string>();
                var logged = new List<string>();
                string failOn = null; string account = "482155300193";
                SiteAws.Cli = (args, stdin) =>
                {
                    lock (calls) calls.Add(args);
                    if (failOn != null && args.StartsWith(failOn)) return (254, "", "An error occurred (AccessDenied) when calling the operation: not allowed");
                    if (args.StartsWith("sts get-caller-identity")) return (0, "{\"Account\":\"" + account + "\",\"Arn\":\"arn:aws:sts::" + account + ":assumed-role/Admin/me\"}", "");
                    if (args.StartsWith("ecr describe-repositories")) return (254, "", "RepositoryNotFoundException");
                    if (args.StartsWith("ecr create-repository")) return (0, "{\"repository\":{\"repositoryUri\":\"" + account + ".dkr.ecr.ca-central-1.amazonaws.com/mt-site-selftest-aws\"}}", "");
                    if (args.StartsWith("ecr get-login-password")) return (0, "TOP-SECRET-PASSWORD", "");
                    if (args.StartsWith("ecr describe-images")) return (0, "{\"imageDetails\":[{\"imageDigest\":\"sha256:feed\"}]}", "");
                    if (args.StartsWith("ec2 describe-vpcs")) return (0, "{\"Vpcs\":[{\"VpcId\":\"vpc-1\",\"CidrBlock\":\"172.31.0.0/16\"}]}", "");
                    if (args.StartsWith("ec2 describe-subnets")) return (0, "{\"Subnets\":[{\"SubnetId\":\"subnet-a\",\"AvailabilityZone\":\"ca-central-1a\"},{\"SubnetId\":\"subnet-b\",\"AvailabilityZone\":\"ca-central-1b\"}]}", "");
                    if (args.StartsWith("ec2 create-security-group")) return (0, "{\"GroupId\":\"sg-" + (args.Contains("-lb ") ? "lb" : "task") + "\"}", "");
                    return (0, "{}", "");
                };
                SiteAws.DockerCli = (args, stdin, dir) => { lock (calls) calls.Add("docker " + args + (stdin != null ? " <stdin>" : "")); return (0, "", ""); };

                await CheckAsync("aws: nothing is created without a confirmed identity, or when the signed-in account changed", async () =>
                {
                    var p = SiteStore.Blank("selftest-aws");
                    var a = new AwsSettings { Profile = "default", Region = "ca-central-1" };
                    calls.Clear();
                    var r1 = await SiteAws.DeployAsync(p, a, null, (i, s) => { }, l => { }, CancellationToken.None);
                    var r2 = await SiteAws.DeployAsync(p, a, new AwsIdentity { Account = "111111111111", Profile = "default", Region = "ca-central-1" }, (i, s) => { }, l => { }, CancellationToken.None);
                    if (r1.Ok || r2.Ok) return "it claimed success";
                    if (calls.Any(c => c.Contains("create") || c.StartsWith("docker"))) return "it created something: " + calls.First(c => c.Contains("create") || c.StartsWith("docker"));
                    if (a.Resources.Count != 0) return "it recorded resources";
                    return null;
                });

                await CheckAsync("aws: a refused call stops the deploy, names the reason and keeps what was created for removal", async () =>
                {
                    var p = SiteStore.Blank("selftest-aws");
                    var a = new AwsSettings { Profile = "default", Region = "ca-central-1", Scheme = "internal" };
                    calls.Clear(); logged.Clear(); failOn = "elbv2 create-load-balancer";
                    var states = new Dictionary<int, string>();
                    var r = await SiteAws.DeployAsync(p, a, new AwsIdentity { Account = account, Profile = "default", Region = "ca-central-1" }, (i, s) => { lock (states) states[i] = s; }, l => { lock (logged) logged.Add(l); }, CancellationToken.None);
                    failOn = null;
                    if (r.Ok) return "it claimed success";
                    if (!r.Note.Contains("AccessDenied")) return "the reason is not named: " + r.Note;
                    if (!states.TryGetValue(2, out var st) || st != "failed") return "the load balancer stage is not marked failed";
                    var kinds = a.Resources.Select(x => x.Kind).ToList();
                    foreach (var need in new[] { "registry", "security group (load balancer)", "security group (tasks)" }) if (!kinds.Contains(need)) return "not recorded for removal: " + need;
                    if (kinds.Contains("load balancer")) return "a load balancer that was refused was recorded";
                    if (logged.Any(l => l.Contains("TOP-SECRET-PASSWORD"))) return "the registry password reached the log";
                    if (!calls.Any(c => c.StartsWith("docker login") && c.EndsWith("<stdin>"))) return "the registry password did not go to docker on its standard input";
                    var lbRule = calls.FirstOrDefault(c => c.StartsWith("ec2 authorize-security-group-ingress --group-id sg-lb"));
                    if (lbRule == null || !lbRule.Contains("--cidr 172.31.0.0/16") || lbRule.Contains("0.0.0.0/0")) return "an internal load balancer was opened beyond its network: " + lbRule;
                    var taskRule = calls.FirstOrDefault(c => c.StartsWith("ec2 authorize-security-group-ingress --group-id sg-task"));
                    if (taskRule == null || !taskRule.Contains("--source-group sg-lb") || taskRule.Contains("--cidr")) return "the tasks accept traffic from more than the load balancer: " + taskRule;
                    if (!calls.Any(c => c.StartsWith("ecr create-repository") && c.Contains("IMMUTABLE"))) return "the registry is not immutable";
                    return null;
                });

                await CheckAsync("aws: removal deletes only what it recorded, in dependency order, and keeps the registry unless asked", async () =>
                {
                    var a = new AwsSettings { Profile = "default", Region = "ca-central-1" };
                    foreach (var (k, n, id) in new[] { ("registry", "mt-site-x", "uri"), ("security group (load balancer)", "mt-x-lb", "sg-lb"), ("security group (tasks)", "mt-x-task", "sg-task"), ("load balancer", "mt-x", "arn:lb"), ("target group", "mt-x", "arn:tg"), ("listener", "mt-x:80", "arn:lis"), ("log group", "/mt/x", "/mt/x"), ("Fargate service", "mt-sites/x", "arn:svc") })
                        a.Resources.Add(new AwsResource { Kind = k, Name = n, Id = id });
                    calls.Clear();
                    var (removed, left) = await SiteAws.RemoveAsync(a, includeRegistry: false, l => { }, CancellationToken.None);
                    if (left.Count != 0) return "left: " + string.Join("; ", left);
                    if (a.Resources.Count != 1 || a.Resources[0].Kind != "registry") return "the registry was not kept, or something else was left";
                    int I(string start) => calls.FindIndex(c => c.StartsWith(start));
                    var order = new[] { I("ecs delete-service"), I("elbv2 delete-listener"), I("elbv2 delete-load-balancer"), I("elbv2 delete-target-group"), I("ec2 delete-security-group --group-id sg-task"), I("ec2 delete-security-group --group-id sg-lb") };
                    if (order.Any(x => x < 0)) return "a removal call is missing";
                    for (int i = 1; i < order.Length; i++) if (order[i] < order[i - 1]) return "removed out of order: " + string.Join(" | ", calls);
                    if (calls.Any(c => c.Contains("ecr delete-repository"))) return "the registry was removed without being asked";
                    if (calls.Any(c => c.StartsWith("ecs delete-cluster") || c.StartsWith("iam "))) return "removed a cluster or role it did not record";
                    return null;
                });

                Check("aws image: the temporary storage and the import role are named before they exist, and the role reads only that storage", () =>
                {
                    var p = SiteStore.Blank("a-very-long-project-name-that-goes-on-and-on-and-on-and-on");
                    var b = SiteAws.ImportBucket(p, "482155300193");
                    if (b.Length > 63 || b != b.ToLowerInvariant() || !b.StartsWith("mt-import-")) return "storage name " + b;
                    if (SiteAws.ImportRole(p).Length > 64 || SiteAws.ImportRole(p) == "vmimport") return "role name " + SiteAws.ImportRole(p);
                    var pol = SiteAws.ImportRolePolicy("mt-import-x-1");
                    if (!pol.Contains("arn:aws:s3:::mt-import-x-1/*") || pol.Contains("arn:aws:s3:::*")) return "the import role reaches beyond its storage";
                    return null;
                });

                await CheckAsync("aws image: nothing is created without a boot-tested image, and the instance opens only the site's port, inside the network", async () =>
                {
                    var p = SiteStore.Blank("selftest-awsimg");
                    var a = new AwsSettings { Profile = "default", Region = "ca-central-1", Scheme = "internal" };
                    var id = new AwsIdentity { Account = account, Profile = "default", Region = "ca-central-1" };
                    var root = System.IO.Path.Combine(SiteStore.FolderOf(p), "appliance");
                    if (System.IO.Directory.Exists(root)) System.IO.Directory.Delete(root, true);
                    calls.Clear();
                    var none = await SiteAws.DeployImageAsync(p, a, id, (i, st) => { }, l => { }, CancellationToken.None);
                    if (none.Ok || calls.Any(c => c.Contains("create") || c.StartsWith("s3"))) return "it went ahead without an appliance image";
                    var outDir = System.IO.Path.Combine(root, "v1", "out");
                    System.IO.Directory.CreateDirectory(outDir);
                    System.IO.File.WriteAllText(System.IO.Path.Combine(outDir, "selftest-awsimg-1.img"), "x");
                    System.IO.File.WriteAllText(System.IO.Path.Combine(outDir, "SHA256SUMS"), new string('c', 64) + "  selftest-awsimg-1.img\n");
                    var savedPoll = SiteAws.ImportPoll; var savedSettle = SiteAws.RoleSettle;
                    SiteAws.ImportPoll = SiteAws.RoleSettle = TimeSpan.FromMilliseconds(10);
                    var realish = SiteAws.Cli;
                    SiteAws.Cli = (args, stdin) =>
                    {
                        if (args.StartsWith("ec2 import-snapshot")) { lock (calls) calls.Add(args); return (0, "{\"ImportTaskId\":\"import-snap-1\"}", ""); }
                        if (args.StartsWith("ec2 describe-import-snapshot-tasks")) { lock (calls) calls.Add(args); return (0, "{\"ImportSnapshotTasks\":[{\"SnapshotTaskDetail\":{\"Status\":\"completed\",\"SnapshotId\":\"snap-1\"}}]}", ""); }
                        if (args.StartsWith("ec2 register-image")) { lock (calls) calls.Add(args); return (0, "{\"ImageId\":\"ami-1\"}", ""); }
                        if (args.StartsWith("iam create-role")) { lock (calls) calls.Add(args); return (0, "{\"Role\":{\"Arn\":\"arn:aws:iam::1:role/r\"}}", ""); }
                        return realish(args, stdin);
                    };
                    calls.Clear(); failOn = "ec2 run-instances";
                    var r = await SiteAws.DeployImageAsync(p, a, id, (i, st) => { }, l => { }, CancellationToken.None);
                    failOn = null; SiteAws.Cli = realish; SiteAws.ImportPoll = savedPoll; SiteAws.RoleSettle = savedSettle;
                    if (r.Ok) return "it claimed success";
                    if (!calls.Any(c => c.StartsWith("s3api put-public-access-block") && c.Contains("BlockPublicAcls=true"))) return "the temporary storage was not made private";
                    if (calls.Any(c => c.Contains("--role-name vmimport ") || c.EndsWith("--role-name vmimport"))) return "it touched the account's own vmimport role";
                    if (!calls.Any(c => c.StartsWith("ec2 import-snapshot --role-name mt-vmimport-selftest-awsimg"))) return "the import does not use this app's own role";
                    var rule = calls.FirstOrDefault(c => c.StartsWith("ec2 authorize-security-group-ingress"));
                    if (rule == null || !rule.Contains("--port " + p.Port + " ") || !rule.Contains("--cidr 172.31.0.0/16")) return "the instance's security group opens more than the site's port inside the network: " + rule;
                    if (calls.Count(c => c.StartsWith("ec2 authorize-security-group-ingress")) != 1) return "more than one port was opened";
                    var kinds = a.Resources.Select(x => x.Kind).ToList();
                    foreach (var need in new[] { "import storage", "image import role", "snapshot", "machine image", "security group (instance)" }) if (!kinds.Contains(need)) return "not recorded for removal: " + need;
                    if (kinds.Contains("instance")) return "an instance that was refused was recorded";
                    return null;
                });
            }
            finally { SiteAws.Cli = realCli; SiteAws.DockerCli = realDocker; }
        }
    }
}
