<%@ Page Language="C#" AutoEventWireup="true" Inherits="Production_ProductionPopUp_ProductionRepActVsPlanDefaultPopUp" Codebehind="DefaultPopup.aspx.cs" %>




<%@ Register Src="Production_ActualVsPlanUC.ascx" TagName="Production_ActualVsPlanUC" TagPrefix="uc1" %>




<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <table style="width: 800px">
                <tr>

                    <td style="width: 50px;"></td>
                    <td style="width: 600px; text-align: center">
                        <asp:Label ID="LblCompName" runat="server" Font-Bold="true" Font-Size="Larger"></asp:Label><br />
                        <asp:Label ID="LblAddress" runat="server"></asp:Label><br />
                        <asp:Label ID="LblRepName" runat="server" Font-Bold="true" Font-Size="Medium" Text="Production Report Actual vs Planned "></asp:Label>
                    </td>
                    <td style="width: 50px;"></td>
                </tr>
                <tr>
                    <td style="width: 50px;"></td>
                    <td style="width: 780px; text-align: right"></td>
                    <td style="width: 50px; text-align: right">
                        <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/images/printerImage.jpg"
                            Height="25px" Width="25px" OnClientClick="javascript:window.print();" CssClass="myButtons" />

                    </td>
                </tr>
            </table>
            <uc1:Production_ActualVsPlanUC ID="Production_ActualVsPlanUC1" runat="server" />
        </div>
    </form>
</body>
</html>
