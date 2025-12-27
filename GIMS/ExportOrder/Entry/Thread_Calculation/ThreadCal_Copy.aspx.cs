using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExportOrder_Entry_Thread_Calculation_ThreadCal_Copy : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        var KeyNo = ""; var Buyer = "";
        string strget = "";
        if (Request.QueryString["Key_Number"] != null)
        {
            KeyNo = Request.QueryString["Key_Number"].ToString();
            strget = " Select BUYER_NAME from Export_Order where KEY_NUMBER ='" + KeyNo + "'";
            Buyer = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strget).ToString();
        }
        var cntThread = "0";

        strget = " Select count(*) from  ThreadCalMaster where KeyNumber = '" + KeyNo + "' ";
        cntThread = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strget).ToString();

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "Onload('" + KeyNo + "'," + Buyer + "," + cntThread + ");", true);

    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static ThreadCal_Cl[] BindToStyle(string KeyNo)
    {
        DataTable dtPremises = new DataTable();
        List<ThreadCal_Cl> details = new List<ThreadCal_Cl>();
        string strget = String.Empty;

        strget = " Select S.STYLENO,S.id StyleID from Export_Order_Detail EOD Left join Style S on EOD.STYLE = S.id ";
        strget += " where EOD.KEY_NUMBER ='" + KeyNo + "' ";
        strget += " Group by S.STYLENO,S.id ";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strget).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            ThreadCal_Cl Obj = new ThreadCal_Cl();
            Obj.DataValue = dtrow["STYLENO"].ToString().ToUpper();
            Obj.DataID = dtrow["StyleID"].ToString().ToUpper();
            details.Add(Obj);
        }
        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static ThreadCal_Cl[] BindFromStyleKeyNo(string Buyer, string Style, string type)
    {
        DataTable dtPremises = new DataTable();
        List<ThreadCal_Cl> details = new List<ThreadCal_Cl>();
        string strget = String.Empty;
        if (type == "1")
        {
            strget = " Select S.STYLENO DataValue,S.id DataID from Export_Order_Detail EOD Left join STYLE S on EOD.Style = S.id ";
            strget += " where EOD.KEY_NUMBER in (Select KeyNumber from ThreadCalMaster where Buyer = " + Buyer + ") ";
            strget += " Group by S.STYLENO,S.id Order by STYLENO ";
        }
        if (type == "2")
        {
            strget = " Select EOD.KEY_NUMBER DataValue,EOD.KEY_NUMBER DataID from Export_Order_Detail EOD ";
            strget += " where EOD.KEY_NUMBER in (Select KeyNumber from ThreadCalMaster) and EOD.Style = " + Style;
            strget += " Group by EOD.KEY_NUMBER Order by EOD.KEY_NUMBER ";
        }
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strget).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            ThreadCal_Cl Obj = new ThreadCal_Cl();
            Obj.DataValue = dtrow["DataValue"].ToString().ToUpper();
            Obj.DataID = dtrow["DataID"].ToString().ToUpper();
            details.Add(Obj);
        }
        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string CopyThread(string KeyNumber, string Style, string SampleStage, string Size, string ToStyle, string ThreadType, string ToKeyNo)
    {
        var Compcode = HttpContext.Current.Session["CookieConnection"].ToString();
        var LoginName = HttpContext.Current.Session["LoginName"].ToString();

        string str = " if not exists(Select * from ThreadCalMaster where KeyNumber = '" + ToKeyNo + "' ) ";
        str += "  begin ";
        str += "      Declare @TASrno varchar(50),@NewTASrno int ";
        str += "  Select top 1  @TASrno = TASrno from ThreadCalMaster where KeyNumber = '" + KeyNumber + "' and SampleStage ='" + SampleStage + "' and Size ='" + Size + "' and ThreadType ='" + ThreadType + "' and Style like '%" + Style + "%' ";

        str += "  Select @NewTASrno = isnull(Max(TASrno),0)+1 from ThreadCalMaster ";

        str += "  insert into  ThreadCalMaster(TASrno,Buyer,Style,KeyNumber,SampleStage,Size,AddDate,AddUserName,DTTM,UserName,CompCode,ThreadType) ";
        str += "  Select  @NewTASrno,Buyer,'" + ToStyle + "','" + ToKeyNo + "',SampleStage,(Select TOP 1 S.S1 from STYLE_SIZE_DELIVERY SSD Left Join SIZE_MA S on SSD.SIZE_TYPE = S.id where SSD.KEY_NUMBER = '" + ToKeyNo + "'),Getdate(),'" + LoginName + "',Getdate(),'" + LoginName + "','" + Compcode + "',ThreadType from ThreadCalMaster where TASrno = @TASrno ";

        str += "  insert into ThreadCalDetails(TASrno,Sno,MacType,TType,ThreadType,Colour,SeamLength,Conversionfactor,Threadused,ThreadAvg,Remarks,DTTM) ";
        str += "  Select  @NewTASrno,Sno,MacType,TType,ThreadType,Colour,SeamLength,Conversionfactor,Threadused,ThreadAvg,Remarks,getdate() from ThreadCalDetails where TASrno = @TASrno ";
        str += "  end ";

        var ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();

        return ret;
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static ThreadCal_Cl[] BindSampleSize(string KeyNo, string StyleID)
    {
        DataTable dtPremises = new DataTable();
        List<ThreadCal_Cl> details = new List<ThreadCal_Cl>();
        string strget = String.Empty;

        strget = " Select C.* from SIZE_MA S cross apply ( ";
        strget += "  values  ";
        strget += "  ('S1',S.S1 ), ";
        strget += "  ('S2',S.S2 ), ";
        strget += "  ('S3',S.S3 ), ";
        strget += "  ('S4',S.S4 ), ";
        strget += "  ('S5',S.S5 ), ";
        strget += "  ('S6',S.S6 ), ";
        strget += "  ('S7',S.S7 ), ";
        strget += "  ('S8',S.S8 ), ";
        strget += "  ('S9',S.S9 ), ";
        strget += "  ('S10',S.S10), ";
        strget += "  ('S11',S.S11), ";
        strget += "  ('S12',S.S12),  ";
        strget += "  ('S13',S.S13), ";
        strget += "  ('S14',S.S14), ";
        strget += "  ('S15',S.S15) ";
        strget += "   ) c (SizeRow,Size)  ";
        strget += "  where id =  (Select distinct SSD.SIZE_TYPE from STYLE_SIZE_DELIVERY SSD  ";
        strget += "                     Left Join Export_Order_Detail EOD on SSD.EDP_NUMBER = EOD.EDP_NUMBER ";
        strget += "               where SSD.KEY_NUMBER = '" + KeyNo + "' and EOD.STYLE = " + StyleID + " and SSD.STATUS <>'Cancelled' ";
        strget += "  ) and C.Size <> '' ";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strget).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            ThreadCal_Cl Obj = new ThreadCal_Cl();
            Obj.DataValue = dtrow["Size"].ToString().ToUpper();
            Obj.DataID = dtrow["Size"].ToString().ToUpper();
            details.Add(Obj);
        }
        return details.ToArray();
    }


    public class ThreadCal_Cl
    {
        public string DataValue { get; set; }
        public string DataID { get; set; }

        public string Srno { get; set; }
        public string UserName { get; set; }
        public string BuyerID { get; set; }
        public string StyleId { get; set; }
        public string KeyNumber { get; set; }
        public string SampleStage { get; set; }
        public string SampleSize { get; set; }
        public string TType { get; set; }
        public string Machine { get; set; }
        public string Type { get; set; }
        public string ThreadType { get; set; }
        public string Colour { get; set; }
        public string SeamLength { get; set; }
        public string Conversion { get; set; }
        public string ThreadUsed { get; set; }
        public string ThreadAvg { get; set; }
        public string Remark { get; set; }

    }

}