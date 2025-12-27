using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.ApplicationBlocks.Data;
using Telerik.Web.UI;
using System.Web.UI.HtmlControls;


public partial class TandAapproval_OCR_ENTRY : System.Web.UI.Page
{
    #region Form Load event bind textboxes
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            try
            {
                LblKey_Number.Text = Session["KeyNumbers"].ToString();
                LblStyleNo.Text = Session["Style"].ToString();
                TxtFOB.Focus();
                FINDUNIQUEOCRNO();
                GetShippedQty();
                GetAccFabQty();

                HtmlGenericControl body = (HtmlGenericControl)Master.FindControl("Body1");
                body.Attributes.Add("onload", "ComputeCosts()");

            }
            catch { }

        }
    }
    #endregion
    #region Submit new OcrEntry
    protected void BtnSubmit_Click(object sender, EventArgs e)
    {

        try
        {
            string str = "select *  from OCR_Entry where KEY_NUMBER like('" + Session["KeyNumbers"].ToString() + "')";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            if (dt.Rows.Count <= 0)
            {
                if (TxtBal.Text != "" && TxtFOB.Text != "" && TxtPurGintCost.Text != "" && TxtShippedQty.Text != "" && TxtFabCost.Text != "" && TxtAccCost.Text != "" && TxtConsume.Text != "")
                {

                    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
                    SqlCommand cmd = new SqlCommand("sp_SubmitOCR", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    con.Open();
                    cmd.Parameters.AddWithValue("@OCRNO", TxtOCRNO.Text);
                    cmd.Parameters.AddWithValue("@OCRDate", DateTime.Today.ToString("dd-MMM-yyyy"));
                    cmd.Parameters.AddWithValue("@Key_Number", Session["KeyNumbers"].ToString());
                    if (TxtFOB.Text != "")
                        cmd.Parameters.AddWithValue("@FOB", Convert.ToDecimal(TxtFOB.Text));
                    else
                        cmd.Parameters.AddWithValue("@FOB", 0);
                    if (TxtPurGintCost.Text != "")
                        cmd.Parameters.AddWithValue("@GINT", Convert.ToDecimal(TxtPurGintCost.Text));
                    else
                        cmd.Parameters.AddWithValue("@GINT", 0);

                    if (TxtShippedQty.Text != "")
                        cmd.Parameters.AddWithValue("@Ship_Qty", Convert.ToDecimal(TxtShippedQty.Text));
                    else
                        cmd.Parameters.AddWithValue("@Ship_Qty", 0);


                    if (TxtFabCost.Text != "")
                        cmd.Parameters.AddWithValue("@Fab_Cost", Convert.ToDecimal(TxtFabCost.Text));
                    else
                        cmd.Parameters.AddWithValue("@Fab_Cost", 0);
                    if (TxtAccCost.Text != "")
                        cmd.Parameters.AddWithValue("@Acc_Cost", Convert.ToDecimal(TxtAccCost.Text));
                    else
                        cmd.Parameters.AddWithValue("@Acc_Cost", 0);
                    if (TxtConsume.Text != "")
                        cmd.Parameters.AddWithValue("@Consume_Cost", Convert.ToDecimal(TxtConsume.Text));
                    else
                        cmd.Parameters.AddWithValue("@Consume_Cost", 0);

                    if (TxtBal.Text != "")
                        cmd.Parameters.AddWithValue("@Balance ", Convert.ToDecimal(TxtBal.Text));
                    else
                        cmd.Parameters.AddWithValue("@Balance ", 0);
                    if (TxtPerBal.Text != "")
                        cmd.Parameters.AddWithValue("@Bal_Per", Convert.ToDecimal(TxtPerBal.Text));
                    else
                        cmd.Parameters.AddWithValue("@Bal_Per", 0);

                    cmd.ExecuteNonQuery();
                    BtnReport_Click(sender, e);
                    FINDUNIQUEOCRNO();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Please fill all field')", true);
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Record Already exit of this key number')", true);
            }

        }
        catch { }

    }
    #endregion
    #region Find MaxOCRNo
    public void FINDUNIQUEOCRNO()
    {
        try
        {
            string OCRNO;
            string str = "select Max(OCRNO) OCRNO  from OCR_Entry";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            if (dt.Rows.Count > 0)
            {
                if (dt.Rows[0]["OCRNO"].ToString() != "")
                {
                    OCRNO = dt.Rows[0]["OCRNO"].ToString();
                }
                else
                {
                    OCRNO = "0";
                }
            }
            else
            {
                OCRNO = "0";
            }
            TxtOCRNO.Text = (Convert.ToInt16(OCRNO) + 1).ToString();
            TxtFOB.Text = "";
            TxtPurGintCost.Text = "";
            TxtFabCost.Text = "";
            TxtAccCost.Text = "";
            TxtConsume.Text = "";
            TxtBal.Text = "";
            TxtPerBal.Text = "";
        }
        catch { }
    }
    #endregion
    #region GetShippedQty from Table
    decimal TotFob = 0, TotPGint = 0;
    decimal TotShippedQty = 0;
    decimal TotConv = 0, FOB = 0, Conv = 0, Tot=0;
    public void GetShippedQty()
    {
        try
        {

            string KeySplit = "select item from dbo.Split( '" + Session["KeyNumbers"].ToString() + "',',')";

            DataTable dtSplit = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, KeySplit).Tables[0];
            if (dtSplit.Rows.Count > 0)
            {
                for (int i = 0; i < dtSplit.Rows.Count; i++)
                {
                                        
                    string str = " select p.key_number,((Bud.FabricActual+Bud.AccessoryActual+bud.ProductionActual+bud.OtherActual)* p.ShippedQty )Tact,p.ShippedQty,Conv,FOB,round(p.ShippedQty *FOB *Conv,0)  TFOB from  (select EO.KEY_NUMBER,sum(OcQ.ShippedQty) ShippedQty ,sum(isnull(Avg_Rate_Nu,0)) as FOB ,Sum(isnull(ECurr_Conv,0)) as Conv from Export_ORder EO";
                    str += "  inner join OrderCalcQty OcQ on EO.KEY_NUMBER=OcQ.KEY_NUMBER  where EO.KEY_NUMBER='" + dtSplit.Rows[i]["item"].ToString() + "' group by EO.KEY_NUMBER)p";
                    str += "  inner join BudgetingSummary Bud on p.KEY_NUMBER =Bud.Key_Number ";


                    DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];

                    TotFob += Convert.ToDecimal(dt.Rows[0]["TFOB"].ToString());
                    TotShippedQty += Convert.ToDecimal(dt.Rows[0]["ShippedQty"].ToString());
                    TotConv += Convert.ToDecimal(dt.Rows[0]["Conv"].ToString());
                    FOB = Convert.ToDecimal(dt.Rows[0]["FOB"].ToString());
                    Conv = Convert.ToDecimal(dt.Rows[0]["Conv"].ToString());
                    TotPGint += Convert.ToDecimal(dt.Rows[0]["Tact"].ToString());

                   
                }
            }


            TxtFOB.Text = TotFob.ToString();
            TxtShippedQty.Text = TotShippedQty.ToString();      

            TxtPurGintCost.Text = TotPGint.ToString();
            TxtConsume.Text = Math.Round((TotPGint * 100 / 150), 0).ToString();

            


        }
        catch { }
    }
    #endregion
    #region GetFab/AccCost from Table
    public void GetAccFabQty()
    {
        try
        {
            string str = " select max(Acc_Cost)Acc_Cost, max(FabCost) FabCost from(";
            str += " select case when materialType='A'  then round(sum(isnull(actualvalue,0)),0) else 0  end   'Acc_Cost',";
            str += " case when materialType='F'  then round(sum(isnull(actualvalue,0)),0) else 0 end  'FabCost'";
            str += " from OL_OrderSpecification  where KEY_NUMBER in(select item from dbo.Split( '" + Session["KeyNumbers"].ToString() + "',','))";
            str += "  group by materialType)p";

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            if (dt.Rows.Count > 0)
            {
                TxtFabCost.Text = dt.Rows[0]["FabCost"].ToString();
                TxtAccCost.Text = dt.Rows[0]["Acc_Cost"].ToString();
            }

            Tot = Convert.ToDecimal(TxtPurGintCost.Text) -(Convert.ToDecimal(TxtFabCost.Text) + Convert.ToDecimal(TxtAccCost.Text) + Convert.ToDecimal(TxtConsume.Text));
            TxtBal.Text = Tot.ToString();
            TxtPerBal.Text = Math.Round((Convert.ToDecimal(Tot) / Convert.ToDecimal(TxtPurGintCost.Text)) * 100).ToString();
        }
        catch { }
    }
    #endregion
    #region Call ReportPrinting
    protected void BtnReport_Click(object sender, EventArgs e)
    {
        try
        {
            string KeyFinder = Session["KeyNumbers"].ToString();
            KeyFinder = KeyFinder.TrimEnd(',');
            Session["KeyNumbers"] = KeyFinder;
            //string str = "select *  from OCR_Entry where KEY_NUMBER in(select item from dbo.Split( '" + Session["KeyNumbers"].ToString() + "',','))";
            string str = "select *  from OCR_Entry where KEY_NUMBER like('" + Session["KeyNumbers"].ToString() + "')";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            if (dt.Rows.Count > 0)
            {
                string url = "OCRPOP_UP.aspx?left=0";
                string s = "window.open('" + url + "', 'popupOCRSUMMARY', 'width=1380,height=1000,left=100,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";
                Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
            }
            else
            {

                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Record not found against this key number')", true);
            }




        }
        catch { }
    }
    #endregion
}