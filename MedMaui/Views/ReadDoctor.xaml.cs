using Library.Medical.Models;
using Library.Medical.Services;
using MedMaui.ViewModels;
namespace MedMaui.Views;
public partial class ReadDoctor : ContentPage
{
    private MainViewModel viewModel;
    public ReadDoctor()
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
        var doctor = button?.CommandParameter as Doctor;
        if (doctor != null)
        {
            DoctorServiceProxy.Current.Delete(doctor.Id);
            viewModel = new MainViewModel();
            BindingContext = viewModel;
        }
    }
}
