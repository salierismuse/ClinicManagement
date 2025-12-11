using Library.Medical.Models;
using Library.Medical.Services;
using MedMaui.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace MedMaui.Views;
public partial class ReadPatient : ContentPage
{
    private MainViewModel viewModel;
    public ReadPatient()
    {
        InitializeComponent();
        var services = Application.Current?.Handler?.MauiContext?.Services;
        viewModel = services?.GetService<MainViewModel>() ?? throw new InvalidOperationException("MainViewModel not registered");
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (viewModel != null)
        {
            await viewModel.LoadPatientsAsync();
        }
    }

    private void CancelClicked(object sender, EventArgs e)
    {
        Shell.Current.GoToAsync("//MainPage");
    }
    private async void DeleteClicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        var patient = button?.CommandParameter as Patient;
        if (patient != null && viewModel != null)
        {
            await viewModel.DeletePatientAsync(patient.Id);
        }
    }

    private async void EditClicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        var patient = button?.CommandParameter as Patient;
        if (patient != null)
        {
            await Shell.Current.GoToAsync("//Patient", new Dictionary<string, object>
            {
                { "Patient", patient }
            });
        }
    }
}