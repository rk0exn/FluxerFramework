using D = Discord.Interactions;
using F = FluxerFramework.Interactions;

namespace FluxerFramework.Interop;

public static class FluxerInteractionModalInfoConversionExtensions
{
    public static F.ModalInfo ToFluxer(this D.ModalInfo value, FluxerInteractionModalGraph graph)
    { ArgumentNullException.ThrowIfNull(graph); return graph.Copy(value); }
    public static F.ModalComponentInfo ToFluxer(this D.ModalComponentInfo value, FluxerInteractionModalGraph graph)
    { ArgumentNullException.ThrowIfNull(graph); return graph.Copy(value); }
    public static F.InputComponentInfo ToFluxer(this D.InputComponentInfo value, FluxerInteractionModalGraph graph)
        => (F.InputComponentInfo)((D.ModalComponentInfo)value).ToFluxer(graph);
    public static F.SnowflakeSelectComponentInfo ToFluxer(this D.SnowflakeSelectComponentInfo value, FluxerInteractionModalGraph graph)
        => (F.SnowflakeSelectComponentInfo)((D.ModalComponentInfo)value).ToFluxer(graph);
    public static F.TextInputComponentInfo ToFluxer(this D.TextInputComponentInfo value, FluxerInteractionModalGraph graph)
        => (F.TextInputComponentInfo)((D.ModalComponentInfo)value).ToFluxer(graph);
    public static F.SelectMenuComponentInfo ToFluxer(this D.SelectMenuComponentInfo value, FluxerInteractionModalGraph graph)
        => (F.SelectMenuComponentInfo)((D.ModalComponentInfo)value).ToFluxer(graph);
    public static F.UserSelectComponentInfo ToFluxer(this D.UserSelectComponentInfo value, FluxerInteractionModalGraph graph)
        => (F.UserSelectComponentInfo)((D.ModalComponentInfo)value).ToFluxer(graph);
    public static F.RoleSelectComponentInfo ToFluxer(this D.RoleSelectComponentInfo value, FluxerInteractionModalGraph graph)
        => (F.RoleSelectComponentInfo)((D.ModalComponentInfo)value).ToFluxer(graph);
    public static F.MentionableSelectComponentInfo ToFluxer(this D.MentionableSelectComponentInfo value, FluxerInteractionModalGraph graph)
        => (F.MentionableSelectComponentInfo)((D.ModalComponentInfo)value).ToFluxer(graph);
    public static F.ChannelSelectComponentInfo ToFluxer(this D.ChannelSelectComponentInfo value, FluxerInteractionModalGraph graph)
        => (F.ChannelSelectComponentInfo)((D.ModalComponentInfo)value).ToFluxer(graph);
    public static F.FileUploadComponentInfo ToFluxer(this D.FileUploadComponentInfo value, FluxerInteractionModalGraph graph)
        => (F.FileUploadComponentInfo)((D.ModalComponentInfo)value).ToFluxer(graph);
    public static F.TextDisplayComponentInfo ToFluxer(this D.TextDisplayComponentInfo value, FluxerInteractionModalGraph graph)
        => (F.TextDisplayComponentInfo)((D.ModalComponentInfo)value).ToFluxer(graph);
    public static F.CheckboxComponentInfo ToFluxer(this D.CheckboxComponentInfo value, FluxerInteractionModalGraph graph)
        => (F.CheckboxComponentInfo)((D.ModalComponentInfo)value).ToFluxer(graph);
    public static F.CheckboxGroupComponentInfo ToFluxer(this D.CheckboxGroupComponentInfo value, FluxerInteractionModalGraph graph)
        => (F.CheckboxGroupComponentInfo)((D.ModalComponentInfo)value).ToFluxer(graph);
    public static F.RadioGroupComponentInfo ToFluxer(this D.RadioGroupComponentInfo value, FluxerInteractionModalGraph graph)
        => (F.RadioGroupComponentInfo)((D.ModalComponentInfo)value).ToFluxer(graph);
}
