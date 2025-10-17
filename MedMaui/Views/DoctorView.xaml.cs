using Library.Medical.Models;
using Library.Medical.Services;

namespace MedMaui.Views;

public partial class DoctorView : ContentPage
{
	public DoctorView()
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
		DoctorServiceProxy.Current.AddOrUpdate(BindingContext as Doctor);


        Shell.Current.GoToAsync("//MainPage");
    }

    private void ContentPage_NavigatedTo(object sender, NavigatedToEventArgs e)
    {
        BindingContext = new Doctor();
    }
}

