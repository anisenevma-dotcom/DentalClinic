using DentalClinic.Data;
using DentalClinic.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace DentalClinic.Views;

public partial class DoctorsPage : UserControl
{
    public DoctorsPage() { InitializeComponent(); Refresh(); }

    private void Refresh()
    {
        using var db = new ClinicContext();
        Grid.ItemsSource = db.Doctors.ToList();
    }

    private void Add_Click(object s, RoutedEventArgs e)
    {
        using var db = new ClinicContext();
        db.Doctors.Add(new Doctor { FullName = "Новый врач", Specialization = "Терапевт" });
        db.SaveChanges();
        Refresh();
    }

    private void Delete_Click(object s, RoutedEventArgs e)
    {
        if (Grid.SelectedItem is not Doctor d) return;
        using var db = new ClinicContext();
        db.Doctors.Remove(d);
        db.SaveChanges();
        Refresh();
    }

    private void Grid_RowEditEnding(object s, DataGridRowEditEndingEventArgs e)
    {
        if (e.EditAction != DataGridEditAction.Commit) return;
        Dispatcher.BeginInvoke(() =>
        {
            if (e.Row.Item is not Doctor d) return;
            using var db = new ClinicContext();
            if (d.Id == 0) db.Doctors.Add(d); else db.Doctors.Update(d);
            db.SaveChanges();
        });
    }
}