// Avishai Dernis 2025

using System.Collections.ObjectModel;
using Zarem.SAE.Services;
using Zarem.Services;
using Zarem.Services.Settings;
using Zarem.Services.Versioning;
using Zarem.ViewModels.Pages.Settings;

namespace Zarem.SAE.ViewModels.Pages.Settings;

/// <summary>
/// A view model for the settings page.
/// </summary>
public partial class SaeSettingsPageViewModel : SettingsPageViewModelBase
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SaeSettingsPageViewModel"/> class.
    /// </summary>
    public SaeSettingsPageViewModel(ILocalizationService localizationService, IEmulatorService emulatorService, ISettingsService settingsService, IVersioningService versioningService) : base(localizationService)
    {
        SubPages = [
            new SaeAppSettingsViewModel(localizationService, settingsService, versioningService),
            new EmulatorSettingsViewModel(localizationService, emulatorService),
            ];
    }

    /// <inheritdoc/>
    public override ObservableCollection<SettingsSubPageViewModel> SubPages { get; }
}
