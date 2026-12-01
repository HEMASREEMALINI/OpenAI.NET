using ADotNet.Clients;
using ADotNet.Models.Pipelines.GithubPipelines.DotNets;
using ADotNet.Models.Pipelines.GithubPipelines.DotNets.Tasks;
using ADotNet.Models.Pipelines.GithubPipelines.DotNets.Tasks.SetupDotNetTaskV1s;
using System.Runtime.CompilerServices;

Console.WriteLine("Hello, World!");
var adoNetClient = new ADotNetClient();
var githubPipeline = new GithubPipeline
{
    Name = "OpenAI.NET Build",
    OnEvents = new Events
    {
        Push=new PushEvent
        {
            Branches = new string[] { "main" }
        },
        PullRequest = new PullRequestEvent
        {
            Branches =new string[] { "main" }
        }
    },
    Jobs = new Dictionary<string, Job>
    {
        {
            "build",
            new Job
            {
                Name = "Build",
                RunsOn = "windows-latest",
                Steps = new List<GithubTask>
                {
                    new CheckoutTaskV2 {
                        Name = "Pulling code",
                    },
                    new SetupDotNetTaskV1
                    {
                        Name = "Installing .NET",
                        TargetDotNetVersion= new TargetDotNetVersion{
                            DotNetVersion="9.0.x"
                        }
                    },
                    new RestoreTask
                    {
                        Name = "Restore dependencies",
                        Run = "dotnet restore OpenAI.NET/OpenAI.NET.sln"
                    },
                    new DotNetBuildTask
                    {
                        Name = "Building solution",
                        Run = "dotnet build OpenAI.NET/OpenAI.NET.sln --no-restore"
                    },
                    new TestTask
                    {
                        Name = "Run tests",
                        Run = "dotnet test OpenAI.NET/OpenAI.NET.sln --no-build --verbosity normal"
                    }
                }
            }
        }
    }

};
adoNetClient.SerializeAndWriteToFile(
    githubPipeline,
    path: GetWorkflowFilePath());

static string GetWorkflowFilePath([CallerFilePath] string sourceFilePath = "")
{
    var projectDirectory = Path.GetDirectoryName(sourceFilePath)!;
    var repositoryRootDirectory = Directory.GetParent(projectDirectory)!.FullName;

    return Path.Combine(repositoryRootDirectory, ".github", "workflows", "dotnet.yml");
}
