using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Medical.Models
{
    public class MedicalNotes
    {
        public int Id { get; set; }
        public string? Diagnoses { get; set; }
        public string? Medication { get; set; }
    }
}
