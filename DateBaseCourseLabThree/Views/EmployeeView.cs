using DateBaseCourseLabThree.Models;

namespace DateBaseCourseLabThree.Views
{
    internal class EmployeeView
    {
        public string DisplayMenu()
        {
            Console.Clear();
            Console.WriteLine("===== What do you want to do? =====");
            Console.WriteLine("[1] View employees\n" +
                              "[2] Add a new employee\n" +
                              "- Press any other key to go back");

            Console.Write("\nYour choice: ");
            string userInput = Console.ReadLine() ?? "";

            string choice = userInput switch
            {
                "1" => "View employees",
                "2" => "Add employee",
                _ => "Go back"
            };

            return choice;
        }

        public string DisplayEmployeeFilteringMenu()
        {
            Console.Clear();
            Console.WriteLine("===== What do you want to do? =====");
            Console.WriteLine("[1] Display all employees\n" +
                              "[2] Show employees by position\n" +
                              "- Press any other key to go back");

            Console.Write("\nYour choice: ");
            string userInput = Console.ReadLine() ?? "";

            string result = userInput switch
            {
                "1" => "Display all employees",
                "2" => "Show employees by position",
                _ => "Go back"
            };

            return result;
        }

        public int? DisplayEmployeePositionsMenu(List<EmployeePosition> employeePositions)
        {
            Console.Clear();
            Console.WriteLine("===== Which type of employee? =====\n");
            
            foreach (var employeePosition in employeePositions)
            {
                Console.WriteLine($"[{employeePosition.EmployeePositionId}] {employeePosition.Name}");
            }

            Console.WriteLine("\nYour choice: ");
            string userInput = Console.ReadLine() ?? "";

            if (!int.TryParse(userInput, out int userChoice))
            {
                return null;
            }

            return userChoice;
        }

        public void DisplayEmployees(List<Employee>employees)
        {
            Console.Clear();
            Console.WriteLine("===== Employees =====\n");

            foreach (var employee in employees)
            {
                Console.WriteLine($"* {employee.EmployeePosition.Name} | {employee.FirstName} {employee.LastName}");
            }
        }

        public (string firstName, string lastName, DateOnly? employmentDate, int employeePositionId)? DisplayAddEmployeeMenu(List<EmployeePosition> employeePositions)
        {
            Console.Clear();
            Console.WriteLine("===== Add an employee: =====");

            Console.WriteLine("\nWhich position does this employee have?");
            foreach (var employeePosition in employeePositions)
            {
                Console.WriteLine($"[{employeePosition.EmployeePositionId}] {employeePosition.Name}");
            }
                
            Console.Write("\nPosition ID: ");
            string statedEmployeePositionId = Console.ReadLine() ?? "";

            if (!int.TryParse(statedEmployeePositionId, out int employeePositionId))
            {
                return null;
            }

            Console.Write("\nFirst name: ");
            string firstName = Console.ReadLine() ?? "";
                
            Console.Write("\nLast name: ");
            string lastName = Console.ReadLine() ?? "";
                
            Console.WriteLine("\nEmployment date");
            Console.WriteLine("Must be in this format: YYYY-MM-DD");
            Console.Write("Date: ");
            string statedEmploymentDate = Console.ReadLine() ?? "";
                        
            if (!DateOnly.TryParseExact(statedEmploymentDate, "yyyy-MM-dd", out DateOnly employmentDateNotNullable))
            {
                return null;
            }

            DateOnly? employmentDate = employmentDateNotNullable;

            return (firstName: firstName, lastName: lastName, employmentDate: employmentDate, employeePositionId: employeePositionId);
        }

    }
}
