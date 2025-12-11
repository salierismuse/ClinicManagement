using Library.Medical.Models;
using Library.Medical.Services;

namespace MedMaui.Views;

public partial class DoctorView : ContentPage, IQueryAttributable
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

    private bool _isNew = true;

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.ContainsKey("Doctor"))
        {
            BindingContext = query["Doctor"] as Doctor;
            _isNew = false;
        }
    }

    private void ContentPage_NavigatedTo(object sender, NavigatedToEventArgs e)
    {
        if (_isNew)
        {
            BindingContext = new Doctor();
        }
        else
        {
            _isNew = true;
        }
    }
}

