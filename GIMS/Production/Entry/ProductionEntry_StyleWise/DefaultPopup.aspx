<%@ Page Language="C#" AutoEventWireup="true" Inherits="Production_ProductionEntry_StyleWise_Default" Codebehind="DefaultPopup.aspx.cs" %>

<%@ Register src="ProductionEntry_StyleWiseUC.ascx" tagname="ProductionEntry_StyleWiseUC" tagprefix="uc1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>

    <form id="form1" runat="server">
    <div>
      <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
        <uc1:ProductionEntry_StyleWiseUC ID="ProductionEntry_StyleWiseUC1" runat="server" />    
    </div>
    </form>
</body>
</html>
