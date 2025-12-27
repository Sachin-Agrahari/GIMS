<%@ Page Language="C#" AutoEventWireup="true" Inherits="Production_New_View_Received_Style_View_Style_Main" Codebehind="Style_Main.aspx.cs" %>

<%@ Register Src="~/Production_New/View/Received/Style_View/Style_ViewUc.ascx" TagPrefix="uc1" TagName="Style_ViewUc" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>



<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ToolkitScriptManager ID="toolkit1" runat="server"></asp:ToolkitScriptManager>
    <div>
        <uc1:Style_ViewUc runat="server" ID="Style_ViewUc1" />
    </div>
    </form>
</body>
</html>
