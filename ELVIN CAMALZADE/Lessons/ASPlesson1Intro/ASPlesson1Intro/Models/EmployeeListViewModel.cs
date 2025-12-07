using ASPlesson1Intro.Entities;
using System.Collections.Generic;

namespace ASPlesson1Intro.Models
{
    public class EmployeeListViewModel
    {
        public List<Employee> Employees { get; set; }
        public List<string> Cities { get; set; }
    }
}
