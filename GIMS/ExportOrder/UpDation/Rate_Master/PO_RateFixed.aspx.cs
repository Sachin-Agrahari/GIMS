using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
//using System.Transactions;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExportOrder_UpDation_Rate_Master_PO_RateFixed : System.Web.UI.Page
{
    #region Load Event
    protected void Page_Load(object sender, EventArgs e)
    {
        string Mattype = "A";

        string UserProfile = Session["UserProfile"].ToString().ToUpper();
        string PrmisesID = Session["PrmisesID"].ToString();

        string CompCode = Session["CookieConnection"].ToString();
        if (Request.QueryString["Mattype"] != null)
            Mattype = Request.QueryString["Mattype"].ToString();

        string Username = Session["LoginName"].ToString();
        string Compname = HttpContext.Current.Request.UserHostAddress;

        string FormType = "0";
        if (Request.QueryString["FormType"] != null)
        {
            FormType = Request.QueryString["FormType"].ToString();
        }

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallMethod('" + CompCode +
            "','" + Mattype + "','" + PrmisesID + "','" + Username + "','" + Compname + "','" + FormType + "');", true);
    }
    #endregion
    #region Bind All Drop Down
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCom[] BindDropDownCommon(int BindType, string Compcode, string Mattype, int ItemId, int QualityId, string FabricType)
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
                    str = "Select ID DataID,Accessory DataValue from Accessory Order by 2 ";//where isnull(Mv_flt,0)=1 
            }
            else if (BindType == 1)
            {
                if (Mattype == "F")
                    str = "Select ID DataID,[Print] DataValue from [Print] where isnull(Active,0)=1  Order by 2 ";
                else
                    str = "Select ID DataID,[Type]  DataValue from [Type] where isnull(Accessory,0)=" + ItemId + "  Order by 2 ";//and isnull(Mv_flt,0)=1
            }

            else if (BindType == 2)
            {
                str = "Select top 10 ID DataID,name  DataValue from Colour where isnull(Active,0)=1  Order by 2 ";
            }
            else if (BindType == 3)
            {
                if (Mattype == "F")
                    str = "Select ID DataID,Quality  DataValue from Quality  where isnull(Fabric,0)=" + ItemId + " Order by 2 ";
                else
                    str = "Select ID DataID,Sizes  DataValue from SIZE1  where isnull(Accessory,0)=" + ItemId + " Order by 2 "; //and isnull(Mv_fltS,0)=1 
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
                {
                    str = "select Process_Type DataID,Process_Type DataValue from Process where isnull(Active,0)=1 Order by 2 ";
                }
                else
                {
                    if (FabricType == "Grey")
                        str = "select Process_Type DataID,Process_Type DataValue from Process where isnull(Active,0)=1 and Process_Type='Grey' Order by 2 ";
                    else
                        str = "select Process_Type DataID,Process_Type DataValue from Process where isnull(Active,0)=1 and Process_Type<>'Grey'  Order by 2 ";
                }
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
    #region Bind Vendor
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCom[] BindParty()
    {

        DataTable dt = new DataTable();
        List<CCom> details = new List<CCom>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string strbind = "";

            strbind = "";
            strbind = "select P.Id DataId,P.NAME DataValue   ";
            strbind += " from pty_mt P";
            strbind += " left join pty_mt_type                    on P.id =pty_mt_type.pty_mtid";
            strbind += " left join JobberPro          J              on P.id =J.PtyName";
            strbind += " where (";
            strbind += "  (pty_mt_type.type In ('Accessory Supplier', 'General Supplier'))               Or  ";
            strbind += "  (pty_mt_type.type In ('Jobber') And Isnull(j.jobType,'') = 'Dyer/Printers') ";
            strbind += " ) ";
            strbind += " And Isnull(P.mv_Block,'') <> 'Y'  ";
            strbind += " and P.[TYPE]<>'NOT IN USE' ";
            strbind += " Group by P.Id ,P.NAME  ";
            strbind += " order by P.name ";

            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);


                foreach (DataRow dtrow in dt.Rows)
                {
                    CCom Party = new CCom();
                    Party.DataID = dtrow["DataId"].ToString();
                    Party.DataValue = dtrow["DataValue"].ToString();
                    details.Add(Party);
                }
            }
        }
        return details.ToArray();
    }
    #endregion
    #region Bind Colour
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCom[] BindColour(string sLookUpString)
    {
        DataTable dt = new DataTable();
        List<CCom> details = new List<CCom>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "Select top 10 ID DataID,name  DataValue from Colour where isnull(Active,0)=1 and Name Like '" + sLookUpString + "%'  Order by 2 ";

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
    #endregion
    #region Bind Grid
    [WebMethod]
    public static List<Dictionary<string, object>> BindGrid(string FabricType, int FabAcc, int PrintType
        , int QualitySize, string Process, string Compcode, string Mattype, int PurchaseType, int RateFiexed, int RateStatus
        , string EntryFDate, string EntryTDate, string FormType
        )
    {

        DataTable dt = null;
        string str = "";
        string tableName = "";

        if (FormType == "0")
            tableName = " PO_Rate_acc ";
        else
            tableName = " PO_Rate_acc_Pending ";

        str = " Select POR.Id RecordId,A.Accessory,T.[Type],isnull(S.Sizes,'') Size,U.units UOM,POR.Process,";
        str += "  P.Alias Vendor,POR.Vendor VendorId,POR.Import ImportId,POR.Rate,Isnull(por.Currency,'') Currency,Isnull(por.MOQ,0) MOQ,POR.Fixed,convert(varchar(15),POR.FromDate,106) FromDate ";
        str += " ,convert(varchar(15),POR.Todate,106) Todate ,convert(varchar(15),POR.EntryDate,106) EntryDate,POR.Approved,";
        str += "  POR.Accessory AccessoryId,POR.[Type]  TypeId,POR.Size SizeId,POR.UOM UOMId";
        str += " ,case when POR.Import=1 then 'Import' else 'Local' end Import,0 NewRate ";
        str += " ,isnull((Select top 1 Rate from PO_Rate_acc O where O.ToDate is not null and POR.Accessory=O.Accessory and POR.[Type]=O.[Type] and POR.Size=O.Size ";
        str += " and POR.UOM=O.UOM and POR.vendor=O.vendor	";
        str += " order by ID Desc	";
        str += " ),0) LastRate,'' StartDate";

        str += "  from " + tableName + " POR 		";
        str += "  Left Join Accessory	 A On POR.Accessory=A.id";
        str += "  Left Join [Type]		 T On POR.[Type]=T.id";
        str += "  Left Join Size1		 S On POR.Size=S.id";
        str += "  Left Join Unit		 U On POR.UOM=U.id";
        str += "  Left Join Pty_mt		 P On POR.Vendor=P.id";
        str += "  where 1=1";
        if (RateStatus == 1)
        {
            str += " and POR.Todate is null";
        }
        if (RateStatus == 2)
        {
            str += " and POR.Todate is not null";
        }

        if (FabAcc != 0)
        {
            str += "  and POR.Accessory=" + FabAcc + "";
        }
        if (PurchaseType != 0)
        {
            str += "  and POR.Import=" + PurchaseType + "";
        }
        if (EntryFDate != "" && EntryTDate != "")
        {
            str += "  and convert(Date,POR.entryDate,106) between '" + EntryFDate + "' and  '" + EntryTDate + "'";
        }

        str += "  Order by A.Accessory,POR.Rate";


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

    #region  Add New Record
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string AddNewRecord(int Mode, string FabricType, string FromDate
        , int FabAcc, int PrintType, int Colour, int QualitySize
        , int Width, string Process, float Rate, int UOM, int PurchaseType, string Compcode, string Mattype
        , string PremisesID, int RecordId, string Username, string Compname, string Vendor, int RateFiexed, string CloseDate
        , string FormType, string MOQ, string Currency
        )
    {
        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
        conn.Open();
        string Fixed = null;
        if (RateFiexed == 1)
        {
            Fixed = "Y";
        }

        string tableName = "";
        if (FormType == "0")
            tableName = " PO_Rate_acc ";
        else
            tableName = " PO_Rate_acc_Pending ";

        int Ret = 0;
        string str = "";
        str = "Select * from " + tableName + " where Accessory=" + FabAcc + " and [Type]=" + PrintType + " and Size=" + QualitySize + " and UOM=" + UOM + " and Vendor=" + Vendor + "";
        DataTable dt = SqlHelper.ExecuteDataset(conn, CommandType.Text, str).Tables[0];
        if (dt.Rows.Count > 0)
        {
            return "5555";
        }

        try
        {
            //using (TransactionScope scope = new TransactionScope())
            //{


            using (SqlTransaction trans = conn.BeginTransaction(System.Data.IsolationLevel.ReadUncommitted))
            {
                try
                {
                    if (RecordId == 0)
                    {

                        str = " insert into " + tableName + "( ";
                        str += "  Accessory,[Type],Size,Colour,Rate,import,process,vendor,CompCode,UOM,FromDate,ToDate,";
                        str += "  RateVar,Rate_Type,UnitId,Factory,EntryDate,ESUserName,ECUserName,ECompName,Approved,Apprvd_by,AEntryDate,";
                        str += "  ASUserName,ACUserName,ACompName,Only_App,mail_Check,mail_date,Buyer,Fixed,HalfInchRate,Bulk_Samp,MOQ,Currency";
                        str += "  )";
                        str += "  values(";
                        str += "  " + FabAcc + "," + PrintType + "," + QualitySize + "," + Colour + "," + Rate + "," + PurchaseType + ",'" + Process + "',";
                        str += "  " + Vendor + ",'" + Compcode + "'," + UOM + ",'" + FromDate + "',NULL,";
                        str += "  0,0,NULL," + PremisesID + ",getdate(),'" + Username + "','" + Username + "',";
                        str += " '" + Compname + "','Y',NULL,Getdate(),";
                        str += "  '" + Username + "','" + Username + "','" + Compname + "',NULL,NULL,NULL,NULL,'" + Fixed + "',NULL,NULL," + MOQ + ", '" + Currency + "' ";
                        str += "  )";

                    }
                    else
                    {
                        // str = "update Fabrate set Rate=" + Rate + " where Id=" + RecordId + "";
                    }

                    Ret = int.Parse(SqlHelper.ExecuteNonQuery(trans, CommandType.Text, str).ToString());

                    trans.Commit();
                }
                catch (SqlException ex)
                {
                    trans.Rollback();
                }
                //}


                //scope.Complete();

            }


        }
        catch (Exception ex)
        {

        }

        conn.Close();
        //conn1.Close();

        return Ret.ToString();
    }

    #endregion
    #region  Save Record

    ///  [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    [WebMethod]
    public static int SaveRecord(GridJsonData[] GridJsonData
        , string Compcode, string Mattype, string PremisesID, string Username, string Compname, string FormType
        )
    {
        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
        conn.Open();
        int Ret = 0;
        string str = "";
        try
        {

            string tableName = "";
            if (FormType == "0")
                tableName = " PO_Rate_acc ";
            else
                tableName = " PO_Rate_acc_Pending ";

            //using (TransactionScope scope = new TransactionScope())
            //{
                using (SqlTransaction trans = conn.BeginTransaction(System.Data.IsolationLevel.ReadUncommitted))
                {
                    try
                    {
                        foreach (GridJsonData Items in GridJsonData.ToList())
                        {
                            if (Items.NewRate != 0)
                            {

                                str = " Update " + tableName + " set  Todate= DateAdd(dd,-1,'" + Items.StartDate + "') where ";
                                str += "  Accessory='" + Items.FabricId + "' and [Type]='" + Items.PrintId + "' and Size='" + Items.QualityId + "'";
                                str += "  and Import='" + Items.ImportId + "' and Process='" + Items.Process + "' and Vendor='" + Items.VendorId + "'";
                                str += "  and Fromdate='" + Items.FromDate + "'";

                                Ret += SqlHelper.ExecuteNonQuery(trans, CommandType.Text, str);


                                str = "  insert into " + tableName + "";
                                str += " (Accessory,Type,Size,Colour,Rate,import,process,vendor,CompCode,UOM,FromDate,ToDate,RateVar,Rate_Type,";
                                str += " UnitId,Factory,EntryDate,ESUserName,ECUserName,ECompName,Approved,Apprvd_by,AEntryDate,ASUserName,";
                                str += " ACUserName,ACompName,Only_App,mail_Check,mail_date,Buyer,Fixed,HalfInchRate,Bulk_Samp";

                                str += ") values";
                                str += "( '" + Items.FabricId + "','" + Items.PrintId + "','" + Items.QualityId + "',0, ";
                                str += " '" + Items.NewRate + "','" + Items.ImportId + "','" + Items.Process + "','" + Items.VendorId + "',";
                                str += " '" + Compcode + "','" + Items.UOMId + "','" + Items.StartDate + "',NULL,NULL,NULL,";
                                str += " '0'," + PremisesID + ",getdate(),'" + Username + "','" + Username + "',";
                                str += " '" + Compname + "','Y',NULL,Getdate(),";
                                str += "  '" + Username + "','" + Username + "','" + Compname + "',NULL,NULL,NULL,NULL,'Y',NULL,NULL";

                                str += ")";

                                Ret += SqlHelper.ExecuteNonQuery(trans, CommandType.Text, str);
                            }

                        }

                        trans.Commit();
                    }
                    catch (SqlException ex)
                    {
                        trans.Rollback();
                    }
                //}
               // scope.Complete();
            }
        }
        catch (Exception ex)
        {

        }

        conn.Close();


        return Ret;
    }


    public class GridJsonData
    {
        public string FabricId { get; set; }
        public string PrintId { get; set; }
        public string QualityId { get; set; }
        public string UOMId { get; set; }
        public string ImportId { get; set; }
        public string VendorId { get; set; }
        public string RecordId { get; set; }
        public string Process { get; set; }
        public string FromDate { get; set; }
        public float NewRate { get; set; }
        public string StartDate { get; set; }

    }

    #endregion
}