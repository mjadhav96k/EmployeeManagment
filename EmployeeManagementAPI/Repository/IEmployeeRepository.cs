using EmployeeManagementAPI.Models;

namespace EmployeeManagementAPI.Repository
{
    public interface IEmployeeRepository
    {
        Task<IEnumerable<Employee>> ListEmployees();
        Task<Employee> GetEmployeeById(int id);
        Task<int> CreateEmployeeAsync(Employee employee);
        Task<int> UpdateEmployeeAsync(int id, Employee emp);
    }
}
