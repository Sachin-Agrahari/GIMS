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

public partial class ExportOrder_Entry_TestingReport_Default : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        var Compcode = Session["CookieConnection"].ToString();
        var LoginName = Session["LoginName"].ToString();

        var ReportClass = "Class_Chico";

        if (Request.QueryString["ReportClass"] != null)
            ReportClass = Request.QueryString["ReportClass"].ToString();

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert"
            , "OnLoadCallMethod('" + Compcode + "','" + LoginName + "','" + ReportClass + "');", true);
    }

    #region Bind Buyer
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CDropDown[] BindBuyer(string BindType)
    {
        List<CDropDown> details = new List<CDropDown>();
        DataTable dt = new DataTable();
        string ReportType = "";

        if (BindType == "Class_Chico")
            ReportType = "Chico";

        if (BindType == "Class_JILL")
            ReportType = "J-JILL";

        if (BindType == "Class_JCREW")
            ReportType = "J. CREW";

        if (BindType == "Class_A_and_F")
            ReportType = "A & F";

        if (BindType == "Class_Belk_Trim" || BindType == "Class_Belk_Apparel")
            ReportType = "Belk";

        if (BindType == "Class_Nordstrom")
            ReportType = "Nordstrom";

        string str = " Select NAME DataValue,Id DataId from PTY_MT where NAME Like '" + ReportType + "%' and [TYPE]= 'Buyer' Order by NAME ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CDropDown DropDownDet = new CDropDown();
            DropDownDet.DataID = dtrow["DataId"].ToString();
            DropDownDet.DataValue = dtrow["DataValue"].ToString();
            details.Add(DropDownDet);
        }
        return details.ToArray();
    }
    public class CDropDown
    {
        public string DataID { get; set; }
        public string DataValue { get; set; }

    }
    #endregion

    [WebMethod]
    public static string Save(Testing_Class[] testing_Class, string RequestNo, string Requestdate, string CompCode, string LoginName, string Mode, string Report_Type)
    {
        try
        {
            if (Mode == "0")
                RequestNo = GenerateRequestNo(CompCode, Requestdate);

            foreach (Testing_Class row in testing_Class.ToList())
            {
                SqlParameter[] paramsToStore = new SqlParameter[147];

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

                paramsToStore[16] = new SqlParameter("@Invoice_To_YesNo", SqlDbType.Int);
                paramsToStore[16].Value = row.Invoice_To_YesNo;

                paramsToStore[17] = new SqlParameter("@Invoice_Company", SqlDbType.VarChar);
                paramsToStore[17].Value = row.Invoice_Company;

                paramsToStore[18] = new SqlParameter("@Invoice_Email", SqlDbType.VarChar);
                paramsToStore[18].Value = row.Invoice_Email;

                paramsToStore[19] = new SqlParameter("@Invoice_Contact_Person", SqlDbType.VarChar);
                paramsToStore[19].Value = row.Invoice_Contact_Person;

                paramsToStore[20] = new SqlParameter("@Invoice_Add", SqlDbType.VarChar);
                paramsToStore[20].Value = row.Invoice_Add;

                paramsToStore[21] = new SqlParameter("@Invoice_Tel", SqlDbType.VarChar);
                paramsToStore[21].Value = row.Invoice_Tel;

                paramsToStore[22] = new SqlParameter("@Invoice_Fax", SqlDbType.VarChar);
                paramsToStore[22].Value = row.Invoice_Fax;

                paramsToStore[23] = new SqlParameter("@FactoryName", SqlDbType.VarChar);
                paramsToStore[23].Value = row.FactoryName;

                paramsToStore[24] = new SqlParameter("@Factory_ID", SqlDbType.VarChar);
                paramsToStore[24].Value = row.Factory_ID;

                paramsToStore[25] = new SqlParameter("@VendorName", SqlDbType.VarChar);
                paramsToStore[25].Value = row.VendorName;

                paramsToStore[26] = new SqlParameter("@Vendor_ID", SqlDbType.VarChar);
                paramsToStore[26].Value = row.Vendor_ID;

                paramsToStore[27] = new SqlParameter("@AgentName", SqlDbType.VarChar);
                paramsToStore[27].Value = row.AgentName;

                paramsToStore[28] = new SqlParameter("@Agent_ID", SqlDbType.VarChar);
                paramsToStore[28].Value = row.Agent_ID;

                paramsToStore[29] = new SqlParameter("@Sample_Desc", SqlDbType.VarChar);
                paramsToStore[29].Value = row.Sample_Desc;

                paramsToStore[30] = new SqlParameter("@Fabric_Supplier", SqlDbType.VarChar);
                paramsToStore[30].Value = row.Fabric_Supplier;

                paramsToStore[31] = new SqlParameter("@Fiber_Content", SqlDbType.VarChar);
                paramsToStore[31].Value = row.Fiber_Content;

                paramsToStore[32] = new SqlParameter("@Fabric_ID", SqlDbType.VarChar);
                paramsToStore[32].Value = row.Fabric_ID;

                paramsToStore[33] = new SqlParameter("@Color", SqlDbType.VarChar);
                paramsToStore[33].Value = row.Color;

                paramsToStore[34] = new SqlParameter("@Fabric_Weight", SqlDbType.VarChar);
                paramsToStore[34].Value = row.Fabric_Weight;

                paramsToStore[35] = new SqlParameter("@Color_Of_Origin", SqlDbType.VarChar);
                paramsToStore[35].Value = row.Color_Of_Origin;

                paramsToStore[36] = new SqlParameter("@Thread_Count", SqlDbType.VarChar);
                paramsToStore[36].Value = row.Thread_Count;

                paramsToStore[37] = new SqlParameter("@Care_Code", SqlDbType.VarChar);
                paramsToStore[37].Value = row.Care_Code;

                paramsToStore[38] = new SqlParameter("@FINISHING", SqlDbType.VarChar);
                paramsToStore[38].Value = row.FINISHING;

                paramsToStore[39] = new SqlParameter("@Material_Type", SqlDbType.VarChar);
                paramsToStore[39].Value = row.Material_Type;

                paramsToStore[40] = new SqlParameter("@Department", SqlDbType.VarChar);
                paramsToStore[40].Value = row.Department;

                paramsToStore[41] = new SqlParameter("@Season", SqlDbType.VarChar);
                paramsToStore[41].Value = row.Season;

                paramsToStore[42] = new SqlParameter("@PurchaseOrder", SqlDbType.VarChar);
                paramsToStore[42].Value = row.PurchaseOrder;

                paramsToStore[43] = new SqlParameter("@ENDUSE", SqlDbType.VarChar);
                paramsToStore[43].Value = row.ENDUSE;

                paramsToStore[44] = new SqlParameter("@EndUseOther", SqlDbType.VarChar);
                paramsToStore[44].Value = row.EndUseOther;

                paramsToStore[45] = new SqlParameter("@EndUseOtherText", SqlDbType.VarChar);
                paramsToStore[45].Value = row.EndUseOtherText;

                paramsToStore[46] = new SqlParameter("@Trims", SqlDbType.VarChar);
                paramsToStore[46].Value = row.Trims;

                paramsToStore[47] = new SqlParameter("@Labels", SqlDbType.VarChar);
                paramsToStore[47].Value = row.Labels;

                paramsToStore[48] = new SqlParameter("@Testing_Conducted", SqlDbType.VarChar);
                paramsToStore[48].Value = row.Testing_Conducted;

                paramsToStore[49] = new SqlParameter("@Testing_Conducted_1", SqlDbType.Int);
                paramsToStore[49].Value = row.Testing_Conducted_1;

                paramsToStore[50] = new SqlParameter("@Testing_Conducted_1_ReportNo", SqlDbType.VarChar);
                paramsToStore[50].Value = row.Testing_Conducted_1_ReportNo;

                paramsToStore[51] = new SqlParameter("@Testing_Conducted_2", SqlDbType.Int);
                paramsToStore[51].Value = row.Testing_Conducted_2;

                paramsToStore[52] = new SqlParameter("@Testing_Conducted_2_ReportNo", SqlDbType.VarChar);
                paramsToStore[52].Value = row.Testing_Conducted_2_ReportNo;

                paramsToStore[53] = new SqlParameter("@Testing_Conducted_3", SqlDbType.Int);
                paramsToStore[53].Value = row.Testing_Conducted_3;

                paramsToStore[54] = new SqlParameter("@Testing_Conducted_4", SqlDbType.Int);
                paramsToStore[54].Value = row.Testing_Conducted_4;

                paramsToStore[55] = new SqlParameter("@Testing_Conducted_4_ReportNo", SqlDbType.VarChar);
                paramsToStore[55].Value = row.Testing_Conducted_4_ReportNo;

                paramsToStore[56] = new SqlParameter("@Testing_Conducted_5", SqlDbType.Int);
                paramsToStore[56].Value = row.Testing_Conducted_5;

                paramsToStore[57] = new SqlParameter("@Testing_Conducted_5_ReportNo", SqlDbType.VarChar);
                paramsToStore[57].Value = row.Testing_Conducted_5_ReportNo;

                paramsToStore[58] = new SqlParameter("@Testing_Conducted_6", SqlDbType.Int);
                paramsToStore[58].Value = row.Testing_Conducted_6;

                paramsToStore[59] = new SqlParameter("@Testing_Conducted_6_ReportNo", SqlDbType.VarChar);
                paramsToStore[59].Value = row.Testing_Conducted_6_ReportNo;

                paramsToStore[60] = new SqlParameter("@Fabric_Garment_Testing", SqlDbType.VarChar);
                paramsToStore[60].Value = row.Fabric_Garment_Testing;

                paramsToStore[61] = new SqlParameter("@DCom_Exclusive", SqlDbType.VarChar);
                paramsToStore[61].Value = row.DCom_Exclusive;

                paramsToStore[62] = new SqlParameter("@Recommend_Care_Instruction", SqlDbType.VarChar);
                paramsToStore[62].Value = row.Recommend_Care_Instruction;

                paramsToStore[63] = new SqlParameter("@Full_Package_Trim_Testing", SqlDbType.VarChar);
                paramsToStore[63].Value = row.Full_Package_Trim_Testing;

                paramsToStore[64] = new SqlParameter("@Full_Package_Label_Testing", SqlDbType.VarChar);
                paramsToStore[64].Value = row.Full_Package_Label_Testing;

                paramsToStore[65] = new SqlParameter("@Retest_Specify_Tests", SqlDbType.VarChar);
                paramsToStore[65].Value = row.Retest_Specify_Tests;

                paramsToStore[66] = new SqlParameter("@Retest_Specify_Tests_remark", SqlDbType.VarChar);
                paramsToStore[66].Value = row.Retest_Specify_Tests_remark;

                paramsToStore[67] = new SqlParameter("@Retest_Specify_Tests_ReportNo", SqlDbType.VarChar);
                paramsToStore[67].Value = row.Retest_Specify_Tests_ReportNo;

                paramsToStore[68] = new SqlParameter("@Other_Tests_Special_Instruction", SqlDbType.VarChar);
                paramsToStore[68].Value = row.Other_Tests_Special_Instruction;

                paramsToStore[69] = new SqlParameter("@Other_Tests_Special_Instruction_Remark", SqlDbType.VarChar);
                paramsToStore[69].Value = row.Other_Tests_Special_Instruction_Remark;

                paramsToStore[70] = new SqlParameter("@Certified_Lab_Package_1", SqlDbType.VarChar);
                paramsToStore[70].Value = row.Certified_Lab_Package_1;

                paramsToStore[71] = new SqlParameter("@Certified_Lab_Package_2", SqlDbType.VarChar);
                paramsToStore[71].Value = row.Certified_Lab_Package_2;

                paramsToStore[72] = new SqlParameter("@LoginName", SqlDbType.VarChar);
                paramsToStore[72].Value = LoginName;

                paramsToStore[73] = new SqlParameter("@Mode", SqlDbType.VarChar);
                paramsToStore[73].Value = Mode;

                paramsToStore[74] = new SqlParameter("@CARE_METHOD", SqlDbType.VarChar);
                paramsToStore[74].Value = row.CARE_METHOD;

                paramsToStore[75] = new SqlParameter("@TEST_REQUEST", SqlDbType.VarChar);
                paramsToStore[75].Value = row.TEST_REQUEST;

                paramsToStore[76] = new SqlParameter("@VENDOR_CONTACT", SqlDbType.VarChar);
                paramsToStore[76].Value = row.VENDOR_CONTACT;

                paramsToStore[77] = new SqlParameter("@VENDOR_PHONE", SqlDbType.VarChar);
                paramsToStore[77].Value = row.VENDOR_PHONE;

                paramsToStore[78] = new SqlParameter("@VENDOR_ADDRESS", SqlDbType.VarChar);
                paramsToStore[78].Value = row.VENDOR_ADDRESS;

                paramsToStore[79] = new SqlParameter("@AGENT_CONTACT", SqlDbType.VarChar);
                paramsToStore[79].Value = row.AGENT_CONTACT;

                paramsToStore[80] = new SqlParameter("@AGENT_PHONE", SqlDbType.VarChar);
                paramsToStore[80].Value = row.AGENT_PHONE;

                paramsToStore[81] = new SqlParameter("@AGENT_ADDRESS", SqlDbType.VarChar);
                paramsToStore[81].Value = row.AGENT_ADDRESS;

                paramsToStore[82] = new SqlParameter("@J_JILL_CONTACT", SqlDbType.VarChar);
                paramsToStore[82].Value = row.J_JILL_CONTACT;

                paramsToStore[83] = new SqlParameter("@LAB_NO", SqlDbType.VarChar);
                paramsToStore[83].Value = row.LAB_NO;

                paramsToStore[84] = new SqlParameter("@DATE_IN", SqlDbType.VarChar);
                paramsToStore[84].Value = row.DATE_IN;

                paramsToStore[85] = new SqlParameter("@DUE_DATE", SqlDbType.VarChar);
                paramsToStore[85].Value = row.DUE_DATE;

                paramsToStore[86] = new SqlParameter("@FABRIC_FINISH", SqlDbType.VarChar);
                paramsToStore[86].Value = row.FABRIC_FINISH;

                paramsToStore[87] = new SqlParameter("@GARMENT_FINISH", SqlDbType.VarChar);
                paramsToStore[87].Value = row.GARMENT_FINISH;

                paramsToStore[88] = new SqlParameter("@DYE_TYPE", SqlDbType.VarChar);
                paramsToStore[88].Value = row.DYE_TYPE;

                paramsToStore[89] = new SqlParameter("@DYE_PRINT_METHOD", SqlDbType.VarChar);
                paramsToStore[89].Value = row.DYE_PRINT_METHOD;

                paramsToStore[90] = new SqlParameter("@YARN_SIZE", SqlDbType.VarChar);
                paramsToStore[90].Value = row.YARN_SIZE;

                paramsToStore[91] = new SqlParameter("@CONTRACT_WEIGHT", SqlDbType.VarChar);
                paramsToStore[91].Value = row.CONTRACT_WEIGHT;

                paramsToStore[92] = new SqlParameter("@MILL", SqlDbType.VarChar);
                paramsToStore[92].Value = row.MILL;

                paramsToStore[93] = new SqlParameter("@FIBER_CONTENT_LINING", SqlDbType.VarChar);
                paramsToStore[93].Value = row.FIBER_CONTENT_LINING;

                paramsToStore[94] = new SqlParameter("@ARTICLE_QUALITY", SqlDbType.VarChar);
                paramsToStore[94].Value = row.ARTICLE_QUALITY;

                paramsToStore[95] = new SqlParameter("@VENDOR_EMAIL", SqlDbType.VarChar);
                paramsToStore[95].Value = row.VENDOR_EMAIL;

                paramsToStore[96] = new SqlParameter("@AGENT_EMAIL", SqlDbType.VarChar);
                paramsToStore[96].Value = row.AGENT_EMAIL;

                paramsToStore[97] = new SqlParameter("@Testing_Conducted_7", SqlDbType.VarChar);
                paramsToStore[97].Value = row.Testing_Conducted_7;

                paramsToStore[98] = new SqlParameter("@Testing_Conducted_7_ReportNo", SqlDbType.VarChar);
                paramsToStore[98].Value = row.Testing_Conducted_7_ReportNo;

                paramsToStore[99] = new SqlParameter("@Testing_Conducted_8", SqlDbType.VarChar);
                paramsToStore[99].Value = row.Testing_Conducted_8;

                paramsToStore[100] = new SqlParameter("@Testing_Conducted_8_ReportNo", SqlDbType.VarChar);
                paramsToStore[100].Value = row.Testing_Conducted_8_ReportNo;

                paramsToStore[101] = new SqlParameter("@Garment_Country_of_Origin", SqlDbType.VarChar);
                paramsToStore[101].Value = row.Garment_Country_of_Origin;

                paramsToStore[102] = new SqlParameter("@Testing_Conducted_3_ReportNo", SqlDbType.VarChar);
                paramsToStore[102].Value = row.Testing_Conducted_3_ReportNo;

                paramsToStore[103] = new SqlParameter("@Test_in_AccordanceCheck", SqlDbType.VarChar);
                paramsToStore[103].Value = row.Test_in_AccordanceCheck;

                paramsToStore[104] = new SqlParameter("@Test_in_AccordanceNo", SqlDbType.VarChar);
                paramsToStore[104].Value = row.Test_in_AccordanceNo;

                paramsToStore[105] = new SqlParameter("@Test_in_Accordance_dt", SqlDbType.VarChar);
                paramsToStore[105].Value = row.Test_in_Accordance_dt;

                paramsToStore[106] = new SqlParameter("@Quotation_requested_Prior", SqlDbType.VarChar);
                paramsToStore[106].Value = row.Quotation_requested_Prior;

                paramsToStore[107] = new SqlParameter("@Category", SqlDbType.VarChar);
                paramsToStore[107].Value = row.Category;

                paramsToStore[108] = new SqlParameter("@SubCategory", SqlDbType.VarChar);
                paramsToStore[108].Value = row.SubCategory;

                paramsToStore[109] = new SqlParameter("@Stage", SqlDbType.VarChar);
                paramsToStore[109].Value = row.Stage;

                paramsToStore[110] = new SqlParameter("@Bulk_Before_Wash_Denim", SqlDbType.VarChar);
                paramsToStore[110].Value = row.Bulk_Before_Wash_Denim;

                paramsToStore[111] = new SqlParameter("@Product_Line", SqlDbType.VarChar);
                paramsToStore[111].Value = row.Product_Line;

                paramsToStore[112] = new SqlParameter("@Invoice_City", SqlDbType.VarChar);
                paramsToStore[112].Value = row.Invoice_City;

                paramsToStore[113] = new SqlParameter("@Invoice_Zip", SqlDbType.VarChar);
                paramsToStore[113].Value = row.Invoice_Zip;

                paramsToStore[114] = new SqlParameter("@Invoice_State", SqlDbType.VarChar);
                paramsToStore[114].Value = row.Invoice_State;

                paramsToStore[115] = new SqlParameter("@Manufacturer", SqlDbType.VarChar);
                paramsToStore[115].Value = row.Manufacturer;

                paramsToStore[116] = new SqlParameter("@Contains_Non_Textile_Parts", SqlDbType.VarChar);
                paramsToStore[116].Value = row.Contains_Non_Textile_Parts;

                paramsToStore[117] = new SqlParameter("@Contains_Non_Textile_Parts_PartyName", SqlDbType.VarChar);
                paramsToStore[117].Value = row.Contains_Non_Textile_Parts_PartyName;

                paramsToStore[118] = new SqlParameter("@Contains_Non_Textile_Parts_Material", SqlDbType.VarChar);
                paramsToStore[118].Value = row.Contains_Non_Textile_Parts_Material;

                paramsToStore[119] = new SqlParameter("@ShipmentDate", SqlDbType.VarChar);
                paramsToStore[119].Value = row.ShipmentDate;

                paramsToStore[120] = new SqlParameter("@Submitted_Care_Label", SqlDbType.VarChar);
                paramsToStore[120].Value = row.Submitted_Care_Label;

                paramsToStore[121] = new SqlParameter("@WashType", SqlDbType.VarChar);
                paramsToStore[121].Value = row.WashType;

                paramsToStore[122] = new SqlParameter("@WashType_text", SqlDbType.VarChar);
                paramsToStore[122].Value = row.WashType_text;

                paramsToStore[123] = new SqlParameter("@SpecialClaims", SqlDbType.VarChar);
                paramsToStore[123].Value = row.SpecialClaims;

                paramsToStore[124] = new SqlParameter("@FabricType", SqlDbType.VarChar);
                paramsToStore[124].Value = row.FabricType;

                paramsToStore[125] = new SqlParameter("@TestPackageToBeConduct_Accessories", SqlDbType.VarChar);
                paramsToStore[125].Value = row.TestPackageToBeConduct_Accessories;

                paramsToStore[126] = new SqlParameter("@TestPackageToBeConduct", SqlDbType.VarChar);
                paramsToStore[126].Value = row.TestPackageToBeConduct;

                paramsToStore[127] = new SqlParameter("@SubmittedJCrewCareInstruction", SqlDbType.VarChar);
                paramsToStore[127].Value = row.SubmittedJCrewCareInstruction;

                paramsToStore[128] = new SqlParameter("@SubmittedJCrewCareInstruction_Other", SqlDbType.VarChar);
                paramsToStore[128].Value = row.SubmittedJCrewCareInstruction_Other;

                paramsToStore[129] = new SqlParameter("@Testing_Conducted_Other", SqlDbType.VarChar);
                paramsToStore[129].Value = row.Testing_Conducted_Other;

                paramsToStore[130] = new SqlParameter("@Testing_Conducted_SpecialInstruction", SqlDbType.VarChar);
                paramsToStore[130].Value = row.Testing_Conducted_SpecialInstruction;

                paramsToStore[131] = new SqlParameter("@Report_Type", SqlDbType.VarChar);
                paramsToStore[131].Value = Report_Type;

                paramsToStore[132] = new SqlParameter("@REPORT_EXTENSION_APPLICATION", SqlDbType.VarChar);
                paramsToStore[132].Value = row.REPORT_EXTENSION_APPLICATION;

                paramsToStore[133] = new SqlParameter("@REPORT_EXTENSION_APPLICATION_NO", SqlDbType.VarChar);
                paramsToStore[133].Value = row.REPORT_EXTENSION_APPLICATION_NO;

                paramsToStore[134] = new SqlParameter("@Submitter_Phone", SqlDbType.VarChar);
                paramsToStore[134].Value = row.Submitter_Phone;

                paramsToStore[135] = new SqlParameter("@Submitter_Chinese_Address", SqlDbType.VarChar);
                paramsToStore[135].Value = row.Submitter_Chinese_Address;

                paramsToStore[136] = new SqlParameter("@Special_Claims_Text", SqlDbType.VarChar);
                paramsToStore[136].Value = row.Special_Claims_Text;

                paramsToStore[137] = new SqlParameter("@Testing_ToBe_Conduct_Colorfastness", SqlDbType.VarChar);
                paramsToStore[137].Value = row.Testing_ToBe_Conduct_Colorfastness;

                paramsToStore[138] = new SqlParameter("@Testing_ToBe_Conduct_Laundering", SqlDbType.VarChar);
                paramsToStore[138].Value = row.Testing_ToBe_Conduct_Laundering;

                paramsToStore[139] = new SqlParameter("@Testing_ToBe_Conduct_FiberComposition", SqlDbType.VarChar);
                paramsToStore[139].Value = row.Testing_ToBe_Conduct_FiberComposition;

                paramsToStore[140] = new SqlParameter("@Testing_ToBe_Conduct_Flammability", SqlDbType.VarChar);
                paramsToStore[140].Value = row.Testing_ToBe_Conduct_Flammability;

                paramsToStore[141] = new SqlParameter("@Testing_ToBe_Conduct_Construction", SqlDbType.VarChar);
                paramsToStore[141].Value = row.Testing_ToBe_Conduct_Construction;

                paramsToStore[142] = new SqlParameter("@Testing_ToBe_Conduct_Strength", SqlDbType.VarChar);
                paramsToStore[142].Value = row.Testing_ToBe_Conduct_Strength;

                paramsToStore[143] = new SqlParameter("@Testing_ToBe_Conduct_Analytical", SqlDbType.VarChar);
                paramsToStore[143].Value = row.Testing_ToBe_Conduct_Analytical;

                paramsToStore[144] = new SqlParameter("@Testing_ToBe_Conduct_Miscellaneous", SqlDbType.VarChar);
                paramsToStore[144].Value = row.Testing_ToBe_Conduct_Miscellaneous;

                paramsToStore[145] = new SqlParameter("@TEST_PACKAGE_TOBE_CONDUCTED_REPORTNO", SqlDbType.VarChar);
                paramsToStore[145].Value = row.TEST_PACKAGE_TOBE_CONDUCTED_REPORTNO;

                paramsToStore[146] = new SqlParameter("@TEST_PACKAGE_TOBE_CONDUCTED_OTHERTEST", SqlDbType.VarChar);
                paramsToStore[146].Value = row.TEST_PACKAGE_TOBE_CONDUCTED_OTHERTEST;


                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.StoredProcedure
                    , "Sp_TestRequest_Insert", paramsToStore).ToString();

            }
        }
        catch (Exception e)
        {
            string error = "insert into ol_tblTestRequest_Log(DTTM,Compcode,Msg,ReportType,UserName) values(GETDATE(),'" + e.Message + "','" + Report_Type + "','" + LoginName + "')";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, error);

        }
        return RequestNo;
    }

    [WebMethod]
    public static List<Dictionary<string, object>> BindSearch(string Compcode, string ReqestNo, string StyleNo, string ReportType)
    {
        string str = String.Empty;
        DataTable dt = new DataTable();
        str = " Select top 50 T.Request_No,Convert(varchar(20),T.Request_dt,106) Request_dt, B.Alias Buyer, T.Key_Number ";
        str += " , Stuff((Select ',' + STYLENO  from STYLE where id in (Select item from dbo.Split(T.StyleID,',')) For xml path('')),1,1,'') STYLENO ";
        str += " from ol_tblTestRequest T ";
        str += " left join PTY_MT B on T.BuyerID = B.Id ";
        str += "   where T.Report_Type = '" + ReportType + "' and  T.Compcode = '" + Compcode + "'";
        str += "     and ( Stuff((Select ',' + STYLENO  from STYLE where id in (Select item from dbo.Split(T.StyleID,',')) For xml path('')),1,1,'')  Like '%" + StyleNo + "%' OR ''='" + StyleNo + "') ";
        str += "     and (T.Request_No Like '%" + ReqestNo + "%' OR ''='" + ReqestNo + "') ";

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
            string str = " Select S.STYLENO,Convert(varchar(20),T.Request_dt,106) Requestdt,Convert(varchar(20),T.DATE_IN,106) DATEIN ";
            str += " ,Convert(varchar(20),T.DUE_DATE,106) DUEDATE ,T.* ";
            str += " from ol_tblTestRequest T ";
            str += "   Left join STYLE S on T.StyleID = S.id ";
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
                    _testingClass.StyleNo = dtrow["STYLENO"].ToString();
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
                    _testingClass.TEST_PACKAGE_TOBE_CONDUCTED_OTHERTEST = dtrow["TEST_PACKAGE_TOBE_CONDUCTED_OTHERTEST"].ToString();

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

    }

}