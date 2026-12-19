using System.Runtime.InteropServices;

namespace FluxerFramework.LibDave.Binding;

// These reverse-P/Invoke delegates match the Cdecl function-pointer aliases in
// libdave.cs. Their concrete types let NativeAOT generate callback stubs ahead of time.
[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
internal unsafe delegate void NativeLogSinkDelegate(LoggingSeverity severity, byte* file, int line, byte* message);

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
internal unsafe delegate void NativeMlsFailureDelegate(byte* source, byte* reason, void* userData);

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
internal unsafe delegate void NativePairwiseFingerprintDelegate(byte* fingerprint, nuint length, void* userData);
