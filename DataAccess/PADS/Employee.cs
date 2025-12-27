using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess
{
    public class Employee_Data
    {
        

        public int ProductionTabRoaming(string Code)
        {
            string str = string.Empty;
            str = "Select ProductionTab from Pads_richa..EMPLOYEE where CODE = '" + Code + "'  ";
            DataTable Dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            int ret = 0;
            foreach(DataRow row in Dt.Rows)
            {
                ret = CommonModule.ConvertStringToInt(row["ProductionTab"].ToString());
            }
                
            return ret;
        }

        public DataTable GetLocation()
        {
            string str = " Select ID,LOCATION_NAME,CompanyName from Pads..View_PADSLocation   ";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            return dt;
        }

        public DataTable GetDepartment(string CompanyName)
        {
            string str = " Select ID,DEPARTMENT_NAME,CompanyName from Pads..View_PADSDepartment where CompanyName = " + CompanyName + " ";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            return dt;
        }

        public DataTable GetDesignation(string CompanyName)
        {
            string str = " Select ID,DESIGNATION_NAME,CompanyName from Pads..View_PADSDesignation where CompanyName = " + CompanyName + " ";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            return dt;
        }

        public DataTable GetEmployeeData(string CompanyName, string Location, string FromCode, string ToCode)
        {
            string str = " Select  Code,VEPD.ID,EMPL_NAME,DEPARTMENT_NAME Department,PDS.DESIGNATION_NAME Designation from Pads..View_EmpPersonalDetail VEPD " +
                " LEFT JOIN Pads..View_PADSDepartment PD ON PD.ID = VEPD.Department and PD.CompanyName = VEPD.CompanyName " +
                " LEFT JOIN Pads..View_PADSDesignation PDS ON PDS.ID = VEPD.DESIGNATION and PDS.CompanyName = VEPD.CompanyName  " +
                " where Status =1 AND VEPD.CompanyName = " + CompanyName + " and Location = " + Location + " AND VEPD.Code BETWEEN '" + FromCode + "' AND '" + ToCode + "' " +
                " GROUP BY Code,VEPD.ID,EMPL_NAME,DEPARTMENT_NAME,PDS.DESIGNATION_NAME ";


            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            return dt;
        }

    }
}
