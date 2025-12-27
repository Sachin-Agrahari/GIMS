<%@ Page Language="C#" AutoEventWireup="true" Inherits="ExportOrder_UpDation_FabricCPLAvgUpdation_Default" Codebehind="Default.aspx.cs" %>

<%@ Register src="FabrciAvgCplWUpdation.ascx" tagname="FabrciAvgCplWUpdation" tagprefix="uc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
            <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></asp:ToolkitScriptManager> 
        <uc1:FabrciAvgCplWUpdation ID="FabrciAvgCplWUpdation1" runat="server" />
    
    </div>
    </form>
</body>
</html>
