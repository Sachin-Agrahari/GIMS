<%@ Page Language="C#" AutoEventWireup="true" Inherits="Production_Report_ManPower_Detail_ManPowerDetail" Codebehind="ManPowerDetail.aspx.cs" %>

 

<%@ Register src="ManPowerDetailUC.ascx" tagname="ManPowerDetailUC" tagprefix="uc1" %>

 

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    
       
    
        <uc1:ManPowerDetailUC ID="ManPowerDetailUC1" runat="server" />
    
       
    
    </div>
    </form>
</body>
</html>
