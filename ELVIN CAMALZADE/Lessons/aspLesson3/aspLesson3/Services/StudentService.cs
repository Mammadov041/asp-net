using aspLesson3.Entities;
using aspLesson3.Repositories.Abstracts;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace aspLesson3.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _studentRepository;

        public StudentService(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }
        public async Task AddAsync(Student student)
        {
           await _studentRepository.AddAsync(student);
        }

        public async Task<List<Student>> GetAllByKey(string key = "")
            => await _studentRepository.GetAllAsync(key);
    }
}
