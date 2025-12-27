using GIMS.Models;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace GIMS.ExportOrder.Entry.IssueChallanUpdation
{
    public partial class ChallanStatusUpdation : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
        public static CClass[] GetChallanDetails(string ChallanType, string ChallanNo)
        {

            List<CClass> details = new List<CClass>();
            DataTable dt = new DataTable();

            string str = "  ";
            if (ChallanType == "Fabric")
            {
                str = "       Select I.Challanno, PM.Alias,PR.N_CompCode,I.Status,I.GST_BillNo,I.IRN from IssueF I ";
                str += "     Left join PTY_MT PM on I.Vendor = PM.Id ";
                str += "     Left join PREMISES PR on I.CompCode = PR.CompCode ";
                str += " where Challanno = '" + ChallanNo + "' and I.Status in ('Fresh','Inter Transfer') ";
                str += " Group by   I.Challanno, PM.Alias,PR.N_CompCode,I.Status,I.GST_BillNo,I.IRN ";
            }
            else if (ChallanType == "Accessory")
            {
                str = "       Select I.Challanno, PM.Alias,PR.N_CompCode,I.Status,I.GST_BillNo,I.IRN from IssueA I ";
                str += "     Left join PTY_MT PM on I.Vendor = PM.Id ";
                str += "     Left join PREMISES PR on I.CompCode = PR.CompCode ";
                str += " where Challanno = '" + ChallanNo + "' and I.Status in ('Fresh','Inter Transfer') ";
                str += " Group by   I.Challanno, PM.Alias,PR.N_CompCode,I.Status,I.GST_BillNo,I.IRN ";
            }

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            foreach (DataRow dtrow in dt.Rows)
            {
                CClass VendorDet = new CClass();
                VendorDet.Challanno = dtrow["Challanno"].ToString();
                VendorDet.Alias = dtrow["Alias"].ToString();
                VendorDet.N_CompCode = dtrow["N_CompCode"].ToString();
                VendorDet.Status = dtrow["Status"].ToString();
                VendorDet.GST_BillNo = dtrow["GST_BillNo"].ToString();
                VendorDet.IRN = dtrow["IRN"].ToString();
                details.Add(VendorDet);
            }
            return details.ToArray();
        }


        [WebMethod]
        public static string UpdateChallan(string ChallanType, string ChallanNo,string Status)
        {
            General objGen = new General();
            string str = "  ";
            if (ChallanType == "Fabric")
            {
                str = "    insert into IssueF_Cancel Select * from IssueF where Challanno = '" + ChallanNo + "' ";//,UserNm='"+ objGen.GetUser() + "',username='" + objGen.GetUser() + "',DTTM=GetDate()
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
                str = "     update IssueF Set Status = '"+ Status + "'  where Challanno = '" + ChallanNo + "' "; 
            }
            else if (ChallanType == "Accessory")
            {
                str = "    insert into IssueA_Cancel Select* from IssueA where Challanno = '" + ChallanNo + "' ";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

                str = "     update IssueA Set Status = '" + Status + "'   where Challanno = '" + ChallanNo + "' ";
            }

           SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

            return "Record Updated";
        }

        public class CClass
        {
            public string Challanno { get; set; }
            public string Alias { get; set; }
            public string N_CompCode { get; set; }
            public string Status { get; set; }
            public string GST_BillNo { get; set; }
            public string IRN { get; set; }
        }
    }
}
