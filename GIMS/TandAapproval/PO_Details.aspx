<%@ Page Language="C#" AutoEventWireup="true" Inherits="TandAapproval_PO_Details" Codebehind="PO_Details.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        @media screen {
            .myButtons {
                visibility: visible;
            }
        }

        @media print {
            .myButtons {
                visibility: hidden;
            }
        }
    </style>

</head>
<body>
    <form id="form1" runat="server">
        <div>
            <table style="width: 100%">

                <tr>
                  
                    <td style='text-align: center; font-weight: bold; font-size: 20px; width: 90%' colspan="2">
                        <asp:Label ID="HeadDetail" runat="server"></asp:Label></td>
                    <td style="width: 10%; text-align: right">
                        <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="../images/printerImage.jpg"
                            Height="25px" Width="25px" OnClientClick="javascript:window.print();" CssClass="myButtons" /></td>
                </tr>

                <tr style="display:none;">
                    <td style='text-align: left; font-weight: normal; font-size: 15px; width: 45%;'>
                        <b>Order No:  </b>
                        <asp:Label ID="LblOrderNo" runat="server"></asp:Label>
                        &nbsp;| &nbsp;
                        <b>Order Qty:   </b>
                        <asp:Label ID="LblOrderQty" runat="server"></asp:Label>
                    </td>

                    <td style="text-align: right; width: 60%; font-weight: bold; font-size: 15px;" colspan="2"></td>
                </tr>

                <tr style="display:none;">
                    <td style='text-align: left; font-weight: bold; font-size: 15px; width: 45%;'>
                        <asp:Label ID="LblMat" runat="server" Visible="false"></asp:Label>
                    </td>

                    <td style="text-align: right; width: 60%; font-weight: normal; font-size: 15px;" colspan="2"><b>Style:   </b> <asp:Label ID="Lblstyle" runat="server"></asp:Label>
                        &nbsp;  |&nbsp; <b>Key Number:   </b> <asp:Label ID="LblKey_Number" runat="server"></asp:Label>


                    </td>
                </tr>


                <tr>
                    <td></td>
                </tr>
                <tr>

                    <td colspan="3">
                        <asp:Literal ID="LtrPO_Detail" runat="server"></asp:Literal>
                    </td>
                </tr>
            </table>
        </div>
    </form>
</body>
</html>
