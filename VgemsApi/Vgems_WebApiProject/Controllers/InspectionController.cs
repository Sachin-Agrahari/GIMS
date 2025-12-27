using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using Vgems_WebApi.Models;

namespace Vgems_WebApi.Controllers
{

    public class InspectionController : ApiController
    {
    
        [HttpGet]
        public IList<Inspection> Get_InspectionData(string Compcode, string Date, int LineID, int StyleID, string InchargeName, string QA, string Print, string BuyerId)
        {
            List<Inspection> details = new List<Inspection>();

            DataTable dt = new DataTable();

            string str = string.Empty;
            str = " ol_Spbind_inspectionData '" + Compcode + "','" + Date + "'," + LineID + "," + StyleID + ",'','" + InchargeName + "','" + QA + "','" + Print + "','" + BuyerId + "'";

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            foreach (DataRow dtrow in dt.Rows)
            {
                Inspection CommonDet = new Inspection();
                CommonDet.Key_Number = dtrow["KeyNumber"].ToString();
                CommonDet.BuyerName = dtrow["BuyerName"].ToString();
                CommonDet.BuyerID = dtrow["BuyerID"].ToString();
                CommonDet.StyleName = dtrow["StyleName"].ToString();
                CommonDet.StyleID = dtrow["StyleID"].ToString();
                CommonDet.Lineno = dtrow["Lineno"].ToString();
                CommonDet.LineID = dtrow["LineID"].ToString();
                CommonDet.Qty = dtrow["Qty"].ToString();
                CommonDet.InchargeName = dtrow["InchargeName"].ToString();
                CommonDet.QA = dtrow["QA"].ToString();
                CommonDet.K_P = dtrow["K_P"].ToString();
                CommonDet.Audit_Qty = dtrow["Audit_Qty"].ToString();
                CommonDet.Audit_Pull = dtrow["Audit_Pull"].ToString();
                CommonDet.Spec = dtrow["Spec"].ToString();
                CommonDet.Result_Pass = dtrow["Result_Pass"].ToString();
                CommonDet.Fail = dtrow["Fail"].ToString();
                CommonDet.ALT = dtrow["ALT"].ToString();
                CommonDet.Visual = dtrow["Visual"].ToString();
                CommonDet.ReAudit = dtrow["ReAudit"].ToString();
                CommonDet.PassQty = dtrow["PassQty"].ToString();
                CommonDet.TypeOfDefect = dtrow["TypeOfDefect"].ToString();
                CommonDet.CommonDefectOfTheDay = dtrow["CommonDefectOfTheDay"].ToString();
                details.Add(CommonDet);
            }

            return details.ToArray();

        }
        [HttpGet]
        public string SaveRecord(string TblData)
        {
            //System.Web.Script.Serialization.JavaScriptSerializer js = new System.Web.Script.Serialization.JavaScriptSerializer();
            //var result = js.Deserialize<List<Inspection>>(TblData);
            //int ret = 0;

            //var strDel = "Delete from  ol_Inspection_Sheet where Compcode='" + result[0].Compcode + "' and DDate='" + result[0].Date + "'";
            //strDel += " and InchargeName='" + result[0].InchargeName + "' and QA='" + result[0].QA + "' and LineID=" + result[0].LineID + "";

            //SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strDel);

            //for (var i = 0; i < result.Count; i++)
            //{


            //    SqlParameter[] paramsToStore = new SqlParameter[19];

            //    paramsToStore[0] = new SqlParameter("@Compcode", SqlDbType.VarChar);
            //    paramsToStore[0].Value = result[i].Compcode;

            //    paramsToStore[1] = new SqlParameter("@DDate", SqlDbType.VarChar);
            //    paramsToStore[1].Value = result[i].Date;

            //    paramsToStore[2] = new SqlParameter("@KeyNumber", SqlDbType.VarChar);
            //    paramsToStore[2].Value = result[i].Key_Number;

            //    paramsToStore[3] = new SqlParameter("@StyleID", SqlDbType.Int);
            //    paramsToStore[3].Value = result[i].StyleID;

            //    paramsToStore[4] = new SqlParameter("@LineID", SqlDbType.Int);
            //    paramsToStore[4].Value = result[i].LineID;

            //    paramsToStore[5] = new SqlParameter("@InchargeName", SqlDbType.VarChar);
            //    paramsToStore[5].Value = result[i].InchargeName;

            //    paramsToStore[6] = new SqlParameter("@QA", SqlDbType.VarChar);
            //    paramsToStore[6].Value = result[i].QA;

            //    paramsToStore[7] = new SqlParameter("@K_P", SqlDbType.Decimal);
            //    paramsToStore[7].Value = result[i].K_P;

            //    paramsToStore[8] = new SqlParameter("@Audit_Qty", SqlDbType.Decimal);
            //    paramsToStore[8].Value = result[i].Audit_Qty;

            //    paramsToStore[9] = new SqlParameter("@Audit_Pull", SqlDbType.Decimal);
            //    paramsToStore[9].Value = result[i].Audit_Pull;

            //    paramsToStore[10] = new SqlParameter("@Spec", SqlDbType.Decimal);
            //    paramsToStore[10].Value = result[i].Spec;

            //    paramsToStore[11] = new SqlParameter("@Result_Pass", SqlDbType.VarChar);
            //    paramsToStore[11].Value = result[i].Result_Pass;

            //    paramsToStore[12] = new SqlParameter("@Fail", SqlDbType.VarChar);
            //    paramsToStore[12].Value = result[i].Fail;

            //    paramsToStore[13] = new SqlParameter("@ALT", SqlDbType.Decimal);
            //    paramsToStore[13].Value = result[i].ALT;

            //    paramsToStore[14] = new SqlParameter("@Visual", SqlDbType.Decimal);
            //    paramsToStore[14].Value = result[i].Visual;

            //    paramsToStore[15] = new SqlParameter("@ReAudit", SqlDbType.VarChar);
            //    paramsToStore[15].Value = result[i].ReAudit;


            //    paramsToStore[16] = new SqlParameter("@PassQty", SqlDbType.VarChar);
            //    paramsToStore[16].Value = result[i].PassQty;

            //    paramsToStore[17] = new SqlParameter("@TypeOfDefect", SqlDbType.VarChar);
            //    paramsToStore[17].Value = result[i].TypeOfDefect;

            //    paramsToStore[18] = new SqlParameter("@CommonDefectOfTheDay", SqlDbType.VarChar);
            //    paramsToStore[18].Value = "";


            //    ret += int.Parse(SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.StoredProcedure, "OL_SPSaveInspectionSheet", paramsToStore).ToString());
            //}


            return "1".ToString();

        }

    }

}
