<%@ Page Language="C#" AutoEventWireup="true" Inherits="Production_New_Entry_ProducttionEntry_StyleWise_DefaultPopup" Codebehind="DefaultPopup.aspx.cs" %>

<%@ Register Src="~/Production_New/Entry/Received/ProducttionEntry_StyleWise/ProductionReport_LineWiseHourWise.ascx" TagPrefix="uc2" TagName="ProductionReport_LineWiseHourWise" %>



<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>

        <asp:ScriptManager ID="scriptmanager1" runat="server"></asp:ScriptManager>
        <uc2:ProductionReport_LineWiseHourWise runat="server" ID="ProductionReport_LineWiseHourWise" />
    </div>
    </form>
</body>
</html>
