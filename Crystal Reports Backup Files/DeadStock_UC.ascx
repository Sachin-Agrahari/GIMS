<%@ Control Language="C#" AutoEventWireup="true" Inherits="Production_Report_DeadStock_DeadStock_UC" Codebehind="DeadStock_UC.ascx.cs" %>
<%@ Register Src="../../../ReportHeader/ReportHeader_UC.ascx" TagName="ReportHeader_UC" TagPrefix="uc1" %>

<script type="text/javascript">
    function PrintPanel() {
        var panel = document.getElementById("<%=Panel1.ClientID %>");
        var printWindow = window.open('', '', 'height=650,width=1000,scrollbars=1');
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

<style type="text/css">
    @media screen {
        .myButtons {
            visibility: visible;       
        }
    }

    @media print {
        .myButtons {
            visibility: hidden;
            display:none;
        }
    }
</style>


<asp:Panel ID="Panel1" runat="server">
    <table>
        <tr>
            <td style="text-align: right">
                <asp:ImageButton ID="ImageButton2" runat="server" CssClass="myButtons" Height="25px" ImageUrl="~/images/printerImage.jpg"
                    OnClientClick="return PrintPanel();" Width="25px" />
            </td>
        </tr>

        <tr>
            <td>
                <uc1:ReportHeader_UC ID="ReportHeader_UC1" runat="server" />
            </td>
        </tr>
        <tr>
            <td>
                <asp:Literal ID="Literal1" runat="server"></asp:Literal>
            </td>
        </tr>

    </table>
</asp:Panel>
