<%@ Page Language="C#" AutoEventWireup="true" Inherits="TandAapproval_ExpectedCloserDate" Codebehind="ExpectedCloserDate.aspx.cs" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script type="text/javascript">
        function CheckValidation() {
            
            
        }
    
    </script>
</head>
<body>
    <form id="form1" runat="server">
    <div>
     <telerik:RadScriptManager ID="RadScriptManager1" runat="server">
       </telerik:RadScriptManager>
    <table style="width: 311px">
 <tr>
 <td style="font:bold 14px Arial; color:#999999; padding:4px 0px 8px 0px;" colspan="3">Expected Closure Date:</td></tr>
 
 <tr style="font:12px Arial;height:30px;"><td style="width: 150px">
 <strong>Style No.</strong>
 </td>
 <td style="width: 11px">:</td>
 <td>
 <asp:Label ID="lblStyle" runat="server"></asp:Label>
 </td>
 </tr>
 
 <tr style="font:12px Arial;height:30px;"><td  style="width: 150px">
 <strong>Activity</strong>
 </td>
 <td style="width: 11px">
 :
 </td>
 <td>
 <asp:Label ID="lblActivity" runat="server"></asp:Label>
 </td>
 </tr>
 
 <tr><td colspan="3"><asp:Label ID="lblError" runat="server"></asp:Label></td></tr>
 
 <tr style="font:12px Arial;height:30px;"><td  style="width: 150px">
      <strong>Exp. Closure Date</strong>
            
           
           
      </td>
      <td style="width: 11px">:</td>
      <td>
      <telerik:RadDatePicker ID="DP_HDate" runat ="server" AutoPostBack="true" 
                                 Skin="Office2007" Width="150px" Height="13px" Font-Size="10px" 
                                 DatePopupButton-Visible="true"  >
            <DateInput ReadOnly ="true"    DateFormat="dd-MM-yyyy" ID ="DI_HDt" runat="server" DisplayDateFormat="dd-MMM-yyyy"  />
           </telerik:RadDatePicker>
      </td>
      </tr>
     <tr><td align ="center" colspan="3" style="height:30px;">
         <asp:Button ID="BTN_Save" runat="server" Text="Save" onclick="BTN_Save_Click" OnClientClick="return CheckValidation();" /></td></tr>
 </table>
    </div>
    
    </form>
</body>
</html>
