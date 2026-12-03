using CommunityToolkit.Mvvm.ComponentModel;
using BACI.Pet;

namespace PluginWithSettingsPage.Models;

public class Settings : ObservableRecipient
{
    private string _character = "hoshino";
    private string _assetsDirectory = "";
    private string _animationName = "Idle_01";
    private double _windowWidth = 800;
    private double _windowHeight = 800;
    private string _hiddenSlots = "";
    private string _layer = "top";

    public string Character
    {
        get => _character;
        set
        {
            if (value == _character) return;
            _character = value;
            OnPropertyChanged();
        }
    }

    public string AssetsDirectory
    {
        get => _assetsDirectory;
        set
        {
            if (value == _assetsDirectory) return;
            _assetsDirectory = value;
            OnPropertyChanged();
        }
    }

    public string AnimationName
    {
        get => _animationName;
        set
        {
            if (value == _animationName) return;
            _animationName = value;
            OnPropertyChanged();
        }
    }

    public double WindowWidth
    {
        get => _windowWidth;
        set
        {
            if (value == _windowWidth) return;
            _windowWidth = value;
            OnPropertyChanged();
        }
    }

    public double WindowHeight
    {
        get => _windowHeight;
        set
        {
            if (value == _windowHeight) return;
            _windowHeight = value;
            OnPropertyChanged();
        }
    }

    public string HiddenSlots
    {
        get => _hiddenSlots;
        set
        {
            if (value == _hiddenSlots) return;
            _hiddenSlots = value;
            OnPropertyChanged();
        }
    }

    public string Layer
    {
        get => _layer;
        set
        {
            if (value == _layer) return;
            _layer = value;
            OnPropertyChanged();
        }
    }

    public PetHostOptions ToPetHostOptions()
    {
        var hiddenSlots = HiddenSlots.Split(
            [',', '\r', '\n'],
            StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        return new PetHostOptions(
            Character: Character,
            AssetsDirectory: string.IsNullOrWhiteSpace(AssetsDirectory) ? null : AssetsDirectory.Trim(),
            AnimationName: AnimationName,
            WindowWidth: WindowWidth,
            WindowHeight: WindowHeight,
            HiddenSlots: hiddenSlots,
            Layer: Layer);
    }
}