// Avishai Dernis 2026

using System.Collections.Generic;
using Zarem.Emulator.Config;
using Zarem.Emulator.Devices.Interfaces;
using Zarem.Emulator.Machine.Memory;
using Zarem.Emulator.Models.Enums;
using Zarem.Models.Enums;

namespace Zarem.Emulator.Machine.Profiles;

/// <summary>
/// A base class for handling initialization of a computer.
/// </summary>
public abstract class SystemProfileBase
{
    private readonly MemoryMapper _mapper;
    private readonly MemoryMapper? _fetchMapper;

    /// <summary>
    /// Initializes a new instance of the <see cref="SystemProfileBase"/>
    /// </summary>
    public SystemProfileBase()
    {
        _mapper = new MemoryMapper();
        Bus = new PhysicalBus(_mapper, Endianness);

        if (MemoryArchitecture == MemoryArchitecture.Harvard)
        {
            _fetchMapper = new MemoryMapper();
            FetchBus = new PhysicalBus(_fetchMapper, Endianness);
        }
        else
        {
            FetchBus = Bus;
        }
    }

    /// <summary>
    /// Gets the boot address of the CPU.
    /// </summary>
    public virtual ulong BootAddress => 0xBFC0_0000;

    /// <summary>
    /// Gets the system configuration.
    /// </summary>
    public abstract EmulatorConfig Config { get; }

    /// <summary>
    /// Gets the type of <see cref="MemoryArchitecture"/> for the system.
    /// </summary>
    public abstract MemoryArchitecture MemoryArchitecture { get; }

    /// <summary>
    /// Gets the type of <see cref="Endianness"/> for the system.
    /// </summary>
    public abstract Endianness Endianness { get; }

    /// <summary>
    /// Gets the system bus (or data bus for <see cref="MemoryArchitecture.Harvard"/> architecture).
    /// </summary>
    public PhysicalBus Bus { get; }

    /// <summary>
    /// Gets the bus used to fetch instructions.
    /// </summary>
    /// <remarks>
    /// This bus is only used for <see cref="MemoryArchitecture.Harvard"/> architecture. For other architectures, it will be the same as <see cref="Bus"/>.
    /// </remarks>
    public PhysicalBus FetchBus { get; }

    /// <inheritdoc cref="MapDevices(MemoryMapper, MemoryMapper?)"/>
    public IEnumerable<IDevice> MapDevices() => MapDevices(_mapper, _fetchMapper);

    /// <summary>
    /// Maps the devices to the <see cref="MemoryMapper"/> for an emulation system.
    /// </summary>
    /// <param name="mapper">The memory mapper to which devices will be mapped.</param>
    /// <param name="fetchMap">The memory mapper for instruction fetching (if applicable).</param>
    protected abstract IEnumerable<IDevice> MapDevices(MemoryMapper mapper, MemoryMapper? fetchMap = null);
}
