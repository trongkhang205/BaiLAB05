using Lab05.DAL.Entities;
using System.Collections.Generic;
using System.Linq;
using System.Data.Entity;

namespace Lab05.BUS
{
    public class MajorService
    {
        private StudentModel context = new StudentModel();

        public List<Major> GetAll()
        {
            return context.Majors.Include(m => m.Faculty).ToList();
        }

        public List<Major> GetByFacultyId(int facultyId)
        {
            return context.Majors.Include(m => m.Faculty)
                                .Where(m => m.FacultyID == facultyId).ToList();
        }

        public Major FindById(int majorId)
        {
            return context.Majors.Include(m => m.Faculty)
                                .FirstOrDefault(x => x.MajorID == majorId);
        }

        public void InsertUpdate(Major major)
        {
            var existing = context.Majors.FirstOrDefault(m => m.MajorID == major.MajorID);
            if (existing == null)
            {
                major.MajorID = context.Majors.Any() ? context.Majors.Max(m => m.MajorID) + 1 : 1;
                context.Majors.Add(major);
            }
            else
            {
                existing.Name = major.Name;
                existing.FacultyID = major.FacultyID;
            }
            context.SaveChanges();
        }

        public void Delete(int majorId)
        {
            var major = context.Majors.FirstOrDefault(m => m.MajorID == majorId);
            if (major != null)
            {
                context.Majors.Remove(major);
                context.SaveChanges();
            }
        }
    }
}