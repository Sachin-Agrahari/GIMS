<%@ Page Language="C#" AutoEventWireup="true" Inherits="ExportOrder_Report_FabricProdAvgDetail_Default_Popup" Codebehind="Default_Popup.aspx.cs" %>

<%@ Register Src="FabricProdAvgDet.ascx" TagName="FabricProdAvgDet" TagPrefix="uc1" %>


<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:ScriptManager ID="ScriptManager1" runat="server">
            </asp:ScriptManager>

            <asp:Panel ID="PnlFinalAvg" runat="server" >
                <uc1:FabricProdAvgDet ID="FabricProdAvgDet1" runat="server" />
            </asp:Panel>


        </div>

    </form>
</body>
</html>
