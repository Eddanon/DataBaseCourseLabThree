using DateBaseCourseLabThree.Data;
using DateBaseCourseLabThree.Models;
using Microsoft.EntityFrameworkCore;

namespace DateBaseCourseLabThree.Services
{
    internal class EmployeeService(TheSchoolDBContext context)
    {
        private readonly TheSchoolDBContext _context = context;

        public List<EmployeePosition> GetEmployeePositions()
        {
            return _context.EmployeePositions.ToList();
        }

        public List<Employee>? FilterEmployees(string filteringChoice, int? employeePositionToFilterBy)
        {
            Console.Clear();

            var employees = _context.Employees.Include(e => e.EmployeePosition).AsQueryable();

            if (filteringChoice == "Show employees by position" && employeePositionToFilterBy != null)
            {
                var employeePositionExists = _context.EmployeePositions.Any(e => e.EmployeePositionId == employeePositionToFilterBy);

                if (!employeePositionExists)
                {
                    return null;
                }

                employees = employees.Where(e => e.EmployeePositionId == employeePositionToFilterBy);
            }

            return employees.ToList();
        }

        public bool AddEmployee(string firstName, string lastName, DateOnly? employmentDate, int employeePositionId)
        {
            var employeePositionIdExists = _context.EmployeePositions.Any(ep => ep.EmployeePositionId == employeePositionId);
            
            if (!employeePositionIdExists)
            {
                return false;
            }

            var newEmployee = new Employee()
            {
                FirstName = firstName,
                LastName = lastName,
                EmploymentDate = employmentDate,
                EmployeePositionId = employeePositionId
            };

            _context.Employees.Add(newEmployee);
            _context.SaveChanges();

            return true;
        }
    }
}
