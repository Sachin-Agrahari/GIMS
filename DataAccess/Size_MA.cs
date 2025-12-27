using EntityClass;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;

namespace DataAccess
{
    public class Size_MA
    {
        public tblSize_MA GetSize_MA(int id)
        {
            string str = " Select * from SIZE_MA where 1=1 ";
            if (id > 0)
                str += " and id = '" + id + "'    ";
          

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            tblSize_MA _Size_MA = new tblSize_MA();

            foreach (DataRow dr in dt.Rows)
            {
                _Size_MA.id = Convert.ToInt32(dr["id"].ToString());
                _Size_MA.size_type = dr["size_type"].ToString();
                _Size_MA.S1 = dr["S1"].ToString();
                _Size_MA.S2 = dr["S2"].ToString();
                _Size_MA.S3 = dr["S3"].ToString();
                _Size_MA.S4 = dr["S4"].ToString();
                _Size_MA.S5 = dr["S5"].ToString();
                _Size_MA.S6 = dr["S6"].ToString();
                _Size_MA.S7 = dr["S7"].ToString();
                _Size_MA.S8 = dr["S8"].ToString();
                _Size_MA.S9 = dr["S9"].ToString();
                _Size_MA.S10 = dr["S10"].ToString();
                _Size_MA.S11 = dr["S11"].ToString();
                _Size_MA.S12 = dr["S12"].ToString();
                _Size_MA.S13 = dr["S13"].ToString();
                _Size_MA.S14 = dr["S14"].ToString();
                _Size_MA.S15 = dr["S15"].ToString();
            }
            return _Size_MA;
        }

        public List<tblSize_MA> GetSize_MAList(int id, string type)
        {
            string str = " Select * from SIZE_MA where 1=1 ";
            if (id > 0)
                str += " and id = '" + id + "'    ";
            if (type != "")
                str += " and type = '" + type + "'    ";

            List<tblSize_MA> Size_MAs = new List<tblSize_MA>();
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            tblSize_MA _Size_MA = new tblSize_MA();

            foreach (DataRow dr in dt.Rows)
            {
                _Size_MA = new tblSize_MA();
                _Size_MA.id = Convert.ToInt32(dr["id"].ToString());
                _Size_MA.size_type = dr["size_type"].ToString();
                _Size_MA.S1 = dr["S1"].ToString();
                _Size_MA.S2 = dr["S2"].ToString();
                _Size_MA.S3 = dr["S3"].ToString();
                _Size_MA.S4 = dr["S4"].ToString();
                _Size_MA.S5 = dr["S5"].ToString();
                _Size_MA.S6 = dr["S6"].ToString();
                _Size_MA.S7 = dr["S7"].ToString();
                _Size_MA.S8 = dr["S8"].ToString();
                _Size_MA.S9 = dr["S9"].ToString();
                _Size_MA.S10 = dr["S10"].ToString();
                _Size_MA.S11 = dr["S11"].ToString();
                _Size_MA.S12 = dr["S12"].ToString();
                _Size_MA.S13 = dr["S13"].ToString();
                _Size_MA.S14 = dr["S14"].ToString();
                _Size_MA.S15 = dr["S15"].ToString();

                Size_MAs.Add(_Size_MA);
            }
            return Size_MAs;
        }
    }
}
