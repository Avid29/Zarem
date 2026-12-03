// Avishai Dernis 2026

using CommunityToolkit.Diagnostics;
using System.Numerics;
using System.Runtime.CompilerServices;
using Zarem.Emulator.Machine.Memory;
using Zarem.Emulator.Models.Enums;

namespace Zarem.N64.Devices.RealitySignalProcessor.Memory;

/// <summary>
/// An <see cref="IAddressTranslator"/> for handling RSP memory mirroring.
/// </summary>
public class RspAddressTranslator<T> : IAddressTranslator
    where T : unmanaged, IBinaryInteger<T>, IUnsignedNumber<T>
{
    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ulong Translate(ulong virtualAddress)
    {
        if (TryTranslate(virtualAddress, out var pAddress) is MemoryAccessResult.Success)
            return pAddress;

        // TODO: Improve exception type/message
        return ThrowHelper.ThrowArgumentOutOfRangeException<ulong>();
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public MemoryAccessResult TryTranslate(ulong virtualAddress, out ulong address)
    {
        // RSP DMEM and IMEM both wrap at 4KB (0x0FFF) boundaries
        address = virtualAddress & 0x0FFF;
        return MemoryAccessResult.Success;
    }
}
