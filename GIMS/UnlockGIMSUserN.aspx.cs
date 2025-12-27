using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Threading;
using System.Web;
using System.Web.Script.Services;
using System.Web.Security;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class UnlockGIMSUserN : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //string userName = "1";
        //if (System.Web.HttpContext.Current.User.Identity.IsAuthenticated)
        //{

        //     userName = "Hello, " + System.Web.HttpContext.Current.User.Identity.Name;

        //}
        //else
        //{
        //    userName = "Sorry";
        //}

        //LblSystemUserName.Text = userName + "Sanjay";
        //LblSystemUserName1.Text = UserName2;
        //LblSystemUserName2.Text = UserName3;
        //LblSystemUserName3.Text = vUserName4;
        //LblSystemUserName4.Text = vUserName6;
    }
    #region Bind User
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CUsers[] BindUser(int LockType)
    {

        DataTable dt = new DataTable();
        List<CUsers> details = new List<CUsers>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string strbind = "";
            if (LockType == 0)
            {
                strbind = "Select ID DataId,[USER] DataValue from User_Right where User_Lock=1";
            }
            else
            {
                strbind = "Select ID DataId,[USER_Name] DataValue from pads..Users where User_Lock=1";
            }

            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);

                CUsers USers = new CUsers();
                USers.DataId = "";
                USers.DataValue = "";
                details.Add(USers);

                foreach (DataRow dtrow in dt.Rows)
                {
                    USers = new CUsers();
                    USers.DataId = dtrow["DataId"].ToString();
                    USers.DataValue = dtrow["DataValue"].ToString();

                    details.Add(USers);
                }
            }
        }
        return details.ToArray();
    }
    public class CUsers
    {
        public string DataId { get; set; }
        public string DataValue { get; set; }
    }
    #endregion
    #region Unlocked User
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string Unlocked_User(string AllUser, string UserId, int LockType, string ResetPwd, int CheckReset, string UserName)
    {
        int Ret = 0;
        DataTable dt = new DataTable();
        List<CUsers> details = new List<CUsers>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {

            string strbind = "";
            if (AllUser == "0")
            {
                if (LockType == 0)
                {

                    if (CheckReset == 0)
                        strbind = "update User_Right set User_Lock=0,User_Counter=0  where User_Lock=1 and [user]='" + UserName + "'";
                    else
                        strbind = "update User_Right set User_Lock=0,User_Counter=0,PASSWORD='" + ResetPwd + "'  where  [user]='" + UserName + "'";
                }
                else
                {
                    if (CheckReset == 0)
                        strbind = "update pads..Users set User_Lock=0,User_Counter=0  where User_Lock=1 and [user_name]='" + UserName + "'";
                    else
                        strbind = "update pads..Users set User_Lock=0,User_Counter=0,PASSWORD='" + ResetPwd + "'  where  [user_name]='" + UserName + "'";

                }
            }
            else
            {
                strbind = "update User_Right set User_Lock=0,User_Counter=0  where User_Lock=1";
                strbind += " update pads..Users set User_Lock=0,User_Counter=0  where User_Lock=1";
            }

            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                Ret = cmd.ExecuteNonQuery();
            }
        }

        return Ret.ToString();
    }
    #endregion
}