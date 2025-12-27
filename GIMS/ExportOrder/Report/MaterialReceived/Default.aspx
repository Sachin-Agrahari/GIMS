<%@ Page Language="C#" AutoEventWireup="true" Inherits="Purchase_Entry_RequsitionDetail_Fab_MaterialReceived_Default" Codebehind="Default.aspx.cs" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register src="DefaultUC.ascx" tagname="DefaultUC" tagprefix="uc1" %>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
          <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></asp:ToolkitScriptManager>
    <div>
    
        <uc1:DefaultUC ID="DefaultUC1" runat="server" />
    
    </div>
    </form>
</body>
</html>
