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

    [Test]
    public async System.Threading.Tasks.Task Trailing_positionals_preserve_the_last_separate_value()
    {
        string[] args = ["first", "--flag", "--target", "file.txt", "ignored", "also-ignored"];
        var options = args.ParseArguments();
        await Assert.That(options.Count).IsEqualTo(2);
        await Assert.That(options["--flag"]).IsEqualTo("");
        await Assert.That(options["--target"]).IsEqualTo("file.txt");
    }

    [Test]
    public async System.Threading.Tasks.Task Consecutive_keys_keep_the_first_spelling_and_final_value()
    {
        string[] args = ["--Tag=1", "--tAG=2", "--TAG=a=b", "--Tag2=value", "--other", "--", "--end="];
        var options = args.ParseArguments();
        await Assert.That(string.Join(",", options.Keys)).IsEqualTo("--Tag,--Tag2,--other,--end");
        await Assert.That(options["--tag"]).IsEqualTo("a=b");
        await Assert.That(options["--tag2"]).IsEqualTo("value");
        await Assert.That(options["--other"]).IsEqualTo("");
        await Assert.That(options["--end"]).IsEqualTo("");
    }
}
