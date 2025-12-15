namespace Lab05.DAL.Entities
{
    public class Student
    {
        public int StudentID { get; set; }
        public string StudentName { get; set; }
        public double AverageScore { get; set; }
        public int FacultyID { get; set; }
        public int MajorID { get; set; }
    }
}