using FluxerFramework.LibDave.Binding;
using Microsoft.VisualBasic.CompilerServices;
using System.Runtime.InteropServices;

namespace FluxerFramework.LibDave;

/// <summary>
///     A delegate representing a handler for MLS failure events.
/// </summary>
public delegate void MLSFailureEventHandler(string? source, string? reason);

/// <summary>
///     Represents a session within the <see cref="libdave"/> library.
/// </summary>
/// <param name="handle">The underlying handle to the session object within the <see cref="libdave"/> library.</param>
public sealed class DaveSession(SessionHandle handle) : INativeHandle
{
    /// <inheritdoc/>
    public SessionHandle UnderlyingHandle { get; } = handle;

    /// <inheritdoc/>
    public bool IsAlive { get; private set; } = handle is not 0;

    /// <summary>
    ///     Gets or sets the event handler for MLS failures.
    /// </summary>
    public event MLSFailureEventHandler? OnMLSFailure;

    /// <summary>
    ///     Gets or sets the protocol version of this session.
    /// </summary>
    public ushort ProtocolVersion
    {
        get
        {
            lock (_lock)
            {
                this.ThrowIfNotAlive();

                return libdave.SessionGetProtocolVersion(UnderlyingHandle);
            }
        }
        set
        {
            lock (_lock)
            {
                this.ThrowIfNotAlive();

                libdave.SessionSetProtocolVersion(UnderlyingHandle, value);
            }
        }
    }

    // used to keep the underlying delegate passed to libdave alive
    internal NativeMlsFailureDelegate? MLSFailureCallbackDelegate;

    private readonly Lock _lock = new();
    private int _pendingFingerprints;
    private bool _disposeRequested;
    private static readonly unsafe NativePairwiseFingerprintDelegate FingerprintCallback = ReceiveFingerprint;

    internal void HandleMLSFailure(string? source, string? reason)
    {
        OnMLSFailure?.Invoke(source, reason);
    }

    /// <summary>
    ///     Initializes this session.
    /// </summary>
    /// <param name="protocolVersion">The protocol version of the session.</param>
    /// <param name="groupId">The group ID (channel ID) of the session.</param>
    /// <param name="selfUserId">The ID of the current user.</param>
    public void Initialize(ushort protocolVersion, ulong groupId, ulong selfUserId)
    {
        lock (_lock)
        {
            this.ThrowIfNotAlive();

            using var _ = Utils.ToCString(selfUserId, out var selfUserIdStr);

            libdave.SessionInit(
                UnderlyingHandle,
                protocolVersion,
                groupId,
                selfUserIdStr
            );
        }
    }

    /// <summary>
    ///     Resets the current session.
    /// </summary>
    public void Reset()
    {
        lock (_lock)
        {
            this.ThrowIfNotAlive();

            libdave.SessionReset(UnderlyingHandle);
        }
    }

    /// <summary>
    ///     Gets the last epoch authenticator of this session.
    /// </summary>
    /// <returns>The last epoch authenticator.</returns>
    public unsafe DaveAllocatedSpan<byte> GetLastEpochAuthenticator()
    {
        lock (_lock)
        {
            this.ThrowIfNotAlive();

            byte* authenticator;
            nint length;

            libdave.SessionGetLastEpochAuthenticator(
                UnderlyingHandle,
                &authenticator,
                &length
            );

            return new DaveAllocatedSpan<byte>(authenticator, (int)length);
        }
    }

    /// <summary>
    ///     Sets the external sender of this session.
    /// </summary>
    /// <param name="externalSender">The external sender.</param>
    public unsafe void SetExternalSender(
        ReadOnlyMemory<byte> externalSender
    )
    {
        lock (_lock)
        {
            this.ThrowIfNotAlive();

            fixed (byte* ptr = externalSender.Span)
            {
                libdave.SessionSetExternalSender(
                    UnderlyingHandle,
                    ptr,
                    externalSender.Length
                );
            }
        }
    }

    /// <summary>
    ///     Processes proposals for this session.
    /// </summary>
    /// <param name="proposals">The proposals to process.</param>
    /// <param name="recognizedUserIds">The snowflake identifiers of any recognized users.</param>
    /// <returns>The result of the proposal.</returns>
    public unsafe DaveAllocatedSpan<byte> ProcessProposals(
        ReadOnlyMemory<byte> proposals,
        ICollection<ulong> recognizedUserIds
    )
    {
        lock (_lock)
        {
            this.ThrowIfNotAlive();

            using var ids = Utils.GetIds(recognizedUserIds);

            byte* welcomePtr;
            nint welcomeLength;
            fixed (byte* proposalsPtr = proposals.Span)
            {
                libdave.SessionProcessProposals(
                    UnderlyingHandle,
                    proposalsPtr,
                    proposals.Length,
                    ids.Pointer,
                    ids.Length,
                    &welcomePtr,
                    &welcomeLength
                );
            }

            return new(welcomePtr, (int)welcomeLength);
        }
    }

    /// <summary>
    ///     Processes a commit message for this session.
    /// </summary>
    /// <param name="commit">The commit to process.</param>
    /// <returns>The result of processing the commit.</returns>
    public unsafe DaveCommitResult ProcessCommit(
        ReadOnlyMemory<byte> commit
    )
    {
        lock (_lock)
        {
            this.ThrowIfNotAlive();

            fixed (byte* commitPtr = commit.Span)
            {
                return new(
                    libdave.SessionProcessCommit(
                        UnderlyingHandle,
                        commitPtr,
                        commit.Length
                    )
                );
            }
        }
    }

    /// <summary>
    ///     Processes a welcome message for this session.
    /// </summary>
    /// <param name="welcome">The welcome message to process.</param>
    /// <param name="recognizedUserIds">The snowflake identifiers of any recognized users.</param>
    /// <returns>The result of processing the welcome message.</returns>
    public unsafe DaveWelcomeResult ProcessWelcome(
        ReadOnlyMemory<byte> welcome,
        ICollection<ulong> recognizedUserIds
    )
    {
        lock (_lock)
        {
            this.ThrowIfNotAlive();

            using var ids = Utils.GetIds(recognizedUserIds);

            fixed (byte* welcomePtr = welcome.Span)
            {
                return new(
                    libdave.SessionProcessWelcome(
                        UnderlyingHandle,
                        welcomePtr,
                        welcome.Length,
                        ids.Pointer,
                        (nuint)ids.Length
                    )
                );
            }
        }
    }

    /// <summary>
    ///     Gets the sessions marshalled key package.
    /// </summary>
    /// <returns>The marshalled key package.</returns>
    public unsafe DaveAllocatedSpan<byte> GetMarshalledKeyPackage()
    {
        lock (_lock)
        {
            this.ThrowIfNotAlive();

            byte* ptr;
            nint length;

            libdave.SessionGetMarshalledKeyPackage(
                UnderlyingHandle,
                &ptr,
                &length
            );

            return new(ptr, (int)length);
        }
    }

    /// <summary>
    ///     Gets the key ratchet for a user based on their snowflake identifier.
    /// </summary>
    /// <param name="userId">The snowflake identifier of the user.</param>
    /// <returns>The key ratchet for the given user.</returns>
    public unsafe DaveKeyRatchet GetKeyRatchet(ulong userId)
    {
        lock (_lock)
        {
            this.ThrowIfNotAlive();

            using var strHandle = Utils.ToCString(userId, out _);

            return new(
                libdave.SessionGetKeyRatchet(
                    UnderlyingHandle,
                    (byte*)strHandle.Pointer
                )
            );
        }
    }

    /// <summary>
    ///     Gets a users pairwise fingerprint.
    /// </summary>
    /// <param name="userId">The users snowflake identifier.</param>
    /// <param name="protocolVersion">The current protocol version.</param>
    /// <param name="token">A <see cref="CancellationToken"/> used to cancel the asynchronous operation.</param>
    /// <returns>
    ///     A task representing the asynchronous operation of getting a users pairwise fingerprint. The result of
    ///     the task is the fingerprint.
    /// </returns>
    public async Task<ReadOnlyMemory<byte>> GetPairwiseFingerprintAsync(
        ulong userId,
        ushort? protocolVersion = null,
        CancellationToken token = default
    )
    {
        token.ThrowIfCancellationRequested();
        FingerprintRequest request;
        ushort version;
        lock (_lock)
        {
            this.ThrowIfNotAlive();
            token.ThrowIfCancellationRequested();
            version = protocolVersion ?? libdave.SessionGetProtocolVersion(UnderlyingHandle);
            request = new FingerprintRequest(userId, token, CompleteFingerprint);
            _pendingFingerprints++;
            // libdave copies the current session/roster into independent work
            // during this synchronous call. Protect that snapshot from Reset,
            // ProcessCommit and Dispose, then release the lock before awaiting.
            // Cancellation cannot cancel libdave's detached worker.
            try
            {
                unsafe
                {
                    libdave.SessionGetPairwiseFingerprint(
                        UnderlyingHandle,
                        version,
                        (byte*)request.UserIdAddress,
                        (PairwiseFingerprintCallback)Marshal.GetFunctionPointerForDelegate<NativePairwiseFingerprintDelegate>(FingerprintCallback),
                        (void*)request.NativeContext
                    );
                }
            }
            catch (Exception error) { request.FailStart(error); }
            finally { request.EndStart(); }
        }
        return await request.Task.ConfigureAwait(false);
    }

    private static unsafe void ReceiveFingerprint(byte* pointer, nuint length, void* context)
    {
        FingerprintRequest? request = null;
        try
        {
            request = FingerprintRequest.FromNativeContext((IntPtr)context);
            var size = checked((int)length);
            if (pointer == null && size != 0) throw new InvalidOperationException("The native fingerprint has a null data pointer.");
            request.Complete(new ReadOnlySpan<byte>(pointer, size));
        }
        catch (Exception error) { request?.FailResult(error); }
        finally
        {
            // Managed exceptions must never cross a reverse-P/Invoke boundary,
            // including a deferred session-destruction failure during cleanup.
            try { request?.EndCallback(); }
            catch (Exception error) { request?.FailResult(error); }
        }
    }

    private void CompleteFingerprint()
    {
        lock (_lock)
        {
            _pendingFingerprints--;
            if (_pendingFingerprints == 0 && _disposeRequested)
                libdave.SessionDestroy(UnderlyingHandle);
        }
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        lock (_lock)
        {
            if (!IsAlive) return;
            IsAlive = false;
            _disposeRequested = true;
            if (_pendingFingerprints == 0)
                libdave.SessionDestroy(UnderlyingHandle);
        }
    }

    // This managed lifetime state is deliberately separate from native dispatch
    // so synchronous callbacks, cancellation and late callbacks can be tested
    // without loading libdave or manufacturing a native session handle.
    internal sealed class FingerprintRequest
    {
        private readonly object _gate = new();
        private readonly TaskCompletionSource<ReadOnlyMemory<byte>> _result = new(TaskCreationOptions.RunContinuationsAsynchronously);
        private readonly Action _completed;
        private CancellationTokenRegistration _cancellation;
        private GCHandle _selfRoot;
        private GCHandle _userIdPin;
        private bool _startFinished;
        private bool _callbackFinished;
        private bool _released;

        internal FingerprintRequest(ulong userId, CancellationToken token, Action completed)
        {
            _completed = completed;
            try
            {
                var userIdBytes = System.Text.Encoding.UTF8.GetBytes(userId.ToString(System.Globalization.CultureInfo.InvariantCulture) + "\0");
                _userIdPin = GCHandle.Alloc(userIdBytes, GCHandleType.Pinned);
                _selfRoot = GCHandle.Alloc(this);
                _cancellation = token.Register(() => _result.TrySetCanceled(token));
            }
            catch
            {
                if (_selfRoot.IsAllocated) _selfRoot.Free();
                if (_userIdPin.IsAllocated) _userIdPin.Free();
                throw;
            }
        }

        internal Task<ReadOnlyMemory<byte>> Task => _result.Task;
        internal IntPtr NativeContext => GCHandle.ToIntPtr(_selfRoot);
        internal IntPtr UserIdAddress => _userIdPin.AddrOfPinnedObject();
        internal bool IsReleased { get { lock (_gate) return _released; } }
        internal static FingerprintRequest FromNativeContext(IntPtr context)
            => (FingerprintRequest)GCHandle.FromIntPtr(context).Target!;
        internal void Complete(ReadOnlySpan<byte> bytes) => _result.TrySetResult(bytes.ToArray());
        internal void FailResult(Exception error) => _result.TrySetException(error);

        internal void FailStart(Exception error)
        {
            FailResult(error);
            EndCallback();
        }

        internal void EndStart()
        {
            lock (_gate) _startFinished = true;
            ReleaseWhenFinished();
        }

        internal void EndCallback()
        {
            lock (_gate) _callbackFinished = true;
            ReleaseWhenFinished();
        }

        private void ReleaseWhenFinished()
        {
            lock (_gate)
            {
                if (_released || !_startFinished || !_callbackFinished) return;
                _released = true;
            }
            _cancellation.Dispose();
            _userIdPin.Free();
            _selfRoot.Free();
            _completed();
        }
    }
}
