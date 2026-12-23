using System.Windows;
using System.Windows.Controls;
using DentalClinic.Data;
using Microsoft.EntityFrameworkCore;

namespace DentalClinic.Views;

public partial class SchedulePage : UserControl
{
    public SchedulePage()
    {
        InitializeComponent();
        Refresh();
    }

    private void Refresh()
    {
        using var db = new ClinicContext();
        ScheduleList.ItemsSource = db.Schedules.Include(x => x.Doctor).ToList();
    }

    private void Refresh_Click(object s, RoutedEventArgs e) => Refresh();
}