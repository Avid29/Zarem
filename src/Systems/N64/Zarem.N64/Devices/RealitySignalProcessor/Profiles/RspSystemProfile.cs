// Avishai Dernis 2026

using CommunityToolkit.Diagnostics;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using Zarem.Emulator.Devices.Interfaces;
using Zarem.Emulator.Machine.Memory;
using Zarem.Emulator.Models.Enums;
using Zarem.Mips.Emulator.Config;
using Zarem.Mips.Emulator.Machine;
using Zarem.Mips.Emulator.Machine.CoProcessors;
using Zarem.Mips.Emulator.Machine.CoProcessors.Control;
using Zarem.Mips.Emulator.Machine.Profiles;
using Zarem.Mips.Emulator.Machine.Registers;
using Zarem.N64.Devices.RealitySignalProcessor.CoProcessors;
using Zarem.N64.Devices.RealitySignalProcessor.Memory;

namespace Zarem.N64.Devices.RealitySignalProcessor.Profiles;

/// <summary>
/// A <see cref="MipsSystemProfile"/> implementation for the RSP.
/// </summary>
public class RspSystemProfile : MipsSystemProfile
{
    private readonly RspMemory _data;
    private readonly RspMemory _text;

    /// <summary>
    /// Initializes a new instance of the <see cref="RspSystemProfile"/>
    /// </summary>
    public RspSystemProfile(MipsEmulatorConfig config, RspMemory data, RspMemory text) : base(config)
    {
        _data = data;
        _text = text;
    }

    /// <inheritdoc/>
    public override ulong BootAddress => 0;

    /// <inheritdoc/>
    public override MemoryArchitecture MemoryArchitecture
        => MemoryArchitecture.Harvard;

    /// <inheritdoc/>
    public override MipsGPRegisterFile<T> CreateRegisterFile<T>()
        => new(false);

    /// <inheritdoc/>
    public override IMipsCoProcessor<T>?[] CreateCoProcessors<T>(MipsCpu<T> cpu)
    {
        // TODO: Custom RSP c0 implementation
        var c0 = new ControlCoProcessor<T>(cpu);
        var vu = new VectorCoProcessor<T>(cpu);
        return [c0, null, vu];
    }

    /// <inheritdoc/>
    protected override IEnumerable<IDevice> MapDevices(MemoryMapper mapper, MemoryMapper? fetchMap = null)
    {
        Guard.IsNotNull(fetchMap);

        mapper.MapDevice(0, _data);
        fetchMap.MapDevice(0, _text);

        return mapper.Devices.Union(fetchMap.Devices);
    }

    /// <inheritdoc/>
    public override MemorySystemBase CreateMemorySystem<T>(MipsCpu<T> cpu)
    {
        var translator = new RspAddressTranslator<T>();
        return new HarvardMemorySystem(Bus, FetchBus, translator, translator);
    }
}
