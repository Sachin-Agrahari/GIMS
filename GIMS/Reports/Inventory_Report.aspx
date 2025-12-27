<%@ Page Language="C#" AutoEventWireup="true" Inherits="Reports_Inventory_Report" CodeFile="Inventory_Report.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%--<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>--%>
<%@ Register assembly="CrystalDecisions.Web, Version=13.0.3500.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" namespace="CrystalDecisions.Web" tagprefix="CR" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
   
      <script type="text/javascript">

          function Maximize() {
              window.innerWidth = 1000;
              window.innerHeight = 800;
              window.screenX = 10;
              window.screenY = 10;
              alwaysLowered = false;
              FunCheckSession();

          }
          </script>
</head>
<body onload="Maximize();">
    <form id="form1" runat="server">
        <div>

                <CR:CrystalReportViewer ID="CrystalReportViewer2" runat="server"
                Height="1039px" Width="901px" AutoDataBind="true" ToolPanelView="None" EnableDatabaseLogonPrompt="False" EnableParameterPrompt="False" HasCrystalLogo="False" HasDrilldownTabs="False" HasToggleGroupTreeButton="False" HasZoomFactorList="True" />
        </div>
    </form>
</body>
</html>
