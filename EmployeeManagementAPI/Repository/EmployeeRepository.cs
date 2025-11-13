using EmployeeManagementAPI.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace EmployeeManagementAPI.Repository
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly string _connectionString;
        private readonly ILogger<EmployeeRepository> _logger;
        public EmployeeRepository(IConfiguration configuration, ILogger<EmployeeRepository> logger) 
        { 
            _connectionString = configuration.GetConnectionString("DBConnectionString");
            _logger = logger;
        }

        public async Task<IEnumerable<Employee>> ListEmployees()
        {
            try
            {
                var employees = new List<Employee>();
                await using (SqlConnection con = new SqlConnection(_connectionString))
                {
                    await using (SqlCommand cmd = new SqlCommand("USP_GetAllEmployees", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        await con.OpenAsync();
                        SqlDataReader reader = await cmd.ExecuteReaderAsync();

                        int ordEmployeeID = reader.GetOrdinal("EmployeeID");
                        int ordEmployeeName = reader.GetOrdinal("EmployeeName");
                        int ordDepartmentID = reader.GetOrdinal("DepartmentID");
                        int ordSalary = reader.GetOrdinal("Salary");
                        while (await reader.ReadAsync())
                        {
                            Employee employee = new Employee
                            {
                                EmployeeID = reader.IsDBNull(ordEmployeeID) ? 0 : reader.GetInt32(ordEmployeeID),
                                EmployeeName = reader.IsDBNull(ordEmployeeName) ? null : reader.GetString(ordEmployeeName),
                                DepartmentID = reader.IsDBNull(ordDepartmentID) ? 0 : reader.GetInt32(ordDepartmentID),
                                Salary = reader.IsDBNull(ordSalary) ? 0 : reader.GetDecimal(ordSalary)
                            };
                            employees.Add(employee);
                        }
                    }
                }
                return employees;
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async Task<Employee> GetEmployeeById(int id)
        {
            try
            {
                await using (SqlConnection con = new SqlConnection(_connectionString))
                {
                    await using (SqlCommand cmd = new SqlCommand("USP_GetEmployeeByID", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("ID", id);
                        await con.OpenAsync();
                        SqlDataReader reader = await cmd.ExecuteReaderAsync();

                        int ordEmployeeID = reader.GetOrdinal("EmployeeID");
                        int ordEmployeeName = reader.GetOrdinal("EmployeeName");
                        int ordDepartmentID = reader.GetOrdinal("DepartmentID");
                        int ordSalary = reader.GetOrdinal("Salary");

                        while (reader.Read())
                        {
                            return new Employee
                            {
                                EmployeeID = reader.IsDBNull(ordEmployeeID) ? 0 : reader.GetInt32(ordEmployeeID),
                                EmployeeName = reader.IsDBNull(ordEmployeeName) ? null : reader.GetString(ordEmployeeName),
                                DepartmentID = reader.IsDBNull(ordDepartmentID) ? 0 : reader.GetInt32(ordDepartmentID),
                                Salary = reader.IsDBNull(ordSalary) ? 0 : reader.GetDecimal(ordSalary)
                            };
                        }
                    }
                }
                return null;
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async Task<int> CreateEmployeeAsync(Employee employee)
        {
            try
            {
                await using (SqlConnection con = new SqlConnection(_connectionString))
                {
                    await using (SqlCommand cmd = new SqlCommand("USP_CreateEmployee", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        //SqlParameter employeeID = new SqlParameter("@EmployeeID", SqlDbType.Int)
                        //{
                        //    Direction = ParameterDirection.Output
                        //};
                        //cmd.Parameters.Add(employeeID);
                        cmd.Parameters.AddWithValue("@EmployeeName", employee.EmployeeName);
                        cmd.Parameters.AddWithValue("@DepartmentID", employee.DepartmentID);
                        cmd.Parameters.AddWithValue("@Salary", employee.Salary);
                        await con.OpenAsync();
                        var result = await cmd.ExecuteScalarAsync();
                        //var idValue = employeeID.Value;
                        //_logger.LogInformation($"Employee ID with out param: {employeeID}");
                        _logger.LogInformation($"Employee Created with ID: {result}");
                        return Convert.ToInt32(result);
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }

        }

        public async Task<int> UpdateEmployeeAsync(int id, Employee emp)
        {
            try
            {
                await using (SqlConnection con = new SqlConnection(_connectionString))
                {
                    await using (SqlCommand cmd = new SqlCommand("USP_UpdateEmployeeByID", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@EmployeeID", id);
                        cmd.Parameters.AddWithValue("@EmployeeName", (object?)emp.EmployeeName ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@DepartmentID", emp.DepartmentID);
                        cmd.Parameters.AddWithValue("@Salary", emp.Salary);

                        await con.OpenAsync();
                        int rowsAffected = await cmd.ExecuteNonQueryAsync();
                        return rowsAffected;
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        
    }

}
