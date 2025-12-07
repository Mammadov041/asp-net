using Microsoft.AspNetCore.Razor.TagHelpers;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using WebApplication1.Entities;

namespace WebApplication1.TagHelpers
{
    [HtmlTargetElement("employee-list")]
    public class EmployeeListTagHelper : TagHelper
    {
        private const string listCountAttributeName = "count";

        [HtmlAttributeName(listCountAttributeName)]
        public int ListCount { get; set; }

        private const string listFilterAttributeName = "sort";

        [HtmlAttributeName(listFilterAttributeName)]
        public string ListFilter { get; set; }

        public static List<Employee> Employees { get; set; } = new List<Employee>
            {
                new Employee
                {
                    Id=1,
                    Firstname="Mehemmed",
                    Lastname="Nebiyev",
                    Point = 12,
                },
                new Employee
                {
                    Id=2,
                     Firstname="Seid",
                      Lastname="Memmedov",
                      Point = 12,
                },
                new Employee
                {
                    Id=3,
                    Firstname="Turqay",
                    Lastname="Memmedov",
                    Point = 12,
                }
            };

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            //base.Process(context, output);
            output.TagName = "section";
            var sb = new StringBuilder();
            var query = Employees.Take(ListCount);
            if (ListFilter.ToLower() == "z-a") query = query.OrderByDescending(e => e.Firstname);
            else if(ListFilter.ToLower() == "a-z") query = query.OrderBy(e => e.Firstname);
            foreach (var item in query) {
                sb.AppendFormat("<h2><a href='/home/GetById/{0}'>{1}</a></h2>",item.Id,item.Firstname);
            }
            output.Content.SetHtmlContent(sb.ToString());
        }
    }
}
