<%@ Page Language="C#" AutoEventWireup="true" Inherits="ExportOrder_Report_BuyerOrder_Report_OrderHistory" Codebehind="OrderHistory.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div style="display:none;">
            <asp:RadioButton ID="chkAll" runat="server" GroupName="Data" Checked="true" AutoPostBack="true"  /> All
            <asp:RadioButton ID="chkChange" runat="server" GroupName="Data" AutoPostBack="true" /> Change Only
        </div>
    <div>
        <asp:Literal ID="ltrReport" runat="server" ></asp:Literal>
    </div>
    </form>
</body>
</html>
