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
    private void DeleteClicked(object sender, EventArgs e)
    {
        var appt = (sender as Button)?.CommandParameter as Appointment;
        if (appt != null)
        {
            AppointmentServiceProxy.Current.Delete(appt.Id);
            viewModel.Refresh();
        }
    }
}


