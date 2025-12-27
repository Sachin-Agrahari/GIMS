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
    public class IssueController : Controller
    {
        IssueData db = new IssueData();

        // GET: Issue
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult ChangeStatus()
        {
            return View();
        }


        public ActionResult PendingToReceive(string M_Type = "A")
        {
            return View();
        }

        [HttpGet]
        public JsonResult PendingToReceiveData(string CompCode, string M_Type, string Knits_Flag = "")
        {
            try
            {
                DataTable dt = db.GetGRNDetails(CompCode, M_Type, Knits_Flag);
                return Json(ConvertDataTableToList(dt), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }
        private object ConvertDataTableToList(DataTable dt)
        {
            var list = new System.Collections.Generic.List<System.Collections.Generic.Dictionary<string, object>>();

            foreach (DataRow row in dt.Rows)
            {
                var dict = new System.Collections.Generic.Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    dict[col.ColumnName] = row[col];
                }
                list.Add(dict);
            }
            return list;
        }


        #region LotIssue

        public ActionResult LotIssue()
        {
            return View();
        }


        public ActionResult GetLotEntry(string keyNo, int StyleId, int Fabric, int Color, int Print, int Quality, int Accessory, int Size, int TypeId, string MatType,string FormType)
        {
            var Compname = Request.UserHostAddress;
            var userName = Session["LoginName"].ToString();
            DataTable dt = db.GetBaleNoWithKeyNo(keyNo, StyleId, Fabric, Color, Print, Quality, Accessory, Size, TypeId, MatType, FormType, Compname, userName);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result, JsonRequestBehavior.AllowGet);
        }


        public ActionResult SaveLotRecord(List<LotIssue> lotIssues, string ChallanNo, int MFabID, int MPrintID, int MAccessoryID, int MTypeID, int MSizeID, int MColorID, int MQualityID, string KeyNo, int Styleid, string FormType, string MatType)
        {
            try
            {
                var compCode = Session["CookieConnection"].ToString();
                var Compname = Request.UserHostAddress;
                var userName = Session["LoginName"].ToString();
                int result = db.SaveLotRecord(lotIssues, ChallanNo, compCode, Compname, MFabID, MPrintID,  MAccessoryID,  MTypeID,  MSizeID, MColorID, MQualityID, KeyNo, Styleid, userName, FormType, MatType);
                return Json(new { success = true, inserted = result });
            }
            catch (Exception ex)
            {
                return Json("Error: " + ex.Message);
            }
        }

       
        #endregion LotIssue
    }
}