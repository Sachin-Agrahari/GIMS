<%@ Page Language="C#" AutoEventWireup="true" Inherits="ExportOrder_Budgeting_Budgeting" Codebehind="Budgeting.aspx.cs" %>

<%@ Register Src="~/ExportOrder/Entry/Budgeting/Budgeting_Insert_UC.ascx" TagName="Budgeting_InsertUpdate" TagPrefix="uc1" %>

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
           <%-- <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></asp:ToolkitScriptManager>--%>
           <%-- <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>--%>
            <asp:ToolkitScriptManager ID="toolkit1" runat="server"></asp:ToolkitScriptManager>
            <uc1:Budgeting_InsertUpdate ID="ucBudgeting" runat="server" />
        </div>
    </form>
</body>
</html>
