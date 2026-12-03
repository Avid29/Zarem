// Avishai Dernis 2026

using System;
using Zarem.Attributes;
using Zarem.Descriptors;
using Zarem.Emulator.Machine;
using Zarem.N64.Config;
using Zarem.N64.Machine;
using Zarem.N64.Machine.Profiles;

namespace Zarem.N64;

/// <summary>
/// An <see cref="IComputerDescriptor"/> for the N64 emulator.
/// </summary>
[ZaremPlugin]
public class N64ComputerDescriptor : IComputerDescriptor
{
    /// <inheritdoc/>
    public string Identifier => "N64";

    /// <inheritdoc/>
    public Type ConfigType => typeof(N64EmulatorConfig);

    /// <inheritdoc/>
    public Type ComputerType => typeof(Nintendo64);

    IComputer? IComputerDescriptor.Create(object config)
    {
        if (config is not N64EmulatorConfig n64Config)
            return null;

        var profile = new N64SystemProfile(n64Config);
        return new Nintendo64(profile);
    }
}
