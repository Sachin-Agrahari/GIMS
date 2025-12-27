<%@ Page Language="C#" AutoEventWireup="true" Inherits="ExportOrder_Report_MaterialReceived_Accessory_Default" Codebehind="Default.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>


<%@ Register src="MatRecievedUC.ascx" tagname="MatRecievedUC" tagprefix="uc1" %>



<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    
       <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></asp:ToolkitScriptManager>
    
    </div>
        <uc1:MatRecievedUC ID="MatRecievedUC1" runat="server" />
    </form>
</body>
</html>
