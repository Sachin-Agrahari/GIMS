<%@ Control Language="C#" AutoEventWireup="true"
    Inherits="TandAapproval_ProductionDetail_IEUC" CodeBehind="ProductionDetail_IEUC.ascx.cs" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>


<style type="text/css">
    .styleCL {
        text-align: Left;
        font-family: Raavi;
        font-size: small;
        padding-left: 10px;
    }

    .GridRow {
        font: 12px "segoe ui",arial,sans-serif;
    }

    .styleCLR {
        font: normal 11px Arial, Helvetica, sans-serif;
        border-collapse: collapse;
        border: 1px solid #000000;
        padding: 1px;
        color: Black;
        text-align: left;
    }

    .loading {
        background-color: #eeeefd;
        height: 100%;
        width: 100%;
        text-align: Left;
    }

        .loading img {
            margin-top: 120px;
            height: 33px;
        }

    .Display {
        display: none;
    }

    .modalBackground {
        background-color: Gray;
    }
</style>
<style type="text/css">
    .style1 {
        border: 1px solid #000000;
        padding: 1px;
    }

    .style2 {
        border: 1px solid #000000;
        padding: 1px;
        color: #000000;
        background-color: #F9F9F9;
    }

    .style15 {
        text-align: Right;
        /*width: 83px;*/
    }

    .div {
        word-spacing: -3px;
        letter-spacing: -3px;
    }

    .span {
        word-spacing: normal;
        letter-spacing: normal;
        display: inline-block;
    }

    .auto-style1 {
        text-align: left;
    }
</style>


<script>
    function show() {
        var HKey_Number = document.getElementById('<%= HKey_Number.ClientID%>').value;
        var HDept = document.getElementById('<%= HDept.ClientID%>').value;
        window.open("/Production/Report/ProductionDetails_IE/DefaultPopup.aspx?UserControlID=1&MainKey=1&Key_Number=" + HKey_Number + "&Department=" + HDept + "&CostShow=0&Fabric=0", "_blank", "toolbar=yes, scrollbars=yes, resizable=yes, top=20, left=50, width=800, height=600");
        // window.open("/Production/Report/ProductionDetails_IE/FRStylePopup.aspx?Key_Number=" + HKey_Number + "&UserControlID=2&Dept=" + HDept + "", "_blank", "toolbar=yes, scrollbars=yes, resizable=yes, top=20, left=50, width=800, height=600");

        //document.getElementById('Literal').style.display = 'block';
        //var divText = document.getElementById("Literal").outerHTML;
        //var myWindow = window.open('', '', 'width=1000,height=500,left=200,top=100,resizable=yes,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
        //var doc = myWindow.document;
        //doc.open();
        //doc.write(divText);
        //doc.close();
        //   document.getElementById('Literal').style.display = 'none';

    }
</script>

<table style="width: 700px; padding-left: 10px;">
    <tr>
        <td>
            <div id="DvdPopOther" style="text-align: right; width: 700px;" runat="server" visible="false">
                <table style="width: 100%; float: left; font-weight: 700; padding-left: 8px; font-size: 14px; color: gray">
                    <tr>
                        <td class="auto-style1" style="width: 120px">
                            <asp:Label ID="LblBuyerOther" runat="server" Width="120px"></asp:Label>
                        </td>

                        <td class="auto-style1">
                            <asp:Label ID="lbl_StyleOther" runat="server"></asp:Label>
                        </td>

                        <td class="auto-style1"></td>
                    </tr>
                </table>
            </div>
            <div id="DvdPop" style="text-align: right; width: 700px;" runat="server" visible="false">
                <table style="width: 100%; float: left; font-weight: 700; padding-left: 8px; font-size: 14px; color: gray">
                    <tr>
                        <td style="vertical-align: top">
                            <table style="width: 100%; float: left; font-weight: 700; padding-left: 8px; font-size: 14px; color: gray">
                                <tr>
                                    <td class="auto-style1" style="width: 120px">
                                        <asp:Label ID="LblBuyer" runat="server" Width="120px"></asp:Label>
                                    </td>

                                    <td class="auto-style1">
                                        <asp:Label ID="lblSMV" runat="server"></asp:Label>
                                    </td>

                                    <td class="auto-style1">
                                        <%-- <asp:Label ID="lblFOB" runat="server"></asp:Label>--%>
                                        <asp:HiddenField ID="HKey_Number" runat="server" />
                                        <asp:HiddenField ID="HDept" runat="server" />

                                        <asp:Label ID="lblCM" runat="server"></asp:Label>


                                    </td>

                                </tr>
                                <tr>
                                    <td class="auto-style1">

                                        <u>
                                            <asp:Label ID="lbl_Style" runat="server" Style="text-underline-position: below"></asp:Label>
                                        </u>



                                    </td>

                                    <td class="auto-style1">
                                        <asp:Label ID="lblPeekTarget" runat="server"></asp:Label>
                                    </td>

                                    <td class="auto-style1">

                                        <asp:Label ID="lblTarget" runat="server"></asp:Label>

                                    </td>

                                </tr>
                                <tr>
                                    <td class="auto-style1" style="width: 200px">
                                        <asp:Label ID="lblDesc" runat="server"></asp:Label>
                                    </td>

                                    <td class="auto-style1">

                                        <asp:Label ID="lblAchieved" runat="server"></asp:Label>

                                    </td>

                                    <td class="auto-style1">
                                        <asp:Label ID="lblSewingCostInHouse" runat="server"></asp:Label>
                                    </td>

                                </tr>
                                <tr>
                                    <td class="auto-style1" style="width: 200px">
                                        <a onclick="show()">
                                            <u>
                                                <asp:Label ID="lblFRStyle" runat="server" Style="text-underline-position: below"></asp:Label>
                                            </u>
                                        </a>
                                    </td>

                                    <td class="auto-style1">

                                        <asp:Label ID="lblEFF" runat="server"></asp:Label>

                                    </td>

                                    <td class="auto-style1">
                                        <asp:Label ID="lblActvalue" runat="server"></asp:Label>

                                    </td>

                                </tr>
                                <tr>
                                    <td class="auto-style1" style="width: 200px">&nbsp;</td>

                                    <td class="auto-style1">&nbsp;</td>

                                    <td class="auto-style1">
                                        <asp:Label ID="lbltotProdCost" runat="server"></asp:Label>

                                    </td>

                                </tr>
                            </table>
                        </td>
                        <td class="auto-style1" style="vertical-align: top">

                            <asp:Literal ID="lblShipped" runat="server"></asp:Literal>
                        </td>
                    </tr>
                </table>



            </div>
        </td>
    </tr>
    <tr>
        <td>

            <div id="Literal" style="">
                <div align="center" style="height: 30px;">
                    <asp:Label runat="server" ID="lblprocess" Style="font-weight: bold; color: black" Visible="False"></asp:Label>
                </div>

                <asp:Literal ID="Literal1" runat="server"></asp:Literal>
                <asp:HiddenField ID="HTotCost" runat="server" />
                <asp:HiddenField ID="HTotOtherCost" runat="server" />
                <asp:HiddenField ID="hTotQty" runat="server" />
                <asp:HiddenField ID="HFixed" runat="server" />
                <asp:HiddenField ID="HFCPcs" runat="server" />
                <asp:HiddenField ID="HOrdQty" runat="server" />
                <asp:HiddenField ID="HShipqty" runat="server" />
                <asp:HiddenField ID="HdataChk" runat="server" Value="0" />
                <asp:HiddenField ID="HPer" runat="server" />
                <asp:HiddenField ID="Hprod" runat="server" />
            </div>
        </td>

    </tr>


</table>
<asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/images/printerImage.jpg"
    Height="25px" Width="25px" OnClientClick="javascript:window.print();" CssClass="myButtons" Visible="False" />
&nbsp;
        <asp:ImageButton ID="ImageButton2" runat="server" ImageUrl="~/images/excel_icon.jpg"
            Height="22px" Width="22px" CssClass="myButtons" OnClick="ImageButton2_Click" Visible="False" />
