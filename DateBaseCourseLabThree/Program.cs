using DateBaseCourseLabThree.Controllers;
using DateBaseCourseLabThree.Data;
using DateBaseCourseLabThree.Services;
using DateBaseCourseLabThree.Views;

// Edvard B.
// NET26
// 2026-12-20

namespace DateBaseCourseLabThree
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using TheSchoolDBContext context = new TheSchoolDBContext();

            // Dependency injection for student
            var studentService = new StudentService(context);
            var studentView = new StudentView();
            var studentController = new StudentController(studentService, studentView);

            // Dependency injection for employee
            var employeeService = new EmployeeService(context);
            var employeeView = new EmployeeView();
            var employeeController = new EmployeeController(employeeService, employeeView);

            bool isRunning = true;
            while (isRunning)
            {
                WaitForKeypress();
                
                Console.WriteLine("===== What do you want to do? =====");
                Console.WriteLine("[1] Manage students\n" +
                                  "[2] Manage employees\n" +
                                  "[0] Exit the program\n");

                Console.Write("Your choice: ");
                string userInput = Console.ReadLine() ?? "";

                switch (userInput)
                {
                    case "1":
                        studentController.Run();
                        break;
                    case "2":
                        employeeController.Run();
                        break;
                    case "0":
                        isRunning = false;
                        break;
                    default:
                        Console.WriteLine("Please enter one of the valid options.");
                        WaitForKeypress();
                        break;
                }
            }

        }

        static void WaitForKeypress()
        {
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey(false);
            Console.Clear();
        }
    }
}