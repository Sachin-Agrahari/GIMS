<%@ Page Language="C#" AutoEventWireup="true" Inherits="ExportOrder_Report_BOM_Default" Codebehind="Default.aspx.cs" %>

<%@ Register Src="BOM_ReportUC.ascx" TagName="BOM_ReportUC" TagPrefix="uc1" %>

<%@ Register Src="ConsumptionReport_UC.ascx" TagName="ConsumptionReport_UC" TagPrefix="uc2" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>

            <%--<uc1:BOM_ReportUC ID="BOM_ReportUC1" runat="server" />--%>
            <uc2:ConsumptionReport_UC ID="ConsumptionReport_UC1" runat="server" />

        

        </div>

    </form>
</body>
</html>
