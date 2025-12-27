using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for CommonProduction
/// </summary>
public class CommonProduction
{

    public DataTable BindPremises(string Loginname)
    {
        DataTable dt = new DataTable();
        string str = "";

        str = str + "Select id,PREMISES,RTRIM(LTRIM(CompCode)) CompCode  from Premises where  Work_Prod = 'Y' ";
        str = str + "AND  (select  UserGroupPremises   from user_right where LOGIN='" + Loginname + "') Like '%'''+ cast(id as varchar(5)) +'''%' ";     

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        return dt;

    }


    public DataTable BindDaysList(string Dept_id, string Compcode)
    {
        CommanClass commanclass = new CommanClass();
        DataTable dt_days = commanclass.GetTimeCheckOthers(Dept_id, Compcode);
        string days = "0";
        DateTime datime = DateTime.Now;
        if (dt_days.Rows.Count > 0)
        {
            days = dt_days.Rows[0]["AddDays"].ToString();
            if (dt_days.Rows[0]["TimeCheck_Others"].ToString().ToUpper() == "Y")
            {
                if (int.Parse((datime.ToString("H:mm").Split(':'))[0]) < 15)
                    days = "1";
                else
                    days = "0";
            }

            if (dt_days.Rows[0]["Type"].ToString() == "1")
                days = "0";
        }

    

        DataTable dt = new DataTable();
        string str = " Declare @DDate DateTime Select  @DDate = isnull(max(I.dt),'01-Jan-2018') from LINKER..IE_CST I inner join LINKER..ol_tblIE_Department D On I.dept = D.Dept_Name  where I.compCd = '" + Compcode + "' ";
        str += "  and " + Dept_id + " in (select item from dbo.Split(D.PoProcessCode,',')) ";
            str += "Select  REPLACE(Convert(varchar(20), DDate,106),' ','-') DDate1  from (Select top (1+" + days + ") DDate from daysList where Holiday = 0 ";
            str += " and   DDate <= GETDATE()ORder By DDate desc ) q ";
            str += " where DDate >= (Select isnull(MAX(Ch_Ord_Dt),'01-Jan-2018') from Production where poProcessType =" + Dept_id + " and CompCode = '" + Compcode + "' ) ";
            str += " and DDate not in ( @DDate  ) ";
            str += " ORder By DDate desc ";


        if (Compcode == "GG411")
            str = "Select '30-Jun-2017' DDate1";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        return dt;

    }

    public string GetProcessType(string Dept_id)
    {
        string str = "Select Upper(ProcessType)  ProcessType from ol_ProcessTab where ProcessCode='" + Dept_id + "'";
        string ProcessType = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();

        return ProcessType;
    }

}