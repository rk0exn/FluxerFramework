using FluxerFramework.LibDave.Binding;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace FluxerFramework.LibDave;

/// <summary>
///     Represents a region of memory allocated by the <see cref="libdave"/> binding.
/// </summary>
/// <typeparam name="T">The underlying element type.</typeparam>
public unsafe struct DaveAllocatedSpan<T> : IDisposable
    where T : unmanaged
{
    /// <summary>
    ///     Gets an element in this span at the specified index.
    /// </summary>
    /// <param name="index">The index of the element to get.</param>
    /// <exception cref="IndexOutOfRangeException">The index is out of bounds.</exception>
    public ref readonly T this[int index]
    {
        get
        {
            if (index >= Length || index < 0) throw new IndexOutOfRangeException();

            if (IsNull) throw new NullReferenceException();

            return ref Unsafe.AsRef<T>(Unsafe.Add<T>((void*)Pointer, index));
        }
    }

    /// <summary>
    ///     Gets whether this span has any data.
    /// </summary>
    public bool HasData => !IsEmpty && !IsNull;

    /// <summary>
    ///     Gets whether the span is empty.
    /// </summary>
    public bool IsEmpty => Length is 0;

    /// <summary>
    ///     Gets whether the underlying pointer is null.
    /// </summary>
    public bool IsNull => Pointer is 0;

    /// <summary>
    ///     Creates a <see cref="ReadOnlySpan{T}"/> wrapping the underlying pointer.
    /// </summary>
    public ReadOnlySpan<T> AsSpan
    {
        get
        {
            if (IsNull) throw new NullReferenceException();

            return new((void*)Pointer, Length);
        }
    }

    /// <summary>
    ///     Copies this span to a new array.
    /// </summary>
    /// <returns>The array containing a copy of this spans content.</returns>
    public T[] ToArray() => AsSpan.ToArray();

    /// <summary>
    ///     Copies this span to a new <see cref="ReadOnlyMemory{T}"/>.
    /// </summary>
    /// <returns>The <see cref="ReadOnlyMemory{T}"/> containing a copy of this spans content.</returns>
    public ReadOnlyMemory<T> ToMemory() => new(ToArray(), 0, Length);

    /// <summary>
    ///     Gets the length of this span.
    /// </summary>
    public readonly int Length;

    private IntPtr _pointer;
    private Allocation? _allocation;
    private readonly IntPtr Pointer => _allocation?.Pointer ?? _pointer;

    /// <summary>
    ///     Constructs a new <see cref="DaveAllocatedSpan{T}"/>
    /// </summary>
    /// <param name="pointer">The pointer to the first element in the span.</param>
    /// <param name="length">The number of elements in the span.</param>
    public DaveAllocatedSpan(T* pointer, int length)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(length);
        _pointer = (IntPtr)pointer;
        Length = length;
        _allocation = pointer == null ? null : new Allocation(_pointer, managedAllocator: false);
    }

    private DaveAllocatedSpan(IntPtr pointer, int length, bool managedAllocator)
    {
        _pointer = pointer;
        Length = length;
        _allocation = new Allocation(pointer, managedAllocator);
    }

    /// <summary>Creates an independently owned copy, freed by the allocator that created it.</summary>
    public static DaveAllocatedSpan<T> CopyFrom(ReadOnlySpan<T> source)
    {
        var bytes = checked((nuint)source.Length * (nuint)sizeof(T));
        var pointer = (T*)NativeMemory.Alloc(bytes is 0 ? 1u : bytes);
        try
        {
            source.CopyTo(new Span<T>(pointer, source.Length));
            return new DaveAllocatedSpan<T>((IntPtr)pointer, source.Length, managedAllocator: true);
        }
        catch { NativeMemory.Free(pointer); throw; }
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        _allocation?.Dispose();
        _pointer = 0;
    }

    // Value-type copies share one release owner, so disposing two copies cannot double-free.
    private sealed class Allocation(IntPtr pointer, bool managedAllocator) : IDisposable
    {
        private IntPtr _pointer = pointer;
        internal IntPtr Pointer => Volatile.Read(ref _pointer);
        public void Dispose()
        {
            var value = Interlocked.Exchange(ref _pointer, 0);
            if (value is 0) return;
            if (managedAllocator) NativeMemory.Free((void*)value);
            else libdave.Free((void*)value);
        }
    }
}
