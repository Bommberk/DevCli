namespace DevCli;

using System;
using DevCli.Functions;
using DevCli.Service;

class Program
{
    public static string[]? Args { get; set; }

    static async Task Main(string[] args)
    {
        if(args.Length > 0)
        {
            Args = args;
            await showArgs(Args);
        }
        else
        {
            ShowHelp();
        }
    }

    static async Task showArgs(string[] args)
    {
        switch(args[0])
        {
            case "help":
            case "-h":
            case "--help":
                ShowHelp();
                break;
            case "create":
                var createService = new CreateService();
                createService.Name = args.Length > 1 ? args[1] : "";
                await createService.CreateAsync();
                break;
            case "gitcommit":
                var gitCommitService = new GitCommitFunction();
                await gitCommitService.CommitAsync(args.Skip(1).ToArray());
                break;
            case "gitpush":
                var gitPushService = new GitPushFunction();
                await gitPushService.PushAsync(args.Skip(1).ToArray());
                break;
            default:
                Console.WriteLine($"Unknown command: {args[0]}");
                break;
        }
    }

    static void ShowHelp()
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("DevCli - A CLI tool for developers which handles the paperwork");
        Console.ResetColor();
        Console.WriteLine("""
            Commands:
              create <patchnotes|changelog> [--repo <path>] [-v|--version <version>] [--html]
                Required: target (patchnotes or changelog)
                Optional: --repo <path> (defaults to the current directory)
                          -v, --version <version>
                          --html (also convert the generated Markdown file to HTML)

              gitcommit [--repo <path>] [--no-stage]
                Required: none (commits staged changes)
                Optional: --repo <path> (defaults to the current directory)
                          --no-stage (do not stage changes before committing)

              gitpush [--repo <path>] [--stage-all]
                Required: none
                Optional: --repo <path> (defaults to the current directory)
                          --stage-all (stage all changes before committing and pushing)

              help, -h, --help
                Show this help.
            """);
    }
}