<%@ Page Language="C#" AutoEventWireup="true" Inherits="Reports_CommonReport" Codebehind="CommonReport.aspx.cs" %>

<%--<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>--%>
<%@ Register assembly="CrystalDecisions.Web, Version=13.0.3500.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" namespace="CrystalDecisions.Web" tagprefix="CR" %>


<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>   
    <script src="aspnet_client/system_web/2_0_50727/crystalreportviewers13/js/crviewer/pdf.js"></script>
</head>
<body>
    <form id="form1" runat="server">
        re<CR:CrystalReportViewer ID="CrystalReportViewer2" runat="server" AutoDataBind="True"
            ReportSourceID="CrystalReportSource1" ToolPanelView="None" HasToggleGroupTreeButton="False" />

        <CR:CrystalReportSource ID="CrystalReportSource1" runat="server" Report-FileName="SampleOrder">
            <Report FileName="Reports\Export_Order_Sample.rpt" >
            </Report>
        </CR:CrystalReportSource>
    </form>
</body>
</html>
