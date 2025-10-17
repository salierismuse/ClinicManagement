using Library.Medical.Models;
using Library.Medical.Services;

namespace MedMaui.Views;

public partial class PatientView : ContentPage
{
	public PatientView()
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
        PatientServiceProxy.Current.AddOrUpdate(BindingContext as Patient);


        Shell.Current.GoToAsync("//MainPage");
    }
}