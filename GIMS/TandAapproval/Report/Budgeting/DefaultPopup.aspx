<%@ Page Language="C#" AutoEventWireup="true" Inherits="TandAapproval_Report_Budgeting_DefaultPopup" Codebehind="DefaultPopup.aspx.cs" %>

<%@ Register src="../../Controls/BudgetingReport.ascx" tagname="BudgetingReport" tagprefix="uc1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    
        <uc1:BudgetingReport ID="BudgetingReport1" runat="server" />
    
    </div>
    </form>
</body>
</html>
