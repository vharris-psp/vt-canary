using Vt.ModuleSdk;

namespace VtCanary.Options;

public sealed record TestOptions(string Message) : IModuleCommandOptions<TestOptions>
{
    private static readonly ModuleOptionDefinition<string> MessageOption =
        ModuleOption.String(
            "message",
            "Message to print.",
            valueLabel: "TEXT");

    public static IReadOnlyList<ModuleOptionDefinition> Options { get; } =
        [MessageOption];

    public static ModuleParseResult<TestOptions> Bind(ModuleValueCollection values) =>
        ModuleParseResult<TestOptions>.Success(new TestOptions(
            values.GetOrDefault(
                MessageOption,
                "vt-canary is ready.")));
}
