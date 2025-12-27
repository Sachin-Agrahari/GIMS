<%@ Page Language="C#" AutoEventWireup="true" Inherits="Production_Report_DeadStock_DefaultPopup" Codebehind="DefaultPopup.aspx.cs" %>

<%@ Register src="DeadStock_UC.ascx" tagname="DeadStock_UC" tagprefix="uc1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    
        <uc1:DeadStock_UC ID="DeadStock_UC1" runat="server" />
    
    </div>
    </form>

</body>
</html>
