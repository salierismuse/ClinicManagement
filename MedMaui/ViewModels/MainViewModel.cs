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
        private readonly IPatientApi _patientApi;

        public MainViewModel(IPatientApi patientApi)
        {
            _patientApi = patientApi;
            Patients = new ObservableCollection<Patient?>();
        }

        // Doctors and Appointments remain backed by existing in-process proxies
        public ObservableCollection<Doctor?> Doctors
        {
            get
            {
                return new ObservableCollection<Doctor?>(DoctorServiceProxy.Current.Doctors);
            }
        }

        public ObservableCollection<Appointment?> Appointments
        {
            get
            {
                return new ObservableCollection<Appointment?>(AppointmentServiceProxy.Current.Appointments);
            }
        }

        public ObservableCollection<Patient?> Patients { get; }

        public async Task LoadPatientsAsync(string? query = null)
        {
            try
            {
                var list = await _patientApi.GetAllAsync(query);
                Patients.Clear();
                foreach (var p in list)
                    Patients.Add(p);
                NotifyPropertyChanged(nameof(Patients));
            }
            catch
            {
                // fallback: use in-process proxy if API fails
                Patients.Clear();
                foreach (var p in PatientServiceProxy.Current.Patients)
                    Patients.Add(p);
                NotifyPropertyChanged(nameof(Patients));
            }
        }

        public async Task CreateOrUpdatePatientAsync(Patient patient)
        {
            if (patient == null) return;
            try
            {
                if (patient.Id <= 0)
                    await _patientApi.CreateAsync(patient);
                else
                    await _patientApi.UpdateAsync(patient.Id, patient);
            }
            catch (Exception)
            {
                // Fallback to local proxy if API fails
                PatientServiceProxy.Current.AddOrUpdate(patient);
            }

            await LoadPatientsAsync();
        }

        public async Task DeletePatientAsync(int id)
        {
            try
            {
                await _patientApi.DeleteAsync(id);
            }
            catch
            {
                // fallback: in-process delete
                PatientServiceProxy.Current.Delete(id);
            }
            await LoadPatientsAsync();
        }

        public void Refresh()
        {
            NotifyPropertyChanged(nameof(Doctors));
            NotifyPropertyChanged(nameof(Appointments));
            NotifyPropertyChanged(nameof(Patients));
        }

        public Doctor? SelectedDoctor { get; set; }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void NotifyPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public Patient? SelectedPatient { get; set; }
    }
}
