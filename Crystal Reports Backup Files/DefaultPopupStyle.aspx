<%@ Page Language="C#" AutoEventWireup="true" Inherits="Production_New_Entry_Received_ProducttionEntry_StyleWise_DefaultPopupStyle" Codebehind="DefaultPopupStyle.aspx.cs" %>

<%@ Register Src="~/Production_New/Entry/Received/ProducttionEntry_StyleWise/ProductionReport_LineWiseHourWise.ascx" TagPrefix="uc1" TagName="ProductionReport_LineWiseHourWise" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
          <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></asp:ToolkitScriptManager> 
    <div>
        <uc1:ProductionReport_LineWiseHourWise runat="server" ID="ProductionReport_LineWiseHourWise" />
    </div>
    </form>
</body>
</html>
