// Avishai Dernis 2026

using System.Collections.Generic;
using Zarem.Emulator.Devices.Interfaces;
using Zarem.Emulator.Machine.Memory;
using Zarem.Mips.Emulator.Machine.Profiles;
using Zarem.N64.Config;
using Zarem.N64.Devices;

namespace Zarem.N64.Machine.Profiles;

/// <summary>
/// A <see cref="MipsSystemProfile"/> for initializing an N64 system.
/// </summary>
public class N64SystemProfile : MipsSystemProfile
{
    /// <summary>
    /// Initializes a new instance of the <see cref="N64SystemProfile"/> class.
    /// </summary>
    public N64SystemProfile(N64EmulatorConfig config) : base(config)
    {
        Config = config;
    }

    /// <inheritdoc/>
    public override N64EmulatorConfig Config { get; }

    /// <inheritdoc/>
    protected override IEnumerable<IDevice> MapDevices(MemoryMapper mapper, MemoryMapper? fetchMap = null)
    {
        mapper.MapDevice(0x0000_0000, new RdramDevice(Config.HasExpansionPak));
        mapper.MapDevice(RealityCoProcessor.BusRangeBase, new RealityCoProcessor(Bus, Config.ExecutionMode));
        mapper.MapDevice(N64CartridgeSlot.BusRangeBase, new N64CartridgeSlot());
        mapper.MapDevice(N64PeripheralInterface.BusRangeBase, new N64PeripheralInterface(Config.BiosRomPath));

        return base.MapDevices(mapper, fetchMap);
    }
}
