// Avishai Dernis 2025

using Microsoft.UI.Xaml.Controls;
using Zarem.SAE.ViewModels.Pages.Settings;

namespace Zarem.SAE.Views.Pages.Settings;

/// <summary>
/// The app settings subpage
/// </summary>
public sealed partial class EmulatorSettingsSubPage : UserControl
{
    /// <summary>
    /// Initializes a new instance of the <see cref="EmulatorSettingsSubPage"/> class.
    /// </summary>
    public EmulatorSettingsSubPage()
    {
        this.InitializeComponent();
    }

    public EmulatorSettingsViewModel? ViewModel { get; set; }
}
