using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using EntityClass;
using DataAccess;
using Telerik.Web;
using System.Data;

public partial class Purchase_po_startDt_endDtInsert : System.Web.UI.Page
{
    static string AccFab;
        
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
           
            if (Session["AccOrFab"].ToString() == "Acc")
            {
                if (Session["arrAccDate"] != null)
                {
                    hdn_po_no.Value = ((string[])Session["arrAccDate"])[0];
                    hdn_item.Value = ((string[])Session["arrAccDate"])[1];
                    hdn_styleNo.Value = ((string[])Session["arrAccDate"])[2];
                    hdn_Deldate.Value = ((string[])Session["arrAccDate"])[3];
                    hdn_Buyer.Value = ((string[])Session["arrAccDate"])[4];
                    AccFab = "Acc";

                }
            }
            else
                if (Session["AccOrFab"].ToString() == "Fab")
                {
                    if (Session["arrFabDate"] != null)
                    {
                        hdn_po_no.Value = ((string[])Session["arrFabDate"])[0];
                        hdn_item.Value = ((string[])Session["arrFabDate"])[1];
                        hdn_styleNo.Value = ((string[])Session["arrFabDate"])[2];
                        hdn_Deldate.Value = ((string[])Session["arrFabDate"])[3];
                        hdn_Buyer.Value = ((string[])Session["arrFabDate"])[4];
                        AccFab = "Fab";
                    }
                }
        }

    }
    protected void Revise_Click(object sender, EventArgs e)
    {
        string start_date="01/01/1900";
        string end_date="01/01/1900";
        int a = 0;

        if(DP_StartDate.SelectedDate!=null)
        {
            start_date = DP_StartDate.SelectedDate.Value.ToString();
        }

         if(DP_EndDate.SelectedDate!=null)
        {
            end_date = DP_EndDate.SelectedDate.Value.ToString();
        }


        if (AccFab == "Acc")
        {
           a= PURCHASE.UpdateStartDateEndDateAcc(hdn_po_no.Value, hdn_Buyer.Value, hdn_Deldate.Value, hdn_styleNo.Value, hdn_item.Value, start_date,end_date);
           if (a > 0)
           {
               ClientScript.RegisterStartupScript(Page.GetType(), "mykey", "CloseAndRebind();", true);
           }

        }
        else if (AccFab == "Fab")
        {
           a= PURCHASE.UpdateStartDateEndDateFab(hdn_po_no.Value, hdn_Buyer.Value, hdn_Deldate.Value, hdn_styleNo.Value, hdn_item.Value, start_date, end_date);
           if (a > 0)
           {
               ClientScript.RegisterStartupScript(Page.GetType(), "mykey", "CloseAndRebindFab();", true);
           }
        }
    }
}
