//using iTextSharp.text.pdf;
//using iTextSharp.text.pdf.parser;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExportOrder_Entry_TestingReport_Lab_Testing : System.Web.UI.Page
{
    #region Load Event
    protected void Page_Load(object sender, EventArgs e)
    {
        // ExportPDFToExcel("D:/Developer1/Desktop/List of Bank Names - list_banks.pdf");
        //  ExportToExcel("D:/Developer1/Desktop/List of Bank Names - list_banks.pdf");

        var Compcode = Session["CookieConnection"].ToString();
        var LoginName = Session["LoginName"].ToString();
        //Class_Chico
        var ReportClass = "";

        if (Request.QueryString["ReportClass"] != null)
            ReportClass = Request.QueryString["ReportClass"].ToString();

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert"
            , "OnLoadCallMethod('" + Compcode + "','" + LoginName + "','" + ReportClass + "');", true);

    }
    #endregion
    #region Generate Request No
    [WebMethod]
    public static string GenerateRequestNo(string CompCode, string Date)
    {
        string str = String.Empty;
        string NewGRNNO = String.Empty;
        str = "Select dbo.[OL_GenrateLabTestingRequest]('" + CompCode + "','" + Date + "')";
        NewGRNNO = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();
        return NewGRNNO;
    }
    #endregion
    #region Bind Buyer
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Testing_Class[] BindBuyer(string BindType)
    {
        List<Testing_Class> details = new List<Testing_Class>();
        DataTable dt = new DataTable();
        string ReportType = "";
        if (BindType != "")
        {
            if (BindType == "Class_Chico")
                ReportType = "Chico";

            if (BindType == "Class_JILL")
                ReportType = "J-JILL";

            if (BindType == "Class_JCREW")
                ReportType = "J. CREW";

            if (BindType == "Class_A_and_F")
                ReportType = "A & F";
        }
        else
        {
            ReportType = "A & F,Chico,J-JILL,J. CREW";
        }
        string str = "";
        if (BindType != "")
            str = " Select NAME DataValue,Id DataId from PTY_MT where NAME Like '" + ReportType + "%' and [TYPE]= 'Buyer' Order by NAME ";
        else
        {
            str = "   Select NAME DataValue,Id DataId from PTY_MT where ";
            str += "  [TYPE]= 'Buyer' Order by NAME ";
        }

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            Testing_Class DropDownDet = new Testing_Class();
            DropDownDet.DataID = dtrow["DataId"].ToString();
            DropDownDet.DataValue = dtrow["DataValue"].ToString();
            details.Add(DropDownDet);
        }
        return details.ToArray();
    }

    #endregion
    #region Bind Vendor
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Testing_Class[] BindVendor()
    {
        List<Testing_Class> details = new List<Testing_Class>();
        DataTable dt = new DataTable();
       // string ReportType = "";
        string str = "";

        //   string str = " Select P.Id DataId,P.NAME DataValue from Pty_Mt P";
        //   str += " Left Join PREMISES PMS on P.PREMISES=PMS.Id";
        // str += " where PMS.Compcode='GG506' ";



        str = "Select cast(P.Id as varchar(50)) DataId,P.NAME DataValue from Pty_Mt P ";
        str += " Left Join PREMISES PMS on P.PREMISES=PMS.Id";
        str += " where PMS.Compcode='RC506' ";
        str += " Union All";
        str += " Select  'Class_A_and_F' DataId,'BUREAU VERITAS (A&F)'  DataValue";
        str += " Union All";
        str += " Select  'Class_Belk_Trim' DataId,'BUREAU VERITAS (Belk TRIM)'  DataValue";
        str += " Union All";
        str += " Select  'Class_Belk_Apparel' DataId,'BUREAU VERITAS (Belk APPAREL)'  DataValue";
        str += " Union All";
        str += " Select  'Class_Chico' DataId,'BUREAU VERITAS (CHICO)'  DataValue";
        str += " Union All";
        str += " Select  'Class_JILL' DataId,'BUREAU VERITAS (J-JILL)'  DataValue";
        str += " Union All";
        str += " Select  'Class_JCREW' DataId,'BUREAU VERITAS (J.CREW)'  DataValue ";
        str += " Union All";
        str += " Select  'Class_Nordstrom' DataId,'BUREAU VERITAS (Nordstrom)'  DataValue ";


        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            Testing_Class DropDownDet = new Testing_Class();
            DropDownDet.DataID = dtrow["DataId"].ToString();
            DropDownDet.DataValue = dtrow["DataValue"].ToString();
            details.Add(DropDownDet);
        }
        return details.ToArray();
    }

    #endregion
    #region Bind Style
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Testing_Class[] BindStyle(int Buyer)
    {
        List<Testing_Class> details = new List<Testing_Class>();
        DataTable dt = new DataTable();


        string str = "Select Id DataId,StyleNo DataValue from Style where ";
        str += "  Buyer='" + Buyer + "' and ISNULL(Active,'N')='Y' Order BY 2 ";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            Testing_Class DropDownDet = new Testing_Class();
            DropDownDet.DataID = dtrow["DataId"].ToString();
            DropDownDet.DataValue = dtrow["DataValue"].ToString();
            details.Add(DropDownDet);
        }
        return details.ToArray();
    }

    #endregion
    #region Bind Brand season
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Testing_Class[] BindOrderDetail(string KeyNo)
    {
        DataTable dt = new DataTable();
        List<Testing_Class> details = new List<Testing_Class>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = " Select b.brand,D.Division,S.season ";
            str += " from EXPORT_ORDER EO   ";
            str += "     Left join brand b on b.id = EO.brand ";
            str += "     Left Join Division D on D.ID = EO.Division ";
            str += "    Left join season S on S.id = EO.season ";
            str += " where KEY_NUMBER in (Select item from dbo.split('" + KeyNo + "',',')) ";

            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);

                int i = 0;
                Testing_Class _testingClass = new Testing_Class();

                DataTable dtUniqRecords = new DataTable();
                dtUniqRecords = dt.DefaultView.ToTable(true, "brand");
                foreach (DataRow dtrow in dtUniqRecords.Rows)
                {
                    i++;
                    if (dtrow["brand"].ToString() != "")
                    {
                        if (dtUniqRecords.Rows.Count == i)
                            _testingClass.Brand += dtrow["brand"].ToString();
                        else
                            _testingClass.Brand += dtrow["brand"].ToString() + ", ";
                    }
                }

                //i = 0;
                //dtUniqRecords = new DataTable();
                //dtUniqRecords = dt.DefaultView.ToTable(true, "Division");
                //foreach (DataRow dtrow in dtUniqRecords.Rows)
                //{
                //    i++;
                //    if (dtrow["Division"].ToString() != "")
                //    {
                //        if (dtUniqRecords.Rows.Count == i)
                //            _testingClass.Division += dtrow["Division"].ToString();
                //        else
                //            _testingClass.Division += dtrow["Division"].ToString() + ", ";
                //    }
                //}

                i = 0;
                dtUniqRecords = new DataTable();
                dtUniqRecords = dt.DefaultView.ToTable(true, "season");
                foreach (DataRow dtrow in dtUniqRecords.Rows)
                {
                    i++;

                    if (dtrow["season"].ToString() != "")
                    {
                        if (dtUniqRecords.Rows.Count == i)
                            _testingClass.Season += dtrow["season"].ToString();
                        else
                            _testingClass.Season += dtrow["season"].ToString() + ", ";
                    }

                }
                details.Add(_testingClass);
            }
        }

        return details.ToArray();
    }
    #endregion
    #region Saving Record
    [WebMethod]
    public static string Save(Testing_Class[] testing_Class, string CompCode, string LoginName, string Mode)
    {
        int Ret = 0;
        string RequestNo = testing_Class[0].Requestno;
        try
        {


            if (Mode == "0")
                RequestNo = GenerateRequestNo(CompCode, testing_Class[0].LoginDate);

            foreach (Testing_Class row in testing_Class.ToList())
            {

                SqlParameter[] paramsToStore = new SqlParameter[44];

                paramsToStore[0] = new SqlParameter("@CompCode", SqlDbType.VarChar);
                paramsToStore[0].Value = CompCode;

                paramsToStore[1] = new SqlParameter("@RequestNo", SqlDbType.VarChar);
                paramsToStore[1].Value = RequestNo;

                paramsToStore[2] = new SqlParameter("@RequestDt", SqlDbType.VarChar);
                paramsToStore[2].Value = row.LoginDate;

                paramsToStore[3] = new SqlParameter("@Buyer", SqlDbType.VarChar);
                paramsToStore[3].Value = row.Buyer;

                paramsToStore[4] = new SqlParameter("@Style", SqlDbType.VarChar);
                paramsToStore[4].Value = row.Style;

                paramsToStore[5] = new SqlParameter("@KeyNo", SqlDbType.VarChar);
                paramsToStore[5].Value = row.KeyNo;

                paramsToStore[6] = new SqlParameter("@Brand", SqlDbType.VarChar);
                paramsToStore[6].Value = row.Brand;

                paramsToStore[7] = new SqlParameter("@LoginName", SqlDbType.VarChar);
                paramsToStore[7].Value = LoginName;

                paramsToStore[8] = new SqlParameter("@Mode", SqlDbType.VarChar);
                paramsToStore[8].Value = Mode;

                paramsToStore[9] = new SqlParameter("@SubmittedBy", SqlDbType.VarChar);
                paramsToStore[9].Value = row.SubmittedBy;

                paramsToStore[10] = new SqlParameter("@PrevReport", SqlDbType.VarChar);
                paramsToStore[10].Value = row.PrevReport;

                paramsToStore[11] = new SqlParameter("@SpecificCode", SqlDbType.VarChar);
                paramsToStore[11].Value = row.SpecificCode;

                paramsToStore[12] = new SqlParameter("@Vendor", SqlDbType.VarChar);
                paramsToStore[12].Value = row.Vendor;

                paramsToStore[13] = new SqlParameter("@SampleType", SqlDbType.VarChar);
                paramsToStore[13].Value = row.SampleType;

                paramsToStore[14] = new SqlParameter("@SampleDesc", SqlDbType.VarChar);
                paramsToStore[14].Value = row.SampleDesc;

                paramsToStore[15] = new SqlParameter("@TypeofTesting", SqlDbType.VarChar);
                paramsToStore[15].Value = row.TypeofTesting;

                paramsToStore[16] = new SqlParameter("@StyleDetails", SqlDbType.VarChar);
                paramsToStore[16].Value = row.StyleDetails;

                paramsToStore[17] = new SqlParameter("@Colour", SqlDbType.VarChar);
                paramsToStore[17].Value = row.Colour;

                paramsToStore[18] = new SqlParameter("@NoOfSamples", SqlDbType.VarChar);
                paramsToStore[18].Value = row.NoOfSamples;

                paramsToStore[19] = new SqlParameter("@SAPCode", SqlDbType.VarChar);
                paramsToStore[19].Value = row.SAPCode;

                paramsToStore[20] = new SqlParameter("@Season", SqlDbType.VarChar);
                paramsToStore[20].Value = row.Season;

                paramsToStore[21] = new SqlParameter("@EndProduct", SqlDbType.VarChar);
                paramsToStore[21].Value = row.EndProduct;

                paramsToStore[22] = new SqlParameter("@Labelledfibrecontent", SqlDbType.VarChar);
                paramsToStore[22].Value = row.Labelledfibrecontent;

                paramsToStore[23] = new SqlParameter("@WashCare", SqlDbType.VarChar);
                paramsToStore[23].Value = row.WashCare;

                paramsToStore[24] = new SqlParameter("@WashorDryclean", SqlDbType.VarChar);
                paramsToStore[24].Value = row.WashorDryclean;

                paramsToStore[25] = new SqlParameter("@TestPackageDetails", SqlDbType.VarChar);
                paramsToStore[25].Value = row.TestPackageDetails;

                paramsToStore[26] = new SqlParameter("@Fullorpartialpackage", SqlDbType.VarChar);
                paramsToStore[26].Value = row.Fullorpartialpackage;

                paramsToStore[27] = new SqlParameter("@Remarks", SqlDbType.VarChar);
                paramsToStore[27].Value = row.Remarks;

                paramsToStore[28] = new SqlParameter("@Print", SqlDbType.VarChar);
                paramsToStore[28].Value = row.Print;


                paramsToStore[29] = new SqlParameter("@EmailId", SqlDbType.VarChar);
                paramsToStore[29].Value = row.EmailId;

                paramsToStore[30] = new SqlParameter("@ContactNo", SqlDbType.VarChar);
                paramsToStore[30].Value = row.ContactNo;

                paramsToStore[31] = new SqlParameter("@Fabric", SqlDbType.VarChar);
                paramsToStore[31].Value = row.Fabric;

                paramsToStore[32] = new SqlParameter("@Washing", SqlDbType.VarChar);
                paramsToStore[32].Value = row.Washing;

                paramsToStore[33] = new SqlParameter("@Washing_Other", SqlDbType.VarChar);
                paramsToStore[33].Value = row.Washing_Other;

                paramsToStore[34] = new SqlParameter("@TestMethod", SqlDbType.VarChar);
                paramsToStore[34].Value = row.TestMethod;

                paramsToStore[35] = new SqlParameter("@TestMethod_Other", SqlDbType.VarChar);
                paramsToStore[35].Value = row.TestMethod_Other;

                paramsToStore[36] = new SqlParameter("@TestMethod1", SqlDbType.VarChar);
                paramsToStore[36].Value = row.TestMethod1;

                paramsToStore[37] = new SqlParameter("@TestMethod2", SqlDbType.VarChar);
                paramsToStore[37].Value = row.TestMethod2;

                paramsToStore[38] = new SqlParameter("@TestMethod3", SqlDbType.VarChar);
                paramsToStore[38].Value = row.TestMethod3;

                paramsToStore[39] = new SqlParameter("@TestMethod4", SqlDbType.VarChar);
                paramsToStore[39].Value = row.TestMethod4;

                paramsToStore[40] = new SqlParameter("@StyleText", SqlDbType.VarChar);
                paramsToStore[40].Value = row.StyleText;

                paramsToStore[41] = new SqlParameter("@EmailId1", SqlDbType.VarChar);
                paramsToStore[41].Value = row.EmailId1;

                paramsToStore[42] = new SqlParameter("@ConformityRequired", SqlDbType.VarChar);
                paramsToStore[42].Value = row.ConformityRequired;

                paramsToStore[43] = new SqlParameter("@DecisionRoleApplied", SqlDbType.VarChar);
                paramsToStore[43].Value = row.DecisionRoleApplied;

                Ret += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.StoredProcedure
                       , "Ol_SpSavLabTesting", paramsToStore);

            }
        }
        catch
        {

        }
        return Ret.ToString() + "$" + RequestNo;
    }
    #endregion
    #region Open Edit Request
    [WebMethod]
    public static List<Dictionary<string, object>> BindSearch(string Compcode, string ReqestNo, string StyleNo, string ReportType)
    {
        string str = String.Empty;
        DataTable dt = new DataTable();
        str = " Select top 50 T.RequestNo,Convert(varchar(20),T.RequestDt,106) Request_dt, B.Alias Buyer, T.KeyNo Key_Number,Convert(varchar,T.ExpectedDate,106)  ExpectedDate ";
        str += " , Stuff((Select ',' + STYLENO  from STYLE where id in (Select item from dbo.Split(T.Style,',')) For xml path('')),1,1,'') STYLENO ";
        str += " from TblLabTesting T ";
        str += " left join PTY_MT B on T.Buyer= B.Id ";
        str += "   where   T.Compcode = '" + Compcode + "'";
        str += "     and ( Stuff((Select ',' + STYLENO  from STYLE where id in (Select item from dbo.Split(T.Style,',')) For xml path('')),1,1,'')  Like '%" + StyleNo + "%' OR ''='" + StyleNo + "') ";
        str += "     and (T.RequestNo Like '%" + ReqestNo + "%' OR ''='" + ReqestNo + "') ";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];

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
    #region Rebind Data
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Testing_Class[] BindDetail(string Request_No)
    {
        DataTable dt = new DataTable();
        List<Testing_Class> details = new List<Testing_Class>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = " Select Convert(varchar(20),T.RequestDt,106) Requestdt,Convert(varchar(20),T.RequestDt,106) DATEIN ";
            str += " ,Convert(varchar(20),T.RequestDt,106) DUEDATE ,P.alias VendorName,C.Name ColourName,S.StyleNo,B.Alias BuyerName,PR.Name PrintName,F.Fabric,T.Fabric FabricId, T.* ";
            str += " from TblLabTesting T ";
            str += "   Left join STYLE S on T.Style = S.id ";
            str += "   Left join Pty_mt B on T.Buyer = B.id ";
            str += "   Left join Pty_mt P on T.Vendor = P.id ";
            str += "   Left join Fabric F on T.Fabric = F.id ";
            str += "   Left join Colour C on T.Colour = C.id ";
            str += "   Left join [Print] PR on T.PrintID = PR.id ";
            str += " where T.Requestno='" + Request_No + "' ";

            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    Testing_Class _testingClass = new Testing_Class();


                    _testingClass.Requestno = dtrow["RequestNo"].ToString();
                    _testingClass.LoginDate = dtrow["RequestDt"].ToString();
                    _testingClass.Style = dtrow["Style"].ToString();
                    _testingClass.Buyer = dtrow["Buyer"].ToString();
                    _testingClass.StyleNo = dtrow["StyleNo"].ToString();
                    _testingClass.BuyerName = dtrow["BuyerName"].ToString();
                    _testingClass.KeyNo = dtrow["KeyNo"].ToString();
                    _testingClass.Brand = dtrow["Brand"].ToString();
                    _testingClass.SubmittedBy = dtrow["SubmittedBy"].ToString();
                    _testingClass.PrevReport = dtrow["PrevReport"].ToString();
                    _testingClass.SpecificCode = dtrow["SpecificCode"].ToString();
                    _testingClass.Vendor = dtrow["Vendor"].ToString();
                    _testingClass.VendorName = dtrow["VendorName"].ToString();
                    _testingClass.SampleType = dtrow["SampleType"].ToString();
                    _testingClass.SampleDesc = dtrow["SampleDesc"].ToString();
                    _testingClass.TypeofTesting = dtrow["TypeofTesting"].ToString();
                    _testingClass.StyleDetails = dtrow["StyleDetails"].ToString();
                    _testingClass.Colour = dtrow["Colour"].ToString();
                    _testingClass.ColourName = dtrow["ColourName"].ToString();
                    _testingClass.NoOfSamples = dtrow["NoOfSamples"].ToString();
                    _testingClass.SAPCode = dtrow["SAPCode"].ToString();
                    _testingClass.Season = dtrow["Season"].ToString();
                    _testingClass.EndProduct = dtrow["EndProduct"].ToString();
                    _testingClass.Labelledfibrecontent = dtrow["Labelledfibrecontent"].ToString();
                    _testingClass.WashCare = dtrow["WashCare"].ToString();
                    _testingClass.WashorDryclean = dtrow["WashorDryclean"].ToString();
                    _testingClass.TestPackageDetails = dtrow["TestPackageDetails"].ToString();
                    _testingClass.Fullorpartialpackage = dtrow["Fullorpartialpackage"].ToString();
                    _testingClass.Remarks = dtrow["Remarks"].ToString();
                    _testingClass.Print = dtrow["PrintID"].ToString();
                    _testingClass.PrintName = dtrow["PrintName"].ToString();

                    _testingClass.EmailId = dtrow["EmailId"].ToString();
                    _testingClass.EmailId1 = dtrow["EmailId1"].ToString();
                    _testingClass.ContactNo = dtrow["ContactNo"].ToString();
                    _testingClass.FabricName = dtrow["Fabric"].ToString();
                    _testingClass.Fabric = dtrow["FabricId"].ToString();
                    _testingClass.Washing = dtrow["Washing"].ToString();
                    _testingClass.Washing_Other = dtrow["Washing_Other"].ToString();
                    _testingClass.TestMethod = dtrow["TestMethod"].ToString();
                    _testingClass.TestMethod_Other = dtrow["TestMethod_Other"].ToString();
                    _testingClass.TestMethod1 = dtrow["TestMethod1"].ToString();
                    _testingClass.TestMethod2 = dtrow["TestMethod2"].ToString();
                    _testingClass.TestMethod3 = dtrow["TestMethod3"].ToString();
                    _testingClass.TestMethod4 = dtrow["TestMethod4"].ToString();
                    _testingClass.ConformityRequired = dtrow["ConformityRequired"].ToString();
                    _testingClass.DecisionRoleApplied = dtrow["DecisionRoleApplied"].ToString();

                    details.Add(_testingClass);

                }
            }
        }
        return details.ToArray();
    }
    #endregion
    #region Class Modal
    public class Testing_Class
    {
        public string DataID { get; set; }
        public string DataValue { get; set; }
        public string StyleNo { get; set; }
        public string Buyer { get; set; }
        public string BuyerName { get; set; }
        public string Style { get; set; }
        public string KeyNo { get; set; }
        public string Brand { get; set; }

        public string Requestno { get; set; }
        public string LoginDate { get; set; }
        public string SubmittedBy { get; set; }
        public string PrevReport { get; set; }
        public string SpecificCode { get; set; }
        public string Vendor { get; set; }
        public string VendorName { get; set; }
        public string SampleType { get; set; }
        public string SampleDesc { get; set; }
        public string TypeofTesting { get; set; }
        public string StyleDetails { get; set; }
        public string Colour { get; set; }
        public string ColourName { get; set; }
        public string NoOfSamples { get; set; }
        public string SAPCode { get; set; }
        public string Season { get; set; }
        public string EndProduct { get; set; }
        public string Labelledfibrecontent { get; set; }
        public string WashCare { get; set; }
        public string WashorDryclean { get; set; }
        public string TestPackageDetails { get; set; }
        public string Fullorpartialpackage { get; set; }
        public string Remarks { get; set; }
        public string Print { get; set; }
        public string PrintName { get; set; }
        public string EmailId1 { get; set; }
        public string EmailId { get; set; }
        public string ContactNo { get; set; }
        public string Fabric { get; set; }
        public string FabricName { get; set; }
        public string Washing { get; set; }
        public string Washing_Other { get; set; }
        public string TestMethod { get; set; }
        public string TestMethod_Other { get; set; }
        public string TestMethod1 { get; set; }
        public string TestMethod2 { get; set; }
        public string TestMethod3 { get; set; }
        public string TestMethod4 { get; set; }
        public string StyleText { get; set; }
        public string ConformityRequired { get; set; }
        public string DecisionRoleApplied { get; set; }
    }
    #endregion


}