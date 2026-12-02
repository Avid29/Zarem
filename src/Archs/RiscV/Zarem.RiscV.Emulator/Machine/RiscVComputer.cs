// Avishai Dernis 2026

using System;
using System.Collections.Generic;
using Zarem.Emulator.Devices.Interfaces;
using Zarem.Emulator.Machine;
using Zarem.Emulator.Machine.Memory;
using Zarem.RiscV.Emulator.Config;
using Zarem.RiscV.Emulator.Machine.Profiles;

namespace Zarem.RiscV.Emulator.Machine;

/// <summary>
/// A class representing a computer system in the RISC-V interpreter.
/// </summary>
public sealed class RiscVComputer : ComputerBase
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RiscVComputer"/> class.
    /// </summary>
    public RiscVComputer(RiscVSystemProfile profile) : base(profile)
    {
        // Construct the CPU
        Cpu = profile.CreateCpu(this);
        Cpu.ShutdownRequested += Processor_ShutdownRequested;

        // Map the system devices
        Devices = profile.MapDevices();
    }

    /// <inheritdoc/>
    public override RiscVEmulatorConfig Config => Cpu.Config;

    /// <inheritdoc/>
    public override IRiscVCpu Cpu { get; }

    /// <inheritdoc/>
    public override MemorySystemBase Memory => Cpu.Memory;

    /// <inheritdoc/>
    public override IEnumerable<IDevice> Devices { get; }

    /// <inheritdoc/>
    public override void Reset()
    {
    }

    private void Processor_ShutdownRequested(object? sender, EventArgs e)
    {
        Cpu.ShutdownRequested -= Processor_ShutdownRequested;
        RequestShutdown();
    }
}
