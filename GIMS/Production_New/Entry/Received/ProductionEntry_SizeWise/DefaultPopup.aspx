<%@ Page Language="C#" AutoEventWireup="true" Inherits="Production_New_Entry_Received_ProductionEntry_SizeWise_DefaultPopup" Codebehind="DefaultPopup.aspx.cs" %>

<%@ Register Src="~/Production_New/Entry/Received/ProductionEntry_SizeWise/ProductionEntry_SizeWiseUCR.ascx" TagPrefix="uc2" TagName="ProductionEntry_SizeWiseUC" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register src="ProductionRec_SizeWise.ascx" tagname="ProductionRec_SizeWise" tagprefix="uc3" %>
<%@ Register src="ProductionEntry_SizeWiseUCReject.ascx" tagname="ProductionEntry_SizeWiseUCReject" tagprefix="uc1" %>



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
        <uc3:ProductionRec_SizeWise ID="ProdReturn" runat="server" />
     
        <br />
           <uc1:ProductionEntry_SizeWiseUCReject ID="ProductionRec_SizeWiseReject1" runat="server" />
    </div>      
        
        

        
        
    </form>
</body>
</html>
