<%@ Page Language="C#" AutoEventWireup="true" Inherits="Production_New_Entry_Received_Fabric_Issue_Default_FabricIssue" Codebehind="Default_FabricIssue.aspx.cs" %>

<%@ Register Src="~/Production_New/Entry/Received/Fabric_Issue/Fabric_Issue.ascx" TagPrefix="uc1" TagName="Fabric_Issue" %>


<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="script1" runat="server"></asp:ScriptManager>
    <div>
    <table>
        <tr>
            <td>
                <uc1:Fabric_Issue runat="server" ID="Fabric_Issue" />
            </td>
        </tr>
    </table>
    </div>
    </form>
</body>
</html>
