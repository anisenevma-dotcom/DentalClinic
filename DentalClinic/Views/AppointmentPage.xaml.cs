using System.Windows;
using System.Windows.Controls;
using DentalClinic.Data;
using DentalClinic.Models;
using Microsoft.EntityFrameworkCore;

namespace DentalClinic.Views;

public partial class AppointmentPage : UserControl
{
    public AppointmentPage()
    {
        InitializeComponent();
        TimeCombo.ItemsSource = Enumerable.Range(9, 10).Select(h => $"{h:00}:00");
        TimeCombo.SelectedIndex = 0;
        DatePicker.SelectedDate = DateTime.Today;
        LoadCombos();
        Refresh();
    }

    private void LoadCombos()
    {
        using var db = new ClinicContext();
        PatientCombo.ItemsSource = db.Patients.ToList();
        DoctorCombo.ItemsSource = db.Doctors.ToList();
    }

    private void Refresh()
    {
        using var db = new ClinicContext();
        Grid.ItemsSource = db.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .OrderBy(a => a.DateTime)
            .ToList();
    }

    private void Add_Click(object s, RoutedEventArgs e)
    {
        if (PatientCombo.SelectedItem is not Patient p ||
            DoctorCombo.SelectedItem is not Doctor d ||
            DatePicker.SelectedDate is not DateTime date)
        {
            MessageBox.Show("Заполните все поля");
            return;
        }
        var ts = TimeSpan.Parse((string)TimeCombo.SelectedItem);

        using var db = new ClinicContext();
        db.Appointments.Add(new Appointment
        {
            PatientId = p.Id,
            DoctorId = d.Id,
            DateTime = date.Date + ts,
            Status = "Запланирован"
        });
        db.SaveChanges();
        Refresh();
    }

    private void Delete_Click(object s, RoutedEventArgs e)
    {
        if (Grid.SelectedItem is not Appointment a) return;
        using var db = new ClinicContext();
        db.Appointments.Remove(a);
        db.SaveChanges();
        Refresh();
    }

    private void Refresh_Click(object s, RoutedEventArgs e) => Refresh();
}