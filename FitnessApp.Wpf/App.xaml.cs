using System.Windows;
using FitnessApp.ViewModels;

namespace FitnessApp.Wpf
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);


            // Окно создаётся и показывается на стороне View.
            ViewManager viewManager = new ViewManager();
            viewManager.Show();
        }
    }
}
