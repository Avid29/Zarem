// Avishai Dernis 2026

namespace Zarem.Emulator.Machine.Memory;

/// <summary>
/// An interface for a computer's memory system.
/// </summary>
public interface IMemorySystem : IMemoryAccessor
{
    /// <summary>
    /// Gets the data memory <see cref="PhysicalBus"/>.
    /// </summary>
    PhysicalBus Data { get; }

    /// <summary>
    /// Gets the virtual data memory <see cref="IVirtualMemoryAccessor"/>.
    /// </summary>
    IVirtualMemoryAccessor VirtualData { get; }

    /// <summary>
    /// Gets the instruction memory <see cref="PhysicalBus"/>.
    /// </summary>
    PhysicalBus Instruction { get; }

    /// <summary>
    /// Gets the virtual instruction memory <see cref="IVirtualMemoryAccessor"/>.
    /// </summary>
    IVirtualMemoryAccessor VirtualInstruction { get; }
}
