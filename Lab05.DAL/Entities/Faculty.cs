namespace Lab05.DAL.Entities
{
    public class Faculty
    {
        public int FacultyID { get; set; }
        public string FacultyName { get; set; }

        // Navigation properties
        public virtual ICollection<Major> Majors { get; set; }
        public virtual ICollection<Student> Students { get; set; }
    }
}