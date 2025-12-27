<%@ Page Language="C#" AutoEventWireup="true" Inherits="ExportOrder_Popup_ExtraQtyPOPUp" Codebehind="ExtraQtyPOPUp.aspx.cs" %>

<%@ Register Src="OrderBreakUpUC.ascx" TagName="OrderBreakUpUC" TagPrefix="uc1" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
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
            <uc1:OrderBreakUpUC ID="OrderBreakUpUC1" runat="server" />

        </div>
    </form>
</body>
</html>
