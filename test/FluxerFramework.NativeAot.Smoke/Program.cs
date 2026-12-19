using FluxerFramework;

var embed = new EmbedBuilder().WithTitle("NativeAOT").WithDescription("Core value smoke test")
    .WithColor(new Color(0x123456)).AddField("key", "value").Build();
if (embed.Title != "NativeAOT" || embed.Color?.RawValue != 0x123456 || embed.Fields.Length != 1)
    throw new InvalidOperationException("Core value smoke test failed.");
Console.WriteLine("NativeAOT fully rooted Core compilation and value smoke test passed.");
