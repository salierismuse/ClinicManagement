using Library.Medical.Models;
using Library.Medical.Services;
using System.Collections.ObjectModel;

namespace MedMaui.Views;

public partial class AppointmentView : ContentPage, IQueryAttributable
{
    public ObservableCollection<Doctor?> Doctors { get; } =
        new ObservableCollection<Doctor?>(DoctorServiceProxy.Current.Doctors);

    private Appointment currentAppointment;

    public AppointmentView()
    {
        InitializeComponent();
        currentAppointment = new Appointment();
        BindingContext = this;
    }

    private bool _isNew = true;

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.ContainsKey("Appointment"))
        {
            currentAppointment = query["Appointment"] as Appointment;
            _isNew = false;
        }
    }

    private void ContentPage_NavigatedTo(object sender, NavigatedToEventArgs e)
    {
        if (_isNew)
        {
            currentAppointment = new Appointment();
            currentAppointment.Time = DateTime.Now;
        }
        else
        {
            _isNew = true;
        }
        
        Doctors.Clear();
        foreach (var d in DoctorServiceProxy.Current.Doctors)
            Doctors.Add(d);
    }

    private void CancelClicked(object sender, EventArgs e)
    {
        Shell.Current.GoToAsync("//MainPage");
    }

    private async void OkClicked(object sender, EventArgs e)
    {
        if (AppointmentDatePicker != null)
        {
            var date = AppointmentDatePicker.Date;
            if (date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday)
            {
                await DisplayAlert("Invalid Date", "Appointments must be scheduled Monday through Friday.", "OK");
                return;
            }
        }

        if (AppointmentTimePicker != null)
        {
            var time = AppointmentTimePicker.Time;
            if (time < TimeSpan.FromHours(8) || time > TimeSpan.FromHours(17))
            {
                await DisplayAlert("Invalid Time", "Appointments must be between 8:00 AM and 5:00 PM.", "OK");
                return;
            }
        }

        if (DoctorPicker.SelectedItem is Doctor selectedDoctor)
        {
            currentAppointment.doc = selectedDoctor;
        }
        if (AppointmentDatePicker != null && AppointmentTimePicker != null)
        {
            currentAppointment.Time = AppointmentDatePicker.Date.Date + AppointmentTimePicker.Time;
        }
        
        var result = AppointmentServiceProxy.Current.AddOrUpdate(currentAppointment);
        if (result == null)
        {
             await DisplayAlert("Booking Conflict", "This doctor is already booked at this time.", "OK");
             return;
        }

        await Shell.Current.GoToAsync("//MainPage");
    }
}