using Lab05.DAL.Entities;
using System.Collections.Generic;
using System.Linq;
using System.Data.Entity;

namespace Lab05.BUS
{
    public class StudentService
    {
        private StudentModel context = new StudentModel();

        public List<Student> GetAll()
        {
            return context.Students.Include(s => s.Faculty).Include(s => s.Major).ToList();
        }

        public List<Student> GetAllHasNoMajor()
        {
            return context.Students.Include(s => s.Faculty).Include(s => s.Major)
                                  .Where(s => s.MajorID == null).ToList();
        }

        public Student FindById(int studentId)
        {
            return context.Students.Include(s => s.Faculty).Include(s => s.Major)
                                  .FirstOrDefault(x => x.StudentID == studentId);
        }

        public void InsertUpdate(Student student)
        {
            var existing = context.Students.FirstOrDefault(s => s.StudentID == student.StudentID);
            if (existing == null)
            {
                context.Students.Add(student);
            }
            else
            {
                existing.FullName = student.FullName;
                existing.FacultyID = student.FacultyID;
                existing.MajorID = student.MajorID;
                existing.AverageScore = student.AverageScore;
                existing.Avatar = student.Avatar;
            }
            context.SaveChanges();
        }

        public void Delete(int studentId)
        {
            var student = context.Students.FirstOrDefault(s => s.StudentID == studentId);
            if (student != null)
            {
                context.Students.Remove(student);
                context.SaveChanges();
            }
        }
    }
}