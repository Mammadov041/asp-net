
using ASPlesson1Intro.Entities;
using ASPlesson1Intro.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace ASPlesson1Intro.Controllers
{
    public class HomeController : Controller
    {
        // HLD : 
        //private readonly ILogger<HomeController> _logger;

        //public HomeController(ILogger<HomeController> logger)
        //{
        //    _logger = logger;
        //}

        public string Index()
        {
            // return View();
            return "HELLO From Index action";
        }

        public IActionResult Index2()
        {
            return Ok();
        }

        public IActionResult Index3()
        {
            return NotFound();
        }

        public IActionResult Index4()
        {
            return BadRequest();
        }

        public IActionResult Employees()
        {
            List<Employee> employees = new List<Employee>
            {
                new Employee
                {
                    Id = 1,
                    Firstname = "Saed",
                    Lastname = "Mamedov"
                },
                new Employee{
                    Id = 2,
                    Firstname = "Muhammed",
                    Lastname = "Nabiyev"
                },
                new Employee{
                    Id = 3,
                    Firstname = "Turqay",
                    Lastname = "Mamedov"
                }
            };

            List<string> cities = new List<string>()
            {
                "BAKU","CANADA","AZERBAIJAN"
            };

            var vm = new EmployeeListViewModel
            {
                Employees = employees,
                Cities = cities,
            };
            return View(vm);

        }

        public IActionResult GetById(int id)
        {
            List<Employee> employees = new List<Employee>()
            {
                new Employee()
                {
                    Id = 1,
                    Firstname = "Saed",
                    Lastname = "Mamedov"
                },
                new Employee(){
                    Id = 2,
                    Firstname = "Muhammed",
                    Lastname = "Nabiyev"
                },
                new Employee(){
                    Id = 3,
                    Firstname = "Turqay",
                    Lastname = "Mamedov"
                }
            };

          var item = employees.FirstOrDefault(e => e.Id == id);
            // return Json(item);
            if(item != null)
            {
                var vm = new EmployeeDetailViewModel
                {
                    Firstname = item.Firstname,
                    Lastname = item.Lastname,
                };
                return View("EmployeeDetail", vm);
            }
            else
            {
                // return RedirectToAction(nameof(Employees));
                 return View("NotFound", "Employee does not exsist !");
                // return Redirect("/home/employees");
                // return RedirectToAction(nameof(GetById),new {id =1});
            }

        }

        public IActionResult Filter(string key,string sort)
        {
            List<Employee> employees = new List<Employee>()
            {
                new Employee()
                {
                    Id = 1,
                    Firstname = "Saed",
                    Lastname = "Mamedov"
                },
                new Employee(){
                    Id = 2,
                    Firstname = "Muhammed",
                    Lastname = "Nabiyev"
                },
                new Employee(){
                    Id = 3,
                    Firstname = "Turqay",
                    Lastname = "Mamedov"
                }
            };

           var result = employees.Where(e => e.Firstname.Contains(key));
            if (sort == "a-z") result = result.OrderBy(e => e.Firstname);
            if (sort == "z-a") result = result.OrderByDescending(e => e.Firstname);

            var vm = new EmployeeListViewModel
            {
                Employees = result.ToList(),
                Cities = null
            };
            return View("Employees",vm);
        }

            // HELEKI LAZIM DEYIL : 
            //public IActionResult Privacy()
            //{
            //    return View();
            //}

            //[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
            //public IActionResult Error()
            //{
            //    return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
            //}
        }
}
