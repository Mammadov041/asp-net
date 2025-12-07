using System.ComponentModel;

namespace ASPlesson1Intro.Entities
{
    public class Employee
    {
        public int Id { get; set; }
        [DisplayName("Name")]
        public string Firstname { get; set; }
        [DisplayName("Surname")]
        public string Lastname { get; set; }
    }
}
