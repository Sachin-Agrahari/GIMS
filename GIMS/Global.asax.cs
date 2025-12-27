
using DataAccess;
using GIMS.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using System.Web.Security;
using System.Web.SessionState;
using System.Web.UI;

namespace GIMS
{
    public partial class MvcApplication : System.Web.HttpApplication
    {

        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
        }


        void Application_PreRequestHandlerExecute(object src, EventArgs e)
        {
            // hook up the PreInit page handler
            Page p = this.Context.Handler as Page;
            if (p != null)
            {
                p.PreInit += new EventHandler(page_PreInit);
            }
        }

        protected void Application_AcquireRequestState(object sender, EventArgs e)
        {
            var URL = HttpContext.Current.Request.RawUrl.ToString().ToUpper();

            HttpContext context = HttpContext.Current;
            if (context != null && context.Session != null)
            {

                if (!URL.Contains("LOGINNEW.ASPX")
              && !URL.Contains("LEAVEREQUEST_POPUP.ASPX")
              && !URL.Contains("VACCINATION.ASPX")
              && !URL.Contains("LOGOUT.ASPX")
              && !URL.Contains("DOP_MAIL.ASPX")
               && !URL.Contains("GETBOMIMG2.ASPX")
               && !URL.Contains("STOCKREPORT.ASPX")
               && !URL.Contains("INTERTRANSFERCHALLAN.ASPX")
               && !URL.Contains(".CSS")
               && !URL.Contains(".JPG")
               && !URL.Contains(".WOFF")
               && !URL.Contains(".JS")
               && !URL.Contains("/PRODUCTIONENTRYAPP")
               && !URL.Contains("/GETPRODUCTIONENTRYTRACKER")
               && !URL.Contains("/GETPRODUCTIONTRACKERSUMMARY")
               && !URL.Contains("/STITCH")
               && !URL.Contains("/CHECKDOWNLOAD")
               && !URL.Contains("REPORTGETDATA.ASPX")

               && !(URL.Contains("/PRODUCTION/") && !URL.Contains("."))
              && !URL.Contains("/STYLEDETAIL/")
              && (!URL.Contains("/IE/") || URL.Contains("/IE/PROD_STYLETRANSFER"))
              && !URL.Contains("/PRODUCTION/SAVEPRODUCTION")
              && !URL.Contains("/BUYERORDER/GETORDERCOLOURS")
              && !URL.Contains("/UTILS/LIVECONNECTION")
              && !URL.Contains("/BUYERORDER/GETORDERPRINTS")
              && !URL.Contains("/BUYERORDER/GETORDERSIZES")
              && !URL.Contains("/BUYERORDER/GETORDERDESC")
              && !URL.Contains("/PRODUCTION/BINDTIMESLOT")
              && !URL.Contains("/PRODUCTION/LINEWITHPLANQTY")
              && !URL.Contains("/PRODUCTION/CURRENTBALANCESTYLE")
              && !URL.Contains("/PRODUCTION/GETLASTENTRYTRACKER")
                 && !URL.Contains("/LOGIN")   
                 && !URL.Contains("/PRODUCTIONDASHBOARD")
                 && !URL.Contains("MAINMASTERPAGEJS.ASPX")
                 && URL != "/"
               )
                {
                    if (HttpContext.Current.Session["LoginName"] == null)
                    {
                        context.Session["RedirectURL"] = Request.Url.AbsoluteUri.ToString();
                        Response.Redirect("/LoginNew.aspx");
                    }

                }

            }

        }






        protected void Application_BeginRequest()
        {


        }

        void page_PreInit(object sender, EventArgs e)
        {


            Page p = this.Context.Handler as Page;
            if (p != null)
            {
                if (Request.QueryString["ChangeMasterPage"] != null)
                {
                    if (Request.QueryString["ChangeMasterPage"].ToString() == "true" && p.MasterPageFile != null)
                        p.MasterPageFile = "~/Dashboard/MasterPage_Blank.master";
                }

                if (!Request.RawUrl.ToString().Contains("LoginNew.aspx")
                    && !Request.RawUrl.ToString().Contains("Leaverequest_popup.aspx")
                    && !Request.RawUrl.ToString().Contains("Vaccination.aspx")
                    && !Request.RawUrl.ToString().Contains("Logout.aspx")
                    && !Request.RawUrl.ToString().Contains("DOP_Mail.aspx")
                     && !Request.RawUrl.ToString().ToUpper().Contains("STOCKREPORT.ASPX")
                     && !Request.RawUrl.ToString().ToUpper().Contains("REPORTGETDATA.ASPX")
                    && !Request.RawUrl.ToString().ToUpper().Contains("INTERTRANSFERCHALLAN.ASPX")
                     && !Request.RawUrl.ToString().Contains("getBOMimg2.aspx")
                     && !Request.RawUrl.ToString().Contains("/UTILS/LIVECONNECTION"))
                {
                    string defaultPort = ConfigurationManager.AppSettings["portno"].ToString();
                    if (Session["LoginName"] == null)
                    {
                        string AppPort = ConfigurationManager.AppSettings["AppPort"].ToString();
                        Session["RedirectURL"] = Request.Url.AbsoluteUri.ToString();
                        Response.Redirect("/LoginNew.aspx");
                    }
                    General objGen = new General();
                    //   var OnlinePort = ConfigurationManager.AppSettings["OnlinePort"].ToString();
                    if (objGen.GetOnline() != 1 &&
                        Session["LoginName"].ToString().ToUpper() != "AJAYGUPTA"
                        && Session["LoginName"].ToString().ToUpper() != "DEVELOPER"
                        && Session["LoginName"].ToString().ToUpper() != "RU"
                        && Session["LoginName"].ToString().ToUpper() != "raghav@richagroup.com"
                        && Session["LoginName"].ToString().ToUpper() != "NEERAJR"
                        && Session["LoginName"].ToString().ToUpper() != "SHIPRA-MONIKA"
                        && Session["LoginName"].ToString().ToUpper() != "SHIPRA-JYOTI"
                            && Session["LoginName"].ToString().ToUpper() != "SHIPRA-ABHISHEK"
                            && Session["LoginName"].ToString().ToUpper() != "SHIPRA-VIKASSINHA"
                        && (defaultPort.Contains("180.151.12.214:89") || defaultPort.Contains("192.168.41.4:236")))
                    {
                        Response.Redirect("http://180.151.12.214:89//LeaveApplication/Leaverequest_popup.aspx");
                    }
                }

            }
        }


        private static readonly System.Collections.Generic.List<string> _sessions = new System.Collections.Generic.List<string>();
        private static readonly object padlock = new object();
    }
}
