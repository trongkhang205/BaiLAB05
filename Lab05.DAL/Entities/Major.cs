namespace Lab05.DAL.Entities
{
    public class Major
    {
        public int MajorID { get; set; }
        public string Name { get; set; } // Theo đề bài
        public int FacultyID { get; set; }

        // Navigation property
        public virtual Faculty Faculty { get; set; }
        public virtual ICollection<Student> Students { get; set; }
    }
}