using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SchoolManagementSystem.Domain.Entities;
using SchoolManagementSystem.Domain.IRepositories;

namespace SchoolManagementSystem.Application.Services
{
    public class SubjectService
    {
        private readonly ISubjectRepository _subjectRepository;

        public SubjectService(ISubjectRepository subjectRepository)
        {
            _subjectRepository = subjectRepository;
        }

        public Task<IEnumerable<Subject>> GetAllSubjectsAsync()
        {
            return _subjectRepository.GetAllSubjectsAsync();
        }

        public Task<Subject?> GetSubjectByIdAsync(int subjectId)
        {
            return _subjectRepository.GetSubjectByIdAsync(subjectId);
        }

        public Task<Subject> AddSubjectAsync(Subject newSubject)
        {
            return _subjectRepository.AddSubjectAsync(newSubject);
        }

        public Task<Subject> UpdateSubjectAsync(Subject updatedSubject)
        {
            return _subjectRepository.UpdateSubjectAsync(updatedSubject);
        }

        public Task<bool> DeleteSubjectAsync(int subjectId)
        {
            return _subjectRepository.DeleteSubjectAsync(subjectId);
        }
    }
}
