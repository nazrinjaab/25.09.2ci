using sql25._09.Data;
using sql25._09.Models;
using sql25._09.Services;
using System.Data;
using System.Data.SqlClient;

namespace sql25._09
{
    internal class Program
    {
        static void Main(string[] args)
        {

            string coonectionString = "server=localhost;database=Task2509;trusted_connection=true;integrated security=true;";
            SqlConnection conn = new SqlConnection(coonectionString);
            conn.Open();
            SqlCommand command = new SqlCommand("INSERT INTO Students VALUES('Nazrin','Abbasova',20)", conn);
            int result = command.ExecuteNonQuery();
            conn.Close();
            if (result > 0)
            {
                Console.WriteLine("success");
            }
            else
            {
                Console.WriteLine("not");
            }

            SqlDataAdapter query = new SqlDataAdapter("SELECT * FROM Students", conn);
            DataTable table = new DataTable();
            query.Fill(table);
            conn.Close();

            foreach (DataRow item in table.Rows)
            {
                Console.WriteLine(item[0] + " " + item[1] + " " + item[2] + " " + item[3]);
            }

            Sql sql = new Sql();
            //sql.ExecuteCommand("INSERT INTO Students VALUES('Cabbar','Cabbarov',45)");
            sql.ExecuteQuery("SELECT * FROM Students");
            StudentService service = new();
            Student student = new Student()
            {
                Name = "Test",
                Surname = "Testov",
                Age = 16
            }
            ;
            service.Add(student);

        }

        
    }   
}
 