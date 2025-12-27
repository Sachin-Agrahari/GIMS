using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Web;

namespace DataAccess
{
    public static class SqlConnect
    {
        public static DataSet ExecuteData(string str)
        {
            SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
            SqlConnectionStringBuilder connectionStringBuilder = new SqlConnectionStringBuilder(connection.ConnectionString);
            DataSet ds = new DataSet();
            connectionStringBuilder.ConnectTimeout = 0;
            connection.ConnectionString = connectionStringBuilder.ConnectionString;
            //connection.Open();
            SqlCommand command = new SqlCommand(str, connection);
            command.CommandType = CommandType.Text;
            command.CommandTimeout = connection.ConnectionTimeout;
            SqlDataAdapter da = new SqlDataAdapter(command);
            //command.ExecuteNonQuery();            
            //  connection.Close();                  
            da.Fill(ds);
            return ds;
        }

        public static DataSet ExecuteDataPara(string str, SqlParameter[] objPara)
        {
            SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
            SqlConnectionStringBuilder connectionStringBuilder = new SqlConnectionStringBuilder(connection.ConnectionString);
            DataSet ds = new DataSet();
            connectionStringBuilder.ConnectTimeout = 0;
            connection.ConnectionString = connectionStringBuilder.ConnectionString;
            //connection.Open();
            SqlCommand command = new SqlCommand(str, connection);
            command.CommandType = CommandType.StoredProcedure;
            command.CommandTimeout = connection.ConnectionTimeout;
            foreach (SqlParameter obj in objPara)
            {
                command.Parameters.AddWithValue(obj.ParameterName.ToString().Trim(), obj.Value.ToString());
            }

            SqlDataAdapter da = new SqlDataAdapter(command);
            //command.ExecuteNonQuery();            
            //  connection.Close();                  
            da.Fill(ds);
            return ds;
        }

        public static List<T> ConvertDataTable<T>(DataTable dt)
        {
            List<T> data = new List<T>();
            foreach (DataRow row in dt.Rows)
            {
                T item = GetItem<T>(row);
                data.Add(item);
            }
            return data;
        }

        public static T GetItem<T>(DataRow dr)
        {
            Type temp = typeof(T);
            T obj = Activator.CreateInstance<T>();

            foreach (DataColumn column in dr.Table.Columns)
            {
                foreach (PropertyInfo pro in temp.GetProperties())
                {
                    if (pro.Name == column.ColumnName)
                        pro.SetValue(obj, dr[column.ColumnName], null);
                    else
                        continue;
                }
            }
            return obj;
        }

    }
}