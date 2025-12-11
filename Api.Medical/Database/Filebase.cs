using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Library.Medical.Models;

namespace Api.Medical.Database
{
    public class Filebase
    {
        private string _root;
        private string _patientRoot;
        private static Filebase _instance;

        public static Filebase Current
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new Filebase();
                }
                return _instance;
            }
        }

        private Filebase()
        {
            _root = @"C:\temp";
            _patientRoot = $"{_root}\\Patients";
            
            if (!Directory.Exists(_root))
            {
                Directory.CreateDirectory(_root);
            }
            if (!Directory.Exists(_patientRoot))
            {
                Directory.CreateDirectory(_patientRoot);
            }
        }

        public int LastPatientId
        {
            get
            {
                if (Patients.Any())
                {
                    return Patients.Select(x => x.Id).Max();
                }
                return 0;
            }
        }

        public Patient AddOrUpdate(Patient patient)
        {
            // set up a new Id if one doesn't already exist
            if (patient.Id <= 0)
            {
                patient.Id = LastPatientId + 1;
            }

            // go to the right place
            string path = $"{_patientRoot}\\{patient.Id}.json";

            // if the item has been previously persisted
            if (File.Exists(path))
            {
                // blow it up
                File.Delete(path);
            }

            // write the file
            var json = JsonSerializer.Serialize(patient);
            File.WriteAllText(path, json);

            // return the item, which now has an id
            return patient;
        }

        public List<Patient> Patients
        {
            get
            {
                var root = new DirectoryInfo(_patientRoot);
                var _patients = new List<Patient>();
                foreach (var patientFile in root.GetFiles("*.json"))
                {
                    try 
                    {
                        var text = File.ReadAllText(patientFile.FullName);
                        var patient = JsonSerializer.Deserialize<Patient>(text);
                        if (patient != null)
                        {
                            _patients.Add(patient);
                        }
                    }
                    catch
                    {
                        // ignore bad files
                    }
                }
                return _patients;
            }
        }

        public bool Delete(int id)
        {
            string path = $"{_patientRoot}\\{id}.json";
            if (File.Exists(path))
            {
                File.Delete(path);
                return true;
            }
            return false;
        }
    }
}
