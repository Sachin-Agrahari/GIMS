<%@ Page Language="C#" AutoEventWireup="true" Inherits="Report_TNAReport" Codebehind="TNAReport.aspx.cs" %>
<%--<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>--%>
<%@ Register assembly="CrystalDecisions.Web, Version=13.0.3500.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" namespace="CrystalDecisions.Web" tagprefix="CR" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    
          <CR:CrystalReportViewer ID="CrystalReportViewer2" runat="server" AutoDataBind="True"
            ReportSourceID="CrystalReportSource1" ToolPanelView="None" HasToggleGroupTreeButton="False" />
        <CR:CrystalReportSource ID="CrystalReportSource2" runat="server">
            <Report FileName="IssueChallanAcc_L.rpt">                
            </Report>
        </CR:CrystalReportSource>

          <%-- <CR:CrystalReportViewer ID="CrystalReportViewer2" runat="server"
            Height="1039px" Width="901px" ToolPanelView="None" EnableDatabaseLogonPrompt="False" EnableParameterPrompt="False" 
            HasCrystalLogo="False" HasDrilldownTabs="False" HasToggleGroupTreeButton="False" OnUnload="CrystalReportViewer2_Unload" AutoDataBind="true" />

        <CR:CrystalReportSource ID="CrystalReportSource2" runat="server">
        </CR:CrystalReportSource>--%>

    </div>
    </form>
</body>
</html>
