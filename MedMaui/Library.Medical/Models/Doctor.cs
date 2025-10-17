using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Medical.Models
{
    public class Doctor
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? LicenseNum { get; set; }
        public string? GraduationDate { get; set; }
        public string? Specializations { get; set; }

        public string Display
        {
            get
            {
                return ToString();
            }
        }
        public bool? Available { get; set; }

        public override string ToString()
        {
            return $"{Id}. {Name} - {Specializations} (License: {LicenseNum}, Graduated: {GraduationDate}, Available: {Available})";
        }

    }
}
