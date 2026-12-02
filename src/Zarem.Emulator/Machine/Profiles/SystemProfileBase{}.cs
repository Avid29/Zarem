// Avishai Dernis 2026

using Zarem.Emulator.Machine.CPU;

namespace Zarem.Emulator.Machine.Profiles;

/// <summary>
/// A base class for handling initialization of a computer.
/// </summary>
public abstract class SystemProfileBase<TComputer, TCpu> : SystemProfileBase
    where TComputer : ComputerBase
    where TCpu : ICpu
{
    /// <summary>
    /// Initializes the <typeparamref name="TCpu"/> for an emulation system.
    /// </summary>
    public abstract TCpu CreateCpu(TComputer computer);
}
