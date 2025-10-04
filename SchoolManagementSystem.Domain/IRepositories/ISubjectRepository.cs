using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagementSystem.Domain.IRepositories
{
    public interface ISubjectRepository
    {
        Task<IEnumerable<Entities.Subject>> GetAllSubjectsAsync();
        Task<Entities.Subject?> GetSubjectByIdAsync(int subjectId);
        Task<Entities.Subject> AddSubjectAsync(Entities.Subject newSubject);
        Task<Entities.Subject> UpdateSubjectAsync(Entities.Subject updatedSubject);
        Task<bool> DeleteSubjectAsync(int subjectId);
    }
}
