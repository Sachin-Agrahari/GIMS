using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

/// <summary>
/// Summary description for SessionManager
/// </summary>
public class SessionManager
{
    public SessionManager()
    {
    }

    public static string USER_ID
    {
        get
        {
            HttpContext context = HttpContext.Current;
            if (context.Session["USER_ID"] == null)
                return "GUEST";
            else
                return (string)context.Session["USER_ID"];
        }
        set
        {
            HttpContext context = HttpContext.Current;
            context.Trace.Warn("Setting USER_ID");
            context.Session["USER_ID"] = value;
        }
    }

    public static string USER_NAME
    {
        get
        {
            HttpContext context = HttpContext.Current;
            if (context.Session["USER_NAME"] == null)
                return "GUEST";
            else
                return (string)context.Session["USER_NAME"];
        }
        set
        {
            HttpContext context = HttpContext.Current;
            context.Trace.Warn("Setting USER_NAME");
            context.Session["USER_NAME"] = value;
        }
    }

    public static string ADMIN_ID
    {
        get
        {
            HttpContext context = HttpContext.Current;
            if (context.Session["ADMIN_ID"] == null)
                return "GUEST";
            else
                return (string)context.Session["ADMIN_ID"];
        }
        set
        {
            HttpContext context = HttpContext.Current;
            context.Trace.Warn("Setting ADMIN_ID");
            context.Session["ADMIN_ID"] = value;
        }
    }

    public static string ADMIN_NAME
    {
        get
        {
            HttpContext context = HttpContext.Current;
            if (context.Session["ADMIN_NAME"] == null)
                return "GUEST";
            else
                return (string)context.Session["ADMIN_NAME"];
        }
        set
        {
            HttpContext context = HttpContext.Current;
            context.Trace.Warn("Setting ADMIN_NAME");
            context.Session["ADMIN_NAME"] = value;
        }
    }

    public static string FACULTY_ID
    {
        get
        {
            HttpContext context = HttpContext.Current;
            if (context.Session["FACULTY_ID"] == null)
                return "GUEST";
            else
                return (string)context.Session["FACULTY_ID"];
        }
        set
        {
            HttpContext context = HttpContext.Current;
            context.Trace.Warn("Setting FACULTY_ID");
            context.Session["FACULTY_ID"] = value;
        }
    }

    public static string FACULTY_NAME
    {
        get
        {
            HttpContext context = HttpContext.Current;
            if (context.Session["FACULTY_NAME"] == null)
                return "GUEST";
            else
                return (string)context.Session["FACULTY_NAME"];
        }
        set
        {
            HttpContext context = HttpContext.Current;
            context.Trace.Warn("Setting FACULTY_NAME");
            context.Session["FACULTY_NAME"] = value;
        }
    }

}
