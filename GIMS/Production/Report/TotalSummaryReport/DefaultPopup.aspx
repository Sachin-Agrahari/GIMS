<%@ Page Language="C#" AutoEventWireup="true" Inherits="Production_Report_TotalSummaryReport_DefaultPopup" Codebehind="DefaultPopup.aspx.cs" %>

<%@ Register Src="~/Production/Report/TotalSummaryReport/ProductionReport_TotalWise.ascx" TagPrefix="uc1" TagName="ProductionReport_TotalWise" %>


<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>  
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
        <uc1:ProductionReport_TotalWise runat="server" ID="ProductionReport_TotalWise" />
    </div>
    </form>
</body>
</html>
