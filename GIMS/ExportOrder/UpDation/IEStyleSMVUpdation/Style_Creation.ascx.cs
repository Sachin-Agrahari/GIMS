using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using System.IO;
using System.Drawing;


public partial class Style_Creation : System.Web.UI.UserControl
{
    public static Byte[] imgByte = null;
    public static Byte[] imgByte2 = null;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindBuyer();
            BindStyleCategory();
          //  BindSamplMerchant("0");
         //   BindProdMerchant("0");

            RTStyleAlias.Text = RCStyle.SelectedItem.Text;
            RCGroupName.SelectedValue = RCStyle.SelectedValue;

            //BindGroupName();
            ViewState["styleid"] = RCStyle.SelectedValue;
            imgByte = null;
            imgByte2 = null;
            ClearFolder();
        }
    }
    #region BindBuyer
    public void BindBuyer()
    {
        DataTable dt = new DataTable();
        try
        {
            string str = " Select * from (Select '0' as 'id','- Select -' as 'Buyer') a UNION ALL SELECT ID, CASE WHEN Style_Group='Y' THEN PTY_MT.NAME+' (Y)' ELSE PTY_MT.NAME END as Buyer FROM pty_mt where [type]='Buyer' ";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            dt.DefaultView.Sort = "Buyer asc";

            RCBuyer.DataSource = dt;
            RCBuyer.DataValueField = "id";
            RCBuyer.DataTextField = "Buyer";
            RCBuyer.DataBind();

        }
        catch
        {
        }



    }
    #endregion
    protected void RCBuyer_SelectedIndexChanged(object o, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
    {
        BindStyle(RCBuyer.SelectedValue);
    }
    public void RCStyle_SelectedIndexChanged(object o, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
    {
        if (RCStyle.Text.Length > 18)
        {
            RCStyle.Text = "";
            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Style Number length cant be more than 18 character');", true);
            return;
        }
        try
        {
            if (RCStyle.SelectedValue != "0" && RCStyle.SelectedValue != "")
            {
                string StyleId = RCStyle.FindItemByText(RCStyle.Text).Value;
                string str = "Select * from style where id=" + StyleId + " ";
                DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
                //RTStyleDesc.Text = dt.Rows[0]["StyleDesc"].ToString();
                RTStyleAlias.Text = ((dt.Rows[0]["StyleAlias"].ToString() == "") ? RCStyle.Text : dt.Rows[0]["StyleAlias"].ToString());
                RTDays.Text = dt.Rows[0]["NoOfDays"].ToString();
              //  RCSMerchant.SelectedValue = dt.Rows[0]["Merchant"].ToString();
               // RcPmerchant.SelectedValue = dt.Rows[0]["ProdMerchant"].ToString();
                RCGroupName.SelectedValue = StyleId;
                RTStyledesign.Text = dt.Rows[0]["STDESIGN"].ToString();
                RcStyleCategory.SelectedValue = dt.Rows[0]["Style_desc"].ToString();
                ViewState["styleid"] = StyleId;

                str = " Select top 1 DESCRIPTION,MERCHANDISER,prodMerchandiser from Export_Order_Detail EOD ";
                str += " Left join EXPORT_ORDER EO on EO.KEY_NUMBER = EOD.KEY_NUMBER where EOD.STYLE = '" + StyleId + "' and EO.Job_Buyer ='B' ";
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
                if (dt.Rows.Count > 0)
                {
                    RTStyleDesc.Text = dt.Rows[0]["DESCRIPTION"].ToString();
                    BindProdMerchant(dt.Rows[0]["prodMerchandiser"].ToString().Trim());
                    BindSamplMerchant(dt.Rows[0]["MERCHANDISER"].ToString().Trim());
                }


                this.Page.GetType().InvokeMember("CallCommonMethod", System.Reflection.BindingFlags.InvokeMethod, null, this.Page, new object[] { StyleId });
                ShowSketchImage(int.Parse(StyleId));
            }
        }
        catch
        {
            if (RCStyle.SelectedValue != "0" && RCStyle.SelectedValue != "")
            {
                string str = "Select * from style where styleno='" + RCStyle.Text + "' ";
                DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
               // RTStyleDesc.Text = dt.Rows[0]["StyleDesc"].ToString();
                RTStyleAlias.Text = ((dt.Rows[0]["StyleAlias"].ToString() == "") ? RCStyle.Text : dt.Rows[0]["StyleAlias"].ToString());
                RTDays.Text = dt.Rows[0]["NoOfDays"].ToString();
              //  RCSMerchant.SelectedValue = dt.Rows[0]["Merchant"].ToString();
              //  RcPmerchant.SelectedValue = dt.Rows[0]["ProdMerchant"].ToString();
                RCGroupName.Text = RCStyle.Text;
                RTStyledesign.Text = dt.Rows[0]["STDESIGN"].ToString();
                RcStyleCategory.SelectedValue = dt.Rows[0]["Style_desc"].ToString();

                str = " Select top 1 DESCRIPTION,MERCHANDISER,prodMerchandiser from Export_Order_Detail EOD ";
                str += " Left join EXPORT_ORDER EO on EO.KEY_NUMBER = EOD.KEY_NUMBER where EOD.STYLE = '" + dt.Rows[0]["id"].ToString() +"' and EO.Job_Buyer ='B' ";
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
                if (dt.Rows.Count > 0)
                {
                    RTStyleDesc.Text = dt.Rows[0]["DESCRIPTION"].ToString();
                    BindProdMerchant(dt.Rows[0]["prodMerchandiser"].ToString().Trim());
                    BindSamplMerchant(dt.Rows[0]["MERCHANDISER"].ToString().Trim());
                }

                string id = dt.Rows[0]["id"].ToString();
                this.Page.GetType().InvokeMember("CallCommonMethod", System.Reflection.BindingFlags.InvokeMethod, null, this.Page, new object[] { id });
                ViewState["styleid"] = id;
                ShowSketchImage(int.Parse(id));
            }
        }
    }
    public void BindStyleCategory()
    {
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select * from ( Select '0' as id,'- Select -' as 'description'  UNION   Select id,[description] from styledesc where [description] is not null ) p order by [description] asc").Tables[0];
        RcStyleCategory.SelectedValue = null;
        RcStyleCategory.DataSource = dt;
        RcStyleCategory.DataValueField = "id";
        RcStyleCategory.DataTextField = "description";
        RcStyleCategory.DataBind();

    }
    public void BindSamplMerchant(string Val)
    {
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select * from ( Select '0' as id,'- Select -' as [User]  UNION   Select id,[User] from User_Right where Mflag='P' OR  Mflag='S' ) p order by [User] asc").Tables[0];
        RCSMerchant.SelectedValue = null;
        RCSMerchant.DataSource = dt;
        RCSMerchant.DataValueField = "id";
        RCSMerchant.DataTextField = "User";
        RCSMerchant.DataBind();
        RCSMerchant.SelectedValue = Val; 
    }
    public void BindProdMerchant(string Val)
    {
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select * from ( Select '0' as id,'- Select -' as [User]  UNION   Select id,[User] from User_Right where Mflag='P' OR  Mflag='S' ) p order by [User] asc").Tables[0];
        //RcPmerchant.SelectedValue = null;
        RcPmerchant.DataSource = dt;
        RcPmerchant.DataValueField = "id";
        RcPmerchant.DataTextField = "User";
        RcPmerchant.DataBind();
        RcPmerchant.SelectedValue = Val;
    }
    public void BindGroupName()
    {
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select * from ( Select '0' as id,'- Select -' as GarmentType  UNION   Select id,GarmentType from GarmentType where GarmentType is not null ) p order by GarmentType asc").Tables[0];
        RCGroupName.DataSource = dt;
        RCGroupName.DataValueField = "id";
        RCGroupName.DataTextField = "GarmentType";
        RCGroupName.DataBind();
        RCGroupName.SelectedValue = "40422";
    }
    protected void BtnOk1_Click(object sender, EventArgs e)
    {
        FileUpload FileUpload1 = FileUploadControl;

        //*************************************************

        if (FileUpload1.HasFile && FileUpload1.PostedFile != null)
        {
            //To create a PostedFile
            HttpPostedFile File = FileUpload1.PostedFile;
            //Create byte Array with file len
            imgByte = new Byte[File.ContentLength];
            //force the control to load data in array
            File.InputStream.Read(imgByte, 0, File.ContentLength);
        }

        //***********************************

        string virtualFolder = "~//TempStyleImage//";
        string physicalFolder = Server.MapPath(virtualFolder);
        FileUpload1.SaveAs(physicalFolder + FileUpload1.FileName);
        ImgProd.Visible = true;
        ImgProd.ImageUrl = virtualFolder + FileUpload1.FileName;

         
     

    }
    protected void BtnImg2_Click(object sender, EventArgs e)
    {

        FileUpload FileUpload2 = FileUploadControl2;
        //***************************************************
        if (FileUpload2.HasFile && FileUpload2.PostedFile != null)
        {
            //To create a PostedFile
            HttpPostedFile File = FileUpload2.PostedFile;
            //Create byte Array with file len
            imgByte2 = new Byte[File.ContentLength];
            //force the control to load data in array
            File.InputStream.Read(imgByte2, 0, File.ContentLength);
        }

        ///**************************************************

        string virtualFolder = "~//TempStyleImage//";
        string physicalFolder = Server.MapPath(virtualFolder);
        FileUpload2.SaveAs(physicalFolder + FileUpload2.FileName);
        ImgSamp.Visible = true;
        ImgSamp.ImageUrl = virtualFolder + FileUpload2.FileName;

    }
    protected void BtnSave_Click(object sender, EventArgs e)
    {
        SaveData();
    }
    public void SaveData()
    {
        try
        {

            int ret = 0;
            SqlParameter[] paramsToStore = new SqlParameter[13];
            paramsToStore[0] = new SqlParameter("@BuyerId", SqlDbType.Int);
            paramsToStore[0].Size = 2000;
            paramsToStore[0].Value = RCBuyer.SelectedValue;

            paramsToStore[1] = new SqlParameter("@StyleNo", SqlDbType.Int);
            paramsToStore[1].Size = 2000;
            paramsToStore[1].Value = int.Parse(ViewState["styleid"].ToString());

            paramsToStore[2] = new SqlParameter("@StyleDesc", SqlDbType.NVarChar);
            paramsToStore[2].Size = 2000;
            paramsToStore[2].Value = RTStyleDesc.Text;

            paramsToStore[3] = new SqlParameter("@StyleDesign", SqlDbType.NVarChar);
            paramsToStore[3].Size = 2000;
            paramsToStore[3].Value = RTStyledesign.Text;


            paramsToStore[4] = new SqlParameter("@StyleAlias", SqlDbType.NVarChar);
            paramsToStore[4].Size = 2000;
            paramsToStore[4].Value = RTStyleAlias.Text;



            paramsToStore[5] = new SqlParameter("@StyleCat", SqlDbType.NVarChar);
            paramsToStore[5].Size = 2000;
            paramsToStore[5].Value = RcStyleCategory.SelectedValue;


            paramsToStore[6] = new SqlParameter("@Days", SqlDbType.NVarChar);
            paramsToStore[6].Size = 2000;
            paramsToStore[6].Value = RTDays.Text;

            paramsToStore[7] = new SqlParameter("@GrpName", SqlDbType.NVarChar);
            paramsToStore[7].Size = 2000;
            paramsToStore[7].Value = RCGroupName.SelectedValue;

            paramsToStore[8] = new SqlParameter("@SampMName", SqlDbType.NVarChar);
            paramsToStore[8].Size = 2000;
            paramsToStore[8].Value = RCSMerchant.SelectedValue;

            paramsToStore[9] = new SqlParameter("@ProdMName", SqlDbType.NVarChar);
            paramsToStore[9].Size = 2000;
            paramsToStore[9].Value = RcPmerchant.SelectedValue;

            paramsToStore[10] = new SqlParameter("@Image1", SqlDbType.Binary);            
            paramsToStore[10].Value = imgByte2;

            paramsToStore[11] = new SqlParameter("@Image2", SqlDbType.Binary);            
            paramsToStore[11].Value = imgByte;
            paramsToStore[12] = new SqlParameter("@noOfDays", SqlDbType.Int);
            paramsToStore[12].Value = int.Parse(RTDays.Text);

            ret = Convert.ToInt16(SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "OL_SPInser_Style", paramsToStore).ToString());

            if (ret > 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Record saved successfully');", true);
                return;
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Some error Occur Please try later');", true);
                return;
            }

        }
        catch
        {

        }
    }
    public void ShowSketchImage(int StyleID)
    {
        try
        {
            string sql = "select id as TblId from style_specsheet where StyleId=" + StyleID + "";

       
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, sql).Tables[0];
            ImgSamp.ImageUrl = "../../../ImageGenerator/getBOMimg.aspx?id=" + dt.Rows[0]["TblId"].ToString() + "";
            ImgProd.ImageUrl = "../../../ImageGenerator/getBOMimg2.aspx?id=" + dt.Rows[0]["TblId"].ToString() + "";
        }
        catch { }
    }
    public bool IsReusable
    {
        get
        {
            return false;
        }
    }
    public void BindStyle(string BuyerID)
    {
        RCStyle.Text = "";
        RCStyle.Items.Clear();
        RCGroupName.Items.Clear();

        string str = "Select * from (Select '0' as 'id','- Select -' as 'STYLENO'	UNION ALL Select id,STYLENO from Style  WHERE Buyer=" + BuyerID + "    ) p Order bY STYLENO asc ";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        RCStyle.DataSource = dt;
        RCStyle.DataValueField = "id";
        RCStyle.DataTextField = "STYLENO";
        RCStyle.DataBind();
        RCStyle.SelectedIndex = 0;

        RCGroupName.DataSource = dt;
        RCGroupName.DataValueField = "id";
        RCGroupName.DataTextField = "STYLENO";
        RCGroupName.DataBind();
    }

    public void BindSelectedStyle(string Style_id)
    {
        try
        {
            string str = "Select * from style where id='" + Style_id + "' ";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
           
            RTStyleAlias.Text = dt.Rows[0]["StyleAlias"].ToString();
            RTDays.Text = dt.Rows[0]["NoOfDays"].ToString();
            
            RTStyledesign.Text = dt.Rows[0]["STDESIGN"].ToString();
            RCGroupName.SelectedValue = dt.Rows[0]["groupStyle"].ToString(); //RCStyle.Text;
            RcStyleCategory.SelectedValue = dt.Rows[0]["Style_desc"].ToString();
            string id = dt.Rows[0]["id"].ToString();

            str = " Select top 1 DESCRIPTION,MERCHANDISER,prodMerchandiser from Export_Order_Detail EOD ";
            str += " Left join EXPORT_ORDER EO on EO.KEY_NUMBER = EOD.KEY_NUMBER where EOD.STYLE = '" + Style_id + "' and EO.Job_Buyer ='B' ";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            if (dt.Rows.Count > 0)
            {
                RTStyleDesc.Text = dt.Rows[0]["DESCRIPTION"].ToString();
               // RCSMerchant.SelectedValue = dt.Rows[0]["MERCHANDISER"].ToString();
              //  RcPmerchant.SelectedValue = dt.Rows[0]["prodMerchandiser"].ToString();
                BindProdMerchant(dt.Rows[0]["prodMerchandiser"].ToString().Trim());
                BindSamplMerchant(dt.Rows[0]["MERCHANDISER"].ToString().Trim());
               // RCSMerchant.SelectedValue = dt.Rows[0]["MERCHANDISER"].ToString().Trim();
               // RcPmerchant.SelectedValue = dt.Rows[0]["prodMerchandiser"].ToString().Trim();

            }


            this.Page.GetType().InvokeMember("CallCommonMethod", System.Reflection.BindingFlags.InvokeMethod, null, this.Page, new object[] { id });
        }
        catch { }
    }

    public void ClearFolder()
    {
        string virtualFolder = "~//TempStyleImage//";
        string physicalFolder = Server.MapPath(virtualFolder);

        System.IO.DirectoryInfo di = new DirectoryInfo(physicalFolder);

        foreach (FileInfo file in di.GetFiles())
        {
            file.Delete();
        }
    }
}