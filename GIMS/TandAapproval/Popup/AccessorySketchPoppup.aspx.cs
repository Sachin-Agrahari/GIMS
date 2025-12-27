using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class TandAapproval_Popup_ViewSketchPopUp : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string Buyer = Request.QueryString["Buyer"].ToString();
            string Style = Request.QueryString["Style"].ToString();
            string Key_Number = Request.QueryString["Key_Number"].ToString();
            string Fabric = Request.QueryString["AccId"].ToString();
            string Print = Request.QueryString["TypeId"].ToString();
            string Quality = Request.QueryString["SizeId"].ToString();
            string Color = Request.QueryString["ColourId"].ToString();
            string ShippedStatus = Request.QueryString["Shipped"].ToString();
            string Type = Request.QueryString["Type"].ToString();
            string Premises = Request.QueryString["Premises"].ToString();
            string DateFrom = Request.QueryString["DateFrom"].ToString();
            string DateTo = Request.QueryString["DateTo"].ToString();
            string PType = Request.QueryString["PType"].ToString();
            string Process = Request.QueryString["Process"].ToString();
            string Index = Request.QueryString["Index"].ToString();
            string FilterID = Request.QueryString["FilterID"].ToString();
            string F_Qty = Request.QueryString["F_Qty"].ToString();
            string F_Date = Request.QueryString["F_Date"].ToString();
            BindGrid(Buyer, Style, Key_Number, Fabric, Print, Color, Quality, ShippedStatus, Type, Premises, DateFrom, DateTo, PType, Process, Index, F_Qty, F_Date);
            //ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + Premises + "','" + DateFrom + "','" + DateTo + "','" + Type + "','" + ShippedStatus + "');", true);
        }
        //   BtnView.Attributes.Add("onclick", "return false;");
    }
    public void BindGrid(string Buyer, string Style, string Key_Number, string Fabric, string Print, string Color, string Quality, string ShippedStatus, string Type, string Premises, string DateFrom, string DateTo, string PType, string Process, string Index, string F_Qty, string F_Date)
    {

        string strSelect = string.Empty;
        string str = string.Empty;
        string strPre = string.Empty;
        string SetPre = string.Empty;
        string SetDes = string.Empty;

        try
        {

            DataTable dt = new DataTable();
            //  str = "OL_SpStockReportDetail " + (Buyer == "" ? "0" : Buyer) + "," + (Style == "" ? "0" : Style) + ",'" + Key_Number + "'," + (Fabric == "" ? "0" : Fabric) + "," + (Print == "" ? "0" : Print) + "," + (Color == "" ? "0" : Color) + "," + (Quality == "" ? "0" : Quality) + ",'" + ShippedStatus + "','" + Type + "','" + Premises + "','" + DateFrom + "','" + DateTo + "','" + PType + "','" + Process + "'";
            str = "OL_SpStockReportDetail_acc " + (Buyer == "" ? "0" : Buyer) + "," + (Style == "" ? "0" : Style) + ",'" + Key_Number + "'," + (Fabric == "" ? "0" : Fabric) + "," + (Print == "" ? "0" : Print) + "," + (Color == "" ? "0" : Color) + "," + (Quality == "" ? "0" : Quality) + ",'" + ShippedStatus + "','" + Type + "','" + Premises + "','" + DateFrom + "','" + DateTo + "','" + PType + "','" + Process + "','" + Index + "'";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[1];

            DataView dv = dt.AsDataView();
            string filter = "1=1";
            if (F_Qty != "" && F_Qty != "0")
                filter += " and Act_LeftOver  " + F_Qty;
            if (F_Date != "")
                filter += " and LastShippedDt   " + F_Date.Replace("@", "#") + " ";

            dv.RowFilter = filter;

            dl_tvolunteer.DataSource = dv.ToTable();
            dl_tvolunteer.DataBind();

        }
        catch { }

    }
    protected void img1_Click(object sender, ImageClickEventArgs e)
    {

    }
    #region Bind BindStock_tooltip
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CStockReport_hover[] BindStock_tooltip1(string Key_Number, string Buyer, string Style, string Fabric, string Print, string Color, string Quality,
        string Process, string Premises, string Type, string ShippedStatus, string DateFrom, string DateTo, string PType)
    {
        DataTable dt = new DataTable();
        List<CStockReport_hover> details = new List<CStockReport_hover>();
        string str = "OL_SpStockReportDetail_acc " + (Buyer == "" ? "0" : Buyer) + "," + (Style == "" ? "0" : Style) + ",'" + Key_Number + "'," + (Fabric == "" ? "0" : Fabric) + "," + (Print == "" ? "0" : Print) + "," + (Color == "" ? "0" : Color) + "," + (Quality == "" ? "0" : Quality) + ",'" + ShippedStatus + "','" + Type + "','" + Premises + "','" + DateFrom + "','" + DateTo + "','" + PType + "','" + Process + "'";

        ///  string str = "OL_SpStockReportDetail 0,0,'',2020,0,27712,8157,'5',1,'RCMAN25','26-Apr-2016','11-May-2016','1','DYED'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            CStockReport_hover StockDet = new CStockReport_hover();
            StockDet.ImgID = dtrow["ImgID"].ToString();
            StockDet.STYLE = dtrow["STYLE"].ToString();
            StockDet.Key_Number = dtrow["Key_Number"].ToString();
            StockDet.Act_LeftOver = dtrow["Act_LeftOver"].ToString();
            StockDet.RackNo = dtrow["RackNo"].ToString();
            StockDet.BinNo = dtrow["BinNo"].ToString();
            StockDet.Width = "0";
            StockDet.StyleId = dtrow["StyleId"].ToString();
            StockDet.BuyerName = dtrow["BuyerName"].ToString();
            StockDet.BuyerID = dtrow["BuyerID"].ToString();

            StockDet.Import = dtrow["Import"].ToString();
            StockDet.UOM = dtrow["UOM"].ToString();
            StockDet.UNITIS = dtrow["Units"].ToString();
            StockDet.Premises = dtrow["PREMISES"].ToString();
            StockDet.Fabric = dtrow["Accessory"].ToString();
            StockDet.Print = dtrow["Type"].ToString();
            StockDet.Quality = dtrow["Size"].ToString();
            StockDet.Colour = dtrow["Colour"].ToString();

            StockDet.Process = dtrow["Process"].ToString();
            details.Add(StockDet);
        }
        return details.ToArray();
    }
    public class CStockReport_hover
    {

        public string ImgID { get; set; }
        public string STYLE { get; set; }
        public string Key_Number { get; set; }
        public string Act_LeftOver { get; set; }
        public string RackNo { get; set; }
        public string Width { get; set; }
        public string BinNo { get; set; }
        public string StyleId { get; set; }
        public string BuyerName { get; set; }
        public string BuyerID { get; set; }
        public string Import { get; set; }
        public string UOM { get; set; }
        public string UNITIS { get; set; }
        public string Premises { get; set; }
        public string Fabric { get; set; }
        public string Print { get; set; }
        public string Colour { get; set; }
        public string Quality { get; set; }
        public string Process { get; set; }

    }
    #endregion
    protected void dl_tvolunteer_ItemCreated(object sender, DataListItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item | e.Item.ItemType == ListItemType.AlternatingItem)
        {
            ImageButton img1 = (ImageButton)e.Item.FindControl("img1");

            HiddenField HAccId = (HiddenField)e.Item.FindControl("HAccId");
            HiddenField HTypeId = (HiddenField)e.Item.FindControl("HTypeId");
            HiddenField HSizeId = (HiddenField)e.Item.FindControl("HSizeId");
            HiddenField HColourId = (HiddenField)e.Item.FindControl("HColourId");



            HiddenField HProcess = (HiddenField)e.Item.FindControl("HProcess");

            //  img1.Attributes.Add("onmouseover", "BindStock_tooltip(this,'" + HAccId.Value + "','" + HTypeId.Value + "','" + HSizeId.Value + "','" + HColourId.Value + "','" + HProcess.Value + "')");

        }
    }
    protected void dl_tvolunteer_ItemDataBound(object sender, DataListItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item | e.Item.ItemType == ListItemType.AlternatingItem)
        {
            ImageButton img1 = (ImageButton)e.Item.FindControl("img1");

            HiddenField HAccId = (HiddenField)e.Item.FindControl("HAccId");
            HiddenField HTypeId = (HiddenField)e.Item.FindControl("HTypeId");
            HiddenField HSizeId = (HiddenField)e.Item.FindControl("HSizeId");
            HiddenField HColourId = (HiddenField)e.Item.FindControl("HColourId");
            HiddenField HProcess = (HiddenField)e.Item.FindControl("HProcess");

            HiddenField HImage = (HiddenField)e.Item.FindControl("HImage");
            FileUpload FileUpload1 = (FileUpload)e.Item.FindControl("FileUpload1");

            FileUpload1.Attributes.Add("onchange", "CallServer('" + e.Item.ItemIndex + "')");

            if (HImage.Value != "0")
            {
                img1.Attributes.Add("onclick", "BindStock_tooltip(this,'" + HAccId.Value + "','" + HTypeId.Value + "','" + HSizeId.Value + "','" + HColourId.Value + "','" + HProcess.Value + "','" + 0 + "',event)");

                FileUpload1.Visible = false;
            }
            else
            {
                if (Session["LoginName"] != null)
                    FileUpload1.Visible = true;
                else
                {
                    img1.AlternateText = "Image Not Found";
                    FileUpload1.Visible = false;
                }
                // img1.Attributes.Add("onclick", "UploadDocument('" + HAccId.Value + "','" + HTypeId.Value + "','" + HSizeId.Value + "','" + HColourId.Value + "','" + HProcess.Value + "')");
            }

        }
    }
    #region Bind Bale Detail
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CBaleDetail[] BindBaleDetail(string Key_Number, string Buyer, string Style, string Fabric, string Print, string Color, string Quality,
        string Process, string Premises, string Type, string ShippedStatus, string DateFrom, string DateTo, string PType)
    {
        DataTable dt = new DataTable();
        List<CBaleDetail> details = new List<CBaleDetail>();
        string str = "OL_SpStockReportBaleDetail 0,0,'" + Key_Number + "'," + (Fabric == "" ? "0" : Fabric) + "," + (Print == "" ? "0" : Print) + "," + (Color == "" ? "0" : Color) + "," + (Quality == "" ? "0" : Quality) + ",'" + ShippedStatus + "','" + Type + "','" + Premises + "','" + DateFrom + "','" + DateTo + "','" + PType + "','" + Process + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            CBaleDetail BaleDet = new CBaleDetail();
            BaleDet.ImgID = dtrow["ImgID"].ToString();
            BaleDet.STYLE = dtrow["STYLE"].ToString();
            BaleDet.Key_Number = dtrow["Key_Number"].ToString();
            BaleDet.Act_LeftOver = dtrow["Act_LeftOver"].ToString();
            BaleDet.RackNo = dtrow["RackNo"].ToString();
            BaleDet.BinNo = dtrow["BinNo"].ToString();
            BaleDet.Width = dtrow["width"].ToString();
            BaleDet.StyleId = dtrow["StyleId"].ToString();
            BaleDet.BuyerName = dtrow["BuyerName"].ToString();
            BaleDet.BuyerID = dtrow["BuyerID"].ToString();

            BaleDet.Import = dtrow["Import"].ToString();
            BaleDet.UOM = dtrow["UOM"].ToString();
            BaleDet.UNITIS = dtrow["Units"].ToString();
            BaleDet.Premises = dtrow["PREMISES"].ToString();
            BaleDet.GRN_No = dtrow["GRN_No"].ToString();
            BaleDet.Bale_No = dtrow["Bale_No"].ToString();

            details.Add(BaleDet);
        }
        return details.ToArray();
    }
    public class CBaleDetail
    {

        public string ImgID { get; set; }
        public string STYLE { get; set; }
        public string Key_Number { get; set; }
        public string Act_LeftOver { get; set; }
        public string RackNo { get; set; }
        public string Width { get; set; }
        public string BinNo { get; set; }
        public string StyleId { get; set; }
        public string BuyerName { get; set; }
        public string BuyerID { get; set; }
        public string Import { get; set; }
        public string UOM { get; set; }
        public string UNITIS { get; set; }
        public string Premises { get; set; }
        public string GRN_No { get; set; }
        public string Bale_No { get; set; }

    }
    #endregion
    protected void BtnView_Click(object sender, EventArgs e)
    {
        lblRowId.Text = "";
        string url = "";
        string FID = Request.QueryString["FilterID"].ToString();
        foreach (DataListItem item in dl_tvolunteer.Items)
        {
            if (((CheckBox)(item.FindControl("Chk"))).Checked == true)
            {
                HiddenField HRowId = (HiddenField)item.FindControl("HRowId");
                lblRowId.Text += "," + HRowId.Value;
            }
        }
        if (FID == "1")
        {
            url = "../../TandAapproval/Popup/FabricSketchPopUpView.aspx?Buyer=" + Request.QueryString["Buyer"].ToString() + "&Style=" + Request.QueryString["Style"].ToString() + "&Key_Number=" + Request.QueryString["Key_Number"].ToString() + "&Accessory=" + Request.QueryString["AccId"].ToString() + "&TypeId=" + Request.QueryString["TypeId"].ToString()
               + "&Size=" + Request.QueryString["SizeId"].ToString() + "&Color=" + Request.QueryString["ColourId"].ToString() + "&Index=" + Request.QueryString["Index"].ToString() + "";
            url += "&Shipped=" + Request.QueryString["Shipped"].ToString() + "&Type=" + Request.QueryString["Type"].ToString() + "&Premises=" + Request.QueryString["Premises"].ToString()
                + "&DateFrom=" + Request.QueryString["DateFrom"].ToString() + "&DateTo=" + Request.QueryString["DateTo"].ToString() + "&PType=" + Request.QueryString["PType"].ToString()
                + "&Process=" + Request.QueryString["Process"].ToString() + "&RowId=" + lblRowId.Text + "";
            string s = "window.open('" + url + "', 'popup_windowShippedDetails', 'width=620,height=470,left=200,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
            ClientScript.RegisterStartupScript(typeof(Page), "closePage", "window.close();", true);

        }
        else
        {
            url = "../../TandAapproval/Popup/FabricSketchPopUpView.aspx?Buyer=0&Style=0&Key_Number=" + Request.QueryString["Key_Number"].ToString() + "&Accessory=0&TypeId=0&Size=0&Color=0";
            url += "&Shipped=" + Request.QueryString["Shipped"].ToString() + "&Type=" + Request.QueryString["Type"].ToString() + "&Premises=" + Request.QueryString["Premises"].ToString()
                + "&DateFrom=" + Request.QueryString["DateFrom"].ToString() + "&DateTo=" + Request.QueryString["DateTo"].ToString() + "&PType=" + Request.QueryString["PType"].ToString()
                + "&Process=" + Request.QueryString["Process"].ToString() + "&Index=" + Request.QueryString["Index"].ToString() + "&RowId=" + lblRowId.Text + "";
            string s = "window.open('" + url + "', 'popup_windowShippedDetails', 'width=620,height=470,left=200,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
            ClientScript.RegisterStartupScript(typeof(Page), "closePage", "window.close();", true);

        }
    }
    protected void BtnSaveImage_Click(object sender, EventArgs e)
    {
        string NewFileName = string.Empty;

        string virtualFolder = "~//Attachment//";
        string physicalFolder = Server.MapPath(virtualFolder);


        //DataListItem gvitem = (DataListItem)((Button)sender).Parent.Parent;

        Button btn = (Button)sender;
        DataListItem gvitem = (DataListItem)btn.NamingContainer;

        HiddenField hdMaterialID = (HiddenField)gvitem.FindControl("HAccId");
        HiddenField hdMType = (HiddenField)gvitem.FindControl("HTypeId");
        string hdPrintID = "0";
        HiddenField hdColorID = (HiddenField)gvitem.FindControl("HColourId");
        HiddenField hdAccType = (HiddenField)gvitem.FindControl("HTypeId");
        HiddenField hdSize = (HiddenField)gvitem.FindControl("HSizeId");
        string HUnitID = "0";
       // string lblPURUOM2 = "0";
        HiddenField hdProcess = (HiddenField)gvitem.FindControl("HProcess");
        HiddenField HImgID = (HiddenField)gvitem.FindControl("HImage");
        HiddenField import = (HiddenField)gvitem.FindControl("HImport");
        Button Btn = (Button)gvitem.FindControl("BtnSaveImage");
        FileUpload UploadFile = (FileUpload)gvitem.FindControl("FileUpload1");
        string hdQuaityID = "0";

        FileUpload FileUpload1 = (FileUpload)gvitem.FindControl("FileUpload1");
        int length = 0;
        string extension = System.IO.Path.GetExtension(FileUpload1.FileName);
        // || extension.Trim() != ".bmp"
        if (extension.Trim().ToUpper() != ".JPG" && extension.Trim().ToUpper() != ".PNG" && extension.Trim().ToUpper() != ".BMP")
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Select Only JPG & PNG & BMP')", true);

        }
        else
        {
            if (FileUpload1.HasFile)
            {
                //getting length of uploaded file
                length = FileUpload1.PostedFile.ContentLength;
            }
            byte[] imgbyte = new byte[length];
            //store the currently selected file in memeory
            HttpPostedFile img = FileUpload1.PostedFile;
            //set the binary data
            img.InputStream.Read(imgbyte, 0, length);


            var KeyNumber = "";
            string strcon = ConfigurationManager.ConnectionStrings["ConnectionString"].ToString();
            SqlConnection connection = new SqlConnection(strcon);
            connection.Open();

            SqlCommand cmd = new SqlCommand("SP_ol_StyleMaterialImage", connection);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Key_Number", KeyNumber);
            cmd.Parameters.AddWithValue("@hdMType", "A");
            cmd.Parameters.AddWithValue("@hdMaterialID", hdMaterialID.Value);
            cmd.Parameters.AddWithValue("@hdPrintID", hdPrintID);
            cmd.Parameters.AddWithValue("@hdColorID", hdColorID.Value);
            cmd.Parameters.AddWithValue("@hdAccType", (hdAccType.Value == "" ? "0" : hdAccType.Value));
            cmd.Parameters.AddWithValue("@hdSize", (hdSize.Value == "" ? "0" : hdSize.Value));
            cmd.Parameters.AddWithValue("@lblPURUOM2", HUnitID);
            cmd.Parameters.AddWithValue("@hdProcess", hdProcess.Value);
            cmd.Parameters.AddWithValue("@LoginName", Session["LoginName"].ToString());
            cmd.Parameters.AddWithValue("@DateTime", DateTime.Now.ToString("dd-MMM-yyyy"));
            cmd.Parameters.AddWithValue("@imgbyte", imgbyte);
            cmd.Parameters.AddWithValue("@QuaityID", hdQuaityID);
            cmd.Parameters.AddWithValue("@ID", (HImgID.Value == "" ? "0" : HImgID.Value));
            cmd.Parameters.AddWithValue("@Import", (import.Value == "" ? "0" : import.Value));
            int count = cmd.ExecuteNonQuery();
            connection.Close();
            if (count == 1)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Upload Successfully')", true);
                // BindGrid(ViewState["KeyNumber"].ToString(), ViewState["stage"].ToString(), ViewState["MaterialType"].ToString(), ViewState["MatID"].ToString(), ViewState["ColorId"].ToString(), ViewState["PrintID"].ToString());
                Btn.Visible = false;
                UploadFile.Visible = false;
            }
            else
            {

                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Try Again')", true);
            }
        }
    }

}