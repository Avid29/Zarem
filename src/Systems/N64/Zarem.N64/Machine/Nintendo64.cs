// Avishai Dernis 2026

using CommunityToolkit.Diagnostics;
using System.Linq;
using Zarem.Emulator.Machine;
using Zarem.Mips.Emulator.Machine;
using Zarem.N64.Devices;
using Zarem.N64.Machine.Profiles;

namespace Zarem.N64.Machine;

/// <summary>
/// An N64 <see cref="ComputerBase"/>.
/// </summary>
public class Nintendo64 : MipsComputer
{
    private readonly N64CartridgeSlot _cartridgeSlot;

    /// <summary>
    /// Initializes a new instance of the <see cref="Nintendo64"/> class.
    /// </summary>
    public Nintendo64(N64SystemProfile profile) : base(profile)
    {
        _cartridgeSlot = Devices.OfType<N64CartridgeSlot>().FirstOrDefault() ??
            ThrowHelper.ThrowArgumentNullException<N64CartridgeSlot>("Cartridge slot device not found.");
    }

    /// <summary>
    /// Insert a z64 as a cartridge.
    /// </summary>
    public void InsertCartridge(string z64FilePath)
    {
        _cartridgeSlot.LoadCartridge(z64FilePath);
    }

    /// <summary>
    /// Ejects the current cartridge in the slot.
    /// </summary>
    public void EjectCartridge()
    {
        _cartridgeSlot.UnloadCartridge();
    }
}
