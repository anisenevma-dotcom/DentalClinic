using DentalClinic.Data;
using System.Configuration;
using System.Data;
using System.Windows;

namespace DentalClinic
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            DbSeeder.Seed();           
        }
    }

}
