<%@ Page Language="C#" AutoEventWireup="true" Inherits="TandAapproval_RecievedPopup" Codebehind="RecievedPopup.aspx.cs" %>
<%@ Register src="Controls/OrderWise_Issue_Rec.ascx" tagname="OrderWise_Issue_Rec" tagprefix="uc1" %>
<%@ Register src="Controls/Order_Issue.ascx" tagname="Order_Issue" tagprefix="uc2" %>
<%@ Register src="Controls/Order_IssueRec_Both.ascx" tagname="Order_IssueRec_Both" tagprefix="uc3" %>



<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    
    </div>
        
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <uc1:OrderWise_Issue_Rec ID="OrderWise_Issue_Rec1" runat="server" />
        <uc2:Order_Issue ID="Order_Issue1" runat="server" />                   
        <uc3:Order_IssueRec_Both ID="Order_IssueRec_Both1" runat="server" />
       

       
    </form>
</body>
</html>
