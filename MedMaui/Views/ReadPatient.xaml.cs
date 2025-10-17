using Library.Medical.Models;
using Library.Medical.Services;
using MedMaui.ViewModels;
namespace MedMaui.Views;
public partial class ReadPatient : ContentPage
{
    private MainViewModel viewModel;
    public ReadPatient()
    {
        InitializeComponent();
        viewModel = new MainViewModel();
        BindingContext = viewModel;
    }
    private void CancelClicked(object sender, EventArgs e)
    {
        Shell.Current.GoToAsync("//MainPage");
    }
    private void DeleteClicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        var patient = button?.CommandParameter as Patient;
        if (patient != null)
        {
            PatientServiceProxy.Current.Delete(patient.Id);
            viewModel.RefreshPatients();
        }
    }
}