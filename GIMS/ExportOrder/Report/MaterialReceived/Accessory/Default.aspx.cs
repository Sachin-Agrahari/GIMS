using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExportOrder_Report_MaterialReceived_Accessory_Default : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            int BuyerID = int.Parse(Request.QueryString["BuyerID"].ToString());
            int StyleID = int.Parse(Request.QueryString["StyleID"].ToString());
            int AccID = int.Parse(Request.QueryString["AccID"].ToString());
            int TypeID = int.Parse(Request.QueryString["TypeID"].ToString());
            int SizeId = int.Parse(Request.QueryString["SizeID"].ToString());
            int ColorID = int.Parse(Request.QueryString["ColorID"].ToString());
            string Process = Request.QueryString["Process"].ToString();
            int S_Acc_ID = int.Parse(Request.QueryString["SF_ID"].ToString());
            MatRecievedUC1.BindGrid(BuyerID, StyleID, Process, S_Acc_ID, AccID, TypeID, SizeId, ColorID);

        }
    }
}