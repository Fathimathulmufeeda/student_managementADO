using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using StudentManagementADO.Data;
using StudentManagementADO.models;
using StudentManagementADO.models;
using System.Data;
using static System.Net.WebRequestMethods;

namespace StudentManagementADO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly DbConnection _dbConnection;
        public StudentsController(DbConnection dbConnection)
        {
            _dbConnection=dbConnection;
        }

        [HttpGet("test-controller")]
        //"test-controller" end point name
        public IActionResult TestConnection()
            //- IActionResult – represents the HTTP response returned by the method.
        {
            using (SqlConnection con = _dbConnection.GetConnection())
            {
                con.Open();
                return Ok("Database connected automatically");
            }
        }

        [HttpGet]
        public IActionResult GetStudent()
        {
            List<Student> students = new List<Student>();
            using (SqlConnection con= _dbConnection.GetConnection())
            {
                con.Open();
                string query = "SELECT * FROM Students";
                //Stores the query that retrieves all student records.
                SqlCommand cmd = new SqlCommand(query, con);
                //Connects the SQL query with our open database connection.
                SqlDataReader reader= cmd.ExecuteReader();
                //Executes the query and gives us a SqlDataReader to read the returned records.
                while (reader.Read())
                {

                    Student student = new Student();

                    student.SID = Convert.ToInt32(reader["SID"]);
                    student.SNAME = reader["SNAME"].ToString();
                    student.SAGE = Convert.ToInt32(reader["SAGE"]);
                    student.EMAIL = reader["EMAIL"].ToString();
                    student.DEPARTMENT = reader["DEPARTMENT"].ToString();

                    students.Add(student);
                }
            }
            return Ok(students);
        }

        [HttpPost]
        public IActionResult AddStudent([FromBody] Student student)
        {
            using SqlConnection con = _dbConnection.GetConnection();
            con.Open();

            string query = @"INSERT INTO Students
        (SNAME, SAGE, EMAIL, DEPARTMENT)
        VALUES (@name, @age, @email, @department)";

            using SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@name", student.SNAME);
            cmd.Parameters.AddWithValue("@age", student.SAGE);
            cmd.Parameters.AddWithValue("@email", (object?)student.EMAIL ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@department", (object?)student.DEPARTMENT ?? DBNull.Value);

            int rows = cmd.ExecuteNonQuery();

            return Ok($"Rows inserted: {rows}");
        }


        [HttpPut("{id}")]
        public IActionResult UpdateStudent(int id, [FromBody] Student student)
        {
            using SqlConnection con = _dbConnection.GetConnection();
            con.Open();

            string query = @"UPDATE Students
        SET SNAME = @name, SAGE = @age,
            EMAIL = @email, DEPARTMENT = @department
        WHERE SID = @id";

            using SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@name", student.SNAME);
            cmd.Parameters.AddWithValue("@age", student.SAGE);
            cmd.Parameters.AddWithValue("@email", (object?)student.EMAIL ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@department", (object?)student.DEPARTMENT ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@id", id);

            int rows = cmd.ExecuteNonQuery();

            if (rows == 0)
                return NotFound($"No student found with id {id}");

            return Ok($"Rows updated: {rows}");
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id)
        {
            using SqlConnection con = _dbConnection.GetConnection();
            con.Open();

            string query = "DELETE FROM Students WHERE SID = @id";

            using SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@id", id);

            int rows = cmd.ExecuteNonQuery();

            if (rows == 0)
                return NotFound($"No student found with id {id}");

            return Ok($"Rows deleted: {rows}");
        }


        [HttpGet("get-dataset")]
        public IActionResult GetStudentsDataSet()
        {
            using SqlConnection con = _dbConnection.GetConnection();

            string query = "SELECT * FROM Students";

            SqlDataAdapter adapter = new SqlDataAdapter(query, con);
            //It takes the SQL query and connection.It will retrieve the student records.
            DataSet ds = new DataSet();
            //Creates an empty in-memory storage object.
            adapter.Fill(ds, "Students");

            return Ok(ds.Tables["Students"]);
        }

        [HttpPut("update-age/{id}/{age}")]
        public IActionResult UpdateStudentAge(int id, int age)
        {
            using SqlConnection con = _dbConnection.GetConnection();

            string query = "SELECT * FROM Students";

            SqlDataAdapter adapter = new SqlDataAdapter(query, con);

            DataSet ds = new DataSet();

            adapter.Fill(ds, "Students");
            ds.Tables["Students"]!.PrimaryKey =
            new DataColumn[] { ds.Tables["Students"]!.Columns["SID"]! };

            SqlCommandBuilder builder = new SqlCommandBuilder(adapter);

            DataTable dt = ds.Tables["Students"]!;

            DataRow? row = dt.Rows.Find(id);
            if (row == null)
            {
                return NotFound("Student not found");
            }

            row["SAGE"] = age;

            adapter.Update(ds, "Students");

            return Ok("Student age updated successfully");
        }
        [HttpGet("filter-by-age/{age}")]
        public IActionResult FilterStudentsByAge(int age)
        {
            using SqlConnection con = _dbConnection.GetConnection();

            string query = "SELECT * FROM Students";

            SqlDataAdapter adapter = new SqlDataAdapter(query, con);

            DataSet ds = new DataSet();

            adapter.Fill(ds, "Students");

            DataTable dt = ds.Tables["Students"]!;

            DataView view = new DataView(dt);

            view.RowFilter = $"SAGE > {age}";

            var students = view.ToTable()
                .AsEnumerable()
                .Select(row => new
                {
                    SID = row.Field<int>("SID"),
                    SNAME = row.Field<string>("SNAME"),
                    SAGE = row.Field<int>("SAGE"),
                    EMAIL = row.Field<string>("EMAIL"),
                    DEPARTMENT = row.Field<string>("DEPARTMENT")
                })
                .ToList();

            return Ok(students);
        }
    }
}
