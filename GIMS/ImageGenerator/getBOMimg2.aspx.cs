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
using System.Configuration;
using Microsoft.ApplicationBlocks.Data;

public partial class ImageGenerator_getBOMimg2 : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request.QueryString["Key_number"] != null && Request.QueryString["Style"] != null && Request.QueryString["Default"] != null)
            {

                string str = " Select top 1  * from style_specsheet_Color where Key_number ='" + Request.QueryString["Key_number"].ToString() + "'  and StyleID ='" + Request.QueryString["Style"].ToString() + "'   ";
                if (Request.QueryString["Colour"] != null)
                    str += "   and ColourId ='" + Request.QueryString["Colour"].ToString() + "' ";
                if (Request.QueryString["Print"] != null)
                    str += "   and PrintId ='" + Request.QueryString["Print"].ToString() + "' ";
                DataTable dtImg_Colour = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
                if (dtImg_Colour.Rows.Count > 0)
                {
                    if (dtImg_Colour.Rows[0]["spec_Image"].ToString().Trim() != "")
                    {
                        byte[] img = (byte[])dtImg_Colour.Rows[0]["spec_Image"];
                        string s = System.Text.Encoding.ASCII.GetString(img);
                        Response.ContentType = "image/gif";
                        Response.BinaryWrite(img);
                    }
                    else
                    {
                        Response.Redirect(@"~\images\NoImageAvailable.jpg");
                    }
                }
                else
                {

                    DataTable dtImg = TimeNAction.GetImgForByStyle(Request.QueryString["Style"].ToString());
                    if (dtImg.Rows.Count > 0)
                    {
                        if (dtImg.Rows[0]["spec_sheet2"].ToString().Trim() != "")
                        {
                            byte[] img = (byte[])dtImg.Rows[0]["spec_sheet2"];
                            string s = System.Text.Encoding.ASCII.GetString(img);
                            Response.ContentType = "image/gif";
                            Response.BinaryWrite(img);
                        }
                        else
                        {
                            Response.Redirect(@"~\images\NoImageAvailable.jpg");
                        }
                    }
                    else
                        Response.Redirect(@"~\images\NoImageAvailable.jpg");
                }


            }
            else if (Request.QueryString["Key_number"] != null && Request.QueryString["Style"] != null && Request.QueryString["Print"] != null && Request.QueryString["Colour"] != null)
            {

                string str = " Select   * from style_specsheet_Color where Key_number ='" + Request.QueryString["Key_number"].ToString() + "'  and StyleID ='" + Request.QueryString["Style"].ToString() + "'   and ColourId ='" + Request.QueryString["Colour"].ToString() + "'  and PrintId ='" + Request.QueryString["Print"].ToString() + "' ";
                DataTable dtImg_Colour = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
                if (dtImg_Colour.Rows.Count > 0)
                {
                    if (dtImg_Colour.Rows[0]["spec_Image"].ToString().Trim() != "")
                    {
                        byte[] img = (byte[])dtImg_Colour.Rows[0]["spec_Image"];
                        string s = System.Text.Encoding.ASCII.GetString(img);
                        Response.ContentType = "image/gif";
                        Response.BinaryWrite(img);
                    }
                    else
                    {
                        Response.Redirect(@"~\images\NoImageAvailable.jpg");
                    }
                }
                else
                {
                    Response.Redirect(@"~\images\NoImageAvailable.jpg");
                }

            }
            else if (Request.QueryString["StyleID"] != null)
            {
                DataTable dtImg = TimeNAction.GetImgForByStyle(Request.QueryString["StyleID"].ToString());
                if (dtImg.Rows.Count > 0)
                {
                    if (dtImg.Rows[0]["spec_sheet2"].ToString().Trim() != "")
                    {
                        byte[] img = (byte[])dtImg.Rows[0]["spec_sheet2"];
                        string s = System.Text.Encoding.ASCII.GetString(img);
                        Response.ContentType = "image/gif";
                        Response.BinaryWrite(img);
                    }
                    else
                    {
                        Response.Redirect(@"~\images\NoImageAvailable.jpg");
                    }
                }
            }
            else if (Request.QueryString["id"] != null)
            {
                DataTable dtImg = TimeNAction.GetImgForBOM2(Request.QueryString["id"].ToString());
                if (dtImg.Rows.Count > 0)
                {
                    if (dtImg.Rows[0]["spec_sheet2"].ToString().Trim() != "")
                    {
                        byte[] img = (byte[])dtImg.Rows[0]["spec_sheet2"];
                        string s = System.Text.Encoding.ASCII.GetString(img);
                        Response.ContentType = "image/gif";
                        Response.BinaryWrite(img);
                    }
                }
            }
            else if (Request.QueryString["ApprovalId"] != null)
            {
                string str = " select msg from VGEMS_LOG..Budgeting_Approval where id =" + Request.QueryString["ApprovalId"].ToString();
                DataTable dtImg = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
                if (dtImg.Rows.Count > 0)
                {
                    if (dtImg.Rows[0]["msg"].ToString().Trim() != "")
                    {
                        byte[] img = (byte[])dtImg.Rows[0]["msg"];
                        string s = System.Text.Encoding.ASCII.GetString(img);
                        Response.ContentType = "application/outlook";
                        Response.AddHeader("Content-Disposition", "attachment; filename=myfile.msg");
                        Response.BinaryWrite(img);
                    }
                }
            }
        }
    }
}
