using Library.Medical.Models;
using Library.Medical.Services;

namespace MedMaui.Views;

public partial class AppointmentView : ContentPage
{
	public AppointmentView()
	{
		InitializeComponent();
	}

    private void CancelClicked(object sender, EventArgs e)
    {
        Shell.Current.GoToAsync("//MainPage");
    }

    private void OkClicked(object sender, EventArgs e)
    {
        // Add the doctor
        AppointmentServiceProxy.Current.AddOrUpdate(BindingContext as Appointment);


        Shell.Current.GoToAsync("//MainPage");
    }
}