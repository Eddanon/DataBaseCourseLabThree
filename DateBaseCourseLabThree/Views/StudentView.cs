using DateBaseCourseLabThree.Enums;
using DateBaseCourseLabThree.Models;
using System.Globalization;
using System.Text.RegularExpressions;

namespace DateBaseCourseLabThree.Views
{
    internal class StudentView
    {
        public string DisplayMenu()
        {
            Console.Clear();
            Console.WriteLine("===== What do you want to do? =====");
            Console.WriteLine("[1] Sort the students and see the result\n" +
                              "[2] Select a class and view its students\n" +
                              "[3] Add a new student\n" +
                              "- Press any other key to go back");

            Console.Write("\nYour choice: ");
            string userInput = Console.ReadLine() ?? "";

            string choice = userInput switch
            {
                "1" => "Sort Students",
                "2" => "View students in class",
                "3" => "Add student",
                _ => "Go back"
            };

            return choice;
        }

        public (SortingMethod name, SortingMethod direction)? DisplayStudentSortingMenu()
        {
            Console.Clear();
            Console.WriteLine("Sort the students by...");
            Console.WriteLine("[1] First name\n" +
                              "[2] Last name\n");

            Console.Write("Your choice: ");
            string userInput = Console.ReadLine() ?? "";
            string? name;

            switch (userInput)
            {
                case "1":
                    name = "FirstName";
                    break;
                case "2":
                    name = "LastName";
                    break;
                default:
                    name = null;
                    break;
            }

            Console.WriteLine("\nWhat order to display them in?");
            Console.WriteLine("[1] Ascending\n" +
                              "[2] Descending\n");

            Console.Write("Your choice: ");
            userInput = Console.ReadLine() ?? "";
            string? order;

            switch (userInput)
            {
                case "1":
                    order = "Ascending";
                    break;
                case "2":
                    order = "Descending";
                    break;
                default:
                    order = null;
                    break;
            }

            if (Enum.TryParse(name, out SortingMethod nameToSortBy) && (Enum.TryParse(order, out SortingMethod orderForSorting)))
            {
                return (name: nameToSortBy, direction: orderForSorting);
            }
            else
            {
                return null;
            }
        }

        public void DisplayStudents(List<Student> students)
        {
            Console.Clear();
            foreach (var student in students)
            {
                Console.WriteLine($"* {student.Class.Name} | {student.FirstName} {student.LastName}");
            }
        }

        public int? DisplayChooseClassMenu(List<Class> classes)
        {
            Console.Clear();
            Console.WriteLine("===== All classes: =====\n");
            
            foreach (var c in classes)
            {
                Console.WriteLine($"[{c.ClassId}] {c.Name}");
            }

            Console.WriteLine("\nChoose a class\n");

            Console.Write("Your choice: ");
            string userInput = Console.ReadLine() ?? "";

            if (!int.TryParse(userInput, out int userChoice))
            {
                return null;
            }

            bool classExists = classes.Any(c => c.ClassId == userChoice);

            if (classExists)
            {
                return userChoice;
            }
            else
            {
                return null;
            }
        }

        public (string firstName, string lastName, string socialSecurityNumber, int classId)? DisplayAddStudentMenu(List<Class> classes)
        {
            Console.Clear();
            Console.WriteLine("===== Add a student: =====");

            Console.Write("\nFirst name: ");
            string firstName = Console.ReadLine() ?? "";

            Console.Write("\nLast name: ");
            string lastName = Console.ReadLine() ?? "";

            Console.WriteLine("\nSocial Security Number");
            Console.WriteLine("It must be in this format: YYYYMMDDXXXX");
            Console.Write("SSN: ");
            string socialSecurityNumber = Console.ReadLine() ?? "";

            if (!Regex.IsMatch(socialSecurityNumber, @"^\d{12}$"))
            {
                return null;
            }

            string datePart = socialSecurityNumber.Substring(0, 8);

            if (!DateOnly.TryParseExact(datePart, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly socialSecurityNumberDate))
            {
                return null;
            }

            var today = DateOnly.FromDateTime(DateTime.Today);

            int youngestBirthYear;
            int oldestBirthYear;

            // Allow students who have skipped a grade and those who repeated a grade

            // Fall condition
            if (today >= new DateOnly(today.Year, 7, 1))
            {
                youngestBirthYear = today.Year - 15;
                oldestBirthYear = today.Year - 19;
            }
            else // Spring condition
            {
                youngestBirthYear = today.Year - 16;
                oldestBirthYear = today.Year - 20;
            }

            if (socialSecurityNumberDate.Year > youngestBirthYear || socialSecurityNumberDate.Year < oldestBirthYear)
            {
                return null;
            }

            Console.WriteLine("\n- Which class does this student belong to?");
            foreach (var c in classes)
            {
                Console.WriteLine($"[{c.ClassId}] {c.Name}");
            }

            Console.Write("\nClass ID: ");
            string userChoiceClassId = Console.ReadLine() ?? "";

            if (!int.TryParse(userChoiceClassId, out int classId))
            {
                return null;
            }

            return (firstName: firstName, lastName: lastName, socialSecurityNumber: socialSecurityNumber, classId: classId);
        }
    }
}
