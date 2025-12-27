using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web;
using System.Web.Http;
using System.Web.Http.Description;

using Vgems_WebApi;
using Vgems_WebApi.Models;

namespace Vgems_WebApi.Controllers
{
    public class ColourController : ApiController
    {
        private vgems2005Entities db = new vgems2005Entities();

        [ResponseType(typeof(COLOUR))]
        public IHttpActionResult GetColour()
        {
            //USER_RIGHT user_right = db.USER_RIGHT.Find(id);


            var colour = (from j in db.COLOURs
                          where j.Active == 1
                          select new { DataID = j.id, DataValue = j.NAME }).Distinct().ToList();

            List<Colour> Collectcolour = new List<Colour>();

            Colour _colour = new Colour();
            _colour.DataID = 0;
            _colour.DataValue = " ";
            Collectcolour.Add(_colour);

            colour = colour.Union(from p1 in Collectcolour
                                  select new { p1.DataID, p1.DataValue }).OrderBy(p1 => p1.DataValue).ToList();

            //colour = colour.OrderBy(p1 => p1.DataValue);

            if (colour == null)
            {
                return NotFound();
            }

            return Ok(colour);
            //var result = new
            //{
            //    Count = colour.Count(),
            //    results = colour
            //};

            // return Json(new { d = result });
        }

        [HttpGet]
        public IHttpActionResult GetColours(string Prefix)
        {

            var colour = (from j in db.COLOURs
                          where j.Active == 1
                                && j.NAME.StartsWith(Prefix)
                          select new { DataID = j.id, DataValue = j.NAME }).Distinct().ToList();

            return Ok(colour);
        }

        class DataSearch
        {
            public string DataValue { get; set; }
            public int DataID { get; set; }
        }

        class ColourSearch
        {
            public List<DataSearch> data { get; set; }
            public int totalRecordsInServer { get; set; }
        }

        [HttpGet]
        public IHttpActionResult GetAutoColours(string Prefix)
        {
            var Fillter = HttpContext.Current.Request.QueryString["$filter"];
            if (Fillter != null)
                Fillter = Fillter.Replace("startswith(tolower(DataValue),'", "").Replace("') eq true", "").Replace("') ge true", "");
            else
                Fillter = "";

            List<DataSearch> list = new List<DataSearch>();

            list = (from j in db.COLOURs
                    where j.Active == 1
                           && (j.NAME.StartsWith(Fillter) || Fillter == "")
                    select new DataSearch { DataID = j.id, DataValue = j.NAME }).Distinct().Take(Fillter != null ? 1000 : 100).OrderBy(x => x.DataValue).ToList();

            ColourSearch objColour = new ColourSearch();
            objColour.data = list;
            objColour.totalRecordsInServer = list.Count();

            return Ok(objColour);
        }

        [HttpGet]
        public IHttpActionResult GetColoursAutoComplete(string Prefix)
        {

            var colour = (from j in db.COLOURs
                          where (j.NAME.Contains(Prefix) || Prefix == null)
                          select new { DataID = j.id, DataValue = j.NAME }).Distinct().Take(Prefix != null ? 1000 : 100).ToList();

            return Ok(colour);
        }

        // GET api/Default1
        [HttpGet]
        public IHttpActionResult GetColoursAutoComplete(string search, string colourids)
        {
            // Parse and validate IDs
            var idsToSearch = new List<int>();

            // Handle null or empty `styleids`
            if (!string.IsNullOrWhiteSpace(colourids))
            {
                idsToSearch = colourids
                    .Split(',')
                    .Where(id => int.TryParse(id, out _)) // Only keep valid integers
                    .Select(int.Parse)
                    .ToList();
            }


            // Step 1: Initial query with search and first 200 results
            var initialQuery = db.COLOURs
                .Where(s => (search == null || s.NAME.Contains(search)))
                .Take(100)
                .ToList();

            // Step 2: Get IDs already in initialQuery
            var initialIds = initialQuery.Select(s => s.id).ToList();

            // Step 3: Filter remaining IDs
            var remainingIds = idsToSearch.Except(initialIds).ToList();

            // Step 4: Fetch remaining records matching remainingIds
            var additionalQuery = db.COLOURs
                .Where(s => remainingIds.Contains(s.id))  // Ensure we stay within the maxResults limit
                .ToList();

            // Step 5: Combine results
            var combinedResults = initialQuery.Concat(additionalQuery).ToList();

            var colour = (from j in combinedResults
                          select new { DataID = j.id, DataValue = j.NAME }).Distinct().ToList();

            return Ok(colour);
        }


        [ResponseType(typeof(COLOUR))]
        public IHttpActionResult GetColour(int active, string ColourName, int id)
        {
            if (ColourName == null)
            {
                ColourName = "";
            }
            var colour = (from j in db.COLOURs
                          where ((((j.Active == 1 && id == 0) || (j.id == id && id != 0)) && ColourName == "")
                                || j.NAME == ColourName)
                          select new { DataID = j.id, DataValue = j.NAME }).Distinct().ToList();

            if (id != 0)
            {
                string str = "update COLOUR Set Active =1 where id = " + id;
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
            }
            if (ColourName != "" && ColourName != null)
            {
                string str = "update COLOUR Set Active =1 where NAME  = '" + ColourName + "'";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
            }

            if (id == 0 && ColourName == "")
            {
                List<Colour> Collectcolour = new List<Colour>();

                Colour _colour = new Colour();
                _colour.DataID = 0;
                _colour.DataValue = " ";
                Collectcolour.Add(_colour);

                colour = colour.Union(from p1 in Collectcolour
                                      select new { p1.DataID, p1.DataValue }).OrderBy(p1 => p1.DataValue).ToList();
            }

            colour = colour.OrderBy(p1 => p1.DataValue).ToList();

            if (colour == null)
            {
                return NotFound();
            }
            return Ok(colour);

        }

        //[HttpGet]
        //public IList<Colour> BindColour()
        //{
        //    List<Colour> details = new List<Colour>();
        //    DataTable dt = new DataTable();

        //    string str = string.Empty;
        //    str = "Select id,NAME  from COLOUR ";

        //    dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        //    foreach (DataRow dtrow in dt.Rows)
        //    {
        //        Colour CommonDet = new Colour();
        //        CommonDet.ID = int.Parse(dtrow["ID"].ToString());
        //        CommonDet.ColourNAME = dtrow["NAME"].ToString();
        //        details.Add(CommonDet);
        //    }
        //    return details.ToArray();
        //}

        [HttpGet]
        public IList<Colour> BindColourSearch(String Search)
        {

            List<Colour> details = new List<Colour>();
            DataTable dt = new DataTable();

            string str = string.Empty;
            str = "Select top 20 id,NAME  from COLOUR where Name Like '%" + Search + "' ";

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            foreach (DataRow dtrow in dt.Rows)
            {
                Colour CommonDet = new Colour();
                CommonDet.ID = int.Parse(dtrow["ID"].ToString());
                CommonDet.ColourNAME = dtrow["NAME"].ToString();
                details.Add(CommonDet);
            }
            return details.ToArray();
        }

        //[HttpPost]
        //public HttpResponseMessage GetGSTDATA()
        //{
        //    //USER_RIGHT user_right = db.USER_RIGHT.Find(id);


        //    DataTable dt = new DataTable();

        //    string str = " VFM_2017_18..Sp_GSTCompair '',1,'35','6' ";
        //    dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        //    //List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        //    //Dictionary<string, object> row;
        //    //foreach (DataRow dr in dt.Rows)
        //    //{
        //    //    row = new Dictionary<string, object>();
        //    //    foreach (DataColumn col in dt.Columns)
        //    //    {
        //    //        row.Add(col.ColumnName, dr[col]);
        //    //    }
        //    //    rows.Add(row);
        //    //}

        //    //return Ok(rows.ToList());  
        //    string ReportType = "6";
        //    StringBuilder Rept = new StringBuilder();
        //    Rept.Append(@"<style> .textmode { mso-number-format:\@; } </style>");
        //    Rept.Append("<table width='100%' id='tblReport' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 12px Arial, Helvetica, sans-serif; '> ");
        //    //Rept.Append("<tr>");
        //    //Rept.Append("<td class='GridHeader_Vista' style='border:1px solid black;font: normal 15px;font-weight: bold;text-align:center'  colspan=9> B2B </td>");
        //    //Rept.Append("</tr>");
        //    Rept.Append("<thead>");

        //    Rept.Append("<tr> ");
        //    Rept.Append("<th style='border:1px solid black;font-weight: bold;text-align:Center;' colspan=12 > Books Data  </th> ");
        //    Rept.Append("<th style='border:1px solid black;font-weight: bold;text-align:Center;'  colspan=8 > JSON Files Data </th> ");
        //    if (ReportType == "1")
        //        Rept.Append("<th style='border:1px solid black;font-weight: bold;text-align:right' Rowspan=2 > Diff </th> ");

        //    Rept.Append("</tr> ");

        //    Rept.Append("<tr> ");
        //    Rept.Append("<th style='border:1px solid black;font-weight: bold;text-align:left;' > Sr No#  </th> ");
        //    Rept.Append("<th style='border:1px solid black;font-weight: bold;text-align:left;' > TC  </th> ");
        //    Rept.Append("<th style='border:1px solid black;font-weight: bold;text-align:left;' > Voucher# </th> ");
        //    Rept.Append("<th style='border:1px solid black;font-weight: bold;text-align:left;width:100px' > Voucher Dt </th> ");
        //    Rept.Append("<th style='border:1px solid black;font-weight: bold;text-align:left;' > Invoice# </th> ");
        //    Rept.Append("<th style='border:1px solid black;font-weight: bold;text-align:left;width:100px' > Invoice Date </th> ");
        //    Rept.Append("<th style='border:1px solid black;font-weight: bold;text-align:right' > GST Per  </th> ");
        //    Rept.Append("<th style='border:1px solid black;font-weight: bold;text-align:right' > Taxable Value </th> ");
        //    Rept.Append("<th style='border:1px solid black;font-weight: bold;text-align:right' > CGST Amt  </th> ");
        //    Rept.Append("<th style='border:1px solid black;font-weight: bold;text-align:right' > SGST Amt </th> ");
        //    Rept.Append("<th style='border:1px solid black;font-weight: bold;text-align:right' > IGST Amt </th> ");
        //    Rept.Append("<th style='border:1px solid black;font-weight: bold;text-align:right' > Total Amt </th> ");

        //    Rept.Append("<th style='border:1px solid black;font-weight: bold;text-align:left;' > Invoice# </th> ");
        //    Rept.Append("<th style='border:1px solid black;font-weight: bold;text-align:left;width:100px' > Invoice Date </th> ");
        //    Rept.Append("<th style='border:1px solid black;font-weight: bold;text-align:right' > GST Per  </th> ");
        //    Rept.Append("<th style='border:1px solid black;font-weight: bold;text-align:right' > Taxable Value </th> ");
        //    Rept.Append("<th style='border:1px solid black;font-weight: bold;text-align:right' > CGST Amt  </th> ");
        //    Rept.Append("<th style='border:1px solid black;font-weight: bold;text-align:right' > SGST Amt </th> ");
        //    Rept.Append("<th style='border:1px solid black;font-weight: bold;text-align:right' > IGST Amt </th> ");
        //    Rept.Append("<th style='border:1px solid black;font-weight: bold;text-align:right' > Total Amt </th> ");

        //    Rept.Append("</tr> ");
        //    Rept.Append("</thead>");
        //    Rept.Append("<tbody>");
        //    string PTY = "", Gstin = "";
        //    int cnt = 0;
        //    foreach (DataRow dr in dt.Rows)
        //    {
        //        if (PTY != dr["V_Name"].ToString() || Gstin != dr["V_GST_NO"].ToString())
        //        {
        //            int colspan = 19;
        //            if (ReportType == "1")
        //                colspan = 20;
        //            Rept.Append("<tr> ");
        //            Rept.Append("<td style='text-align:left;' > </td> ");
        //            Rept.Append("<td style='text-align:left;' Colspan=" + colspan + " > <b>" + dr["V_Name"].ToString() + " -  " + dr["V_GST_NO"].ToString() + " </b> </td> ");
        //            Rept.Append("<td style='text-align:left;display:none;' > </td> ");
        //            Rept.Append("<td style='text-align:left;display:none;' > </td> ");
        //            Rept.Append("<td style='text-align:left;display:none;' > </td> ");
        //            Rept.Append("<td style='text-align:left;display:none;' > </td> ");
        //            Rept.Append("<td style='text-align:left;display:none;' > </td> ");
        //            Rept.Append("<td style='text-align:left;display:none;' > </td> ");
        //            Rept.Append("<td style='text-align:left;display:none;' > </td> ");
        //            Rept.Append("<td style='text-align:left;display:none;' > </td> ");
        //            Rept.Append("<td style='text-align:left;display:none;' > </td> ");
        //            Rept.Append("<td style='text-align:left;display:none;' > </td> ");
        //            Rept.Append("<td style='text-align:left;display:none;' > </td> ");
        //            Rept.Append("<td style='text-align:left;display:none;' > </td> ");
        //            Rept.Append("<td style='text-align:left;display:none;' > </td> ");
        //            Rept.Append("<td style='text-align:left;display:none;' > </td> ");
        //            Rept.Append("<td style='text-align:left;display:none;' > </td> ");
        //            Rept.Append("<td style='text-align:left;display:none;' > </td> ");
        //            Rept.Append("<td style='text-align:left;display:none;' > </td> ");
        //            Rept.Append("<td style='text-align:left;display:none;' > </td> ");
        //            if (ReportType == "1")
        //                Rept.Append("<td style='text-align:left;display:none;' > </td> ");
        //            Rept.Append("</tr> ");
        //            PTY = dr["V_Name"].ToString();
        //            Gstin = dr["V_GST_NO"].ToString();
        //            cnt = 0;
        //        }

        //        Rept.Append("<tr> ");
        //        Rept.Append("<td style='text-align:left;' > " + ++cnt + " </td> ");
        //        Rept.Append("<td style='text-align:left;' > " + dr["TC"].ToString() + " </td> ");
        //        Rept.Append("<td style='text-align:left;' > " + dr["Voucher_no"].ToString() + " </td> ");
        //        Rept.Append("<td style='text-align:left;' > " + dr["Voucher_Dt"].ToString() + " </td> ");
        //        Rept.Append("<td style='text-align:left;' class='textmode'  > " + dr["Invoice_No"].ToString() + " </td> ");

        //        if (ReportType == "2")
        //            Rept.Append("<td style='text-align:left;background-color: yellow;' > " + dr["Invoice_Dt"].ToString() + " </td> ");
        //        else
        //            Rept.Append("<td style='text-align:left;' > " + dr["Invoice_Dt"].ToString() + " </td> ");

        //        Rept.Append("<td style='text-align:right' > " + dr["BGST_Per"].ToString() + " </td> ");

        //        Rept.Append("<td style='text-align:right' > " + RoudUp(dr["Taxable_Value_Basic_Amount"].ToString(), 1) + " </td> ");
        //        Rept.Append("<td style='text-align:right' > " + RoudUp(dr["BCGST_Amt"].ToString(), 1) + " </td> ");
        //        Rept.Append("<td style='text-align:right' > " + RoudUp(dr["BSGST_Amt"].ToString(), 1) + " </td> ");
        //        Rept.Append("<td style='text-align:right' > " + RoudUp(dr["BIGST_Amt"].ToString(), 1) + " </td> ");
        //        if (ReportType == "1")
        //            Rept.Append("<td style='text-align:right;background-color: yellow;' > " + RoudUp(dr["TotalAmount"].ToString(), 1) + " </td> ");
        //        else
        //            Rept.Append("<td style='text-align:right;' > " + RoudUp(dr["TotalAmount"].ToString(), 1) + " </td> ");

        //        Rept.Append("<td style='text-align:left;' > " + dr["inv_no"].ToString() + " </td> ");
        //        if (ReportType == "2")
        //            Rept.Append("<td style='text-align:left;background-color: yellow;' > " + dr["inv_dt"].ToString() + " </td> ");
        //        else
        //            Rept.Append("<td style='text-align:left;' > " + dr["inv_dt"].ToString() + " </td> ");
        //        Rept.Append("<td style='text-align:right' > " + RoudUp(dr["GST_Per"].ToString(), 0) + "  </td> ");
        //        Rept.Append("<td style='text-align:right' > " + RoudUp(dr["Total_taxable_Value"].ToString(), 1) + " </td> ");
        //        Rept.Append("<td style='text-align:right' > " + RoudUp(dr["CGST_Amt"].ToString(), 1) + " </td> ");
        //        Rept.Append("<td style='text-align:right' > " + RoudUp(dr["SGST_Amt"].ToString(), 1) + " </td> ");
        //        Rept.Append("<td style='text-align:right' > " + RoudUp(dr["IGST_Amt"].ToString(), 1) + " </td> ");
        //        if (ReportType == "1")
        //            Rept.Append("<td style='text-align:right;background-color: yellow;' > " + RoudUp(dr["Total_Inv_Value"].ToString(), 1) + " </td> ");
        //        else
        //            Rept.Append("<td style='text-align:right;' > " + RoudUp(dr["Total_Inv_Value"].ToString(), 1) + " </td> ");
        //        if (ReportType == "1")
        //            Rept.Append("<td style='text-align:right;' > " + RoudUp(dr["Diff"].ToString(), 1) + " </td> ");

        //        Rept.Append("</tr> ");
        //    }
        //    Rept.Append("</tbody>");
        //    Rept.Append("</table> ");

        //    //  return Rept.ToString();

        //    HttpContext.Response.AddHeader("content-disposition", "attachment; filename=Information" + DateTime.Now.Year.ToString() + ".xls");

        //    this.Response.ContentType = "application/vnd.ms-excel";

        //    byte[] temp = System.Text.Encoding.UTF8.GetBytes(str.ToString());

        //    return File(temp, "application/vnd.ms-excel");
        //}

        //public static string RoudUp(string Value, int dec)
        //{
        //    if (Value != "" && dec == 1)
        //    {
        //        if (Value == "0" || Value == "0.00" || Value == "0.0")
        //            Value = "";
        //        else
        //            Value = Convert.ToDouble(Value).ToString("####0.00");

        //    }
        //    if (Value == "0" && dec == 0)
        //        Value = "";
        //    return Value;
        //}
    }
}
