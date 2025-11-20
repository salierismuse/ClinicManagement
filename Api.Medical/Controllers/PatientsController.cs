using System;
using System.Collections.Generic;
using System.Linq;
using Library.Medical.Models;
using Api.Medical.Database;
using Microsoft.AspNetCore.Mvc;

namespace Api.Medical.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientsController : ControllerBase
    {
        [HttpGet]
        public ActionResult<IEnumerable<Patient>> Get([FromQuery] string? query)
        {
            var list = FakeDatabase.Patients.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(query))
            {
                var q = query.Trim();
                list = list.Where(p =>
                    (!string.IsNullOrEmpty(p?.Name) && p.Name.Contains(q, StringComparison.OrdinalIgnoreCase))
                    || (!string.IsNullOrEmpty(p?.Address) && p.Address.Contains(q, StringComparison.OrdinalIgnoreCase))
                );
            }
            return Ok(list);
        }

        [HttpGet("{id}", Name = "GetPatientById")]
        public ActionResult<Patient> GetById(int id)
        {
            var patient = FakeDatabase.Patients.FirstOrDefault(p => p.Id == id);
            if (patient == null) return NotFound();
            return Ok(patient);
        }

        [HttpPost]
        public ActionResult<Patient> Post([FromBody] Patient patient)
        {
            if (patient == null) return BadRequest();

            var maxId = FakeDatabase.Patients.Any() ? FakeDatabase.Patients.Max(p => p.Id) : 0;
            patient.Id = maxId + 1;
            FakeDatabase.Patients.Add(patient);

            return CreatedAtAction(nameof(GetById), new { id = patient.Id }, patient);
        }

        [HttpPut("{id}")]
        public ActionResult<Patient> Put(int id, [FromBody] Patient patient)
        {
            if (patient == null) return BadRequest();
            var existing = FakeDatabase.Patients.FirstOrDefault(p => p.Id == id);
            if (existing == null) return NotFound();

            // update fields
            existing.Name = patient.Name;
            existing.Address = patient.Address;
            existing.Birthday = patient.Birthday;
            existing.Race = patient.Race;
            existing.Gender = patient.Gender;
            existing.MedicalNotes = patient.MedicalNotes ?? new List<MedicalNotes>();

            return Ok(existing);
        }

        [HttpDelete("{id}")]
        public ActionResult<Patient> Delete(int id)
        {
            var existing = FakeDatabase.Patients.FirstOrDefault(p => p.Id == id);
            if (existing == null) return NotFound();

            FakeDatabase.Patients.Remove(existing);
            return Ok(existing);
        }
    }
}
