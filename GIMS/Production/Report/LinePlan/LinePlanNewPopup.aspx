<%@ Page Language="C#" AutoEventWireup="true" Inherits="Production_Report_LinePlan_LinePlanNewPopup" Codebehind="LinePlanNewPopup.aspx.cs" %>

<%@ Register src="LinePlan_New.ascx" tagname="LinePlan_New" tagprefix="uc1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    
        <uc1:LinePlan_New ID="LinePlan_New1" runat="server" />
    
    </div>
    </form>
</body>
</html>
