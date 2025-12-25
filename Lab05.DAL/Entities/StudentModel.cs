using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Entity;

namespace Lab05.DAL.Entities
{
    public class StudentModel : DbContext
    {
        public StudentModel() : base("name=StudentModel")
        {
        }

        public DbSet<Faculty> Faculties { get; set; }
        public DbSet<Major> Majors { get; set; }
        public DbSet<Student> Students { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}