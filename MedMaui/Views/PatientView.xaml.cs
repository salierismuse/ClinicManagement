using Library.Medical.Models;
using Library.Medical.Services;
using Microsoft.Extensions.DependencyInjection;

namespace MedMaui.Views;

public partial class PatientView : ContentPage, IQueryAttributable
{
    // one note object bound to the two note <Entry>s
    public MedicalNotes NoteDraft
    {
        get => _noteDraft;
        set { _noteDraft = value; OnPropertyChanged(nameof(NoteDraft)); }
    }
    private MedicalNotes _noteDraft = new();

    private MedMaui.ViewModels.MainViewModel? _mainVm;

    public PatientView()
    {
        InitializeComponent();
        BindingContext = new Patient();
        NoteDraft = new MedicalNotes();

        var services = Application.Current?.Handler?.MauiContext?.Services;
        _mainVm = services?.GetService<MedMaui.ViewModels.MainViewModel>();
    }

    private void CancelClicked(object sender, EventArgs e)
    {
        Shell.Current.GoToAsync("//MainPage");
    }

    private async void OkClicked(object sender, EventArgs e)
    {
        var patient = BindingContext as Patient;
        if (patient == null)
        {
            await Shell.Current.GoToAsync("//MainPage");
            return;
        }

        patient.MedicalNotes ??= new List<MedicalNotes>();

        // only persist if at least one field has content
        var hasContent = !string.IsNullOrWhiteSpace(NoteDraft?.Diagnoses)
                      || !string.IsNullOrWhiteSpace(NoteDraft?.Medication);

        if (hasContent && NoteDraft != null)
        {
            if (patient.MedicalNotes.Count == 0)
            {
                // first note
                patient.MedicalNotes.Add(NoteDraft);
            }
            else
            {
                // update the first existing note in-place
                var first = patient.MedicalNotes[0];
                if (!ReferenceEquals(first, NoteDraft))
                {
                    first.Diagnoses = NoteDraft.Diagnoses;
                    first.Medication = NoteDraft.Medication;
                }
            }
        }

        if (_mainVm != null)
        {
            await _mainVm.CreateOrUpdatePatientAsync(patient);
        }
        else
        {
            // fallback
            Library.Medical.Services.PatientServiceProxy.Current.AddOrUpdate(patient);
        }

        await Shell.Current.GoToAsync("//MainPage");
    }

    private bool _isNew = true;

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.ContainsKey("Patient"))
        {
            var patient = query["Patient"] as Patient;
            BindingContext = patient;
            _isNew = false;
        }
    }

    private void ContentPage_NavigatedTo(object sender, NavigatedToEventArgs e)
    {
        if (_isNew)
        {
            BindingContext = new Patient();
            NoteDraft = new MedicalNotes();
        }
        else
        {
            _isNew = true; // Reset for next time
        }

        var p = (Patient)BindingContext;

        if (p.MedicalNotes != null && p.MedicalNotes.Count > 0)
        {
            // auto-load the first note into the two <Entry>s
            NoteDraft = p.MedicalNotes[0];
        }
        else if (_isNew) // If it was new, we already set NoteDraft. If it was edit but no notes, we need new draft.
        {
             // Actually if it was edit and no notes, we want a blank draft but NOT added to patient yet.
             // The original logic was:
             // if (p.MedicalNotes != null && p.MedicalNotes.Count > 0) NoteDraft = p.MedicalNotes[0];
             // else NoteDraft = new MedicalNotes();
             
             // If we are editing a patient with no notes, NoteDraft should be new.
             // If we are adding a new patient, NoteDraft should be new.
             
             // So the original logic for NoteDraft is fine, we just need to ensure BindingContext is correct.
        }
        
        if (p.MedicalNotes == null || p.MedicalNotes.Count == 0)
        {
             NoteDraft = new MedicalNotes();
        }
    }
}
