using DataAccess;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Production_Report_MatCompleteDet_MatCompleteDetail : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            try
            {
                string style = Request.QueryString["Style"].ToString();
                string Key_Number = Request.QueryString["Key_Number"].ToString();
                string Fab_ID = Request.QueryString["Fab_ID"].ToString().Trim();
                string PrintID = Request.QueryString["PrintID"].ToString().Trim();
                string ColorID = Request.QueryString["ColorID"].ToString().Trim();
                string QualityID = Request.QueryString["QualityID"].ToString().Trim();
                string MType = Request.QueryString["MType"].ToString();
                string Import = Request.QueryString["Import"].ToString();
                string Size = "0";
                if (Request.QueryString["Size"] != null)
                    Size = Request.QueryString["Size"].ToString().Trim();
                string Process = "";
                if (Request.QueryString["Process"] != null)
                    Process = Request.QueryString["Process"].ToString();
                string AccType = "";
                if (Request.QueryString["AccType"] != null)
                    AccType = Request.QueryString["AccType"].ToString().Trim();
                string Filter = Request.QueryString["Filter"].ToString();
                string Units = Request.QueryString["Units"].ToString();
                string CompCode = "";
                string FDate = "";
                string TDate = "";
                string width = "";
                string Vendor = "";
                string GroupText = "", WidthChek="0";
                int Buyer = 0;
                if (Request.QueryString["GroupText"] != null)
                    GroupText = Request.QueryString["GroupText"].ToString();

                if (Request.QueryString["WidthChek"] != null)
                    WidthChek = Request.QueryString["WidthChek"].ToString();

                if (Request.QueryString["CompCode"] != null)
                    CompCode = Request.QueryString["CompCode"].ToString();

                if (Request.QueryString["width"] != null)
                    width = Request.QueryString["width"].ToString();

                if (Request.QueryString["Vendor"] != null)
                    Vendor = Request.QueryString["Vendor"].ToString();

                if (Request.QueryString["TDate"] != null)
                    TDate = Request.QueryString["TDate"].ToString();
                else
                    TDate = DateTime.Now.ToString("dd-MMM-yyyy");

                if (Request.QueryString["Buyer"] != null)
                    Buyer = CommonModule.ConvertStringToInt(Request.QueryString["Buyer"].ToString());

                DataTable dt = new DataTable();

                if (Request.QueryString["FDate"] != null)
                {
                    FDate = Request.QueryString["FDate"].ToString();
                }
                else
                {
                    string str = "Select  Convert(Varchar,Fabdate,106) Fabdate From Company Where [Select] = 1 ";
                    dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

                    if (dt.Rows.Count > 0)
                    {
                        if (dt.Rows[0]["Fabdate"] != null)
                        {
                            FDate = dt.Rows[0]["Fabdate"].ToString();
                        }
                    }
                }


                MatCompleteDetUC1.BindGrid(style, Key_Number, Fab_ID, PrintID, ColorID, QualityID, MType, Size, AccType, Filter, Process, Import
                    , Units, CompCode, FDate, TDate, width, GroupText, WidthChek, Vendor, Buyer);

                if (MType == "F")
                {
                    Title.Text = "Process Fabric Complete Detail";
                }
                else
                {
                    Title.Text = "Process Accessory Complete Detail";
                }
                lbl_KeyNumber.Text = Key_Number;


            }
            catch
            {

            }
        }
    }
}