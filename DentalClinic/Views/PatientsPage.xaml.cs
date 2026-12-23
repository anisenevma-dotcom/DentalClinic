using System.Windows;
using System.Windows.Controls;
using DentalClinic.Data;
using DentalClinic.Models;

namespace DentalClinic.Views;

public partial class PatientsPage : UserControl
{
    public PatientsPage() { InitializeComponent(); Refresh(); }

    private void Refresh()
    {
        using var db = new ClinicContext();
        Grid.ItemsSource = db.Patients.ToList();
    }

    private void Add_Click(object s, RoutedEventArgs e)
    {
        using var db = new ClinicContext();
        db.Patients.Add(new Patient { FullName = "Новый пациент", Phone = "" });
        db.SaveChanges();
        Refresh();
    }

    private void Delete_Click(object s, RoutedEventArgs e)
    {
        if (Grid.SelectedItem is not Patient p) return;
        using var db = new ClinicContext();
        db.Patients.Remove(p);
        db.SaveChanges();
        Refresh();
    }

    private void Refresh_Click(object s, RoutedEventArgs e) => Refresh();

    private void Grid_RowEditEnding(object s, DataGridRowEditEndingEventArgs e)
    {
        if (e.EditAction != DataGridEditAction.Commit) return;
        Dispatcher.BeginInvoke(() =>
        {
            if (e.Row.Item is not Patient p) return;
            using var db = new ClinicContext();
            if (p.Id == 0) db.Patients.Add(p); else db.Patients.Update(p);
            db.SaveChanges();
        });
    }
}