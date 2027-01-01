using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace PomoBar.Wpf;

// A separate editing form; only Save passes validated values to the live application.
internal sealed class SettingsWindow : Window
{
    private readonly Dictionary<string, TextBox> fields = new();
    private readonly ComboBox edge = new() { ItemsSource = Enum.GetValues<DockEdge>() };
    private readonly ComboBox displays = new() { ItemsSource = Enum.GetValues<DisplayMode>() };
    private readonly ComboBox secondary = new();
    private readonly CheckBox showTime = new() { Content = "Show remaining time" };
    private readonly CheckBox shrink = new() { Content = "Shrink toward empty (unchecked: fill)" };
    private readonly CheckBox hide = new() { Content = "Hide bars while disconnected" };
    private readonly CheckBox follow = new() { Content = "Follow Pomotroid opening / closing" };
    private readonly CheckBox startup = new() { Content = "Launch PomoBar at Windows sign-in" };
    private readonly TextBlock error = new() { Foreground = Brushes.Orange, TextWrapping = TextWrapping.Wrap };
    private readonly AppSettings original;

    internal SettingsWindow(AppSettings settings, Func<AppSettings, Task> apply)
    {
        original = settings;
        Title = "PomoBar settings"; Width = 470; Height = 730; MinWidth = 400; MinHeight = 400;
        Background = (Brush)new BrushConverter().ConvertFromString(PomotroidPalette.Background)!;
        Foreground = Brushes.WhiteSmoke; WindowStartupLocation = WindowStartupLocation.CenterScreen;
        Resources.MergedDictionaries.Add(new ResourceDictionary { Source = new Uri("/PomoBar.Wpf;component/Appearance.xaml", UriKind.Relative) });
        FontFamily = (FontFamily)FindResource("UiFont");
        var panel = new StackPanel { Margin = new Thickness(22) };
        Content = new ScrollViewer { Content = panel, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        void Row(string label, Control control)
        {
            panel.Children.Add(new TextBlock { Text = label, Margin = new Thickness(0, 9, 0, 3) });
            control.Margin = new Thickness(0, 0, 0, 3); control.MinHeight = 25;
            panel.Children.Add(control);
        }
        foreach (string label in new[] { "Height (5–50 DIPs)", "Work colour", "Short break colour", "Long break colour", "Background colour", "WebSocket port" })
        {
            var box = new TextBox { Padding = new Thickness(5, 2, 5, 2) }; fields.Add(label, box); Row(label, box);
        }
        Row("Docking edge", edge); Row("Displays", displays);
        secondary.ItemsSource = DisplayCatalog.All().Where(s => !s.Primary).Select(s => s.DeviceName).ToArray();
        Row("Secondary display (falls back to primary if unavailable)", secondary);
        foreach (var box in new[] { showTime, shrink, hide, follow, startup })
        { box.Margin = new Thickness(0, 8, 0, 0); panel.Children.Add(box); }
        panel.Children.Add(new TextBlock
        {
            Text = "Colours: #RRGGBB. Follow mode keeps the tray host running; only the bars close with Pomotroid. Startup is optional. Moving the executable can break its saved startup path.",
            TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 12, 0, 8), FontSize = 11
        });
        panel.Children.Add(error);
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 12, 0, 0) };
        var save = new Button { Content = "Save", MinWidth = 80, IsDefault = true };
        var cancel = new Button { Content = "Cancel", MinWidth = 80, Margin = new Thickness(8, 0, 8, 0), IsCancel = true };
        var reset = new Button { Content = "Restore defaults", MinWidth = 110 };
        buttons.Children.Add(save); buttons.Children.Add(cancel); buttons.Children.Add(reset); panel.Children.Add(buttons);
        cancel.Click += (_, _) => Close();
        reset.Click += (_, _) => Populate(new AppSettings());
        save.Click += async (_, _) =>
        {
            save.IsEnabled = false;
            try { await apply(Read()); Close(); }
            catch (Exception problem) { error.Text = problem.Message; }
            finally { save.IsEnabled = true; }
        };
        Populate(settings);
    }

    private void Populate(AppSettings value)
    {
        string[] values = { value.Height.ToString(), value.WorkColour, value.ShortBreakColour, value.LongBreakColour, value.BackgroundColour, value.Port.ToString() };
        int index = 0; foreach (var box in fields.Values) box.Text = values[index++];
        edge.SelectedItem = value.Edge; displays.SelectedItem = value.Displays;
        secondary.SelectedItem = value.SecondaryDevice;
        if (secondary.SelectedIndex < 0 && secondary.Items.Count > 0) secondary.SelectedIndex = 0;
        showTime.IsChecked = value.ShowTime; shrink.IsChecked = value.Shrink;
        hide.IsChecked = value.HideWhenDisconnected; follow.IsChecked = value.FollowPomotroid;
        startup.IsChecked = value.LaunchAtStartup; error.Text = "";
    }

    private AppSettings Read()
    {
        if (!int.TryParse(fields["Height (5–50 DIPs)"].Text, out int height) ||
            !int.TryParse(fields["WebSocket port"].Text, out int port))
            throw new ArgumentException("Height and port must be whole numbers.");
        var value = original with
        {
            Height = height, Port = port, WorkColour = fields["Work colour"].Text.Trim(),
            ShortBreakColour = fields["Short break colour"].Text.Trim(), LongBreakColour = fields["Long break colour"].Text.Trim(),
            BackgroundColour = fields["Background colour"].Text.Trim(), Edge = (DockEdge)edge.SelectedItem,
            Displays = (DisplayMode)displays.SelectedItem, SecondaryDevice = secondary.SelectedItem as string,
            ShowTime = showTime.IsChecked == true, Shrink = shrink.IsChecked == true, HideWhenDisconnected = hide.IsChecked == true,
            FollowPomotroid = follow.IsChecked == true, LaunchAtStartup = startup.IsChecked == true
        };
        value.Validate(); return value;
    }
}
