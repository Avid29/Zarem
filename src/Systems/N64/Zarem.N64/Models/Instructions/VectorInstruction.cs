// Avishai Dernis 2026

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Zarem.Helpers;
using Zarem.Mips.Models.Instructions;
using Zarem.Mips.Models.Instructions.Enums.Operations;
using Zarem.Models.Interface;
using Zarem.N64.Models.Instructions.Enums;

namespace Zarem.N64.Models.Instructions;

/// <summary>
/// A struct representing an RSP Vector CoProcessor instruction.
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 4)]
public unsafe struct VectorInstruction : IInstruction
{
    private const int REG_BIT_SIZE = 5;
    private const int ELEMENT_BIT_SIZE = 4;

    private const int FUNCTION_BIT_OFFSET = 0;
    private const int VD_BIT_OFFSET = 6;
    private const int VS_BIT_OFFSET = 11;
    private const int VT_BIT_OFFSET = 16;
    private const int ELEMENT_BIT_OFFSET = 21;
    private const int CO_BIT_OFFSET = 25;
    private const int OPCODE_BIT_OFFSET = 26;
    private const int OPCODE_BIT_SIZE = 6;

    [FieldOffset(0)]
    private uint _inst;
    /// <summary>
    /// Gets the instruction's operation code.
    /// </summary>
    public MipsOpCode OpCode
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        readonly get => (MipsOpCode)BitField.GetField(_inst, OPCODE_BIT_SIZE, OPCODE_BIT_OFFSET);
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal set => BitField.SetField(ref _inst, OPCODE_BIT_SIZE, OPCODE_BIT_OFFSET, (uint)value);
    }

    /// <summary>
    /// Gets or sets the CO (Coprocessor Operation) bit (Bit 25). 
    /// For vector computational instructions, this is typically set to 1.
    /// </summary>
    public bool IsVectorComputational
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        readonly get => BitField.GetField(_inst, 1, CO_BIT_OFFSET) != 0;
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal set => BitField.SetField(ref _inst, 1, CO_BIT_OFFSET, value ? 1u : 0u);
    }

    /// <summary>
    /// Gets or sets the element specifier / broadcast index (Bits 24..21).
    /// </summary>
    public byte Element
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        readonly get => (byte)BitField.GetField(_inst, ELEMENT_BIT_SIZE, ELEMENT_BIT_OFFSET);
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal set => BitField.SetField(ref _inst, ELEMENT_BIT_SIZE, ELEMENT_BIT_OFFSET, value & 0x0Fu);
    }

    /// <summary>
    /// Gets or sets the VT source vector register (Bits 20..16).
    /// </summary>
    public RspVectorRegister VT
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        readonly get => (RspVectorRegister)BitField.GetField(_inst, REG_BIT_SIZE, VT_BIT_OFFSET);
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal set => BitField.SetField(ref _inst, REG_BIT_SIZE, VT_BIT_OFFSET, (uint)value);
    }

    /// <summary>
    /// Gets or sets the VS source vector register (Bits 15..11).
    /// </summary>
    public RspVectorRegister VS
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        readonly get => (RspVectorRegister)BitField.GetField(_inst, REG_BIT_SIZE, VS_BIT_OFFSET);
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal set => BitField.SetField(ref _inst, REG_BIT_SIZE, VS_BIT_OFFSET, (uint)value);
    }

    /// <summary>
    /// Gets or sets the VD destination vector register (Bits 10..6).
    /// </summary>
    public RspVectorRegister VD
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        readonly get => (RspVectorRegister)BitField.GetField(_inst, REG_BIT_SIZE, VD_BIT_OFFSET);
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal set => BitField.SetField(ref _inst, REG_BIT_SIZE, VD_BIT_OFFSET, (uint)value);
    }

    /// <summary>
    /// Gets or sets the function code (Bits 5..0).
    /// </summary>
    public RspVectorFunction FunctionCode
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        readonly get => (RspVectorFunction)BitField.GetField(_inst, 6, FUNCTION_BIT_OFFSET);
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal set => BitField.SetField(ref _inst, 6, FUNCTION_BIT_OFFSET, (uint)value);
    }

    /// <inheritdoc/>
    public readonly int Length => sizeof(VectorInstruction);

    /// <summary>
    /// Casts a <see cref="uint"/> to a <see cref="VectorInstruction"/>.
    /// </summary>
    public static explicit operator VectorInstruction(uint value) => Unsafe.BitCast<uint, VectorInstruction>(value);

    /// <summary>
    /// Casts a <see cref="VectorInstruction"/> to a <see cref="uint"/>.
    /// </summary>
    public static explicit operator uint(VectorInstruction value) => Unsafe.BitCast<VectorInstruction, uint>(value);

    /// <summary>
    /// Casts an <see cref="MipsInstruction"/> to a <see cref="VectorInstruction"/>.
    /// </summary>
    public static implicit operator VectorInstruction(MipsInstruction value) => Unsafe.BitCast<MipsInstruction, VectorInstruction>(value);

    /// <summary>
    /// Casts a <see cref="VectorInstruction"/> to a <see cref="MipsInstruction"/>.
    /// </summary>
    public static implicit operator MipsInstruction(VectorInstruction value) => Unsafe.BitCast<VectorInstruction, MipsInstruction>(value);
}
