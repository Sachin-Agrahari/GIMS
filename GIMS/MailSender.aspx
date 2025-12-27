<%@ Page Language="C#" AutoEventWireup="true" Inherits="MailSender" Codebehind="MailSender.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        d<asp:Button  ID="btnSend" runat="server" Text="Send" OnClick="btnSend_Click" />
    </div>
    </form>
</body>
</html>
