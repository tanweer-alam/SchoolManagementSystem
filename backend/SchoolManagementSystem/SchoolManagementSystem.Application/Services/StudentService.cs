using SchoolManagementSystem.Domain.Entities;
using SchoolManagementSystem.Domain.IRepositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagementSystem.Application.Services
{
    public class StudentService
    {
        private readonly IStudentRepository _studentRepository;
        public StudentService(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        public async Task<IEnumerable<Student>> GetAllSubjectsAsync()
        {
            return await _studentRepository.GetAllStudentsAsync();
        }
    }
}
