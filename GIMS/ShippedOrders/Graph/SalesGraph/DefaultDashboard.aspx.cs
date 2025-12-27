using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ShippedOrders_Graph_SalesGraph_DefaultDashboard : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string Domain = Request.Url.Authority;

        lblPage.Text = screenscrape("http://" + Domain + "/ShippedOrders/Graph/SalesGraph/_GraphPage.html");

        string From1 = DateTime.Now.ToString("dd-MMM-yyyy");
        string To1 = DateTime.Now.AddDays(60).ToString("dd-MMM-yyyy");
        string ApiPort = ConfigurationManager.AppSettings["ApiPort"].ToString() ;
        string LoginName = Session["LoginName"].ToString();

        string Report ="0";

        if (Request.QueryString["Report"] != null)
            Report = Request.QueryString["Report"].ToString();

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "ShowGraph(\"" + ApiPort + "\",1,\"" + From1 + "\",\"" + To1 + "\",\"" + LoginName + "\"," + Report + ");", true);
             
    }

    private string screenscrape(string url)
    {
        WebRequest objRequest = System.Net.HttpWebRequest.Create(url);
        StreamReader sr = new StreamReader(objRequest.GetResponse().GetResponseStream());
        string result = sr.ReadToEnd();
        sr.Close();
        return result;
    }
}