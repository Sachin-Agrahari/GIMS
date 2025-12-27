using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using Microsoft.ApplicationBlocks.Data;
using System.Configuration;
using Telerik.Web.UI;

public partial class TandAapproval_Controls_Order_IssueRec_Both : System.Web.UI.UserControl
{
    #region Global Variable
    GGWebService CompDet = new GGWebService();
    decimal  SummaryTot = 0;
    public Globle GBmethod = new Globle();
    #endregion
    #region Load Event
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["CompCode"] != null)
                {
                    DataTable Dt = new DataTable();
                    Dt = CompDet.GetCompName(Request.QueryString["CompCode"].ToString());
                    LblCompName.Text = Dt.Rows[0]["COMPANY"].ToString();
                    LblAddress.Text = Dt.Rows[0]["ADDRESS1"].ToString();
                }

            }


        }
        catch { }
    }
    #endregion
    #region Bind DataList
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
                //if (ColorID != "" && ColorID != null && ColorID.Trim() != "0")
                //    str += " and isnull(ColorID,'0')='" + (ColorID == "" ? "0" : ColorID.ToString()) + "'";
                //if (PrintID != "" && PrintID != null && PrintID.Trim() != "0")
                //    str += " and isnull([PrintID],'0')='" + (PrintID == "" ? "0" : PrintID.ToString()) + "' ";
                //if (QaulityID != "" && QaulityID != null && QaulityID.Trim() != "0")
                //    str += "  and isnull(QaulityID,'0')='" + (QaulityID == "" ? "0" : QaulityID.ToString()) + "' ";
                //if (FabID != "" && FabID != null && FabID.Trim() != "0")
                //    str += " and isnull(FabID,'0')='" + (FabID == "" ? "0" : FabID.ToString()) + "' ";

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

            HCountRecord.Value = dt.Rows.Count.ToString();
            DataListOrder.DataSource = dt;
            DataListOrder.DataBind();

            if (dt.Rows.Count > 0)
            {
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
    #endregion
    #region DatalistItemDataBound
    int counter = 0;
    protected void DataListOrder_ItemDataBound(object sender, DataListItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {

            counter = counter + 1;
            HiddenField HPONo = (HiddenField)e.Item.FindControl("HPONo");
            HiddenField HTypeFab = (HiddenField)e.Item.FindControl("HTypeFab");
            RadGrid RdGridOrderIssue_Rec = (RadGrid)e.Item.FindControl("RdGridOrderIssue_Rec");
            RadGrid RdGridIssue = (RadGrid)e.Item.FindControl("RdGridIssue");
            Label LblIsRecFabric = (Label)e.Item.FindControl("LblIsRecFabric");
            Label LblOrderIsRecQty = (Label)e.Item.FindControl("LblOrderIsRecQty");
            RadGrid GVGreySummary = (RadGrid)e.Item.FindControl("GVGreySummary");

            string PONO = string.Empty, ColorID = string.Empty, PrintID = string.Empty, QaulityID = string.Empty, FabID = string.Empty, Key_Number = string.Empty, MatType = string.Empty, Size = string.Empty, AccType = string.Empty;

            HiddenField HFabId = (HiddenField)e.Item.FindControl("HFabId");
            HiddenField HColorId = (HiddenField)e.Item.FindControl("HColorId");
            HiddenField HPrintID = (HiddenField)e.Item.FindControl("HPrintID");
            HiddenField HQualityId = (HiddenField)e.Item.FindControl("HQualityId");


            //PONO = Request.QueryString["PoNo"];
            //ColorID = Request.QueryString["Colorid"];
            //PrintID = Request.QueryString["Print"];
            //QaulityID = Request.QueryString["Qty"];
            //FabID = Request.QueryString["MatId"];
            //Key_Number = Request.QueryString["Key_Number"];
            //MatType = Request.QueryString["MatType"];
            //Size = Request.QueryString["Size"];

            PONO = Request.QueryString["PoNo"];
            ColorID = HColorId.Value;
            PrintID = HPrintID.Value;
            QaulityID = HQualityId.Value;
            FabID = HFabId.Value;
            Key_Number = Request.QueryString["Key_Number"];
            MatType = Request.QueryString["MatType"];
            Size = Request.QueryString["Size"];

            string StrIssue = string.Empty;



            //StrIssue = "Select Issuef.Challanno,Issuef.challanDt,Issuef.Qty_issue,UNIT.UNITS UOM ,Issuef.Width ,PTY_MT.NAME SupName,Fabric.FABRIC,Quality.QUALITY ,Issuef.Process";
            //StrIssue += "  ,(select sum(Qty_issue) Qty_issue1 from issuef WHERE Po_no='" + HPONo.Value + "' and Process <>'Grey')Qty_issue";
            //StrIssue += " from Issuef  inner join UNIT on Issuef.UOM=UNIT.id inner join PTY_MT on PTY_MT.Id  =Issuef.Sname";
            //StrIssue += " inner join Fabric on Fabric.id=Issuef.Fabric";
            //StrIssue += " inner join QUALITY on QUALITY.id=Issuef.Quality";
            //StrIssue += "  where po_no='" + HPONo.Value + "' and Issuef.Key_number = '" + Key_Number + "' and upper(rtrim(ltrim(Process))) = upper(rtrim(ltrim('Grey')))";

            //StrIssue = "Select Issuef.Challanno,Issuef.challanDt,Issuef.Qty_issue,UNIT.UNITS UOM ,Issuef.Width ,PTY_MT.NAME SupName,Fabric.FABRIC,Quality.QUALITY ,Issuef.Process";
            //StrIssue += "  ,(select sum(isnull(Qty_issue,0)) Qty_issue1 from issuef WHERE Po_no='" + HPONo.Value + "' and Process <>'Grey'  and Fabric=" + FabID + " and [Print]=" + PrintID + " and Colour=" + ColorID + " and Quality=" + QaulityID + ")Qty_issue";
            //StrIssue += " from Issuef  inner join UNIT on Issuef.UOM=UNIT.id inner join PTY_MT on PTY_MT.Id  =Issuef.Sname";
            //StrIssue += " inner join Fabric on Fabric.id=Issuef.Fabric";
            //StrIssue += " inner join QUALITY on QUALITY.id=Issuef.Quality";
            //StrIssue += "  where po_no='" + HPONo.Value + "' and upper(rtrim(ltrim(Process))) = upper(rtrim(ltrim('Grey'))) and Issuef.Key_Number='" + Key_Number + "' ";
            //StrIssue += "    and Issuef.Fabric=" + FabID + " and Issuef.[Print]=" + PrintID + " and Issuef.Colour=" + ColorID + " and Issuef.Quality=" + QaulityID + "";


            //StrIssue = "Select Issuef.Challanno,Issuef.challanDt,Issuef.Qty_issue,UNIT.UNITS UOM ,Issuef.Width ,PTY_MT.NAME SupName,Fabric.FABRIC,Quality.QUALITY ,Issuef.Process";
            //StrIssue += "  ,(select sum(isnull(Qty_issue,0)) Qty_issue1 from issuef WHERE   Key_Number='" + Key_Number + "' and isnull(Fabric,0)=" + FabID + " and isnull([Print],0)=" + PrintID + " and isnull(Colour,0)=" + ColorID + " and isnull(Quality,0)=" + QaulityID + ")Qty_issue";
            //StrIssue += " from Issuef  inner join UNIT on Issuef.UOM=UNIT.id inner join PTY_MT on PTY_MT.Id  =Issuef.Vendor";
            //StrIssue += " inner join Fabric on Fabric.id=Issuef.Fabric";        
            //StrIssue += " inner join QUALITY on QUALITY.id=Issuef.Quality";
            //StrIssue += "  where   Issuef.Key_Number='" + Key_Number + "' ";
            //StrIssue += "    and isnull(Issuef.Fabric,0)=" + FabID + " and isnull(Issuef.[Print],0)=" + PrintID + " and isnull(Issuef.Colour,0)=" + ColorID + " and isnull(Issuef.Quality,0)=" + QaulityID + "";

            StrIssue = "   select Challanno,challanDt,Qty_issue, UOM ,Width ,SupName, FabType FABRIC ,L_Size,Net";
            StrIssue += "  from OrderIsuue  WHERE   Key_Number='14-5749'  and  Po_No='" + HPONo.Value + "'";
            StrIssue += "  and isnull(FabiD,0)=" + FabID + " and isnull(printID,0)=" + PrintID + " ";
            StrIssue += "  and isnull(ColorID,0)=" + ColorID + "";
            StrIssue += "  and isnull(QaulityID,0)=" + QaulityID + "";

            DataTable dtt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrIssue).Tables[0];
            if (dtt.Rows.Count > 0)
            {
                RdGridIssue.DataSource = dtt;
                RdGridIssue.DataBind();
                LblFabric.Text = dtt.Rows[0]["FABRIC"].ToString();
                // LblOrderIsRecQty.Text = dt.Rows[0]["FabType"].ToString();
            }


            // string str = "select * from OrderWise_Iss_rec where 1=1 ";

            //string str = " Select * from (";
            //str += "  select PO_NO,0 Qty_issue ,Recvd_qty,case when Item_Status = 'Fresh' then 0 when Item_Status = 'reProcessing' then 2 end Status,Challandt,Invoice_no,invoice_dt,uom,Width,remark,FabType,ordered_qty,Item_Status from OrderWise_Iss_rec ";
            //str += "  where 1=1  and Key_number='" + Key_Number + "' and po_no='" + HPONo.Value + "'";
            //str += "  union All";
            //str += "  select Po_No,Qty_issue,0 Recvd_qty,1 as Status,Challandt,'' Invoice_no,null invoice_dt, '' uom,'' Width,'' remark,'' FabType,0 ordered_qty,'Re-issue' Item_Status from issuef ";
            //str += "   where 1=1  and Key_number='" + Key_Number + "' and po_no='" + HPONo.Value + "' and Status ='reProcessing') o order BY Status";

            //string str = " Select * from (";
            //str += "  select PO_NO,0 Qty_issue ,Recvd_qty,case when Item_Status = 'Fresh' then 0 when Item_Status = 'reProcessing' then 2 end Status,Challandt,Invoice_no,invoice_dt,uom,Width,remark,FabType,ordered_qty,Item_Status from OrderWise_Iss_rec ";
            //str += "  where 1=1   and po_no='" + HPONo.Value + "' and Key_Number='" + Key_Number + "' ";
            //str += "  and  FabID=" + FabID + " and PrintId=" + PrintID + " and ColorID=" + ColorID + " and QaUlityId=" + QaulityID + " ";
            //str += "  union All";
            //str += "  select Po_No,Qty_issue,0 Recvd_qty,1 as Status,Challandt,'' Invoice_no,null invoice_dt, '' uom,'' Width,'' remark,'' FabType,0 ordered_qty,'Re-issue' Item_Status from issuef ";
            //str += "  where 1=1  and po_no='" + HPONo.Value + "' and Status ='reProcessing' and Key_Number='" + Key_Number + "' ";
            //str += "  and  Fabric=" + FabID + " and [Print]=" + PrintID + " and Colour=" + ColorID + " and Quality=" + QaulityID + ") o order BY Status";

            string str = " Select * from (";
            str += "  select PO_NO,0 Qty_issue ,Recvd_qty,case when Item_Status = 'Fresh' then 0 when Item_Status = 'reProcessing' then 2 end Status,Challandt,Invoice_no,invoice_dt,uom,Width,remark,FabType,ordered_qty,Item_Status,Fabric,[Print],Name Color,Quality from OrderWise_Iss_rec ";
            str += "  where 1=1    and Key_Number='" + Key_Number + "' ";
            str += "  and  isnull(FabID,0)=" + FabID + " and isnull(PrintId,0)=" + PrintID + " and isnull(ColorID,0)=" + ColorID + " and isnull(QaUlityId,0)=" + QaulityID + " ";
            str += "  union All";
            str += "  select Po_No,Qty_issue,0 Recvd_qty,1 as Status,Challandt,'' Invoice_no,null invoice_dt, '' uom,'' Width,'' remark,'' FabType,0 ordered_qty,'Re-issue' Item_Status ,'' Fabric,'' [Print],'' Color, '' Quality from issuef ";
            str += "  where 1=1  and Status ='reProcessing' and Key_Number='" + Key_Number + "' ";
            str += "  and  isnull(Fabric,0)=" + FabID + " and isnull([Print],0)=" + PrintID + " and isnull(Colour,0)=" + ColorID + " and isnull(Quality,0)=" + QaulityID + ") o order BY Status";


            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            if (dt.Rows.Count > 0)
            {
                RdGridOrderIssue_Rec.DataSource = dt;
                RdGridOrderIssue_Rec.DataBind();

                LblPONO.Text = HPONo.Value;

                LblIsRecFabric.Text = dt.Rows[0]["FabType"].ToString() + "" + dt.Rows[0]["Print"].ToString() + "" + dt.Rows[0]["Color"].ToString() + "" + dt.Rows[0]["Quality"].ToString();
                LblOrderIsRecQty.Text = dt.Rows[0]["ordered_qty"].ToString();
            }
            //LblFabric.Text = dt.Rows[0]["FabType"].ToString();
            //LblOrderQty.Text = dt.Rows[0]["ordered_qty"].ToString();

            //string strSummary = "   Select * from (";
            //strSummary += " select case when Item_Status = 'Fresh' then 'Recieve' when  Item_Status = 'Reprocessing' then 'Re-Recieve' end";
            //strSummary += " Item_Status,Sum(Recvd_qty) Qty,case when Item_Status = 'Fresh' then 1 when  Item_Status = 'Reprocessing' then 3 end [Type]  from OrderWise_Iss_rec ";
            //strSummary += " where 1=1  and Key_number='" + Key_Number + "' and po_no='" + HPONo.Value + "' Group BY Item_Status";
            //strSummary += " union All";
            //strSummary += " select case when [Status] = 'Fresh' then 'Grey Issue' when  [Status] = 'Reprocessing' then 'Re-Issue' end ,sum(Qty_issue) Qty ,case when [Status] = 'Fresh' then 0 when  [Status] = 'Reprocessing' then 2 end  [Type] from issuef ";
            //strSummary += " where 1=1  and Key_number='" + Key_Number + "' and po_no='" + HPONo.Value + "' Group BY [Status]) o order BY [Type] ";


            if (int.Parse(HCountRecord.Value) == counter)
            {
                //string strSummary = "   Select * from (";
                //strSummary += " select case when Item_Status = 'Fresh' then 'Recieve' when  Item_Status = 'Reprocessing' then 'Re-Recieve' end";
                //strSummary += " Item_Status,Sum(Recvd_qty) Qty,case when Item_Status = 'Fresh' then 1 when  Item_Status = 'Reprocessing' then 3 end [Type]  from OrderWise_Iss_rec ";
                //strSummary += " where 1=1   and po_no='" + HPONo.Value + "' and Key_Number='" + Key_Number + "' ";
                //strSummary += " and  Fabric=" + FabID + " and PrintId=" + PrintID + " and ColorID=" + ColorID + " and QaulityID=" + QaulityID + "";
                //strSummary += " Group BY Item_Status";
                //strSummary += " union All";
                //strSummary += " select case when [Status] = 'Fresh' then 'Grey Issue' when  [Status] = 'Reprocessing' then 'Re-Issue' end ,sum(Qty_issue) Qty ,case when [Status] = 'Fresh' then 0 when  [Status] = 'Reprocessing' then 2 end  [Type] from issuef ";
                //strSummary += " where 1=1   and po_no='" + HPONo.Value + "' and Key_Number='" + Key_Number + "' ";
                //strSummary += " and  Fabric=" + FabID + " and [Print]=" + PrintID + " and Colour=" + ColorID + " and Quality=" + QaulityID + "";
                //strSummary += " Group BY [Status]) o order BY [Type] ";

                string strSummary = "   Select * from (";
                strSummary += " select case when Item_Status = 'Fresh' then 'Recieve' when  Item_Status = 'Reprocessing' then 'Re-Recieve' end";
                strSummary += " Item_Status,Sum(Recvd_qty) Qty,case when Item_Status = 'Fresh' then 1 when  Item_Status = 'Reprocessing' then 3 end [Type]  from OrderWise_Iss_rec ";
                strSummary += " where 1=1  and po_no='" + HPONo.Value + "'   and Key_Number='" + Key_Number + "' ";
                // strSummary += " and  isnull(FabID,0)=" + FabID + " and isnull(PrintId,0)=" + PrintID + " and isnull(ColorID,0)=" + ColorID + " and isnull(QaulityID,0)=" + QaulityID + "";
                strSummary += " Group BY Item_Status";
                strSummary += " union All";
                strSummary += " select case when [Status] = 'Fresh' then 'Grey Issue' when  [Status] = 'Reprocessing' then 'Re-Issue' end ,sum(Qty_issue) Qty ,case when [Status] = 'Fresh' then 0 when  [Status] = 'Reprocessing' then 2 end  [Type] from issuef ";
                strSummary += " where 1=1  and po_no='" + HPONo.Value + "'  and Key_Number='" + Key_Number + "' ";
                //    strSummary += " and  isnull(Fabric,0)=" + FabID + " and isnull([Print],0)=" + PrintID + " and isnull(Colour,0)=" + ColorID + " and isnull(Quality,0)=" + QaulityID + "";
                strSummary += " Group BY [Status]) o order BY [Type] ";


                DataTable dtSummary = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strSummary).Tables[0];
                if (dtSummary.Rows.Count > 0)
                {
                    GVGreySummary.DataSource = dtSummary;
                    GVGreySummary.DataBind();
                }

            }
            else
            {
                GVGreySummary.Visible = false;
            }



        }
    }
    #endregion
    #region IssueRecGrid ItemDatabound
    decimal  SumBal = 0;
    protected void RdGridOrderIssue_Rec_ItemDataBound(object sender, GridItemEventArgs e)
    {
        try
        {
            if (e.Item.ItemType == GridItemType.Item || e.Item.ItemType == GridItemType.AlternatingItem)
            {
                Label LblQTY = (Label)e.Item.FindControl("LblQTY");
                Label LblRecQTY = (Label)e.Item.FindControl("LblRecQTY");
                Label LblBalQTY = (Label)e.Item.FindControl("LblBalQTY");
                if (e.Item.RowIndex == 0)
                {
                    LblBalQTY.Text = LblRecQTY.Text;
                    SumBal = Convert.ToDecimal(LblBalQTY.Text);
                }
                else
                {
                    SumBal = (SumBal - Convert.ToDecimal(LblQTY.Text) + Convert.ToDecimal(LblRecQTY.Text));
                    LblBalQTY.Text = SumBal.ToString();
                }



                //SumBal += Convert.ToDecimal(LblRecQTY.Text);

                //LblBalQTY.Text = (SumBal - Convert.ToDecimal(LblQTY.Text)).ToString();

                //SumToTQty += Convert.ToDecimal(LblQTY.Text);
            }

            if (e.Item.ItemType == GridItemType.Footer)
            {

                Label LblQTYTOT = (Label)e.Item.FindControl("LblQTYTOT");
                LblQTYTOT.Text = SumBal.ToString();// (SumToTQty - SumIssueQty1).ToString();
                SummaryTot = SummaryTot - SumBal;
                SumBal = 0;
            }
        }
        catch { }

    }
    #endregion
    #region Issue_Grid
    decimal SumIssueTotQty = 0;
    protected void RdGridIssue_ItemDataBound(object sender, GridItemEventArgs e)
    {
        try
        {
            if (e.Item.ItemType == GridItemType.Item || e.Item.ItemType == GridItemType.AlternatingItem)
            {
                Label LblIssueQty = (Label)e.Item.FindControl("LblIssueQty");
                Label LblIssueQty1 = (Label)e.Item.FindControl("LblIssueQty1");
                Label lblLNet = (Label)e.Item.FindControl("lblLNet");
                SumIssueTotQty += Convert.ToDecimal(lblLNet.Text);
                //SumIssueQty1 += Convert.ToDecimal(LblIssueQty1.Text);
            }

            if (e.Item.ItemType == GridItemType.Footer)
            {
                Label LblIssueTotQty = (Label)e.Item.FindControl("LblIssueTotQty");
                LblIssueTotQty.Text = SumIssueTotQty.ToString();

                SummaryTot = SummaryTot + SumIssueTotQty;
                SumIssueTotQty = 0;
            }
        }
        catch { }


    }
    #endregion
    #region Summary Grid ItemDatabound
   // decimal SumQtyRec = 0, SumQtyIssue = 0;
    protected void GVGreySummary_ItemDataBound(object sender, GridItemEventArgs e)
    {
        try
        {
            if (e.Item.ItemType == GridItemType.Item || e.Item.ItemType == GridItemType.AlternatingItem)
            {

            }
            if (e.Item.ItemType == GridItemType.Footer)
            {
                Label LblTotSumary = (Label)e.Item.FindControl("LblTotSumary");
                LblTotSumary.Text = SummaryTot.ToString(); ;
            }
        }
        catch { }
    }
    #endregion
}