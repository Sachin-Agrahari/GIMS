<%@ Page Language="C#" AutoEventWireup="true" Inherits="ShippedOrders_Report_BeforeCut_Final_Fabric_Default" Codebehind="Default.aspx.cs" %>

<%@ Register src="FinalFabric_UC.ascx" tagname="FinalFabric_UC" tagprefix="uc1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    
        <uc1:FinalFabric_UC ID="FinalFabric_UC1" runat="server" />
    
    </div>
    </form>
</body>
</html>
