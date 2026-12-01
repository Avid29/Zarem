// Avishai Dernis 2026

namespace Zarem.Emulator.Machine.Memory;

/// <summary>
/// A class for a system handling physical and virtual memory in an <see cref="IComputer"/>.
/// </summary>
public sealed class VonNeumannMemorySystem : MemorySystemBase
{
    /// <summary>
    /// Initializes a new instance of the <see cref="VonNeumannMemorySystem"/> class.
    /// </summary>
    public VonNeumannMemorySystem(PhysicalBus bus, IAddressTranslator translator)
    {
        Data = bus;
        VirtualData = new VirtualMemorySystem(bus, translator);
    }

    /// <inheritdoc/>
    public override PhysicalBus Data { get; }

    /// <inheritdoc/>
    public override IVirtualMemoryAccessor VirtualData { get; }

    /// <inheritdoc/>
    public override PhysicalBus Instruction => Data;

    /// <inheritdoc/>
    public override IVirtualMemoryAccessor VirtualInstruction => VirtualData;
}
