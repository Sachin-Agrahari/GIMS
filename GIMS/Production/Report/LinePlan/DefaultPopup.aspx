<%@ Page Language="C#" AutoEventWireup="true" Inherits="Production_PopUp_PopLinePlan" Codebehind="DefaultPopup.aspx.cs" %>


<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
 
<%@ Register src="LinePlan.ascx" tagname="LinePlan" tagprefix="uc1" %>
 
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
   
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
            </asp:ToolkitScriptManager>
            <asp:HiddenField ID="HProdData" runat="server" Value="0" />
            <table style="width: 91%;">
               
                <tr>
                    <td>
                        
                        <uc1:LinePlan ID="LinePlan1" runat="server" />
                        
                       </td>
                </tr>
            </table>


        </div>
    </form>
</body>
</html>
