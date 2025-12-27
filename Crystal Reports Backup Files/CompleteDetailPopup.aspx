<%@ Page Language="C#" AutoEventWireup="true" Inherits="TandAapproval_Popup_CompleteDetailPopup" Codebehind="CompleteDetailPopup.aspx.cs" %>

<%@ Register Src="../Controls/Gv_BOM.ascx" TagName="Gv_BOM" TagPrefix="uc1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager" runat="server"></asp:ScriptManager>
        <div>
            <table style="width: 100%">
                <tr>
                    <td>
                        <asp:Label ID="lbl_Heading" runat="server" Font-Size="Medium" Font-Bold="true" Font-Names="Calibari"></asp:Label>
                        &nbsp; |&nbsp;  
                    <asp:Label ID="lbl_Key_Number" runat="server" Font-Names="Calibari"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>
                        <br />

                        <uc1:Gv_BOM ID="Gv_BOM1" runat="server" />
                </tr>
            </table>


        </div>
    </form>
</body>
</html>
