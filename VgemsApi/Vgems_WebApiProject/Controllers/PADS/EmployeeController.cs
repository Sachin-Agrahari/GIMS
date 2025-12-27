using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Description;
using Vgems_WebApi.Models.PADS;

namespace Vgems_WebApi.Controllers.PADS
{
    public class EmployeeController : ApiController
    {

        [HttpGet]
        public IList<Employee> Get_QA_Incharge(string compcode, string Desgination)
        {
            //string compcode = "GG236"; string Desgination = "QA";
            List<Employee> details = new List<Employee>();
            DataTable dt = new DataTable();
            string str = string.Empty;
            str = "pads..ol_SpGetInchargeData '" + compcode + "','" + Desgination + "'";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            foreach (DataRow dtrow in dt.Rows)
            {
                Employee CommonDet = new Employee();
                CommonDet.Code = dtrow["CODE"].ToString();
                CommonDet.EmployeeName = dtrow["EMPL_NAME"].ToString();
                details.Add(CommonDet);
            }
            return details.ToArray();
        }

        //[HttpGet]
        //public IList<DataRow> AttenData()
        //{
        //    //string compcode = "GG236"; string Desgination = "QA";
        //    List<Employee> details = new List<Employee>();
        //    DataTable dt = new DataTable();
        //    string str = string.Empty;
        //    str = "Select *   from  [192.168.41.4].saviorsgaurav.dbo.TEMPPPPP";
        //    dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];


        //    return dt.AsEnumerable().ToArray();
        //}
        [HttpGet]
        public List<Dictionary<string, object>> AttenData()
        {
            //string Key_Number = "13-5001";
            DataTable dt = new DataTable();
            string str = "Select *   from  [192.168.41.4].saviorsgaurav.dbo.TEMPPPPP";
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


        [HttpGet]
        public IList<Employee> Get_Employee(string STATUS, string FDate, string TDate, int Staff, int Worker)
        {
            //string compcode = "GG236"; string Desgination = "QA";
            List<Employee> details = new List<Employee>();
            DataTable dt = new DataTable();
            string str = string.Empty;
            str = "Select Row_Number() Over(Order by LEFT(E.Code, PATINDEX('%[0-9]%', E.Code)-1),CONVERT(INT, '1'+ SUBSTRING(E.Code, PATINDEX('%[0-9]%', E.Code), LEN(E.Code)))) Row,";
            str += " L.LOCATION_NAME, E.Code,E.EMPL_NAME,E.FATHER_NAME,convert(varchar,E.DOJ,106) DOJ,D.DEPARTMENT_NAME,DS.DESIGNATION_NAME,E.E_MAIL,A.Reporting_TO,A.ContactExtNo,C.CompanyAlias,E.MobileNo,E.CompanyName ";
            str += " from [View_EmpPersonalDetail] E ";
            str += " 	Left Join View_PADSDepartment D on E.Department = D.ID and E.CompanyName = D.CompanyName ";
            str += " 	Left Join View_PADSDesignation DS on E.DESIGNATION = DS.ID and E.CompanyName = DS.CompanyName ";
            str += " 	Left Join View_PADSLocation L on E.LOCATION = L.ID and E.CompanyName = L.CompanyName ";
            str += " 	Left Join View_PADSCategory VC on E.CATEGORY = VC.ID and E.CompanyName = VC.CompanyName ";
            str += " 	Left Join Master_Company C on C.ID = L.CompanyName ";
            str += "    Left Join (Select a.Compcode,a.Employee_Code,Max(a.Reporting_TO) Reporting_TO,Max(a.ContactExtNo) ContactExtNo  ";
            str += "        from " + ConfigurationManager.AppSettings["DBName"].ToString() + "..asset a	 ";
            str += "    Group by a.CompCode,Employee_Code) A on A.CompCode = L.CompCode and  A.Employee_Code = E.Code  ";
            str += " where E.STATUS = " + STATUS + " and L.CompCode is not null  ";
            if (Staff == 1 && Worker == 1)
            {

            }
            else
            {
                if (Staff == 1)
                {
                    str += " and VC.CATEGORY_NAME not in ('WORKER','TEMPORARY') ";
                }
                if (Worker == 1)
                {
                    str += " and VC.CATEGORY_NAME in ('WORKER','TEMPORARY') ";
                }
            }
            if (STATUS == "2")
                str += " and E.STATUS_FROM Between '" + FDate + "' and  '" + TDate + "' ";
            str += " Order by 1,3";

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["PadsConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            foreach (DataRow dtrow in dt.Rows)
            {
                Employee CommonDet = new Employee();
                CommonDet.Code = dtrow["CODE"].ToString();
                CommonDet.EmployeeName = dtrow["EMPL_NAME"].ToString();
                CommonDet.LOCATION_NAME = dtrow["LOCATION_NAME"].ToString();
                CommonDet.FATHER_NAME = dtrow["FATHER_NAME"].ToString();
                CommonDet.DOJ = dtrow["DOJ"].ToString();
                CommonDet.DEPARTMENT_NAME = dtrow["DEPARTMENT_NAME"].ToString();
                CommonDet.DESIGNATION_NAME = dtrow["DESIGNATION_NAME"].ToString();
                CommonDet.E_MAIL = dtrow["E_MAIL"].ToString();
                CommonDet.Reporting_TO = dtrow["Reporting_TO"].ToString();
                CommonDet.ContactExtNo = dtrow["ContactExtNo"].ToString();
                CommonDet.MobileNo = dtrow["MobileNo"].ToString();
                CommonDet.CompanyName = dtrow["CompanyName"].ToString();
                CommonDet.Row = dtrow["Row"].ToString();
                details.Add(CommonDet);
            }

            return details.ToArray();
        }

        [ResponseType(typeof(Employee))]
        public IHttpActionResult GetEmployee(string Code, int Status)
        {
            DataTable dt = new DataTable();
            string str = string.Empty;
            //str = "Select E.Code, E.EMPL_NAME,case when  L.CompCode ='RC236' then 'GG236'  when  L.CompCode ='RC225' then 'GG225'  when  L.CompCode ='RC506' then 'GG506' when  L.CompCode ='RC208' then 'GG208' when  L.CompCode ='RC77' then 'GI77'  else L.CompCode end CompCode from View_EmpPersonalDetail E ";
            //str += "    Left Join View_PADSLocation L on E.LOCATION = L.ID and E.CompanyName = L.CompanyName ";
            //str += " where E.Code = '" + Code + "' and E.STATUS = " + Status;
            str = "Select E.Code, E.EMPL_NAME,L.CompCode from View_EmpPersonalDetail E ";
            str += "    Left Join View_PADSLocation L on E.LOCATION = L.ID and E.CompanyName = L.CompanyName ";
            str += " where E.Code = '" + Code + "' and E.STATUS = " + Status;

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["PadsConnectionString"].ToString(), CommandType.Text, str).Tables[0];



            Employee CommonDet = new Employee();
            foreach (DataRow dtrow in dt.Rows)
            {
                CommonDet.Code = dtrow["CODE"].ToString();
                CommonDet.EmployeeName = dtrow["EMPL_NAME"].ToString();
                CommonDet.Compcode = dtrow["CompCode"].ToString();

            }

            if (dt.Rows.Count == 0)
            {
                return NotFound();
            }

            return Ok(CommonDet);

        }

        [ResponseType(typeof(Employee))]
        public List<Dictionary<string, object>> GetEmplOperatorList(string CompCode, string Date)
        {
            DataTable dt = new DataTable();
            string str = string.Empty;
            // str = "    Select PayCode, EMPL_Name + ' (' + PayCode + ')' EMPL_Name from Vw_SaviorTimeRegister where CompCode = '" + CompCode + "' and dateOffice = '"+ Date  + "' and Costing_Head = 'SEWING' and descrip2 = 'OPERATOR' and PresentValue > 0 Order by 2  ";
            string LoginType = "ROVING";
            if (LoginType == "ROVING")
            {
                str = "   Select E.Code PayCode, EMPL_Name +' (' + E.Code + ')' EMPL_Name ";
                str += " from View_EmpPersonalDetail E ";
                str += "Left Join View_PADSLocation L on E.[LOCATION] = L.ID and E.CompanyName = L.CompanyName ";
                str += "Left Join View_PADSDesignation D on E.DESIGNATION = D.ID and E.CompanyName = D.CompanyName ";
                str += "Left Join[View_PADSCosting_Head] C on E.Costing_head = C.ID and E.CompanyName = C.CompanyName ";
                str += "where L.CompCode ='" + CompCode + "' and E.STATUS = 1 ";
                str += "and D.DESIGNATION_NAME = 'OPERATOR' and C.Costing_Head = 'SEWING' ";
                str += "    Order by 2  ";
            }
            else if (LoginType == "FINISHING QA")
            {
                str = "   Select E.Code PayCode, EMPL_Name +' (' + E.Code + ')' EMPL_Name ";
                str += "    from View_EmpPersonalDetail E ";
                str += "    Left Join View_PADSLocation L on E.[LOCATION] = L.ID and E.CompanyName = L.CompanyName ";
                str += "    Left Join View_PADSDesignation D on  E.Tab_Designation  = D.ID and E.CompanyName = D.CompanyName ";
                str += "    Left Join[View_PADSCosting_Head] C on E.Costing_head = C.ID and E.CompanyName = C.CompanyName ";
                str += "  where L.CompCode = '" + CompCode + "' and E.STATUS = 1 ";
                str += "    and D.DESIGNATION_NAME = 'QUALITY SUPERVISOR' ";
                str += "    Order by 2  ";
            }
            else if (LoginType == "FINISHING QC")
            {
                str = "   Select E.Code PayCode, EMPL_Name +' (' + E.Code + ')' EMPL_Name ";
                str += "    from View_EmpPersonalDetail E ";
                str += "    Left Join View_PADSLocation L on E.[LOCATION] = L.ID and E.CompanyName = L.CompanyName ";
                str += "    Left Join View_PADSDesignation D on  E.Tab_Designation  = D.ID and E.CompanyName = D.CompanyName ";
                str += "    Left Join[View_PADSCosting_Head] C on E.Costing_head = C.ID and E.CompanyName = C.CompanyName ";
                str += "  where L.CompCode = '" + CompCode + "' and E.STATUS = 1 ";
                str += "    and D.DESIGNATION_NAME = 'QUALITY ASSURANCE  MANAGER' ";
                str += "    Order by 2  ";
            }



            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["PadsConnectionString"].ToString(), CommandType.Text, str).Tables[0];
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

        [ResponseType(typeof(Employee))]
        public List<Dictionary<string, object>> GetEmplOperatorList(string CompCode, string Date, string LoginType)
        {
            DataTable dt = new DataTable();
            string str = string.Empty;
            // str = "    Select PayCode, EMPL_Name + ' (' + PayCode + ')' EMPL_Name from Vw_SaviorTimeRegister where CompCode = '" + CompCode + "' and dateOffice = '"+ Date  + "' and Costing_Head = 'SEWING' and descrip2 = 'OPERATOR' and PresentValue > 0 Order by 2  ";

            if (LoginType == "ROVING")
            {
                str = "   Select E.Code PayCode, EMPL_Name +' (' + E.Code + ')' EMPL_Name ";
                str += " from View_EmpPersonalDetail E ";
                str += "Left Join View_PADSLocation L on E.[LOCATION] = L.ID and E.CompanyName = L.CompanyName ";
                str += "Left Join View_PADSDesignation D on E.DESIGNATION = D.ID and E.CompanyName = D.CompanyName ";
                str += "Left Join[View_PADSCosting_Head] C on E.Costing_head = C.ID and E.CompanyName = C.CompanyName ";
                str += "where L.CompCode ='" + CompCode + "' and E.STATUS = 1 ";
                str += "and D.DESIGNATION_NAME = 'OPERATOR' and C.Costing_Head = 'SEWING' ";
                str += "    Order by 2  ";
            }
            else if (LoginType == "FINISHING QA")
            {
                str = "   Select E.Code PayCode, EMPL_Name +' (' + E.Code + ')' EMPL_Name ";
                str += "    from View_EmpPersonalDetail E ";
                str += "    Left Join View_PADSLocation L on E.[LOCATION] = L.ID and E.CompanyName = L.CompanyName ";
                str += "    Left Join View_PADSDesignation D on  E.Tab_Designation  = D.ID and E.CompanyName = D.CompanyName ";
                str += "    Left Join[View_PADSCosting_Head] C on E.Costing_head = C.ID and E.CompanyName = C.CompanyName ";
                str += "  where L.CompCode = '" + CompCode + "' and E.STATUS = 1 ";
                str += "    and D.DESIGNATION_NAME = 'QUALITY SUPERVISOR' ";
                str += "    Order by 2  ";
            }
            else if (LoginType == "FINISHING QC")
            {
                str = "   Select E.Code PayCode, EMPL_Name +' (' + E.Code + ')' EMPL_Name ";
                str += "    from View_EmpPersonalDetail E ";
                str += "    Left Join View_PADSLocation L on E.[LOCATION] = L.ID and E.CompanyName = L.CompanyName ";
                str += "    Left Join View_PADSDesignation D on  E.Designation  = D.ID and E.CompanyName = D.CompanyName ";
                str += "    Left Join[View_PADSCosting_Head] C on E.Costing_head = C.ID and E.CompanyName = C.CompanyName ";
                str += "  where L.CompCode = '" + CompCode + "' and E.STATUS = 1 ";
                str += "    and   D.DESIGNATION_NAME Like '%CHECKER%'    ";
                str += "    Order by 2  ";
            }



            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["PadsConnectionString"].ToString(), CommandType.Text, str).Tables[0];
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
    }
}
