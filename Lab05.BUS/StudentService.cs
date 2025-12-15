using Lab05.DAL.Entities;
using System.Collections.Generic;
using System.Linq;

namespace Lab05.BUS
{
    public class StudentService
    {
        private StudentModel context = new StudentModel();

        public List<Student> GetAll()
        {
            return context.Students.ToList();
        }

        public List<Student> GetStudentsWithoutMajor()
        {
            return context.Students.Where(s => s.MajorID == 0).ToList();
        }

        public Student FindById(int studentId)
        {
            return context.Students.FirstOrDefault(x => x.StudentID == studentId);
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
                existing.StudentName = student.StudentName;
                existing.FacultyID = student.FacultyID;
                existing.MajorID = student.MajorID;
                existing.AverageScore = student.AverageScore;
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