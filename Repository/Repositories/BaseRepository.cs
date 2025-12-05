using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;

namespace Repository.Repositories
{
    public class BaseRepository
    {
        private readonly string connectionString;

        public BaseRepository()
        {
            connectionString = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;
        }

        private SqlCommand CreateSQLCommand(SqlConnection conn, string storedProcedure, Dictionary<string, object> parameters)
        {
            try
            {
                SqlCommand cmd = new SqlCommand(storedProcedure, conn);
                cmd.CommandType = CommandType.StoredProcedure;

                if (parameters != null)
                {
                    foreach (var item in parameters)
                    {
                        cmd.Parameters.AddWithValue(item.Key, item.Value ?? DBNull.Value);
                    }
                }

                return cmd;
            }
            catch (SqlException err)
            {
                throw new Exception(string.Format("Error with SQL: {0}", err.Message));
            }
        }

        public DataTable GetDataWithStoredProcedure(string storedProcedure, Dictionary<string, object> parameters)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = CreateSQLCommand(conn, storedProcedure, parameters);
                    DataTable dt = new DataTable();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    conn.Close();
                    return dt;
                }
            }
            catch (SqlException err)
            {
                throw new Exception(string.Format("Error with SQL: {0}", err.Message));
            }
        }

        public void ExecuteStoredProcedure(string storedProcedure, Dictionary<string, object> parameters)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = CreateSQLCommand(conn, storedProcedure, parameters);
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }
            }
            catch (SqlException err)
            {
                throw new Exception(string.Format("Error with SQL: {0}", err.Message)); 
            }
        }



    }
}
