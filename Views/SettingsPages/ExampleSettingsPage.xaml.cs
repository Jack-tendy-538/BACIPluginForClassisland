using ClassIsland.Core.Abstractions.Controls;
using ClassIsland.Core.Attributes;
using MaterialDesignThemes.Wpf;

namespace PluginWithSettingsPage.Views.SettingsPages;

/// <summary>
/// ExampleSettingsPage.xaml 的交互逻辑
/// </summary>
[SettingsPageInfo("baci.petSettings", "BACI.Pet 主机设置", PackIconKind.CogOutline, PackIconKind.Cog)]
public partial class ExampleSettingsPage : SettingsPageBase
{
    public Plugin Plugin { get; }

    public ExampleSettingsPage(Plugin plugin)
    {
        Plugin = plugin;
        InitializeComponent();
        DataContext = this;
    }
}