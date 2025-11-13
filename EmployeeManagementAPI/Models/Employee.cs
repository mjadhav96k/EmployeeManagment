namespace EmployeeManagementAPI.Models
{
    public class Employee
    {
        public int EmployeeID { get; set; }

        public string? EmployeeName { get; set; }

        public int DepartmentID { get; set; }

        public decimal Salary { get; set; }
    }
}
