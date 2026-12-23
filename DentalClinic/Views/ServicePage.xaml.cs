using System.Windows;
using System.Windows.Controls;
using DentalClinic.Data;
using DentalClinic.Models;

namespace DentalClinic.Views;

public partial class ServicePage : UserControl
{
    public ServicePage() { InitializeComponent(); Refresh(); }

    private void Refresh()
    {
        using var db = new ClinicContext();
        Grid.ItemsSource = db.Services.ToList();
    }

    private void Add_Click(object s, RoutedEventArgs e)
    {
        using var db = new ClinicContext();
        db.Services.Add(new Service { Name = "Новая услуга", Price = 0 });
        db.SaveChanges();
        Refresh();
    }

    private void Delete_Click(object s, RoutedEventArgs e)
    {
        if (Grid.SelectedItem is not Service sv) return;
        using var db = new ClinicContext();
        db.Services.Remove(sv);
        db.SaveChanges();
        Refresh();
    }

    private void Grid_RowEditEnding(object s, DataGridRowEditEndingEventArgs e)
    {
        if (e.EditAction != DataGridEditAction.Commit) return;
        Dispatcher.BeginInvoke(() =>
        {
            if (e.Row.Item is not Service sv) return;
            using var db = new ClinicContext();
            if (sv.Id == 0) db.Services.Add(sv); else db.Services.Update(sv);
            db.SaveChanges();
        });
    }
}