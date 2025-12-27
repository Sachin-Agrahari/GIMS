<%@ Page Language="C#" AutoEventWireup="true" Inherits="ExportOrder_Report_BOM_Default_MatReq" Codebehind="Default_MatReq.aspx.cs" %>

<%@ Register Src="Material_RequirementUC.ascx" TagName="Material_RequirementUC" TagPrefix="uc1" %>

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


<script type="text/javascript">
    function PrintPanel() {
        var panel = document.getElementById("<%=PnlMatrequirement.ClientID %>");
        var printWindow = window.open('', '', 'height=650,width=820,scrollbars=1');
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
</script>



<body>
    <form id="form1" runat="server">
        <div>
            <asp:ScriptManager ID="ScriptManager1" runat="server">
            </asp:ScriptManager>


            <asp:Panel ID="PnlMatrequirement" runat="server">


                <table style="width: 100%">
                    <tr>
                        <td style="width: 400px; text-align: center">
                            <h3>Material Requirement </h3>
                        </td>
                        <td style="width: 50px; text-align: right">

                            <asp:ImageButton ID="ImageButton2" runat="server" CssClass="myButtons" Height="25px" ImageUrl="~/images/printerImage.jpg"
                                OnClientClick="return PrintPanel();" Width="25px" />
                        </td>
                    </tr>
                </table>

                <uc1:Material_RequirementUC ID="Material_RequirementUC1" runat="server" />
            </asp:Panel>

        </div>
    </form>
</body>
</html>
