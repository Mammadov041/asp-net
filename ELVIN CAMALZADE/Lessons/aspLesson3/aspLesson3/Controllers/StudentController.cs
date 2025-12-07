using aspLesson3.Models;
using aspLesson3.Services;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace aspLesson3.Controllers
{
    public class StudentController : Controller
    {
        private readonly IStudentService _studentService;

        public StudentController(IStudentService studentService)
        {
            _studentService = studentService;
        }
        public async Task<IActionResult> Index(string key = "")
        {
            var items = await _studentService.GetAllByKey(key);
            var vm = new StudentIndexViewModel(items);
            return View(vm);
        }
    }
}
