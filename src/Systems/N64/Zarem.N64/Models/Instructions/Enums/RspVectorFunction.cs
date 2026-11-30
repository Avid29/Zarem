// Avishai Dernis 2026

namespace Zarem.N64.Models.Instructions.Enums;

/// <summary>
/// An enum for vector instruction function codes.
/// </summary>
public enum RspVectorFunction : byte
{
#pragma warning disable CS1591
    VectorMultiplyFractional = 0x00,
    VectorMultiplyUnsigned = 0x01,
    VectorMultiplyLow = 0x04,
    VectorMultiplyMid = 0x05,
    VectorMultiplyNegated = 0x06, // Also known as Vector Multiply Low/Negated (VMUDN)
    VectorMultiplyHigh = 0x07,
    VectorAccumulateFractional = 0x08,
    VectorAccumulateUnsigned = 0x09,
    VectorAccumulateMultiplyLow = 0x0C,
    VectorAccumulateMultiplyMid = 0x0D,
    VectorAccumulateMultiplyNegated = 0x0E,
    VectorAccumulateMultiplyHigh = 0x0F,
    VectorAdd = 0x10,
    VectorAbsolute = 0x13,
    VectorAddWithCarry = 0x14,
    VectorAccumulatorRead = 0x1D,
    VectorAnd = 0x28,
    VectorNAnd = 0x29,
    VectorOr = 0x2A,
    VectorNOr = 0x2B,
    VectorXor = 0x2C,
    VectorNXor = 0x2D,
#pragma warning restore CS1591
}
