using Microsoft.VisualStudio.TestTools.UnitTesting;
using SchoolManagementSystem.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagementSystem.Test.SchoolManagementSystem.Infrastructure.Tests
{
    [TestClass]
    public class SubjectADORepositoryTests
    {
        private SubjectADORepository _subjectRepository;
        [TestInitialize]
        public void Setup()
        {
            _subjectRepository = new SubjectADORepository();
        }

        [TestMethod]
        public void GetAllSubjects_Test()
        {
            //Act
            var subject = _subjectRepository.GetAllSubjects();

            //Assert
            Assert.IsNotNull(subject);
            Assert.IsTrue(subject.Any());
        }
    }
}
