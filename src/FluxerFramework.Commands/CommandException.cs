using System;

namespace FluxerFramework.Commands
{
    /// <summary>
    ///     The exception that is thrown if another exception occurs during a command execution.
    /// </summary>
    public class CommandException : Exception
    {
        /// <summary> Gets the command that caused the exception. </summary>
        public CommandInfo Command { get; }
        /// <summary> Gets the command context of the exception. </summary>
        public ICommandContext Context { get; }

        /// <summary>
        ///     Initializes a new instance of the <see cref="CommandException" /> class using a
        ///     <paramref name="command"/> information, a <paramref name="command"/> context, and the exception that
        ///     interrupted the execution.
        /// </summary>
        /// <param name="command">The command information.</param>
        /// <param name="context">The context of the command.</param>
        /// <param name="ex">The exception that interrupted the command execution.</param>
        public CommandException(CommandInfo command, ICommandContext context, Exception ex)
            : this(command, context, $"Error occurred executing {command.GetLogText(context)}.", ex)
        {
        }

        /// <summary>Creates an exception with a previously captured message and command metadata.</summary>
        public CommandException(CommandInfo command, ICommandContext context, string message, Exception ex)
            : base(message, ex)
        {
            Command = command;
            Context = context;
        }
    }
}
