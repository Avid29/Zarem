// Avishai Dernis 2025

using CommunityToolkit.Diagnostics;
using System;
using System.Collections.Generic;
using Zarem.Emulator.Devices.Interfaces;
using Zarem.Emulator.Machine;
using Zarem.Emulator.Machine.Memory;
using Zarem.Mips.Emulator.Config;
using Zarem.Mips.Emulator.Machine.CPU;
using Zarem.Mips.Emulator.Machine.Enums;
using Zarem.Mips.Emulator.Machine.Profiles;
using Zarem.Models;

namespace Zarem.Mips.Emulator.Machine;

/// <summary>
/// A class representing a computer system in the MIPS interpreter.
/// </summary>
public class MipsComputer : ComputerBase
{
    /// <summary>
    /// Initializes a new instance of the <see cref="MipsComputer"/> class.
    /// </summary>
    public MipsComputer(MipsSystemProfile profile) : base(profile)
    {
        // Construct the CPU
        Cpu = profile.CreateCpu(this);
        Cpu.ShutdownRequested += Processor_ShutdownRequested;

        // Map the system devices
        Devices = profile.MapDevices();
    }

    /// <inheritdoc/>
    public override MipsEmulatorConfig Config => Cpu.Config;

    /// <inheritdoc/>
    public override IMipsCpu Cpu { get; }

    /// <inheritdoc/>
    public override MemorySystemBase Memory => Cpu.Memory;

    /// <inheritdoc/>
    public override IEnumerable<IDevice> Devices { get; }

    /// <inheritdoc/>
    public override void Reset()
    {
    }

    /// <inheritdoc/>
    protected override void SetupUserSpaceMapping(Module module)
    {
        var c0 = Cpu.ControlCoProcessor;
        Guard.IsNotNull(c0);

        // Force the CPU status register into User Mode privileges instantly
        c0.PrivilegeMode = PrivilegeMode.User;

        // Iterate through the module's requirements or iterate a block allocations 
        // pattern matching the exact sizes of text/data/stack sections into the CPU's TLB.
        int i = 0;
        foreach (var section in module.Sections.Values)
        {
            ulong startVAddr = section.VirtualAddress;
            ulong size = (ulong)section.Stream.Length;

            // Write the required Tlb entries matching 'startVAddr' to back 
            // this specific segment with physical memory frames...
            i += c0.Tlb.InitilizeSegment(i, startVAddr, size);
        }

        // Also inject mappings dedicated to the Stack segment framework (near 0x7FFF_8000)
        c0.Tlb.InitilizeSegment(i, 0x7FFF_0000, 0x8000);
    }

    private void Processor_ShutdownRequested(object? sender, EventArgs e)
    {
        Cpu.ShutdownRequested -= Processor_ShutdownRequested;
        RequestShutdown();
    }
}
