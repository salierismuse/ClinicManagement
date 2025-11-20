using System.ComponentModel;
using MedMaui.ViewModels;
using Microsoft.Maui.Controls;
using Microsoft.Extensions.DependencyInjection;


namespace MedMaui
{
    public partial class MainPage : ContentPage
    {


        public MainPage()
        {
            InitializeComponent();
            var services = Application.Current?.Handler?.MauiContext?.Services;
            BindingContext = services?.GetService<MainViewModel>() ?? new ViewModels.MainViewModel(services?.GetService<Library.Medical.Services.IPatientApi>() ?? throw new InvalidOperationException("IPatientApi missing"));

        }

        private void ReadClicked(object sender, EventArgs e)
        {
            Shell.Current.GoToAsync("//Doctor");
        }

        private void PatientClicked(object sender, EventArgs e)
        {
            Shell.Current.GoToAsync("//Patient");
        }

        private void AppointmentClicked(object sender, EventArgs e)
        {
            Shell.Current.GoToAsync("//Appointment");
        }

        private void ReadAClicked(object sender, EventArgs e)
        {
            Shell.Current.GoToAsync("//ReadA");
        }
        private void ReadPClicked(object sender, EventArgs e)
        {
            Shell.Current.GoToAsync("//ReadP");
        }
        private void ReadDClicked(object sender, EventArgs e)
        {
            Shell.Current.GoToAsync("//ReadD");
        }

        private async void ContentPage_NavigatedTo(object sender, NavigatedToEventArgs e)
        {
            if (BindingContext is MainViewModel vm)
            {
                await vm.LoadPatientsAsync();
                vm.Refresh();
            }
        }

    }

}
