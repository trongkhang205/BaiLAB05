using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab05.DAL.Entities
{
    public class StudentModel
    {
        private static List<Faculty> _faculties = new List<Faculty>
        {
            new Faculty { FacultyID = 1, FacultyName = "Công nghệ thông tin" },
            new Faculty { FacultyID = 2, FacultyName = "Kinh tế" },
            new Faculty { FacultyID = 3, FacultyName = "Ngoại ngữ" }
        };

        private static List<Major> _majors = new List<Major>
        {
            new Major { MajorID = 1, MajorName = "Khoa học máy tính", FacultyID = 1 },
            new Major { MajorID = 2, MajorName = "Hệ thống thông tin", FacultyID = 1 }
        };

        private static List<Student> _students = new List<Student>
        {
            new Student { StudentID = 1234567890, StudentName = "Nguyễn Văn A", FacultyID = 1, MajorID = 1, AverageScore = 8.5 },
            new Student { StudentID = 1234567891, StudentName = "Nguyễn Văn B", FacultyID = 1, MajorID = 2, AverageScore = 7.5 }
        };

        public List<Faculty> Faculties => _faculties;
        public List<Major> Majors => _majors;
        public List<Student> Students => _students;

        public void SaveChanges()
        {
            // Mock save - in real app would save to database
        }
    }
}