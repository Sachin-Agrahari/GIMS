<%@ Page Language="C#" AutoEventWireup="true" Inherits="Production_New_View_Order_DefaultPopup_Misl" Codebehind="DefaultPopup_Misl.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/Production_New/View/Order/CommonUserControl.ascx" TagPrefix="uc1" TagName="CommonUserControl" %>


<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
       
    <div>
        <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></asp:ToolkitScriptManager>
        <center>
          <table><tr><td><asp:Label ID="lbl_Dept" Font-Bold="true" Font-Size="Medium" runat="server"></asp:Label></td></tr></table>
      </center>    
         <table>
             <tr>
                 <td>
                       <uc1:CommonUserControl runat="server" ID="CommonUserControl" />
                 </td>
             </tr>
         </table>
      
    </div>
    </form>
</body>
</html>
