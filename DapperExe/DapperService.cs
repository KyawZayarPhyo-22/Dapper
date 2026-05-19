using Dapper;
using Microsoft.Data.SqlClient;

namespace DapperExe;

public class DapperService
{
    private readonly SqlConnectionStringBuilder _connectionString;

    public DapperService()
    {
        _connectionString = new SqlConnectionStringBuilder();
        _connectionString.DataSource = ".";
        _connectionString.InitialCatalog = "AdoDotNet";
        _connectionString.UserID = "sa";
        _connectionString.Password = "sasa@123";
        _connectionString.TrustServerCertificate = true;
    }

    public void Read()
    {
        using (SqlConnection connection = new SqlConnection(_connectionString?.ConnectionString))
        {
            connection.Open();
            Console.WriteLine("Connection Open");
            string sql = "Select * from Student";
            List<Student> reader = connection.Query<Student>(sql).ToList();

            foreach (var item in reader)
            {
                // Console.WriteLine(item.StudentId);
                // Console.WriteLine(item.StudentName);
                // Console.WriteLine(item.age);
                // Console.WriteLine(item.gender);
                System.Console.WriteLine($"{item.StudentId} {item.StudentName} {item.age} {item.gender}");
            }
        }





    }

    public void Create()
    {
        using(SqlConnection connection = new SqlConnection(_connectionString?.ConnectionString))
        {
            connection.Open();
            Console.WriteLine("Connection Open");
            string sql = "insert into Student values('Linn',20,'Male')";
            var result = connection.Execute(sql);
            var response = result > 0 ? "Success" : "Failed";
            Console.WriteLine(response);
    }
    }

    public void Edit()
    {
      using (SqlConnection connection = new SqlConnection(_connectionString?.ConnectionString))
        {
            connection.Open();
            Console.WriteLine("Connection Open");
            string sql = "SELECT * FROM Student WHERE StudentId=1";
            Student result = connection.Query<Student>(sql).FirstOrDefault();
         
   
            System.Console.WriteLine(result.StudentId + result.StudentName + result.age + result.gender);
        }
    }

    public void Update()
    {
        using(SqlConnection connection = new SqlConnection(_connectionString?.ConnectionString))
        {
            connection.Open();
            Console.WriteLine("Connection Open");
            string sql = "update Student set StudentName='Kyaw' where StudentId=1";
            int result = connection.Execute(sql);
            var response = result > 0 ? "Success" : "Failed";
            Console.WriteLine(response);
        }
    }

    public void Delete()
    {
        using(SqlConnection connection = new SqlConnection(_connectionString?.ConnectionString))
        {
            connection.Open();
            Console.WriteLine("Connection Open");
            string sql = "delete from Student where StudentId=16";
            int result = connection.Execute(sql);
            var response = result > 0 ? "Success" : "Failed";
            Console.WriteLine(response);
        }
    }




}
