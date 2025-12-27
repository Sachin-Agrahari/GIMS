<%@ Page Language="C#" AutoEventWireup="true" Inherits="Production_ProductionReport_LineHourWiseView_Default" Codebehind="DefaultPopup.aspx.cs" %>

<%@ Register src="ProductionReport_LineHourWiseViewUC.ascx" tagname="ProductionReport_LineHourWiseViewUC" tagprefix="uc1" %>
 

<%@ Register src="../../Entry/ProductionEntry_StyleWise/ProductionEntry_StyleWiseUC.ascx" tagname="ProductionEntry_StyleWiseUC" tagprefix="uc2" %>
 

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
        <uc1:ProductionReport_LineHourWiseViewUC ID="ProductionReport_LineHourWiseViewUC1" runat="server" />
       <%-- <uc2:ProductionEntry_StyleWiseUC runat="server" ID="ProductionEntry_StyleWiseUC" />--%>
        <uc2:ProductionEntry_StyleWiseUC ID="ProductionEntry_StyleWiseUC1" runat="server" />
    </div>
        
    </form>
</body>
</html>
