using System;
using System.Collections.Generic;
using Library.Medical.Models;

namespace Api.Medical.Database
{
    public static class FakeDatabase
    {
        public static List<Patient> Patients { get; } = new List<Patient>
        {
            new Patient { Id = 1, Name = "Alice Smith", Address = "123 Main St", Birthday = new DateTime(1980, 1, 1), Race = "Caucasian", Gender = "Female" },
            new Patient { Id = 2, Name = "Bob Johnson", Address = "456 Oak Ave", Birthday = new DateTime(1990, 5, 12), Race = "Hispanic", Gender = "Male" }
        };
    }
}
