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

public partial class ExportOrder_Entry_Schiffli_Calculation_Schiffli_Calculation : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string Type = string.Empty;
            string KeyNumber = string.Empty, Style = string.Empty;
            Type = Request.QueryString["Type"].ToString();
            KeyNumber = Request.QueryString["Key_Number"].ToString();
            Style = Request.QueryString["Style"].ToString();
            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadJsMethod('" + Type + "','" + KeyNumber + "','" + Style + "');", true);
        }
    }

    #region "Bind" "BleachedProcess"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Common[] BindBleachedProcess()
    {
        string str = string.Empty;
        List<Common> details = new List<Common>();
        DataTable dt = new DataTable();
        str = "select id,Process_Type FROM process where Active=1";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            Common Obj = new Common();
            Obj.Id = dtrow["id"].ToString();
            Obj.Value = dtrow["Process_Type"].ToString();
            details.Add(Obj);
        }
        return details.ToArray();
    }
    public class Common
    {
        public string Id { get; set; }
        public string Value { get; set; }

    }
    #endregion
    #region "Bind" "Table"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static GRidClass[] BindMainTable(string KeyNumber, string Edit, string Style)
    {
        string str = string.Empty;
        List<GRidClass> details = new List<GRidClass>();
        DataTable dt = new DataTable();

        str = "SP_SchiffliCalCulation '" + KeyNumber + "','" + Style + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            GRidClass Obj = new GRidClass();

            Obj.StyleID = dtrow["StyleID"].ToString();
            Obj.STYLENO = dtrow["STYLENO"].ToString();
            Obj.Fab_Acc_ID = dtrow["Fab_Acc_ID"].ToString();
            Obj.FabricId = dtrow["FabricId"].ToString();
            Obj.Fabric = dtrow["Fabric"].ToString();
            Obj.ColourID = dtrow["ColourID"].ToString();
            Obj.ColourName = dtrow["ColourName"].ToString();
            Obj.PrintID = dtrow["PrintID"].ToString();
            Obj.QualityID = dtrow["QualityID"].ToString();
            Obj.PrintName = dtrow["PrintName"].ToString();
            Obj.ProcessEb = dtrow["ProcessEb"].ToString();
            Obj.Unit = dtrow["Unit"].ToString();
            Obj.BOQty = dtrow["BOQty"].ToString();
            Obj.CuttAvg = dtrow["CuttAvg"].ToString();
            Obj.Key_Number = dtrow["Key_Number"].ToString();
            Obj.Quality = dtrow["Quality"].ToString();
            Obj.ThanRcvd = dtrow["ThanRcvd"].ToString();
            Obj.BOQty = dtrow["BOQty"].ToString();
            Obj.CuttAvg = dtrow["CuttAvg"].ToString();
            Obj.ThanAvg = dtrow["ThanAvg"].ToString();
            Obj.ThanRoundOff = dtrow["ThanRoundOff"].ToString();
            Obj.TotalThans = dtrow["TotalThans"].ToString();
            Obj.TotalMeterAg = dtrow["TotalMeterAg"].ToString();
            Obj.AddedWastage = dtrow["AddedWastage"].ToString();
            Obj.AddedWastagePer = dtrow["AddedWastagePer"].ToString();
            Obj.EBQtyPer = dtrow["EBQtyPer"].ToString();
            Obj.EBQty = dtrow["EBQty"].ToString();
            Obj.BleachedQty = dtrow["BleachedQty"].ToString();
            Obj.BleachedQty1 = dtrow["BleachedQty1"].ToString();
            Obj.BleachedQty2 = dtrow["BleachedQty2"].ToString();
            Obj.BleachedQty3 = dtrow["BleachedQty3"].ToString();
            Obj.BleachedQty4 = dtrow["BleachedQty4"].ToString();
            Obj.BleachedQtyPer = dtrow["BleachedQtyPer"].ToString();
            Obj.BleachedQtyPer1 = dtrow["BleachedQtyPer1"].ToString();
            Obj.BleachedQtyPer2 = dtrow["BleachedQtyPer2"].ToString();
            Obj.BleachedQtyPer3 = dtrow["BleachedQtyPer3"].ToString();
            Obj.BleachedQtyPer4 = dtrow["BleachedQtyPer4"].ToString();
            Obj.Process = dtrow["Process"].ToString();
            Obj.Process1 = dtrow["Process1"].ToString();
            Obj.Process2 = dtrow["Process2"].ToString();
            Obj.Process3 = dtrow["Process3"].ToString();
            Obj.Process4 = dtrow["Process4"].ToString();
            Obj.ID = dtrow["ID"].ToString();
            Obj.Buyer = dtrow["Buyer"].ToString();
            Obj.ShippedStatus = dtrow["ShippedStatus"].ToString();
            details.Add(Obj);
        }
        return details.ToArray();
    }
    #endregion

    #region "Save"
    [WebMethod]
    public static string Saved(InsertClass[] GridJdata)
    {
        string ret = "0";

        try
        {
            foreach (InsertClass row in GridJdata.ToList())
            {
                SqlParameter[] paramsToStore = new SqlParameter[36];

                paramsToStore[0] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
                paramsToStore[0].Value = row.Key_Number;

                paramsToStore[1] = new SqlParameter("@Fab_Acc_ID", SqlDbType.Int);
                paramsToStore[1].Value = int.Parse(row.Fab_Acc_ID);

                paramsToStore[2] = new SqlParameter("@Style", SqlDbType.Int);
                paramsToStore[2].Value = int.Parse(row.Style);

                paramsToStore[3] = new SqlParameter("@Fabric", SqlDbType.Int);
                paramsToStore[3].Value = int.Parse(row.Fabric);

                paramsToStore[4] = new SqlParameter("@Print", SqlDbType.Int);
                paramsToStore[4].Value = int.Parse(row.Print);

                paramsToStore[5] = new SqlParameter("@Colour", SqlDbType.Int);
                paramsToStore[5].Value = int.Parse(row.Colour);

                paramsToStore[6] = new SqlParameter("@Quality", SqlDbType.Int);
                paramsToStore[6].Value = int.Parse(row.Quality);

                paramsToStore[7] = new SqlParameter("@Unit", SqlDbType.Int);
                paramsToStore[7].Value = int.Parse(row.Unit);

                paramsToStore[8] = new SqlParameter("@ThanRcvd", SqlDbType.Float);
                paramsToStore[8].Value = float.Parse((row.ThanRcvd == "" ? "0" : row.ThanRcvd));

                paramsToStore[9] = new SqlParameter("@BOQty", SqlDbType.Float);
                paramsToStore[9].Value = float.Parse((row.BOQty == "" ? "0" : row.BOQty));

                paramsToStore[10] = new SqlParameter("@CuttAvg", SqlDbType.Float);
                paramsToStore[10].Value = float.Parse((row.CuttAvg == "" ? "0" : row.CuttAvg));

                paramsToStore[11] = new SqlParameter("@ThanAvg", SqlDbType.Float);
                paramsToStore[11].Value = float.Parse((row.ThanAvg == "" ? "0" : row.ThanAvg));

                paramsToStore[12] = new SqlParameter("@ThanRoundOff", SqlDbType.Float);
                paramsToStore[12].Value = float.Parse((row.ThanRoundOff == "" ? "0" : row.ThanRoundOff));

                paramsToStore[13] = new SqlParameter("@TotalThans", SqlDbType.Float);
                paramsToStore[13].Value = float.Parse((row.TotalThans == "" ? "0" : row.TotalThans));

                paramsToStore[14] = new SqlParameter("@TotalMeterAg", SqlDbType.Float);
                paramsToStore[14].Value = float.Parse((row.TotalMeterAg == "" ? "0" : row.TotalMeterAg));

                paramsToStore[15] = new SqlParameter("@AddedWastage", SqlDbType.Float);
                paramsToStore[15].Value = float.Parse((row.AddedWastage == "" ? "0" : row.AddedWastage));

                paramsToStore[16] = new SqlParameter("@AddedWastagePer", SqlDbType.Float);
                paramsToStore[16].Value = float.Parse((row.AddedWastagePer == "" ? "0" : row.AddedWastagePer));

                paramsToStore[17] = new SqlParameter("@EBQtyPer", SqlDbType.Float);
                paramsToStore[17].Value = float.Parse((row.EBQtyPer == "" ? "0" : row.EBQtyPer));

                paramsToStore[18] = new SqlParameter("@EBQty", SqlDbType.Float);
                paramsToStore[18].Value = float.Parse((row.EBQty == "" ? "0" : row.EBQty));

                paramsToStore[19] = new SqlParameter("@BleachedQty", SqlDbType.Float);
                paramsToStore[19].Value = float.Parse((row.BleachedQty == "" ? "0" : row.BleachedQty));

                paramsToStore[20] = new SqlParameter("@BleachedQty1", SqlDbType.Float);
                paramsToStore[20].Value = float.Parse((row.BleachedQty1 == "" ? "0" : row.BleachedQty1));

                paramsToStore[21] = new SqlParameter("@BleachedQty2", SqlDbType.Float);
                paramsToStore[21].Value = float.Parse((row.BleachedQty2 == "" ? "0" : row.BleachedQty2));

                paramsToStore[22] = new SqlParameter("@BleachedQty3", SqlDbType.Float);
                paramsToStore[22].Value = float.Parse((row.BleachedQty3 == "" ? "0" : row.BleachedQty3));

                paramsToStore[23] = new SqlParameter("@BleachedQty4", SqlDbType.Float);
                paramsToStore[23].Value = float.Parse((row.BleachedQty4 == "" ? "0" : row.BleachedQty4));

                paramsToStore[24] = new SqlParameter("@BleachedQtyPer", SqlDbType.VarChar);
                paramsToStore[24].Value = float.Parse((row.BleachedQtyPer == "" ? "0" : row.BleachedQtyPer));

                paramsToStore[25] = new SqlParameter("@BleachedQtyPer1", SqlDbType.VarChar);
                paramsToStore[25].Value = float.Parse((row.BleachedQtyPer1 == "" ? "0" : row.BleachedQtyPer1));

                paramsToStore[26] = new SqlParameter("@BleachedQtyPer2", SqlDbType.VarChar);
                paramsToStore[26].Value = float.Parse((row.BleachedQtyPer2 == "" ? "0" : row.BleachedQtyPer2));

                paramsToStore[27] = new SqlParameter("@BleachedQtyPer3", SqlDbType.VarChar);
                paramsToStore[27].Value = float.Parse((row.BleachedQtyPer3 == "" ? "0" : row.BleachedQtyPer3));

                paramsToStore[28] = new SqlParameter("@BleachedQtyPer4", SqlDbType.VarChar);
                paramsToStore[28].Value = float.Parse((row.BleachedQtyPer4 == "" ? "0" : row.BleachedQtyPer4));

                paramsToStore[29] = new SqlParameter("@Process", SqlDbType.VarChar);
                paramsToStore[29].Value = row.Process;

                paramsToStore[30] = new SqlParameter("@Process1", SqlDbType.VarChar);
                paramsToStore[30].Value = row.Process1;

                paramsToStore[31] = new SqlParameter("@Process2", SqlDbType.VarChar);
                paramsToStore[31].Value = row.Process2;

                paramsToStore[32] = new SqlParameter("@Process3", SqlDbType.VarChar);
                paramsToStore[32].Value = row.Process3;

                paramsToStore[33] = new SqlParameter("@Process4", SqlDbType.VarChar);
                paramsToStore[33].Value = row.Process4;

                paramsToStore[34] = new SqlParameter("@ID", SqlDbType.Int);
                paramsToStore[34].Value = int.Parse((row.ID == "/" ? "0" : row.ID));

                paramsToStore[35] = new SqlParameter("@MainProcess", SqlDbType.VarChar);
                paramsToStore[35].Value = row.MainProcess;


                ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.StoredProcedure, "InsertSchiffilCalculation", paramsToStore).ToString();

            }
        }
        catch
        {
        }

        return ret.ToString();
    }
    #endregion
    #region "Common" "Class"
    public class InsertClass
    {
        public string Key_Number { get; set; }
        public string Fab_Acc_ID { get; set; }
        public string Style { get; set; }
        public string Fabric { get; set; }
        public string Print { get; set; }
        public string Colour { get; set; }
        public string Quality { get; set; }
        public string Unit { get; set; }
        public string ThanRcvd { get; set; }
        public string BOQty { get; set; }
        public string CuttAvg { get; set; }
        public string ThanAvg { get; set; }
        public string ThanRoundOff { get; set; }
        public string TotalThans { get; set; }
        public string TotalMeterAg { get; set; }
        public string AddedWastage { get; set; }
        public string AddedWastagePer { get; set; }
        public string EBQtyPer { get; set; }
        public string EBQty { get; set; }
        public string BleachedQty { get; set; }
        public string BleachedQty1 { get; set; }
        public string BleachedQty2 { get; set; }
        public string BleachedQty3 { get; set; }
        public string BleachedQty4 { get; set; }
        public string BleachedQtyPer { get; set; }
        public string BleachedQtyPer1 { get; set; }
        public string BleachedQtyPer2 { get; set; }
        public string BleachedQtyPer3 { get; set; }
        public string BleachedQtyPer4 { get; set; }      
        public string Process { get; set; }     
        public string Process1 { get; set; }
        public string Process2 { get; set; }
        public string Process3 { get; set; }
        public string Process4 { get; set; }
        public string ID { get; set; }
        public string MainProcess { get; set; }
    }

    public class GRidClass
    {
        public string Key_Number { get; set; }
        public string StyleID { get; set; }
        public string STYLENO { get; set; }
        public string Fab_Acc_ID { get; set; }
        public string FabricId { get; set; }
        public string ProcessEb { get; set; }
        public string Fabric { get; set; }
        public string ColourID { get; set; }
        public string ColourName { get; set; }
        public string PrintID { get; set; }
        public string PrintName { get; set; }
        public string QualityID { get; set; }
        public string Quality { get; set; }
        public string Unit { get; set; }
        public string ThanRcvd { get; set; }
        public string BOQty { get; set; }
        public string CuttAvg { get; set; }
        public string ThanAvg { get; set; }
        public string ThanRoundOff { get; set; }
        public string TotalThans { get; set; }
        public string TotalMeterAg { get; set; }
        public string AddedWastage { get; set; }
        public string AddedWastagePer { get; set; }
        public string EBQtyPer { get; set; }
        public string EBQty { get; set; }
        public string BleachedQty { get; set; }
        public string BleachedQty1 { get; set; }
        public string BleachedQty2 { get; set; }
        public string BleachedQty3 { get; set; }
        public string BleachedQty4 { get; set; }
        public string BleachedQtyPer { get; set; }
        public string BleachedQtyPer1 { get; set; }
        public string BleachedQtyPer2 { get; set; }
        public string BleachedQtyPer3 { get; set; }
        public string BleachedQtyPer4 { get; set; }
        public string Process { get; set; }
        public string Process1 { get; set; }
        public string Process2 { get; set; }
        public string Process3 { get; set; }
        public string Process4 { get; set; }
        public string ID { get; set; }
        public string Buyer { get; set; }
        public string ShippedStatus { get; set; }
    }

    #endregion

}