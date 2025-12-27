using CommonLogic;
using EntityClass;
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
    public class MenuData
    {
        public List<ol_tblmainmenu> GetMenuList(string UserName = "Developer")
        {
            List<ol_tblmainmenu> details = new List<ol_tblmainmenu>();
            DataTable dt = new DataTable();
            string str = " Select distinct * from (Select * from ol_tblmainmenu where [Type] ='GIMS'   and ID in (select MenuID from TBL_USER_Permissions_New where LOGIN_NAME ='" + UserName + "' and View_Page = 1)  ";
            str += " Union All ";
            str += " Select * from ol_tblmainmenu where ID in (Select item from dbo.Split( ";
            str += " (select  STUFF((Select ',' + show + '' as [text()] from ol_tblmainmenu where [Type] ='GIMS'   and ID in (select MenuID from TBL_USER_Permissions_New ";
            str += "where LOGIN_NAME ='" + UserName + "' and View_Page = 1) Group By show for xml PATH('')), 1, 1, '')),',')) ) TY  where Parent_Id=0  order by ParentSeq,Seq ";

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            foreach (DataRow dtrow in dt.Rows)
            {
                ol_tblmainmenu CommonDet = new ol_tblmainmenu();
                CommonDet.ID = Conversion.ConvertStringToInt(dtrow["ID"].ToString());
                CommonDet.Menu_Name = dtrow["Menu_Name"].ToString();
                CommonDet.Parent_Id = Conversion.ConvertStringToInt(dtrow["Parent_Id"].ToString());
                CommonDet.URL = dtrow["URL"].ToString() == "" ? "" : ("/" + dtrow["URL"].ToString());
                CommonDet.Seq = Conversion.ConvertStringToInt(dtrow["Seq"].ToString());
                CommonDet.Tooltip = dtrow["Tooltip"].ToString();
                CommonDet.View_MenuName = dtrow["View_MenuName"].ToString();
                CommonDet.MType = dtrow["MType"].ToString();
                CommonDet.SubMenu = GetSubMenuList(CommonDet.ID, UserName);

                details.Add(CommonDet);
            }

            return details;

        }

        public List<ol_tblmainmenu> GetSubMenuList(int ParentID, string UserName = "Developer")
        {
            List<ol_tblmainmenu> details = new List<ol_tblmainmenu>();
            DataTable dt = new DataTable();
            //   string str = "Sp_BindMenuSubParentChild " + ParentID + ",'" + UserName + "','GIMS',0";
            // string str = "Sp_BindMenu " + ParentID + ",'" + UserName + "','GIMS',0";
            string str = "   Select* from ol_tblmainmenu where Parent_Id = " + ParentID + " Order by  MType,Seq ";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            foreach (DataRow dtrow in dt.Rows)
            {
                ol_tblmainmenu CommonDet = new ol_tblmainmenu();
                CommonDet.ID = Conversion.ConvertStringToInt(dtrow["ID"].ToString());
                CommonDet.Menu_Name = dtrow["Menu_Name"].ToString();
                CommonDet.Parent_Id = Conversion.ConvertStringToInt(dtrow["Parent_Id"].ToString());
                CommonDet.URL = dtrow["URL"].ToString() == "" ? "" : ("/" + dtrow["URL"].ToString());
                CommonDet.Seq = Conversion.ConvertStringToInt(dtrow["Seq"].ToString());
                CommonDet.Tooltip = dtrow["Tooltip"].ToString();
                CommonDet.View_MenuName = dtrow["View_MenuName"].ToString();
                CommonDet.MType = dtrow["MType"].ToString();
                CommonDet.SubMenu = GetSubMenuList(CommonDet.ID, UserName);


                details.Add(CommonDet);
            }

            return details;

        }
    }
}
