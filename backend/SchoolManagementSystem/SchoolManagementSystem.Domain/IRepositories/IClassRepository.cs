using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagementSystem.Domain.IRepositories
{
    public interface IClassRepository
    {
        Task<IEnumerable<Entities.Class>> GetAllClassesAsync();
        Task<Entities.Class?> GetClassByIdAsync(int classId);
        Task<Entities.Class> AddClassAsync(Entities.Class newClass);
        Task<Entities.Class> UpdateClassAsync(Entities.Class updatedClass);
        Task<bool> DeleteClassAsync(int classId);
    }
}
