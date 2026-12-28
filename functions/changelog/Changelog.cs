namespace DevCli.Functions;

using System.Diagnostics;
using DevCli.Service;

class Changelog
{
    public string? repository { get; set; }
    private string diff = @"";
    private string releaseInfo = @"";
    private bool releaseInfoAvailable;
    private string? version = null;
    private bool generateHtml;

    private string fullPrompt;

    public Changelog(string[] args)
    {
        // Set arguments
        generateHtml = args.Contains("--html");
        SetRepoPath(args);
        SetVersion(args);
        if (repository != null)
        {
            Directory.CreateDirectory(Path.Combine(repository, "release-info"));
        }
        // Create diff with git
        CreateDiffWithGit();
        // Create info with release-info/release-info.yml
        releaseInfoAvailable = CreateInfo();
        // Update prompt with markdown template
        string promptMarkdown = File.ReadAllText(
            Path.Combine(AppContext.BaseDirectory, "functions", "changelog", "changelog-prompt.md"));
        fullPrompt = promptMarkdown + "\n" + releaseInfo + "\n" + diff;
    }

    private void SetRepoPath(string[] args)
    {
        var argRepo = (string?)null;
        for (int i = 0; i < args.Length - 1; i++)
        {
            if (args[i] == "--repository" || args[i] == "--repo")
            {
                argRepo = args[i + 1] ?? ".";
                break;
            }
            else
            {
                argRepo = ".";
            }
        }
        if(argRepo == null)
        {
            ConsoleError("No repository provided for Changelog creation.");
            return;
        }
        repository = Path.GetFullPath(argRepo, Directory.GetCurrentDirectory());
        if (!Directory.Exists(repository))
        {
            ConsoleError($"Repository path does not exist: {repository}");
            return;
        }
    }
    private void SetVersion(string[] args)
    {
        for (int i = 0; i < args.Length - 1; i++)
        {
            if (args[i] == "--version" || args[i] == "-v")
            {
                version = args[i + 1];
                if (!version.StartsWith("v"))
                {
                    version = "v" + version;
                }
                break;
            }
        }
        if(version != null)
        {
            fullPrompt = $"Create Changelog for version {version}.\n" + fullPrompt;
        }
    }

    private void CreateDiffWithGit()
    {
        Console.WriteLine("Creating git diff for repository: " + repository);
        if(repository == null)
        {
            ConsoleError("Cannot create git diff without a valid repository.");
            return;
        }

        string gitNewestTag;
        if(version == null)
        {
            // Get the newest tag
            ProcessStartInfo gitNewestTagProcess = new ProcessStartInfo
            {
                FileName = "git",
                Arguments = "describe --tags --abbrev=0",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
                WorkingDirectory = repository
            };

            using Process gitNewestTagProcessInstance = Process.Start(gitNewestTagProcess)!;

            gitNewestTag = gitNewestTagProcessInstance.StandardOutput.ReadToEnd().Trim();
            string gitNewestTagError = gitNewestTagProcessInstance.StandardError.ReadToEnd();
            gitNewestTagProcessInstance.WaitForExit();
            if (!string.IsNullOrEmpty(gitNewestTagError))
            {
                die(gitNewestTagError);
            }
            else
            {
                ConsoleLog($"Newest git tag found: {gitNewestTag}");
            }
        }
        else
        {
            gitNewestTag = version;
        }

        ProcessStartInfo gitDiffProcess = new ProcessStartInfo
        {
            FileName = "git",
            Arguments = $"diff {gitNewestTag}",
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
            WorkingDirectory = repository
        };

        using Process gitDiffProcessInstance = Process.Start(gitDiffProcess)!;
        string gitDiffOutput = gitDiffProcessInstance.StandardOutput.ReadToEnd();
        string gitDiffError = gitDiffProcessInstance.StandardError.ReadToEnd();
        if (!string.IsNullOrEmpty(gitDiffError))
        {
            die(gitDiffError);
        }
        gitDiffProcessInstance.WaitForExit();

        diff += "\n" + gitDiffOutput;
    }

    private bool CreateInfo()
    {
        if (repository == null)
        {
            return false;
        }

        string releaseInfoPath = Path.Combine(repository, "release-info", "release-info.yml");
        if (File.Exists(releaseInfoPath))
        {
            releaseInfo = File.ReadAllText(releaseInfoPath);
            return true;
        }

        ConsoleError("release-info/release-info.yml not found.");
        return false;
    }

    public async Task CreateAsync()
    {
        if (repository == null)
        {
            ConsoleError("Cannot create Changelog without a valid repository.");
            return;
        }

        if (!releaseInfoAvailable)
        {
            return;
        }

        await CreateChangelog();
    }

    /// <summary>
    /// Creates Changelog based on the provided repository and other arguments.
    /// </summary>
    private async Task CreateChangelog()
    {
        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine($"Creating Changelog for repository");
        Console.ResetColor();

        if (string.IsNullOrWhiteSpace(diff))
        {
            ConsoleError("Cannot create Changelog because the git diff is empty.");
            return;
        }

        var ollamaService = new OllamaService();
        string antwort = await ollamaService.GenerateAsync(fullPrompt);
        // Console.WriteLine($"Ollama response: {antwort}");
        string changelogPath = Path.Combine(repository!, "release-info", "changelog.md");
        File.WriteAllText(
            changelogPath,
            antwort
        );
        if (generateHtml)
        {
            string htmlPath = new WebsiteService().ConvertMarkdownToHtml(
                changelogPath);
            Console.WriteLine($"Changelog HTML created successfully at {htmlPath}");
        }
        
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"Changelog created successfully at {changelogPath}");
        Console.ResetColor();
    }
}