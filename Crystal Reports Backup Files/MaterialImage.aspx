<%@ Page Language="C#" AutoEventWireup="true" Inherits="TandAapproval_MaterialImage" Codebehind="MaterialImage.aspx.cs" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Image ID="Image1" runat="server"  Height="250px" Width="250px" OnLoad="Image1_Load" />         
        </div>
    </form>
</body>
</html>
