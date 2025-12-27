using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Data;
using System.Configuration;
using Microsoft.ApplicationBlocks.Data;
using System.Data.SqlClient;
using System.Security;
using System.Net.Mail;
using System.Text;
using System.Threading;


/// <summary>
/// Summary description for CommanClass
/// </summary>
/// 

public class CommanClass
{

    public string IP = "";
    public string code = "";
    public string BuyerId = "";
    public string PartyValue = "";
    public string ProcessName = "";
    public string ProcessOrderName = "";
    public string ProcessNameAgainstOrder = "";
    public string GetDeliveryDate = "";
    public int UpdatelogFlag = 0;
    public string Process_Name = "";
    public string jobType = "";
    public string JobTypeRec = "";
    public string AddDays = "";
    public string Holidays = "";

    public string GetComputer_LanIP()
    {
        string strHostName = System.Net.Dns.GetHostName();

        IPHostEntry ipEntry = System.Net.Dns.GetHostEntry(strHostName);

        foreach (IPAddress ipAddress in ipEntry.AddressList)
        {
            if (ipAddress.AddressFamily.ToString() == "InterNetwork")
            {
                IP = ipAddress.ToString();
            }
        }

        return IP;

    }
    private readonly Random _random = new Random();

    // Generates a random number within a range.      
    public int RandomNumber(int min, int max)
    {
        return _random.Next(min, max);
    }

    public void CheckStatusT()
    {
        int mvTime = 0;
        string strSQL = string.Empty;
        //strSQL = "Select * From CheckStatus";
        //DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strSQL).Tables[0];

        //string AppPort = ConfigurationManager.AppSettings["AppPort"].ToString();
        //if (AppPort == "192.168.41.4:89")
        //{
        //    foreach (DataRow Row in dt.Rows)
        //    {
        //        mvTime = RandomNumber(Convert.ToInt32(Row["MinTime"]), Convert.ToInt32(Row["mvTime"]));
        //        Thread.Sleep(mvTime);
        //    }
        //}
    }

    public bool CheckPermission(string PageName, string Permission)
    {
        bool ret = false;
        string strSQL = string.Empty;
        strSQL = "Select * from dbo.[Fun_GetPermissions]('" + HttpContext.Current.Session[""] + "','" + PageName + "','" + Permission + "') ";
        if (Permission != "")
            strSQL += " where PermissionName = '" + Permission + "' ";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strSQL).Tables[0];

        if (dt.Rows.Count > 0)
        {
            ret = true;
        }
        return ret;
    }

    public void PageAuthentication()
    {
        string URL = HttpContext.Current.Request.Url.AbsoluteUri;
        string UserName = "";
        if (HttpContext.Current.Session["LoginName"] != null)
        {
            UserName = HttpContext.Current.Session["LoginName"].ToString();
            string abs = "http://" + HttpContext.Current.Request.Url.Authority + "/";
            URL = URL.Replace(abs, "");
        }

        string Query = "Select id,isnull(SessionCheck_Flag,0) SessionCheck_Flag from ol_tblmainmenu where";
        Query += "  URL='" + URL + "' and isnull(SessionCheck_Flag,0)=1 ";

        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Query).Tables[0];

        if (dt.Rows.Count > 0)
        {
            Query = "Select id,isnull(SessionCheck_Flag,0) SessionCheck_Flag from ol_tblmainmenu where  ID";
            Query += " in (select MenuID from TBL_USER_Permissions_New where LOGIN_NAME ='" + UserName + "'  and isnull(VIEW_PAGE,0)=1)";
            Query += " and  URL='" + URL + "' and isnull(SessionCheck_Flag,0)=1 ";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Query).Tables[0];
            if (dt.Rows.Count == 0)
            {
                HttpContext.Current.Response.Redirect("~/errorpage.aspx");
            }
        }


    }


    public DataTable GetExtaPer(string key_Number)
    {
        string str = string.Empty;
        str += "select top 1 EXTRA_PER from Export_Order_Detail where KEY_NUMBER='" + key_Number + "'  ";
        DataTable dt = new DataTable();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        return dt;
    }
    public DataTable SelectJobber(string style, string Dept, string Premises)
    {
        string str = string.Empty;
        str += "select  distinct PTY_MT.NAME,PTY_MT.Id from production left join  PTY_MT on PTY_MT.Id=Production.party ";
        str += " left join Export_Order_Detail eod on eod.KEY_NUMBER=Production.keyNo and eod.EDP_NUMBER=Production.edpNo ";
        str += " left join [STYLE]  on [STYLE].id= eod.[STYLE] where [STYLE].id='" + style + "' and poProcessType='" + Dept + "' and production.CompCode='" + Premises + "' ";
        DataTable dt = new DataTable();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        return dt;
    }
    public string GetDaysLimit(string code, string date)
    {
        string str = string.Empty;
        str = "select adddays from jobcode where  code='" + code + "'";
        DataTable dt = new DataTable();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        if (dt.Rows.Count > 0)
        {
            AddDays += dt.Rows[0]["adddays"].ToString();
        }
        DataTable dtdate = new DataTable();  //Check Holidays
        string str2 = string.Empty;
        str2 = "select * from HOLIDAY_1 where   HOLIDAYS='" + date + "' ";
        dtdate = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str2).Tables[0];
        if (dtdate.Rows.Count > 0)
        {
            AddDays += ", " + dtdate.Rows[0]["HOLIDAYS"].ToString();
        }
        else
        {
            AddDays += ", " + "0";
        }
        return AddDays;
    }
    public string GetProcessType(int OrderCode)
    {
        switch (OrderCode)
        {

            case 4:
                code = "3";
                break;
            case 12:
                code = "5";
                break;
            case 16:
                code = "13";
                break;
            case 93:
                code = "3";
                break;
            case 30:
                code = "5";
                break;
        }
        return code;


    }
    public string GetProcessName(int RecCode)
    {
        switch (RecCode)
        {

            case 3:
                ProcessName = "Cutting";
                break;
            case 5:
                ProcessName = "Sewing";
                break;
            case 80:
                ProcessName = "Packing";
                break;
            case 94:
                ProcessName = "Embroidery";
                break;
            case 33:
                ProcessName = "Washing";
                break;
            case 13:
                ProcessName = "Finishing";
                break;
        }
        return ProcessName;


    }
    public string GetProcessNameOrder(int OrderCode)
    {
        switch (OrderCode)
        {

            case 2:
                ProcessOrderName = "Cutting";
                break;
            case 4:
                ProcessOrderName = "Sewing";
                break;
            case 16:
                ProcessOrderName = "Packing";
                break;
            case 93:
                ProcessOrderName = "Embroidery";
                break;
            case 30:
                ProcessOrderName = "Washing";
                break;
            case 12:
                ProcessOrderName = "Finishing";
                break;
        }
        return ProcessOrderName;


    }
    public DataTable GetPartyInfo(int id)
    {
        DataTable dt = new DataTable();
        string str = string.Empty;
        str = "select NAME,ADDRESS_1,State from PTY_MT where id='" + id + "' ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        return dt;
    }
    public DataTable GetOrderNo(string compcode, int id, string processId)
    {
        DataTable dt = new DataTable();
        string str = string.Empty;
        str = " select distinct  Ch_Ord_No from Production ";
        str += "left join  PREMISES on PREMISES.CompCode=Production.CompCode ";
        str += "left join PTY_MT on PTY_MT.Id=Production.party where   PTY_MT.Id='" + id + "'  and isnull(GST_BillNo,'') =='' and isnull(Tax_Invoice_No,'') ==''  and Production.CompCode='" + compcode + "' and poprocessType='" + processId + "'   order by  Ch_Ord_No desc";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        return dt;
    }
    public DataTable GetChallanDetail(string PO_Number)
    {

        DataTable dt = new DataTable();
        string str = string.Empty;
        str += "select top 1  Ch_Ord_No,CompCode, convert(varchar(15),Ch_Ord_Dt,110)ch_Ord_Dt,party,edpno,factoryPrefix,keyno,poprocessType,GST_BillNo,GST_ApproxVal from Production NOLock where Ch_Ord_No='" + PO_Number + "'  ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        return dt;
    }
    public string GetBuyerName(string id)
    {
        DataTable dt = new DataTable();
        string str = string.Empty;
        str += "select alias from pty_mt where id='" + id + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        if (dt.Rows.Count > 0)
        {
            BuyerId = dt.Rows[0]["alias"].ToString();
        }
        return BuyerId;
    }

    public string GetStyleName(string id)
    {
        DataTable dt = new DataTable();
        string str = string.Empty;
        str += "select STYLENO from Style where id='" + id + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        if (dt.Rows.Count > 0)
        {
            str = dt.Rows[0]["STYLENO"].ToString();
        }
        return str;
    }

    public string UpdatePartyCopy(string challanNo)
    {
        DataTable dtrec = new DataTable();
        string str = string.Empty;
        str += "select  Ch_Ord_No,CompCode, convert(varchar(15),Ch_Ord_Dt,110)ch_Ord_Dt,party,edpno,factoryPrefix,keyno,poprocessType from Production where Ch_Ord_No='" + challanNo + "' ";
        dtrec = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        // return dt;
        //  DataTable dtrec= GetChallanDetail(challanNo, edp_no);
        if (dtrec.Rows.Count > 0)
        {
            int ret = 0;
            string str1 = string.Empty;
            str1 += "update production set party_copy='Y' where ch_ord_no='" + challanNo + "' and keyNo='" + dtrec.Rows[0]["keyNo"].ToString() + "' and edpno='" + dtrec.Rows[0]["edpno"].ToString() + "' and poprocessType='" + dtrec.Rows[0]["poprocessType"] + "'";
            ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str1);
            PartyValue = "1";
        }
        return PartyValue;
    }
    public string GetProcessNameAgainstOrder(int code)
    {
        switch (code)
        {
            case 4:
                ProcessNameAgainstOrder = "CUTTING RECEIVED";
                break;
            case 93:
                ProcessNameAgainstOrder = "CUTTING RECEIVED";
                break;
            case 12:
                ProcessNameAgainstOrder = "FABRICATION RECEIVED";
                break;
            case 16:
                ProcessNameAgainstOrder = "FINISHING RECEIVED";
                break;
            case 30:
                ProcessNameAgainstOrder = "FABRICATION RECEIVED";
                break;
        }
        return ProcessNameAgainstOrder;
    }
    public string GetDeliveryDateFun(string key_number)
    {
        string str = string.Empty;
        str = "SELECT CONVERT(varchar(15), MIN(FIRST_DELIVERY_DATE),106)FIRST_DELIVERY_DATE FROM STYLE_SIZE_DELIVERY  WHERE KEY_NUMBER='" + key_number + "'";
        DataTable dt = new DataTable();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        if (dt.Rows.Count > 0)
        {
            GetDeliveryDate = dt.Rows[0]["FIRST_DELIVERY_DATE"].ToString();
        }
        return GetDeliveryDate;
    }
    public DataTable GetSizeType(string key_no)
    {
        DataTable dt = new DataTable();
        string str = string.Empty;
        str += "select top 1 SIZE_TYPE from STYLE_SIZE_DELIVERY where KEY_NUMBER='" + key_no + "'  ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        return dt;
    }

    public DataTable GetSizeId(string edp_number)
    {
        DataTable dt = new DataTable();
        string str = string.Empty;
        str += "select top 1 SIZE_TYPE from STYLE_SIZE_DELIVERY where  EDP_NUMBER in ( select item from dbo.Split('" + edp_number + "',','))   ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        return dt;
    }

    public DataTable GetEdpNo(string key_number)
    {
        string str = string.Empty;
        DataTable dt = new DataTable();
        str = "Select stuff((SELECT ',' + IsNull(edp_Number,'') FROM export_order_detail where key_number='" + key_number + "'  group by edp_Number FOR XML PATH('')),1,1,'') Edp_number  ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        return dt;
    }

    public DataTable GetEdpNo(string key_number, string Style)
    {
        string str = string.Empty;
        DataTable dt = new DataTable();
        str = "Select stuff((SELECT ',' + IsNull(edp_Number,'') FROM export_order_detail where key_number='" + key_number + "' and Style=" + Style + "  group by edp_Number FOR XML PATH('')),1,1,'') Edp_number  ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        return dt;
    }

    public int Update_StyleAvgLog(string currdate, string challanNo)
    {
        string strTimeCheck = string.Empty;
        strTimeCheck = "select * from Style_Fabric_Avg_Log where time_check='" + currdate + "'";
        DataTable dttimecheck = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["connectionString"].ToString(), CommandType.Text, strTimeCheck).Tables[0];
        if (dttimecheck.Rows.Count > 0)
        {
            for (int j = 0; j < dttimecheck.Rows.Count; j++)
            {

                string strupdate = "update Style_Fabric_Avg_Log set ch_ord_no='" + challanNo + "' where time_check='" + dttimecheck.Rows[j]["Time_check"].ToString() + "'  and ch_ord_no = '' ";
                UpdatelogFlag = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strupdate);
            }
        }
        return UpdatelogFlag;

    }
    public int Update_StyleAvgLog_new(string currdate, string challanNo, string key_number, string Type, string StyleID)
    {
        string strTimeCheck = string.Empty;
        strTimeCheck = "select * from Style_Fabric_Avg_Log where time_check='" + currdate + "' and key_number='" + key_number + "' and Type='" + Type + "' and StyleID=" + StyleID + "";
        DataTable dttimecheck = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["connectionString"].ToString(), CommandType.Text, strTimeCheck).Tables[0];
        if (dttimecheck.Rows.Count > 0)
        {
            for (int j = 0; j < dttimecheck.Rows.Count; j++)
            {
                string strupdate = "update Style_Fabric_Avg_Log set ch_ord_no='" + challanNo + "' where time_check='" + dttimecheck.Rows[j]["Time_check"].ToString() + "'";
                strupdate += " and key_number='" + key_number + "' and Type='" + Type + "'  and ch_ord_no = '' and StyleID=" + StyleID + " ";
                UpdatelogFlag = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strupdate);
            }
        }
        return UpdatelogFlag;
    }
    public string GetProcess_Name(string code)
    {
        string str = string.Empty;
        str = "SELECT UPPER(JOB) jobName,* FROM JOBCODE WHERE CODE ='" + code + "'";
        DataTable dt = new DataTable();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        if (dt.Rows.Count > 0)
        {
            Process_Name = dt.Rows[0]["jobName"].ToString();
        }
        return Process_Name;
    }
    public string GetJobber(int Dept)
    {
        switch (Dept)
        {
            case 2:
                jobType = "Cutter";
                break;
            case 493:
                jobType = "Cutter";
                break;
            case 494:
                jobType = "Cutter";
                break;
            case 4:
                jobType = "Fabric";
                break;
            case 286:
                jobType = "Fabric";
                break;
            case 12:
                jobType = "Finish";
                break;
            case 16:
                jobType = "Pack";
                break;
            case 93:
                jobType = "Embro";
                break;
            case 94:
                jobType = "Embro";
                break;
            case 30:
                jobType = "Wash";
                break;
        }
        return jobType;
    }
    public string GetJobberRec(int Dept)
    {
        switch (Dept)
        {
            case 3:
                JobTypeRec = "Cutter";
                break;
            case 34:
                JobTypeRec = "Cutter";
                break;
            case 5:
                JobTypeRec = "Fabric";
                break;
            case 45:
                JobTypeRec = "Fabric";
                break;
            case 13:
                JobTypeRec = "Finish";
                break;
            case 48:
                JobTypeRec = "Finish";
                break;
            case 80:
                JobTypeRec = "Pack";
                break;
            case 118:
                JobTypeRec = "Pack";
                break;
            case 94:
                JobTypeRec = "Embro";
                break;
            case 33:
                JobTypeRec = "Wash";
                break;
            case 158:
                JobTypeRec = "Wash";
                break;
            default:
                JobTypeRec = "MIS";
                break;
        }
        return JobTypeRec;
    }
    public DataTable GetLineAndHour(string ChallanNo)
    {
        string str = string.Empty;
        DataTable dt = new DataTable();
        str = "select [lineNo].[lineNo],Hour_no from Production left join [lineNo] on [lineNo].id=Production.[lineNo] where Ch_Ord_No='" + ChallanNo + "'  ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        return dt;
    }
    #region FillStyle

    public DataTable FillStyle(string processType, string compcode)
    {
        string str = string.Empty;
        str += "select distinct eod.STYLE styleid,[STYLE].STYLENO stylename from Production inner join EXPORT_ORDER EO on EO.KEY_NUMBER = Production.keyNo and ( EO.ShippedStatus <> 1 OR Final_Ship_Date > DateAdd(dd,-(Select [Days]  from ol_ProductionEntrydays ),GETDATE())) ";
        str += " left join  Export_Order_Detail eod on eod.KEY_NUMBER =Production.keyNo and eod.EDP_NUMBER=Production.edpNo ";
        str += " left join [STYLE] on [STYLE].id=eod.[STYLE]  where poProcessType='" + processType + "'   and production.CompCode='" + compcode + "'   and Entry_dt >= '01-01-2014' order by [STYLE].STYLENO desc  ";
        DataTable dt = new DataTable();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        return dt;
    }

    public DataTable FillStyle(string processType, string compcode, string Special)
    {
        DataTable dt = new DataTable();
        if (Special == "1")
        {
            string str = string.Empty;
            str += "select distinct eod.STYLE styleid,[STYLE].STYLENO stylename from Production inner join EXPORT_ORDER EO on EO.KEY_NUMBER = Production.keyNo and ( EO.ShippedStatus <> 1 OR Final_Ship_Date > DateAdd(dd,-(Select SpecialDays  from ol_ProductionEntrydays ),GETDATE())) ";
            str += " left join  Export_Order_Detail eod on eod.KEY_NUMBER =Production.keyNo and eod.EDP_NUMBER=Production.edpNo ";
            str += " left join [STYLE] on [STYLE].id=eod.[STYLE]  where poProcessType='" + processType + "'   and production.CompCode='" + compcode + "'   and Entry_dt >= '01-01-2014' order by [STYLE].STYLENO desc  ";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        }
        else
            dt = FillStyle(processType, compcode);

        return dt;
    }

    public DataTable FillStyleOutHouse(string processType, string compcode)
    {
        string str = string.Empty;
        str += "select distinct eod.STYLE styleid,[STYLE].STYLENO stylename from Production ";
        str += " left join  EXPORT_ORDER eod on eod.KEY_NUMBER =Production.keyNo  ";
        str += " left join [STYLE] on [STYLE].id=eod.[STYLE] ";
        str += " left join pty_mt on pty_mt.id=production.party";
        str += " where poProcessType='" + processType + "' and isnull(pty_mt.UnitInHouse,0)=0 ";
        str += " and production.CompCode='" + compcode + "'  order by eod.STYLE desc  ";
        DataTable dt = new DataTable();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        return dt;
    }

    public DataTable FillOrderNo(string style, string party, string Dept)
    {
        string str = string.Empty;
        str += "  select distinct Ch_Ord_No from Production left join Export_Order_Detail  eod ";
        str += "   on eod.KEY_NUMBER=Production.keyNo and eod.EDP_NUMBER=Production.edpNo ";
        str += " left join [STYLE] on [STYLE].id=eod.[STYLE] left join PTY_MT on PTY_MT.Id=Production.party where  eod.STYLE='" + style + "'  and PTY_MT.Id='" + party + "' and poProcessType='" + Dept + "' order by Ch_Ord_No desc";
        DataTable dt = new DataTable();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        return dt;
    }
    #endregion
    public DataTable GetQuantity(string Dep_id, string styleId, string Premises, string key_Number)
    {
        string str = string.Empty;
        DataTable dt = new DataTable();
        SqlParameter[] param = new SqlParameter[4];
        param[0] = new SqlParameter("@processId", SqlDbType.VarChar);
        param[0].Value = Dep_id;

        param[1] = new SqlParameter("@StyleId", SqlDbType.VarChar);
        param[1].Value = styleId;

        param[2] = new SqlParameter("@loginPremises", SqlDbType.VarChar);
        param[2].Value = Premises;

        param[3] = new SqlParameter("@key_number", SqlDbType.VarChar);
        param[3].Value = key_Number;

        //str = "sp_getBOQuantity '"+Dep_id+"', '"+styleId+"' ,'"+Premises+"','"+key_Number+"'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_getBOQuantity", param).Tables[0];
        return dt;
    }
    public DataTable FillJobberEditMode(string Dept, string Compcode, string style)
    {
        string str = string.Empty;
        str += " select * from(select '0' as Id, '- Select -' as NAME union select distinct PTY_MT.Id,PTY_MT.NAME  from Production left join PTY_MT on PTY_MT.Id=Production.party   ";
        str += " left join Export_Order_Detail eod on eod.KEY_NUMBER=Production.keyNo and eod.EDP_NUMBER=Production.edpNo ";
        str += " left join [STYLE] on [STYLE].id=eod.[STYLE] ";
        str += " where poProcessType='" + Dept + "'  and Production.CompCode='" + Compcode + "'  and eod.[STYLE]= 	'" + style + "' ";
        //  str += " and Production.Ch_Ord_No not in (Select isnull(P.orderNo,'') from Production P where P.keyNo = Production.keyNo ) ";
        str += "   )p   order by NAME ";
        DataTable dt = new DataTable();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        return dt;
    }
    public DataTable FillJobberByProcStyleBase(string compcode, string ProcessCode, string StyleID, string Type)
    {
        string str = string.Empty;
        DataTable dt = new DataTable();
        SqlParameter[] param = new SqlParameter[4];
        param[0] = new SqlParameter("@compcode", SqlDbType.VarChar);
        param[0].Value = compcode;

        param[1] = new SqlParameter("@processCode", SqlDbType.VarChar);
        param[1].Value = ProcessCode;

        param[2] = new SqlParameter("@styleId", SqlDbType.VarChar);
        param[2].Value = StyleID;

        param[3] = new SqlParameter("@Type", SqlDbType.VarChar);
        param[3].Value = Type;

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_fillJobberStyleBase", param).Tables[0];
        return dt;
    }

    public DataTable FillChallanNoBasedStyle(string Dept, String CompCode, string Style)
    {
        string str = string.Empty;

        if (Style != "0")
        {
            str += " select distinct   Ch_Ord_No from Production   left join Export_Order_Detail eod on eod.KEY_NUMBER=Production.keyNo and eod.EDP_NUMBER=Production.edpNo ";
            str += " where poProcessType  ='" + Dept + "'    and  Production.CompCode='" + CompCode + "' and eod.STYLE ='" + Style + "' ";
            //str += " and Production.Ch_Ord_No not in (Select isnull(P.orderNo,'') from Production P where P.keyNo = Production.keyNo ) ";
            str += " order by Ch_Ord_No  desc";
        }
        else
        {
            str += " select distinct   Ch_Ord_No from Production   left join Export_Order_Detail eod on eod.KEY_NUMBER=Production.keyNo and eod.EDP_NUMBER=Production.edpNo ";
            str += " where poProcessType  ='" + Dept + "'    and  Production.CompCode='" + CompCode + "' and Ch_Ord_Dt>DATEADD(dd,-5,GETDATE()) ";
            //str += " and Production.Ch_Ord_No not in (Select isnull(P.orderNo,'') from Production P where P.keyNo = Production.keyNo ) ";
            str += " order by Ch_Ord_No  desc";
        }

        DataTable dt = new DataTable();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        return dt;

    }

    public DataTable GetJobberCodeBasedOnChallan(string Challano, string Dept)
    {
        string str = string.Empty;
        str += "  select  distinct  PTY_MT.NAME,PTY_MT.Id from  Production left join PTY_MT on PTY_MT.Id=Production.party  where Ch_Ord_No='" + Challano + "' and poprocessType='" + Dept + "' ";
        DataTable dt = new DataTable();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        return dt;
    }
    public DataTable FillDefaultChallanNo(string Dept, string compcode)
    {
        string str = string.Empty;
        //str+="  select distinct Ch_Ord_No from  Production    left join STYLE_SIZE_DELIVERY ssd on ssd.KEY_NUMBER =Production.keyNo and ssd.EDP_NUMBER=Production.edpNo ";
        //str+=" where poProcessType='"+Dept+"'   and ssd.[STATUS] in ('Un Shipped','Partial') and ssd.[STATUS] <> 'Cancelled'  and  Production.CompCode='"+compcode+"' order by Ch_Ord_No desc ";
        DataTable dt = new DataTable();
        str = "sp_BindDefaultChallan '" + Dept + "','" + compcode + "' ";
        // dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        return dt;

    }
    public DataTable FillDefaultChallanNoOutHouse(string Dept, string compcode)
    {
        string str = string.Empty;
        //str+="  select distinct Ch_Ord_No from  Production    left join STYLE_SIZE_DELIVERY ssd on ssd.KEY_NUMBER =Production.keyNo and ssd.EDP_NUMBER=Production.edpNo ";
        //str+=" where poProcessType='"+Dept+"'   and ssd.[STATUS] in ('Un Shipped','Partial') and ssd.[STATUS] <> 'Cancelled'  and  Production.CompCode='"+compcode+"' order by Ch_Ord_No desc ";
        DataTable dt = new DataTable();
        str = "sp_BindOrderNoHouse '" + Dept + "','" + compcode + "' ";
        // dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        return dt;
    }
    public DataTable GetTimeCheck(string Dept, string CompCode)
    {
        string str = string.Empty;
        str += " select distinct TimeCheck, PREMISES.CompCode,JOBCODE.AddDays  from PREMISES, JOBCODE where PREMISES.CompCode='" + CompCode + "' and JOBCODE.CODE='" + Dept + "' ";
        DataTable dt = new DataTable();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        return dt;
    }

    public DataTable GetTimeCheckOthers(string Dept, string CompCode)
    {
        string str = string.Empty;
        str += " select distinct TimeCheck_Others, PREMISES.CompCode,JOBCODE.AddDays,case when JOB LIke '%Dispatch%' then 1 else 0 end Type  from PREMISES, JOBCODE where PREMISES.CompCode='" + CompCode + "' and JOBCODE.CODE='" + Dept + "' ";
        DataTable dt = new DataTable();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        return dt;
    }

    public string GetHoliDays(string Date)
    {
        DataTable dtdate = new DataTable();  //Check Holidays
        string str2 = string.Empty;
        str2 = "select * from HOLIDAY_1 where   HOLIDAYS='" + Date + "' ";
        dtdate = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str2).Tables[0];
        if (dtdate.Rows.Count == 0)
            return "";
        else
            return dtdate.Rows[0][0].ToString();
    }
    public DataTable HoliDays(string Date)
    {
        DataTable dtdate = new DataTable();  //Check Holidays
        string str2 = string.Empty;
        str2 = "select * from HOLIDAY_1 where   HOLIDAYS='" + Date + "' ";
        dtdate = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str2).Tables[0];
        return dtdate;
    }
    public DataTable FillJob_CheckList()
    {
        string str = string.Empty;
        str = "select COde,JOB from JOBCODE  group by code,job order by job asc";
        DataTable dt = new DataTable();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        return dt;
    }
    public DataTable FillJobberList(string Code)
    {
        string str = string.Empty;
        str = "select COde,JOB from JOBCODE where code in( select item from dbo.split('" + Code + "',','))  group by code,job order by job asc";
        DataTable dt = new DataTable();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        return dt;
    }
    public DataTable FillBuyer()
    {
        string str = string.Empty;
        str = "select pty_mt.Id,NAME,Alias from PTY_MT inner join EXPORT_ORDER eo on eo.BUYER_NAME=PTY_MT.Id inner join Production on Production.keyNo=eo.KEY_NUMBER where    Job_Buyer in ('B','J')  group by NAME,pty_mt.Id,Alias order by name";
        DataTable dt = new DataTable();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        return dt;
    }
    public DataTable FillStyle(string Buyer)
    {
        string str = string.Empty;
        str = " select  STYLENO,[STYLE].id from [STYLE] inner join Export_Order_Detail eod on eod.[STYLE]=[STYLE].id inner join export_order  eo on eo.key_number=eod.key_number where  [Buyer]='" + Buyer + "' and Job_Buyer in ('B','J') group by STYLENO,[STYLE].id order by styleno";
        DataTable dt = new DataTable();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        return dt;
    }
    public DataTable GetPremises(string Dept)
    {
        DataTable dtRecipie = null;
        //Premises objRecipie;
        string str = "";
        str = str + "Select id,PREMISES,RTRIM(LTRIM(CompCode)) CompCode  from Premises where  Work_Prod = 'y' ";
        if (Dept == "3")
            str = str + "AND RTRIM(LTRIM(CompCode)) in  (select ie_premises from  LINKER.dbo.ie_premises  where Cut<>'N/A')";
        else if (Dept == "94" || Dept == "166" || Dept == "196" || Dept == "200")
            str = str + "AND RTRIM(LTRIM(CompCode)) in  (select ie_premises from  LINKER.dbo.ie_premises  where Emb<>'N/A')";
        else if (Dept == "13")
            str = str + "AND RTRIM(LTRIM(CompCode)) in  (select ie_premises from  LINKER.dbo.ie_premises  where Fin<>'N/A')";
        else if (Dept == "33")
            str = str + "AND RTRIM(LTRIM(CompCode)) in  (select ie_premises from  LINKER.dbo.ie_premises  where Was<>'N/A')";
        else if (Dept == "80")
            str = str + "AND RTRIM(LTRIM(CompCode)) in  (select ie_premises from  LINKER.dbo.ie_premises  where Pac<>'N/A')";
        else if (Dept == "5")
            str = str + "AND RTRIM(LTRIM(CompCode)) in  (select CASE WHEN ie_premises='RCMYP' THEN 'RC108' ELSE ie_premises END as 'ie_premises' from  LINKER.dbo.ie_premises  where Sew<>'N/A')";
        dtRecipie = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        return dtRecipie;
    }
    public string GetCompCode_PremisesID(string premisesid)
    {
        string strget = "select id,PREMISES , CompCode from PREMISES where SHOWINLOGIN ='1' and id='" + premisesid + "'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget).Tables[0];
        return dt.Rows[0]["CompCode"].ToString();
    }
    public float GetApproxCostRate(string Key_Number, string Dept, string Party)
    {
        DataTable dt = new DataTable();
        float OldCost = 0;
        string str = "Select isnull(Max(Cost),0) MaxCost from Production where isnull(Cost,0) <>0 and Keyno='" + Key_Number + "' and poProcessType='" + Dept + "' and party='" + Party + "'";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        if (dt.Rows.Count > 0)
        {
            OldCost = float.Parse(dt.Rows[0]["MaxCost"].ToString());
        }
        return OldCost;
    }

    public void SendMail(string MailHtml, string MsgSubject, string To_ID, string CC_ID, string BCC_ID)
    {
        string str = "Select * from company where isnull(DemoComp,'') = 'Y' ";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        if (dt.Rows.Count > 0)
        {
            return;
        }

        MailMessage msg = new MailMessage();
        var fromAddress = "";// "gimsmail@richagroup.com";
        fromAddress = ConfigurationManager.AppSettings["GIMSMail"].ToString();

        var toAddress = "";
        string fromPassword = ConfigurationManager.AppSettings["GIMSMailPassword"].ToString();// "gimsmail";

        string subject = MsgSubject;

        To_ID = string.Join(",", To_ID.Split(';').Distinct().ToArray()).TrimStart(',').TrimEnd(',');

        CC_ID = string.Join(",", CC_ID.Split(';').Distinct().ToArray()).TrimStart(',').TrimEnd(',');
        BCC_ID = string.Join(",", BCC_ID.Split(';').Distinct().ToArray()).TrimStart(',').TrimEnd(',');

        toAddress = To_ID;

        var smtp = new System.Net.Mail.SmtpClient();
        {
            smtp.Host = ConfigurationManager.AppSettings["MailHostName"].ToString(); //"192.168.41.11";
            smtp.Port = 25;
            smtp.EnableSsl = false;
            smtp.DeliveryMethod = System.Net.Mail.SmtpDeliveryMethod.Network;
            smtp.Credentials = new NetworkCredential(fromAddress, fromPassword);
            smtp.Timeout = 20000;
        }

        msg = new MailMessage(fromAddress, To_ID, subject, MailHtml);

        if (CC_ID != "")
        {
            MailAddress cc = new MailAddress(CC_ID);
            msg.CC.Add(cc);
        }

        if (BCC_ID != "")
        {
            MailAddress bcc = new MailAddress(BCC_ID);
            msg.Bcc.Add(bcc);
        }

        msg.IsBodyHtml = true;
        smtp.Send(msg);
    }

    public void AccountLockMail(string UserName, string CompanyName, string PremisesName)
    {
        string strHTML = "", MsgSubject = "", To_ID = "", CC_ID = "", BCC_ID = "";
        // Boolean SEND_MAIL;

        strHTML = strHTML + "<html><Head></Head>";
        strHTML = strHTML + "<body>";

        MsgSubject = " Account Locked ";
        strHTML = strHTML + "This is to inform you that below account has been locked due to 2 bad login attempts.<BR><BR>";

        strHTML = strHTML + "<font size=4><B>" + " Login: " + "</B>" + UserName + "</font><BR>";
        strHTML = strHTML + "<font size=4><B>" + " Company: " + "</B>" + CompanyName + "</font><BR>";
        strHTML = strHTML + "<font size=4><B>" + "   Premises: " + "</B>" + PremisesName + "</font><BR>";
        strHTML = strHTML + "<br><br><b> Administrator</b><br><br><br><hr>";
        strHTML = strHTML + "Note : This is a GIMS Generated Message, Pls Don't Reply to it.";
        strHTML = strHTML + "</body>";
        strHTML = strHTML + "</html>";

        To_ID = "";
        CC_ID = "";
        BCC_ID = "";

        string str = "Select * From User_Lock_mail";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        foreach (DataRow row in dt.Rows)
        {
            To_ID += row["MailID"].ToString();
            CC_ID += row["CCID"].ToString();
            BCC_ID += row["BCCID"].ToString();
        }
        BCC_ID += ";pnagar@richagroup.com";

        SendMail(strHTML, MsgSubject, To_ID, CC_ID, BCC_ID);

    }

    public string ShippedStyleReport(DataSet ds, string FDate, string TDate, string ShortShippedQty, string DDLCutToShip, string ShortShipped, string MailFlag, string Remark, string ChkShowRemark)
    {
        DataTable dt = ds.Tables[0];

        StringBuilder StrRep = new StringBuilder();
        StrRep.Append("<table id='Tblmain' border='1' cellspacing='0' class='cell-border tblGD' cellpadding='3' bordercolor='#7e7e7e' style='font-size:12px;border-collapse: collapse;width:100%' >");
        StrRep.Append("<thead>");

        StrRep.Append("<html>");
        StrRep.Append("<body>");
        //StrRep.Append("This is to inform you that following Items are Shipped On " & Format(DD, "dd-MM-yyyy") & " , from"
        //StrRep.Append("    This is to inform you that following Items are Shipped On " & Format(DD, "dd-MM-yyyy") & " , from");

        //StrRep.Append("<font size=4>" + " Richagroup " + "");
        //StrRep.Append("<br><br>");
        //StrRep.Append("<font size=3>" + "Details are Given Below:-" + "");
        //StrRep.Append("<br><br>");

        StrRep.Append("<table style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;' >");

        if (MailFlag != "1")
        {
            StrRep.Append("<tr>");
            if (FDate == TDate)
                StrRep.Append("<th align=right><b>" + FDate + " </b></th>");
            else
                StrRep.Append("<th align=right><b>" + FDate + " To " + TDate + "</b></th>");
            StrRep.Append("</tr>");
        }

        StrRep.Append("<tr><td>");

        StrRep.Append("<table border=1 cellpadding=3 width=100% style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>");
        StrRep.Append("<tr>");
        StrRep.Append("<th valign=top>Final<br/>Ship date</th>");
        StrRep.Append("<th valign=top>Buyer</th>");
        StrRep.Append("<th valign=top>Style No</th>");
        StrRep.Append("<th valign=top>Description</th>");
        StrRep.Append("<th valign=top>Colour</th>");
        StrRep.Append("<th valign=top>Po Qty/<br/>Cutting Qty/<br/> Short-Excess%</th>");
        StrRep.Append("<th valign=top>Sewing Qty</th>");
        StrRep.Append("<th valign=top>Finishing Qty/ Packed Qty</th>");
        StrRep.Append("<th valign=top>Total Shipped</th>");

        //  StrRep.Append("<th valign=top>Total Shipped</th>");

        //if (ShortShipped == "1")
        //    StrRep.Append("<th valign=top>Short Shipped</th>");
        //else
        //    StrRep.Append("<th valign=top>Excess/Short Shipped</th>");

        //if (DDLCutToShip == "1")
        //    StrRep.Append("<th valign=top>Cut to Ship<br>% / Short Ship</th>");
        //else
        //    StrRep.Append("<th valign=top>Bo to Ship<br>% / Short Ship</th>");

        if (ShortShipped == "1")
            StrRep.Append("<th valign=top>Short Ship Qty</th>");
        else
            StrRep.Append("<th valign=top>Excess/Short Ship Qty</th>");

        StrRep.Append("<th valign=top>FC Rate / Conv.</th>");
        StrRep.Append("<th valign=top>Short Ship Value in INR</th>");
        StrRep.Append("<th valign=top>Remark</th>");
        StrRep.Append("<th valign=top>GM Remark</th>");
        StrRep.Append("<th valign=top>Debit Detail</th>");
        StrRep.Append("</tr>");

        string PREMISES = "";
        int cntPremises = 0;
        for (int i = 0; i < dt.Rows.Count; i++)
        {
            if (PREMISES != dt.Rows[i]["PREMISES"].ToString())
            {
                if (i != 0)
                {
                    StrRep.Append("<tr>");
                    StrRep.Append("<td align=right colspan=5><b> " + PREMISES + " TOTAL : </b> </td>");
                    StrRep.Append("<td align=right> <b>" + dt.Compute("Sum(QUANTITY)", "PREMISES = '" + PREMISES + "'") + "<br/><br/>" + dt.Compute("Sum(CutQty)", "PREMISES = '" + PREMISES + "'") + "</b> </td>");
                    //   StrRep.Append("<td align=right> <b></b> </td>");
                    StrRep.Append("<td align=right> <b>" + dt.Compute("Sum(SewQty)", "PREMISES = '" + PREMISES + "'") + "</b> </td>");
                    StrRep.Append("<td align=right> </td>");
                    StrRep.Append("<td align=right> <b>" + dt.Compute("Sum(ShipQty)", "PREMISES ='" + PREMISES + "'") + "</b> </td>");

                    if (ShortShipped == "1")
                        StrRep.Append("<td align=right> <b>" + dt.Compute("Sum(ExtraQty)", "PREMISES ='" + PREMISES + "'") + "</b> </td>");
                    else
                        StrRep.Append("<td align=right> </td>");

                    StrRep.Append("<td align=right> </td>");
                    // if (ShortShipped == "1")
                    StrRep.Append("<td align=right> <b>" + dt.Compute("Sum(ShortShipValue)", "PREMISES = '" + PREMISES + "' and Shortship > 0") + "</b> </td>");
                    // else
                    //     StrRep.Append("<td align=right> </td>");
                    StrRep.Append("<td align=right> </td>");
                    StrRep.Append("<td align=right> </td>");
                    StrRep.Append("</tr>");
                    cntPremises++;
                }

                PREMISES = dt.Rows[i]["PREMISES"].ToString();
                StrRep.Append("<TR>");
                StrRep.Append("<TD align=Left colspan=15><b>PREMISES : " + dt.Rows[i]["PREMISES"].ToString() + "</b> </td>");
                StrRep.Append("</TR>");
            }

            StrRep.Append("<tr>");
            StrRep.Append("<td align=Left>" + dt.Rows[i]["Final_Ship_Date"].ToString() + " </td>");
            StrRep.Append("<td align=Left>" + dt.Rows[i]["Buyer"].ToString() + " </td>");
            StrRep.Append("<td align=Left title='" + dt.Rows[i]["Key_number"].ToString() + "' >" + dt.Rows[i]["StyleNo"].ToString() + " </td>");
            StrRep.Append("<td align=Left>" + dt.Rows[i]["Description"].ToString() + " </td>");
            StrRep.Append("<td align=Left>" + dt.Rows[i]["Colour"].ToString() + " </td>");

            float Extraship = float.Parse(dt.Rows[i]["CutQty"].ToString()) - float.Parse(dt.Rows[i]["QUANTITY"].ToString());
            string ActExtra = (Extraship > 0 ? "( + ) " + Extraship.ToString() : "( - ) " + Extraship.ToString());

            float ActExtraPer = (Extraship * 100) / float.Parse(dt.Rows[i]["QUANTITY"].ToString());

            StrRep.Append("<td align=right>" + dt.Rows[i]["QUANTITY"].ToString() + "<br/><br/>" + dt.Rows[i]["CutQty"].ToString() + "");
            if (Extraship != 0)
            {
                StrRep.Append("<br/><br/>" + ActExtra + "<br/>" + ActExtraPer.ToString("##0.00") + " % </td>");
            }

            StrRep.Append("<td align=right>" + dt.Rows[i]["SewQty"].ToString() + "</TD></td>");
            StrRep.Append("<td align=right>" + dt.Rows[i]["FinQty"].ToString() + "<br/><br/>" + dt.Rows[i]["PacQty"].ToString() + "</TD></td>");
            StrRep.Append("<td align=right>" + dt.Rows[i]["ShipQty"].ToString() + " </td>");

            string Extra = "";

            if (ShortShipped == "1")
            {
                //Extra = Math.Abs(Convert.ToInt32(dt.Rows[i]["ExtraQty"].ToString())) + "<br/>" + Math.Abs(Convert.ToSingle(dt.Rows[i]["Shortship"].ToString())).ToString("######0.00") + "% ";
                Extra = Math.Abs(Convert.ToInt32(dt.Rows[i]["ExtraQty"].ToString())).ToString();
            }
            else
            {
                if (DDLCutToShip == "1")
                {
                    if (dt.Rows[i]["CutToShip"].ToString() != "Partial" && dt.Rows[i]["ExtraQty"].ToString() != "0")
                    {
                        if (Convert.ToSingle(dt.Rows[i]["Shortship"].ToString()) > 0)
                            Extra = "(-) " + Math.Abs(Convert.ToInt32(dt.Rows[i]["ExtraQty"].ToString()));
                        //Extra = "(-) " + Math.Abs(Convert.ToInt32(dt.Rows[i]["ExtraQty"].ToString())) + "<br/>" + Math.Abs(Convert.ToSingle(dt.Rows[i]["Shortship"].ToString())).ToString("######0.00") + "% ";
                        else
                            Extra = "(+) " + Math.Abs(Convert.ToInt32(dt.Rows[i]["ExtraQty"].ToString()));
                        //Extra = "(+) " + Math.Abs(Convert.ToInt32(dt.Rows[i]["ExtraQty"].ToString())) + "<br/>" + Math.Abs(Convert.ToSingle(dt.Rows[i]["Shortship"].ToString())).ToString("######0.00") + "% ";
                    }
                }
                else
                {
                    if (dt.Rows[i]["OrderToShip"].ToString() != "Partial" && dt.Rows[i]["ExtraQty"].ToString() != "0")
                    {
                        if (Convert.ToSingle(dt.Rows[i]["Shortship"].ToString()) > 0)
                            Extra = "(-) " + Math.Abs(Convert.ToInt32(dt.Rows[i]["ExtraQty"].ToString()));
                        //Extra = "(-) " + Math.Abs(Convert.ToInt32(dt.Rows[i]["ExtraQty"].ToString())) + "<br/>" + Math.Abs(Convert.ToSingle(dt.Rows[i]["Shortship"].ToString())).ToString("######0.00") + "% ";
                        else
                            Extra = "(+) " + Math.Abs(Convert.ToInt32(dt.Rows[i]["ExtraQty"].ToString()));
                        //Extra = "(+) " + Math.Abs(Convert.ToInt32(dt.Rows[i]["ExtraQty"].ToString())) + "<br/>" + Math.Abs(Convert.ToSingle(dt.Rows[i]["Shortship"].ToString())).ToString("######0.00") + "% ";
                    }
                }
            }

            //  StrRep.Append("<TD align=right>" + Extra + " </td>");

            //if (DDLCutToShip == "1")
            //{
            //    if (dt.Rows[i]["CutToShip"].ToString() == "Partial")
            //        StrRep.Append("<TD align=right>" + dt.Rows[i]["CutToShip"].ToString() + "<br/>" + Extra + " </td>");
            //    else
            //        StrRep.Append("<TD BgColor = 'Gray'  align=right>" + dt.Rows[i]["CutToShip"].ToString() + "<br/>" + Extra + " </td>");
            //}
            //else
            //{
            //    if (dt.Rows[i]["OrderToShip"].ToString() == "Partial")
            //        StrRep.Append("<TD align=right>" + dt.Rows[i]["OrderToShip"].ToString() + "<br/>" + Extra + " </td>");
            //    else
            //        StrRep.Append("<TD BgColor = 'Gray'  align=right>" + dt.Rows[i]["OrderToShip"].ToString() + "<br/>" + Extra + " </td>");
            //}

            if (DDLCutToShip == "1")
            {
                if (dt.Rows[i]["CutToShip"].ToString() == "Partial")
                    StrRep.Append("<td align=right>" + Extra + " </td>");
                else
                    StrRep.Append("<td align=right>" + Extra + " </td>");
            }
            else
            {
                if (dt.Rows[i]["OrderToShip"].ToString() == "Partial")
                    StrRep.Append("<td align=right>" + Extra + " </td>");
                else
                    StrRep.Append("<td align=right>" + Extra + " </td>");
            }

            StrRep.Append("<td align=right>" + dt.Rows[i]["rate"].ToString() + "<br/>" + dt.Rows[i]["curr"].ToString() + "<br/>" + dt.Rows[i]["cur_rt"].ToString() + "</td>");

            if (Convert.ToSingle(dt.Rows[i]["Shortship"].ToString()) < 0)
                StrRep.Append("<td align=right> </td>");
            else
                StrRep.Append("<td align=right>" + dt.Rows[i]["ShortShipValue"].ToString() + " </td>");

            if (ChkShowRemark == "1")
            {
                if (Remark == "1")
                {
                    if (dt.Rows[i]["KeyRowNumber"].ToString() == "1")
                    {
                        if (dt.Rows[i]["KeyRowNumber"].ToString() == "1" && dt.Rows[i]["GroupRowNumber"].ToString() == "1")
                            StrRep.Append("<td align=Left  >" + dt.Rows[i]["Remark"].ToString().Replace("@", "<br/>") + " </td>");
                        else
                            StrRep.Append("<td align=Left rowspan='" + dt.Rows[i]["GroupRowNumber"].ToString() + "' >" + dt.Rows[i]["Remark"].ToString().Replace("@", "<br/>") + " </td>");
                    }
                }
                else
                {
                    StrRep.Append("<td align=Left  >" + dt.Rows[i]["AutoRemark"].ToString().Replace("@", "<br/>").Replace("$", "<b>").Replace("*", "</b>") + " </td>");
                }
            }
            else
            {
                StrRep.Append("<td align=right> </td>");
            }
            StrRep.Append("<td align=Left  >" + dt.Rows[i]["GM_Remarks"].ToString().Replace("@", "<br/>").Replace("$", "<b>").Replace("*", "</b>") + " </td>");
            StrRep.Append("<td align=Left  >" + dt.Rows[i]["DN_No"].ToString() + "<br/>" + dt.Rows[i]["DN_Date"].ToString() + "<br/>" + dt.Rows[i]["DN_Amt"].ToString() + " </td>");
            StrRep.Append("</TR>");
        }

        StrRep.Append("<TR>");
        StrRep.Append("<TD align=right colspan=5><b> " + PREMISES + " TOTAL : </b> </td>");
        StrRep.Append("<TD align=right ><b>" + dt.Compute("Sum(QUANTITY)", "PREMISES = '" + PREMISES + "'") + "</b><br/><br/><b>" + dt.Compute("Sum(CutQty)", "PREMISES = '" + PREMISES + "'") + "</b> </td>");
        StrRep.Append("<TD align=right ><b>" + dt.Compute("Sum(SewQty)", "PREMISES = '" + PREMISES + "'") + "</b>  </td>");
        //StrRep.Append("<TD align=right ><b>" + dt.Compute("Sum(FinQty)", "PREMISES = '" + PREMISES + "'") + "</b><br/><br/><b>" + dt.Compute("Sum(PacQty)", "PREMISES = '" + PREMISES + "'") + "</b> </td>");
        StrRep.Append("<td align=right> </td>");
        StrRep.Append("<TD align=right ><b>" + dt.Compute("Sum(ShipQty)", "PREMISES ='" + PREMISES + "'") + "</b> </td>");
        //  StrRep.Append("<TD align=right ><b>" + dt.Compute("Sum(ShipQty)", "PREMISES ='" + PREMISES + "'") + "</b> </td>");
        if (ShortShipped == "1")
            StrRep.Append("<td align=right> <b>" + dt.Compute("Sum(ExtraQty)", "PREMISES ='" + PREMISES + "'") + "</b> </td>");
        else
            StrRep.Append("<td align=right> </td>");

        StrRep.Append("<td align=right>  </td>");
        // if (ShortShipped == "1")
        StrRep.Append("<td align=right> <b>" + dt.Compute("Sum(ShortShipValue)", "PREMISES = '" + PREMISES + "' and Shortship > 0") + "</b> </td>");
        //else
        //    StrRep.Append("<td align=right> </td>");
        StrRep.Append("<td align=right>  </td>");
        StrRep.Append("<td align=right>  </td>");
        StrRep.Append("<td align=right>  </td>");
        StrRep.Append("</TR>");

        if (cntPremises > 0)
        {
            StrRep.Append("<TR>");
            StrRep.Append("<TD align=right colspan=5><b>  TOTAL : </b> </td>");
            StrRep.Append("<TD align=right ><b>" + dt.Compute("Sum(QUANTITY)", "") + "<br/><br/>" + dt.Compute("Sum(CutQty)", "") + "</b> </td>");
            StrRep.Append("<TD align=right ><b>" + dt.Compute("Sum(SewQty)", "") + "</b> </td>");
            StrRep.Append("<td align=right> </td>");
            // StrRep.Append("<TD align=right ><b>" + dt.Compute("Sum(PreShippped)", "") + "</b> </td>");
            //  StrRep.Append("<TD align=right ><b>" + dt.Compute("Sum(TodayQty)", "") + "</b> </td>");
            StrRep.Append("<TD align=right ><b>" + dt.Compute("Sum(ShipQty)", "") + "</b> </td>");
            if (ShortShipped == "1")
                StrRep.Append("<td align=right> <b>" + dt.Compute("Sum(ExtraQty)", " ") + "</b> </td>");
            else
                StrRep.Append("<td align=right> </td>");
            StrRep.Append("<td align=right> </td>");
            //  StrRep.Append("<TD align=right>  </td>");
            // if (ShortShipped == "1")
            StrRep.Append("<td align=right> <b>" + dt.Compute("Sum(ShortShipValue)", " Shortship > 0 ") + "</b> </td>");
            //else
            //    StrRep.Append("<td align=right> </td>");

            StrRep.Append("<TD align=right>  </td>");
            StrRep.Append("<TD align=right>  </td>");
            StrRep.Append("<td align=right>  </td>");
            StrRep.Append("</tr>");
        }

        StrRep.Append("</tbody>");
        StrRep.Append("</table>");

        StrRep.Append("</td></tr></table>");

        return StrRep.ToString();
    }


    public string ReplaceStyleText(string Text, string StyleNo, string KeyNumber)
    {
        GGWebService WService = new GGWebService();
        DataTable dt = new DataTable();
        dt = WService.GetPermissions("STYLEDETAIL", HttpContext.Current.Session["LoginName"].ToString());
        DataView Dv = dt.DefaultView;

        var ChangeChk = Text;
        Dv.RowFilter = " PermissionName = 'ALLSTYLE' ";
        if (Dv.Count != 0)
        {
            var URL = "/Production/Report/LinePlan/LinePlan_SketchPopup.aspx?width=0&styleNo=&CurrentQty=0&CompCode=0&FDate=0&TDate=&Key_number=" + KeyNumber + "&StyleId=" + StyleNo;
            ChangeChk = " <div class='dropdown'>";
            ChangeChk += "<u>" + Text + "</u>";
            ChangeChk += " <div class='dropdown-content'> ";
            ChangeChk += "  <a href='javascript:void(0);' onClick='MasterOpenPop(\"" + URL + "\")' >Style Detail</a>   ";
            ChangeChk += " </div>";
            ChangeChk += "</div> ";
        }

        return ChangeChk;
    }
}