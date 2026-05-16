using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
using System.Drawing;

namespace UserControll
{
    internal class UserController
    {
        String connstring = @"Data Source=ANNEX-PC00;Initial Catalog = Windform_DB_ivan; User ID = Clemente.417584; Password=123456;TrustServerCertificate=True";

        public DataTable LoadData()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connstring))
            {

                conn.Open();

                string query = "select * from UserTable";
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                {
                    adapter.Fill(dt);
                }

                conn.Close();
            }
            return dt;

        }

        public void AddUser(string username, string password)
        {
            using (SqlConnection conn = new SqlConnection(connstring))
            {
                conn.Open();

                string query = "INSERT INTO UserTable(username, password) VALUES (@username, @password)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", password);
                    cmd.ExecuteNonQuery();
                }
                conn.Close();
            }
        }
    
    }

}
