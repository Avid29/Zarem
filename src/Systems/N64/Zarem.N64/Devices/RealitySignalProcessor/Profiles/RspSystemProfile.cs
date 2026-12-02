// Avishai Dernis 2026

using Zarem.Mips.Emulator.Config;
using Zarem.Mips.Emulator.Machine.Profiles;

namespace Zarem.N64.Devices.RealitySignalProcessor.Profiles;

/// <summary>
/// 
/// </summary>
public class RspSystemProfile : MipsSystemProfile
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RspSystemProfile"/>
    /// </summary>
    public RspSystemProfile(MipsEmulatorConfig config) : base(config)
    {
    }
}
