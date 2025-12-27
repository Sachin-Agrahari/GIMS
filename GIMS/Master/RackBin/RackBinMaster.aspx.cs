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

public partial class Master_RackBinMaster : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    #region Bind Premises
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CPremises[] BindPremises()
    {
        DataTable dt = new DataTable();
        List<CPremises> details = new List<CPremises>();
        string strget = String.Empty;

        //  strget = "select id,PREMISES , CompCode from PREMISES where  Work_Fab ='y'  order by PREMISES "; 
        strget = "select id,PREMISES, CompCode from PREMISES where SHOWINLOGIN ='1'   order by [select] desc";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CPremises Pobj = new CPremises();
            Pobj.PREMISES = dtrow["PREMISES"].ToString();
            Pobj.PREMISESID = dtrow["CompCode"].ToString();
            details.Add(Pobj);
        }
        return details.ToArray();
    }
    public class CPremises
    {
        public string PREMISES { get; set; }
        public string PREMISESID { get; set; }
    }
    #endregion
    #region Bind RACK NO
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static C_Rack[] RackNO(string CompCode)
    {
        DataTable dt = new DataTable();
        List<C_Rack> details = new List<C_Rack>();
        string strget = String.Empty;

        strget = "select distinct Rack,ID from Rack where Compcode='" + CompCode + "' group by ID,Rack";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            C_Rack Pobj = new C_Rack();
            Pobj.Rack = dtrow["Rack"].ToString();
            Pobj.RackID = dtrow["ID"].ToString();
            details.Add(Pobj);
        }
        return details.ToArray();
    }
    public class C_Rack
    {
        public string Rack { get; set; }
        public string RackID { get; set; }
    }
    #endregion
    #region Bind BIN NO
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static C_BinNO[] BinNO(string RackID)
    {
        DataTable dt = new DataTable();
        List<C_BinNO> details = new List<C_BinNO>();
        string strget = String.Empty;
        strget = "select BinName,Capacity from BinMaster where RackID=" + RackID + " group by  BinName,Capacity";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            C_BinNO Pobj = new C_BinNO();
            Pobj.BinName = dtrow["BinName"].ToString();
            Pobj.Capacity = dtrow["Capacity"].ToString();
            details.Add(Pobj);
        }
        return details.ToArray();
    }
    public class C_BinNO
    {
        public string BinName { get; set; }
        public string Capacity { get; set; }
    }
    #endregion
    #region InesrtRackNo
    [WebMethod]
    public static string InesrtRackNo(string CompCode, string Rackno)
    {
        DataTable dt = new DataTable();
        string str = "select * from Rack where Rack='" + Rackno + "' and Compcode='" + CompCode.Trim() + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
        string ret = "";
        if (dt.Rows.Count > 0)
        {
            ret = "0";

        }
        else
        {
            string Insert = "insert into Rack(Rack,Compcode)values('" + Rackno + "','" + CompCode + "')";
            ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, Insert).ToString();
        }
        return ret.ToString();
    }
    #endregion
    #region InesrtBinNo
    [WebMethod]
    public static IDC[] GetBinID(string CompCode, string Rackno)
    {
        DataTable dt = new DataTable();
        string str = "select ID from Rack where Rack='" + Rackno + "' and Compcode='" + CompCode.Trim() + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
        List<IDC> details = new List<IDC>();
        foreach (DataRow dtrow in dt.Rows)
        {
            IDC Obj = new IDC();
            Obj.ID = dtrow["ID"].ToString();
            details.Add(Obj);
        }
        return details.ToArray();
    }
    public class IDC
    {
        public string ID { get; set; }
    }
    #endregion
    #region InesrtbimNO
    [WebMethod]
    public static string InesrtBinNo(string RackID, string BinNO ,string Capacity)
    {
        DataTable dt = new DataTable();
        string str = " select * from BinMaster where RackID='" + RackID + "' and BinName='" + BinNO.Trim() + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
        string ret = "";
        if (dt.Rows.Count > 0)
        {
            ret = "0";

        }
        else
        {
            string Insert = "insert into BinMaster (BinName,RackID,Capacity)values('" + BinNO + "','" + RackID + "'," + Capacity + ")";
            ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, Insert).ToString();
        }
        return ret.ToString();
    }
    #endregion
    #region Bind Report
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CStockReport[] BindStock(string BinName, string Rack, string Compcode)
    {
        DataTable dt = new DataTable();
        if (Rack == "-Select-")
        {
            Rack = "";
        }
        List<CStockReport> details = new List<CStockReport>();
        string str = "select BM.BinName,BM.Capacity,R.Rack,R.Compcode,P.PREMISES from BinMaster BM right join Rack R on R.ID=BM.RackID left join PREMISES P on R.Compcode= p.CompCode "
            + "where ( '" + Compcode.Trim() + "'='' or R.Compcode='" + Compcode.Trim() + "') and ('" + Rack.Trim() + "'='' or Rack='" + Rack.Trim() + "')  group by BM.BinName,R.Rack,R.Compcode,P.PREMISES,BM.Capacity order by Rack desc";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CStockReport Obj = new CStockReport();
            Obj.BinName = dtrow["BinName"].ToString();
            Obj.Rack = dtrow["Rack"].ToString();
            Obj.Compcode = dtrow["PREMISES"].ToString();
            Obj.Capacity = dtrow["Capacity"].ToString();
            details.Add(Obj);
        }
        return details.ToArray();
    }
    public class CStockReport
    {
        public string BinName { get; set; }
        public string Rack { get; set; }
        public string Compcode { get; set; }
        public string Capacity { get; set; }
    }

    #endregion

}