using Microsoft.Data.SqlClient;

namespace StudentManagementADO.Data
{
    public class DbConnection
    {
        private readonly IConfiguration _configuration;
        //This declares a variable that holds our application's configuration.
        public DbConnection (IConfiguration configuration)
            //a constructor.ASP.NET Core will provide the configuration object when this class is created through Dependency Injection.
        {
            _configuration = configuration;
            //Stores the configuration object so we can use it throughout the class.
        }

        public SqlConnection GetConnection()
        {
            string connectionString = _configuration.GetConnectionString("DefaultConnection");
            return new SqlConnection (connectionString);
        }
        
    }
}
