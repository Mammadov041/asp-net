using aspLesson3.Entities;
using System.Collections.Generic;

namespace aspLesson3.Models
{
    public class StudentIndexViewModel
    {
        // public properties : 
        public List<Student> Students { get; set; }

        // parametric constructor : 
        public StudentIndexViewModel(List<Student> students)
        {
            Students = students;
        }
    }
}
