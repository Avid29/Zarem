// Avishai Dernis 2025

using CommunityToolkit.Mvvm.Input;
using System.Threading.Tasks;
using Zarem.SAE.Services;
using Zarem.Services;
using Zarem.ViewModels.Pages.Settings;

namespace Zarem.SAE.ViewModels.Pages.Settings;

/// <summary>
/// A view model for the app settings sub-page.
/// </summary>
public partial class EmulatorSettingsViewModel : SettingsSubPageViewModel
{
    private readonly ILocalizationService _localizationService;
    private readonly IEmulatorService _emulatorService;

    /// <summary>
    /// Initializes a new instance of the <see cref="EmulatorSettingsViewModel"/> class.
    /// </summary>
    public EmulatorSettingsViewModel(ILocalizationService localizationService, IEmulatorService emulatorService)
    {
        _localizationService = localizationService;
        _emulatorService = emulatorService;
    }

    /// <inheritdoc/>
    public override string Title => _localizationService["/Settings/EmulatorSettingsTitle"];


    [RelayCommand]
    private async Task ConfigureBIOSAsync() => await _emulatorService.ConfigureBiosAsync();
}
