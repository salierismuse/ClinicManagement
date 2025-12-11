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
            var list = Filebase.Current.Patients.AsEnumerable();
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
            var patient = Filebase.Current.Patients.FirstOrDefault(p => p.Id == id);
            if (patient == null) return NotFound();
            return Ok(patient);
        }

        [HttpPost]
        public ActionResult<Patient> Post([FromBody] Patient patient)
        {
            if (patient == null) return BadRequest();

            var newPatient = Filebase.Current.AddOrUpdate(patient);
            return CreatedAtAction(nameof(GetById), new { id = newPatient.Id }, newPatient);
        }

        [HttpPut("{id}")]
        public ActionResult<Patient> Put(int id, [FromBody] Patient patient)
        {
            if (patient == null) return BadRequest();
            
            var existing = Filebase.Current.Patients.FirstOrDefault(p => p.Id == id);
            if (existing == null) return NotFound();

            // Ensure the ID is set correctly for the update
            patient.Id = id;
            var updated = Filebase.Current.AddOrUpdate(patient);

            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            var success = Filebase.Current.Delete(id);
            if (!success) return NotFound();
            return Ok();
        }
    }
}
