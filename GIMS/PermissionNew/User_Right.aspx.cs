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

public partial class Forms_Permission_User_Right : System.Web.UI.Page
{
    #region Load Event
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    #endregion
    #region Bind User
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommonClass[] BindUser(int PadsUsers)
    {
        List<CCommonClass> details = new List<CCommonClass>();

        string str = "";

        // str += " Select id DataId,upper(USER_NAME) DataValue from PADS..USERS where isnull(Pads_User,0)=" + PadsUsers + " ";
        //str += " order by USER_NAME";

        str += " select id DataId,upper(login) DataValue  from user_right  where isnull(USER_STATUS,0) = 0  order by login";


        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            CCommonClass Obj = new CCommonClass();
            Obj.DataId = dtrow["DataId"].ToString();
            Obj.DataValue = dtrow["DataValue"].ToString();
            details.Add(Obj);
        }


        return details.ToArray();
    }
    #endregion
    #region Bind Default Pages
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommonClass[] BindDefaultPage()
    {
        List<CCommonClass> details = new List<CCommonClass>();

        string str = "";

        str = " Select id DataId,upper(Menu_Name) DataValue from ol_tblmainmenu where isnull(Parent_Id,0)<>0";
        str += " and isnull(URL,'') <> '' and [Type] ='GIMS' order by View_MenuName";

        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            CCommonClass Obj = new CCommonClass();
            Obj.DataId = dtrow["DataId"].ToString();
            Obj.DataValue = dtrow["DataValue"].ToString();
            details.Add(Obj);
        }


        return details.ToArray();
    }
    #endregion
    #region Bind Parent Page
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommonClass[] BindParentPage(string RightType)
    {
        List<CCommonClass> details = new List<CCommonClass>();

        string str = "";

        //str = " Select id DataId,upper(Menu_Name) DataValue from ol_tblmainmenu where isnull(Parent_Id,0)<>0";
        //str += " and isnull(URL,'') <> '' and [Type] ='GIMS' order by View_MenuName";

        str = " Select * from ( Select '0' DataId ,'-Select-' DataValue   union   Select Show+','+cast(id as varchar(5)) DataId ,Menu_name  DataValue";
        str += "  from OL_TBLMainMenu where  [Type] ='" + RightType + "' and isnull(URL,'') =''   )P ";
        str += "  order by case when DataValue='-Select-' then cast(DataId as varchar(20)) else DataValue end";

        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            CCommonClass Obj = new CCommonClass();
            Obj.DataId = dtrow["DataId"].ToString();
            Obj.DataValue = dtrow["DataValue"].ToString();
            details.Add(Obj);
        }


        return details.ToArray();
    }
    #endregion
    #region Bind Location
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommonClass[] BindLocation(string UserId)
    {
        List<CCommonClass> details = new List<CCommonClass>();

        string str = "";
        //  str = " select id DataId,PREMISES DataValue, CompCode ,0 Active from PREMISES where Work_Online = 'Y' order by [select] desc";

        str = " select id DataId,PREMISES DataValue, CompCode ,case when isnull(P.UserGroupPremises,'')='' then 0 else 1 end  Active from PREMISES  PR ";
        str += " Left Join (";
        str += " Select replace(UserGroupPremises,'''','') UserGroupPremises  from User_Right where Login =  'Developer'";
        str += " ) P on  PR.Id in(select item from dbo.Split(P.UserGroupPremises,','))";
        str += " where Work_Online = 'Y' ";
        str += " order by [select] desc";

        str += "  Select isnull(TNADefaultPageID,0) DefaultPageID from user_right  where Id=" + UserId + "";

        DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

        foreach (DataRow dtrow in ds.Tables[0].Rows)
        {
            CCommonClass Obj = new CCommonClass();
            Obj.DataId = dtrow["DataId"].ToString();
            Obj.DataValue = dtrow["DataValue"].ToString();
            Obj.Active = dtrow["Active"].ToString();
            if (ds.Tables[1].Rows.Count > 0)
            {
                Obj.DefaultPageID = ds.Tables[1].Rows[0]["DefaultPageID"].ToString();
            }
            else
            {
                Obj.DefaultPageID = "0";
            }
            details.Add(Obj);
        }


        return details.ToArray();
    }
    #endregion
    #region Bind Menu Wise Location
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommonClass[] BindMenuWiseLocation(string UserId, string MenuId)
    {
        List<CCommonClass> details = new List<CCommonClass>();

        string str = "";

        str = " Select O.SaviorLocation DataValue,O.Id DataId, case when isnull(OP.Location_Id,0)=0 then 0 else  1 end Active from  ol_Location   O ";
        str += " left Join Ol_UserPage_Location OP On O.Id=OP.Location_Id and OP.UserId=" + UserId + "  and PageId=" + MenuId + " ";
        str += " where isnull(O.Active,0)=1 ";

        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            CCommonClass Obj = new CCommonClass();
            Obj.DataId = dtrow["DataId"].ToString();
            Obj.DataValue = dtrow["DataValue"].ToString();
            Obj.Active = dtrow["Active"].ToString();

            details.Add(Obj);
        }


        return details.ToArray();
    }
    #endregion
    #region  Class
    public class CCommonClass
    {
        public string DataId { get; set; }
        public string DataValue { get; set; }
        public string Active { get; set; }
        public string DefaultPageID { get; set; }
    }
    #endregion
    #region Bind Grid
    [WebMethod]
    //  [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static List<Dictionary<string, object>> BindGrid(string UserId, string UserName, string RightsType, string ParentsMenu)
    {
        //string DDLParentsMenu = "0";
        //string RightsType = "GIMS";
        //string UserName = "Developer";

        DataTable dt = null;

        string str = " ";
        str = "OL_SPBindMenuPermission  " + UserId + "";


        if (ParentsMenu != "0")
        {

            str = " SELECT O.id MenuId, View_MenuName Menu_Name,0 CountPremises,'' AllPremisesRights,0 CountSubPage,'' AllSubReportRights ";
            str += " ,isnull(P.VIEW_PAGE,0) View_Page, Accessory,O.LocalImp,URL,(case when (select Count(*) from TBL_USER_Permissions_New T";
            str += " where LOGIN_NAME ='Developer' and VIEW_PAGE = 1 ";
            str += " and T.MenuID = O.ID) >0  then 1  else 0 end";
            str += " )PER ";
            str += " FROM OL_TBLMainMenu O";
            str += " Left Join  TBL_USER_Permissions_New P on O.Id= P.MenuID and  LOGIN_NAME ='Developer' and VIEW_PAGE = 1 ";
            str += " where [Type] ='GIMS' and  Show +',' like '" + ParentsMenu + ",%'";
            str += " ORder BY  6 ,Parent_id,Show";

            //str = "SELECT id FID, View_MenuName Form,Accessory,LocalImp,URL, ";
            //str += " case when (select Count(*) from TBL_USER_Permissions_New T where LOGIN_NAME ='" + UserName + "' and VIEW_PAGE = 1 and T.MenuID = O.ID) >0  then 1  else 0 end PER ";
            //str += " FROM OL_TBLMainMenu O where  [Type] ='" + RightsType + "' and  Show +',' like '" + ParentsMenu + ",%' ORder BY 6 ,Parent_id,Show";
        }
        else
        {
            str = " SELECT O.id MenuId, View_MenuName Menu_Name,0 CountPremises,'' AllPremisesRights,0 CountSubPage,'' AllSubReportRights ";
            str += " ,isnull(P.VIEW_PAGE,0) View_Page, Accessory,O.LocalImp,URL,(case when (select Count(*) from TBL_USER_Permissions_New T";
            str += " where LOGIN_NAME ='Developer' and VIEW_PAGE = 1 ";
            str += " and T.MenuID = O.ID) >0  then 1  else 0 end";
            str += " )PER ";
            str += " FROM OL_TBLMainMenu O";
            str += " Left Join  TBL_USER_Permissions_New P on O.Id= P.MenuID and  LOGIN_NAME ='Developer' and VIEW_PAGE = 1 ";
            str += " where [Type] ='GIMS' and  URL <> ''";
            str += " ORder BY  6 ,Parent_id,Show";


            //str = "SELECT id FID, View_MenuName Form,Accessory,LocalImp,URL, ";
            //str += " case when (select Count(*) from TBL_USER_Permissions_New T where LOGIN_NAME ='" + UserName + "' and VIEW_PAGE = 1 and T.MenuID = O.ID) >0  then 1  else 0 end PER ";
            //str += " FROM OL_TBLMainMenu O where [Type] ='" + RightsType + "' and  URL <> '' ORder BY  6 ,Parent_id,Show";
        }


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

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CGCommonClass[] BindGrid1(string UserId)
    {
        DataTable dt = null;
        List<CGCommonClass> details = new List<CGCommonClass>();
        string str = " ";
        str = "OL_SPBindMenuPermission  " + UserId + "";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;

        foreach (DataRow dtrow in dt.Rows)
        {
            CGCommonClass Obj = new CGCommonClass();
            Obj.id1 = dtrow["idGrup"].ToString();
            Obj.Menu_Name = dtrow["Menu_Name"].ToString();
            Obj.parent = dtrow["parent"].ToString();
            Obj.level = dtrow["level"].ToString();
            Obj.isLeaf = Convert.ToBoolean(dtrow["isLeaf"].ToString());
            Obj.expanded = Convert.ToBoolean(dtrow["expanded"].ToString());
            Obj.loaded = Convert.ToBoolean(dtrow["loaded"].ToString());

            //Obj.MenuWisePremises = dtrow["MenuWisePremises"].ToString();
            // Obj.SubReportRights = dtrow["SubReportRights"].ToString();
            Obj.MenuId = dtrow["MenuId"].ToString();
            Obj.CountPremises = dtrow["CountPremises"].ToString();
            Obj.CountSubPage = dtrow["CountSubPage"].ToString();
            Obj.AllPremisesRights = dtrow["AllPremisesRights"].ToString();
            Obj.AllSubReportRights = dtrow["AllSubReportRights"].ToString();
            Obj.View_Page = dtrow["View_Page"].ToString();



            details.Add(Obj);
        }



        return details.ToArray();
    }

    public class CGCommonClass
    {
        public string id1 { get; set; }
        public string Menu_Name { get; set; }
        public string parent { get; set; }
        public string level { get; set; }
        public Boolean isLeaf { get; set; }
        public Boolean expanded { get; set; }
        public Boolean loaded { get; set; }
        public string MenuWisePremises { get; set; }
        public string SubReportRights { get; set; }
        public string MenuId { get; set; }
        public string CountPremises { get; set; }
        public string CountSubPage { get; set; }
        public string AllPremisesRights { get; set; }
        public string AllSubReportRights { get; set; }
        public string View_Page { get; set; }

    }
    #endregion
    #region Bind Sub Reports
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommonClass[] BindSubReports(string UserId, string UserName, string MenuId)
    {

        List<CCommonClass> details = new List<CCommonClass>();

        string str = "";

        //  str = "Select Distinct P.PermissionName DataValue,P.PermissionID DataId  ";
        //   str += " ,case when isnull(U.Permission_ID,0)=0 then 0 else 1 end Active from Ol_PagePermissions P ";
        //   str += " Left Join Ol_UserPage_Permission U On  P.PermissionID=U.Permission_ID and UserId=" + UserId + " ";
        //  str += " Where   isnull(Is_Deleted,0)=0 and P.PageID=" + MenuId + " ";

        str = " Select Distinct P.PermissionName DataValue,P.PermissionID DataId ";
        str += " ,case when isnull(U.UserPermissionID,0)=0 then 0 else 1 end Active from Ol_PagePermissions P  ";
        str += " Left Join Ol_UserPermissions U On  P.PermissionID=U.PermissionID and UserName='" + UserName + "'  ";
        str += "  Where   isnull(Is_Deleted,0)=0 and P.PageID=" + MenuId + " ";

        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            CCommonClass Obj = new CCommonClass();
            Obj.DataId = dtrow["DataId"].ToString();
            Obj.DataValue = dtrow["DataValue"].ToString();
            Obj.Active = dtrow["Active"].ToString();

            details.Add(Obj);
        }


        return details.ToArray();
    }
    #endregion
    #region Save Data
    [WebMethod]
    public static string SaveRecord(CMainGrid[] GridMaindata, string UserId, string UserName, string AllMainLocation, string AllMainselectedLoc, string DefaultPage)
    {

        var Mainret = 0;

        string str = "";

        str = "Update  User_Right  set TNADefaultPageID=" + DefaultPage + ",UserGroupPremises='" + AllMainselectedLoc + "' where id=" + UserId + "";
        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();

        foreach (CMainGrid Mainrow in GridMaindata.ToList())
        {
            #region Menu Updation

            str = " if exists(select *  from  TBL_USER_Permissions_New where UserId=" + UserId + " and MenuId=" + Mainrow.MenuId + ")";
            str += " Begin";
            str += " update  TBL_USER_Permissions_New set View_Page=" + Mainrow.MenuSelect + " ";
            str += "    where  UserId=" + UserId + " and MenuId=" + Mainrow.MenuId + " ";
            str += " End ";
            str += " else if(" + Mainrow.MenuSelect + "=1)";
            str += " begin";
            str += " insert into TBL_USER_Permissions_New (UserId,Login_Name,MenuId,View_Page)";
            str += " values(" + UserId + ",'" + UserName + "'," + Mainrow.MenuId + "," + Mainrow.MenuSelect + ")	";
            str += " End	";
            Mainret += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
            #endregion
            #region Menu Wise Location Insert
            string[] ArrAllPremises = (Mainrow.AllPremisesRights).Split(',');
            #endregion
            #region Menu Wise Sub forms
            string[] ArrAllSubReportRights = (Mainrow.AllSubReportRights).Split(',');

            if (ArrAllSubReportRights[0] != "")
            {
                string strMenuSubForms = "";

                strMenuSubForms = "  Delete U from  Ol_PagePermissions P ";
                strMenuSubForms += "   Left Join Ol_UserPermissions U On  P.PermissionID=U.PermissionID and UserName='" + UserName + "'";
                strMenuSubForms += " Where P.PageID=" + Mainrow.MenuId + "";

                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strMenuSubForms).ToString();

                for (int i = 0; i < ArrAllSubReportRights.Length; i++)
                {
                    if (ArrAllSubReportRights[i] != "" && ArrAllSubReportRights[i] != "0")
                    {
                        strMenuSubForms = " if not exists( Select * from Ol_UserPermissions where UserName=" + UserName + "";
                        strMenuSubForms += "    and PermissionID=" + ArrAllSubReportRights[i] + ")";
                        strMenuSubForms += " begin";
                        strMenuSubForms += " insert into Ol_UserPermissions(UserName,PermissionID,GroupId,Status,PremisesIds)";
                        strMenuSubForms += "   values(" + UserName + "," + ArrAllSubReportRights[i] + ",1,1,'')";
                        strMenuSubForms += " end";
                        Mainret += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strMenuSubForms);
                    }
                }
            }
            #endregion

        }

        return Mainret.ToString();
    }

    public class CMainGrid
    {

        public string MenuId { get; set; }
        public string AllPremisesRights { get; set; }
        public string AllSubReportRights { get; set; }
        public string MenuSelect { get; set; }
        public string PermissionName { get; set; }
        public string PermissionID { get; set; }
        public string PageID { get; set; }
        public string Is_Deleted { get; set; }

    }
    #endregion
    #region Bind Grid
    [WebMethod]
    public static List<Dictionary<string, object>> BindSubRights(string UserId, string PageId)
    {
        DataTable dt = null;

        string str = " ";
        str = "Select PermissionID,PageID,PermissionName,isnull(Is_Deleted,0) Is_Deleted from Ol_PagePermissions";
        str += " where  PageID=" + PageId + "";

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
    #endregion
    #region Save Sub Rights
    [WebMethod]
    public static string SubRights(CMainGrid[] GridMaindata, string UserId)
    {
        var Mainret = 0;
        string str = "";
        foreach (CMainGrid Mainrow in GridMaindata.ToList())
        {

            str = " if  (" + Mainrow.PermissionID + "=0)";
            str += " Begin";
            str += " insert into Ol_PagePermissions (PageID,PermissionName,Is_Deleted)";
            str += "    values(" + Mainrow.PageID + ",'" + Mainrow.PermissionName + "'," + Mainrow.Is_Deleted + ")	";
            str += " End";
            str += " Else";
            str += "    Begin";
            str += "        Update  Ol_PagePermissions set Is_Deleted=" + Mainrow.Is_Deleted + "  where PermissionID=" + Mainrow.PermissionID + "";
            str += "    End ";

            Mainret += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

        }

        return Mainret.ToString();
    }

    #endregion
    #region Copy Rights
    [WebMethod]
    public static string CopyRights(string NewUserId, string NewUserName, string OldUserId)
    {
        int Mainret = 0;
        string Str = "", Str1 = "", Str2 = "", Str3 = "", Str4 = "";



        Str = " insert into TBL_USER_Permissions_New (UserId,Login_Name,MenuId,View_Page)";
        Str += " Select " + NewUserId + ",'" + NewUserName + "',MenuId,View_Page from TBL_USER_Permissions_New";
        Str += " where MenuId not in(Select MenuId from TBL_USER_Permissions_New where UserId=" + NewUserId + ") and UserId=" + OldUserId + "";

        Mainret += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, Str);

        Str1 = " insert into Ol_UserPage_Permission (UserId,Permission_ID)";
        Str1 += " Select  " + NewUserId + ",Permission_ID from Ol_UserPage_Permission";
        Str1 += " where Permission_ID not in(Select Permission_ID from Ol_UserPage_Permission where UserId= " + NewUserId + ") and UserId=" + OldUserId + "";

        Mainret += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, Str1);

        Str2 = " insert into Ol_UserPage_Location (UserId,PageID,Location_ID)";
        Str2 += " Select " + NewUserId + ",PageID,Location_ID from Ol_UserPage_Location";
        Str2 += " where Location_ID not in(Select Location_ID from Ol_UserPage_Location where UserId=" + NewUserId + ") and UserId=" + OldUserId + "";

        Mainret += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, Str2);

        Str3 = " insert into TBL_UserWiseLocation (userId,LocationId,Active)";
        Str3 += " Select " + NewUserId + ",LocationId,Active from TBL_UserWiseLocation";
        Str3 += " where LocationId not in(Select LocationId from TBL_UserWiseLocation where UserId=" + NewUserId + ") and UserId=" + OldUserId + "";

        Mainret += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, Str3);



        Str4 = " update Users set DefaultPageID=(";
        Str4 += "	Select DefaultPageID from Users where Id=" + OldUserId + "";
        Str4 += " ) where Id=" + NewUserId + "";

        Mainret += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, Str4);

        return Mainret.ToString();
    }

    #endregion

}
