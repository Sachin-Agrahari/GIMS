<%@ Page Language="C#" AutoEventWireup="true" Inherits="ExportOrder_Report_FabricFinalAvgDetail_Default_Popup" Codebehind="Default_Popup.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="FabricFinalAvgDet.ascx" TagName="FabricFinalAvgDet" TagPrefix="uc1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
   
    <form id="form1" runat="server">
         <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></asp:ToolkitScriptManager>
        <div>
        </div>

      
        <asp:Panel ID="PnlFinalAvg" runat="server" ScrollBars="Auto"  >
            <uc1:FabricFinalAvgDet ID="FabricFinalAvgDet1" runat="server" />
        </asp:Panel>

    </form>
</body>
</html>
