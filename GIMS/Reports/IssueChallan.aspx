<%@ Page Language="C#" AutoEventWireup="true" Inherits="Reports_IssueChallan" Codebehind="IssueChallan.aspx.cs" %>

<%--<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>--%>
<%@ Register assembly="CrystalDecisions.Web, Version=13.0.3500.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" namespace="CrystalDecisions.Web" tagprefix="CR" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title><a href="IssueChallan.aspx">IssueChallan.aspx</a>
</head>
<body>
    <form id="form1" runat="server">
  <asp:CheckBoxList ID="chprint" runat="server" OnSelectedIndexChanged="chprint_SelectedIndexChanged" RepeatDirection="Horizontal"   AutoPostBack="true">
        </asp:CheckBoxList>

       <%-- <CR:CrystalReportViewer ID="CrystalReportViewer1" runat="server"  EnableDatabaseLogonPrompt="False" EnableParameterPrompt="False" />--%>

        <CR:CrystalReportViewer ID="CrystalReportViewer2" runat="server" AutoDataBind="True" HasCrystalLogo="False" 
            ReportSourceID="CrystalReportSource1" ToolPanelView="None" HasToggleGroupTreeButton="False" />
        <CR:CrystalReportSource ID="CrystalReportSource1" runat="server" >
            <Report FileName="SampleRequest.rpt">                
            </Report>
        </CR:CrystalReportSource>
    

    </form>
</body>
</html>
