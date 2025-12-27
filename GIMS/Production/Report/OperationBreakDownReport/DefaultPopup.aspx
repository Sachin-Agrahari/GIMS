<%@ Page Language="C#" AutoEventWireup="true" Inherits="Production_Popup_OprBreakDownReportPageWithoutPopup" Codebehind="DefaultPopup.aspx.cs" %>

 

<%@ Register src="OperationBreakDownReportUC.ascx" tagname="OperationBreakDownReportUC" tagprefix="uc1" %>

 

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    
        <uc1:operationbreakdownreportuc ID="OperationBreakDownReportUC1" runat="server" /> 
    
    </div>
    </form>
</body>
</html>
