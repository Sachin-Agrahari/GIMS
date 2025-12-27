<%@ Page Language="C#" AutoEventWireup="true" Inherits="UploadDocument_Default" Codebehind="Default.aspx.cs" %>

<%@ Register src="UploadDoc.ascx" tagname="UploadDoc" tagprefix="uc1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body onblur="self.focus();">
    <form id="form1" runat="server">
    <div>    
        <uc1:UploadDoc ID="UploadDoc1" runat="server" />    
    </div>
    </form>
</body>
</html>
