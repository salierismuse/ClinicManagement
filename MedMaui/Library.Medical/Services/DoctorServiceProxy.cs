using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Library.Medical.Models;

namespace Library.Medical.Services
{
    public class DoctorServiceProxy
    {
        private List<Doctor?> doctors;

        private DoctorServiceProxy()
        {
            doctors = new List<Doctor?>();
        }

        private static DoctorServiceProxy? instance;
        private static object instanceLock = new object();

        public static DoctorServiceProxy Current
        {
            get
            {
                lock (instanceLock)
                {
                    if (instance == null)
                    {
                        instance = new DoctorServiceProxy();
                    }
                }
                return instance;
            }
        }

        public List<Doctor?> Doctors
        {
            get
            {
                return doctors;
            }
        }

        public Doctor? AddOrUpdate(Doctor? doctor)
        {
            if (doctor == null)
            {
                return null;
            }

            if (doctor.Id <= 0)
            {
                var maxId = -1;
                if (doctors.Any())
                {
                    maxId = doctors.Select(d => d?.Id ?? -1).Max();
                }
                else
                {
                    maxId = 0;
                }
                doctor.Id = ++maxId;
                doctors.Add(doctor);
            }
            else
            {
                var doctorToEdit = Doctors.FirstOrDefault(d => (d?.Id ?? 0) == doctor.Id);
                if (doctorToEdit != null)
                {
                    var index = Doctors.IndexOf(doctorToEdit);
                    Doctors.RemoveAt(index);
                    doctors.Insert(index, doctor);
                }
            }

            return doctor;
        }

        public Doctor? Delete(int id)
        {
            var doctorToDelete = doctors
                .Where(d => d != null)
                .FirstOrDefault(d => (d?.Id ?? -1) == id);

            doctors.Remove(doctorToDelete);
            return doctorToDelete;
        }
    }
}