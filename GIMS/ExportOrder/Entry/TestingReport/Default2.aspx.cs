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

public partial class ExportOrder_Entry_TestingReport_Default2 : System.Web.UI.Page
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

            foreach (Testing_Class row in testing_Class.ToList())
            {
                SqlParameter[] paramsToStore = new SqlParameter[94];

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

                paramsToStore[9] = new SqlParameter("@ReturnSample", SqlDbType.VarChar);
                paramsToStore[9].Value = row.ReturnSample;

                paramsToStore[10] = new SqlParameter("@SubmitterRecpt", SqlDbType.VarChar);
                paramsToStore[10].Value = row.SubmitterRecpt;

                paramsToStore[11] = new SqlParameter("@SubmitterEmail", SqlDbType.VarChar);
                paramsToStore[11].Value = row.SubmitterEmail;

                paramsToStore[12] = new SqlParameter("@SubmitterAdd1", SqlDbType.VarChar);
                paramsToStore[12].Value = row.SubmitterAdd1;

                paramsToStore[13] = new SqlParameter("@SubmitterAdd2", SqlDbType.VarChar);
                paramsToStore[13].Value = row.SubmitterAdd2;

                paramsToStore[14] = new SqlParameter("@SubmitterTelephone", SqlDbType.VarChar);
                paramsToStore[14].Value = row.SubmitterTelephone;

                paramsToStore[15] = new SqlParameter("@SubmitterFax", SqlDbType.VarChar);
                paramsToStore[15].Value = row.SubmitterFax;

                paramsToStore[16] = new SqlParameter("@Invoice_Company", SqlDbType.VarChar);
                paramsToStore[16].Value = row.Invoice_Company;

                paramsToStore[17] = new SqlParameter("@Invoice_Email", SqlDbType.VarChar);
                paramsToStore[17].Value = row.Invoice_Email;

                paramsToStore[18] = new SqlParameter("@Invoice_Contact_Person", SqlDbType.VarChar);
                paramsToStore[18].Value = row.Invoice_Contact_Person;

                paramsToStore[19] = new SqlParameter("@Invoice_Add", SqlDbType.VarChar);
                paramsToStore[19].Value = row.Invoice_Add;

                paramsToStore[20] = new SqlParameter("@Invoice_Tel", SqlDbType.VarChar);
                paramsToStore[20].Value = row.Invoice_Tel;

                paramsToStore[21] = new SqlParameter("@Invoice_Fax", SqlDbType.VarChar);
                paramsToStore[21].Value = row.Invoice_Fax;

                paramsToStore[22] = new SqlParameter("@FactoryName", SqlDbType.VarChar);
                paramsToStore[22].Value = row.FactoryName;

                paramsToStore[23] = new SqlParameter("@Factory_ID", SqlDbType.VarChar);
                paramsToStore[23].Value = row.Factory_ID;

                paramsToStore[24] = new SqlParameter("@VendorName", SqlDbType.VarChar);
                paramsToStore[24].Value = row.VendorName;

                paramsToStore[25] = new SqlParameter("@Vendor_ID", SqlDbType.VarChar);
                paramsToStore[25].Value = row.Vendor_ID;

                paramsToStore[26] = new SqlParameter("@AgentName", SqlDbType.VarChar);
                paramsToStore[26].Value = row.AgentName;

                paramsToStore[27] = new SqlParameter("@Agent_ID", SqlDbType.VarChar);
                paramsToStore[27].Value = row.Agent_ID;

                paramsToStore[28] = new SqlParameter("@ENDUSE", SqlDbType.VarChar);
                paramsToStore[28].Value = row.ENDUSE;

                paramsToStore[29] = new SqlParameter("@Color1", SqlDbType.VarChar);
                paramsToStore[29].Value = row.Color1;

                paramsToStore[30] = new SqlParameter("@Color2", SqlDbType.VarChar);
                paramsToStore[30].Value = row.Color2;

                paramsToStore[31] = new SqlParameter("@Color3", SqlDbType.VarChar);
                paramsToStore[31].Value = row.Color3;

                paramsToStore[32] = new SqlParameter("@Color4", SqlDbType.VarChar);
                paramsToStore[32].Value = row.Color4;

                paramsToStore[33] = new SqlParameter("@Color5", SqlDbType.VarChar);
                paramsToStore[33].Value = row.Color5;

                paramsToStore[34] = new SqlParameter("@Color6", SqlDbType.VarChar);
                paramsToStore[34].Value = row.Color6;

                paramsToStore[35] = new SqlParameter("@FabricFinishing", SqlDbType.VarChar);
                paramsToStore[35].Value = row.FabricFinishing;

                paramsToStore[36] = new SqlParameter("@FabricDyed", SqlDbType.VarChar);
                paramsToStore[36].Value = row.FabricDyed;

                paramsToStore[37] = new SqlParameter("@DYE_TYPE", SqlDbType.VarChar);
                paramsToStore[37].Value = row.DYE_TYPE;

                paramsToStore[38] = new SqlParameter("@SpecialClaims", SqlDbType.VarChar);
                paramsToStore[38].Value = row.SpecialClaims;

                paramsToStore[39] = new SqlParameter("@GARMENT_FINISH", SqlDbType.VarChar);
                paramsToStore[39].Value = row.GARMENT_FINISH;

                paramsToStore[40] = new SqlParameter("@PanelSurface", SqlDbType.VarChar);
                paramsToStore[40].Value = row.PanelSurface;

                paramsToStore[41] = new SqlParameter("@PanelSurfaceOther", SqlDbType.VarChar);
                paramsToStore[41].Value = row.PanelSurfaceOther;

                paramsToStore[42] = new SqlParameter("@Fabric_ID", SqlDbType.VarChar);
                paramsToStore[42].Value = row.Fabric_ID;

                paramsToStore[43] = new SqlParameter("@Tech_Pack", SqlDbType.VarChar);
                paramsToStore[43].Value = row.Tech_Pack;

                paramsToStore[44] = new SqlParameter("@Other_Fabric", SqlDbType.VarChar);
                paramsToStore[44].Value = row.Other_Fabric;

                paramsToStore[45] = new SqlParameter("@Key_Item", SqlDbType.VarChar);
                paramsToStore[45].Value = row.Key_Item;

                paramsToStore[46] = new SqlParameter("@Garment_Country_of_Origin", SqlDbType.VarChar);
                paramsToStore[46].Value = row.Garment_Country_of_Origin;

                paramsToStore[47] = new SqlParameter("@Department", SqlDbType.VarChar);
                paramsToStore[47].Value = row.Department;

                paramsToStore[48] = new SqlParameter("@Fiber_Content", SqlDbType.VarChar);
                paramsToStore[48].Value = row.Fiber_Content;

                paramsToStore[49] = new SqlParameter("@FabricType", SqlDbType.VarChar);
                paramsToStore[49].Value = row.FabricType;

                paramsToStore[50] = new SqlParameter("@Fabric_Weight", SqlDbType.VarChar);
                paramsToStore[50].Value = row.Fabric_Weight;

                paramsToStore[51] = new SqlParameter("@Fabric_Width", SqlDbType.VarChar);
                paramsToStore[51].Value = row.Fabric_Width;

                paramsToStore[52] = new SqlParameter("@YARN_SIZE", SqlDbType.VarChar);
                paramsToStore[52].Value = row.YARN_SIZE;

                paramsToStore[53] = new SqlParameter("@Fabric_GARMENTS", SqlDbType.VarChar);
                paramsToStore[53].Value = row.Fabric_GARMENTS;

                paramsToStore[54] = new SqlParameter("@LAXLabel", SqlDbType.VarChar);
                paramsToStore[54].Value = row.LAXLabel;

                paramsToStore[55] = new SqlParameter("@Season", SqlDbType.VarChar);
                paramsToStore[55].Value = row.Season;

                paramsToStore[56] = new SqlParameter("@TESTREQUIRED1", SqlDbType.VarChar);
                paramsToStore[56].Value =  row.TESTREQUIRED1;

                paramsToStore[57] = new SqlParameter("@TESTREQUIRED1_Text1", SqlDbType.VarChar);
                paramsToStore[57].Value = row.TESTREQUIRED1_Text1;

                paramsToStore[58] = new SqlParameter("@TESTREQUIRED1_Text2", SqlDbType.VarChar);
                paramsToStore[58].Value = row.TESTREQUIRED1_Text2;


                paramsToStore[59] = new SqlParameter("@TESTREQUIRED1_Text3", SqlDbType.VarChar);
                paramsToStore[59].Value = row.TESTREQUIRED1_Text3;

                paramsToStore[60] = new SqlParameter("@TESTREQUIRED1_Text4", SqlDbType.VarChar);
                paramsToStore[60].Value = row.TESTREQUIRED1_Text4;

                paramsToStore[61] = new SqlParameter("@TESTREQUIRED1_Text5", SqlDbType.VarChar);
                paramsToStore[61].Value = row.TESTREQUIRED1_Text5;

                paramsToStore[62] = new SqlParameter("@TESTREQUIRED1_Text6", SqlDbType.VarChar);
                paramsToStore[62].Value = row.TESTREQUIRED1_Text6;

                paramsToStore[63] = new SqlParameter("@TESTREQUIRED1_Text7", SqlDbType.VarChar);
                paramsToStore[63].Value = row.TESTREQUIRED1_Text7;

                paramsToStore[64] = new SqlParameter("@TESTREQUIRED1_Text8", SqlDbType.VarChar);
                paramsToStore[64].Value = row.TESTREQUIRED1_Text8;

                paramsToStore[65] = new SqlParameter("@TESTREQUIRED2", SqlDbType.VarChar);
                paramsToStore[65].Value = row.TESTREQUIRED2;

                paramsToStore[66] = new SqlParameter("@TESTREQUIRED2_Text1", SqlDbType.VarChar);
                paramsToStore[66].Value = row.TESTREQUIRED2_Text1;


                paramsToStore[67] = new SqlParameter("@TESTREQUIRED2_Text2", SqlDbType.VarChar);
                paramsToStore[67].Value = row.TESTREQUIRED2_Text2;

                paramsToStore[68] = new SqlParameter("@TESTREQUIRED2_Text3", SqlDbType.VarChar);
                paramsToStore[68].Value = row.TESTREQUIRED2_Text3;

                paramsToStore[69] = new SqlParameter("@TESTREQUIRED2_Text4", SqlDbType.VarChar);
                paramsToStore[69].Value = row.TESTREQUIRED2_Text4;

                paramsToStore[70] = new SqlParameter("@TESTREQUIRED2_Text5", SqlDbType.VarChar);
                paramsToStore[70].Value = row.TESTREQUIRED2_Text5;


                paramsToStore[71] = new SqlParameter("@TESTREQUIRED2_Text6", SqlDbType.VarChar);
                paramsToStore[71].Value = row.TESTREQUIRED2_Text6;

                paramsToStore[72] = new SqlParameter("@TESTREQUIRED2_Text7", SqlDbType.VarChar);
                paramsToStore[72].Value = row.TESTREQUIRED2_Text7;

                paramsToStore[73] = new SqlParameter("@Comments_Special_Instructions", SqlDbType.VarChar);
                paramsToStore[73].Value = row.Comments_Special_Instructions;

                paramsToStore[74] = new SqlParameter("@Report_Type", SqlDbType.VarChar);
                paramsToStore[74].Value = Report_Type;

                paramsToStore[75] = new SqlParameter("@Mode", SqlDbType.Int);
                paramsToStore[75].Value = Mode;

                paramsToStore[76] = new SqlParameter("@ChkAandFoutlet", SqlDbType.Int);
                paramsToStore[76].Value = row.ChkAandFOutlet == "" ? "0" : row.ChkAandFOutlet;

                paramsToStore[77] = new SqlParameter("@ChkANF_or_HCo_US_Test_or_Web_Ex_Order", SqlDbType.Int);
                paramsToStore[77].Value = row.ChkANF_or_HCo_US_Test_or_Web_Ex_Order == "" ? "0" : row.ChkANF_or_HCo_US_Test_or_Web_Ex_Order;

                paramsToStore[78] = new SqlParameter("@Vendor_Mobile", SqlDbType.VarChar);
                paramsToStore[78].Value = row.Vendor_Mobile;

                paramsToStore[79] = new SqlParameter("@Vendor_Fax", SqlDbType.VarChar);
                paramsToStore[79].Value = row.Vendor_Fax;

                paramsToStore[80] = new SqlParameter("@DyeTypeOther", SqlDbType.VarChar);
                paramsToStore[80].Value = row.DyeTypeOther;

                paramsToStore[81] = new SqlParameter("@Special_Claims_Text", SqlDbType.VarChar);
                paramsToStore[81].Value = row.ClaimsOther;


                paramsToStore[82] = new SqlParameter("@Fabric_Supplier", SqlDbType.VarChar);
                paramsToStore[82].Value = row.Fabric_Supplier;
                paramsToStore[83] = new SqlParameter("@Sample_Desc", SqlDbType.VarChar);
                paramsToStore[83].Value = row.Sample_Desc;
                paramsToStore[84] = new SqlParameter("@AGENT_ADDRESS", SqlDbType.VarChar);
                paramsToStore[84].Value = row.AGENT_ADDRESS;
                paramsToStore[85] = new SqlParameter("@AGENT_PHONE", SqlDbType.VarChar);
                paramsToStore[85].Value = row.AGENT_PHONE;
                paramsToStore[86] = new SqlParameter("@AGENT_EMAIL", SqlDbType.VarChar);
                paramsToStore[86].Value = row.AGENT_EMAIL;
                paramsToStore[87] = new SqlParameter("@AGENT_CONTACT", SqlDbType.VarChar);
                paramsToStore[87].Value = row.AGENT_CONTACT;

                paramsToStore[88] = new SqlParameter("@VENDOR_ADDRESS", SqlDbType.VarChar);
                paramsToStore[88].Value = row.VENDOR_ADDRESS;
                paramsToStore[89] = new SqlParameter("@VENDOR_PHONE", SqlDbType.VarChar);
                paramsToStore[89].Value = row.VENDOR_PHONE;
                paramsToStore[90] = new SqlParameter("@VENDOR_EMAIL", SqlDbType.VarChar);
                paramsToStore[90].Value = row.VENDOR_EMAIL;
                paramsToStore[91] = new SqlParameter("@Vendor_Contact", SqlDbType.VarChar);
                paramsToStore[91].Value = row.VENDOR_CONTACT;

                paramsToStore[92] = new SqlParameter("@TESTREQUIRED2_Text8", SqlDbType.VarChar);
                paramsToStore[92].Value = row.TESTREQUIRED2_Text8;
                paramsToStore[93] = new SqlParameter("@TESTREQUIRED2_Text9", SqlDbType.VarChar);
                paramsToStore[93].Value = row.TESTREQUIRED2_Text9;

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
        str += " where ol_tblTestRequest.compcode = '" + Compcode  + "' ";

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


                //foreach (DataRow dtrow in dt.Rows)
                //{
                //    i++;

                //    if (dt.Rows.Count == i)
                //    {
                //        if (!_testingClass.Brand.ToString().Contains(dtrow["brand"].ToString()))
                //            _testingClass.Brand += dtrow["brand"].ToString();
                //        if (!_testingClass.Brand.Contains(dtrow["Division"].ToString()))
                //            _testingClass.Division += dtrow["Division"].ToString();
                //        if (!_testingClass.Brand.Contains(dtrow["season"].ToString()))
                //            _testingClass.Season += dtrow["season"].ToString();
                //    }
                //    else
                //    {
                //        if (!_testingClass.Brand.Contains(dtrow["brand"].ToString()))
                //            _testingClass.Brand += dtrow["brand"].ToString() + ",";
                //        if (!_testingClass.Brand.Contains(dtrow["Division"].ToString()))
                //            _testingClass.Division += dtrow["Division"].ToString() + ",";
                //        if (!_testingClass.Brand.Contains(dtrow["season"].ToString()))
                //            _testingClass.Season += dtrow["season"].ToString() + ",";
                //    }
                //}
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
            string str = " Select Convert(varchar(20),T.Request_dt,106) Requestdt,Convert(varchar(20),T.DATE_IN,106) DATEIN ";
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
                 //   _testingClass.StyleNo = dtrow["STYLENO"].ToString();
                    _testingClass.KeyNo = dtrow["Key_Number"].ToString();
                    _testingClass.Brand = dtrow["Brand"].ToString();
                    _testingClass.Division = dtrow["Division"].ToString();
                    _testingClass.ServiceRequired = dtrow["Service_Required"].ToString();
                    _testingClass.ReturnSample = dtrow["ReturnSample"].ToString();
                    _testingClass.SubmitterRecpt = dtrow["Submitter_Recipients"].ToString();
                    _testingClass.SubmitterEmail = dtrow["Submitter_Email"].ToString();
                    _testingClass.SubmitterAdd1 = dtrow["Submitter_Address_1"].ToString();
                    _testingClass.SubmitterAdd2 = dtrow["Submitter_Address_2"].ToString();
                    _testingClass.SubmitterTelephone = dtrow["Submitter_Telephone"].ToString();
                    _testingClass.SubmitterFax = dtrow["Submitter_Fax"].ToString();

                    _testingClass.Invoice_To_YesNo = dtrow["Invoice_To_YesNo"].ToString();
                    _testingClass.Invoice_Company = dtrow["Invoice_To_CompanyName"].ToString();
                    _testingClass.Invoice_Email = dtrow["Invoice_To_Email"].ToString();
                    _testingClass.Invoice_Contact_Person = dtrow["Invoice_To_ContactPerson"].ToString();
                    _testingClass.Invoice_Add = dtrow["Invoice_To_Address"].ToString();
                    _testingClass.Invoice_Tel = dtrow["Invoice_To_Telephone"].ToString();
                    _testingClass.Invoice_Fax = dtrow["Invoice_To_Fax"].ToString();

                    _testingClass.FactoryName = dtrow["Factory_Name"].ToString();
                    _testingClass.Factory_ID = dtrow["Factory_ID"].ToString();
                    _testingClass.VendorName = dtrow["Vendor_Name"].ToString();
                    _testingClass.Vendor_ID = dtrow["Vendor_ID"].ToString();
                    _testingClass.AgentName = dtrow["Agent_Name"].ToString();
                    _testingClass.Agent_ID = dtrow["Agent_ID"].ToString();
                    _testingClass.Sample_Desc = dtrow["Sample_Desc"].ToString();

                    _testingClass.Fabric_Supplier = dtrow["Fabric_Supplier"].ToString();
                    _testingClass.Fiber_Content = dtrow["Fiber_Content"].ToString();
                    _testingClass.Fabric_ID = dtrow["Fabric_Id"].ToString();
                    _testingClass.Color = dtrow["Colour"].ToString();
                    _testingClass.Fabric_Weight = dtrow["Fabric_Width"].ToString();
                    _testingClass.Color_Of_Origin = dtrow["Country_of_Origin"].ToString();
                    _testingClass.Thread_Count = dtrow["Thread_Count"].ToString();

                    _testingClass.Care_Code = dtrow["Care_Code"].ToString();
                    _testingClass.FINISHING = dtrow["Finishing"].ToString();
                    _testingClass.Material_Type = dtrow["Material_Type"].ToString();
                    _testingClass.Department = dtrow["Department"].ToString();
                    _testingClass.Season = dtrow["Season"].ToString();
                    _testingClass.PurchaseOrder = dtrow["Purchase_Order"].ToString();
                    _testingClass.ENDUSE = dtrow["EndUse"].ToString();
                    _testingClass.EndUseOther = dtrow["EndUseOther"].ToString();
                    _testingClass.EndUseOtherText = dtrow["EndUseOtherText"].ToString();
                    _testingClass.Trims = dtrow["TRIMS"].ToString();
                    _testingClass.Labels = dtrow["Labels"].ToString();
                    _testingClass.Testing_Conducted = dtrow["Testing_Conducted"].ToString();
                    _testingClass.Testing_Conducted_1 = dtrow["Testing_Conducted_1"].ToString();
                    _testingClass.Testing_Conducted_1_ReportNo = dtrow["Testing_Conducted_1_ReportNo"].ToString();
                    _testingClass.Testing_Conducted_2 = dtrow["Testing_Conducted_2"].ToString();
                    _testingClass.Testing_Conducted_2_ReportNo = dtrow["Testing_Conducted_2_ReportNo"].ToString();

                    _testingClass.Testing_Conducted_3 = dtrow["Testing_Conducted_3"].ToString();
                    _testingClass.Testing_Conducted_3_ReportNo = dtrow["Testing_Conducted_3_ReportNo"].ToString();

                    _testingClass.Testing_Conducted_4 = dtrow["Testing_Conducted_4"].ToString();
                    _testingClass.Testing_Conducted_4_ReportNo = dtrow["Testing_Conducted_4_ReportNo"].ToString();
                    _testingClass.Testing_Conducted_5 = dtrow["Testing_Conducted_5"].ToString();
                    _testingClass.Testing_Conducted_5_ReportNo = dtrow["Testing_Conducted_5_ReportNo"].ToString();
                    _testingClass.Testing_Conducted_6 = dtrow["Testing_Conducted_6"].ToString();
                    _testingClass.Testing_Conducted_6_ReportNo = dtrow["Testing_Conducted_6_ReportNo"].ToString();

                    _testingClass.Fabric_Garment_Testing = dtrow["Fabric_Garment_Testing"].ToString();
                    _testingClass.DCom_Exclusive = dtrow["DCom_Exclusive"].ToString();
                    _testingClass.Recommend_Care_Instruction = dtrow["Recommend_Care_Instruction"].ToString();
                    _testingClass.Full_Package_Trim_Testing = dtrow["Full_Package_Trim_Testing"].ToString();
                    _testingClass.Full_Package_Label_Testing = dtrow["Full_Package_Label_Testing"].ToString();

                    _testingClass.Retest_Specify_Tests = dtrow["Retest_Specify_Tests"].ToString();
                    _testingClass.Retest_Specify_Tests_remark = dtrow["Retest_Specify_Tests_remark"].ToString();
                    _testingClass.Retest_Specify_Tests_ReportNo = dtrow["Retest_Specify_Tests_ReportNo"].ToString();
                    _testingClass.Other_Tests_Special_Instruction = dtrow["Other_Tests_Special_Instruction"].ToString();

                    _testingClass.Other_Tests_Special_Instruction_Remark = dtrow["Other_Tests_Special_Instruction_Remark"].ToString();
                    _testingClass.Certified_Lab_Package_1 = dtrow["Certified_Lab_Package_1"].ToString();
                    _testingClass.Certified_Lab_Package_2 = dtrow["Certified_Lab_Package_2"].ToString();

                    _testingClass.CARE_METHOD = dtrow["CARE_METHOD"].ToString();
                    _testingClass.TEST_REQUEST = dtrow["TEST_REQUEST"].ToString();

                    _testingClass.VENDOR_CONTACT = dtrow["VENDOR_CONTACT"].ToString();
                    _testingClass.VENDOR_PHONE = dtrow["VENDOR_PHONE"].ToString();
                    _testingClass.VENDOR_ADDRESS = dtrow["VENDOR_ADDRESS"].ToString();

                    _testingClass.AGENT_CONTACT = dtrow["AGENT_CONTACT"].ToString();
                    _testingClass.AGENT_PHONE = dtrow["AGENT_PHONE"].ToString();
                    _testingClass.AGENT_ADDRESS = dtrow["AGENT_ADDRESS"].ToString();
                    _testingClass.J_JILL_CONTACT = dtrow["J_JILL_CONTACT"].ToString();
                    _testingClass.LAB_NO = dtrow["LAB_NO"].ToString();

                    _testingClass.DATE_IN = dtrow["DATEIN"].ToString();
                    _testingClass.DUE_DATE = dtrow["DUEDATE"].ToString();

                    _testingClass.FABRIC_FINISH = dtrow["FABRIC_FINISH"].ToString();
                    _testingClass.GARMENT_FINISH = dtrow["GARMENT_FINISH"].ToString();
                    _testingClass.DYE_TYPE = dtrow["DYE_TYPE"].ToString();
                    _testingClass.DYE_PRINT_METHOD = dtrow["DYE_PRINT_METHOD"].ToString();
                    _testingClass.YARN_SIZE = dtrow["YARN_SIZE"].ToString();
                    _testingClass.CONTRACT_WEIGHT = dtrow["CONTRACT_WEIGHT"].ToString();
                    _testingClass.MILL = dtrow["MILL"].ToString();
                    _testingClass.FIBER_CONTENT_LINING = dtrow["FIBER_CONTENT_LINING"].ToString();
                    _testingClass.FIBER_CONTENT_TRIM = dtrow["FIBER_CONTENT_TRIM"].ToString();
                    _testingClass.ARTICLE_QUALITY = dtrow["ARTICLE_QUALITY"].ToString();
                    _testingClass.VENDOR_EMAIL = dtrow["VENDOR_EMAIL"].ToString();
                    _testingClass.AGENT_EMAIL = dtrow["AGENT_EMAIL"].ToString();
                    _testingClass.Testing_Conducted_7 = dtrow["Testing_Conducted_7"].ToString();
                    _testingClass.Testing_Conducted_7_ReportNo = dtrow["Testing_Conducted_7_ReportNo"].ToString();
                    _testingClass.Testing_Conducted_8 = dtrow["Testing_Conducted_8"].ToString();
                    _testingClass.Testing_Conducted_8_ReportNo = dtrow["Testing_Conducted_8_ReportNo"].ToString();
                    _testingClass.Garment_Country_of_Origin = dtrow["Garment_Country_of_Origin"].ToString();


                    _testingClass.Test_in_AccordanceCheck = dtrow["Test_in_AccordanceCheck"].ToString();
                    _testingClass.Test_in_AccordanceNo = dtrow["Test_in_AccordanceNo"].ToString();
                    _testingClass.Test_in_Accordance_dt = dtrow["Test_in_Accordance_dt"].ToString();
                    _testingClass.Quotation_requested_Prior = dtrow["Quotation_requested_Prior"].ToString();
                    _testingClass.Category = dtrow["Category"].ToString();
                    _testingClass.SubCategory = dtrow["SubCategory"].ToString();
                    _testingClass.Stage = dtrow["Stage"].ToString();
                    _testingClass.Bulk_Before_Wash_Denim = dtrow["Bulk_Before_Wash_Denim"].ToString();
                    _testingClass.Product_Line = dtrow["Product_Line"].ToString();
                    _testingClass.Invoice_City = dtrow["Invoice_City"].ToString();
                    _testingClass.Invoice_Zip = dtrow["Invoice_Zip"].ToString();
                    _testingClass.Invoice_State = dtrow["Invoice_State"].ToString();
                    _testingClass.Manufacturer = dtrow["Manufacturer"].ToString();
                    _testingClass.Contains_Non_Textile_Parts = dtrow["Contains_Non_Textile_Parts"].ToString();
                    _testingClass.Contains_Non_Textile_Parts_PartyName = dtrow["Contains_Non_Textile_Parts_PartyName"].ToString();
                    _testingClass.Contains_Non_Textile_Parts_Material = dtrow["Contains_Non_Textile_Parts_Material"].ToString();
                    _testingClass.ShipmentDate = dtrow["ShipmentDate"].ToString();
                    _testingClass.Submitted_Care_Label = dtrow["Submitted_Care_Label"].ToString();
                    _testingClass.WashType = dtrow["WashType"].ToString();
                    _testingClass.WashType_text = dtrow["WashType_text"].ToString();
                    _testingClass.SpecialClaims = dtrow["SpecialClaims"].ToString();
                    _testingClass.FabricType = dtrow["FabricType"].ToString();
                    _testingClass.TestPackageToBeConduct = dtrow["TestPackageToBeConduct"].ToString();
                    _testingClass.SubmittedJCrewCareInstruction = dtrow["SubmittedJCrewCareInstruction"].ToString();
                    _testingClass.SubmittedJCrewCareInstruction_Other = dtrow["SubmittedJCrewCareInstruction_Other"].ToString();
                    _testingClass.Testing_Conducted_Other = dtrow["Testing_Conducted_Other"].ToString();
                    _testingClass.Testing_Conducted_SpecialInstruction = dtrow["Testing_Conducted_SpecialInstruction"].ToString();
                    _testingClass.TestPackageToBeConduct_Accessories = dtrow["TestPackageToBeConduct_Accessories"].ToString();
                    _testingClass.REPORT_EXTENSION_APPLICATION_NO = dtrow["REPORT_EXTENSION_APPLICATION_NO"].ToString();
                    _testingClass.REPORT_EXTENSION_APPLICATION = dtrow["REPORT_EXTENSION_APPLICATION"].ToString();

                    _testingClass.Submitter_Chinese_Address = dtrow["Submitter_Chinese_Address"].ToString();
                    _testingClass.Submitter_Phone = dtrow["Submitter_Phone"].ToString();
                    _testingClass.Special_Claims_Text = dtrow["Special_Claims_Text"].ToString();
                    _testingClass.Testing_ToBe_Conduct_Colorfastness = dtrow["Testing_ToBe_Conduct_Colorfastness"].ToString();
                    _testingClass.Testing_ToBe_Conduct_Laundering = dtrow["Testing_ToBe_Conduct_Laundering"].ToString();
                    _testingClass.Testing_ToBe_Conduct_FiberComposition = dtrow["Testing_ToBe_Conduct_FiberComposition"].ToString();
                    _testingClass.Testing_ToBe_Conduct_Flammability = dtrow["Testing_ToBe_Conduct_Flammability"].ToString();
                    _testingClass.Testing_ToBe_Conduct_Construction = dtrow["Testing_ToBe_Conduct_Construction"].ToString();
                    _testingClass.Testing_ToBe_Conduct_Strength = dtrow["Testing_ToBe_Conduct_Strength"].ToString();
                    _testingClass.Testing_ToBe_Conduct_Analytical = dtrow["Testing_ToBe_Conduct_Analytical"].ToString();
                    _testingClass.Testing_ToBe_Conduct_Miscellaneous = dtrow["Testing_ToBe_Conduct_Miscellaneous"].ToString();
                    _testingClass.TEST_PACKAGE_TOBE_CONDUCTED_REPORTNO = dtrow["TEST_PACKAGE_TOBE_CONDUCTED_REPORTNO"].ToString();
                 //   _testingClass.TEST_PACKAGE_TOBE_CONDUCTED_OTHERTEST = dtrow["TEST_PACKAGE_TOBE_CONDUCTED_OTHERTESTs"].ToString();
                    //Sanjay

                    _testingClass.Color1 = dtrow["Color1"].ToString();
                    _testingClass.Color2 = dtrow["Color2"].ToString();
                    _testingClass.Color3 = dtrow["Color3"].ToString();
                    _testingClass.Color4 = dtrow["Color4"].ToString();
                    _testingClass.Color5 = dtrow["Color5"].ToString();
                    _testingClass.Color6 = dtrow["Color6"].ToString();
                    _testingClass.FabricFinishing = dtrow["FabricFinishing"].ToString();
                    _testingClass.FabricDyed = dtrow["FabricDyed"].ToString();
                    _testingClass.PanelSurface = dtrow["PanelSurface"].ToString();
                    _testingClass.PanelSurfaceOther = dtrow["PanelSurfaceOther"].ToString();
                    _testingClass.Tech_Pack = dtrow["Tech_Pack"].ToString();
                    _testingClass.Other_Fabric = dtrow["Other_Fabric"].ToString();
                    _testingClass.Key_Item = dtrow["Key_Item"].ToString();
                    _testingClass.LAXLabel = dtrow["LAXLabel"].ToString();
                    _testingClass.TESTREQUIRED1 = dtrow["TESTREQUIRED1"].ToString();
                    _testingClass.TESTREQUIRED1_Text1 = dtrow["TESTREQUIRED1_Text1"].ToString();
                    _testingClass.TESTREQUIRED1_Text2 = dtrow["TESTREQUIRED1_Text2"].ToString();
                    _testingClass.TESTREQUIRED1_Text3 = dtrow["TESTREQUIRED1_Text3"].ToString();
                    _testingClass.TESTREQUIRED1_Text4 = dtrow["TESTREQUIRED1_Text4"].ToString();
                    _testingClass.TESTREQUIRED1_Text5 = dtrow["TESTREQUIRED1_Text5"].ToString();
                    _testingClass.TESTREQUIRED1_Text6 = dtrow["TESTREQUIRED1_Text6"].ToString();
                    _testingClass.TESTREQUIRED1_Text7 = dtrow["TESTREQUIRED1_Text7"].ToString();
                    _testingClass.TESTREQUIRED1_Text8 = dtrow["TESTREQUIRED1_Text8"].ToString();
                    _testingClass.TESTREQUIRED2 = dtrow["TESTREQUIRED2"].ToString();
                    _testingClass.TESTREQUIRED2_Text1 = dtrow["TESTREQUIRED2_Text1"].ToString();
                    _testingClass.TESTREQUIRED2_Text2 = dtrow["TESTREQUIRED2_Text2"].ToString();
                    _testingClass.TESTREQUIRED2_Text3 = dtrow["TESTREQUIRED2_Text3"].ToString();
                    _testingClass.TESTREQUIRED2_Text4 = dtrow["TESTREQUIRED2_Text4"].ToString();
                    _testingClass.TESTREQUIRED2_Text5 = dtrow["TESTREQUIRED2_Text5"].ToString();
                    _testingClass.TESTREQUIRED2_Text6 = dtrow["TESTREQUIRED2_Text6"].ToString();
                    _testingClass.TESTREQUIRED2_Text7 = dtrow["TESTREQUIRED2_Text7"].ToString();
                    _testingClass.TESTREQUIRED2_Text8 = dtrow["TESTREQUIRED2_Text9"].ToString();
                    _testingClass.TESTREQUIRED2_Text8 = dtrow["TESTREQUIRED2_Text9"].ToString();
                    _testingClass.Comments_Special_Instructions = dtrow["Comments_Special_Instructions"].ToString();
                    _testingClass.Fabric_GARMENTS = dtrow["Fabric_GARMENTS"].ToString();
                    _testingClass.Fabric_Weight = dtrow["Fabric_Weight"].ToString();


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

        public string TESTREQUIRED2_Text8 { get; set; }
        public string TESTREQUIRED2_Text9 { get; set; }

        public string Comments_Special_Instructions { get; set; }
        public string Fabric_GARMENTS { get; set; }
        public string ChkAandFOutlet { get; set; }
        public string ChkANF_or_HCo_US_Test_or_Web_Ex_Order { get; set; }
        public string Vendor_Mobile { get; set; }
        public string Vendor_Fax { get; set; }
        public string DyeTypeOther { get; set; }
        public string ClaimsOther { get; set; }
    }

}