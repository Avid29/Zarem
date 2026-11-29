// Avishai Dernis 2026

using System;
using Zarem.Emulator.Devices.Interfaces;
using Zarem.Emulator.Devices.MemoryBacking;

namespace Zarem.N64.Devices.RealitySignalProcessor.Memory;

/// <summary>
/// A RAM device for the <see cref="N64RealitySignalProcessor"/>.
/// </summary>
public class RspMemory : IBusDeviceDirect
{   
    private readonly bool _isData;

    /// <summary>
    /// Initializes a new instance of the <see cref="RspMemory"/> class.
    /// </summary>
    public RspMemory(ulong size, bool isData)
    {
        MemoryStore = new FlatMemoryStore(size);
        _isData = isData;
    }

    /// <inheritdoc/>
    public string Name => _isData ? "RSP - DMem" : "RSP - IMem";

    /// <inheritdoc/>
    public ulong BusRangeSize => MemoryStore.Size;

    /// <summary>
    /// Gets the underlying <see cref="IMemoryBackingStore"/>.
    /// </summary>
    public FlatMemoryStore MemoryStore { get; }

    /// <inheritdoc/>
    public unsafe byte* GetPointer(ulong offset)
        => MemoryStore.GetPointer(offset);

    /// <inheritdoc/>
    public void Read(ulong offset, Span<byte> destination)
        => MemoryStore.Read(offset, destination);

    /// <inheritdoc/>
    public void Write(ulong offset, ReadOnlySpan<byte> source)
        => MemoryStore.Write(offset, source);

    /// <inheritdoc/>
    public void Dispose() => MemoryStore.Dispose();
}
