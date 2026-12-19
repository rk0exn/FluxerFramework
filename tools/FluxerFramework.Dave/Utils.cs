using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace FluxerFramework.LibDave;

/// <summary>
///     A class containing utilities related to <c>libdave</c>.
/// </summary>
internal static class Utils
{
    /// <summary>
    ///     The max size in bytes of a c-string for a snowflake identifier.
    /// </summary>
    public const int SnowflakeMaxCStringLength = 21;

    /// <summary>
    ///     Converts a snowflake to a C string.
    /// </summary>
    /// <param name="id">The snowflake to convert.</param>
    /// <param name="str">The span containing the C string of the snowflake.</param>
    /// <returns>A handle used to free the C string.</returns>
    /// <exception cref="InvalidOperationException">The ID couldn't be formatted.</exception>
    public static unsafe AllocHandle ToCString(ulong id, out ReadOnlySpan<byte> str)
    {
        var ptr = (byte*)NativeMemory.Alloc(SnowflakeMaxCStringLength);
        var span = new Span<byte>(ptr, SnowflakeMaxCStringLength);

        if (!id.TryFormat(span[..^1], out var sz))
        {
            NativeMemory.Free(ptr);
            throw new InvalidOperationException();
        }
        span[sz] = 0;

        str = new(ptr, sz);

        return new((IntPtr)ptr);
    }

    /// <summary>
    ///     Converts a collection of snowflake identifiers into the C-ABI format used by <c>libdave</c>.
    /// </summary>
    /// <param name="ids">The ids to convert.</param>
    /// <returns>The converted ids.</returns>
    public static unsafe IdsHandle GetIds(ICollection<ulong> ids)
    {
        ArgumentNullException.ThrowIfNull(ids);
        var snapshot = ids.ToArray();
        var arr = NativeMemory.AllocZeroed((nuint)snapshot.Length, (nuint)sizeof(nuint));
        var result = new Span<nuint>(arr, snapshot.Length);
        try
        {
            for (var i = 0; i < snapshot.Length; i++)
            {
                // Ownership of each C string transfers to the returned array owner.
                ToCString(snapshot[i], out var str);
                result[i] = (nuint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(str));
            }
            return new(arr, snapshot.Length);
        }
        catch
        {
            var partial = new IdsHandle(arr, snapshot.Length);
            partial.Dispose();
            throw;
        }
    }
}
