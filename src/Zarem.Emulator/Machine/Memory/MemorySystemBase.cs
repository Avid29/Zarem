// Avishai Dernis 2026

using System;
using System.IO;
using System.Numerics;
using Zarem.Emulator.Models.Enums;

namespace Zarem.Emulator.Machine.Memory;

/// <summary>
/// A class for a system handling physical and virtual memory in an <see cref="IComputer"/>.
/// </summary>
public abstract class MemorySystemBase : IMemorySystem
{
    /// <summary>
    /// Initializes a new instance of the <see cref="HarvardMemorySystem"/> class.
    /// </summary>
    public MemorySystemBase()
    {
    }

    /// <inheritdoc/>
    public abstract PhysicalBus Data { get; }

    /// <inheritdoc/>
    public abstract IVirtualMemoryAccessor VirtualData { get; }

    /// <inheritdoc/>
    public abstract PhysicalBus Instruction { get; }

    /// <inheritdoc/>
    public abstract IVirtualMemoryAccessor VirtualInstruction { get; }

    /// <inheritdoc/>
    public MemoryAccessResult TryRead<T>(ulong address, out T value)
        where T : unmanaged, IBinaryNumber<T>
        => VirtualData.TryRead(address, out value);

    /// <inheritdoc/>
    public T Read<T>(ulong address)
        where T : unmanaged, IBinaryNumber<T>
        => VirtualData.Read<T>(address);

    /// <inheritdoc/>
    public MemoryAccessResult TryRead(ulong address, Span<byte> buffer)
        => VirtualData.TryRead(address, buffer);

    /// <inheritdoc/>
    public void Read(ulong address, Span<byte> buffer)
        => VirtualData.Read(address, buffer);

    /// <inheritdoc/>
    public MemoryAccessResult TryWrite<T>(ulong address, T value)
        where T : unmanaged, IBinaryNumber<T>
        => VirtualData.TryWrite(address, value);

    /// <inheritdoc/>
    public void Write<T>(ulong address, T value)
        where T : unmanaged, IBinaryNumber<T>
        => VirtualData.Write(address, value);

    /// <inheritdoc/>
    public MemoryAccessResult TryWrite(ulong address, ReadOnlySpan<byte> buffer)
        => VirtualData.TryWrite(address, buffer);

    /// <inheritdoc/>
    public void Write(ulong address, ReadOnlySpan<byte> buffer)
        => VirtualData.Write(address, buffer);

    /// <inheritdoc/>
    public Stream AsStream() => VirtualData.AsStream();
}
