<%@ Page Language="C#" AutoEventWireup="true" Inherits="Report_ShipChallanVeiwer" Codebehind="ShipChallanVeiwer.aspx.cs" %>

<%--<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>--%>
<%@ Register assembly="CrystalDecisions.Web, Version=13.0.3500.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" namespace="CrystalDecisions.Web" tagprefix="CR" %>

<!DOCTYPE html>
<a href="ShipChallanVeiwer.aspx">ShipChallanVeiwer.aspx</a>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
       <%-- <CR:CrystalReportViewer ID="CrystalReportViewer1" runat="server"  EnableDatabaseLogonPrompt="False" EnableParameterPrompt="False" />--%>
      <%-- <asp:CheckBoxList ID="chprint" runat="server"   RepeatDirection="Horizontal" AutoPostBack="true">
        </asp:CheckBoxList>--%>

        <asp:CheckBoxList ID="chprint" runat="server"   RepeatDirection="Horizontal" AutoPostBack="True" OnSelectedIndexChanged="chprint_SelectedIndexChanged" ></asp:CheckBoxList>
        <CR:CrystalReportViewer ID="CrystalReportViewer2" runat="server" AutoDataBind="True"
            Height="1039px" ReportSourceID="CrystalReportSource1" Width="901px" ToolPanelView="None"  HasCrystalLogo="False"  HasToggleGroupTreeButton="false" HasToggleParameterPanelButton="False" />
        <CR:CrystalReportSource ID="CrystalReportSource1" runat="server">
            <Report FileName="ship_challan.rpt">
            </Report>
        </CR:CrystalReportSource>
    

    </div>
    </form>
</body>
</html>
