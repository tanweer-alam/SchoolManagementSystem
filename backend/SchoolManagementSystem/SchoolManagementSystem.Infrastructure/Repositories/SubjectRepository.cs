using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Domain.Entities;
using SchoolManagementSystem.Domain.IRepositories;
using SchoolManagementSystem.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagementSystem.Infrastructure.Repositories
{
    public class SubjectRepository : ISubjectRepository
    {
        private readonly SchoolDbContext _context;
        public SubjectRepository(SchoolDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Subject>> GetAllSubjectsAsync()
        {
            return await _context.Subjects.ToListAsync();
        }

        public async Task<Subject?> GetSubjectByIdAsync(int subjectId)
        {
            return await _context.Subjects.FindAsync(subjectId);
        }
        public async Task<Subject> AddSubjectAsync(Subject newSubject)
        {
            _context.Subjects.Add(newSubject);
            await _context.SaveChangesAsync();
            return newSubject;
        }

        public async Task<bool> DeleteSubjectAsync(int subjectId)
        {
            var subject = await _context.Subjects.FindAsync(subjectId);

            if (subject == null)
            {
                return false;
            }
            _context.Subjects.Remove(subject);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<Subject> UpdateSubjectAsync(Subject updatedSubject)
        {
            var existingSubject = await _context.Subjects.FindAsync(updatedSubject.SubjectId);
            if (existingSubject == null)
                throw new KeyNotFoundException($"Subject with ID {updatedSubject.SubjectId} not found.");

            existingSubject.SubjectName = updatedSubject.SubjectName;
            existingSubject.ClassId = updatedSubject.ClassId;

            await _context.SaveChangesAsync();
            return existingSubject;
        }
    }
}
