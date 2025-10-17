﻿using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Library.Medical.Models;

namespace Library.Medical.Services
{
    public class PatientServiceProxy
    {
        private List<Patient?> patients;

        private PatientServiceProxy()
        {
            patients = new List<Patient?>();
        }

        private static PatientServiceProxy? instance;
        private static object instanceLock = new object();

        public static PatientServiceProxy Current
        {
            get
            {
                lock (instanceLock)
                {
                    if (instance == null)
                    {
                        instance = new PatientServiceProxy();
                    }
                }
                return instance;
            }
        }

        public List<Patient?> Patients
        {
            get
            {
                return patients;
            }
        }

        public Patient? AddOrUpdate(Patient? patient)
        {
            if (patient == null)
            {
                return null;
            }

            if (patient.Id <= 0)
            {
                var maxId = -1;
                if (patients.Any())
                {
                    maxId = patients.Select(p => p?.Id ?? -1).Max();
                }
                else
                {
                    maxId = 0;
                }
                patient.Id = ++maxId;
                patients.Add(patient);
            }
            else
            {
                var patientToEdit = Patients.FirstOrDefault(p => (p?.Id ?? 0) == patient.Id);
                if (patientToEdit != null)
                {
                    var index = Patients.IndexOf(patientToEdit);
                    Patients.RemoveAt(index);
                    patients.Insert(index, patient);
                }
            }

            return patient;
        }

        public Patient? Delete(int id)
        {
            var patientToDelete = patients
                .Where(p => p != null)
                .FirstOrDefault(p => (p?.Id ?? -1) == id);

            patients.Remove(patientToDelete);
            return patientToDelete;
        }
    }
}