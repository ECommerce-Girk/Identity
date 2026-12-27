#r "nuget: Tools, 2612.27.12"

using Tools;

var options = new Options
{
    SolutionRoot = Directory.GetCurrentDirectory(),
    SolutionName = "Identity"
};

CoreTypesSync.SyncAll(options);
ControllerSync.Sync(options);

Console.WriteLine("Synchronization completed!");