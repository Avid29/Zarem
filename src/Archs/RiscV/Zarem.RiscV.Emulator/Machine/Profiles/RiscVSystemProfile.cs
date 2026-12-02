// Avishai Dernis 2026

using CommunityToolkit.Diagnostics;
using System;
using System.Collections.Generic;
using Zarem.Emulator.Config.Enums;
using Zarem.Emulator.Devices;
using Zarem.Emulator.Devices.Interfaces;
using Zarem.Emulator.Machine.CPU;
using Zarem.Emulator.Machine.Memory;
using Zarem.Emulator.Machine.Profiles;
using Zarem.Emulator.Models.Enums;
using Zarem.Models.Enums;
using Zarem.RiscV.Emulator.Config;
using Zarem.RiscV.Emulator.Interpret;
using Zarem.RiscV.Emulator.JIT;
using Zarem.RiscV.Models.Versioning.Enums;

namespace Zarem.RiscV.Emulator.Machine.Profiles;

/// <summary>
/// An interface for constructing a RISC-V CPU.
/// </summary>
public class RiscVSystemProfile : SystemProfileBase<RiscVComputer, IRiscVCpu>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RiscVSystemProfile"/> class.
    /// </summary>
    public RiscVSystemProfile(RiscVEmulatorConfig config)
    {
        Config = config;
    }

    /// <inheritdoc/>
    public override RiscVEmulatorConfig Config { get; }

    /// <inheritdoc/>
    public override MemoryArchitecture MemoryArchitecture
        => MemoryArchitecture.VonNeumann;

    /// <inheritdoc/>
    public override Endianness Endianness
        => Endianness.Little;

    /// <inheritdoc/>
    public override IRiscVCpu CreateCpu(RiscVComputer computer)
    {
        // Determine gpr size
        var gprType = Config.VersionInfo.Base switch
        {
            RiscVBaseVersion.RV32 => typeof(uint),
            RiscVBaseVersion.RV64 => typeof(ulong),
            RiscVBaseVersion.RV128 => typeof(UInt128),
            _ => throw new NotSupportedException()
        };

        // Determine float reg size
        var extensions = Config.VersionInfo.Extensions;
        var floatType = typeof(byte); // Sentinel type meaning no float extension

        if (extensions.Contains(RiscVExtensions.QuadrupleFloatingPoint)) floatType = typeof(UInt128);
        else if (extensions.Contains(RiscVExtensions.DoubleFloatingPoint)) floatType = typeof(ulong);
        else if (extensions.Contains(RiscVExtensions.SingleFloatingPoint)) floatType = typeof(uint);
        // Half should not be possible, since it should always require single. Best to be careful though
        else if (extensions.Contains(RiscVZExtensions.HalfPrecisionFloatingPoint)) floatType = typeof(ushort);

        // Determine the CPU implementation type
        var cpuType = Config.ExecutionMode switch
        {
            ExecutionMode.Interpret => typeof(RiscVInterpretCpu<,>),
            ExecutionMode.JustInTime => typeof(RiscVJitCpu<,>),
            _ => throw new NotImplementedException(),
        };

        // Construct the CPU
        var closedCpuType = cpuType.MakeGenericType(gprType, floatType);
        var cpu = (IRiscVCpu?)Activator.CreateInstance(closedCpuType, this);
        Guard.IsNotNull(cpu);
        return cpu;
    }

    /// <inheritdoc/>
    protected override IEnumerable<IDevice> MapDevices(MemoryMapper mapper, MemoryMapper? fetchMap = null)
    {
        // System RAM
        mapper.MapDevice(0x0000_0000, new RamDevice(0x1_0000_0000)); // TODO: Config ram size

        return mapper.Devices;
    }
}
