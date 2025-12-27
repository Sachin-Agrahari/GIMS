<%@ Page Language="C#" AutoEventWireup="true" Inherits="TandAapproval_OCR_ENTRY" Codebehind="OCR_ENTRY.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="css/main.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript">
        function onlyNumbers(event) {
            var charCode = (event.which) ? event.which : event.keyCode
            if (charCode > 31 && (charCode < 36 || charCode > 57)) {
                return false;
            }

            return true;
        }

        function ComputeCosts() {

            var TxtFOB = document.getElementById('TxtFOB');


            var TxtBal = document.getElementById('TxtBal');
            var TxtPurGintCost = document.getElementById('TxtPurGintCost');
            var TxtFabCost = document.getElementById('TxtFabCost');
            var TxtAccCost = document.getElementById('TxtAccCost');
            var TxtConsume = document.getElementById('TxtConsume');
            var TxtPerBal = document.getElementById('TxtPerBal');

            // alert(parseInt(TxtFOB.value) + parseInt(TxtFabCost.value) + parseInt(TxtPurGintCost.value) + parseInt(TxtAccCost.value) + parseInt(TxtConsume.value));



            //  a = (parseInt(TxtFOB.value) + parseInt(TxtFabCost.value) + parseInt(TxtPurGintCost.value) + parseInt(TxtAccCost.value) + parseInt(TxtConsume.value));
            Tot = parseInt(TxtPurGintCost.value) - (parseInt(TxtFabCost.value) + parseInt(TxtAccCost.value) + parseInt(TxtConsume.value));
            TxtBal.value = Tot;
            TxtPerBal.value = Math.round((parseInt(Tot) / parseInt(TxtPurGintCost.value)) * 100);
            //  var Tot = (TxtFOB.val() +TxtFabCost.val() +TxtPurGintCost.val() +TxtAccCost.val() +TxtConsume.val()).toFixed(2);


            // var amount3 = document.getElementById(txtPAmount3);
            //  var amount4 = document.getElementById(txtPAmount4);
            //  var amount5 = document.getElementById(txtPAmount5);
            //  var totalBox = document.getElementById("txtTotalCost");

            //var totalGift = (txtPAmount1.val() + txtPAmount2.val() + txtPAmount3.val() + txtPAmount4.val() + txtPAmount5.val()).toFixed(2);
            //  TxtBal.val(Tot);

        }



    </script>
    <style type="text/css">
        .auto-style1 {
            height: 26px;
        }
    </style>
</head>

<body id="Body1">
    <form id="form1" runat="server">
        <div>

            <div style="font-family: 'Bell MT'; font-size: 25px; text-align: center; font: bold; width: 600px">
                <table>
                    <tr>
                        <td></td>
                        <td style="width: 200px; text-align: center">
                            <asp:Label ID="Label1" runat="server" Text="OCR"></asp:Label></td>
                        <td></td>
                    </tr>
                    <tr>
                        <td style="font-family: Calibri; font-size: 12px; padding-left: 20px; text-align: left">Style No.:-<asp:Label ID="LblStyleNo" runat="server"></asp:Label><br />
                            Key_Number:-<asp:Label ID="LblKey_Number" runat="server"></asp:Label>

                        </td>
                        <td style="font-family: Calibri; font-size: 12px"></td>
                        <td></td>
                    </tr>

                    <tr>
                        <td style="font-family: Calibri; font-size: 12px; padding-left: 20px"></td>
                        <td style="font-family: Calibri; font-size: 12px"></td>
                        <td></td>
                    </tr>
                </table>


            </div>
            <table border="1" cellspacing="0" style="margin-left: 20px">


                <tr>
                    <td colspan="4" align="right">&nbsp;
                    <asp:Button ID="BtnReport" runat="server" Text="Report" CssClass="button" OnClick="BtnReport_Click" />
                        <asp:Button ID="BtnSubmit" runat="server" Text="Save" CssClass="button" OnClick="BtnSubmit_Click" />
                    </td>
                </tr>
                <tr>
                    <td style="font-family: Calibri; font-size: 12px">OCR NO:</td>
                    <td>
                        <asp:TextBox ID="TxtOCRNO" runat="server" Style="text-align: right" CssClass="commonText" Enabled="false"></asp:TextBox>
                    </td>
                    <td style="font-family: Calibri; font-size: 12px">Shipped Qty:</td>
                    <td>

                        <asp:TextBox ID="TxtShippedQty" runat="server" CssClass="commonText" Style="text-align: right" onkeypress="return onlyNumbers(event)"></asp:TextBox>

                    </td>
                </tr>
                <tr>
                    <td style="font-family: Calibri; font-size: 12px">FOB Value: </td>
                    <td>
                        <asp:TextBox ID="TxtFOB" runat="server" CssClass="commonText" Style="text-align: right" onkeypress="return onlyNumbers(event)"></asp:TextBox>
                    </td>

                    <td style="font-family: Calibri; font-size: 12px">Purchase from Gint Cost:</td>
                    <td class="auto-style1">
                        <asp:TextBox ID="TxtPurGintCost" runat="server" CssClass="commonText" Style="text-align: right" onkeypress="return onlyNumbers(event)"></asp:TextBox>
                    </td>

                </tr>

                <tr>

                    <td style="font-family: Calibri; font-size: 12px">Accessory Cost:</td>
                    <td>
                        <asp:TextBox ID="TxtAccCost" runat="server" CssClass="commonText" Style="text-align: right" onkeypress="return onlyNumbers(event)"></asp:TextBox>
                    </td>


                    <td style="font-family: Calibri; font-size: 12px">150/pc Gmts Finished Cost:</td>
                    <td>
                        <asp:TextBox ID="TxtConsume" runat="server" CssClass="commonText" Style="text-align: right"></asp:TextBox>
                    </td>

                </tr>

                <tr>
                    <td style="font-family: Calibri; font-size: 12px">Fabric Cost:</td>
                    <td>
                        <asp:TextBox ID="TxtFabCost" runat="server" CssClass="commonText" Style="text-align: right" onkeypress="return onlyNumbers(event)"></asp:TextBox>
                    </td>
                    <td style="font-family: Calibri; font-size: 12px">Balance: </td>
                    <td>
                        <%--<asp:TextBox ID="TxtBal" runat="server" CssClass="commonText" Style="text-align: right" onclick="ComputeCosts();" Enabled="true"></asp:TextBox>--%>
                        <asp:TextBox ID="TxtBal" runat="server" CssClass="commonText" Style="text-align: right"  Enabled="true"></asp:TextBox>
                    </td>
                </tr>

                <tr>
                    <td style="font-family: Calibri; font-size: 12px">Per (%): </td>
                    <td>
                        <asp:TextBox ID="TxtPerBal" runat="server" CssClass="commonText" Style="text-align: right" Enabled="true"></asp:TextBox>
                    </td>
                    <td>&nbsp;</td>
                    <td>&nbsp;</td>
                </tr>


            </table>

        </div>
    </form>
</body>
</html>
