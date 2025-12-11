using Library.Medical.Models;
using Library.Medical.Services;
using MedMaui.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace MedMaui.Views;
public partial class ReadDoctor : ContentPage
{
    private MainViewModel viewModel;
    public ReadDoctor()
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
        var button = sender as Button;
        var doctor = button?.CommandParameter as Doctor;
        if (doctor != null)
        {
            DoctorServiceProxy.Current.Delete(doctor.Id);
            viewModel.Refresh();
        }
    }

    private async void EditClicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        var doctor = button?.CommandParameter as Doctor;
        if (doctor != null)
        {
            await Shell.Current.GoToAsync("//Doctor", new Dictionary<string, object>
            {
                { "Doctor", doctor }
            });
        }
    }
}
