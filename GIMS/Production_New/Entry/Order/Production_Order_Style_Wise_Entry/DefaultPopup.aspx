<%@ Page Language="C#" AutoEventWireup="true" Inherits="Production_New_Production_Order_Production_Order_Style_Wise_Entry_DefaultPopup" Codebehind="DefaultPopup.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Src="~/Production_New/Entry/Order/Production_Order_Style_Wise_Entry/ProductionOrderStyleWiseEntry.ascx" TagPrefix="uc2" TagName="ProductionOrderStyleWiseEntry" %>



<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
      <%--  <asp:ScriptManager ID="script1" runat="server"></asp:ScriptManager>--%>
      <asp:ToolkitScriptManager ID="toolkit1" runat="server" ></asp:ToolkitScriptManager>
    <div>
        <uc2:ProductionOrderStyleWiseEntry runat="server" ID="ProductionOrderStyleWiseEntry" />
    </div>
    </form>
</body>
</html>
