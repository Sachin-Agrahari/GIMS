using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Transactions;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;


public partial class ExportOrder_UpDation_Rate_Master_Default : System.Web.UI.Page
{
    #region Load Event
    protected void Page_Load(object sender, EventArgs e)
    {
        string Mattype = "F";

        string UserProfile = Session["UserProfile"].ToString().ToUpper();
        string PrmisesID = Session["PrmisesID"].ToString();

        string CompCode = Session["CookieConnection"].ToString();
        if (Request.QueryString["Mattype"] != null)
            Mattype = Request.QueryString["Mattype"].ToString();

        string Username = Session["LoginName"].ToString();
        string Compname = HttpContext.Current.Request.UserHostAddress;

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallMethod('" + CompCode +
            "','" + Mattype + "','" + PrmisesID + "','" + Username + "','" + Compname + "');", true);
    }
    #endregion
    #region Bind All Drop Down
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCom[] BindDropDownCommon(int BindType, string Compcode, string Mattype, int ItemId, int QualityId)
    {

        DataTable dt = new DataTable();
        List<CCom> details = new List<CCom>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            if (BindType == 0)
            {
                if (Mattype == "F")
                    str = "Select ID DataID,Fabric DataValue from Fabric Order by 2 ";
                else
                    str = "Select ID DataID,Accessory DataValue from Accessory Order by 2 ";
            }
            else if (BindType == 1)
            {
                if (Mattype == "F")
                    str = "Select ID DataID,[Print] DataValue from [Print] where isnull(Active,0)=1  Order by 2 ";
                else
                    str = "Select ID DataID,[Type]  DataValue from [Type] where isnull(Accessory,0)=" + ItemId + " Order by 2 ";
            }

            else if (BindType == 2)
            {
                str = "Select ID DataID,name  DataValue from Colour where isnull(Active,0)=1  Order by 2 ";
            }
            else if (BindType == 3)
            {
                if (Mattype == "F")
                    str = "Select ID DataID,Quality  DataValue from Quality  where isnull(Fabric,0)=" + ItemId + " Order by 2 ";
                else
                    str = "Select ID DataID,Sizes  DataValue from SIZE1  where isnull(Accessory,0)=" + ItemId + " Order by 2 ";
            }

            else if (BindType == 4)
            {
                if (Mattype == "F")
                {
                    str = "select Width DataID,Width DataValue from fabricWidth where isnull(Fabric,0)=" + ItemId + " ";
                    str += " and isnull(Quality,0)=" + QualityId + " Order by 2 ";
                }
                else
                    str = "Select ID DataID,Sizes  DataValue from SIZE1  where isnull(Accessory,0)=" + ItemId + " Order by 2 ";
            }
            else if (BindType == 5)
            {
                if (Mattype == "F")
                    str = "select Process_Type DataID,Process_Type DataValue from Process where isnull(Active,0)=1 Order by 2 ";
                else
                    str = "select Process_Type DataID,Process_Type DataValue from Process where isnull(Active,0)=1 Order by 2 ";
            }
            else if (BindType == 6)
            {
                if (Mattype == "F")
                    str = "select id DataID,UNITS  DataValue from UNIT  where Mattype='B' Order by 2";
                else
                    str = "select id DataID,UNITS  DataValue from UNIT  where Mattype in('A','B') Order by 2";
            }

            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCom _ccom = new CCom();
                    _ccom.DataID = dtrow["DataID"].ToString();
                    _ccom.DataValue = dtrow["DataValue"].ToString();
                    details.Add(_ccom);
                }
            }
        }
        return details.ToArray();
    }
    public class CCom
    {
        public string DataID { get; set; }
        public string DataValue { get; set; }
    }
    #endregion
    #region Bind Grid
    [WebMethod]
    public static List<Dictionary<string, object>> BindGrid(int FabAcc, int PrintType
        , int Colour, int QualitySize, int Width, string Process, string Compcode, string Mattype, int PurchaseType
        )
    {

        DataTable dt = null;
        string str = "";
        if (Mattype == "F")
        {
            str = "Select M.Id RecordId,F.Fabric,isnull(P.[Print],'') [Print],isnull(C.Name,'') Colour,isnull(Q.Quality,'') Quality";
            str += ",isnull(M.Width,0) Width,M.Process,";
            str += "M.Processwf,isnull(U.Units,'') UOM,case When M.Import=2 then 'Local' else 'Import' end Import,";
            str += "M.Rate,isnull(convert(varchar(15),M.FromDate,106),'') FromDate";
            str += ",isnull(convert(varchar(15),M.Todate,106),'') Todate,M.Import ImportId,";
            str += "ISNULL(M.RateVar,0) RateVar,isnull(PMT.name,'') Vendor ,M.Compcode";
            str += ",M.Fabric FabricId,M.[Print] PrintId,M.[Colour] ColourId,M.Quality QualityId,M.UOM UOMId,M.Vendor VendorId";

            str += "    from Fabrate	M";
            str += "    Left Join	Fabric		F	On		M.Fabric	=F.Id";
            str += "    Left Join	[Print]		P	On		M.[Print]	=P.Id";
            str += "    Left Join	[Colour]	C	On		M.[Colour]	=C.Id";
            str += "    Left Join	Quality		Q	On		M.Quality	=Q.Id";
            str += "    Left Join	Unit		U	On		M.UOM		=U.Id";
            str += "    Left Join	Pty_Mt		PMT	On		M.Vendor	=PMT.Id";
            str += "    Where M.FromDate>='01-Apr-2018' and M.Todate is null and Compcode='" + Compcode + "' and M.Import=" + PurchaseType + "";

            if (FabAcc != 0)
                str += "    and M.Fabric='" + FabAcc + "'";

            if (PrintType != 0)
                str += "    and M.[Print]='" + PrintType + "'";

            if (Colour != 0)
                str += "    and M.[Colour]='" + Colour + "'";

            if (QualitySize != 0)
                str += "    and M.[Quality]='" + QualitySize + "'";

            if (Width != 0)
                str += "    and M.[Width]='" + Width + "'";

            if (Process != "" && Process != "0")
                str += "    and M.[Process]='" + Process + "'";

            str += "    order by 2,3,4";
        }
        else
        {
            str = "  Select M.Id RecordId,F.ACCESSORY Fabric,isnull(P.[Type],'') [Print],isnull(C.Name,'') Colour ";
            str += "   ,isnull(Q.SIZEs,'') Quality,0 Width,M.Process,";
            str += "  '' Processwf,isnull(U.Units,'') UOM,case When M.Import=2 then 'Local' else 'Import' end Import,";
            str += "  M.Rate,isnull(convert(varchar(15),M.FromDate,106),'') FromDate";
            str += "  ,isnull(convert(varchar(15),M.Todate,106),'') Todate,M.Import ImportId,";
            str += "  ISNULL(M.RateVar,0) RateVar,isnull(PMT.name,'') Vendor ,M.Compcode";
            str += "  ,M.Accessory FabricId,M.[Type] PrintId,M.[Colour] ColourId,M.Size QualityId ";
            str += " ,M.UOM UOMId,M.Vendor VendorId"; str += "  from Arate	M";
            str += "  Left Join	ACCESSORY	F	On		M.Accessory	=F.Id";
            str += "  Left Join	[Type]		P	On		M.[Type]	=P.Id";
            str += "  Left Join	[Colour]	C	On		M.[Colour]	=C.Id";
            str += "  Left Join	Size1		Q	On		M.Size	=Q.Id";
            str += "  Left Join	Unit		U	On		M.UOM		=U.Id";
            str += "  Left Join	Pty_Mt		PMT	On		M.Vendor	=PMT.Id";
            str += "  Where M.FromDate>='01-Apr-2018' and M.Todate is null and Compcode='" + Compcode + "' and M.Import=" + PurchaseType + "";

            if (FabAcc != 0)
                str += "    and M.Accessory='" + FabAcc + "'";

            if (PrintType != 0)
                str += "    and M.[Type]='" + PrintType + "'";

            if (Colour != 0)
                str += "    and M.[Colour]='" + Colour + "'";

            if (QualitySize != 0)
                str += "    and M.[Size]='" + QualitySize + "'";

            if (Process != "" && Process != "0")
                str += "    and M.[Process]='" + Process + "'";

            str += "    order by 2,3,4";

        }

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;
        foreach (DataRow dr in dt.Rows)
        {
            row = new Dictionary<string, object>();
            foreach (DataColumn col in dt.Columns)
            {
                row.Add(col.ColumnName, dr[col]);
            }
            rows.Add(row);
        }
        return rows;
    }
    #endregion
    #region  Save Record
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static int SaveRecord(int Mode, string FabricType, string FromDate
        , int FabAcc, int PrintType, int Colour, int QualitySize
        , int Width, string Process, float Rate, int UOM, int PurchaseType, string Compcode, string Mattype
        , string PremisesID, int RecordId, string Username, string Compname

        )
    {
        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
        SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());


        conn.Open();
        conn1.Open();
        //DataTable dt = new DataTable();
        int Ret = 0;
        string str = "";

        try
        {
            using (TransactionScope scope = new TransactionScope())
            {

                if (Mattype == "F")
                {
                    using (SqlTransaction trans = conn.BeginTransaction(System.Data.IsolationLevel.ReadUncommitted))
                    {
                        try
                        {
                            if (Mode == 0)
                            {

                                str = "insert into Fabrate";
                                str += " (	Fabric,[Print],Colour,Quality,Rate,import,process,vendor,CompCode,processwf,Width,UOM,";
                                str += " Fromdate,Todate,RateVAR,Rate_Type,UnitId,[COUNT],TUBE,GSM,SHORTNAME,Factory ";
                                str += ") ";
                                str += " values (" + FabAcc + "," + PrintType + "," + Colour + "," + QualitySize + "," + Rate + "";
                                str += "," + PurchaseType + ",'" + Process + "',0,'" + Compcode + "',''," + Width + "," + UOM + ",";
                                str += " '" + FromDate + "',NULL,0,0,NULL,NULL,NULL,NULL,NULL," + PremisesID + " )";

                            }
                            else
                            {
                                str = "update Fabrate set Rate=" + Rate + " where Id=" + RecordId + "";
                            }

                            Ret = int.Parse(SqlHelper.ExecuteNonQuery(trans, CommandType.Text, str).ToString());

                            trans.Commit();
                        }
                        catch (SqlException ex)
                        {
                            Console.Write(ex.ToString());
                            trans.Rollback();
                        }
                    }
                }
                if (Mattype == "A")
                {

                    using (SqlTransaction trans1 = conn1.BeginTransaction(System.Data.IsolationLevel.ReadUncommitted))
                    {
                        try
                        {
                            if (Mode == 0)
                            {
                                str = "insert into Arate (";
                                str += " Accessory,Type,Size,Colour,Rate,import,process,vendor,CompCode,UOM,FromDate,ToDate,RateVar";
                                str += " ,Rate_Type,UnitId,Factory,EntryDate,ESUserName,ECUserName,ECompName,Approved,Apprvd_by";
                                str += ",AEntryDate,ASUserName,ACUserName,ACompName,Only_App,mail_Check,mail_date,Buyer,Fixed,MatStatus )";
                                str += " values (" + FabAcc + "," + PrintType + "," + QualitySize + "," + Colour + "," + Rate + "";
                                str += "," + PurchaseType + ",'" + Process + "',0,'" + Compcode + "'," + UOM + ",'" + FromDate + "'";
                                str += ",NULL,NULL,0,NULL," + PremisesID + ",getdate(),'" + Username + "','" + Username + "','" + Compname + "',NULL,NULL";
                                str += ",NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL)";
                            }
                            else
                            {
                                str = "update Arate set Rate=" + Rate + " where Id=" + RecordId + "";
                            }

                            Ret = int.Parse(SqlHelper.ExecuteNonQuery(trans1, CommandType.Text, str).ToString());

                            trans1.Commit();
                        }
                        catch (SqlException ex)
                        {
                            Console.Write(ex.ToString());
                            trans1.Rollback();
                        }
                    }

                }
                scope.Complete();
                
            }


        }
        catch (TransactionAbortedException ex)
        {
            Console.Write(ex.ToString());
        }

        conn.Close();
        conn1.Close();

        return Ret;
    }

    #endregion
}
