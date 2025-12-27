using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace GIMS.ExportOrder.Entry.Approval
{
    public partial class PendingPORateApproval : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        #region "SAVE::UPDATE
        [WebMethod]
        public static string SaveData(PO_Pending[] _PO_Pending)
        {
            string ret = "0";
            string ip = "";
            string strHostName = "";
            strHostName = System.Net.Dns.GetHostName();
            IPHostEntry ipEntry = System.Net.Dns.GetHostEntry(strHostName);
            IPAddress[] addr = ipEntry.AddressList;
            ip = addr[1].ToString();
            if (HttpContext.Current.Session["LoginName"].ToString() == "")
            {
                ret = "88";
                return ret;
            }
            var CompCode = HttpContext.Current.Session["CookieConnection"].ToString();

            try
            {

                var LoginName = HttpContext.Current.Session["LoginName"].ToString();
                string StrQry = "";
       
                var PONO = "";
                foreach (PO_Pending row in _PO_Pending.ToList())
                {
                    if (!PONO.Contains(row.PO_No))
                    {
                        StrQry = " Sp_PoLog  '" + row.PO_No + "', '" + row.CompCode + "','Before','Rate Approval','" + LoginName + "','A'";
                        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrQry);
                        PONO += "," + row.PO_No;
                    }

                    StrQry = "update Po_Acc Set Rate_Type_App='Y'  where po_no = '" + row.PO_No + "' and CompCode ='" +  row.CompCode 
                        + "' and Accessory= '" + row.Acc_ID + "' and Type = '" + row.Typ_ID + "' ";
                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrQry);
                }
                PONO = "";
                foreach (PO_Pending row in _PO_Pending.ToList())
                {
                    if (!PONO.Contains(row.PO_No))
                    {
                        StrQry = " Sp_PoLog  '" + row.PO_No + "', '" + row.CompCode + "','After','Rate Approval','" + LoginName + "','A'";
                        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrQry);
                        PONO += "," + row.PO_No;
                    }
                }

                ret = "";
            }
            catch
            {
                ret = "0";
            }

            return ret;

        }

        #endregion
        public class PO_Pending
        {
            public string PO_No { get; set; }
            public string CompCode { get; set; }
            public string Acc_ID { get; set; }
            public string Typ_ID { get; set; }
            public string v_RATE_TYPE { get; set; }
        }


        [WebMethod]
        public static List<Dictionary<string, object>> BindReportGrid()
        {
            DataTable dt = new DataTable();
            string str = "";
            str = "Sp_Pending_Po_Rate_Approval";

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
            Dictionary<string, object> row;
            foreach (DataRow dr in dt.Rows)
            {
                row = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    row.Add(col.ColumnName, dr[col]);
                }
                rows.Add(row);
            }
            return rows;
        }

    }
}