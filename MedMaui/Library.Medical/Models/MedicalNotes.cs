using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Library.Medical.Models
{
    public class MedicalNotes
    {
        public int Id { get; set; }
        public string? Diagnoses { get; set; }
        public string? Medication { get; set; }

        public string Display
        {
            get
            {
                return ToString();
            }
        }

        public override string ToString()
        {
            return $"{Id}. {Diagnoses} - {Medication}";
        }
    }



  }

