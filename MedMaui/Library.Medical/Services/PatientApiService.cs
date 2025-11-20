using Library.Medical.Models;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace Library.Medical.Services
{
    public class PatientApiService : IPatientApi
    {
        private readonly HttpClient _http;
        public PatientApiService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<Patient>> GetAllAsync(string? query = null)
        {
            var url = "api/patients";
            if (!string.IsNullOrWhiteSpace(query))
                url += "?query=" + Uri.EscapeDataString(query);

            var res = await _http.GetFromJsonAsync<List<Patient>>(url);
            return res ?? new List<Patient>();
        }

        public async Task<Patient?> GetByIdAsync(int id)
        {
            return await _http.GetFromJsonAsync<Patient>($"api/patients/{id}");
        }

        public async Task<Patient?> CreateAsync(Patient patient)
        {
            var resp = await _http.PostAsJsonAsync("api/patients", patient);
            if (resp.IsSuccessStatusCode)
            {
                return await resp.Content.ReadFromJsonAsync<Patient>();
            }
            return null;
        }

        public async Task<Patient?> UpdateAsync(int id, Patient patient)
        {
            var resp = await _http.PutAsJsonAsync($"api/patients/{id}", patient);
            if (resp.IsSuccessStatusCode)
            {
                return await resp.Content.ReadFromJsonAsync<Patient>();
            }
            return null;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var resp = await _http.DeleteAsync($"api/patients/{id}");
            return resp.IsSuccessStatusCode;
        }
    }
}
