using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExportOrder_Report_LeftOverMarking_DefaultPopup : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {

            int matid = int.Parse((Request.QueryString["MatId"].ToString() == "" ? "0" : Request.QueryString["MatId"].ToString()));
            int Colorid = int.Parse((Request.QueryString["Colorid"].ToString() == "" ? "0" : Request.QueryString["Colorid"].ToString()));
            int PrintID = int.Parse((Request.QueryString["Print"].ToString() == "" ? "0" : Request.QueryString["Print"].ToString()));
            int SizeID = int.Parse((Request.QueryString["Size"].ToString() == "" ? "0" : Request.QueryString["Size"].ToString()));
            int AccTypeID = int.Parse((Request.QueryString["AccType"].ToString() == "" ? "0" : Request.QueryString["AccType"].ToString()));
            string MatType = Request.QueryString["Type"].ToString();
            int QualityID = int.Parse((Request.QueryString["Quality"].ToString() == "" ? "0" : Request.QueryString["Quality"].ToString()));
            string Process = Request.QueryString["Process"].ToString();
            int Import = int.Parse(Request.QueryString["Import"]);
            string Units = Request.QueryString["Units"].ToString();
            int DataID = int.Parse(Request.QueryString["DataID"].ToString());
            string  KeyNumber = Request.QueryString["Key_Number"].ToString();

            LeftOverEntry_UC1.BindControls(matid, PrintID, Colorid, QualityID, Units, Import, AccTypeID, SizeID, Process, MatType, DataID, KeyNumber);
        }
    }

    public void CommonMethod(string Key_Number, string Stage, string MatType, string MatId, string colorid, string PrintID)
    {

       // User_DetailedSummary1.BindGrid(Key_Number, Stage, MatType, MatId, colorid, PrintID);

        this.Page.GetType().InvokeMember("CommonMethodFab", System.Reflection.BindingFlags.InvokeMethod, null, this.Parent.Page, new object[] { Key_Number, "6", "", "", "", "" });

    }

    public void CommonMethodFab(string Key_Number, string Stage, string MatType, string MatId, string colorid, string PrintID)
    {

       // BindGrid(Key_Number, Stage, MatType, MatId, colorid, PrintID);
        this.Parent.GetType().InvokeMember("CommonMethodFab", System.Reflection.BindingFlags.InvokeMethod, null, this.Parent, new object[] { Key_Number, "6", "", "", "", "" });
    }
}