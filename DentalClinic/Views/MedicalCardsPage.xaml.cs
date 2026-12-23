using DentalClinic.Data;
using DentalClinic.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace DentalClinic.Views;
public partial class MedicalCardsPage : UserControl
{
    public MedicalCardsPage()
    {
        InitializeComponent();
        LoadPatients();
    }

    private void LoadPatients()
    {
        using var db = new ClinicContext();
        PatientList.ItemsSource = db.Patients.ToList();
    }

    private void PatientList_SelectionChanged(object s, SelectionChangedEventArgs e)
    {
        if (PatientList.SelectedItem is not Patient p) return;
        TitleText.Text = $"Медкарта: {p.FullName}";

        using var db = new ClinicContext();
        var card = db.MedicalCards.FirstOrDefault(m => m.PatientId == p.Id);
        if (card == null)
        {
            ComplaintsBox.Text = "";
            ToothFormula.Load(new Dictionary<int, string>());
            return;
        }
        ComplaintsBox.Text = card.Complaints;
        var states = JsonSerializer.Deserialize<Dictionary<int, string>>(card.ToothStatesJson)
                     ?? new Dictionary<int, string>();
        ToothFormula.Load(states);
    }

    private void Save_Click(object s, RoutedEventArgs e)
    {
        if (PatientList.SelectedItem is not Patient p)
        {
            MessageBox.Show("Выберите пациента.");
            return;
        }
        using var db = new ClinicContext();
        var card = db.MedicalCards.FirstOrDefault(m => m.PatientId == p.Id);
        if (card == null)
        {
            card = new MedicalCard { PatientId = p.Id };
            db.MedicalCards.Add(card);
        }
        card.Complaints = ComplaintsBox.Text;
        card.ToothStatesJson = JsonSerializer.Serialize(ToothFormula.Save());
        db.SaveChanges();
        MessageBox.Show("Медкарта сохранена.");
    }
}