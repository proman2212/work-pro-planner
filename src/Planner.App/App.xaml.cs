using Microsoft.UI.Xaml;
using WorkProPlanner.Data;

namespace WorkProPlanner.App;

public partial class App : Application
{
    Window? _window;

    /// <summary>The app's single database connection, opened at start-up.</summary>
    public static PlannerDbContext Db { get; private set; } = null!;

    public App()
    {
        InitializeComponent();
    }

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        Db = PlannerDbContext.Open();
        _window = new MainWindow();
        _window.Activate();
    }
}
