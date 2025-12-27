using AjaxControlToolkit;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;


public partial class UploadDocument_UploadDoc : System.Web.UI.UserControl
{

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            HShowValue.Value = Request.QueryString["Show"].ToString();
            HTblName.Value = Request.QueryString["TableName"].ToString();
            HPageCondition.Value = Request.QueryString["PageCondition"].ToString();

            if (Session.Count == 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Session Expire.Please Re-Login To View');", true);
                return;
            }

            if (int.Parse(HShowValue.Value) != 0)
            {
                BindPreLoadedDoc(int.Parse(HShowValue.Value));
            }

            HLoginId.Value = Session["UID"].ToString();
            HCompcode.Value = Session["CookieConnection"].ToString();

            DataTable dt = new DataTable();
            dt.Rows.Add();

            dt.Columns.Add("Browse");
            dt.Columns.Add("FileName");
            dt.Rows[0]["Browse"] = 1;
            dt.Rows[0]["FileName"] = "";
            ViewState["OldDt"] = dt;
            DtListUpload.DataSource = dt;
            DtListUpload.DataBind();
        }
    }
    protected void BtnAddMore_Click(object sender, EventArgs e)
    {
        if (FileUpload2.Visible == true)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Alert", "alert('Only more than two upload allowed.');", true);
            return;
        }

        FileUpload2.Visible = true;
        //GetAllFiles();
        //DataTable dt = (DataTable)ViewState["OldDt"];

        //int maxrow = dt.Rows.Count;
        //if (maxrow > 1)
        //{
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Alert", "alert('Only more than two upload allowed.');", true);
        //    return;
        //}
        //dt.Rows.Add();
        //dt.Rows[maxrow]["Browse"] = maxrow + 1;
        //dt.AcceptChanges();

        //ViewState["OldDt"] = dt;

        //DtListUpload.DataSource = dt;
        //DtListUpload.DataBind();


    }
    public void GetAllFiles()
    {
        DataTable dt = (DataTable)ViewState["OldDt"];

        for (int i = 0; i < DtListUpload.Items.Count; i++)
        {
            FileUpload FileUpload1 = (FileUpload)DtListUpload.Items[i].FindControl("FileUpload1");
            Label LblFileName = (Label)DtListUpload.Items[i].FindControl("LblFileName");
            dt.Rows[i]["Browse"] = i + 1;
            dt.Rows[i]["FileName"] = (FileUpload1.PostedFile.FileName == "" ? LblFileName.Text : FileUpload1.PostedFile.FileName);


        }

        dt.AcceptChanges();
        DtListUpload.DataSource = dt;
        DtListUpload.DataBind();

        ViewState["OldDt"] = dt;
    }
    protected void BtnSave_Click(object sender, EventArgs e)
    {
        string UniqueID = string.Empty;
        int ret = 0;

        //if (ValidateRecord() == false)
        //{
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Alert", "alert('Nothing to save please select file to upload.');", true);
        //    return;
        //}
       
            if (FileUpload1.FileName == "" && FileUpload2.FileName == "")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Alert", "alert('Nothing to save please select file to upload.');", true);
                return;
            }



        if (int.Parse(HShowValue.Value) == 0)
        {
            SqlParameter[] param = new SqlParameter[3];
            param[0] = new SqlParameter("@Type", SqlDbType.VarChar);
            param[0].Value = "GRN";

            param[1] = new SqlParameter("@TblName", SqlDbType.VarChar);
            param[1].Value = HTblName.Value;

            param[2] = new SqlParameter("@PageCondition", SqlDbType.VarChar);
            param[2].Value = HPageCondition.Value;


            UniqueID = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "SP_OLinsertDocumentMain", param).ToString();
        }
        else
        {
            UniqueID = HShowValue.Value;
        }

        string DocPath = string.Empty;
        #region Old MultipLe record Save
        //for (int i = 0; i < DtListUpload.Items.Count; i++)
        //{
        //    Label LblFileName = (Label)DtListUpload.Items[i].FindControl("LblFileName");
        //    FileUpload FileUpload1 = (FileUpload)DtListUpload.Items[i].FindControl("FileUpload1");

        //    if (LblFileName.Text != "" || FileUpload1.FileName != "")
        //    {

        //        string NewFileName = string.Empty;


        //        NewFileName = "S" + "Name1" + "_" + "Name" + i+1;

        //        string virtualFolder = "~//OnLinePDF//";
        //        string physicalFolder = Server.MapPath(virtualFolder);

        //       // string extension = Path.GetExtension(FileUpload1.PostedFile.FileName);
        //        string extension = Path.GetExtension(LblFileName.Text);

        //        string Filestring = string.Empty;
        //        if (File.Exists(physicalFolder + NewFileName + extension))
        //        {
        //            File.Delete(physicalFolder + NewFileName + extension);
        //        }

        //        if (extension != "")
        //        {
        //            FileUpload1.SaveAs(physicalFolder + NewFileName + extension);
        //            DocPath = virtualFolder + NewFileName + extension;
        //            Filestring = string.Empty;
        //            Filestring = NewFileName + extension;
        //        }
        //        else
        //        {
        //            Filestring = "";
        //        }



        //        SqlParameter[] paramDetail = new SqlParameter[4];

        //        paramDetail[0] = new SqlParameter("@HeadId", SqlDbType.Int);
        //        paramDetail[0].Value = int.Parse(UniqueID);

        //        paramDetail[1] = new SqlParameter("@DocName", SqlDbType.VarChar);
        //        paramDetail[1].Value = (LblFileName.Text == "" ? FileUpload1.FileName : LblFileName.Text);

        //        paramDetail[2] = new SqlParameter("@DocPath", SqlDbType.VarChar);
        //        paramDetail[2].Value = DocPath;

        //        paramDetail[3] = new SqlParameter("@UserID", SqlDbType.VarChar);
        //        paramDetail[3].Value = HLoginId.Value;

        //        ret += int.Parse(SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "SP_OLinsertDocumentDetail", paramDetail).ToString());
        //    }

        //}

        #endregion


        int NoFiles = 0;
        if (FileUpload1.Visible == true)
            NoFiles += 1;
        if (FileUpload2.Visible == true)
            NoFiles += 1;

        for (int i = 1; i <= 2; i++)
        {


            string NewFileName = string.Empty;


            NewFileName = "GRN" + "FAB" + "_" + i;

            string virtualFolder = "~//Attachment//";
            string physicalFolder = Server.MapPath(virtualFolder);

            string extension = string.Empty;

            if (i == 1)
                extension = Path.GetExtension(FileUpload1.PostedFile.FileName);
            else if (i == 2)
                extension = Path.GetExtension(FileUpload2.PostedFile.FileName);

            string Filestring = string.Empty;
            string TblUniqueId = "";
            if (File.Exists(physicalFolder + NewFileName + extension))
            {
                File.Delete(physicalFolder + NewFileName + extension);
            }

            if (extension != "")
            {
                if (i == 1)
                {
                    FileUpload1.SaveAs(physicalFolder + NewFileName + extension);
                    TblUniqueId = HDetUniqueID1.Value;
                }
                else if (i == 2)
                {
                    FileUpload2.SaveAs(physicalFolder + NewFileName + extension);
                    TblUniqueId = HDetUniqueID2.Value;
                }
                DocPath = virtualFolder + NewFileName + extension;
                Filestring = string.Empty;
                Filestring = NewFileName + extension;
            }
            else
            {
                Filestring = "";
            }



            SqlParameter[] paramDetail = new SqlParameter[5];

            paramDetail[0] = new SqlParameter("@HeadId", SqlDbType.Int);
            paramDetail[0].Value = int.Parse(UniqueID);

            paramDetail[1] = new SqlParameter("@DocName", SqlDbType.VarChar);
            paramDetail[1].Value = Filestring;

            paramDetail[2] = new SqlParameter("@DocPath", SqlDbType.VarChar);
            paramDetail[2].Value = DocPath;

            paramDetail[3] = new SqlParameter("@UserID", SqlDbType.VarChar);
            paramDetail[3].Value = HLoginId.Value;

            paramDetail[4] = new SqlParameter("@TblUniqId", SqlDbType.VarChar);
            paramDetail[4].Value = TblUniqueId;

            ret += int.Parse(SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "SP_OLinsertDocumentDetail", paramDetail).ToString());
        }



        if (ret > 0)
        {
            BindPreLoadedDoc(int.Parse(UniqueID));
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Alert", "alert('Record Saved Successfully.');", true);
            return;
        }
    }
    public Boolean ValidateRecord()
    {

        Boolean CheckFile = false;

        for (int i = 0; i < DtListUpload.Items.Count; i++)
        {
            Label LblFileName = (Label)DtListUpload.Items[i].FindControl("LblFileName");
            FileUpload FileUpload1 = (FileUpload)DtListUpload.Items[i].FindControl("FileUpload1");

            if (LblFileName.Text != "" || FileUpload1.PostedFile.FileName != "")
                CheckFile = true;
        }

        return CheckFile;

    }
    protected void DtListUpload_ItemCreated(object sender, DataListItemEventArgs e)
    {
        if (e.Item is DataListItem)
        {
            DataListItem Items = (DataListItem)e.Item;
            FileUpload FileUpload1 = (FileUpload)Items.FindControl("FileUpload1");
            FileUpload1.Attributes.Add("onchange", "return CheckFile(this,'" + Items.ItemIndex + "');");
        }

    }
    public void BindPreLoadedDoc(int RefID)
    {
        try
        {
            string str = string.Empty;

            str = "SP_OLBindDocument " + RefID + "";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            RptrDocument.DataSource = dt;
            RptrDocument.DataBind();
            if (dt.Rows.Count == 1)
            {
                HyperLinkFile1.NavigateUrl = dt.Rows[0]["DocumentPath"].ToString();
                HyperLinkFile1.Text = dt.Rows[0]["DocumentName"].ToString();
                HDetUniqueID1.Value = dt.Rows[0]["Id"].ToString();
            }
            if (dt.Rows.Count > 1)
            {
                HyperLinkFile1.NavigateUrl = dt.Rows[0]["DocumentPath"].ToString();
                HyperLinkFile1.Text = dt.Rows[0]["DocumentName"].ToString();

                HyperLinkFile2.NavigateUrl = dt.Rows[1]["DocumentPath"].ToString();
                HyperLinkFile2.Text = dt.Rows[1]["DocumentName"].ToString();
                HDetUniqueID1.Value = dt.Rows[0]["Id"].ToString();
                HDetUniqueID2.Value = dt.Rows[1]["Id"].ToString();

                FileUpload2.CssClass = "Show";
            }


        }
        catch { }
    }
}