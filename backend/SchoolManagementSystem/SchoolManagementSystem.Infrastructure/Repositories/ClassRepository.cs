using SchoolManagementSystem.Domain.IRepositories;
using SchoolManagementSystem.Domain.Entities;
using SchoolManagementSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace SchoolManagementSystem.Infrastructure.Repositories
{
    public class ClassRepository : IClassRepository
    {
        private readonly SchoolDbContext _context;

        public ClassRepository(SchoolDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Class>> GetAllClassesAsync()
        {
            return await _context.Classes.ToListAsync();
        }

        public async Task<Class?> GetClassByIdAsync(int classId)
        {
            return await _context.Classes.FindAsync(classId);
        }

        public async Task<Class> AddClassAsync(Class newClass)
        {
            _context.Classes.Add(newClass);
            await _context.SaveChangesAsync();
            return newClass;
        }

        public async Task<Class> UpdateClassAsync(Class updatedClass)
        {
            var existingClass = await _context.Classes.FindAsync(updatedClass.ClassId);
            if (existingClass == null)
                throw new KeyNotFoundException($"Class with ID {updatedClass.ClassId} not found.");

            existingClass.ClassName = updatedClass.ClassName;

            await _context.SaveChangesAsync();
            return existingClass;
        }

        public async Task<bool> DeleteClassAsync(int classId)
        {
            var classEntity = await _context.Classes.FindAsync(classId);
            if (classEntity == null)
                return false;

            _context.Classes.Remove(classEntity);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
