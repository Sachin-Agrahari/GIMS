using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class TandAapproval_TnAStatusPopup : System.Web.UI.Page
{
    string[] str_Key_Numbers;
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (!Page.IsPostBack)
        //{
        //    if (Request.QueryString["key_Number"] != null)
        //    {
        //        string Key_Number = Request.QueryString["key_Number"].ToString();
        //        string Filter_Type = Request.QueryString["Filter_Type"].ToString();
        //        TnAStatus1.BindGlobalTAStatus(Key_Number, Filter_Type);
        //    }
        //}


        if (!Page.IsPostBack && Request.QueryString["key_Number"] != null)
        {
            string Key_Numbers = Request.QueryString["key_Number"].ToString();  //Request.QueryString["Key_Number"].ToString();
            Key_Numbers = Key_Numbers.Replace("%2c", ",");

            str_Key_Numbers = Key_Numbers.Split(',');

            //DataTable dt = new DataTable();
            //dt.Columns.AddRange(new DataColumn[1] { new DataColumn("Key", typeof(string)) });

            //for (int i = 0; i < str_Key_Numbers.Length; i++)
            //{
            //    dt.Rows.Add(str_Key_Numbers[i].ToString());
            //}
            //DataList1.DataSource = dt;
            //DataList1.DataBind();

            string str1 = "select Item from dbo.Split( '" + Key_Numbers + "',',')";
            string str = "Select  S.STYLENO,EOD.KEY_NUMBER,EOD.STYLE StyleID ";
            str += "    from Export_Order_Detail EOD   ";
            str += "         Left Join STYLE_SIZE_DELIVERY SSD on EOD.EDP_NUMBER = SSD.EDP_NUMBER and EOD.CompCode = SSD.CompCode		 ";
            str += "         Left Join STYLE S on EOD.STYLE = S.id ";
            str += "     where SSD.[STATUS] <> 'Cancelled' and EOD.KEY_NUMBER in (" + str1 + ")  ";
            str += "  Group by S.STYLENO,EOD.KEY_NUMBER,EOD.STYLE  ";

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                  CommandType.Text, str).Tables[0];
            DataList1.DataSource = dt;
            DataList1.DataBind();

            if (dt.Rows.Count > 0)
            {
                HiddenField HTnaKey_Number = (HiddenField)TnAStatus1.FindControl("HTnaKey_Number");
                HTnaKey_Number.Value = dt.Rows[0]["KEY_NUMBER"].ToString();
                HiddenField HTnaStyle = (HiddenField)TnAStatus1.FindControl("HTnaStyle");
                HTnaStyle.Value = dt.Rows[0]["StyleID"].ToString();
                TnAStatus1.BindGlobalTAStatus(dt.Rows[0]["KEY_NUMBER"].ToString(), "");

                ((HiddenField)Order_Detail_TNA1.FindControl("HKey_Number")).Value = dt.Rows[0]["KEY_NUMBER"].ToString();
                Order_Detail_TNA1.OrderDetBind(dt.Rows[0]["KEY_NUMBER"].ToString(), dt.Rows[0]["StyleID"].ToString());
               
            }

         //   TnAStatus1.BindGlobalTAStatus(str_Key_Numbers[0].ToString(), "");


            Session["Chk"] = "1";
          //  ((HiddenField)Order_Detail_TNA1.FindControl("HKey_Number")).Value = str_Key_Numbers[0].ToString();
            ((LinkButton)DataList1.Items[0].FindControl("lnkbtn_KeyNumber")).ForeColor = System.Drawing.Color.Red;
        }

    }

    protected void lnkbtn_KeyNumber_Click(object sender, EventArgs e)
    {
        Session["Chk"] = "2";
        LinkButton lnkbtn_KeyNumber = (LinkButton)sender;        

        HiddenField HTnaKey_Number = (HiddenField)TnAStatus1.FindControl("HTnaKey_Number");
        HTnaKey_Number.Value = lnkbtn_KeyNumber.CssClass;
        HiddenField HTnaStyle = (HiddenField)TnAStatus1.FindControl("HTnaStyle");
        HTnaStyle.Value = lnkbtn_KeyNumber.ToolTip;
        TnAStatus1.BindGlobalTAStatus(lnkbtn_KeyNumber.CssClass, "");

        ((HiddenField)Order_Detail_TNA1.FindControl("HKey_Number")).Value = lnkbtn_KeyNumber.CssClass;
        Order_Detail_TNA1.OrderDetBind(lnkbtn_KeyNumber.CssClass, lnkbtn_KeyNumber.ToolTip);
     

        ChangeActiveLinkColor(lnkbtn_KeyNumber.CssClass);
    }

    public void ChangeActiveLinkColor(string Key)
    {
        for (int i = 0; i < DataList1.Items.Count; i++)
        {
            LinkButton lnkbtn_KeyNumber = ((LinkButton)DataList1.Items[i].FindControl("lnkbtn_KeyNumber"));
            if (Key == lnkbtn_KeyNumber.Text)
                lnkbtn_KeyNumber.ForeColor = System.Drawing.Color.Red;
            else
                lnkbtn_KeyNumber.ForeColor = System.Drawing.Color.Navy;

        }
    }


}