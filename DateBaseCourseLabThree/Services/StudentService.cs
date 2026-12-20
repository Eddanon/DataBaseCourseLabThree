using DateBaseCourseLabThree.Data;
using DateBaseCourseLabThree.Enums;
using DateBaseCourseLabThree.Models;
using Microsoft.EntityFrameworkCore;

namespace DateBaseCourseLabThree.Services
{
    internal class StudentService(TheSchoolDBContext context)
    {
        private readonly TheSchoolDBContext _context = context;

        public List<Student> SortStudents(SortingMethod name, SortingMethod direction)
        {
            var students = _context.Students.AsQueryable();

            if (name == SortingMethod.FirstName && direction == SortingMethod.Ascending)
            {
                students = students.OrderBy(s => s.FirstName);
            }

            else if (name == SortingMethod.FirstName && direction == SortingMethod.Descending)
            {
                students = students.OrderByDescending(s => s.FirstName);
            }

            else if (name == SortingMethod.LastName && direction == SortingMethod.Ascending)
            {
                students = students.OrderBy(s => s.LastName);
            }
            
            else if (name == SortingMethod.LastName && direction == SortingMethod.Descending)
            {
                students = students.OrderByDescending(s => s.LastName);
            }

            students = students.Include(s => s.Class);

            return students.ToList();
        }

        public List<Class> GetAllClasses()
        {
            return _context.Classes.ToList();
        }

        public List<Student> GetStudentsFromClass(int classId)
        {
            var students = _context.Students.Where(s => s.ClassId == classId);

            return students.ToList();
        }

        public bool AddStudent(string firstName, string lastName, string socialSecurityNumber, int classId)
        {
            var socialSecurityNumberExists = _context.Students.Any(s => s.SocialSecurityNumber == socialSecurityNumber);

            if (socialSecurityNumberExists)
            {
                return false;
            }
            
            var classExists = _context.Classes.Any(c => c.ClassId == classId);

            if (!classExists)
            {
                return false;
            }

            var newStudent = new Student()
            {
                FirstName = firstName,
                LastName = lastName,
                SocialSecurityNumber = socialSecurityNumber,
                ClassId = classId
            };

            _context.Students.Add(newStudent);
            _context.SaveChanges();

            return true;
        }
    }
}
