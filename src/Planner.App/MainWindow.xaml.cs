using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using WorkProPlanner.App.Views;

namespace WorkProPlanner.App;

public sealed partial class MainWindow : Window
{
    static readonly Dictionary<string, Type> Pages = new()
    {
        ["Daily"] = typeof(DailyPage),
        ["Weekly"] = typeof(PlaceholderPage),
        ["Monthly"] = typeof(PlaceholderPage),
        ["Recurring"] = typeof(PlaceholderPage),
        ["OneOnOnes"] = typeof(PlaceholderPage),
        ["Checklists"] = typeof(PlaceholderPage),
        ["Wellbeing"] = typeof(PlaceholderPage),
        ["Settings"] = typeof(PlaceholderPage),
    };

    public MainWindow()
    {
        InitializeComponent();
        ExtendsContentIntoTitleBar = true;
        Nav.SelectedItem = Nav.MenuItems[0];
    }

    void Nav_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
    {
        var tag = args.IsSettingsSelected ? "Settings" : (args.SelectedItem as NavigationViewItem)?.Tag as string;
        if (tag is not null && Pages.TryGetValue(tag, out var page))
            ContentFrame.Navigate(page, tag);
    }
}
