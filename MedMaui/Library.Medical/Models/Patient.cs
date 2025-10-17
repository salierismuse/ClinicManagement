using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Medical.Models
{
    public class Patient
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Address { get; set; }
        public string? DateOnly { get; set; }
        public string? Race { get; set; }
        public string? Gender { get; set; }

        public List<MedicalNotes>? MedicalNotes { get; set; }
    }
}
