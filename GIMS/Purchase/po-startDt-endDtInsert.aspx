<%@ Page Language="C#" AutoEventWireup="true" Inherits="Purchase_po_startDt_endDtInsert" Codebehind="po-startDt-endDtInsert.aspx.cs" %>
<%@ Register assembly="Telerik.Web.UI" namespace="Telerik.Web.UI" tagprefix="telerik" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
<title>Richa Group</title>
<link href="css/main.css" rel="stylesheet" type="text/css" />

<telerik:RadCodeBlock ID="RadCodeBlock1" runat="server">
          <script type="text/javascript">
              function CloseAndRebind(args) {
                  //alert(GetRadWindow());
                  GetRadWindow().BrowserWindow.refreshGrid(args);
                  GetRadWindow().close();
              }
              function CloseAndRebindFab(args) {
                  //alert(GetRadWindow());
                  GetRadWindow().BrowserWindow.refreshGridFab(args);
                  GetRadWindow().close();
              }

              function GetRadWindow() {
                  var oWindow = null;
                  if (window.radWindow) oWindow = window.radWindow; //Will work in Moz in all cases, including clasic dialog
                  else if (window.frameElement.radWindow) oWindow = window.frameElement.radWindow; //IE (and Moz as well)

                  return oWindow;
              }

              function CancelEdit() {
                  GetRadWindow().close();
              }
              function Popup(sender, args) {
                  sender.Owner.showPopup();
              }
             
              

                                               
 </script>
          </telerik:RadCodeBlock>
           
     <style type="text/css">
    .loading
    {
        background-color: #eeeefd;
        height: 100%;
        width: 100%;
        text-align: center;
    }
    .loading img
    {
        margin-top: 120px;
        
    }
   
.col1
{
    float: left;
    width: 140px;
    margin: 4px 0px 4px 0px;
    padding: 4px 5px 4px 0px;
    height:14px;

}

.col2
{
    float: left;
    width: 280px;
    margin: 4px 0px 4px 0px;
    padding: 4px 0px 4px 0px;
    height:14px;
}
.rcbHeader ul,
.rcbFooter ul,.rcbItem ul, .rcbHovered ul, .rcbDisabled ul
{
    width: 100%;
    display: inline-block;
    margin: 0;
    padding: 0;
    list-style-type: none;
}
 .multipleRowsColumns .rcbItem, .multipleRowsColumns .rcbHovered
        {
            float: left;
            margin: 0 1px;
            min-height: 13px;
            overflow: hidden;
            padding: 2px 19px 2px 6px;
            width: 125px;
        }
   
     
                  
     
         </style>    
</head>
<body>
    <form id="form1" runat="server">
    <div>
    <table border="0" cellspacing="0" cellpadding="0" align="center" 
            style="width: 431px">
     <tr><td>
         <telerik:RadScriptManager ID="RadScriptManager1" runat="server">
         </telerik:RadScriptManager>
     </td></tr>
<tr><td colspan ="3" align ="center">
<h3>Fill Start Date and End Date</h3>

</td>
</tr>
<tr><td width="30%" class ="grey-text"> Start Date: <telerik:RadDatePicker ID="DP_StartDate"  runat ="server" Skin="Office2007" Width="70px" Height="13px" Font-Size="10px" DatePopupButton-Visible="false">
           <DateInput ReadOnly ="true" DateFormat="dd-MM-yyyy" ClientEvents-OnFocus="Popup" ID ="DI_StartDt" runat="server" DisplayDateFormat="dd-MM-yyyy"  />
          </telerik:RadDatePicker>
           </td>
           <td class ="grey-text"  width="30%">          
           End Date: <telerik:RadDatePicker ID="DP_EndDate"  runat ="server" Skin="Office2007" Width="70px" Height="13px" Font-Size="10px" DatePopupButton-Visible="false">
           <DateInput ReadOnly ="true" DateFormat="dd-MM-yyyy" ClientEvents-OnFocus="Popup" ID ="DI_EndDt" runat="server" DisplayDateFormat="dd-MM-yyyy"  />
           </telerik:RadDatePicker></td>
           <td><asp:Button ID="Revise" runat ="server" Text ="Revise" onclick="Revise_Click" />
           <asp:HiddenField ID="hdn_po_no" runat ="server" />
            <asp:HiddenField ID="hdn_item" runat ="server" />
             <asp:HiddenField ID="hdn_styleNo" runat ="server" />
              <asp:HiddenField ID="hdn_Deldate" runat ="server" />
               <asp:HiddenField ID="hdn_Buyer" runat ="server" />
                             
           </td>
           </tr>
            
</table>
    </div>
    </form>
</body>
</html>
