using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web;
using System.Web.Mvc;
using DataAccess;
using EntityClass;
using System.IO;
using GIMS.Models;
using System.Data;

namespace GIMS.Controllers
{

    public class ProductionMachineController : Controller
    {
        MachineProd _Machine = new MachineProd();
        General objGen = new General();

        private readonly int _pageSize = 10;
        private readonly HttpClient _httpClient;

        public ProductionMachineController()
        {
            _httpClient = new HttpClient();
        }



        // GET: ProductionMachine
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult GetProductionMachineSupport()
        {
            return View();
        }

        public ActionResult CloseProductionMachineComplaint()
        {
            return View();
        }

        public ActionResult MachineBarcodePrint()
        {
            //string apiUrl = "https://yourapi.com/api/options"; // Replace with your actual API URL
            //var response =   _httpClient.GetStringAsync(apiUrl); // Fetch data as a JSON string
            //var options = JsonConvert.DeserializeObject<List<SelectListItem>>(response); // Deserialize JSON into a list of SelectListItems

            //// Pass the data to the view
            //ViewBag.Options = options;

            return View();
        }

        #region Machine
        public ActionResult MachineMaster()
        {
            return View();
        }

        public ActionResult GetAutoCompleteData(string Action, string Value)
        {
            var dt = _Machine.GetAutoCompleteData(Action, Value);
            var Result = JsonConvert.SerializeObject(dt);
            return Json(Result);
        }

        public ActionResult ManageMachineData(ol_MachineDetails MachineValue)
        {

            string result = _Machine.ManageMachineData(MachineValue, objGen.GetUser());
            return Json(result, JsonRequestBehavior.AllowGet);
        }


        public ActionResult ViewMachineMaster(string Data = "GetMachineData", string searchQuery = "", int page = 1, string Premises = "")
        {
            var products = _Machine.GetMachineData(Data, searchQuery, page, Premises);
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
            return View("ViewMachineMaster", products);
        }



        //public ActionResult ViewMachineMaster(string Data,string searchQuery = "", int page = 1)
        //{
        //    var products = _Machine.GetMachineCode(Data, searchQuery, page);
        //    ViewBag.CurrentPage = page;

        //    if (products.Count > 0)
        //    {
        //        if (page > 10)
        //        {
        //            ViewBag.TotalPages = Math.Ceiling((double)products[0].TotalCount / 10);
        //        }
        //        else
        //        {
        //            ViewBag.TotalPages = Math.Ceiling((double)products[0].TotalCount / _pageSize);
        //        }
        //    }
        //    else
        //    {
        //        ViewBag.TotalPages = 0;
        //    }
        //    ViewBag.SearchQuery = searchQuery;

        //    if (Request.IsAjaxRequest())
        //    {
        //        return Json(products, JsonRequestBehavior.AllowGet);
        //    }

        //    return View("ViewMachineMaster", products);
        //}

        public ActionResult SetMachineData(string Data)
        {
            var dt = _Machine.SetMachineData(Data);
            var Result = JsonConvert.SerializeObject(dt);
            return Json(Result);
        }

        public ActionResult GetCode()
        {
            var dt = _Machine.GetCode();
            var Result = JsonConvert.SerializeObject(dt);
            return Json(Result);
        }


        [HttpPost]
        public ActionResult ViewBarcodePdf(List<int> MachineIDs)
        {
            Reports_ReportGetData objReport = new Reports_ReportGetData();
            byte[] pdfBytes = objReport.BindMahchineBarcode(MachineIDs);
            return File(pdfBytes, "application/pdf");
        }


        public ActionResult DownloadExcel()
        {

            string filePath = Server.MapPath("~/GIMS_DOCUMENTS/ExcelTemplate/ExcelTemplate.xlsx");
            if (System.IO.File.Exists(filePath))
            {
                byte[] fileBytes = System.IO.File.ReadAllBytes(filePath);
                string fileName = Path.GetFileName(filePath);
                return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
            else
            {
                return HttpNotFound("File not found");
            }
        }


        public ActionResult DownloadExcelData(string CompCode)
        {
            DataTable dt = _Machine.DownloadExcelData(CompCode);
            var result = JsonConvert.SerializeObject(dt);
            return Json(result);
        }

        public ActionResult ManageExcelData(List<ol_MachineDetails> ManageExcelData, string Status)
        {
            string result = _Machine.ManageExcelData(ManageExcelData, Status, objGen.GetUser());
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        #endregion Machine


    }
}