using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Windows.System;
using WorkProPlanner.Core.Models;

namespace WorkProPlanner.App.Views;

/// <summary>First version of the daily page: work tasks and the recharge section, saved locally.</summary>
public sealed partial class DailyPage : Page
{
    DateOnly _date = DateOnly.FromDateTime(DateTime.Today);

    public DailyPage()
    {
        InitializeComponent();
        Load();
    }

    void Load()
    {
        DateHeading.Text = _date.ToString("dddd, d MMMM yyyy");
        var tasks = App.Db.Tasks.Where(t => t.Date == _date).OrderBy(t => t.Id).ToList();
        WorkList.ItemsSource = tasks.Where(t => t.Category == TaskCategory.Work).ToList();
        RechargeList.ItemsSource = tasks.Where(t => t.Category == TaskCategory.Recharge).ToList();
    }

    void Add(TextBox box, TaskCategory category)
    {
        var title = box.Text.Trim();
        if (title.Length == 0) return;
        App.Db.Tasks.Add(new PlannerTask { Title = title, Date = _date, Category = category });
        App.Db.SaveChanges();
        box.Text = "";
        Load();
    }

    void NewWorkTask_KeyDown(object sender, KeyRoutedEventArgs e)
    {
        if (e.Key == VirtualKey.Enter) Add(NewWorkTask, TaskCategory.Work);
    }

    void NewRechargeTask_KeyDown(object sender, KeyRoutedEventArgs e)
    {
        if (e.Key == VirtualKey.Enter) Add(NewRechargeTask, TaskCategory.Recharge);
    }

    void Task_Click(object sender, RoutedEventArgs e)
    {
        if (sender is CheckBox { Tag: PlannerTask task } box)
        {
            task.IsDone = box.IsChecked == true;
            App.Db.SaveChanges();
        }
    }

    void PrevDay_Click(object sender, RoutedEventArgs e) { _date = _date.AddDays(-1); Load(); }
    void NextDay_Click(object sender, RoutedEventArgs e) { _date = _date.AddDays(1); Load(); }
    void Today_Click(object sender, RoutedEventArgs e) { _date = DateOnly.FromDateTime(DateTime.Today); Load(); }
}
