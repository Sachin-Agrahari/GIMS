<%@ Page Language="C#" AutoEventWireup="true" Inherits="TandAapproval_BudgetingGrupSummary" Codebehind="BudgetingGrupSummary.aspx.cs" %>

<%@ Register src="Controls/BudgetingByGroup.ascx" tagname="BudgetingByGroup" tagprefix="uc1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    
    </div>
        <uc1:BudgetingByGroup ID="BudgetingByGroup1" runat="server" />
    </form>
</body>
</html>
