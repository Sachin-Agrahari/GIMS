using DataAccess;
using EntityClass;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace GIMS.Controllers
{
    public class PermissionController : Controller
    {
        Permission_Data objPagePremises = new Permission_Data();
        // GET: AllocatePagePremises
        public ActionResult Index()
        {
            return View();
        }

        #region PagePremises

        public ActionResult AllocatePagePremises()
        {
            return View();
        }

        public ActionResult GetUserRightDetails()
        {
            var result = "";
            try
            {
                DataTable dt = objPagePremises.GetUserRightDetails();
                result = JsonConvert.SerializeObject(dt);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error In GetUserRightDetails" + ex.Message);
            }
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetPageDetails()
        {
            var result = "";
            try
            {
                DataTable dt = objPagePremises.GetPageDetails();
                result = JsonConvert.SerializeObject(dt);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error In GetUserRightDetails" + ex.Message);
            }
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult SetAllocatePageDetails(string PageID, string Login)
        {
            var result = "";
            try
            {
                DataSet ds = objPagePremises.SetAllocatePageDetails(PageID, Login);
                result = JsonConvert.SerializeObject(ds);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error In SetAllocatePageDetails" + ex.Message);
            }
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult SetAllocateAssignPremises(string Login, string PermissionID)
        {
            var result = "";
            try
            {
                DataSet ds = objPagePremises.SetAllocateAssignPremises(Login, PermissionID);
                result = JsonConvert.SerializeObject(ds);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error In GetUserRightDetails" + ex.Message);
            }
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ManageAllocatePremises(List<AllocatePagePremises> Checkdata, string Login, string PermissionID)
        {
            try
            {
                int r = objPagePremises.ManageAllocatePremises(Checkdata, Login, PermissionID);

                if (r > 0)
                {
                    return Json(new { status = "success", message = "Data saved successfully!" });
                }
                else
                {
                    return Json(new { status = "error", message = "Error saving data." });
                }
            }
            catch (Exception ex)
            {
                return View("ErrorView");
            }
        }

        #endregion PagePremises

        #region UserRolls

        public ActionResult UserRolls()
        {
            return View();
        }

        public ActionResult GetTypedata()
        {
            var result = "";
            try
            {
                DataTable dt = objPagePremises.GetTypedata();
                result = JsonConvert.SerializeObject(dt);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error In GetUserRightDetails" + ex.Message);
            }
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetDefaultPage(string Type)
        {
            var result = "";
            try
            {
                DataTable dt = objPagePremises.GetDefaultPage(Type);
                result = JsonConvert.SerializeObject(dt);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error In GetUserRightDetails" + ex.Message);
            }
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetUserRoles(string paycode)
        {
            var result = "";
            try
            {
                DataTable dt = objPagePremises.GetUserRoles(paycode);
                result = JsonConvert.SerializeObject(dt);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error In GetUserRightDetails" + ex.Message);
            }
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult ManageAssignPageRoles(string Roles, string Pages, string Types, string Login)
        {
            try
            {
                int r = objPagePremises.ManageAssignPageRoles(Roles, Pages, Types, Login);

                if (r > 0)
                {
                    return Json(new { status = "success", message = "Data saved successfully!" }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { status = "error", message = "Error saving data." }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                // Log the error if needed
                return Json(new { status = "error", message = "Exception: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult GetAssignPageRoles(string Login,string Types)
        {
            var result = "";
            try
            {
                DataTable dt = objPagePremises.GetAssignPageRoles(Login, Types);
                result = JsonConvert.SerializeObject(dt);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error In GetAssignPageRolls" + ex.Message);
            }
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult SaveProductionPermission(string PayCode, string PermissionProduction)
        {
            bool isSuccess = objPagePremises.SaveProductionPermission(PayCode, PermissionProduction);

            return Json(new
            {
                success = isSuccess,
                message = isSuccess ? "Data Saved Successfully" : "There is a problem to save the data"
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult GetPagePremissionType()
        {
            try
            {
                DataTable dt = objPagePremises.GetPagePremissionType();

                var list = dt.AsEnumerable() .Select(row => new
                             {
                                 MenueName = row["Menue Type"].ToString()
                             }) .ToList();

                return Json(new { Status = true, Data = list }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { Status = false, Message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult BindPermissionsData(string PayCode, string Type)
        {
            try
            { 
                DataTable dt = objPagePremises.BindPermissionsData(PayCode, Type);
                var data = dt.AsEnumerable().Select(row => new
                {
                    MenueName = row["Menu_Name"]?.ToString(),
                    MenueID = row["ID"]?.ToString(),
                    IsAllowed = row["IsAllowed"]?.ToString()
                }).ToList();

                return Json(new { Status = true, Data = data }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { Status = false, Message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult SavePermissions(string PayCode, string Type, string[] MenueID)
        {
            try
            {
                int result = objPagePremises.SavePermissions(PayCode, Type, MenueID);
                if(result>0)
                {
                    return Json(new { Status = true, Message = "Permission Added SuccessFully" });
                }
                else
                {
                    return Json(new { Status = false, Message = "There Is An Error While Adding Permissiobn" });
                }
            }
            catch(Exception Ex)
            {
                throw Ex;
            }
        }

        #endregion UserRolls

    }
}