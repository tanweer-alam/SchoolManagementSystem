using SchoolManagementSystem.Domain.Entities;
using SchoolManagementSystem.Domain.IRepositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SchoolManagementSystem.Application.Services
{
    public class ClassService
    {
        private readonly IClassRepository _classRepository;

        public ClassService(IClassRepository classRepository)
        {
            _classRepository = classRepository;
        }

        public Task<IEnumerable<Class>> GetAllClassesAsync()
        {
            return _classRepository.GetAllClassesAsync();
        }

        public Task<Class?> GetClassByIdAsync(int classId)
        {
            return _classRepository.GetClassByIdAsync(classId);
        }

        public Task<Class> AddClassAsync(Class newClass)
        {
            return _classRepository.AddClassAsync(newClass);
        }

        public Task<Class> UpdateClassAsync(Class updatedClass)
        {
            return _classRepository.UpdateClassAsync(updatedClass);
        }

        public Task<bool> DeleteClassAsync(int classId)
        {
            return _classRepository.DeleteClassAsync(classId);
        }
    }
}
