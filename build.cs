#:package Isotope.DotNet@0.3.0
#:property ManagePackageVersionsCentrally=false
// The build CI runs: `dotnet run build.cs -- <targets>` (ADR 0039). Run with no target to list them.
using Isotope;

return await new RepoBuild(args).Run();

partial class RepoBuild(string[] args) : IsotopeBuild(args)
{
    string Configuration => Option("Release");   // --configuration

    [Target]
    Cmd Restore() => DotNet.Restore();

    [Target, After(nameof(Restore))]
    Cmd Compile() => DotNet.Build(configuration: Configuration, noRestore: true);

    [Target, After(nameof(Compile))]
    Cmd Test() => DotNet.Test(configuration: Configuration, noBuild: true);

    // A Razor class library packs only after a build: pack reads the static web assets manifest it writes.
    [Target, After(nameof(Compile))]
    Cmd Pack() => DotNet.Pack("BlazorKawaii/BlazorKawaii.csproj", Configuration, noBuild: true, output: "artifacts");
}
