// Avishai Dernis 2026

namespace Zarem.Emulator.Machine.Registers;

/// <summary>
/// An interface for accessing an <see cref="NumRegisterFile{T}"/>.
/// </summary>
public unsafe interface IRegisterFile<T> : IRegisterFile
    where T : unmanaged
{
    /// <summary>
    /// Gets an unsafe point to the registers
    /// </summary>
    public T* Regs { get; }
}
