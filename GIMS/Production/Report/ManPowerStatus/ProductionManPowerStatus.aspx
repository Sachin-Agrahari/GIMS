<%@ Page Language="C#" AutoEventWireup="true" Inherits="Production_Popup_ProductionManPowerStatus" Codebehind="ProductionManPowerStatus.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register src="ProdutionManPowerStatus.ascx" tagname="ProdutionManPowerStatus" tagprefix="uc1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></asp:ToolkitScriptManager>
        <div>            
                      
            <uc1:ProdutionManPowerStatus ID="ProdutionManPowerStatus1" runat="server" />
                      
        </div>
    </form>
</body>
</html>
