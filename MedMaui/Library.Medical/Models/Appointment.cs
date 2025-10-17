using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Library.Medical.Models; 

namespace Library.Medical.Models
{
    public class Appointment
    {
        public int Id { get; set; }
        public Doctor? Doctor { get; set; } 

        public string? DateTime { get; set; }
    }
}
