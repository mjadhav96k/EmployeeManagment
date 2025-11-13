using EmployeeManagementAPI.Models;
using EmployeeManagementAPI.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks.Dataflow;

namespace EmployeeManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeRepository _employeeRepository;
        public EmployeeController(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Employee>>> GetAllEmployess()
        {
            var list = await _employeeRepository.ListEmployees();
            return Ok(list);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Employee>> GetemployeeById(int id)
        {
            var employee = await _employeeRepository.GetEmployeeById(id);
            if (employee == null) { return NotFound(); }
            return Ok(employee);
        }

        [HttpPost]
        public async Task<ActionResult> CreateEmployee([FromBody] Employee employee)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var id = await _employeeRepository.CreateEmployeeAsync(employee);
            return Ok($"Employee Created with ID: { id}");
        }

        [HttpPut("UpdateEmployee/{id}")]
        public async Task<ActionResult> UpdateEmployee(int id, [FromBody] Employee employee)
        {
            if (id != employee.EmployeeID)
            { return BadRequest("ID Mismatch"); }
            var exists = await _employeeRepository.GetEmployeeById(id);
            if (exists == null) { return NotFound(); };
            var updated = await _employeeRepository.UpdateEmployeeAsync(id, employee);
            return Ok(updated);
        }

    }
}
