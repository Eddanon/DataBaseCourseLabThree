using DateBaseCourseLabThree.Services;
using DateBaseCourseLabThree.Views;

namespace DateBaseCourseLabThree.Controllers
{
    internal class StudentController(StudentService service, StudentView view)
    {
        private readonly StudentService _service = service;
        private readonly StudentView _view = view;

        public void Run()
        {
            string menuChoice = _view.DisplayMenu();

            switch (menuChoice)
            {
                case "Sort Students":
                    var sortingMethod = _view.DisplayStudentSortingMenu();

                    if (sortingMethod == null)
                    {
                        Console.WriteLine("\nInvalid input");
                        break;
                    }
                    
                    var (name, direction) = sortingMethod.Value;
                    var students = _service.SortStudents(name, direction);

                    _view.DisplayStudents(students);

                    break;

                case "View students in class":
                    {
                        var classes = _service.GetAllClasses();

                        var userClassChoice = _view.DisplayChooseClassMenu(classes);

                        if (userClassChoice.HasValue)
                        {
                            var studentsFromClass = _service.GetStudentsFromClass(userClassChoice.Value);

                            _view.DisplayStudents(studentsFromClass);
                        }
                        else
                        {
                            Console.WriteLine("You either entered a non integer value, or a class that doesn't exist.");
                        }
                        break;
                    }
                    

                case "Add student":
                    {
                        var classes = _service.GetAllClasses();
                        
                        var studentToAdd = _view.DisplayAddStudentMenu(classes);

                        if (studentToAdd.HasValue)
                        {
                            var (firstName, lastName, socialSecurityNumber, classId) = studentToAdd.Value;

                            var couldAddStudent = _service.AddStudent(firstName, lastName, socialSecurityNumber, classId);

                            if (couldAddStudent == true)
                            {
                                Console.WriteLine("The student was successfully added!");
                            }
                            else
                            {
                                Console.WriteLine("A student with that social security number already exists, or the class ID you stated doesn't exist.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Make sure you inserted a SSN in the right format with a valid year for a high school student, and that the Class ID is an integer.");
                        }

                        break;
                    }

                case "Go back":
                    break;
            }

        }

    }
}

