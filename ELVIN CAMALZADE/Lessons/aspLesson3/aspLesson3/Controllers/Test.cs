using aspLesson3.Services;
using Microsoft.AspNetCore.Mvc;

namespace aspLesson3.Controllers
{
    public class Test : Controller
    {
        private readonly ICalculator _calculator;

        public Test(ICalculator calculator)
        {
            _calculator = calculator;
        }

        public string Index()
        {
            return $"Data is {_calculator.Calculate(50)}";
        }
    }
}
