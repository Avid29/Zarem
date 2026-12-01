// Avishai Dernis 2026

namespace Zarem.Emulator.Machine.Memory;

/// <summary>
/// A class for a system handling physical and virtual memory in an <see cref="IComputer"/>.
/// </summary>
public sealed class HarvardMemorySystem : MemorySystemBase
{
    /// <summary>
    /// Initializes a new instance of the <see cref="HarvardMemorySystem"/> class.
    /// </summary>
    public HarvardMemorySystem(PhysicalBus dataBus, PhysicalBus instructionBus, IAddressTranslator translator)
    {
        Data = dataBus;
        Instruction = instructionBus;
        VirtualData = new VirtualMemorySystem(Data, translator);
        VirtualInstruction = new VirtualMemorySystem(Instruction, translator);
    }

    /// <inheritdoc/>
    public override PhysicalBus Data { get; }

    /// <inheritdoc/>
    public override IVirtualMemoryAccessor VirtualData { get; }

    /// <inheritdoc/>
    public override PhysicalBus Instruction { get; }

    /// <inheritdoc/>
    public override IVirtualMemoryAccessor VirtualInstruction { get; }
}
