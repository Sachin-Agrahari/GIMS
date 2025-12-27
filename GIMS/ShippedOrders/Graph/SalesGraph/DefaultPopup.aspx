<%@ Page Language="C#" AutoEventWireup="True" Inherits="ShippedOrder_Graph_SaleGraph_Popup" Codebehind="DefaultPopup.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

 


<%@ Register src="SaleGraph_PermisesWise.ascx" tagname="SaleGraph_PermisesWise" tagprefix="uc1" %>

 


<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></asp:ToolkitScriptManager>
        <div>           
       
            <uc1:SaleGraph_PermisesWise ID="SaleGraph_PermisesWise1" runat="server" />
       
        </div>
    </form>
</body>
</html>
