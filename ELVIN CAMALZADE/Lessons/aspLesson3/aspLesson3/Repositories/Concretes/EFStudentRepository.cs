using aspLesson3.Data;
using aspLesson3.Entities;
using aspLesson3.Repositories.Abstracts;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace aspLesson3.Repositories.Concretes
{
    public class EFStudentRepository : IStudentRepository
    {
        private readonly StudentDbContext _context;
        public EFStudentRepository(StudentDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(Student student)
        {
            await _context.Students.AddAsync(student);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Student>> GetAllAsync(string key = "")
        {
            var keyCode = key.ToLower().Trim();
            return keyCode != "" ? await _context.Students
                .Where(s => s.Firstname.ToLower()
                .Contains(keyCode)).ToListAsync() : await _context.Students.ToListAsync();
        }
    }
}
