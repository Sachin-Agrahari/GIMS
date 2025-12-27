<%@ Page Language="C#" AutoEventWireup="true" Inherits="Production_New_Entry_Received_Rec_Edit_Default_Edit" Codebehind="Default_Edit.aspx.cs" %>

<%@ Register Src="~/Production_New/Entry/Received/Rec_Edit/Rec_EditMain.ascx" TagPrefix="uc1" TagName="Rec_EditMain" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
     <asp:ToolkitScriptManager ID="toolkit1"  runat="server"></asp:ToolkitScriptManager>
    <div>
        <uc1:Rec_EditMain runat="server" ID="User_main" />
    </div>
    </form>
</body>
</html>
