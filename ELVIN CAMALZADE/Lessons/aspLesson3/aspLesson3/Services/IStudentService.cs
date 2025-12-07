using aspLesson3.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace aspLesson3.Services
{
    public interface IStudentService
    {
        Task<List<Student>> GetAllByKey(string key = "");
        Task AddAsync(Student student);
    }
}
