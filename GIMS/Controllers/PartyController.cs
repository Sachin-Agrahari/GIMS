using DataAccess;
using EntityClass;
using GIMS.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace GIMS.Controllers
{
    public class PartyController : Controller
    {
        PTY_MTData objpty = new PTY_MTData();
        General GN = new General();
        private readonly int _pageSize = 10;

        // GET: Party
        public ActionResult UpdateMSMENO(int PartyId)
        {
           
            var party = objpty.GetPartyDetail(PartyId);
            return View(party);
        }

        [HttpPost] 
        [ValidateInput(false)]
        public ActionResult UpdateMSMENO(int id, string Category, string MSME_No)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            objpty.UpdatePartyMSME(id, MSME_No, Category);
            ViewData["Data"] = "Record Saved";
            var party = objpty.GetPartyDetail(id);
            return View(party);
        }

        #region PartyMaster
        public ActionResult PartyMaster()
        {
            return View();
        }

        public ActionResult ViewPartyMaster(int page = 1, string searchQuery = "")
        {
            var products = objpty.ViewPartyMaster(page, searchQuery);
            ViewBag.CurrentPage = page;
            if (page > 10)
            {
                ViewBag.TotalPages = Math.Ceiling((double)products[0].TotalCount / 10);
            }
            else
            {
                ViewBag.TotalPages = Math.Ceiling((double)products[0].TotalCount / _pageSize);
            }
            ViewBag.SearchQuery = searchQuery;
            if (Request.IsAjaxRequest())
            {
                return Json(products, JsonRequestBehavior.AllowGet);
            }
            return View("ViewPartyMaster", products);
        }

        public ActionResult GetMaster()
        {
            DataSet ds = objpty.GetMaster();
            string result = JsonConvert.SerializeObject(ds);
            return Json(result);
        }

        public ActionResult ManageParty(tblPTY_MT PartyData)
        {
            string result = objpty.ManageParty(PartyData);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult SetPartyData(int PartyID)
        {
            DataTable dt = objpty.SetPartyData(PartyID);
            string result = JsonConvert.SerializeObject(dt);
            return Json(result);
        }
        #endregion PartyMaster
    }
}