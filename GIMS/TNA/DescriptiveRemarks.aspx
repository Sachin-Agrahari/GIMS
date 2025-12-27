<%@ Page Language="C#" AutoEventWireup="true" Inherits="TandAapproval_DescriptiveRemarks" Codebehind="DescriptiveRemarks.aspx.cs" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
     <telerik:RadScriptManager ID="RadScriptManager1" runat="server">
       </telerik:RadScriptManager>
    <table>
 <tr>
 <td style="font:bold 14px Arial; color:#999999; padding:4px 0px 8px 0px;">Add Descriptive Remarks</td></tr>
 <tr><td style="padding:4px 0px 8px 8px;">
      <telerik:RadTextBox ID="TXT_DescriptiveRemark" runat="server" TextMode="MultiLine"  Skin="Office2007" Height ="150px" Width ="350px" MaxLength="1000">
     </telerik:RadTextBox></td></tr>
     <tr><td align ="center">
         <asp:Button ID="BTN_Save" runat="server" Text="Save" onclick="BTN_Save_Click" /></td></tr>
 </table>
    </div>
    </form>
</body>
</html>
