<%@ Page Language="C#" AutoEventWireup="true" Inherits="Production_New_Entry_Received_CuttingEntry_SizeWise_DefaultPopup_WLine" Codebehind="DefaultPopup_WLine.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Src="~/Production_New/Entry/Received/ProductionEntry_SizeWise/ProductionEntry_WLineUc.ascx" TagName="Prod_WLine" TagPrefix="UC1" %>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="../../../../css/main.css" rel="stylesheet" />
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:ToolkitScriptManager ID="toolkit1" runat="server"></asp:ToolkitScriptManager>
            <UC1:Prod_WLine ID="prod_WLine_Uc" runat="server" />
        </div>
    </form>
</body>
</html>
