<%@ Page Language="C#" AutoEventWireup="true" Inherits="Reports_IssueChallanAcc" Codebehind="IssueChallanAcc.aspx.cs" %>

<%--<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>--%>
<%@ Register assembly="CrystalDecisions.Web, Version=13.0.3500.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" namespace="CrystalDecisions.Web" tagprefix="CR" %>


<a href="IssueChallanAcc.aspx">IssueChallanAcc.aspx</a>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style>
   
        .stackedPanel {
            font-size: 5pt !important;
            color: #000000 !important;
            font-family: Tahoma !important;
            font-weight: normal !important;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">

        <asp:CheckBoxList ID="chprint" runat="server" OnSelectedIndexChanged="chprint_SelectedIndexChanged" RepeatDirection="Horizontal" AutoPostBack="true">
        </asp:CheckBoxList>


           <CR:CrystalReportViewer ID="CrystalReportViewer2" runat="server" AutoDataBind="True"
            ReportSourceID="CrystalReportSource1" ToolPanelView="None" HasToggleGroupTreeButton="False" />
        <CR:CrystalReportSource ID="CrystalReportSource1" runat="server">
            <Report FileName="IssueChallanAcc_L.rpt">                
            </Report>
        </CR:CrystalReportSource>
        
  

    </form>
</body>
</html>
