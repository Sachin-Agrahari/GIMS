<%@ Page Language="C#" AutoEventWireup="true" Inherits="Assets_AssetView" Codebehind="AssetView.aspx.cs" %>
<%@ Register TagPrefix="CR" Namespace="CrystalDecisions.Web" Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" %>

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Untitled Page</title>
    <style type="text/css">

           .chkChoice input 
{ 
    margin-left: -10px; 
    font-size:13px;
    font-family:Calibri;
     width:50px;
}
.Button
{
    font-size:12px; font-family:Calibri;
    
}

.chkprinttype
{
    font-family:Calibri;
    font-size:13px;
    font-weight:bold;
    width:300px
}
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <CR:CrystalReportViewer ID="CrystalReportViewer1" runat="server" 
            Height="1039px" Width="901px" ToolPanelView="None" EnableDatabaseLogonPrompt="False" EnableParameterPrompt="False" HasCrystalLogo="False" HasDrilldownTabs="False" HasToggleGroupTreeButton="False" OnUnload="CrystalReportViewer1_Unload" />

        <CR:CrystalReportSource ID="CrystalReportSource1" runat="server">
         <%--   <Report FileName="Production\ProductionChallan.rpt">
            </Report>--%>
        </CR:CrystalReportSource>
    
    </div>
    </form>
</body>
</html>

