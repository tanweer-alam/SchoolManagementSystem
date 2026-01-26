using SchoolManagementSystem.Infrastructure.Repositories;

namespace SchoolManagementSystem.Tests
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
