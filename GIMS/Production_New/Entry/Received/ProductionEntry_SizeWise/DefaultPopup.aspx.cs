using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using Microsoft.ApplicationBlocks.Data;
using System.Data;

public partial class Production_New_Entry_Received_ProductionEntry_SizeWise_DefaultPopup : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            DataTable dt = new DataTable();
            string ProcessCode="",str = string.Empty;
            string[] SplitProcessKey = null;
            string[] SplitProcessKeyReject = null;
            
             str = "Select stuff((SELECT ',' + CAST(ProcessCode AS VARCHAR(10)) [text()] FROM ol_ProcessTab where ";
             str+= " ProcessType='return' group by ProcessCode FOR XML PATH('')),1,1,'') ProcessCode";
             dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            if (dt.Rows.Count>0)
            {
                ProcessCode = dt.Rows[0]["ProcessCode"].ToString();
            }
            SplitProcessKey = ProcessCode.Split(',');

            str = "Select stuff((SELECT ',' + CAST(ProcessCode AS VARCHAR(10)) [text()] FROM ol_ProcessTab where ";
            str += " ProcessType='Reject' group by ProcessCode FOR XML PATH('')),1,1,'') ProcessCode";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            if (dt.Rows.Count > 0)
            {
                ProcessCode = dt.Rows[0]["ProcessCode"].ToString();
            }
            SplitProcessKeyReject = ProcessCode.Split(',');
        

            if (SplitProcessKey.Contains(Request.QueryString["dep_id"].ToString()) && Request.QueryString["Type"] == "Size_entry")
           {
               ProdReturn.Visible = true;
               ProductionRec_SizeWiseReject1.Visible = false;               
               ProductionEntry_SizeWiseUC.Visible = false;
               ProdReturn.Bind();
           }
            else if (SplitProcessKeyReject.Contains(Request.QueryString["dep_id"].ToString()) && Request.QueryString["Type"] == "Size_entry")
           {
               ProdReturn.Visible = false;
               ProductionRec_SizeWiseReject1.Visible = true;      
               ProductionEntry_SizeWiseUC.Visible = false;
               ProductionRec_SizeWiseReject1.Bind();
           }
            else if (Request.QueryString["Type"] == "Size_entry")
           {
               ProductionRec_SizeWiseReject1.Visible = false;      
               ProdReturn.Visible = false;
               ProductionEntry_SizeWiseUC.Visible = true;
               ProductionEntry_SizeWiseUC.Bind();
           }

            if (SplitProcessKey.Contains(Request.QueryString["dep_id"].ToString()) && Request.QueryString["Type"] == "edit")
            {
                ProdReturn.BindEditMode(Request.QueryString["jobber"].ToString(), Request.QueryString["ChOrdNo"].ToString(), Request.QueryString["dep_id"].ToString(), Request.QueryString["Premises"].ToString(), Request.QueryString["ProcessName"].ToString());
                ProdReturn.Visible = true;
                ProductionEntry_SizeWiseUC.Visible = false;
                ProductionRec_SizeWiseReject1.Visible = false;      
            }
            else if (Request.QueryString["Type"] == "edit")
            {
                ProductionEntry_SizeWiseUC.BindEditMode(Request.QueryString["jobber"].ToString(), Request.QueryString["ChOrdNo"].ToString(), Request.QueryString["dep_id"].ToString(), Request.QueryString["Premises"].ToString(), Request.QueryString["ProcessName"].ToString());
                ProductionEntry_SizeWiseUC.Visible = true;
                ProdReturn.Visible = false;
                ProductionRec_SizeWiseReject1.Visible = false;      
            }
        }
    }
}