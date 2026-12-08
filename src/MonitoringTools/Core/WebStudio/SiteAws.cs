using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace MonitoringTools.Core.WebStudio
{
    /// <summary>What the AWS target keeps with the project: the profile, region, reach and every resource it created.</summary>
    public sealed class AwsSettings
    {
        public string Profile { get; set; } = "";
        public string Region { get; set; } = "";
        public string Account { get; set; } = "";
        /// <summary>"internal" (the default) or "internet-facing", which has to be chosen on purpose.</summary>
        public string Scheme { get; set; } = "internal";
        public List<AwsResource> Resources { get; set; } = new List<AwsResource>();
        public string Url { get; set; } = "";
        /// <summary>The appliance instance's address once it answered or was launched.</summary>
        public string InstanceUrl { get; set; } = "";
    }

    /// <summary>One resource the studio created and tagged, so it can be updated or removed later and nothing else is touched.</summary>
    public sealed class AwsResource
    {
        public string Kind { get; set; } = "";
        public string Name { get; set; } = "";
        public string Id { get; set; } = "";
    }

    public sealed class AwsProfile
    {
        public string Name, Region;
        public bool Sso;
    }

    public sealed class AwsIdentity
    {
        public string Account, Arn, Region, Profile;
    }

    /// <summary>
    /// The AWS container target: sign-in through the AWS command line's own browser page, a real identity check, then the
    /// site's image pushed to the container registry (immutable, by digest) and run on Fargate behind an Application Load
    /// Balancer whose tasks accept traffic only from it. Internal is the default. Every resource is tagged and recorded; the
    /// link is shown only after a real request to it answered. No key, password or token is typed here, logged or saved:
    /// the AWS command line keeps its own sign-in, and the registry password goes straight from it to docker.
    /// </summary>
    public static partial class SiteAws
    {
        public const string TagKey = "monitoring-tools:site";
        public const string Cluster = "mt-sites";
        public static readonly string[] StageNames = { "Push the image to the container registry", "Create the security groups", "Create the load balancer and target group", "Create the Fargate service", "Wait for healthy targets", "The link answered" };

        /// <summary>Runs the AWS command line: (arguments, stdin or null) → (exit code, stdout, stderr). Replaceable for the self-test.</summary>
        internal static Func<string, string, (int Code, string Out, string Err)> Cli = RunCli;
        /// <summary>Runs docker the same way. Replaceable for the self-test.</summary>
        internal static Func<string, string, string, (int Code, string Out, string Err)> DockerCli = RunDocker;

        public static string AwsExe()
        {
            var pf = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
            var installed = Path.Combine(pf, "Amazon", "AWSCLIV2", "aws.exe");
            return File.Exists(installed) ? installed : "aws";
        }

        private static (int, string, string) RunCli(string args, string stdin) => Run(AwsExe(), args, stdin, null);
        private static (int, string, string) RunDocker(string args, string stdin, string dir) => Run("docker", args, stdin, dir);

        private static (int, string, string) Run(string exe, string args, string stdin, string dir)
        {
            try
            {
                var psi = new ProcessStartInfo(exe, args) { UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardError = true, RedirectStandardInput = stdin != null, StandardOutputEncoding = Encoding.UTF8, StandardErrorEncoding = Encoding.UTF8 };
                if (dir != null) psi.WorkingDirectory = dir;
                psi.Environment["AWS_PAGER"] = "";
                using var p = Process.Start(psi);
                if (stdin != null) { p.StandardInput.Write(stdin); p.StandardInput.Close(); }
                var o = p.StandardOutput.ReadToEndAsync(); var e = p.StandardError.ReadToEndAsync();
                if (!p.WaitForExit(15 * 60 * 1000)) { try { p.Kill(true); } catch { } return (-1, "", "timed out"); }
                return (p.ExitCode, o.Result, e.Result);
            }
            catch (Exception ex) { return (-1, "", ex.Message); }
        }

        private static string Last(string s) => (s ?? "").Split('\n').Select(l => l.Trim()).LastOrDefault(l => l.Length > 0) ?? "";

        // -------------------------------------------------------------- the command line and sign-in

        /// <summary>"aws-cli/2.27.41" or null when the AWS command line is not installed.</summary>
        public static string Version()
        {
            var r = Cli("--version", null);
            var m = Regex.Match(r.Out + " " + r.Err, @"aws-cli/(\d+\.\d+\.\d+)");
            return r.Code == 0 && m.Success ? m.Groups[1].Value : null;
        }

        public static List<AwsProfile> Profiles()
        {
            var list = new List<AwsProfile>();
            var r = Cli("configure list-profiles", null);
            if (r.Code != 0) return list;
            foreach (var name in r.Out.Split('\n').Select(l => l.Trim()).Where(l => l.Length > 0 && SafeName(l)))
            {
                var region = Cli("configure get region --profile " + name, null).Out.Trim();
                var sso = Cli("configure get sso_start_url --profile " + name, null).Out.Trim().Length > 0 || Cli("configure get sso_session --profile " + name, null).Out.Trim().Length > 0;
                list.Add(new AwsProfile { Name = name, Region = region, Sso = sso });
            }
            return list;
        }

        /// <summary>Profile and region names that need no quoting on the command line.</summary>
        public static bool SafeName(string s) => !string.IsNullOrEmpty(s) && Regex.IsMatch(s, @"^[A-Za-z0-9][A-Za-z0-9._-]{0,63}$");

        private static string P(AwsSettings a) => " --profile " + a.Profile + " --region " + a.Region + " --output json";

        /// <summary>
        /// Starts the AWS command line's own browser sign-in for a single sign-on profile and reports the code it shows, if
        /// any, so the person can match it on AWS's page. Returns when the sign-in finished or failed.
        /// </summary>
        public static Task<(bool Ok, string Message)> SignInAsync(string profile, Action<string> code, CancellationToken ct) => Task.Run(() =>
        {
            if (!SafeName(profile)) return (false, "Choose a profile.");
            var psi = new ProcessStartInfo(AwsExe(), "sso login --profile " + profile) { UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardError = true };
            psi.Environment["AWS_PAGER"] = "";
            try
            {
                using var p = Process.Start(psi);
                using var reg = ct.Register(() => { try { p.Kill(true); } catch { } });
                var err = p.StandardError.ReadToEndAsync();
                string line;
                while ((line = p.StandardOutput.ReadLine()) != null)
                {
                    var m = Regex.Match(line, @"\b([A-Z0-9]{4}-[A-Z0-9]{4})\b");
                    if (m.Success) code(m.Groups[1].Value);
                }
                p.WaitForExit();
                if (ct.IsCancellationRequested) return (false, "Cancelled.");
                return p.ExitCode == 0 ? (true, "Signed in.") : (false, Last(err.Result));
            }
            catch (Exception ex) { return (false, "The AWS command line could not start: " + ex.Message); }
        });

        public static void SignOut(string profile) { if (SafeName(profile)) Cli("sso logout --profile " + profile, null); }

        /// <summary>A real identity call: who is signed in, in which account, for the chosen region.</summary>
        public static (AwsIdentity Who, string Error) Identity(string profile, string region)
        {
            if (!SafeName(profile) || !SafeName(region)) return (null, "Choose a profile and a region.");
            var r = Cli("sts get-caller-identity --profile " + profile + " --region " + region + " --output json", null);
            if (r.Code != 0) return (null, "Not signed in: " + Last(r.Err));
            try
            {
                var j = JsonNode.Parse(r.Out);
                return (new AwsIdentity { Account = (string)j["Account"], Arn = (string)j["Arn"], Region = region, Profile = profile }, null);
            }
            catch (Exception ex) { return (null, "The identity answer could not be read: " + ex.Message); }
        }

        // -------------------------------------------------------------- names and documents

        /// <summary>The name of every resource: mt- and the project's name, at most 32 characters (the load balancer's limit).</summary>
        public static string BaseName(SiteProject p)
        {
            var n = "mt-" + SiteGenerator.Slug(p.Name);
            return n.Length > 32 ? n.Substring(0, 32).TrimEnd('-') : n;
        }

        public static string RepoName(SiteProject p) => "mt-site-" + SiteGenerator.Slug(p.Name);

        /// <summary>The task definition: the image by digest, Fargate, port 80, logs to the project's own group. No environment or secret.</summary>
        public static string TaskDefinition(SiteProject p, string imageByDigest, string executionRoleArn, string region)
        {
            var doc = new JsonObject
            {
                ["family"] = BaseName(p),
                ["networkMode"] = "awsvpc",
                ["requiresCompatibilities"] = new JsonArray("FARGATE"),
                ["cpu"] = "256",
                ["memory"] = "512",
                ["executionRoleArn"] = executionRoleArn,
                ["containerDefinitions"] = new JsonArray(new JsonObject
                {
                    ["name"] = "site",
                    ["image"] = imageByDigest,
                    ["essential"] = true,
                    ["portMappings"] = new JsonArray(new JsonObject { ["containerPort"] = 80, ["protocol"] = "tcp" }),
                    ["logConfiguration"] = new JsonObject
                    {
                        ["logDriver"] = "awslogs",
                        ["options"] = new JsonObject { ["awslogs-group"] = "/mt/" + SiteGenerator.Slug(p.Name), ["awslogs-region"] = region, ["awslogs-stream-prefix"] = "site" },
                    },
                }),
                ["tags"] = new JsonArray(new JsonObject { ["key"] = TagKey, ["value"] = SiteGenerator.Slug(p.Name) }),
            };
            return doc.ToJsonString(new JsonSerializerOptions { WriteIndented = true });
        }

        /// <summary>Who may reach the load balancer: the whole internet only when chosen, otherwise the network's own range.</summary>
        public static string LoadBalancerSource(string scheme, string vpcCidr) => scheme == "internet-facing" ? "0.0.0.0/0" : vpcCidr;

        /// <summary>
        /// The build workflow that updates the running service on every commit. It uses a role the repository is allowed to
        /// assume (its ARN in the AWS_ROLE_ARN secret), so no key is stored anywhere.
        /// </summary>
        public static string Workflow(SiteProject p, AwsSettings a) =>
            "name: Deploy to AWS\n\non:\n  push:\n    branches: [main]\n  workflow_dispatch:\n\npermissions:\n  id-token: write\n  contents: read\n\n" +
            "jobs:\n  deploy:\n    runs-on: ubuntu-latest\n    steps:\n      - uses: actions/checkout@v4\n" +
            "      - uses: aws-actions/configure-aws-credentials@v4\n        with:\n          role-to-assume: ${{ secrets.AWS_ROLE_ARN }}\n          aws-region: " + a.Region + "\n" +
            "      - id: ecr\n        uses: aws-actions/amazon-ecr-login@v2\n" +
            "      - name: Build and push the image\n        run: |\n          image=${{ steps.ecr.outputs.registry }}/" + RepoName(p) + ":${{ github.sha }}\n          docker build -t $image .\n          docker push $image\n          echo \"IMAGE=$image\" >> $GITHUB_ENV\n" +
            "      - name: Update the service\n        run: |\n          aws ecs describe-task-definition --task-definition " + BaseName(p) + " --query taskDefinition > td.json\n" +
            "          jq --arg img \"$IMAGE\" '.containerDefinitions[0].image=$img | {family,networkMode,requiresCompatibilities,cpu,memory,executionRoleArn,containerDefinitions}' td.json > new.json\n" +
            "          arn=$(aws ecs register-task-definition --cli-input-json file://new.json --query taskDefinition.taskDefinitionArn --output text)\n" +
            "          aws ecs update-service --cluster " + Cluster + " --service " + SiteGenerator.Slug(p.Name) + " --task-definition $arn\n" +
            "          aws ecs wait services-stable --cluster " + Cluster + " --services " + SiteGenerator.Slug(p.Name) + "\n";

        // -------------------------------------------------------------- deploy

        private sealed class Step
        {
            public readonly AwsSettings A; public readonly Action<string> Log; public readonly string Tmp;
            public Step(AwsSettings a, Action<string> log, string tmp) { A = a; Log = log; Tmp = tmp; }

            /// <summary>Runs one AWS call; the arguments are logged, the answer is not (it can name account details).</summary>
            public JsonNode Call(string args, bool allowFail = false)
            {
                Log("aws     " + args);
                var r = Cli(args + P(A), null);
                if (r.Code != 0)
                {
                    if (allowFail) return null;
                    throw new AwsStepException(Last(r.Err).Length > 0 ? Last(r.Err) : "exit " + r.Code);
                }
                try { return string.IsNullOrWhiteSpace(r.Out) ? new JsonObject() : JsonNode.Parse(r.Out); } catch { return new JsonObject(); }
            }

            public string File(string name, string text)
            {
                var path = Path.Combine(Tmp, name);
                System.IO.File.WriteAllText(path, text, new UTF8Encoding(false));
                return "file://" + path.Replace('\\', '/');
            }

            public void Record(string kind, string name, string id)
            {
                A.Resources.RemoveAll(r => r.Kind == kind && r.Name == name);
                A.Resources.Add(new AwsResource { Kind = kind, Name = name, Id = id });
            }

            public AwsResource Has(string kind) => A.Resources.FirstOrDefault(r => r.Kind == kind);
        }

        public sealed class AwsStepException : Exception { public AwsStepException(string m) : base(m) { } }

        /// <summary>
        /// Deploys the project to Fargate behind an Application Load Balancer. Needs a confirmed identity: without one
        /// nothing is created. Resources already recorded for the project are reused and updated, never duplicated.
        /// </summary>
        public static async Task<SiteDeployment> DeployAsync(SiteProject p, AwsSettings a, AwsIdentity confirmed, Action<int, string> stage, Action<string> log, CancellationToken ct)
        {
            var started = DateTime.Now;
            var rec = new SiteDeployment { Version = p.Version, Target = SiteDeploy.Aws, At = started };
            int at = 0;
            if (confirmed == null || confirmed.Profile != a.Profile || confirmed.Region != a.Region || string.IsNullOrEmpty(confirmed.Account))
                return Fail(rec, started, "Confirm the signed-in account first. Nothing was created.");
            var (who, err) = Identity(a.Profile, a.Region);
            if (who == null || who.Account != confirmed.Account) return Fail(rec, started, (err ?? "The signed-in account changed since it was confirmed.") + " Nothing was created.");
            a.Account = who.Account;
            if (a.Scheme != "internet-facing") a.Scheme = "internal";
            var tmp = Path.Combine(Path.GetTempPath(), "mt-aws-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tmp);
            var s = new Step(a, log, tmp);
            var slug = SiteGenerator.Slug(p.Name);
            var name = BaseName(p);
            var tags = "Key=" + TagKey + ",Value=" + slug;
            try
            {
                return await Task.Run(async () =>
                {
                    // 0. the image, by digest
                    stage(at = 0, "running");
                    var repo = (s.Call("ecr describe-repositories --repository-names " + RepoName(p), allowFail: true)?["repositories"] as JsonArray)?.FirstOrDefault();
                    if (repo == null)
                    {
                        repo = s.Call("ecr create-repository --repository-name " + RepoName(p) + " --image-tag-mutability IMMUTABLE --image-scanning-configuration scanOnPush=true --tags " + tags)["repository"];
                        s.Record("registry", RepoName(p), (string)repo["repositoryUri"]);
                    }
                    var uri = (string)repo["repositoryUri"];
                    var registry = uri.Split('/')[0];
                    var site = Path.Combine(SiteStore.FolderOf(p), "build");
                    SiteStore.SaveVersion(p);
                    SiteStore.Export(p, site);
                    log("docker  build -t " + uri + ":" + p.Version);
                    var b = DockerCli("build -t " + uri + ":" + p.Version + " .", null, site);
                    if (b.Code != 0) throw new AwsStepException("The image did not build: " + Last(b.Err));
                    var pw = Cli("ecr get-login-password" + P(a), null);
                    if (pw.Code != 0) throw new AwsStepException("The registry sign-in failed: " + Last(pw.Err));
                    log("docker  login " + registry + " (password from the AWS command line, not shown)");
                    var login = DockerCli("login --username AWS --password-stdin " + registry, pw.Out.Trim(), site);
                    if (login.Code != 0) throw new AwsStepException("docker could not sign in to the registry: " + Last(login.Err));
                    log("docker  push " + uri + ":" + p.Version);
                    var push = DockerCli("push " + uri + ":" + p.Version, null, site);
                    if (push.Code != 0 && !(push.Err ?? "").Contains("already exists")) throw new AwsStepException("The push failed: " + Last(push.Err));
                    var img = s.Call("ecr describe-images --repository-name " + RepoName(p) + " --image-ids imageTag=" + p.Version);
                    var digest = (string)(img["imageDetails"] as JsonArray)?.FirstOrDefault()?["imageDigest"];
                    if (string.IsNullOrEmpty(digest)) throw new AwsStepException("The registry did not report the pushed image.");
                    var image = uri + "@" + digest;
                    log("image   " + image);
                    stage(at, "done");

                    // 1. network and security groups
                    stage(at = 1, "running");
                    var vpc = (s.Call("ec2 describe-vpcs --filters Name=isDefault,Values=true")["Vpcs"] as JsonArray)?.FirstOrDefault();
                    if (vpc == null) throw new AwsStepException("This region has no default network. Create one in the VPC console (Actions, Create default VPC), then try again.");
                    var vpcId = (string)vpc["VpcId"]; var cidr = (string)vpc["CidrBlock"];
                    var subnets = s.Call("ec2 describe-subnets --filters Name=vpc-id,Values=" + vpcId + " Name=default-for-az,Values=true")["Subnets"]?.AsArray()
                        .Select(x => (Id: (string)x["SubnetId"], Az: (string)x["AvailabilityZone"])).GroupBy(x => x.Az).Select(g => g.First().Id).Take(3).ToList() ?? new List<string>();
                    if (subnets.Count < 2) throw new AwsStepException("A load balancer needs subnets in two availability zones; the default network has " + subnets.Count + ".");
                    string Sg(string kind, string sgName, string description)
                    {
                        var have = s.Has(kind);
                        if (have != null) return have.Id;
                        var id = (string)s.Call("ec2 create-security-group --group-name " + sgName + " --description \"" + description + "\" --vpc-id " + vpcId +
                            " --tag-specifications \"ResourceType=security-group,Tags=[{Key=" + TagKey + ",Value=" + slug + "}]\"")["GroupId"];
                        s.Record(kind, sgName, id);
                        return id;
                    }
                    var sgLb = Sg("security group (load balancer)", name + "-lb", "Load balancer for " + slug);
                    var sgTask = Sg("security group (tasks)", name + "-task", "Tasks for " + slug + ", from the load balancer only");
                    s.Call("ec2 authorize-security-group-ingress --group-id " + sgLb + " --protocol tcp --port 80 --cidr " + LoadBalancerSource(a.Scheme, cidr), allowFail: true);
                    s.Call("ec2 authorize-security-group-ingress --group-id " + sgTask + " --protocol tcp --port 80 --source-group " + sgLb, allowFail: true);
                    stage(at, "done");

                    // 2. load balancer, target group, listener
                    stage(at = 2, "running");
                    var lb = s.Has("load balancer");
                    string lbArn, lbDns;
                    if (lb == null)
                    {
                        var made = s.Call("elbv2 create-load-balancer --name " + name + " --type application --scheme " + a.Scheme + " --subnets " + string.Join(" ", subnets) + " --security-groups " + sgLb + " --tags " + tags)["LoadBalancers"][0];
                        lbArn = (string)made["LoadBalancerArn"]; lbDns = (string)made["DNSName"];
                        s.Record("load balancer", name, lbArn);
                        a.Url = "http://" + lbDns + "/";
                    }
                    else { lbArn = lb.Id; lbDns = (string)s.Call("elbv2 describe-load-balancers --load-balancer-arns " + lbArn)["LoadBalancers"][0]["DNSName"]; }
                    var tg = s.Has("target group");
                    string tgArn = tg?.Id;
                    if (tg == null)
                    {
                        tgArn = (string)s.Call("elbv2 create-target-group --name " + name + " --protocol HTTP --port 80 --vpc-id " + vpcId + " --target-type ip --health-check-path /health --healthy-threshold-count 2 --health-check-interval-seconds 10 --tags " + tags)["TargetGroups"][0]["TargetGroupArn"];
                        s.Record("target group", name, tgArn);
                    }
                    if (s.Has("listener") == null)
                    {
                        var lis = (string)s.Call("elbv2 create-listener --load-balancer-arn " + lbArn + " --protocol HTTP --port 80 --default-actions Type=forward,TargetGroupArn=" + tgArn + " --tags " + tags)["Listeners"][0]["ListenerArn"];
                        s.Record("listener", name + ":80", lis);
                    }
                    stage(at, "done");

                    // 3. logs, role, task definition, service
                    stage(at = 3, "running");
                    if (s.Has("log group") == null)
                    {
                        s.Call("logs create-log-group --log-group-name /mt/" + slug + " --tags " + TagKey + "=" + slug, allowFail: true);
                        s.Call("logs put-retention-policy --log-group-name /mt/" + slug + " --retention-in-days 7", allowFail: true);
                        s.Record("log group", "/mt/" + slug, "/mt/" + slug);
                    }
                    var role = s.Call("iam get-role --role-name ecsTaskExecutionRole", allowFail: true)?["Role"]?["Arn"];
                    string roleArn = (string)role;
                    if (roleArn == null)
                    {
                        var own = s.Has("task execution role");
                        if (own != null) roleArn = own.Id;
                        else
                        {
                            var trust = s.File("trust.json", "{\"Version\":\"2012-10-17\",\"Statement\":[{\"Effect\":\"Allow\",\"Principal\":{\"Service\":\"ecs-tasks.amazonaws.com\"},\"Action\":\"sts:AssumeRole\"}]}");
                            roleArn = (string)s.Call("iam create-role --role-name mt-ecs-task-execution --assume-role-policy-document " + trust + " --tags " + tags)["Role"]["Arn"];
                            s.Call("iam attach-role-policy --role-name mt-ecs-task-execution --policy-arn arn:aws:iam::aws:policy/service-role/AmazonECSTaskExecutionRolePolicy");
                            s.Record("task execution role", "mt-ecs-task-execution", roleArn);
                            await Task.Delay(RoleSettle, ct);   // a new role takes a few seconds to be usable
                        }
                    }
                    if (s.Has("cluster") == null && s.Call("ecs describe-clusters --clusters " + Cluster)["clusters"]?.AsArray().Any(c => (string)c["status"] == "ACTIVE") != true)
                    {
                        var c = (string)s.Call("ecs create-cluster --cluster-name " + Cluster + " --tags key=" + TagKey + ",value=" + slug)["cluster"]["clusterArn"];
                        s.Record("cluster", Cluster, c);
                    }
                    var tdArn = (string)s.Call("ecs register-task-definition --cli-input-json " + s.File("task.json", TaskDefinition(p, image, roleArn, a.Region)))["taskDefinition"]["taskDefinitionArn"];
                    log("task    " + tdArn);
                    var svc = s.Has("Fargate service");
                    var net = s.File("net.json", "{\"awsvpcConfiguration\":{\"subnets\":[" + string.Join(",", subnets.Select(x => "\"" + x + "\"")) + "],\"securityGroups\":[\"" + sgTask + "\"],\"assignPublicIp\":\"ENABLED\"}}");
                    if (svc == null)
                    {
                        var arn = (string)s.Call("ecs create-service --cluster " + Cluster + " --service-name " + slug + " --task-definition " + tdArn + " --desired-count 1 --launch-type FARGATE --network-configuration " + net +
                            " --load-balancers targetGroupArn=" + tgArn + ",containerName=site,containerPort=80 --health-check-grace-period-seconds 30 --tags key=" + TagKey + ",value=" + slug)["service"]["serviceArn"];
                        s.Record("Fargate service", Cluster + "/" + slug, arn);
                    }
                    else s.Call("ecs update-service --cluster " + Cluster + " --service " + slug + " --task-definition " + tdArn);
                    stage(at, "done");

                    // 4. healthy targets, bounded
                    stage(at = 4, "running");
                    var until = DateTime.Now.AddMinutes(10);
                    bool healthy = false;
                    while (DateTime.Now < until)
                    {
                        ct.ThrowIfCancellationRequested();
                        var th = s.Call("elbv2 describe-target-health --target-group-arn " + tgArn, allowFail: true)?["TargetHealthDescriptions"]?.AsArray();
                        var states = th?.Select(x => (string)x["TargetHealth"]?["State"]).ToList() ?? new List<string>();
                        log("health  targets: " + (states.Count == 0 ? "none yet" : string.Join(", ", states)));
                        if (states.Contains("healthy")) { healthy = true; break; }
                        await Task.Delay(10000, ct);
                    }
                    if (!healthy) throw new AwsStepException("No target became healthy within 10 minutes. The service's events and the log group /mt/" + slug + " say why.");
                    stage(at, "done");

                    // 5. the link, from this computer
                    stage(at = 5, "running");
                    var url = "http://" + lbDns + "/";
                    a.Url = url;
                    using (var http = new HttpClient { Timeout = TimeSpan.FromSeconds(5) })
                        for (int i = 1; i <= 6; i++)
                        {
                            try
                            {
                                var resp = await http.GetAsync(url + "health", ct);
                                log("health  GET " + url + "health  " + (int)resp.StatusCode + "  (" + i + "/6)");
                                if (resp.IsSuccessStatusCode)
                                {
                                    stage(at, "done");
                                    rec.Ok = true; rec.Url = url; rec.Seconds = (DateTime.Now - started).TotalSeconds;
                                    rec.Note = "answered through the " + a.Scheme + " load balancer";
                                    return rec;
                                }
                            }
                            catch (Exception ex) when (!ct.IsCancellationRequested) { log("health  waiting  (" + i + "/6): " + ex.Message); }
                            await Task.Delay(5000, ct);
                        }
                    stage(at, "failed");
                    return Fail(rec, started, a.Scheme == "internal"
                        ? "Healthy behind the internal load balancer, but not reachable from this computer. Connect to the network (a VPN or Tailscale) and check the link again: " + url
                        : "Healthy behind the load balancer, but " + url + " did not answer from this computer yet. Check the link again in a minute.");
                }, ct);
            }
            catch (OperationCanceledException) { stage(at, "failed"); return Fail(rec, started, "Cancelled. What was created so far is listed under Manage and can be removed."); }
            catch (AwsStepException ex) { stage(at, "failed"); return Fail(rec, started, ex.Message + " What was created so far is listed under Manage and can be removed."); }
            catch (Exception ex) { stage(at, "failed"); return Fail(rec, started, ex.Message); }
            finally { try { Directory.Delete(tmp, true); } catch { } }
        }

        /// <summary>
        /// Removes every recorded resource, newest dependency first, and checks each step. The container registry is removed
        /// only when <paramref name="includeRegistry"/> is set. Returns what was removed and what was left, by name.
        /// </summary>
        public static Task<(List<string> Removed, List<string> Left)> RemoveAsync(AwsSettings a, bool includeRegistry, Action<string> log, CancellationToken ct, bool includeStorage = true) => Task.Run(async () =>
        {
            var s = new Step(a, log, Path.GetTempPath());
            var removed = new List<string>(); var left = new List<string>();
            void Try(string kind, Func<AwsResource, string> args, Action<AwsResource> after = null)
            {
                foreach (var r in a.Resources.Where(x => x.Kind == kind).ToList())
                {
                    try { s.Call(args(r)); after?.Invoke(r); a.Resources.Remove(r); removed.Add(kind + " " + r.Name); }
                    catch (AwsStepException ex) { left.Add(kind + " " + r.Name + ": " + ex.Message); }
                }
            }
            // the appliance's instance first: its security group cannot go while it runs
            Try("instance", r => "ec2 terminate-instances --instance-ids " + r.Id, r => s.Call("ec2 wait instance-terminated --instance-ids " + r.Id, allowFail: true));
            Try("machine image", r => "ec2 deregister-image --image-id " + r.Id);
            Try("snapshot", r => "ec2 delete-snapshot --snapshot-id " + r.Id);
            Try("Fargate service", r => "ecs delete-service --cluster " + Cluster + " --service " + r.Name.Split('/').Last() + " --force",
                r => s.Call("ecs wait services-inactive --cluster " + Cluster + " --services " + r.Name.Split('/').Last(), allowFail: true));
            Try("listener", r => "elbv2 delete-listener --listener-arn " + r.Id);
            Try("load balancer", r => "elbv2 delete-load-balancer --load-balancer-arn " + r.Id,
                r => s.Call("elbv2 wait load-balancers-deleted --load-balancer-arns " + r.Id, allowFail: true));
            Try("target group", r => "elbv2 delete-target-group --target-group-arn " + r.Id);
            // the tasks' network interfaces take a little while to go before their security group can
            for (int i = 0; i < 6 && a.Resources.Any(x => x.Kind.StartsWith("security group")); i++)
            {
                var before = left.Count;
                Try("security group (tasks)", r => "ec2 delete-security-group --group-id " + r.Id);
                Try("security group (load balancer)", r => "ec2 delete-security-group --group-id " + r.Id);
                Try("security group (instance)", r => "ec2 delete-security-group --group-id " + r.Id);
                if (!a.Resources.Any(x => x.Kind.StartsWith("security group"))) { left.RemoveAll(l => l.StartsWith("security group")); break; }
                left.RemoveRange(before, left.Count - before);
                await Task.Delay(15000, ct);
            }
            foreach (var r in a.Resources.Where(x => x.Kind.StartsWith("security group"))) left.Add(r.Kind + " " + r.Name + ": still in use");
            Try("log group", r => "logs delete-log-group --log-group-name " + r.Name);
            Try("cluster", r => "ecs delete-cluster --cluster " + r.Name);
            Try("task execution role", r => "iam detach-role-policy --role-name " + r.Name + " --policy-arn arn:aws:iam::aws:policy/service-role/AmazonECSTaskExecutionRolePolicy",
                r => s.Call("iam delete-role --role-name " + r.Name));
            if (includeRegistry) Try("registry", r => "ecr delete-repository --repository-name " + r.Name + " --force");
            Try("image import role", r => "iam delete-role-policy --role-name " + r.Name + " --policy-name import", r => s.Call("iam delete-role --role-name " + r.Name));
            // the temporary import storage was named before it was created; the remove confirmation names it again
            if (includeStorage) Try("import storage", r => "s3 rb s3://" + r.Name + " --force");
            if (!a.Resources.Any(r => r.Kind == "load balancer")) a.Url = "";
            if (!a.Resources.Any(r => r.Kind == "instance")) a.InstanceUrl = "";
            return (removed, left);
        }, ct);

        private static SiteDeployment Fail(SiteDeployment rec, DateTime started, string why)
        {
            rec.Ok = false; rec.Note = why; rec.Seconds = (DateTime.Now - started).TotalSeconds;
            return rec;
        }
    }
}
