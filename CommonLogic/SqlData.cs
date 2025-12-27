using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommonLogic
{
    public static class SqlData
    {
        public static DataTable GetDataTable(string Con,string str)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(Con))
            {
                SqlConnectionStringBuilder connectionStringBuilder = new SqlConnectionStringBuilder(con.ConnectionString);
                connectionStringBuilder.ConnectTimeout = 0;
                con.ConnectionString = connectionStringBuilder.ConnectionString;

                using (SqlCommand cmd = new SqlCommand(str, con))
                {
                    con.Open();
                    cmd.CommandTimeout = con.ConnectionTimeout;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();

                }
            }
            return dt;
        }

        public static DataSet GetDataSet(string Con, string str)
        {
            DataSet dt = new DataSet();
            using (SqlConnection con = new SqlConnection(Con))
            {
                SqlConnectionStringBuilder connectionStringBuilder = new SqlConnectionStringBuilder(con.ConnectionString);
                connectionStringBuilder.ConnectTimeout = 0;
                con.ConnectionString = connectionStringBuilder.ConnectionString;

                using (SqlCommand cmd = new SqlCommand(str, con))
                {
                    con.Open();
                    cmd.CommandTimeout = con.ConnectionTimeout;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();

                }
            }
            return dt;
        }

        public static DataSet GetDataSetParameter(string Con, string str, SqlParameter[] sqlParameter)
        {
            DataSet dt = new DataSet();
            using (SqlConnection con = new SqlConnection(Con))
            {
                SqlConnectionStringBuilder connectionStringBuilder = new SqlConnectionStringBuilder(con.ConnectionString);
                connectionStringBuilder.ConnectTimeout = 0;
                con.ConnectionString = connectionStringBuilder.ConnectionString;

                using (SqlCommand cmd = new SqlCommand(str, con))
                {
                    con.Open();
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandTimeout = con.ConnectionTimeout;
                    foreach (var p in sqlParameter)
                    {
                        if(p.Value != null)
                        {
                            cmd.Parameters.Add(p);
                        }
                    }
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();

                }
            }
            return dt;
        }

        public static DataTable ToDataTable<T>(List<T> list)
        {
            DataTable table = new DataTable();
            System.Reflection.PropertyInfo[] properties = typeof(T).GetProperties();
            foreach (System.Reflection.PropertyInfo property in properties)
            {
                table.Columns.Add(property.Name, Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType);
            }
            foreach (T item in list)
            {
                DataRow row = table.NewRow();
                foreach (System.Reflection.PropertyInfo property in properties)
                {
                    row[property.Name] = property.GetValue(item, null) ?? DBNull.Value;
                }
                table.Rows.Add(row);
            }
            return table;
        }
    }
}
