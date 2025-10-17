using Library.Medical.Models;
using Library.Medical.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace MedMaui.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
      public ObservableCollection<Doctor?> Doctors
        {
            get
                {
                    // list to collection
                    return new ObservableCollection<Doctor?>(DoctorServiceProxy.Current.Doctors);
                }
        }

        public ObservableCollection<Appointment?> Appointments
        {
            get
            {
                // list to collection
                return new ObservableCollection<Appointment?>(AppointmentServiceProxy.Current.Appointments);
            }
        }
        public void Refresh()
        {
            NotifyPropertyChanged(nameof(Doctors));
            NotifyPropertyChanged(nameof(Appointments));
            NotifyPropertyChanged(nameof(Patients));
        }
        public Doctor SelectedDoctor { get; set; }

    public event PropertyChangedEventHandler? PropertyChanged;


    private void NotifyPropertyChanged([CallerMemberName] string propertyName = "")
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));  
    }

    public ObservableCollection<Patient?> Patients
    {
        get
        {
            return new ObservableCollection<Patient?>(PatientServiceProxy.Current.Patients);
        }
    }

    public void RefreshPatients()
    {
        NotifyPropertyChanged(nameof(Patients));
    }

    public void RefreshAppointments()
        {
            NotifyPropertyChanged(nameof(Appointments));
        }

    public Patient SelectedPatient { get; set; }
    }
}
