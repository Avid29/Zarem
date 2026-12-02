// Avishai Dernis 2026

using Zarem.Emulator.Machine.CPU;

namespace Zarem.Emulator.Machine.Profiles;

/// <summary>
/// A base class for handling initialization of a computer.
/// </summary>
public abstract class SystemProfileBase<TCpu> : SystemProfileBase
    where TCpu : ICpu
{
    /// <summary>
    /// Initializes the <typeparamref name="TCpu"/> for an emulation system.
    /// </summary>
    public abstract TCpu CreateCpu();
}
