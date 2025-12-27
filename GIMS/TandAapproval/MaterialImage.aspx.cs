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
using System.IO;
using System.Data.SqlClient;
using System.Drawing;


public partial class TandAapproval_MaterialImage : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            var ImgID = Request.QueryString["ImgID"].ToString();
            Image1.ImageUrl = "ImageHander.ashx?ImgID=" + ImgID + "";                    
        }
    }
    protected void Image1_Load(object sender, EventArgs e)
    {

    }
}
