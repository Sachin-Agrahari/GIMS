using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExportOrder_Entry_TestingReport_Default4 : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        var Compcode = Session["CookieConnection"].ToString();
        var LoginName = Session["LoginName"].ToString();
        ScriptManager.RegisterStartupScript(this, GetType(), "Alert"
            , "OnLoadCallMethod('" + Compcode + "','" + LoginName + "');", true);
    }
    [WebMethod]
    public static string Save(Testing_Class[] testing_Class, string RequestNo, string Requestdate, string CompCode, string LoginName, string Mode, string Report_Type)
    {
        try
        {
            if (Mode == "0")
                RequestNo = GenerateRequestNo(CompCode, Requestdate);

            //  return "";

            foreach (Testing_Class row in testing_Class.ToList())
            {
                SqlParameter[] paramsToStore = new SqlParameter[97];

                paramsToStore[0] = new SqlParameter("@CompCode", SqlDbType.VarChar);
                paramsToStore[0].Value = CompCode;

                paramsToStore[1] = new SqlParameter("@RequestNo", SqlDbType.VarChar);
                paramsToStore[1].Value = RequestNo;

                paramsToStore[2] = new SqlParameter("@RequestDt", SqlDbType.VarChar);
                paramsToStore[2].Value = Requestdate;

                paramsToStore[3] = new SqlParameter("@Buyer", SqlDbType.VarChar);
                paramsToStore[3].Value = row.Buyer;

                paramsToStore[4] = new SqlParameter("@Style", SqlDbType.VarChar);
                paramsToStore[4].Value = row.Style;

                paramsToStore[5] = new SqlParameter("@KeyNo", SqlDbType.VarChar);
                paramsToStore[5].Value = row.KeyNo;

                paramsToStore[6] = new SqlParameter("@Brand", SqlDbType.VarChar);
                paramsToStore[6].Value = row.Brand;

                paramsToStore[7] = new SqlParameter("@Division", SqlDbType.VarChar);
                paramsToStore[7].Value = row.Division;

                paramsToStore[8] = new SqlParameter("@ServiceRequired", SqlDbType.VarChar);
                paramsToStore[8].Value = row.ServiceRequired;

                paramsToStore[9] = new SqlParameter("@Fabric_Supplier", SqlDbType.VarChar);
                paramsToStore[9].Value = row.Fabric_Supplier;

                paramsToStore[10] = new SqlParameter("@SUPPLIER_COUNTRY", SqlDbType.VarChar);
                paramsToStore[10].Value = row.SUPPLIER_COUNTRY;

                paramsToStore[11] = new SqlParameter("@SUPPLIER_EMAIL", SqlDbType.VarChar);
                paramsToStore[11].Value = row.SUPPLIER_EMAIL;

                paramsToStore[12] = new SqlParameter("@SUPPLIER_ADDRESS", SqlDbType.VarChar);
                paramsToStore[12].Value = row.SUPPLIER_ADDRESS;

                paramsToStore[13] = new SqlParameter("@SUPPLIER_PHONE", SqlDbType.VarChar);
                paramsToStore[13].Value = row.SUPPLIER_PHONE;

                paramsToStore[14] = new SqlParameter("@Vendor_Information", SqlDbType.VarChar);
                paramsToStore[14].Value = row.Vendor_Information;

                paramsToStore[15] = new SqlParameter("@VendorName", SqlDbType.VarChar);
                paramsToStore[15].Value = row.VendorName;

                paramsToStore[16] = new SqlParameter("@VENDOR_EMAIL", SqlDbType.VarChar);
                paramsToStore[16].Value = row.VENDOR_EMAIL;

                paramsToStore[17] = new SqlParameter("@VENDOR_ADDRESS", SqlDbType.VarChar);
                paramsToStore[17].Value = row.VENDOR_ADDRESS;

                paramsToStore[18] = new SqlParameter("@VENDOR_PHONE", SqlDbType.VarChar);
                paramsToStore[18].Value = row.VENDOR_PHONE;

                paramsToStore[19] = new SqlParameter("@VENDOR_COUNTRY", SqlDbType.VarChar);
                paramsToStore[19].Value = row.VENDOR_COUNTRY;

                paramsToStore[20] = new SqlParameter("@AGENT_Yes_No", SqlDbType.VarChar);
                paramsToStore[20].Value = row.AGENT_Yes_No;

                paramsToStore[21] = new SqlParameter("@AGENT_IMPORTER_OF_RECORD", SqlDbType.VarChar);
                paramsToStore[21].Value = row.AGENT_IMPORTER_OF_RECORD;

                paramsToStore[22] = new SqlParameter("@AgentName", SqlDbType.VarChar);
                paramsToStore[22].Value = row.AgentName;

                paramsToStore[23] = new SqlParameter("@AGENT_EMAIL", SqlDbType.VarChar);
                paramsToStore[23].Value = row.AGENT_EMAIL;

                paramsToStore[24] = new SqlParameter("@AGENT_PHONE", SqlDbType.VarChar);
                paramsToStore[24].Value = row.AGENT_PHONE;

                paramsToStore[25] = new SqlParameter("@AGENT_ADDRESS", SqlDbType.VarChar);
                paramsToStore[25].Value = row.AGENT_ADDRESS;

                paramsToStore[26] = new SqlParameter("@AGENT_COUNTRY", SqlDbType.VarChar);
                paramsToStore[26].Value = row.AGENT_COUNTRY;

                paramsToStore[27] = new SqlParameter("@Bill_Invoice_To", SqlDbType.VarChar);
                paramsToStore[27].Value = row.Bill_Invoice_To;

                paramsToStore[28] = new SqlParameter("@Testing_for_Nominated", SqlDbType.VarChar);
                paramsToStore[28].Value = row.Testing_for_Nominated;

                paramsToStore[29] = new SqlParameter("@TESTREQUIRED1", SqlDbType.VarChar);
                paramsToStore[29].Value = row.TESTREQUIRED1;

                paramsToStore[30] = new SqlParameter("@TESTREQUIRED2", SqlDbType.VarChar);
                paramsToStore[30].Value = row.TESTREQUIRED2;

                paramsToStore[31] = new SqlParameter("@TESTREQUIRED2_Text1", SqlDbType.VarChar);
                paramsToStore[31].Value = row.TESTREQUIRED2_Text1;

                paramsToStore[32] = new SqlParameter("@REFERENCEORIGINAL", SqlDbType.VarChar);
                paramsToStore[32].Value = row.REFERENCEORIGINAL;

                paramsToStore[33] = new SqlParameter("@TRIMS", SqlDbType.VarChar);
                paramsToStore[33].Value = row.Trims;

                paramsToStore[34] = new SqlParameter("@TRIM_ARTCILE", SqlDbType.VarChar);
                paramsToStore[34].Value = row.TRIM_ARTCILE;

                paramsToStore[35] = new SqlParameter("@TRIM_DESCRIPTION", SqlDbType.VarChar);
                paramsToStore[35].Value = row.TRIM_DESCRIPTION;

                paramsToStore[36] = new SqlParameter("@Color", SqlDbType.VarChar);
                paramsToStore[36].Value = row.Color;

                paramsToStore[37] = new SqlParameter("@Fiber_Content", SqlDbType.VarChar);
                paramsToStore[37].Value = row.Fiber_Content;

                paramsToStore[38] = new SqlParameter("@MATERIAL_CONTENT", SqlDbType.VarChar);
                paramsToStore[38].Value = row.MATERIAL_CONTENT;

                paramsToStore[39] = new SqlParameter("@YARN_SIZE", SqlDbType.VarChar);
                paramsToStore[39].Value = row.YARN_SIZE;

                paramsToStore[40] = new SqlParameter("@Fabric_Weight", SqlDbType.VarChar);
                paramsToStore[40].Value = row.Fabric_Weight;

                paramsToStore[41] = new SqlParameter("@Mode", SqlDbType.Int);
                paramsToStore[41].Value = Mode;

                paramsToStore[42] = new SqlParameter("@LENGTH", SqlDbType.VarChar);
                paramsToStore[42].Value = row.LENGTH;

                paramsToStore[43] = new SqlParameter("@Fabric_Width", SqlDbType.VarChar);
                paramsToStore[43].Value = row.Fabric_Width;

                paramsToStore[44] = new SqlParameter("@THICKNESS", SqlDbType.VarChar);
                paramsToStore[44].Value = row.THICKNESS;

                paramsToStore[45] = new SqlParameter("@PLASTICS", SqlDbType.VarChar);
                paramsToStore[45].Value = row.PLASTICS;

                paramsToStore[46] = new SqlParameter("@PAINTS", SqlDbType.VarChar);
                paramsToStore[46].Value = row.PAINTS;

                paramsToStore[47] = new SqlParameter("@Additional_Trim_Information", SqlDbType.VarChar);
                paramsToStore[47].Value = row.Additional_Trim_Information;

                paramsToStore[48] = new SqlParameter("@SECONDARY_STYLE", SqlDbType.VarChar);
                paramsToStore[48].Value = row.SECONDARY_STYLE;

                paramsToStore[49] = new SqlParameter("@Sample_Desc", SqlDbType.VarChar);
                paramsToStore[49].Value = row.Sample_Desc;

                paramsToStore[50] = new SqlParameter("@DEPT_NO", SqlDbType.VarChar);
                paramsToStore[50].Value = row.DEPT_NO;

                paramsToStore[51] = new SqlParameter("@Color_Of_Origin", SqlDbType.VarChar);
                paramsToStore[51].Value = row.Country_of_Origin;

                paramsToStore[52] = new SqlParameter("@SOURCING_MANAGER", SqlDbType.VarChar);
                paramsToStore[52].Value = row.SOURCING_MANAGER;

                paramsToStore[53] = new SqlParameter("@BRAND_MANAGER", SqlDbType.VarChar);
                paramsToStore[53].Value = row.BRAND_MANAGER;

                paramsToStore[54] = new SqlParameter("@TECHNICAL_MANAGER", SqlDbType.VarChar);
                paramsToStore[54].Value = row.TECHNICAL_MANAGER;

                paramsToStore[55] = new SqlParameter("@RetestFailure1", SqlDbType.VarChar);
                paramsToStore[55].Value = row.RetestFailure1;

                paramsToStore[56] = new SqlParameter("@RetestFailure2", SqlDbType.VarChar);
                paramsToStore[56].Value = row.RetestFailure2;

                paramsToStore[57] = new SqlParameter("@RetestFailure3", SqlDbType.VarChar);
                paramsToStore[57].Value = row.RetestFailure3;

                paramsToStore[58] = new SqlParameter("@Correction1", SqlDbType.VarChar);
                paramsToStore[58].Value = row.Correction1;

                paramsToStore[59] = new SqlParameter("@Correction2", SqlDbType.VarChar);
                paramsToStore[59].Value = row.Correction2;

                paramsToStore[60] = new SqlParameter("@Correction3", SqlDbType.VarChar);
                paramsToStore[60].Value = row.Correction3;

                paramsToStore[61] = new SqlParameter("@ADDITIONAL_NOTES", SqlDbType.VarChar);
                paramsToStore[61].Value = row.ADDITIONAL_NOTES;

                paramsToStore[62] = new SqlParameter("@REPORT_DELIVERY_SERVICES", SqlDbType.VarChar);
                paramsToStore[62].Value = row.REPORT_DELIVERY_SERVICES;

                paramsToStore[63] = new SqlParameter("@Return_Remained_Sample", SqlDbType.VarChar);
                paramsToStore[63].Value = row.Return_Remained_Sample;

                paramsToStore[64] = new SqlParameter("@SubmittedBy", SqlDbType.VarChar);
                paramsToStore[64].Value = row.SubmittedBy;

                paramsToStore[65] = new SqlParameter("@SubmitterRecpt", SqlDbType.VarChar);
                paramsToStore[65].Value = row.SubmitterRecpt;

                paramsToStore[66] = new SqlParameter("@SubmitterEmail", SqlDbType.VarChar);
                paramsToStore[66].Value = row.SubmitterEmail;

                paramsToStore[67] = new SqlParameter("@Submitter_Phone", SqlDbType.VarChar);
                paramsToStore[67].Value = row.Submitter_Phone;

                paramsToStore[68] = new SqlParameter("@Report_Type", SqlDbType.VarChar);
                paramsToStore[68].Value = Report_Type;

                paramsToStore[69] = new SqlParameter("@Season", SqlDbType.VarChar);
                paramsToStore[69].Value = row.Season;
                /////////////////////////


                paramsToStore[70] = new SqlParameter("@GarmentProductCategory", SqlDbType.VarChar);
                paramsToStore[70].Value = row.GarmentProductCategory;


                paramsToStore[71] = new SqlParameter("@DateofManufacture", SqlDbType.VarChar);
                paramsToStore[71].Value = row.DateofManufacture;

                paramsToStore[72] = new SqlParameter("@PrimaryMaterialArticleNo", SqlDbType.VarChar);
                paramsToStore[72].Value = row.PrimaryMaterialArticleNo;


                paramsToStore[73] = new SqlParameter("@PrimaryConstructionEPIPPIorWPICPI", SqlDbType.VarChar);
                paramsToStore[73].Value = row.PrimaryConstructionEPIPPIorWPICPI;

                paramsToStore[74] = new SqlParameter("@PrimaryFabricationknitwovenetc", SqlDbType.VarChar);
                paramsToStore[74].Value = row.PrimaryFabricationknitwovenetc;

                paramsToStore[75] = new SqlParameter("@LiningFiberFabricationknitwovenetc", SqlDbType.VarChar);
                paramsToStore[75].Value = row.LiningFiberFabricationknitwovenetc;

                paramsToStore[76] = new SqlParameter("@LiningFabricType1x1Ribjerseyetc", SqlDbType.VarChar);
                paramsToStore[76].Value = row.LiningFabricType1x1Ribjerseyetc;

                paramsToStore[77] = new SqlParameter("@LiningFabricWeightgmorozyd", SqlDbType.VarChar);
                paramsToStore[77].Value = row.LiningFabricWeightgmorozyd;

                paramsToStore[78] = new SqlParameter("@LiningFabricConstructionEPIPPIorWPICPI", SqlDbType.VarChar);
                paramsToStore[78].Value = row.LiningFabricConstructionEPIPPIorWPICPI;

                paramsToStore[79] = new SqlParameter("@SecondaryFiberContent", SqlDbType.VarChar);
                paramsToStore[79].Value = row.SecondaryFiberContent;

                paramsToStore[80] = new SqlParameter("@SecondaryFabricationknitwovenetc", SqlDbType.VarChar);
                paramsToStore[80].Value = row.SecondaryFabricationknitwovenetc;

                paramsToStore[81] = new SqlParameter("@SecondaryWeightgmorozyd2", SqlDbType.VarChar);
                paramsToStore[81].Value = row.SecondaryWeightgmorozyd2;

                paramsToStore[82] = new SqlParameter("@SecondaryConstructionEPIPPIorWPICPI", SqlDbType.VarChar);
                paramsToStore[82].Value = row.SecondaryConstructionEPIPPIorWPICPI;

                paramsToStore[83] = new SqlParameter("@SecondaryMaterialArticleNo", SqlDbType.VarChar);
                paramsToStore[83].Value = row.SecondaryMaterialArticleNo;

                paramsToStore[84] = new SqlParameter("@FillWeightgmorozyd", SqlDbType.VarChar);
                paramsToStore[84].Value = row.FillWeightgmorozyd;

                paramsToStore[85] = new SqlParameter("@TrimArticleSupplier", SqlDbType.VarChar);
                paramsToStore[85].Value = row.TrimArticleSupplier;

                paramsToStore[86] = new SqlParameter("@CareInstruction", SqlDbType.VarChar);
                paramsToStore[86].Value = row.CareInstruction;

                paramsToStore[87] = new SqlParameter("@LeatherNatural", SqlDbType.VarChar);
                paramsToStore[87].Value = row.LeatherNatural;

                paramsToStore[88] = new SqlParameter("@RequiresAdditionalTestingtoConfirmPerformanceClaims", SqlDbType.VarChar);
                paramsToStore[88].Value = row.RequiresAdditionalTestingtoConfirmPerformanceClaims;

                paramsToStore[89] = new SqlParameter("@RequiresAdditionalTestingtoConfirmPerformanceClaims_Test", SqlDbType.VarChar);
                paramsToStore[89].Value = row.RequiresAdditionalTestingtoConfirmPerformanceClaims_Test;

                paramsToStore[90] = new SqlParameter("@LoginName", SqlDbType.VarChar);
                paramsToStore[90].Value = LoginName;

                paramsToStore[91] = new SqlParameter("@TESTREQUIRED3", SqlDbType.VarChar);
                paramsToStore[91].Value = row.TESTREQUIRED3;
                //
                paramsToStore[92] = new SqlParameter("@FabricType", SqlDbType.VarChar);
                paramsToStore[92].Value = row.FabricType;


                paramsToStore[93] = new SqlParameter("@SecondaryFabricType", SqlDbType.VarChar);
                paramsToStore[93].Value = row.SecondaryFabricType;

                paramsToStore[94] = new SqlParameter("@LiningMaterialArticleNo", SqlDbType.VarChar);
                paramsToStore[94].Value = row.LiningMaterialArticleNo;

                paramsToStore[95] = new SqlParameter("@ENDUSE", SqlDbType.VarChar);
                paramsToStore[95].Value = row.ENDUSE;

                paramsToStore[96] = new SqlParameter("@WashType_text", SqlDbType.VarChar);
                paramsToStore[96].Value = row.WashType_text;
                
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.StoredProcedure
                    , "Sp_TestRequest_Insert", paramsToStore).ToString();
            }
        }
        catch (Exception e)
        {
            string error = "insert into ol_tblTestRequest_Log(DTTM,Compcode,Msg,ReportType,UserName) values(GETDATE(),'" + CompCode + "','" + e.Message + "','" + Report_Type + "','" + LoginName + "')";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, error);

        }

        return RequestNo;
    }
    [WebMethod]
    public static List<Dictionary<string, object>> BindSearch(string Compcode, string ReqestNo, string StyleNo, string ReportType)
    {
        string str = String.Empty;
        DataTable dt = new DataTable();
        //str = " Select top 50 T.Request_No,Convert(varchar(20),T.Request_dt,106) Request_dt, B.Alias Buyer,S.STYLENO ,T.Key_Number ";
        //str += " from ol_tblTestRequest T ";
        //str += " left join PTY_MT B on T.BuyerID = B.Id ";
        //str += "   left join STYLE S on T.StyleID = S.id ";
        //str += "   where T.Report_Type = '" + ReportType + "' and  T.Compcode = '" + Compcode + "'";
        //str += "     and (S.STYLENO Like '%" + StyleNo + "%' OR ''='" + StyleNo + "') ";
        //str += "     and (T.Request_No Like '%" + ReqestNo + "%' OR ''='" + ReqestNo + "') ";


        str = "  Select Stuff((Select ',' + STYLENO  from STYLE where ";
        str += "  id in (Select item from dbo.Split(ol_tblTestRequest.StyleID,',')) For xml path('')),1,1,'') STYLENO, ";
        str += " Request_No,Convert(varchar(20),Request_dt,106) Request_dt, B.Alias Buyer,Key_Number ";
        str += "   from ol_tblTestRequest";
        str += " left join PTY_MT B on ol_tblTestRequest.BuyerID = B.Id ";
        str += " where ol_tblTestRequest.compcode ='" + Compcode + "' ";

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

                i = 0;
                dtUniqRecords = new DataTable();
                dtUniqRecords = dt.DefaultView.ToTable(true, "Division");
                foreach (DataRow dtrow in dtUniqRecords.Rows)
                {
                    i++;
                    if (dtrow["Division"].ToString() != "")
                    {
                        if (dtUniqRecords.Rows.Count == i)
                            _testingClass.Division += dtrow["Division"].ToString();
                        else
                            _testingClass.Division += dtrow["Division"].ToString() + ", ";
                    }
                }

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

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Testing_Class[] BindDetail(string Request_No)
    {
        DataTable dt = new DataTable();
        List<Testing_Class> details = new List<Testing_Class>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = " Select Convert(varchar(20),T.Request_dt,106) Requestdt,Convert(varchar(20),T.DateofManufacture,106) DOM ";
            str += " ,Convert(varchar(20),T.DUE_DATE,106) DUEDATE ,T.* ";
            str += " from ol_tblTestRequest T ";
            str += " where T.Request_No='" + Request_No + "' ";

            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    Testing_Class _testingClass = new Testing_Class();
                    _testingClass.Request_No = dtrow["Request_No"].ToString();
                    _testingClass.Request_dt = dtrow["Requestdt"].ToString();

                    _testingClass.Buyer = dtrow["BuyerID"].ToString();
                    _testingClass.Style = dtrow["StyleID"].ToString();
                    _testingClass.KeyNo = dtrow["Key_Number"].ToString();
                    _testingClass.Brand = dtrow["Brand"].ToString();

                    _testingClass.ServiceRequired = dtrow["Service_Required"].ToString();

                    _testingClass.Season = dtrow["Season"].ToString();
                    _testingClass.Fabric_Supplier = dtrow["Fabric_Supplier"].ToString();

                    _testingClass.Fabric_Supplier = dtrow["Fabric_Supplier"].ToString();
                    _testingClass.SUPPLIER_COUNTRY = dtrow["SUPPLIER_COUNTRY"].ToString();
                    _testingClass.SUPPLIER_EMAIL = dtrow["SUPPLIER_EMAIL"].ToString();
                    _testingClass.SUPPLIER_ADDRESS = dtrow["SUPPLIER_ADDRESS"].ToString();


                    _testingClass.Vendor_Information = dtrow["Vendor_Information"].ToString();
                    _testingClass.VendorName = dtrow["Vendor_Name"].ToString();
                    _testingClass.VENDOR_EMAIL = dtrow["VENDOR_EMAIL"].ToString();
                    _testingClass.VENDOR_ADDRESS = dtrow["VENDOR_ADDRESS"].ToString();
                    _testingClass.VENDOR_PHONE = dtrow["VENDOR_PHONE"].ToString();
                    _testingClass.VENDOR_COUNTRY = dtrow["VENDOR_COUNTRY"].ToString();

                    _testingClass.AGENT_Yes_No = dtrow["AGENT_Yes_No"].ToString();
                    _testingClass.AGENT_IMPORTER_OF_RECORD = dtrow["AGENT_IMPORTER_OF_RECORD"].ToString();
                    _testingClass.AgentName = dtrow["Agent_Name"].ToString();
                    _testingClass.AGENT_EMAIL = dtrow["AGENT_EMAIL"].ToString();
                    _testingClass.AGENT_PHONE = dtrow["VENDOR_PHONE"].ToString();
                    _testingClass.AGENT_ADDRESS = dtrow["AGENT_ADDRESS"].ToString();
                    _testingClass.AGENT_COUNTRY = dtrow["AGENT_COUNTRY"].ToString();


                    _testingClass.Bill_Invoice_To = dtrow["Bill_Invoice_To"].ToString();
                    _testingClass.Testing_for_Nominated = dtrow["Testing_for_Nominated"].ToString();
                    _testingClass.TESTREQUIRED1 = dtrow["TESTREQUIRED1"].ToString();
                    _testingClass.TESTREQUIRED2 = dtrow["TESTREQUIRED2"].ToString();
                    _testingClass.TESTREQUIRED2_Text1 = dtrow["TESTREQUIRED2_Text1"].ToString();
                    _testingClass.REFERENCEORIGINAL = dtrow["REFERENCEORIGINAL"].ToString();
                    _testingClass.Trims = dtrow["TRIMS"].ToString();
                    _testingClass.TRIM_ARTCILE = dtrow["TRIM_ARTCILE"].ToString();
                    _testingClass.TRIM_DESCRIPTION = dtrow["TRIM_DESCRIPTION"].ToString();
                    _testingClass.Color = dtrow["Colour"].ToString();


                    _testingClass.Fiber_Content = dtrow["Fiber_Content"].ToString();
                    _testingClass.MATERIAL_CONTENT = dtrow["MATERIAL_CONTENT"].ToString();
                    _testingClass.YARN_SIZE = dtrow["YARN_SIZE"].ToString();
                    _testingClass.Fabric_Weight = dtrow["Fabric_Weight"].ToString();
                    _testingClass.LENGTH = dtrow["LENGTH"].ToString();
                    _testingClass.THICKNESS = dtrow["THICKNESS"].ToString();
                    _testingClass.PLASTICS = dtrow["PLASTICS"].ToString();
                    _testingClass.PAINTS = dtrow["PAINTS"].ToString();
                    _testingClass.Additional_Trim_Information = dtrow["Additional_Trim_Information"].ToString();
                    _testingClass.SECONDARY_STYLE = dtrow["SECONDARY_STYLE"].ToString();
                    _testingClass.Sample_Desc = dtrow["Sample_Desc"].ToString();
                    _testingClass.DEPT_NO = dtrow["DEPT_NO"].ToString();


                    _testingClass.Country_of_Origin = dtrow["Country_of_Origin"].ToString();
                    _testingClass.SOURCING_MANAGER = dtrow["SOURCING_MANAGER"].ToString();
                    _testingClass.BRAND_MANAGER = dtrow["BRAND_MANAGER"].ToString();
                    _testingClass.TECHNICAL_MANAGER = dtrow["TECHNICAL_MANAGER"].ToString();
                    _testingClass.RetestFailure1 = dtrow["RetestFailure1"].ToString();
                    _testingClass.RetestFailure2 = dtrow["RetestFailure2"].ToString();
                    _testingClass.RetestFailure3 = dtrow["RetestFailure3"].ToString();
                    _testingClass.Correction1 = dtrow["Correction1"].ToString();
                    _testingClass.Correction2 = dtrow["Correction2"].ToString();
                    _testingClass.Correction3 = dtrow["Correction3"].ToString();
                    _testingClass.ADDITIONAL_NOTES = dtrow["ADDITIONAL_NOTES"].ToString();
                    _testingClass.SubmitterRecpt = dtrow["Submitter_Recipients"].ToString();
                    _testingClass.SubmitterEmail = dtrow["Submitter_Email"].ToString();
                    _testingClass.Submitter_Phone = dtrow["Submitter_Phone"].ToString();
                    _testingClass.REPORT_DELIVERY_SERVICES = dtrow["REPORT_DELIVERY_SERVICES"].ToString();
                    _testingClass.Return_Remained_Sample = dtrow["Return_Remained_Sample"].ToString();
                    _testingClass.SubmittedBy = dtrow["SubmittedBy"].ToString();

                    _testingClass.GarmentProductCategory = dtrow["GarmentProductCategory"].ToString();

                    _testingClass.DateofManufacture = dtrow["DOM"].ToString();
                    _testingClass.PrimaryMaterialArticleNo = dtrow["PrimaryMaterialArticleNo"].ToString();
                    _testingClass.PrimaryConstructionEPIPPIorWPICPI = dtrow["PrimaryConstructionEPIPPIorWPICPI"].ToString();
                    _testingClass.PrimaryFabricationknitwovenetc = dtrow["PrimaryFabricationknitwovenetc"].ToString();
                    _testingClass.LiningFiberFabricationknitwovenetc = dtrow["LiningFiberFabricationknitwovenetc"].ToString();
                    _testingClass.LiningFabricType1x1Ribjerseyetc = dtrow["LiningFabricType1x1Ribjerseyetc"].ToString();
                    _testingClass.LiningFabricWeightgmorozyd = dtrow["LiningFabricWeightgmorozyd"].ToString();
                    _testingClass.LiningFabricConstructionEPIPPIorWPICPI = dtrow["LiningFabricConstructionEPIPPIorWPICPI"].ToString();
                    _testingClass.SecondaryFiberContent = dtrow["SecondaryFiberContent"].ToString();
                    _testingClass.SecondaryFabricationknitwovenetc = dtrow["SecondaryFabricationknitwovenetc"].ToString();
                    _testingClass.SecondaryWeightgmorozyd2 = dtrow["SecondaryWeightgmorozyd2"].ToString();
                    _testingClass.SecondaryConstructionEPIPPIorWPICPI = dtrow["SecondaryConstructionEPIPPIorWPICPI"].ToString();
                    _testingClass.SecondaryMaterialArticleNo = dtrow["SecondaryMaterialArticleNo"].ToString();
                    _testingClass.FillWeightgmorozyd = dtrow["FillWeightgmorozyd"].ToString();
                    _testingClass.TrimArticleSupplier = dtrow["TrimArticleSupplier"].ToString();
                    _testingClass.CareInstruction = dtrow["CareInstruction"].ToString();
                    _testingClass.LeatherNatural = dtrow["LeatherNatural"].ToString();
                    _testingClass.RequiresAdditionalTestingtoConfirmPerformanceClaims = dtrow["RequiresAdditionalTestingtoConfirmPerformanceClaims"].ToString();

                    _testingClass.RequiresAdditionalTestingtoConfirmPerformanceClaims_Test = dtrow["RequiresAdditionalTestingtoConfirmPerformanceClaims_Test"].ToString();

                    _testingClass.TESTREQUIRED3 = dtrow["TESTREQUIRED3"].ToString();
                    _testingClass.LiningMaterialArticleNo = dtrow["LiningMaterialArticleNo"].ToString();
                    _testingClass.SecondaryFabricType = dtrow["SecondaryFabricType"].ToString();
                    _testingClass.FabricType = dtrow["FabricType"].ToString();
                    _testingClass.ENDUSE = dtrow["ENDUSE"].ToString();

                    _testingClass.SUPPLIER_PHONE = dtrow["SUPPLIER_PHONE"].ToString();
                    _testingClass.WashType_text = dtrow["WashType_text"].ToString();

                    details.Add(_testingClass);

                }
            }
        }
        return details.ToArray();
    }
    #region Generate Request No
    [WebMethod]
    public static string GenerateRequestNo(string CompCode, string Date)
    {
        string str = String.Empty;
        string NewGRNNO = String.Empty;
        str = "Select dbo.[OL_GenrateLabTestingRequest]('" + CompCode + "','" + Date + "')";
        NewGRNNO = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();
        return NewGRNNO;

        //string str = String.Empty;
        //string NewGRNNO = String.Empty;
        //str = "Select dbo.[OL_GenrateTestingRequest]('" + CompCode + "','" + Date + "')";
        //NewGRNNO = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();
        //return NewGRNNO;
    }
    #endregion
    public class Testing_Class
    {
        public string StyleNo { get; set; }
        public string Request_No { get; set; }
        public string Request_dt { get; set; }
        public string Buyer { get; set; }
        public string Style { get; set; }
        public string KeyNo { get; set; }
        public string Brand { get; set; }
        public string Division { get; set; }
        public string ServiceRequired { get; set; }
        public string ReturnSample { get; set; }
        public string SubmitterRecpt { get; set; }
        public string SubmitterEmail { get; set; }
        public string SubmitterAdd1 { get; set; }
        public string SubmitterAdd2 { get; set; }
        public string SubmitterTelephone { get; set; }
        public string SubmitterFax { get; set; }

        public string Invoice_To_YesNo { get; set; }
        public string Invoice_Company { get; set; }
        public string Invoice_Email { get; set; }
        public string Invoice_Contact_Person { get; set; }
        public string Invoice_Add { get; set; }
        public string Invoice_Tel { get; set; }
        public string Invoice_Fax { get; set; }
        public string FactoryName { get; set; }

        public string Factory_ID { get; set; }
        public string VendorName { get; set; }
        public string Vendor_ID { get; set; }
        public string AgentName { get; set; }
        public string Agent_ID { get; set; }
        public string Sample_Desc { get; set; }
        public string Fabric_Supplier { get; set; }
        public string Fiber_Content { get; set; }
        public string Fabric_ID { get; set; }
        public string Color { get; set; }
        public string Fabric_Weight { get; set; }
        public string Color_Of_Origin { get; set; }
        public string Thread_Count { get; set; }
        public string Care_Code { get; set; }

        public string FINISHING { get; set; }
        public string Material_Type { get; set; }
        public string Department { get; set; }
        public string Season { get; set; }
        public string PurchaseOrder { get; set; }
        public string ENDUSE { get; set; }
        public string EndUseOther { get; set; }
        public string EndUseOtherText { get; set; }
        public string Trims { get; set; }
        public string Labels { get; set; }
        public string Testing_Conducted { get; set; }
        public string Testing_Conducted_1 { get; set; }
        public string Testing_Conducted_1_ReportNo { get; set; }
        public string Testing_Conducted_2 { get; set; }
        public string Testing_Conducted_2_ReportNo { get; set; }
        public string Testing_Conducted_3 { get; set; }
        public string Testing_Conducted_3_ReportNo { get; set; }

        public string Testing_Conducted_4 { get; set; }
        public string Testing_Conducted_4_ReportNo { get; set; }
        public string Testing_Conducted_5 { get; set; }
        public string Testing_Conducted_5_ReportNo { get; set; }
        public string Testing_Conducted_6 { get; set; }
        public string Testing_Conducted_6_ReportNo { get; set; }
        public string Fabric_Garment_Testing { get; set; }
        public string DCom_Exclusive { get; set; }

        public string Recommend_Care_Instruction { get; set; }
        public string Full_Package_Trim_Testing { get; set; }
        public string Full_Package_Label_Testing { get; set; }
        public string Retest_Specify_Tests { get; set; }
        public string Retest_Specify_Tests_remark { get; set; }
        public string Retest_Specify_Tests_ReportNo { get; set; }
        public string Other_Tests_Special_Instruction { get; set; }
        public string Other_Tests_Special_Instruction_Remark { get; set; }
        public string Certified_Lab_Package_1 { get; set; }
        public string Certified_Lab_Package_2 { get; set; }

        public string CARE_METHOD { get; set; }
        public string TEST_REQUEST { get; set; }
        public string VENDOR_CONTACT { get; set; }
        public string VENDOR_PHONE { get; set; }
        public string VENDOR_ADDRESS { get; set; }
        public string AGENT_CONTACT { get; set; }
        public string AGENT_PHONE { get; set; }
        public string AGENT_ADDRESS { get; set; }
        public string J_JILL_CONTACT { get; set; }
        public string LAB_NO { get; set; }
        public string DATE_IN { get; set; }
        public string DUE_DATE { get; set; }
        public string FABRIC_FINISH { get; set; }
        public string GARMENT_FINISH { get; set; }
        public string DYE_TYPE { get; set; }
        public string DYE_PRINT_METHOD { get; set; }
        public string YARN_SIZE { get; set; }
        public string CONTRACT_WEIGHT { get; set; }
        public string MILL { get; set; }
        public string FIBER_CONTENT_LINING { get; set; }
        public string FIBER_CONTENT_TRIM { get; set; }
        public string ARTICLE_QUALITY { get; set; }
        public string VENDOR_EMAIL { get; set; }
        public string AGENT_EMAIL { get; set; }
        public string Testing_Conducted_7 { get; set; }
        public string Testing_Conducted_7_ReportNo { get; set; }
        public string Testing_Conducted_8 { get; set; }
        public string Testing_Conducted_8_ReportNo { get; set; }
        public string Garment_Country_of_Origin { get; set; }

        //J.CREW
        public string Test_in_AccordanceCheck { get; set; }
        public string Test_in_AccordanceNo { get; set; }
        public string Test_in_Accordance_dt { get; set; }
        public string Quotation_requested_Prior { get; set; }
        public string Category { get; set; }
        public string SubCategory { get; set; }
        public string Stage { get; set; }
        public string Bulk_Before_Wash_Denim { get; set; }
        public string Product_Line { get; set; }
        public string Invoice_City { get; set; }
        public string Invoice_Zip { get; set; }
        public string Invoice_State { get; set; }
        public string Manufacturer { get; set; }
        public string Contains_Non_Textile_Parts { get; set; }
        public string Contains_Non_Textile_Parts_PartyName { get; set; }
        public string Contains_Non_Textile_Parts_Material { get; set; }
        public string ShipmentDate { get; set; }
        public string Submitted_Care_Label { get; set; }
        public string WashType { get; set; }
        public string WashType_text { get; set; }
        public string SpecialClaims { get; set; }
        public string FabricType { get; set; }
        public string TestPackageToBeConduct_Accessories { get; set; }
        public string TestPackageToBeConduct { get; set; }
        public string SubmittedJCrewCareInstruction { get; set; }
        public string SubmittedJCrewCareInstruction_Other { get; set; }
        public string Testing_Conducted_Other { get; set; }
        public string Testing_Conducted_SpecialInstruction { get; set; }

        public string REPORT_EXTENSION_APPLICATION_NO { get; set; }
        public string REPORT_EXTENSION_APPLICATION { get; set; }

        public string Submitter_Phone { get; set; }
        public string Submitter_Chinese_Address { get; set; }

        public string Special_Claims_Text { get; set; }
        public string Testing_ToBe_Conduct_Colorfastness { get; set; }
        public string Testing_ToBe_Conduct_Laundering { get; set; }
        public string Testing_ToBe_Conduct_FiberComposition { get; set; }
        public string Testing_ToBe_Conduct_Flammability { get; set; }
        public string Testing_ToBe_Conduct_Construction { get; set; }
        public string Testing_ToBe_Conduct_Strength { get; set; }
        public string Testing_ToBe_Conduct_Analytical { get; set; }
        public string Testing_ToBe_Conduct_Miscellaneous { get; set; }
        public string TEST_PACKAGE_TOBE_CONDUCTED_REPORTNO { get; set; }
        public string TEST_PACKAGE_TOBE_CONDUCTED_OTHERTEST { get; set; }

        //New Added Field
        public string Color1 { get; set; }
        public string Color2 { get; set; }
        public string Color3 { get; set; }
        public string Color4 { get; set; }
        public string Color5 { get; set; }
        public string Color6 { get; set; }
        public string FabricFinishing { get; set; }
        public string FabricDyed { get; set; }
        public string PanelSurface { get; set; }
        public string PanelSurfaceOther { get; set; }
        public string Tech_Pack { get; set; }
        public string Other_Fabric { get; set; }
        public string Key_Item { get; set; }
        public string Fabric_Width { get; set; }
        public string LAXLabel { get; set; }

        public string TESTREQUIRED1 { get; set; }
        public string TESTREQUIRED1_Text1 { get; set; }
        public string TESTREQUIRED1_Text2 { get; set; }
        public string TESTREQUIRED1_Text3 { get; set; }
        public string TESTREQUIRED1_Text4 { get; set; }
        public string TESTREQUIRED1_Text5 { get; set; }
        public string TESTREQUIRED1_Text6 { get; set; }
        public string TESTREQUIRED1_Text7 { get; set; }
        public string TESTREQUIRED1_Text8 { get; set; }
        public string TESTREQUIRED2 { get; set; }
        public string TESTREQUIRED2_Text1 { get; set; }
        public string TESTREQUIRED2_Text2 { get; set; }
        public string TESTREQUIRED2_Text3 { get; set; }
        public string TESTREQUIRED2_Text4 { get; set; }
        public string TESTREQUIRED2_Text5 { get; set; }
        public string TESTREQUIRED2_Text6 { get; set; }
        public string TESTREQUIRED2_Text7 { get; set; }
        public string Comments_Special_Instructions { get; set; }
        public string Fabric_GARMENTS { get; set; }

        public string MATERIAL_CONTENT { get; set; }
        public string VENDOR_FAX { get; set; }
        public string VENDOR_MOBILE { get; set; }
        public string SUPPLIER_COUNTRY { get; set; }
        public string SUPPLIER_EMAIL { get; set; }
        public string SUPPLIER_ADDRESS { get; set; }
        public string SUPPLIER_PHONE { get; set; }
        public string Dye_Type_Other { get; set; }
        public string Vendor_Information { get; set; }
        public string AGENT_IMPORTER_OF_RECORD { get; set; }
        public string AGENT_COUNTRY { get; set; }
        public string Bill_Invoice_To { get; set; }
        public string Testing_for_Nominated { get; set; }
        public string TESTREQUIRED2_Text9 { get; set; }
        public string TESTREQUIRED2_Text8 { get; set; }
        public string TRIM_ARTCILE { get; set; }
        public string TRIM_DESCRIPTION { get; set; }
        public string LENGTH { get; set; }
        public string THICKNESS { get; set; }
        public string PLASTICS { get; set; }
        public string PAINTS { get; set; }
        public string SECONDARY_STYLE { get; set; }
        public string DEPT_NO { get; set; }
        public string SOURCING_MANAGER { get; set; }
        public string BRAND_MANAGER { get; set; }
        public string RetestFailure1 { get; set; }
        public string RetestFailure2 { get; set; }
        public string Correction1 { get; set; }
        public string Correction2 { get; set; }
        public string Correction3 { get; set; }
        public string ADDITIONAL_NOTES { get; set; }
        public string AGENT_Yes_No { get; set; }
        public string VENDOR_COUNTRY { get; set; }
        public string Return_Remained_Sample { get; set; }
        public string REFERENCEORIGINAL { get; set; }

        public string Additional_Trim_Information { get; set; }
        public string Country_of_Origin { get; set; }
        public string TECHNICAL_MANAGER { get; set; }
        public string RetestFailure3 { get; set; }
        public string REPORT_DELIVERY_SERVICES { get; set; }
        public string SubmittedBy { get; set; }

        //25-05-2019
        public string TESTREQUIRED3 { get; set; }
        public string GarmentProductCategory { get; set; }
        public string DateofManufacture { get; set; }
        public string PrimaryMaterialArticleNo { get; set; }
        public string PrimaryConstructionEPIPPIorWPICPI { get; set; }

        public string PrimaryFabricationknitwovenetc { get; set; }
        public string LiningFiberFabricationknitwovenetc { get; set; }
        public string LiningFabricType1x1Ribjerseyetc { get; set; }
        public string LiningFabricWeightgmorozyd { get; set; }

        public string LiningFabricConstructionEPIPPIorWPICPI { get; set; }
        public string SecondaryFiberContent { get; set; }
        public string SecondaryFabricationknitwovenetc { get; set; }
        public string SecondaryWeightgmorozyd2 { get; set; }
        public string SecondaryConstructionEPIPPIorWPICPI { get; set; }


        public string SecondaryMaterialArticleNo { get; set; }
        public string FillWeightgmorozyd { get; set; }
        public string TrimArticleSupplier { get; set; }
        public string CareInstruction { get; set; }
        public string LeatherNatural { get; set; }
        public string RequiresAdditionalTestingtoConfirmPerformanceClaims { get; set; }
        public string RequiresAdditionalTestingtoConfirmPerformanceClaims_Test { get; set; }
        public string SecondaryFabricType { get; set; }
        public string LiningMaterialArticleNo { get; set; }

    }

}