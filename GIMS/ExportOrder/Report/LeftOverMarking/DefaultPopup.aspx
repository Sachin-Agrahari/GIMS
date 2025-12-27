<%@ Page Language="C#" AutoEventWireup="true" Inherits="ExportOrder_Report_LeftOverMarking_DefaultPopup" Codebehind="DefaultPopup.aspx.cs" %>

<%@ Register src="LeftOverEntry_UC.ascx" tagname="LeftOverEntry_UC" tagprefix="uc1" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
       <asp:ScriptManager ID="SM1" runat ="server"></asp:ScriptManager>

<%--           <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
            </asp:ToolkitScriptManager>--%>
        <uc1:LeftOverEntry_UC ID="LeftOverEntry_UC1" runat="server" />
    
    </div>
    </form>
</body>
</html>
