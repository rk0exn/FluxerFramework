namespace FluxerFramework.Interop;

/// <summary>Preserves values of baseline command, interaction, transport and DAVE enums.</summary>
public static class FluxerAuxiliaryEnumConversionExtensions
{
    public static FluxerFramework.Commands.ContextType ToFluxer(this Discord.Commands.ContextType value) => (FluxerFramework.Commands.ContextType)value;
    public static FluxerFramework.Commands.MultiMatchHandling ToFluxer(this Discord.Commands.MultiMatchHandling value) => (FluxerFramework.Commands.MultiMatchHandling)value;
    public static FluxerFramework.Interactions.ContextType ToFluxer(this Discord.Interactions.ContextType value) => (FluxerFramework.Interactions.ContextType)value;
    public static FluxerFramework.Interactions.SlashCommandChoiceType ToFluxer(this Discord.Interactions.SlashCommandChoiceType value) => (FluxerFramework.Interactions.SlashCommandChoiceType)value;
    public static FluxerFramework.Net.Queue.ClientBucketType ToFluxer(this Discord.Net.Queue.ClientBucketType value) => (FluxerFramework.Net.Queue.ClientBucketType)value;
    public static FluxerFramework.Net.Queue.GatewayBucketType ToFluxer(this Discord.Net.Queue.GatewayBucketType value) => (FluxerFramework.Net.Queue.GatewayBucketType)value;
    public static FluxerFramework.WebSocket.VoiceCloseCode ToFluxer(this Discord.WebSocket.VoiceCloseCode value) => (FluxerFramework.WebSocket.VoiceCloseCode)value;
    public static FluxerFramework.LibDave.Binding.Codec ToFluxer(this Discord.LibDave.Binding.Codec value) => (FluxerFramework.LibDave.Binding.Codec)value;
    public static FluxerFramework.LibDave.Binding.DecryptorResultCode ToFluxer(this Discord.LibDave.Binding.DecryptorResultCode value) => (FluxerFramework.LibDave.Binding.DecryptorResultCode)value;
    public static FluxerFramework.LibDave.Binding.EncryptorResultCode ToFluxer(this Discord.LibDave.Binding.EncryptorResultCode value) => (FluxerFramework.LibDave.Binding.EncryptorResultCode)value;
    public static FluxerFramework.LibDave.Binding.LoggingSeverity ToFluxer(this Discord.LibDave.Binding.LoggingSeverity value) => (FluxerFramework.LibDave.Binding.LoggingSeverity)value;
    public static FluxerFramework.LibDave.Binding.MediaType ToFluxer(this Discord.LibDave.Binding.MediaType value) => (FluxerFramework.LibDave.Binding.MediaType)value;
}
