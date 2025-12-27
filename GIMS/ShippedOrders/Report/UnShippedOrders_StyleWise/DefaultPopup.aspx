<%@ Page Language="C#" AutoEventWireup="True" Inherits="Production_Order_Qty_Graph_StyleWiseUnshippedOrders_Default" CodeFile="DefaultPopup.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml" moznomarginboxes="" mozdisallowselectionprint="">
<head runat="server">
    <title></title>

    <script src="/JS/CommnUserControl/jquery-1.7.2.js"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>
    <script src="/JS/CommnUserControl/CommonControl.js"></script>
    <link href="/JS/CommnUserControl/CommonClass.css" rel="stylesheet" />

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

        .none {
            display: none;
        }

        .rounded1 {
            display: inline;
            margin: 0 auto;
            height: 100%;
            width: 100%;
        }

        .image-cropper1 {
            width: 180px;
            height: 140px;
            position: relative;
            overflow: hidden;
            -webkit-border-radius: 10%;
            border: 1px solid #ccc;
        }

    </style>
    <script>
        function MouseOver(id, e) {
            $("#ImageHandle").html('');
            var src = $('#ImageID-' + id).attr('href');
            $("#ImageHandle").append("<div align='center' style='background-color: white; position:absolute' id='DivShow' class='image-cropper1'>"
                + "<a onclick='OpenImage(" + id + ")' href='javascript:void(0)'><img id='Scontent-" + id + "' align='center'  src='" + src + "' class='rounded1' /></a></div>")
            var o = {
                left: e.pageX + 10,
                top: e.pageY - 10
            };
            $("#ImageHandle").fadeIn("slow").offset(o);
        }
        function MouseOut(id) {
            $("#ImageHandle").fadeOut("slow")
        }
        function OpenImage(id) {
            // var src = $('#Scontent-' + id).attr('src');
            var src = $('#ImageID-' + id).attr('href');
            window.open(src, 'popup_window', 'width=600,height=500,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
            $("#ImageHandle").fadeOut("slow")
            return;
        }

    </script>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
        <div>
            <div id="ImageHandle" style="display: none; position: absolute; width: 180px; height: 140px"></div>
            <asp:Panel ID="Panel1" runat="server">
                <table>
                    <tr>
                        <td>
                            <span style="font-size: 22px; font-family: Calibri; font-weight: bold">
                                <asp:Label ID="lbl_HeaderAddress" runat="server" Text=""></asp:Label></span>
                            <br />
                            <span style="font-size: 13px; font-style: italic; font-family: Calibri;">
                                <asp:Label ID="Label1" runat="server" Text=""></asp:Label></span>
                            <br />
                            <asp:Label ID="lbl_Head" runat="server" Text="" Font-Names="Arial" Font-Size="Medium" Font-Bold="true"></asp:Label>
                        </td>
                        <td style="text-align: right; padding-right: 5px">

                            <asp:ImageButton ID="img_Print" runat="server" Width="30px" Height="30px"
                                AlternateText="Print" CssClass="myButtons"
                                ImageAlign="Middle" ImageUrl="~/images/Print.jpg" ToolTip="Print" OnClientClick="return PrintPanel();" />

                            <asp:ImageButton ID="img_Excel" runat="server" Width="30px" Height="30px"
                                AlternateText="Print" CssClass="myButtons"
                                ImageAlign="Middle" ImageUrl="~/images/Excel.png" ToolTip="Print" OnClientClick="return Excel();" />
                            <br />
                            <br />
                            <asp:Label ID="lblDate" runat="server" Text="" Font-Names="Arial" Font-Size="Small" Font-Bold="true"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <div id="dvReport">
                                <asp:Literal ID="Literal1" runat="server"></asp:Literal>
                            </div>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <script type="text/javascript">

                function PrintPanel() {
                    var lbl_Header = document.getElementById('<%=lbl_HeaderAddress.ClientID%>')
                    var panel = document.getElementById("<%=Panel1.ClientID %>");
                    var printWindow = window.open('', '', 'height=650,width=1200,scrollbars=1');
                    printWindow.document.write('<html><head><title></title>');
                    printWindow.document.write('</head><body >');
                    printWindow.document.write(panel.innerHTML);
                    printWindow.document.write('</body></html>');
                    printWindow.document.close();
                    setTimeout(function () {
                        printWindow.print();
                    }, 500);
                    setTimeout(function () {
                        printWindow.close();
                    }, 500);
                    return false;
                }

                function Excel() {
                    var lbl_Header = document.getElementById('<%=lbl_HeaderAddress.ClientID%>')
                    //var panel = document.getElementById("<%=Panel1.ClientID %>").innerHTML;

                    // var panel = document.getElementById('dvReport').html();

                    var panel = document.getElementById("dvReport").innerHTML

                    // alert(panel);

                    var uri = 'data:application/vnd.ms-excel;base64,'
                    , template = '<html xmlns:o="urn:schemas-microsoft-com:office:office" xmlns:x="urn:schemas-microsoft-com:office:excel" xmlns="http://www.w3.org/TR/REC-html40"><head><!--[if gte mso 9]><xml><x:ExcelWorkbook><x:ExcelWorksheets><x:ExcelWorksheet><x:Name>{worksheet}</x:Name><x:WorksheetOptions><x:DisplayGridlines/></x:WorksheetOptions></x:ExcelWorksheet></x:ExcelWorksheets></x:ExcelWorkbook></xml><![endif]--></head><body><table>{table}</table></body></html>'
                    , base64 = function (s) { return window.btoa(unescape(encodeURIComponent(s))) }
                    , format = function (s, c) { return s.replace(/{(\w+)}/g, function (m, p) { return c[p]; }) }

                    var ctx = { worksheet: "Data" || 'Worksheet', table: panel }
                    window.location.href = uri + base64(format(template, ctx))

                }

            </script>
        </div>
    </form>
</body>
</html>
