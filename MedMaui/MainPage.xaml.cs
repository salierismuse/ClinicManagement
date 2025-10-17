using System.ComponentModel;
using MedMaui.ViewModels;
using Microsoft.Maui.Controls;


namespace MedMaui
{
    public partial class MainPage : ContentPage
    {


        public MainPage()
        {
            InitializeComponent();
            BindingContext = new ViewModels.MainViewModel();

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

        private void ContentPage_NavigatedTo(object sender, NavigatedToEventArgs e)
        {
            (BindingContext as MainViewModel).Refresh();
        }

    }

}
