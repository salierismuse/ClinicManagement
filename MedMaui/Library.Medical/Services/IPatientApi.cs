using Library.Medical.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Library.Medical.Services
{
    public interface IPatientApi
    {
        Task<List<Patient>> GetAllAsync(string? query = null);
        Task<Patient?> GetByIdAsync(int id);
        Task<Patient?> CreateAsync(Patient patient);
        Task<Patient?> UpdateAsync(int id, Patient patient);
        Task<bool> DeleteAsync(int id);
    }
}
