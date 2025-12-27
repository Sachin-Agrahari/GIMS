using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.DirectoryServices;
using System.IO;
using System.Data;
using System.Text;
using System.Net;

public partial class MerchantFolder_Default : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //NetworkCredential theNetworkCredential = new NetworkCredential(@"domain\dagarwal", "user@236");
        //CredentialCache theNetCache = new CredentialCache();
        //theNetCache.Add(new Uri(@"\\192.168.41.141"), "Basic", theNetworkCredential);
        //string[] theFolders = Directory.GetDirectories(@"\\192.168.41.141\Designing");

        string[] folders = Directory.GetFiles(Server.MapPath("DE/"), "*", SearchOption.AllDirectories);



        DataTable dt = new DataTable();
        dt.Columns.Add("Unit");
        dt.Columns.Add("Person");
        dt.Columns.Add("Buyer");
        dt.Columns.Add("Path");

        string result = string.Empty;

     

        int Cnt = 0;
 
       // int Lst = 0;
        for (int counter = 0; counter < folders.Length; counter++)
        {
            result = folders[counter];

            //if (!result.ToUpper().Contains(".DB") && !result.ToUpper().Contains(".XLS")&& !result.ToUpper().Contains(".pptx")&& !result.Contains(".tud"))
            //if (result.ToUpper().Contains(".JPG") || result.ToUpper().Contains(".PNG"))
            if (!result.ToUpper().Contains(".DB") && !result.ToUpper().Contains(".tud"))
            {
                DataRow _row = dt.NewRow();
                string UnitName = result.Replace(@"\\192.168.41.141\Designing\", "");
                int Len = UnitName.IndexOf("\\");
                if (Len != 0 && Len != -1)
                {
                    UnitName = UnitName.Substring(0, Len);
                    _row["Unit"] = UnitName;
                }

                string Person = result.Replace(@"\\192.168.41.141\Designing\" + UnitName + @"\", "");
                Len = Person.IndexOf("\\");
                if (Len != 0 && Len != -1)
                {
                    Person = Person.Substring(0, Len);
                    _row["Person"] = Person;
                }
                else
                {
                    _row["Person"] = "";
                }




                string Buyer = result.Replace(@"\\192.168.41.141\Designing\" + UnitName + @"\" + Person + @"\", "");
                Len = Buyer.IndexOf("\\");
                if (Len != 0 && Len != -1)
                {
                    Buyer = Buyer.Substring(0, Len);
                    _row["Buyer"] = Buyer;   

                   // Lst = 1;
                }
                else
                {
                    //Str.Append("<ul><li><a href='./'>" + result + "</a></li></ul>");
                    //  if (result.ToUpper().Contains(".JPG") || result.ToUpper().Contains(".PNG"))
                   // Str.Append(" <ul> <a herf='" + result.Replace(@"\\192.168.41.141\Designing", "DE") + "'> <img style='width:200px;height:210px'  class='custom-file-upload'  src='" + result.Replace(@"\\192.168.41.141\Designing", "DE") + "' /></a> </ul>");
                    //   else
                    //     Str.Append(" <a herf='" + result.Replace(@"\\192.168.41.141\Designing", "DE") + "'> <img style='width:200px;height:210px'  class='custom-file-upload'  src='Images/searchicon.png' /></a>");

                    _row["Buyer"] = "";
                   // Lst = 2;
                }

                _row["Path"] = result;

                dt.Rows.Add(_row);
                Cnt++;
            }
        }

        //if (Lst == 1)
        //    Str.Append("</ul> </li> </ul>  </li> </ul>  </li> </ul> </div> ");

        //if (Lst == 2)
        //    Str.Append(" </li> </ul>  </li> </ul> </div> ");



        StringBuilder Str1 = new StringBuilder();

        Str1.Append("<div class='css-treeview'> <ul>");

        DataView view = new DataView(dt);
        DataTable distinctValues = view.ToTable(true, "Unit");
        int UnitCouter = 0;
        int UnitUser = 0;
        int UnitBuyer = 0;

        foreach (DataRow dstUnit in distinctValues.Rows)
        {
            Str1.Append("<li><input type='checkbox' onClick='Hit(this)' id='item-" + UnitCouter + "' /><label id='Litem-" + UnitCouter + "' for='item-" + UnitCouter + "'>" + dstUnit[0] + "</label><ul>");

            if (dstUnit[0].ToString().Trim() == "")
            {                
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    if (dt.Rows[i]["Unit"].ToString().Trim() == "" )
                        Str1.Append(" <img style='width:200px;height:210px'  class='custom-file-upload' onClick='Zoomer(this)'  src='" + dt.Rows[i]["Path"].ToString().Replace(@"\\192.168.41.141\Designing", "DE") + "' />");
                }
            }
            else
            {
                view.RowFilter = "Unit='" + dstUnit[0] + "'";
                DataTable distinctPerson = view.ToTable(true, "Person");
                foreach (DataRow dstPerson in distinctPerson.Rows)
                {

                    if (dstPerson[0].ToString().Trim() == "")
                    {
                        DataTable dtPerson = view.ToTable();
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            if (dt.Rows[i]["Person"].ToString().Trim() == "" && dt.Rows[i]["Unit"].ToString().Trim() == dstUnit[0].ToString().Trim())
                                Str1.Append(" <img style='width:200px;height:210px'  class='custom-file-upload' onClick='Zoomer(this)'  src='" + dt.Rows[i]["Path"].ToString().Replace(@"\\192.168.41.141\Designing", "DE") + "' />");
                        }
                    }
                    else
                    {

                        Str1.Append(" <li><input type='checkbox' id='item-" + UnitCouter + "-" + UnitUser + "' /><label for='item-" + UnitCouter + "-" + UnitUser + "'>" + dstPerson[0] + "</label> <ul>");

                        view.RowFilter = "Person='" + dstPerson[0].ToString().Trim() + "'";

                        DataTable distinctBuyer = view.ToTable(true, "Buyer");
                        foreach (DataRow dstBuyer in distinctBuyer.Rows)
                        {

                            if (dstBuyer[0].ToString().Trim() == "")
                            {
                                DataTable dtBuyer = view.ToTable();
                                for (int i = 0; i < dt.Rows.Count; i++)
                                {
                                    if (dt.Rows[i]["Buyer"].ToString().Trim() == "" && dt.Rows[i]["Person"].ToString().Trim() == dstPerson[0].ToString().Trim() && dt.Rows[i]["Unit"].ToString().Trim() == dstUnit[0].ToString().Trim())
                                        Str1.Append("<img style='width:200px;height:210px'  class='custom-file-upload' onClick='Zoomer(this)'  src='" + dt.Rows[i]["Path"].ToString().Replace(@"\\192.168.41.141\Designing", "DE") + "' /> ");
                                }
                            }
                            else
                            {
                                Str1.Append(" <li><input type='checkbox' id='item-" + UnitCouter + "-" + UnitUser + "-" + UnitBuyer + "' /><label for='item-" + UnitCouter + "-" + UnitUser + "-" + UnitBuyer + "'>" + dstBuyer[0] + "</label><ul>");
                                for (int i = 0; i < dt.Rows.Count; i++)
                                {
                                    if (dt.Rows[i]["Buyer"].ToString().Trim() == dstBuyer[0].ToString().Trim() && dt.Rows[i]["Person"].ToString().Trim() == dstPerson[0].ToString().Trim() && dt.Rows[i]["Unit"].ToString().Trim() == dstUnit[0].ToString().Trim())
                                        Str1.Append("  <img style='width:200px;height:210px'  class='custom-file-upload' onClick='Zoomer(this)' src='" + dt.Rows[i]["Path"].ToString().Replace(@"\\192.168.41.141\Designing", "DE") + "' />  ");
                                }
                                Str1.Append("</ul> </li> ");
                                UnitBuyer++;
                            }
                        }

                        Str1.Append("</ul> </li> ");
                        UnitUser++;
                    }


                }
            }


            Str1.Append("</ul></li>");
            UnitCouter++;
        }

        Str1.Append("</ul> </div> ");
        ltr.Text = Str1.ToString();

        //DataView dv = new DataView(dt);

        //    RadMenu2.Items.Clear();//Clear Menu Items
        //    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)// Set Parent Manu
        //    {
        //        dv.RowFilter = "Parent_Node='" + ds.Tables[0].Rows[i]["Parent"].ToString() + "'";//Filter Parent Menu Permission
        //        if (dv.Count > 0)
        //        {
        //            RadMenuItem Parent_RMI = new RadMenuItem(ds.Tables[0].Rows[i]["Parent"].ToString());
        //            RadMenu2.Items.Add(Parent_RMI);
        //        }
        //    }

        //gvDetails.DataSource = dt;
        //gvDetails.DataBind();



    }

    //public byte[] ActiveDirectoryGetPicture(string Name)
    //   {
    //       byte[] ReturnData = null;
    //       string DomainPath = @"LDAP:localhost,DC=intranet";
    //       try
    //       {
    //           try
    //           {
    //               using (DirectoryEntry searchRoot = new DirectoryEntry(DomainPath))
    //               {
    //                   using (DirectorySearcher search = new DirectorySearcher(searchRoot))
    //                   {
    //                       search.Filter = "(memberOf=CN=People,CN=Users,DC=mhceck,DC=intranet)";
    //                       search.PropertiesToLoad.Add("cn");
    //                       search.PropertiesToLoad.Add("thumbnailPhoto");
    //                       search.SearchScope = SearchScope.Subtree;
    //                       SearchResult result;
    //                       SearchResultCollection resultCol = search.FindAll();
    //                       if (resultCol != null)
    //                       {
    //                           for (int counter = 0; counter < resultCol.Count; counter++)
    //                           {
    //                               result = resultCol[counter];
    //                               if (Name == result.Properties["cn"][0].ToString())
    //                               {
    //                                   //Trouble Area
    //                                   ReturnData = (byte [])result.Properties["thumbnailPhoto"][0];
    //                                   return ReturnData;
    //                               }
    //                           }

    //                       }
    //                   }
    //               }
    //           }
    //           catch (Exception ex) {  }
    //           return ReturnData;
    //       }
    //       catch (Exception ex) { return null; }
    //       finally { DomainPath = string.Empty; }
    //    }
}