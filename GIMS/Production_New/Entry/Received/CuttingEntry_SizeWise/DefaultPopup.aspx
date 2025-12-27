<%@ Page Language="C#" AutoEventWireup="true" Inherits="Production_New_Entry_ProductionEntry_SizeWise_DefaultPopup" CodeFile="DefaultPopup.aspx.cs" %>

<%@ Register Src="~/Production_New/Entry/Received/CuttingEntry_SizeWise/ProductionEntry_SizeWiseUC.ascx" TagPrefix="uc2" TagName="ProductionEntry_SizeWiseUC" %>
<%@ Register Src="~/Production_New/Entry/Received/CuttingEntry_SizeWise/ProductionRec_SizeWise.ascx" TagPrefix="uc3" TagName="ProdReturn_uc" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="../../../../css/main.css" rel="stylesheet" />
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    <asp:ToolkitScriptManager ID="toolkit1" runat="server" ></asp:ToolkitScriptManager>
        <uc2:ProductionEntry_SizeWiseUC runat="server" ID="ProductionEntry_SizeWiseUC" />
        <uc3:ProdReturn_uc ID="ProdReturn" runat="server" Visible="false" />
    </div>
    </form>
</body>
</html>
