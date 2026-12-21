namespace DevCli.Service;

using DevCli.Functions;

class CreateService
{
    public string? Name { get; set; }

    public async Task CreateAsync()
    {
        switch(Name)
        {
            case "patchnotes":
                if(Program.Args == null)
                {
                    ConsoleError("No arguments provided for patchnotes creation.");
                    return;
                }
                var patchnotes = new Patchnotes(Program.Args);
                await patchnotes.CreateAsync();
                break;
            case "changelog":
                if(Program.Args == null)
                {
                    ConsoleError("No arguments provided for Changelog creation.");
                    return;
                }
                var changelog = new Changelog(Program.Args);
                await changelog.CreateAsync();
                break;
            default:
                ConsoleWarning($"Unknown create target: {Name}");
                break;
        }
    }
}