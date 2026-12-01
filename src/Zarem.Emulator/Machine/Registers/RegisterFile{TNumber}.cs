// Avishai Dernis 2026

using System.Numerics;

namespace Zarem.Emulator.Machine.Registers;

/// <summary>
/// A register file.
/// </summary>
public class NumRegisterFile<TNumber> : RegisterFile<TNumber>, IRegisterFile
    where TNumber : unmanaged, IBinaryInteger<TNumber>, IUnsignedNumber<TNumber>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="NumRegisterFile{T}"/> class.
    /// </summary>
    public NumRegisterFile(int count) : base(count)
    {
    }

    /// <inheritdoc/>
    ulong IRegisterFile.this[int register]
    {
        get => ulong.CreateTruncating(this[register]);
        set => this[register] = TNumber.CreateTruncating(value);
    }
}
