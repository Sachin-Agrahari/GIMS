<%@ Page Language="C#" AutoEventWireup="true" Inherits="Production_ProductionEntry_SizeWise_Default" Codebehind="DefaultPopup.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register src="ProductionEntry_SizeWiseUC.ascx" tagname="ProductionEntry_SizeWiseUC" tagprefix="uc1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></asp:ToolkitScriptManager>
        <uc1:ProductionEntry_SizeWiseUC ID="ProductionEntry_SizeWiseUC1" runat="server" />
    
    </div>
    </form>
</body>
</html>
