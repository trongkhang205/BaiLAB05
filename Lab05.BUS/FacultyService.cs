using Lab05.DAL.Entities;
using System.Collections.Generic;
using System.Linq;

namespace Lab05.BUS
{
    public class FacultyService
    {
        private StudentModel context = new StudentModel();

        public List<Faculty> GetAll()
        {
            return context.Faculties.ToList();
        }

        public Faculty FindById(int facultyId)
        {
            return context.Faculties.FirstOrDefault(x => x.FacultyID == facultyId);
        }

        public void InsertUpdate(Faculty faculty)
        {
            var existing = context.Faculties.FirstOrDefault(f => f.FacultyID == faculty.FacultyID);
            if (existing == null)
            {
                faculty.FacultyID = context.Faculties.Any() ? context.Faculties.Max(f => f.FacultyID) + 1 : 1;
                context.Faculties.Add(faculty);
            }
            else
            {
                existing.FacultyName = faculty.FacultyName;
            }
            context.SaveChanges();
        }

        public void Delete(int facultyId)
        {
            var faculty = context.Faculties.FirstOrDefault(f => f.FacultyID == facultyId);
            if (faculty != null)
            {
                // Kiểm tra xem có sinh viên nào thuộc khoa này không
                var hasStudents = context.Students.Any(s => s.FacultyID == facultyId);
                var hasMajors = context.Majors.Any(m => m.FacultyID == facultyId);
                
                if (!hasStudents && !hasMajors)
                {
                    context.Faculties.Remove(faculty);
                    context.SaveChanges();
                }
            }
        }
    }
}