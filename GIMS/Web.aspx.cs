using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Default4 : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            // MainIFrame.Attributes.Add("src", Session["HidePath"].ToString() + "&Vtpath=1");
            if (Session["HidePath"] != null)
         
                SetHTMl(Session["HidePath"].ToString() + "&Vtpath=1");            
        }
    }

    public void SetHTMl(string URL)
    {
        WebRequest req = HttpWebRequest.Create(URL);
        req.Method = "GET";
        WebClient client = new WebClient();
        string htmlCode = client.DownloadString(URL);
        //int slen = htmlCode.IndexOf("form1");
        //int llen = htmlCode.IndexOf("</form>");
        //htmlCode = htmlCode.Substring(slen + 6, llen - slen - 7);
        Session["OutMail"] = htmlCode;

        Ltrhtm.Text = htmlCode;
    }





}
