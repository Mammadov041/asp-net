using System.ComponentModel;

namespace ASPlesson1Intro.Models
{
    public class EmployeeDetailViewModel
    {
        [DisplayName("Name")]
        public string Firstname { get; set; }
        [DisplayName("Surname")]
        public string Lastname { get; set; }
    }
}