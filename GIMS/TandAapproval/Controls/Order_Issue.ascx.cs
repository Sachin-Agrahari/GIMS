using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
//using ServiceReference1;
public partial class TandAapproval_Controls_Order_Issue : System.Web.UI.UserControl
{
    string PONO = string.Empty, ColorID = string.Empty, PrintID = string.Empty, QaulityID = string.Empty, FabID = string.Empty, Key_Number = string.Empty, MatType = string.Empty, Size = string.Empty, AccType = string.Empty;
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
                str = "select * from OrderIsuue  where 1=1";
                if (Key_Number != "")
                    str += "  and Key_number='" + Key_Number + "'";
                if (PONO != "")
                    str += " and po_no='" + PONO + "'";

                if (ColorID != "" && ColorID != "0")
                    str += " and isnull(ColorID,'0')='" + (ColorID == "" ? "0" : ColorID.ToString()) + "'";
                if (PrintID != "" && PrintID != "0")
                    str += " and isnull([PrintID],'0')='" + (PrintID == "" ? "0" : PrintID.ToString()) + "' ";
                if (QaulityID != "" && QaulityID != "0")
                    str += "  and isnull(QaulityID,'0')='" + (QaulityID == "" ? "0" : QaulityID.ToString()) + "' ";
                if (FabID != "" && FabID.Trim() != "0")
                    str += " and isnull(FabID,'0')='" + (FabID == "" ? "0" : FabID.ToString()) + "' ";

            }
            else
            {
                str = "select * from OrderIsuueAcc where 1=1";
                if (Key_Number != "")
                    str += "  and Key_number='" + Key_Number + "'";
                if (PONO != "")
                    str += " and po_no='" + PONO + "'";

                if (ColorID != "" && ColorID != "0" && ColorID != null)
                    str += " and isnull(ColorID,'0')='" + (ColorID == "" ? "0" : ColorID.ToString()) + "'";
                if (AccType != "" && AccType != "0" && AccType != null)
                    str += " and isnull(TypeID,'0')='" + (AccType == "" ? "0" : AccType.ToString()) + "' ";
                if (Size != "" && Size != "0" && Size!=null)
                    str += "  and isnull(Sizeid,'0')='" + (Size == "" ? "0" : Size.ToString()) + "' ";
                if ((FabID).Trim() != "" && FabID.Trim() != "0" && FabID.Trim() != null)
                    str += " and isnull(FabID,'0')='" + (FabID == "" ? "0" : FabID.ToString()) + "' ";
            }
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            if (dt.Rows.Count > 0)
            {
                RdGridOrderIssueOnly.DataSource = dt;
                RdGridOrderIssueOnly.DataBind();
              
                LblStyle.Text = Request.QueryString["StyleNo"];
                LblKey.Text = Key_Number;
            }
        }
        catch
        {
        }
    }
    decimal SumQty = 0;
    protected void RdGridOrderIssueOnly_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
    {
        if (e.Item.ItemType == GridItemType.Item || e.Item.ItemType == GridItemType.AlternatingItem)
        {
            Label LblQTY = (Label)e.Item.FindControl("LblQTY");
            SumQty += Convert.ToDecimal(LblQTY.Text);
            HiddenField HFabType = (HiddenField)e.Item.FindControl("HFabType");
            HiddenField Hsupname = (HiddenField)e.Item.FindControl("Hsupname");
            HiddenField HPono = (HiddenField)e.Item.FindControl("HPono");
            HiddenField Hfabtype = (HiddenField)e.Item.FindControl("Hfabtype");
            if (Hsupname.Value != "")
                LblFab.Text = HFabType.Value;
            if (Hsupname.Value != "")
                LblParty.Text = Hsupname.Value;
            if (HPono.Value != "")
                LblPoNo.Text = HPono.Value;
            if (Hfabtype.Value != "")
                LblFab.Text = Hfabtype.Value;


        }
        if (e.Item.ItemType == GridItemType.Footer)
        {
            Label LblQTYTOT = (Label)e.Item.FindControl("LblQTYTOT");
            LblQTYTOT.Text = SumQty.ToString();
        }

    }
}