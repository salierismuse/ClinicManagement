using Library.Medical.Models;
using Library.Medical.Services;
using MedMaui.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace MedMaui.Views;

public partial class ReadAppointment : ContentPage
{
    private MainViewModel viewModel;
    public ReadAppointment()
    {
        InitializeComponent();
        var services = Application.Current?.Handler?.MauiContext?.Services;
        viewModel = services?.GetService<MainViewModel>() ?? throw new InvalidOperationException("MainViewModel not registered");
        BindingContext = viewModel; 
    }
    private void CancelClicked(object sender, EventArgs e)
    {
        Shell.Current.GoToAsync("//MainPage");
    }
    private async void DeleteClicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        var appointment = button?.CommandParameter as Appointment;
        if (appointment != null)
        {
            AppointmentServiceProxy.Current.Delete(appointment.Id);
            viewModel.Refresh();
        }
    }

    private async void EditClicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        var appointment = button?.CommandParameter as Appointment;
        if (appointment != null)
        {
            await Shell.Current.GoToAsync("//Appointment", new Dictionary<string, object>
            {
                { "Appointment", appointment }
            });
        }
    }
}
