using Exit_Interview_Analytics.Models;
using System.Threading.Tasks;

namespace Exit_Interview_Analytics.Repositories
{
    public interface IEmployeeRepository
    {
        Task<Employee?> GetByEmployeeCodeAsync(string employeeCode);
        Task AddEmployeeAsync(Employee employee);
    }
}