using EntityClass;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace DataAccess
{
    public class Line_Data
    { 
        public List<tbllineNo> GetLineNo(string compcode,string department,string Floor="",string Tv_Floor = "")
        {
            string str = " Select id,[lineNo],StitchToProduction from [lineNo] where Process ='" + department + "' and compcode ='" + compcode
                + "' and isnull(LineClose,0) = 0 ";
            if(Floor != "")
            {
                str += "  and Floor = '"+ Floor + "' "; 
            }
            else if (Tv_Floor != "")
            {
                str += "  and Tv_Floor = '" + Tv_Floor + "' "; 
            }
            str += "   Order by sno ";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];

            List<tbllineNo> lineNos = new List<tbllineNo>();
          //  lineNos = SqlConnect.ConvertDataTable<tbllineNo>(dt);

            foreach (DataRow dr in dt.Rows)
            {
                lineNos.Add(new tbllineNo
                {
                    id = Convert.ToInt32(dr["id"].ToString()),
                    lineNo = dr["lineNo"].ToString(),
                    StitchToProduction = CommonModule.ConvertStringToInt(dr["StitchToProduction"].ToString())
                });
            }

            return lineNos;
        } 


        public DataTable GetLocation()
        {
            string str = " Select ID,LOCATION_NAME,CompanyName from Pads..View_PADSLocation   ";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            return dt;
        }

        public DataTable GetDepartment(string CompanyName)
        {
            string str = " Select ID,DEPARTMENT_NAME,CompanyName from Pads..View_PADSDepartment where CompanyName = "+ CompanyName + " ";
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