using System.Windows;
using System.Windows.Controls;
using DentalClinic.Views;

namespace DentalClinic;

public partial class MainWindow : Window
{
    public MainWindow() => InitializeComponent();

    private void Exit_Click(object s, RoutedEventArgs e) => Close();

    private void Patients_Click(object s, RoutedEventArgs e) => Show(new PatientsPage());
    private void Doctors_Click(object s, RoutedEventArgs e) => Show(new DoctorsPage());
    private void Services_Click(object s, RoutedEventArgs e) => Show(new ServicePage());
    private void MedCards_Click(object s, RoutedEventArgs e) => Show(new MedicalCardsPage());
    private void Appointments_Click(object s, RoutedEventArgs e) => Show(new AppointmentPage());
    private void Schedule_Click(object s, RoutedEventArgs e) => Show(new SchedulePage());
    private void Cost_Click(object s, RoutedEventArgs e) => Show(new CostPage());

    private void Show(UserControl page) => MainContent.Content = page;
}