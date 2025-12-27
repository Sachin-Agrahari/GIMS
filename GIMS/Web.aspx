<%@ Page Language="C#" AutoEventWireup="true" Inherits="Default4" EnableEventValidation="false" CodeBehind="Web.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>


    <script type="text/javascript">

        function PrintPanel() {

            var panel = document.getElementById("<%=Panel1.ClientID %>");
            var printWindow = window.open('', '', 'height=650,width=1200,scrollbars=1');
            printWindow.document.write('<html><head>');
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

        function OutMail() {
            var printWindow = window.open('Email/OutLook.aspx', 'a', 'height=650,width=1200,scrollbars=1');
            // printWindow.close();
            // window.open("Email/OutLook.aspx");
        }
    </script>

    <link href="TandAapproval/css/WebResource_006.css" rel="stylesheet" />

    <link href="TandAapproval/css/NewStyle.css" rel="stylesheet" />


    <style type="text/css">
        .myButtons {
        }
    </style>

</head>
<body>
    <form id="form1" runat="server">

        <table>
            <tr>
                <td style="text-align: right; padding-right: 5px">

                    <%--    <asp:ImageButton ID="img_mail" runat="server" Width="26px" Height="26px" AlternateText="Print" CssClass="myButtons"
                                ImageAlign="Middle" ImageUrl="~/images/mail.jpg" ToolTip="Print" OnClientClick="return OutMail();" />
                    --%>
                    <img alt="Mail" src="images/mail.png" width="26px" height="26px" class="myButtons" align="Middle" style="display: none" onclick="OutMail();" />

                    <asp:ImageButton ID="img_Print" runat="server" Width="26px" Height="26px" AlternateText="Print" CssClass="myButtons"
                        ImageAlign="Middle" ImageUrl="~/images/Print.jpg" ToolTip="Print" OnClientClick="return PrintPanel();" />

                </td>
            </tr>
            <tr>
                <td>
                    <asp:Panel ID="Panel1" runat="server">
                        <asp:Literal ID="Ltrhtm" runat="server"></asp:Literal>

                    </asp:Panel>
                    <br />
                    
                    <table style="width: 100%;border:thin;" border="1" >
                        <tr>
                            <td style="font-weight:bold;" >Notification Type</td>
                            <td>:</td>
                            <td>Monitor Alert Notification</td>
                        </tr>
                        <tr>
                            <td>Monitor Name</td>
                            <td>:</td>
                            <td>&nbsp;</td>
                        </tr>
                        <tr>
                            <td>IP Address/DNS Name</td>
                            <td>:</td>
                            <td>&nbsp;</td>
                        </tr>
                        <tr>
                            <td>Alert Name</td>
                            <td>:</td>
                            <td>&nbsp;</td>
                        </tr>
                        <tr>
                            <td>Alert Message</td>
                            <td>:</td>
                            <td>Status has entered into Unreachable state with value [Down] </td>
                        </tr>
                        <tr>
                            <td>Alert Triggered Time</td>
                            <td>:</td>
                            <td>&nbsp;</td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>


    </form>
</body>
</html>
