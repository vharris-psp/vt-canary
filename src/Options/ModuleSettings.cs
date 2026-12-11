using VtCanary.Commands;
using Vt.ModuleSdk;

namespace VtCanary.Options;

public static class ModuleSettings
{
    public static ModuleApplication CreateApplication() =>
        ModuleApplication
            .Create("vt-canary", "vt-canary")
            .Default("vt-canary is ready.")
            .Command<TestCommand, TestOptions>();
}
