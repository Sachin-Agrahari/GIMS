using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using EntityClass;
using DataAccess;
using System.Data;
using Microsoft.ApplicationBlocks.Data;
using System.Configuration;

public partial class ImageGenerator_getBOMimgBoth : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request.QueryString["id"] != null)
            {
               // DataTable dtImg = TimeNAction.GetImgForBOM(Request.QueryString["id"].ToString ());
                string str ="Select isnull(spec_sheet2,spec_sheet)  spec_sheet from style_specsheet where ID = " + Request.QueryString["id"].ToString () ;
                DataTable dtImg = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];                     
                if (dtImg.Rows.Count > 0)
                {
                    try { 
                    byte[] img = (byte[])dtImg.Rows[0]["spec_sheet"];
                    string s = System.Text.Encoding.ASCII.GetString(img);
                    Response.ContentType = "image/gif";
                  //  Response.ContentType = "application/pdf";
                 //   string str = "<table><tr><td>Deepak</td></tr></table>";
                    Response.BinaryWrite(img);
                        }
                    catch { }
                }
            }
        }
    }
}
