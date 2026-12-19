namespace Fluxer.Interop;

/// <summary>Preserves values of baseline command, interaction, transport and DAVE enums.</summary>
public static class FluxerAuxiliaryEnumConversionExtensions
{
    public static Fluxer.Commands.ContextType ToFluxer(this Discord.Commands.ContextType value) => (Fluxer.Commands.ContextType)value;
    public static Fluxer.Commands.MultiMatchHandling ToFluxer(this Discord.Commands.MultiMatchHandling value) => (Fluxer.Commands.MultiMatchHandling)value;
    public static Fluxer.Interactions.ContextType ToFluxer(this Discord.Interactions.ContextType value) => (Fluxer.Interactions.ContextType)value;
    public static Fluxer.Interactions.SlashCommandChoiceType ToFluxer(this Discord.Interactions.SlashCommandChoiceType value) => (Fluxer.Interactions.SlashCommandChoiceType)value;
    public static Fluxer.Net.Queue.ClientBucketType ToFluxer(this Discord.Net.Queue.ClientBucketType value) => (Fluxer.Net.Queue.ClientBucketType)value;
    public static Fluxer.Net.Queue.GatewayBucketType ToFluxer(this Discord.Net.Queue.GatewayBucketType value) => (Fluxer.Net.Queue.GatewayBucketType)value;
    public static Fluxer.WebSocket.VoiceCloseCode ToFluxer(this Discord.WebSocket.VoiceCloseCode value) => (Fluxer.WebSocket.VoiceCloseCode)value;
    public static Fluxer.LibDave.Binding.Codec ToFluxer(this Discord.LibDave.Binding.Codec value) => (Fluxer.LibDave.Binding.Codec)value;
    public static Fluxer.LibDave.Binding.DecryptorResultCode ToFluxer(this Discord.LibDave.Binding.DecryptorResultCode value) => (Fluxer.LibDave.Binding.DecryptorResultCode)value;
    public static Fluxer.LibDave.Binding.EncryptorResultCode ToFluxer(this Discord.LibDave.Binding.EncryptorResultCode value) => (Fluxer.LibDave.Binding.EncryptorResultCode)value;
    public static Fluxer.LibDave.Binding.LoggingSeverity ToFluxer(this Discord.LibDave.Binding.LoggingSeverity value) => (Fluxer.LibDave.Binding.LoggingSeverity)value;
    public static Fluxer.LibDave.Binding.MediaType ToFluxer(this Discord.LibDave.Binding.MediaType value) => (Fluxer.LibDave.Binding.MediaType)value;
}
