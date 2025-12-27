using EntityClass;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess
{
    public class StyleSpecsheet
    {

        public DataTable GetStyleImage(int? id, int? StyleID)
        {
            DataTable dt = new DataTable();

            string str = "Select * from style_specsheet where 1=1 ";
            if (id != null)
                str += " and id = " + id;
            if (id != null)
                str += " and StyleId = " + StyleID;
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
              CommandType.Text, str).Tables[0];
            //tblStyleSpecsheet _styleSpec = new tblStyleSpecsheet();
            //foreach (DataRow row in dt.Rows)
            //{
            //    _styleSpec.id = CommonModule.ConvertStringToInt(row["id"].ToString());
            //    _styleSpec.StyleId = CommonModule.ConvertStringToInt(row["StyleId"].ToString());
            //    _styleSpec.spec_sheet = row["spec_sheet"] != null ? CommonModule.String_To_Bytes2(row["spec_sheet"].ToString()) : null;
            //    _styleSpec.spec_sheet2 = row["spec_sheet2"] != null ? CommonModule.String_To_Bytes2(row["spec_sheet2"].ToString()) : null;
            //}
            return dt;
        }

        //public bool CheckGarmentImage(int? id, int? StyleID)
        //{
        //    tblStyleSpecsheet _styleSpec = new tblStyleSpecsheet();
        //    _styleSpec.id = GetStyleImage(id, StyleID).id;

        //    if (_styleSpec == null)
        //        return false;
        //    {
        //        if (_styleSpec.spec_sheet2 == null)
        //            return false;
        //        else
        //            return true;

        //    }
        //}

        public void UpdateGarmentImage(byte[] Image, int StyleID)
        {
            string str = "";
            if (GetStyleImage(0, StyleID).Rows.Count  == 0)
            {
                str = " insert into style_specsheet(StyleId) values(" + StyleID + ") ";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
            }

            string strcon = ConfigurationManager.ConnectionStrings["ConnectionString"].ToString();
            SqlConnection connection = new SqlConnection(strcon);
            connection.Open();
            str = " update style_specsheet Set spec_sheet2=@spec_sheet where StyleId=" + StyleID;
            SqlCommand cmd = new SqlCommand(str, connection);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@spec_sheet", Image);
            cmd.ExecuteNonQuery();

            connection.Close();

        }

    }
}
