using sql25._09.Data;
using sql25._09.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sql25._09.Services
{
    internal class StudentService
    {
        private static Sql _sql = new();
        public void Add(Student student)
        {
            int result = _sql.ExecuteCommand("INSERT INTO Student VALUES('{student.Name}','{student.Surname}',{student.Agde})");
            if (result > 0)
            {
                Console.WriteLine("success");
            }
            else 
            {
                Console.WriteLine("fail");
            }
        }
        public List<Student> GetAll()
        {
            DataTable table = _sql.ExecuteQuery("SELECT * FROM Students");
            List<Student> students = new();
            foreach (DataRow item in table.Rows)
            {
                Student student = new Student
                {
                    Id = (int)item["ID"],
                    Name = (string)item["Name"],
                    Surname = (string)item["Surame"],
                    Age = (int)item["Age"]
                };
                students.Add(student);
            }
            return students;
        }       

        public Student? GetId( int id)
        {
            DataTable table = _sql.ExecuteQuery("SELECT * FROM Students WHERE Id={id}");
            if (table.Rows.Count == 0)
                return null;
           DataRow row = table.Rows[0];
            return new Student
            {
                Id = (int)row["ID"],
                Name = (string)row["Name"],
                Surname = (string)row["Surame"],
                Age = (int)row["Age"]
            };
            

        }

        public void Update (Student student)
        {
            int result = _sql.ExecuteCommand("UPDATE Students SET(Name='{student.Name}',Surname='{student.Surname}',Age={student.Agde})");
            if (result > 0)
            {
                Console.WriteLine("success");
            }
            else
            {
                Console.WriteLine("fail");
            }
        }

        public void Remove (int id)
        {
            int result = _sql.ExecuteCommand("DELETE FROM Students WHERE Id={id}");
            if (result > 0)
            {
                Console.WriteLine("success");
            }
            else
            {
                Console.WriteLine("fail");
            }
        }

    }
}
