using Library.Medical.Models; 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Library.Medical.Models
{
    public class Appointment
    {
        public int Id { get; set; }
        public Doctor? doc { get; set; } 

        public  DateTime Time { get; set; }


        public string Display
        {
            get
            {
                return ToString();
            }
        }
        public override string ToString()
        {
            return $"{Id}. {doc} - Time/Date: {Time})";
        }
    }
}
