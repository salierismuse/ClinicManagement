using Library.Medical.Models;
using Library.Medical.Services;
using System.Collections.ObjectModel;
namespace MedMaui.Views;
public partial class AppointmentView : ContentPage
{
    public ObservableCollection<Doctor?> Doctors { get; } =
    new ObservableCollection<Doctor?>(DoctorServiceProxy.Current.Doctors);
    private Appointment currentAppointment;
    public AppointmentView()
    {
        InitializeComponent();
        BindingContext = this;
    }
    private void ContentPage_NavigatedTo(object sender, NavigatedToEventArgs e)
    {
        currentAppointment = new Appointment();
        currentAppointment.Time = DateTime.Now;
        Doctors.Clear();
        foreach (var d in DoctorServiceProxy.Current.Doctors)
            Doctors.Add(d);
    }
    private void CancelClicked(object sender, EventArgs e)
    {
        Shell.Current.GoToAsync("//MainPage");
    }
    private void OkClicked(object sender, EventArgs e)
    {
        if (DoctorPicker.SelectedItem is Doctor selectedDoctor)
        {
            currentAppointment.doc = selectedDoctor;
        }
        if (AppointmentDatePicker != null && AppointmentTimePicker != null)
        {
            currentAppointment.Time = AppointmentDatePicker.Date.Date + AppointmentTimePicker.Time;
        }
        AppointmentServiceProxy.Current.AddOrUpdate(currentAppointment);
        Shell.Current.GoToAsync("//MainPage");
    }
}