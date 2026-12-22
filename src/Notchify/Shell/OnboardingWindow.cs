using System.Windows;
using System.Windows.Controls;
using Notchify.Core;
using Notchify.Views;

namespace Notchify.Shell;

/// <summary>First-run setup for visibility and sign-in behavior.</summary>
public sealed class OnboardingWindow : Window
{
    public OnboardingWindow()
    {
        Title = $"Welcome to {AppInfo.Name}";
        Width = 440; Height = 330; ResizeMode = ResizeMode.NoResize;
        WindowStartupLocation = WindowStartupLocation.CenterScreen;
        SetResourceReference(BackgroundProperty, "PanelBrush");
        SetResourceReference(ForegroundProperty, "TextBrush");
        FontFamily = (System.Windows.Media.FontFamily)FindResource("UiFont");

        var b = SettingsStore.Current.Behavior;
        var keepVisible = ViewKit.Switch("Keep the expanded overlay open when switching apps", !b.AutoCollapse, v => b.AutoCollapse = !v);
        keepVisible.Margin = new Thickness(0, 10, 0, 8);
        var showFullscreen = ViewKit.Switch("Keep the overlay visible over fullscreen apps", !b.HideInFullscreen, v => b.HideInFullscreen = !v);
        showFullscreen.Margin = new Thickness(0, 4, 0, 8);
        var launchAtSignIn = ViewKit.Switch("Start Notchy when I sign in to Windows", b.StartWithWindows, v => b.StartWithWindows = v);
        launchAtSignIn.Margin = new Thickness(0, 4, 0, 16);

        var finish = ViewKit.Chip("Finish setup", (_, _) =>
        {
            b.SetupComplete = true;
            SettingsStore.NotifyChanged();
            Close();
        }, Glyphs.Check, accent: true);
        var root = new StackPanel { Margin = new Thickness(26) };
        root.Children.Add(ViewKit.Text($"Welcome to {AppInfo.Name}", "Big", 25));
        root.Children.Add(ViewKit.Text("Choose how the notch behaves on your desktop. You can change these options later in Settings › Behaviour.", "Caption"));
        root.Children.Add(keepVisible);
        root.Children.Add(showFullscreen);
        root.Children.Add(launchAtSignIn);
        root.Children.Add(finish);
        Content = root;
        Closed += (_, _) =>
        {
            b.SetupComplete = true;
            SettingsStore.NotifyChanged();
        };
    }
}
