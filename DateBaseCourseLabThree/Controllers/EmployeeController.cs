using DateBaseCourseLabThree.Services;
using DateBaseCourseLabThree.Views;

namespace DateBaseCourseLabThree.Controllers
{
    internal class EmployeeController(EmployeeService service, EmployeeView view)
    {
        private readonly EmployeeService _service = service;
        private readonly EmployeeView _view = view;
        
        public void Run()
        {
            string menuChoice = _view.DisplayMenu();

            switch (menuChoice)
            {
                case "View employees":
                    string filteringChoice = _view.DisplayEmployeeFilteringMenu();

                    switch (filteringChoice)
                    {
                        case "Display all employees":
                            var employees = _service.FilterEmployees(filteringChoice, null);

                            if (employees != null)
                            {
                                _view.DisplayEmployees(employees);
                            }

                            break;

                        case "Show employees by position":
                            var employeePositions = _service.GetEmployeePositions();

                            int? employeePosition = _view.DisplayEmployeePositionsMenu(employeePositions);

                            if (employeePosition == null)
                            {
                                Console.WriteLine("Please enter an integer.");
                            }
                            else
                            {
                                employees = _service.FilterEmployees(filteringChoice, employeePosition);

                                if (employees == null)
                                {
                                    Console.WriteLine("Please choose one of the valid positions.");
                                }
                                else
                                {
                                    _view.DisplayEmployees(employees);
                                }
                            }

                            break;

                        case "Go back":
                            break;
                    }

                    break;

                case "Add employee":
                    {
                        var employeePositions = _service.GetEmployeePositions();

                        var employee = _view.DisplayAddEmployeeMenu(employeePositions);

                        if (employee == null)
                        {
                            Console.WriteLine("Employee position ID must be an integer, and the employment date must be in the right format.");
                        }
                        else
                        {
                            var (firstName, lastName, employmentDate, employeePositionId) = employee.Value;

                            var couldAddEmployee = _service.AddEmployee(firstName, lastName, employmentDate, employeePositionId);

                            if (couldAddEmployee)
                            {
                                Console.WriteLine("The employee was successfully added!");
                            }
                            else
                            {
                                Console.WriteLine("You didn't enter a valid employee position ID.");
                            }
                        }

                        break;
                    }
                    

                case "Go back":
                    break;
            }
        }
    }
}
