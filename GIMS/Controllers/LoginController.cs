using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using System.Net.Http.Formatting;
using DataAccess;

namespace GIMS.Controllers
{

    public class LoginController : Controller
    {
        Line_Data LineObj = new Line_Data();
        // GET: Login
        [HttpGet]
        public ActionResult Index(string ReturnUrl)
        {
            ViewBag.ReturnUrl = ReturnUrl;
            FormsAuthentication.SignOut();
            return View();
        }
        //[HttpPost]
        //[Authorize]
        //public ActionResult Logout()
        //{
        //    FormsAuthentication.SignOut();
        //    return RedirectToAction("Index");
        //}
        [Authorize]
        public ActionResult LogOut()
        {
            FormsAuthentication.SignOut();
            return Redirect(Request.UrlReferrer.AbsoluteUri);
            //return RedirectToAction("Index", "Login");
        }

        // GET: /Line/
        public ActionResult GetLines(string compcode, string department)
        {
            return Json(new { aaData = LineObj.GetLineNo(compcode, department) }, JsonRequestBehavior.AllowGet);

        }

        public ActionResult GetEmployee(string TxtCode)
        {
            var url = "http://192.168.41.4:84/employee/EmployeeByCodeAll";
            string urlParameters = "?Code=" + TxtCode + "&EmployeeStatus=1";
            string message = string.Empty;

            var client = new HttpClient();
            client.BaseAddress = new Uri(url);
            // Add an Accept header for JSON format.
            client.DefaultRequestHeaders.Accept.Add(
               new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
            // Get data response
            var response = client.GetAsync(urlParameters).Result;
            var CODE = "";

            if (response.IsSuccessStatusCode)
            {
                // Parse the response body
                var dataObjects = response.Content
                               .ReadAsAsync<IEnumerable<DataObject>>().Result;

                return Json(new { aaData = dataObjects }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                Console.WriteLine("{0} ({1})", (int)response.StatusCode,
                              response.ReasonPhrase);
                return Json(new { aaData = "" }, JsonRequestBehavior.AllowGet);
            }
        }


        [HttpPost]
        [AllowAnonymous]
        public ActionResult Index(string TxtCode, string HCompCode, string Line, string Designation)
        {
            FormsAuthentication.SetAuthCookie(TxtCode, false);
            int UnitChange = 1;
            if (Designation == "Q.A." || Designation == "Q.C.")
                UnitChange = 0;

            if (HCompCode != "")
                return Redirect("/stitch/GetStitchReport?CompCode=" + HCompCode + "&Date=&Line=" + Line);
                //return Redirect("/Stitch/ProdDashBoard?CompCode=" + HCompCode + "&Line=" + Line + "&StyleID=0&ChangeUnit=" + UnitChange + "&Date=" + DateTime.Now.ToString("dd-MMM-yyyy"));
            else
                return View();
            //var url = "http://192.168.41.4:84/employee/EmployeeByCodeAll";
            //string urlParameters = "?Code="+ TxtCode + "&EmployeeStatus=1";
            //string message = string.Empty;

            //var client = new HttpClient();
            //client.BaseAddress = new Uri(url);
            //// Add an Accept header for JSON format.
            //client.DefaultRequestHeaders.Accept.Add(
            //   new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
            //// Get data response
            //var response = client.GetAsync(urlParameters).Result;
            //var CODE = "";
            //if (response.IsSuccessStatusCode)
            //{
            //    // Parse the response body
            //    var dataObjects = response.Content
            //                   .ReadAsAsync<IEnumerable<DataObject>>().Result;
            //    foreach (var d in dataObjects)
            //    {
            //        FormsAuthentication.SetAuthCookie(d.CODE+ "|"+ d.EMPLOYEE,false);
            //        string decodedUrl = "";
            //        if (!string.IsNullOrEmpty(ReturnUrl))
            //            decodedUrl = Server.UrlDecode(ReturnUrl);

            //        //Login logic...

            //        if (Url.IsLocalUrl(decodedUrl))
            //        {
            //            return Redirect(decodedUrl);
            //        }
            //    }



            //    message = "Username is incorrect.";
            //}
            //else
            //{
            //    Console.WriteLine("{0} ({1})", (int)response.StatusCode,
            //                  response.ReasonPhrase);
            //}

            //ViewBag.Message = message;
            //return Redirect(Request.UrlReferrer.AbsoluteUri);
            //return View(Request.UrlReferrer);
            // return View("/Login/Index?ReturnUrl="+ ReturnUrl);
        }
    }




    internal class DataObject
    {
        public string CODE { get; set; }
        public string EMPLOYEE { get; set; }
        public string COMPCODE { get; set; }
        public string DEPARTMENT { get; set; }
        public string DESIGNATION { get; set; }
    }
}