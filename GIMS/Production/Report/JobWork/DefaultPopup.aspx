<%@ Page Language="C#" AutoEventWireup="true" Inherits="Production_Report_JobWork_DefaultPopup" Codebehind="DefaultPopup.aspx.cs" %>

<%@ Register Src="JobWork.ascx" TagName="JobWork" TagPrefix="uc1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
        <div style="width:800px; text-align:center; font-weight:900" >
            <asp:Label ID="lbl_Department" runat="server" />            
        </div>
        <div>
            <uc1:JobWork ID="JobWork1" runat="server" />
        </div>
    </form>
</body>
</html>
