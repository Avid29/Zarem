// Avishai Dernis 2026

using System.Collections.Generic;
using System.Numerics;
using Zarem.Emulator.Devices;
using Zarem.Emulator.Devices.Interfaces;
using Zarem.Emulator.Machine.Memory;
using Zarem.Emulator.Machine.Profiles;
using Zarem.Emulator.Machine.Registers;
using Zarem.Emulator.Models.Enums;
using Zarem.Mips.Emulator.Config;
using Zarem.Mips.Emulator.Machine.CoProcessors;
using Zarem.Mips.Emulator.Machine.CoProcessors.Control;
using Zarem.Mips.Emulator.Machine.CoProcessors.FloatingPoint;
using Zarem.Mips.Emulator.Machine.CPU;
using Zarem.Mips.Emulator.Machine.Memory;
using Zarem.Mips.Emulator.Machine.Registers;
using Zarem.Mips.Models.Versioning.Enums;
using Zarem.Models.Enums;

namespace Zarem.Mips.Emulator.Machine.Profiles;

/// <summary>
/// An interface for constructing a MIPS CPU.
/// </summary>
public class MipsSystemProfile : SystemProfileBase<IMipsCpu>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="MipsSystemProfile"/> class.
    /// </summary>
    public MipsSystemProfile(MipsEmulatorConfig config)
    {
        Config = config;
    }

    /// <inheritdoc/>
    public override ulong BootAddress => 0xBFC0_0000;

    /// <inheritdoc/>
    public override MipsEmulatorConfig Config { get; }

    /// <inheritdoc/>
    public override MemoryArchitecture MemoryArchitecture
        => MemoryArchitecture.VonNeumann;

    /// <inheritdoc/>
    public override Endianness Endianness
        => Endianness.Big;

    /// <inheritdoc/>
    public override IMipsCpu CreateCpu()
    {
        return Config.VersionInfo.Is64Bit
            ? new MipsCpu<ulong>(this)
            : new MipsCpu<uint>(this);
    }

    /// <inheritdoc/>
    protected override IEnumerable<IDevice> MapDevices(MemoryMapper mapper, MemoryMapper? fetchMap = null)
    {
        // System RAM
        mapper.MapDevice(0x0000_0000, new RamDevice(0x1_0000_0000)); // TODO: Config ram size

        return mapper.Devices;
    }

    /// <summary>
    /// Initializes the <see cref="RegisterFile{T}"/> for the CPU.
    /// </summary>
    public virtual MipsGPRegisterFile<T> CreateRegisterFile<T>()
        where T : unmanaged, IBinaryInteger<T>, IUnsignedNumber<T>
        => new(Config.VersionInfo);

    /// <summary>
    /// Initializes the co-processors for the CPU.
    /// </summary>
    public virtual IMipsCoProcessor<T>?[] CreateCoProcessors<T>(MipsCpu<T> cpu)
        where T : unmanaged, IBinaryInteger<T>, IUnsignedNumber<T>
    {
        var c0 = new ControlCoProcessor<T>(cpu);
        IMipsCoProcessor<T> fpu = Config.VersionInfo.Generation is >= MipsGeneration.MipsIII
                    ? new FloatCoProcessor<T, ulong>(cpu, c0)
                    : new FloatCoProcessor<T, uint>(cpu, c0);

        return [c0, fpu];
    }

    /// <summary>
    /// Initializes the <see cref="MemorySystemBase"/> for the CPU.
    /// </summary>
    public virtual MemorySystemBase CreateMemorySystem<T>(MipsCpu<T> cpu)
        where T : unmanaged, IBinaryInteger<T>, IUnsignedNumber<T>
        => new VonNeumannMemorySystem(Bus, new MipsAddressTranslator<T>(cpu.ControlCoProcessor));
}
