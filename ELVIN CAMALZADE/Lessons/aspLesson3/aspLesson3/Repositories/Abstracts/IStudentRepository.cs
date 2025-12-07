using aspLesson3.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace aspLesson3.Repositories.Abstracts
{
    public interface IStudentRepository
    {
        public Task<List<Student>> GetAllAsync(string key = "");
        Task AddAsync(Student student);
    }
}
