using System;

namespace FluxerFramework.Interactions
{
    public class InteractionException : Exception
    {
        public ICommandInfo CommandInfo { get; }
        public IInteractionContext InteractionContext { get; }

        public InteractionException(ICommandInfo commandInfo, IInteractionContext context, Exception exception)
            : this(commandInfo, context, $"Error occurred executing {commandInfo}.", exception)
        {
        }

        /// <summary>Creates an exception with a previously captured message and interaction metadata.</summary>
        public InteractionException(ICommandInfo commandInfo, IInteractionContext context, string message, Exception exception)
            : base(message, exception)
        {
            CommandInfo = commandInfo;
            InteractionContext = context;
        }
    }
}
