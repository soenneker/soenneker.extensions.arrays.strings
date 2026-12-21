using Soenneker.Tests.Unit;
using System.Threading;

namespace Soenneker.Extensions.Arrays.Strings.Tests;

public sealed class StringArrayExtensionTests : UnitTest
{
    [Test]
    public async System.Threading.Tasks.Task PositionalArgumentsDoNotReserveOptionStorage()
    {
        string[] args = ["input", "-", "--", "file"];
        var options = args.ParseArguments();
        await Assert.That(options.Count).IsEqualTo(0);
        await Assert.That(options.EnsureCapacity(0)).IsEqualTo(0);
    }

    [Test]
    public async System.Threading.Tasks.Task DuplicateFlagsPreserveOriginalCasingAndLastValue()
    {
        string[] args = ["--Key=old", "--KEY=new=value", "--empty=", "--flag"];
        var parsed = args.ParseArguments();
        await Assert.That(parsed.Count).IsEqualTo(3);
        await Assert.That(parsed["--key"]).IsEqualTo("new=value");
        await Assert.That(parsed["--empty"]).IsEqualTo("");
        await Assert.That(parsed["--flag"]).IsEqualTo("");
    }

    [Test]
    public async System.Threading.Tasks.ValueTask ContainsAPart_CanBeCalledAsExtension(CancellationToken cancellationToken)
    {
        string[] values = ["Alpha", null!, "Beta"];

        bool result = values.ContainsAPart("pha", System.StringComparison.Ordinal);

        await Assert.That(result).IsTrue();
    }
}
