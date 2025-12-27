using DataAccess;
using EntityClass;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data;
using Newtonsoft.Json;
using System.Data.SqlClient;
using GIMS.Models;

namespace GIMS.Controllers
{
    public class CutPartsController : Controller
    {
        CutParts_Data _cutparts = new CutParts_Data();
        public ActionResult Index()
        {
            return View();
        }
        private readonly int _pageSize = 10;

        public ActionResult CutParts(string searchQuery = "", int page = 1)
        {
            var products = _cutparts.GetCutParts();
            if (!string.IsNullOrWhiteSpace(searchQuery))
            {
                products = products
                    .Where(p => p.PartsName.ToLower().Contains(searchQuery.ToLower()))
                    .ToList();
            }

            var pagedProducts = products
                .Skip((page - 1) * _pageSize)
                .Take(_pageSize)
                .ToList();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = Math.Ceiling((double)products.Count() / _pageSize);
            ViewBag.SearchQuery = searchQuery;

            return View("CutParts", pagedProducts);
        }  
        public ActionResult AddCutParts()
        {
            return View("AddCutParts");
        }

        #region CutPartsStyle
        [HttpPost]
        public ActionResult GetData(int CutPartid)
        {
            var dt = _cutparts.GetCutPartsByID(CutPartid);
            return Json(dt);
        }


        public ActionResult InsertData(Ol_CutParts _CutPartsDetails)
        {
            string Result;
            if (_CutPartsDetails.CutPartid != null && _CutPartsDetails.CutPartid != 0)
            {
                Result = _cutparts.AddEditCutParts(0, _CutPartsDetails);
            }
            else
            {
                Result = _cutparts.AddEditCutParts(1, _CutPartsDetails);
            }
            return Json(Result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ManageCutParts()
        {
            return View();
        }

        public ActionResult BindPartsName()
        {
            string result;
            var products = _cutparts.BindCutParts();
            result = JsonConvert.SerializeObject(products);
            return Json(result);
        }

        [HttpPost]
        public ActionResult ManageCutPartsData(List<ManageStyleCutParts> dataToInsert)
        {
            try
            {
                if (dataToInsert == null || !dataToInsert.Any())
                {
                    return Json(new { success = false, message = "No data provided to save" });
                }

                var firstItem = dataToInsert.First();
                if (string.IsNullOrEmpty(firstItem.Key_Number) ||
                    string.IsNullOrEmpty(firstItem.Style_ID) ||
                    string.IsNullOrEmpty(firstItem.Description))
                {
                    return Json(new { success = false, message = "Key Number, Style ID, and Description are required" });
                }
                var groupedData = dataToInsert.GroupBy(x => new { x.Parts_ID, x.Parts_Name }).ToList();
                int totalRowsAffected = 0;

                foreach (var cutPart in dataToInsert)
                {
                    if (cutPart.Parts_ID <= 0 || string.IsNullOrEmpty(cutPart.Parts_Name))
                    {
                        continue; 
                    }
                    int rowsAffected = _cutparts.ManageCutPartsData(new List<ManageStyleCutParts> { cutPart });
                    totalRowsAffected += rowsAffected;
                }

                if (totalRowsAffected > 0)
                {
                    return Json(new
                    {
                        success = true,
                        message = $"Successfully processed {totalRowsAffected} records",
                        totalRecords = dataToInsert.Count,
                        processedRecords = totalRowsAffected
                    });
                }
                else
                {
                    return Json(new
                    {
                        success = false,
                        message = "No records were processed. Please check your data."
                    });
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in ManageCutPartsData: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack Trace: {ex.StackTrace}");

                return Json(new
                {
                    success = false,
                    message = $"An error occurred while saving data: {ex.Message}"
                });
            }
        }

       
        public ActionResult DeleteAllStyleDataByDescription(string Description, string Key, string Style)
        {
            try
            {
                int result = _cutparts.DeleteAllStyleDataByDescription(Description, Key, Style);
                return Json(new { success = result > 0, deletedCount = result });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public ActionResult GetStyleDataByDescription(string Description, string Key, string Style)
        {
            var dt = _cutparts.GetStyleDataByDescription(Description, Key, Style);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result);
        }

        public ActionResult DeleteStyleData(string Key, string Style, string PartsId, string Description)
        {
            int r = _cutparts.DeleteStyleData(Key, Style, PartsId, Description);
            return Json(r, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult GetStyleData(string Style)
        {
            DataTable dt = _cutparts.GetStyleData(Style);
            var result = new List<object>();

            foreach (DataRow row in dt.Rows)
            {
                result.Add(new
                {
                    id = row["id"],
                    text = row["STYLENO"]
                });
            }
            return Json(new { results = result });
        }
        #endregion CutParts 
    }
}