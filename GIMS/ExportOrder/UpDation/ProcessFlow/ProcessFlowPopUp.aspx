<%@ Page Language="C#" AutoEventWireup="true" Inherits="ExportOrder_UpDation_ProcessFlow_ProcessFlowPopUp" Codebehind="ProcessFlowPopUp.aspx.cs" %>

<%@ Register src="ProcessFlowUC.ascx" tagname="ProcessFlowUC" tagprefix="uc1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
    <uc1:ProcessFlowUC ID="ProcessFlowUC1" runat="server" />        
    </div>
        
    </form>
</body>
</html>
