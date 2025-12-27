using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using EntityClass;
using DataAccess;
using Telerik.Web;
using System.Data;
using Microsoft.ApplicationBlocks.Data;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Web.UI.HtmlControls;
using System.Data.SqlClient;
using Telerik.Web.UI;
using System.Drawing;
using Telerik.Web.UI.GridExcelBuilder;
using System.Reflection;


public partial class LinkClickTesting : System.Web.UI.Page
{
    static List<Budgeting> le = new List<Budgeting>();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {

            Production1.LodProduction(Request.QueryString["Key"].ToString());
            //string str;
            //str = "dbo.usp_GetBOMAccFab '" + Request.QueryString["Key"] + "','" + Request.QueryString["Key1"] + "'";
            //DataTable DTShip = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
            //CommandType.Text, str).Tables[0];
            //FilterCall();

           
            //GrdLinkTest.DataSource = DTShip;

            //GrdLinkTest.DataBind();
        }
        //for (int i = 0; i < GrdLinkTest.Rows[0].Cells.Count; i++)
        //{
        //    // GrdLinkTest.Columns[0].ItemStyle.HorizontalAlign = HorizontalAlign.Right;
        //    if (GrdLinkTest.Rows[0].Cells[i].  = "Decimal")
        //    {
        //        GrdLinkTest.Rows[0].Cells[2].HorizontalAlign = HorizontalAlign.Right;
        //    }
        //}


    }
  

    void FilterCall()
    {
     
        DataTable dt = new DataTable();
        //var Bud = TimeNAction.GetBudgetedactual(Request.QueryString["Key"], Request.QueryString["Key1"]).Select(r => new { r.Key_number, r.FabAcc, r.Consumption, r.Rate_FOC, r.Rate, r.DaysType, r.FabricDays, r.Cost, r.PCD }).ToList();       
        //GrdLinkTest.DataSource = Bud;
        //GrdLinkTest.DataBind();
        //dt = ToDataTable(Bud);



          //foreach (GridViewRow Row in GrdLinkTest.Rows)
        //{
        //    string type;
        //    type=typeof( Row.Cells[0]);
        //}
        //for(int i  =0 ;i < dt.Columns.Count;i++)
        //{
        //    if (dt.Columns[i].GetType() is int)
        //    {

        //    }
        //}
      

        //loadDynamicGrid();
   //  DesignHtmlTable();
    }

  

   // public DataTable ToDataTable<T>(List<T> items)
  //  {
        //DataTable dataTable = new DataTable(typeof(T).Name);
        
        ////Get all the properties
        //PropertyInfo[] Props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
        //foreach (PropertyInfo prop in Props)
        //{
           
            
        //       // for (int i = 0; i < GrdLinkTest.Columns.Count; i++)
        //        foreach (GridViewRow Row in GrdLinkTest.Rows)
        //        {
        //            int i = 0;
        //            for (; i < Row.Cells.Count; i++)
        //            {
        //                if (prop.PropertyType.Name == "Decimal" )
        //                //GrdLinkTest.Columns[0].ItemStyle.HorizontalAlign = HorizontalAlign.Right;
        //                Row.Cells[i].HorizontalAlign = HorizontalAlign.Right;
        //            }
        //            i = i + 1;
        //        }

        //    //Setting column names as Property names
        //    dataTable.Columns.Add(prop.Name);
           
        //}
        //foreach (T item in items)
        //{
        //    var values = new object[Props.Length];
        //    for (int j = 0; j < Props.Length; j++)
        //    {
        //        //inserting property values to datatable rows
        //        values[j] = Props[j].GetValue(item, null);
        //    }
        //    dataTable.Rows.Add(values);
        //}
        ////put a breakpoint here and check datatable
        //return dataTable;
  //  }
 
    
    protected void GrdLinkTest_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    // private void loadDynamicGrid()
    //{
    //    #region Code for preparing the DataTable

    //      DataTable dt = new DataTable();
    //      DataColumn dcol = new DataColumn("Key_number", typeof(System.Int32));
    //      DataColumn dcol1 = new DataColumn("FabAcc", typeof(System.Int32));
    //      DataColumn dcol2 = new DataColumn("Consumption", typeof(System.Int32));
    //      dcol.AutoIncrement = true;
        
         
         
    //     dt.Columns.Add(dcol);
    //      dt.Columns.Add(dcol1);
    //      dt.Columns.Add(dcol2);
    //      for (int nIndex = 0; nIndex < 10; nIndex++)
    //      {
    //          DataRow drow = dt.NewRow();
    //          dt.Rows.Add(drow);
    //      }
    //    #endregion

      
    //    foreach (DataColumn col in dt.Columns)
    //    {
          
    //       BoundField bfield = new BoundField();
    //       bfield.DataField = col.ColumnName;
    //       bfield.HeaderText = col.ColumnName;
    //       GrdLinkTest.Columns.Add(bfield);
    //    }
    //     GrdLinkTest.DataSource = dt;
    //           GrdLinkTest.DataBind();
    //}


//     void DesignHtmlTable()
//     {
//         HtmlTable myTable = new HtmlTable();
//         HtmlTableRow row;
//         HtmlTableCell cell;

//         int desiredNumberOfColumns = 1; //How many Columns I want
//         int desiredNumberOfRows = 5; //How many Rows I want
//         int customColumn = desiredNumberOfColumns ;   
//         List<string> rivers = new List<string>(new string[]
//{
//    "nile",
//    "amazon",     // River 2
//    "yangtze",    // River 3
//    "mississippi",
//    "yellow"
//});


//       int customRow = desiredNumberOfColumns % rivers.Count;
     
//        for (int i = 0; i < (rivers.Count/desiredNumberOfRows); i++) 
//         {
//             row = new HtmlTableRow();
//           for (int j = 0; j <(customRow / rivers.Count); ++j)
//            {
//                 row.Cells.Add(new HtmlTableCell(rivers[i]));
//             }
//             myTable.Rows.Add(row);
//         }
//     }

     


}



  
  

