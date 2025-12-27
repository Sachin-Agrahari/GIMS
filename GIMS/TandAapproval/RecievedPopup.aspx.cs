using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class TandAapproval_RecievedPopup : System.Web.UI.Page
{
    string PONO = string.Empty, ColorID = string.Empty, PrintID = string.Empty, QaulityID = string.Empty, FabID = string.Empty, Key_Number = string.Empty, MatType = string.Empty, Size = string.Empty, AccType = string.Empty;

    protected void Page_Load(object sender, EventArgs e)
     {
        PONO = Request.QueryString["PoNo"];
        ColorID = Request.QueryString["Colorid"];
        PrintID = Request.QueryString["Print"];
        QaulityID = Request.QueryString["Qty"];
        FabID = Request.QueryString["MatId"];
        Key_Number = Request.QueryString["Key_Number"];
        MatType = Request.QueryString["MatType"];
        Size = Request.QueryString["Size"];

        if (Request.QueryString["AccType"] != null)
            AccType = Request.QueryString["AccType"];
        if (Request.QueryString["Type"].ToString() == "1")
        {
            OrderWise_Issue_Rec1.Visible = true;
            Order_Issue1.Visible = false;
            Order_IssueRec_Both1.Visible =false;
            OrderWise_Issue_Rec1.BindGrid(PONO, ColorID, PrintID, QaulityID, FabID, Key_Number, MatType, Size, AccType);

        }
        else if (Request.QueryString["Type"].ToString() == "2")
        {
            OrderWise_Issue_Rec1.Visible = false;
            Order_IssueRec_Both1.Visible =false;
            Order_Issue1.Visible = true;

            Order_Issue1.BindGrid(PONO, ColorID, PrintID, QaulityID, FabID, Key_Number, MatType, Size, AccType);
        }

        else if (Request.QueryString["Type"].ToString() == "3")
        {
            OrderWise_Issue_Rec1.Visible = false;
            Order_Issue1.Visible = false;
            Order_IssueRec_Both1.Visible = true;
            Order_IssueRec_Both1.BindGrid(PONO, ColorID, PrintID, QaulityID, FabID, Key_Number, MatType, Size, AccType);
        }
    }
}