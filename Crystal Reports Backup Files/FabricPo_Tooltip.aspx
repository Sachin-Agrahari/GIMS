<%@ Page Language="C#" AutoEventWireup="true" Inherits="TandAapproval_Controls_FabricPo_Tooltip" Codebehind="FabricPo_Tooltip.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <table border="1" cellspacing="0" cellpadding="3" bordercolor="#7e7e7e" style="font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;">
                <tr>
                    <td style="background-color: #c0c0c0;width:50px" >
                        <span style='text-align: left; font-weight: bold;'>Bo Qty</span></td>
                    <td style="background-color: #c0c0c0;width:50px"><span style='text-align: left; font-weight: bold;'> Avg.</span></td>
                    <td style="background-color: #c0c0c0;width:65px"><span style='text-align: left; font-weight: bold;'>Required</span></td>
                    <td style="background-color: #c0c0c0;width:50px"><span style='text-align: left; font-weight: bold;'>Extra</span></td>
                    <td style="background-color: #c0c0c0;width:50px"><span style='text-align: left; font-weight: bold;'>Extra Qty</span></td>
                    <td style="background-color: #c0c0c0;width:65px"><span style='text-align: left; font-weight: bold;'>Total Req.</span>
                    </td>
                </tr>
                <tr>
                    <td align="right" valign="top" style="padding-right: 3px"><asp:Label ID="lbl_BO" runat="server"></asp:Label></td>
                    <td align="right" valign="top" style="padding-right: 3px"><asp:Label ID="lbl_Avg" runat="server"></asp:Label></td>
                    <td align="right" valign="top" style="padding-right: 3px"><asp:Label ID="lbl_Req" runat="server"></asp:Label></td>
                    <td align="right" valign="top" style="padding-right: 3px"><asp:Label ID="lbl_Extra" runat="server"></asp:Label></td>
                    <td align="right" valign="top" style="padding-right: 3px"><asp:Label ID="lbl_ExtraQty" runat="server"></asp:Label></td>
                    <td align="right" valign="top" style="padding-right: 3px"><asp:Label ID="lbl_TotalQty" runat="server"></asp:Label></td>
                </tr>
            </table>
        </div>
    </form>
</body>
</html>
