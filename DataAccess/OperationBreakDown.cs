using EntityClass;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;

namespace DataAccess
{
    public class OperationBreakDown
    {
        //public List<tbllineNo> GetLineNo(int StyleID,string Desc)
        //{
        //    string str = " Select TASrno,compcode from TALinePlanMaster where style ="+ StyleID + " and Garment ='"+ Desc + "' ";
        //    DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];

        //    List<tbllineNo> lineNos = new List<tbllineNo>();
        //  //  lineNos = SqlConnect.ConvertDataTable<tbllineNo>(dt);

        //    foreach (DataRow dr in dt.Rows)
        //    {
        //        lineNos.Add(new tbllineNo
        //        {
        //            id = Convert.ToInt32(dr["id"].ToString()),
        //            lineNo = dr["lineNo"].ToString(),
        //            StitchToProduction = CommonModule.ConvertStringToInt(dr["StitchToProduction"].ToString())
        //        });
        //    }

        //    return lineNos;
        //}

        public List<Dictionary<string, object>> GetOB_Operation(int StyleID, string Desc)
        {
            List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
            string str = " Select TASrno,compcode from TALinePlanMaster where style =" + StyleID + " ";
            if (Desc != "")
                str += " and Garment ='" + Desc + "' ";
            DataTable dtHead = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            if (dtHead.Rows.Count > 0)
            {

                Dictionary<string, object> row;
                str = "Select Sno id,Operation Reason,Operation RemarkText,Req_Machine from TALinePlanDetails where TASrno ='" + dtHead.Rows[0]["TASrno"].ToString() + "' and compcode ='" + dtHead.Rows[0]["compcode"].ToString() + "' Order by Sno";
                DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];

                foreach (DataRow dr in dt.Rows)
                {
                    row = new Dictionary<string, object>();
                    foreach (DataColumn col in dt.Columns)
                    {
                        row.Add(col.ColumnName, dr[col]);
                    }
                    rows.Add(row);
                }
            }

            return rows;

        }


    }
}