using aspLesson3.Entities;

namespace aspLesson3.Models
{
    public class StudentAddViewModel
    {
        // public properties : 
        public Student NewStudent { get; set; }

        // methods : 
        public StudentAddViewModel(Student newStudent)
        {
            NewStudent = newStudent;
        }
    }
}
