using System;
using System.Collections.Generic;

namespace Library.Medical.Models
{
    public class Patient
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Address { get; set; }
        public DateTime Birthday { get; set; }
        public string? Race { get; set; }
        public string? Gender { get; set; }

        // Initialize so MedicalNotes[0] is safe to check
        public List<MedicalNotes> MedicalNotes { get; set; } = new();

        public string Display => ToString();

        public override string ToString()
        {
            // Safely include the first note (uses the Display *property*)
            var notesPart = (MedicalNotes.Count > 0)
                ? $" - {MedicalNotes[0].Display}"
                : "";

            return $"{Id}. {Name} - {Address} (Birthday: {Birthday}, Race: {Race}, Gender: {Gender}){notesPart}";
        }
    }
}