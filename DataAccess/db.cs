using EntityClass;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;

namespace DataAccess
{
    public class db
    {

        public List<ol_tblmainmenu> Master_FillMainParent()
        {
            string Cont = "";
            string URL = ConfigurationManager.AppSettings["portno"].ToString();
            if (URL == "180.151.12.214:89")
                Cont = " and onlineFlag =1 ";

            string MS_LoginName = HttpContext.Current.Session["LoginName"].ToString();
            DataSet ds = new DataSet();
            string str = " Select distinct * from (Select * from ol_tblmainmenu where [Type] ='GIMS' " + Cont + " and ID in (select MenuID from TBL_USER_Permissions_New where LOGIN_NAME ='" + MS_LoginName + "' and View_Page = 1)  ";
            str += " Union All ";
            str += " Select * from ol_tblmainmenu where ID in (Select item from dbo.Split( ";
            str += " (select  STUFF((Select ',' + show + '' as [text()] from ol_tblmainmenu where [Type] ='GIMS' " + Cont + " and ID in (select MenuID from TBL_USER_Permissions_New ";
            str += "where LOGIN_NAME ='" + MS_LoginName + "' and View_Page = 1) Group By show for xml PATH('')), 1, 1, '')),',')) ) TY  where Parent_Id=0  order by ParentSeq,Seq ";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

            List<ol_tblmainmenu> _tblmainmenu = new List<ol_tblmainmenu>();
            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                _tblmainmenu.Add(new ol_tblmainmenu
                {
                    ID = Convert.ToInt32(dr["ID"]),
                    Menu_Name = UppercaseFirst(dr["Menu_Name"].ToString()),
                    Parent_Id = Convert.ToInt32(dr["ID"].ToString()),
                    URL = CreateURL(dr["URL"].ToString()),
                    Tooltip = dr["Tooltip"].ToString(),
                    Targetframe = dr["Targetframe"].ToString()
                });
            }
            return _tblmainmenu;
        }


        string UppercaseFirst(string s)
        {
            // Check for empty string.
            if (string.IsNullOrEmpty(s))
            {
                return string.Empty;
            }
            // Return char and concat substring.
            //return char.ToUpper(s[0]) + s.Substring(1).ToLower();
            return s.ToUpper();
        }

        public List<ol_tblmainmenu> Master_FillSubParent(int ParentID)
        {
            string Cont = "0";
            string URL = ConfigurationManager.AppSettings["portno"].ToString();
            if (URL == "180.151.12.214:89")
                Cont = " and onlineFlag =1 ";

            string MS_LoginName = HttpContext.Current.Session["LoginName"].ToString();
            DataSet ds = new DataSet();
            string str = "Sp_BindMenu " + ParentID + ",'" + MS_LoginName + "','GIMS'," + Cont + "";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

            List<ol_tblmainmenu> _tblmainmenu = new List<ol_tblmainmenu>();
            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                _tblmainmenu.Add(new ol_tblmainmenu
                {
                    ID = Convert.ToInt32(dr["ID"]),
                    Menu_Name = UppercaseFirst(dr["Menu_Name"].ToString()),
                    Parent_Id = Convert.ToInt32(dr["ID"].ToString()),
                    URL = CreateURL(dr["URL"].ToString()),
                    Tooltip = dr["Tooltip"].ToString(),
                    Targetframe = dr["Targetframe"].ToString()
                });
            }
            return _tblmainmenu;
        }

        string CreateURL(string URL)
        {
            if (URL != "")
            {
                if (URL.Contains(".aspx"))
                {
                    
                    if (URL.Contains("?"))
                    {
                        URL = "/" + URL + "&ChangeMasterPage=true";
                    }
                    else
                    {
                        URL = "/" + URL + "?ChangeMasterPage=true";
                    }
                }                
            }
           

            return URL;
        }

    }
}