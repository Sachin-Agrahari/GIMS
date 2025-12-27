using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
//using ServiceReference1;
public partial class TandAapproval_Controls_OrderWise_Issue_Rec : System.Web.UI.UserControl
{
    GGWebService CompDet = new GGWebService();
    public Globle GBmethod = new Globle();
    protected void Page_Load(object sender, EventArgs e)
    {

        try
        {
            if (Request.QueryString["CompCode"] != null)
            {
                DataTable Dt = new DataTable();
                Dt = CompDet.GetCompName(Request.QueryString["CompCode"].ToString());
                LblCompName.Text = Dt.Rows[0]["COMPANY"].ToString();
                LblAddress.Text = Dt.Rows[0]["ADDRESS1"].ToString();
            }
        }
        catch { }
    }

    public void BindGrid(string PONO, string ColorID, string PrintID, string QaulityID, string FabID, string Key_Number, string MatType, string Size, string AccType)
    {

        try
        {
            string str = "";
            if (MatType == "F")
            {
                str = "select * from ViewPonoListKeyNumber where 1=1";
                if (Key_Number != "")
                    str += "  and Key_number='" + Key_Number + "'";
                if (PONO != "")
                    str += " and po_no='" + PONO + "'";
                if (ColorID != "" && ColorID != null && ColorID.Trim() != "0")
                    str += " and isnull(ColorID,'0')='" + (ColorID == "" ? "0" : ColorID.ToString()) + "'";
                if (PrintID != "" && PrintID != null && PrintID.Trim() != "0")
                    str += " and isnull([PrintID],'0')='" + (PrintID == "" ? "0" : PrintID.ToString()) + "' ";
                if (QaulityID != "" && QaulityID != null && QaulityID.Trim() != "0")
                    str += "  and isnull(QaulityID,'0')='" + (QaulityID == "" ? "0" : QaulityID.ToString()) + "' ";
                if (FabID != "" && FabID != null && FabID.Trim() != "0")
                    str += " and isnull(FabID,'0')='" + (FabID == "" ? "0" : FabID.ToString()) + "' ";

            }
            else
            {
                str = "select * from OrderIsuueAcc where 1=1";
                if (Key_Number != "")
                    str += "  and Key_number='" + Key_Number + "'";
                if (PONO != "")
                    str += " and po_no='" + PONO + "'";

                if (ColorID != "" && ColorID != "0")
                    str += " and isnull(ColorID,'0')='" + (ColorID == "" ? "0" : ColorID.ToString()) + "'";
                if (AccType != "" && AccType != "0")
                    str += " and isnull(TypeID,'0')='" + (AccType == "" ? "0" : AccType.ToString()) + "' ";
                if (Size != "" && Size != "0")
                    str += "  and isnull(Sizeid,'0')='" + (Size == "" ? "0" : Size.ToString()) + "' ";
                if (FabID != "")
                    str += " and isnull(FabID,'0')='" + (FabID == "" ? "0" : FabID.ToString()) + "' ";
            }
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            if (dt.Rows.Count > 0)
            {
                DataListOrder.DataSource = dt;
                DataListOrder.DataBind();
                LblPONO.Text = PONO;
                LblFabric.Text = dt.Rows[0]["FabType"].ToString();
                LblKey.Text = Key_Number;
                LblStyle.Text = Request.QueryString["StyleNo"];
            }
        }
        catch
        {
        }
    }

    protected void DataListOrder_ItemDataBound(object sender, DataListItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            HiddenField HPONo = (HiddenField)e.Item.FindControl("HPONo");
            HiddenField HTypeFab = (HiddenField)e.Item.FindControl("HTypeFab");
            RadGrid RdGridOrderIssue_Rec = (RadGrid)e.Item.FindControl("RdGridOrderIssue_Rec");
            RadGrid RdGridIssue = (RadGrid)e.Item.FindControl("RdGridIssue");
            string PONO = string.Empty, ColorID = string.Empty, PrintID = string.Empty, QaulityID = string.Empty, FabID = string.Empty, Key_Number = string.Empty, MatType = string.Empty, Size = string.Empty, AccType = string.Empty;

            PONO = Request.QueryString["PoNo"];
            ColorID = Request.QueryString["Colorid"];
            PrintID = Request.QueryString["Print"];
            QaulityID = Request.QueryString["Qty"];
            FabID = Request.QueryString["MatId"];
            Key_Number = Request.QueryString["Key_Number"];
            MatType = Request.QueryString["MatType"];
            Size = Request.QueryString["Size"];
            string str = "select * from OrderWise_Iss_rec where 1=1 ";
            if (Key_Number != "")
                str += "  and Key_number='" + Key_Number + "'";
            if (HPONo.Value != "")
                str += " and po_no='" + HPONo.Value + "'";

            if (ColorID != "" && ColorID != "0")
                str += " and isnull(ColorID,'0')='" + (ColorID == "" ? "0" : ColorID.ToString()) + "'";
            if (PrintID != "" && PrintID != "0")
                str += " and isnull([PrintID],'0')='" + (PrintID == "" ? "0" : PrintID.ToString()) + "' ";
            if (QaulityID != "" && QaulityID != "0")
                str += "  and isnull(QaulityID,'0')='" + (QaulityID == "" ? "0" : QaulityID.ToString()) + "' ";
            if (FabID != "" && FabID.Trim() != "0")
                str += " and isnull(FabID,'0')='" + (FabID == "" ? "0" : FabID.ToString()) + "' ";


            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            if (dt.Rows.Count > 0)
            {
                RdGridOrderIssue_Rec.DataSource = dt;
                RdGridOrderIssue_Rec.DataBind();

                LblPONO.Text = HPONo.Value;
                LblFabric.Text = dt.Rows[0]["FabType"].ToString();
                LblOrderQty.Text = dt.Rows[0]["ordered_qty"].ToString();
            }

            //string StrIssue = string.Empty;
            //StrIssue = "Select [status],Qty_issue  from Issuef where po_no='PL13-30611' and Process <> 'Grey'";

            //DataTable dtt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrIssue).Tables[0];
            //if (dtt.Rows.Count > 0)
            //{
            //    RdGridIssue.DataSource = dtt;
            //    RdGridIssue.DataBind();
            //}


        }



    }
    decimal SumQty = 0, IssueQty = 0;
    protected void RdGridOrderIssue_Rec_ItemDataBound(object sender, GridItemEventArgs e)
    {
        if (e.Item.ItemType == GridItemType.Item || e.Item.ItemType == GridItemType.AlternatingItem)
        {
            Label LblQTY = (Label)e.Item.FindControl("LblQTY");
            SumQty += Convert.ToDecimal(LblQTY.Text);



        }
        if (e.Item.ItemType == GridItemType.Footer)
        {
            string StrIssue = string.Empty;
            StrIssue = "Select [status],Qty_issue  from Issuef where po_no='" + Request.QueryString["PoNo"] + "' and Process <> 'Grey'";

            DataTable dtt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrIssue).Tables[0];
            if (dtt.Rows.Count > 0)
            {
                IssueQty = Convert.ToDecimal(dtt.Rows[0]["Qty_issue"].ToString());
            }


            Label LblQTYTOT = (Label)e.Item.FindControl("LblQTYTOT");
            LblQTYTOT.Text = (SumQty - IssueQty).ToString();

            LblQTYTOT.Text = (SumQty ).ToString();
        }
    }
    decimal SumIssue = 0;
    protected void RdGridIssue_ItemDataBound(object sender, GridItemEventArgs e)
    {

        if (e.Item.ItemType == GridItemType.Item || e.Item.ItemType == GridItemType.AlternatingItem)
        {
            Label LblQtyIssue = (Label)e.Item.FindControl("LblQtyIssue");

            SumIssue += Convert.ToDecimal(LblQtyIssue.Text);
        }

        if (e.Item.ItemType == GridItemType.Footer)
        {
            Label LblQtyIssueTOT = (Label)e.Item.FindControl("LblQtyIssueTOT");
            Label LblAllTot = (Label)e.Item.FindControl("LblAllTot");
            LblQtyIssueTOT.Text = SumIssue.ToString();
            LblAllTot.Text = Convert.ToString(SumQty - SumIssue);
        }
    }
}