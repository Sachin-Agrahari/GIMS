using EntityClass;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;


namespace DataAccess
{
    public class PendingActivity_Data
    {

        public List<PendingActivity> GetData(int DataType, int status, string Username)
        {
            string MS_LoginName = Username;// HttpContext.Current.Session["LoginName"].ToString();
            DataSet ds = new DataSet();

            string str = " Sp_PendingDashboard_Detail " + DataType + ",'01-Apr-2020','31-Mar-2021'," + status + ",'Accessories,Home Furnishing,Knitted,Woven,','','','0','0','','0','2','0','','','','" + MS_LoginName + "',1,'GG236' ";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
            List<PendingActivity> _PendingActivity = new List<PendingActivity>();
            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                _PendingActivity.Add(new PendingActivity
                {
                    ptymt = dr["ptymt"].ToString(),
                    Styleno = dr["Styleno"].ToString(),
                    Key_number = dr["Key_number"].ToString(),
                    Qty = Convert.ToInt32(dr["Qty"].ToString()),
                    Segments = dr["Segments"].ToString(),
                    Season = dr["season"].ToString(),
                    Description = dr["Description"].ToString(),
                    First_mode = dr["First_mode"].ToString(),
                    Status = dr["Status"].ToString(),
                    Country = dr["Country"].ToString(),
                    FIRST_DELIVERY_DATE = Convert.ToDateTime(dr["FIRST_DELIVERY_DATE"].ToString()),
                    SECOND_DELIVERY_DATE = Convert.ToDateTime(dr["SECOND_DELIVERY_DATE"].ToString()),
                    PREMISES = dr["PREMISES"].ToString(),
                });
            }
            return _PendingActivity;
        }

        public List<PendingActivity> GetCutting80PerData(int DataType, int status, string Username)
        {
            string MS_LoginName = Username;// HttpContext.Current.Session["LoginName"].ToString();
            DataSet ds = new DataSet();

            //string str = " Sp_PendingDashboard_Detail " + DataType + ",'01-Apr-2020','31-Mar-2021'," + status + ",'Accessories,Home Furnishing,Knitted,Woven,','','','0','0','','0','2','0','','','','" + MS_LoginName + "',1,'GG236' ";
            string str = "  sp_Cutting80Per '" + MS_LoginName + "'";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
            List<PendingActivity> _PendingActivity = new List<PendingActivity>();
            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                _PendingActivity.Add(new PendingActivity
                {
                    ptymt = dr["ptymt"].ToString(),
                    Styleno = dr["Styleno"].ToString(),
                    Key_number = dr["Key_number"].ToString(),
                    StyleID = Convert.ToInt32(dr["StyleID"].ToString()),
                    Qty = Convert.ToInt32(dr["Qty"].ToString()),
                    Cut_ord = Convert.ToInt32(dr["Cut_ord"].ToString()),
                    Cut_rec = Convert.ToInt32(dr["Cut_rec"].ToString()),
                    Segments = dr["Segments"].ToString(),
                    Season = dr["season"].ToString(),
                    Description = dr["Description"].ToString(),
                    First_mode = dr["First_mode"].ToString(),
                    Status = dr["Status"].ToString(),
                    Country = dr["Country"].ToString(),
                    FIRST_DELIVERY_DATE = Convert.ToDateTime(dr["FIRST_DELIVERY_DATE"].ToString()),
                    SECOND_DELIVERY_DATE = Convert.ToDateTime(dr["SECOND_DELIVERY_DATE"].ToString()),
                    PREMISES = dr["PREMISES"].ToString(),
                    CutPer = Convert.ToInt32(dr["CutPer"].ToString()),
                    AsFabric_per = Convert.ToInt32(dr["AsFabric_per"].ToString()),
                    CadCount = Convert.ToInt32(dr["CadCount"].ToString()),
                    CSCount = Convert.ToInt32(dr["CSCount"].ToString())
                });
            }
            return _PendingActivity;
        }


    }
}