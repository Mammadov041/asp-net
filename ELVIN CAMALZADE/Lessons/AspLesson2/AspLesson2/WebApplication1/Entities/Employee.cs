using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Entities
{
    public class Employee
    {
        public int Id { get; set; }

        [DisplayName("Name")]
        [Required(ErrorMessage ="Name is Required !")]
        public string Firstname { get; set; }

        [DisplayName("Surname")]
        [Required(ErrorMessage = "Surname is Required !")]
        [MinLength(5,ErrorMessage = "Minimum length of Surname must be 5 !")]
        public string Lastname { get; set; }

        [Range(1,12,ErrorMessage ="Score should be around 1 and 12 !")]
        public int Point { get; set; }
    }
}
