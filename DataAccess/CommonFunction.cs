using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Data;
using EntityClass;
using Microsoft.ApplicationBlocks.Data;
using System.Configuration;
using System.Web;


namespace DataAccess
{
   public class CommonFunction
    {
        public static List<LoginEntity> GetCompany()
        {
            List<LoginEntity> Lst = new List<LoginEntity>();

            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var query = (from cmp in rep.companies
                             
                             join pms in rep.PREMISEs
                             on cmp.id equals pms.companyid
                             select new LoginEntity
                             {
                                 CompanyID = cmp.id,
                                 CompanyName = cmp.COMPANY1
                             }).Distinct();
                Lst = query.ToList();

                return Lst;
            }

        }

        public static List<LoginEntity> GetPremisis()
        {
            
            List<LoginEntity> Lst = new List<LoginEntity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = from p in rep.USP_GetPremises_New()
                             select new LoginEntity
                             {
                                 CompCode = p.CompCode,
                                 Premises = p.PREMISES

                             };
                Lst = result.ToList();

                return Lst;
            }

        }



        public static DateTime GetWorkingDate(DateTime DDate)
        {
            string strget = " Select MAX(DDate) DDate from DaysList where DDate <= '" + DDate.ToString("dd-MMM-yyyy") + "' and isnull(Holiday,0) = 0";
            string Date = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget).ToString();
            return CommonModule.ConvertStringToDate(Date);
        }

        public static DataTable  GetAuthority(string loginname,string pageurl)
        {

            string strget = "SELECT [VIEW_PAGE],[FabAcc],[LocalImp]" +
            " FROM [TBL_USER_Permissions_New] where LOGIN_NAME='" + loginname + "' and PAGE_URL='" + pageurl + "'";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget).Tables[0];
            return dt;
        }

        public static DataTable GetAuthorityTNA(string loginname, string pageurl)
        {

            string strget = "Select isnull(TargateDtUpdation,0) TargateDtUpdation  from User_Right where Login = '" + loginname + "' ";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget).Tables[0];
            return dt;

        }


        public static DataTable GetFormsList()
        {

            string strget = "Select MainForms.FID,Form,Parent,URL,SubForms.ViewText,Accessory,LocalImp,BuyerwiseFillter,isnull(SubID,0) Sub,0 as PID,[Order] from MainForms Left Join SubForms On MainForms.FID = SubForms.FID where (MainForms.Form<>'APPROVE TNA BY MERCHANT' AND MainForms.Form<>'USER TNA APPROVAL') order by MainForms.[Order],Form asc";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget).Tables[0];
            return dt;

        }

        public static DataTable GetLoginDtls(string loginname, string password)
        {
            string strget = "SELECT USER_RIGHT.*,ol_tblmainmenu.URL FROM [USER_RIGHT] Left Join ol_tblmainmenu On USER_RIGHT.TNADefaultPageID = ol_tblmainmenu.ID  where LOGIN='" + loginname + "' and PASSWORD='" + password + "' and isnull(UserGroupPremises,'') <> '' ";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget).Tables[0];
            return dt;
        }

        public static DataTable GetCompanyDtls()
        {
            string strget = "select distinct cmp.id as CompanyID,cmp.COMPANY as CompanyName from  company cmp inner join PREMISES pms on" +
                " cmp.id = pms.companyid where ShowInLoginForm='1'";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget).Tables[0];
            return dt;
        }


        public static DataTable GetPremisesDtls(string CompanyID)
        {

            string strget = "select PREMISES , CompCode from PREMISES where SHOWINLOGIN ='1' and companyid=" + CompanyID + "  order by [select] desc";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget).Tables[0];
            return dt;

        }


        public static DataTable GetPermission_Menu(string UserID)
        {

            string strget = "SELECT * FROM [TBL_USER_Permissions_New] where LOGIN_NAME='" + UserID + "'";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget).Tables[0];
            return dt;

        }


    }
}