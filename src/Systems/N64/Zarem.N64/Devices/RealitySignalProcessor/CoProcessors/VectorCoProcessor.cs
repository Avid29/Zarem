// Avishai Dernis 2026

using CommunityToolkit.Diagnostics;
using System.Numerics;
using System.Runtime.Intrinsics;
using Zarem.Emulator.Config.Enums;
using Zarem.Emulator.Machine.CoProcessors;
using Zarem.Emulator.Machine.Registers;
using Zarem.Mips.Emulator.Interpret;
using Zarem.Mips.Emulator.Machine;
using Zarem.Mips.Emulator.Machine.CoProcessors;
using Zarem.Mips.Emulator.Machine.Enums;
using Zarem.Mips.Models.Instructions;
using Zarem.Mips.Models.Instructions.Enums.Registers;

namespace Zarem.N64.Devices.RealitySignalProcessor.CoProcessors;

/// <summary>
/// The Vector Unit (VU) for for the N64 <see cref="N64RealitySignalProcessor"/>.
/// </summary>
public partial class VectorCoProcessor<T> : IMipsCoProcessor<T>
    where T : unmanaged, IBinaryInteger<T>, IUnsignedNumber<T>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="VectorCoProcessor{T}"/> class.
    /// </summary>
    public VectorCoProcessor(MipsCpu<T> cpu)
    {
        Executor = cpu.Config.ExecutionMode switch
        {
            ExecutionMode.JustInTime => ThrowHelper.ThrowNotSupportedException< ICoProcessor<T>.ICoExecutor<MipsInstruction, MipsExecution<T>, MipsGpRegister, MipsTrap>>(),
            _ => ThrowHelper.ThrowArgumentException<ICoProcessor<T>.ICoExecutor<MipsInstruction, MipsExecution<T>, MipsGpRegister, MipsTrap>>(),
        };
    }

    /// <inheritdoc/>
    public ICoProcessor<T>.ICoExecutor<MipsInstruction, MipsExecution<T>, MipsGpRegister, MipsTrap> Executor { get; }

    /// <summary>
    /// Gets or sets the register file for the 
    /// </summary>
    public RegisterFile<Vector128<ushort>> RegisterFile { get; }
}
