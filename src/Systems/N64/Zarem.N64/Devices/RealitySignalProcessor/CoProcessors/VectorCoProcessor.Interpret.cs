// Avishai Dernis 2026

using System;
using System.Numerics;
using Zarem.Emulator.JIT;
using Zarem.Emulator.JIT.Compilers;
using Zarem.Emulator.Machine.CoProcessors;
using Zarem.Mips.Emulator.Interpret;
using Zarem.Mips.Emulator.Machine.CoProcessors;
using Zarem.Mips.Emulator.Machine.Enums;
using Zarem.Mips.Models.Instructions;
using Zarem.Mips.Models.Instructions.Enums.Registers;
using Zarem.N64.Models.Instructions;

namespace Zarem.N64.Devices.RealitySignalProcessor.CoProcessors;

/// <summary>
/// The Vector Unit (VU) for for the N64 <see cref="N64RealitySignalProcessor"/>.
/// </summary>
public partial class VectorCoProcessor<T> : IMipsCoProcessor<T>
    where T : unmanaged, IBinaryInteger<T>, IUnsignedNumber<T>
{
    /// <summary>
    /// An <see cref="ICoProcessor{T}.ICoExecutor{TInstruction,TExecution,TRegister, TTrap}"/> for an interpreted MIPS vu.
    /// </summary>
    protected class VectorInterpretedExecutor : ICoProcessor<T>.ICoExecutor<MipsInstruction, MipsExecution<T>, MipsGpRegister, MipsTrap>
    {
        private readonly VectorCoProcessor<T> _vu;

        /// <summary>
        /// Initializes a new instance of the <see cref="VectorInterpretedExecutor"/> class.
        /// </summary>
        public VectorInterpretedExecutor(VectorCoProcessor<T> vu)
        {
            _vu = vu;
        }

        /// <inheritdoc/>
        public JitChildCompiler<T>? JitChildCompiler => null;

        /// <inheritdoc/>
        public bool CompileInstruction(JitBlockContext<T, MipsGpRegister, MipsTrap> context, MipsInstruction instruction, T pc)
            => throw new NotImplementedException();

        /// <inheritdoc/>
        public MipsTrap Execute(MipsInstruction instruction, out MipsExecution<T> execution)
        {
            //var vInstruction = (VectorInstruction)instruction;
            execution = default;
            return MipsTrap.ReservedInstruction;
        }
    }
}
