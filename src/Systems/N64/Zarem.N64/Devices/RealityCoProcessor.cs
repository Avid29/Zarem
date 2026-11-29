// Avishai Dernis 2026

using Silk.NET.Direct3D11;
using Silk.NET.DXGI;
using System;
using Zarem.Emulator.Config.Enums;
using Zarem.Emulator.Devices.Interfaces;
using Zarem.Emulator.Machine.Memory;
using Zarem.N64.Devices.Abstract;
using Zarem.N64.Devices.AudioInterface;
using Zarem.N64.Devices.MipsInterface;
using Zarem.N64.Devices.ParallelInterface;
using Zarem.N64.Devices.RamInterface;
using Zarem.N64.Devices.RealityDisplaceProcessor;
using Zarem.N64.Devices.RealitySignalProcessor;
using Zarem.N64.Devices.SerialInterface;
using Zarem.N64.Devices.VideoInterface;

namespace Zarem.N64.Devices;

/// <summary>
/// An <see cref="IBusDevice"/> implementation for the N64 reality coprocessor (rcp) graphics card.
/// </summary>
public class RealityCoProcessor : IBusDevice, IDXGraphicsDevice
{
#pragma warning disable CS1591

    public const ulong BusRangeBase = 0x0400_0000;

#pragma warning restore CS1591

    private readonly IRealityCoProcessorDevice[] _childDevices;

    /// <summary>
    /// Initializes a new instance of the <see cref="RealityCoProcessor"/> class.
    /// </summary>
    public RealityCoProcessor(PhysicalBus bus, ExecutionMode mode)
    {
        _childDevices =
        [
            new N64RealitySignalProcessor(bus, mode),
            new RealityDisplayProcessor(),
            new N64MipsInterface(),
            new N64VideoInterface(),
            new N64AudioInterface(),
            new N64ParallelInterface(bus),
            new N64RamInterface(),
            new N64SerialInterface(bus),
        ];
    }

    /// <inheritdoc/>
    public string Name => "Reality CoProcessor (RCP)";

    /// <inheritdoc/>
    public ulong BusRangeSize => 0x0100_0000;

    /// <inheritdoc/>
    public void Read(ulong offset, Span<byte> destination)
    {
        var childDevice = GetChildDevice(offset, out var deviceOffset);
        childDevice.Read(deviceOffset, destination);
    }

    /// <inheritdoc/>
    public void Write(ulong offset, ReadOnlySpan<byte> source)
    {
        var childDevice = GetChildDevice(offset, out var deviceOffset);
        childDevice.Write(deviceOffset, source);
    }

    /// <inheritdoc/>
    public unsafe void InitializeGraphics(ID3D11Device* device, IDXGISwapChain1* swapChain)
    {
        //_rdp.AttachGraphics(device, swapChain);
    }

    private IBusDevice GetChildDevice(ulong offset, out ulong deviceOffset)
    {
        // TODO: It's only iterating through 8 devices, but it wouldn't be hard to optimize this if needed.

        deviceOffset = 0;
        foreach (var device in _childDevices)
        {
            var deviceRelativeBase = device.BusRangeBase - RealityCoProcessor.BusRangeBase;
            if (offset >= deviceRelativeBase && offset < deviceRelativeBase + device.BusRangeSize)
            {
                deviceOffset = offset - deviceRelativeBase;
                return device;
            }
        }

        throw new ArgumentOutOfRangeException(nameof(offset), $"Offset {offset:X} is out of range for device {Name}");
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        foreach (var device in _childDevices)
            device.Dispose();
    }
}
