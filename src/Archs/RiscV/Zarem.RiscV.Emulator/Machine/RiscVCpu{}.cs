// Avishai Dernis 2026

using System.Numerics;
using Zarem.Emulator.Machine.CPU;
using Zarem.Emulator.Machine.Memory;
using Zarem.Emulator.Machine.Registers;
using Zarem.Models.Enums;
using Zarem.RiscV.Emulator.Config;
using Zarem.RiscV.Emulator.Machine.Enums;
using Zarem.RiscV.Emulator.Machine.Profiles;
using Zarem.RiscV.Emulator.Machine.Registers;
using Zarem.RiscV.Emulator.TrapHandlers;
using Zarem.RiscV.Models.Instructions;
using Zarem.RiscV.Models.Instructions.Enums.Registers;

namespace Zarem.RiscV.Emulator.Machine;

/// <summary>
/// A class representing a RISC-V CPU.
/// </summary>
public abstract class RiscVCpu<T> : CpuBase<T>, IRiscVCpu
    where T : unmanaged, IBinaryInteger<T>, IUnsignedNumber<T>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RiscVCpu{T, TFloat}"/> class.
    /// </summary>
    public RiscVCpu(RiscVSystemProfile profile)
    {
        Config = profile.Config;
        RegisterFile = new();
        Tlb = new RiscVTlb();
        Memory = new VonNeumannMemorySystem(profile.Bus, Tlb);
    }

    /// <inheritdoc/>
    public override string ArchitectureName => "RISC-V";

    /// <inheritdoc/>
    public override Endianness Endianness => Endianness.Little;

    /// <inheritdoc/>
    public RiscVEmulatorConfig Config { get; }

    /// <inheritdoc/>
    public override RiscVGPRegisterFile<T> RegisterFile { get; }

    /// <inheritdoc/>
    public abstract IFormattedRegisterFile? FloatRegisterFile { get; }

    /// <summary>
    /// Gets the translation look-aside buffer.
    /// </summary>
    public RiscVTlb Tlb { get; }

    /// <inheritdoc/>
    public override MemorySystemBase Memory { get; }

    /// <summary>
    /// Gets or sets the value of a general-purpose register on the processor.
    /// </summary>
    /// <param name="reg">The register to get or set.</param>
    /// <returns>The value of the register.</returns>
    public T this[RiscVGpRegister reg]
    {
        get => RegisterFile[(int)reg];
        set => RegisterFile[(int)reg] = value;
    }

    /// <inheritdoc/>
    ulong IRiscVCpu.this[RiscVGpRegister reg]
    {
        get => ulong.CreateTruncating(RegisterFile[(int)reg]);
        set => RegisterFile[(int)reg] = T.CreateTruncating(value);
    }

    /// <inheritdoc/>
    public abstract void Insert(RiscVInstruction instruction, out RiscVTrap trap);

    /// <summary>
    /// Handles a trap.
    /// </summary>
    protected void HandleTrap(RiscVTrap trap)
    {
        if (trap is RiscVTrap.None)
            return;

        // Breakpoints are handled by the debugger upon the trap occurring event
        // The host also handles every kind of trap if that's what the config specifies
        if (trap is RiscVTrap.Breakpoint && InvokeBreakpoint())
        {
            // Logic handled in InvokeBreakpoint
        }
        else
        {
            // The host handled the trap, do not emulate it
            // Breakpoints are always handled by the host
            Config.TrapHost?.HandleTrap(new RiscVTrapContext(this, (ulong)trap));
        }
    }
}
