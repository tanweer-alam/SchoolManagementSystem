using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace SchoolManagementSystem.Infrastructure.Repositories
{
    public class SubjectADORepository
    {
        private const string ConnectionString = "Server=.;Initial Catalog=SchoolManagementSystem;Integrated Security=True;Connect Timeout=30;Encrypt=False;TrustServerCertificate=False;ApplicationIntent=ReadWrite;MultiSubnetFailover=False";

        public IEnumerable<Domain.Entities.Subject> GetAllSubjects()
        {
            var subjects = new List<Domain.Entities.Subject>();
            using (SqlConnection sqlconnection = new SqlConnection(ConnectionString))
            {
                sqlconnection.Open();
                string query = "SELECT SubjectId, SubjectName, ClassId FROM Subject";
                using (SqlCommand cmd = new SqlCommand(query, sqlconnection))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var subject = new Domain.Entities.Subject
                            {
                                SubjectId = reader.GetInt32(0),
                                SubjectName = reader.GetString(1),
                                ClassId = reader.GetInt32(2)
                            };
                            subjects.Add(subject);
                        }
                    }
                }
            }
            return subjects;
        }
    }
}
