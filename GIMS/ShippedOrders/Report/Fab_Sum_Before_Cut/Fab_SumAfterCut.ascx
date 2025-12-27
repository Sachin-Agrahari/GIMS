<%@ Control Language="C#" AutoEventWireup="True" Inherits="ShippedOrders_Report_Fab_Sum_Before_Cut_Fab_SumAfterCut" Codebehind="Fab_SumAfterCut.ascx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../../../ExportOrder/Report/FabricProdAvgDetail/FabricProdAvgDet.ascx" TagName="FabricProdAvgDet" TagPrefix="uc1" %>

<style type="text/css">
    p.MsoNormal {
        margin-bottom: .0001pt;
        font-size: 12.0pt;
        font-family: "Times New Roman","serif";
        margin-left: 0cm;
        margin-right: 0cm;
        margin-top: 0cm;
    }

    .modalBackground {
        background-color: dimgrey;
        filter: alpha(opacity=50);
        opacity: 0.7;
    }
</style>
<script type="text/javascript">
 function PrintPanel() {
        var panel = document.getElementById("<%=Panel1.ClientID %>");
        var printWindow = window.open('', '', 'height=600,width=1200,scrollbars=1');
        printWindow.document.write('<html><head><title>Final Fabric Report</title>');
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


  <span style="float: right; padding-right: 10px">
                <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="../../../images/printerImage.jpg"
                    Height="25px" Width="25px" OnClientClick="return PrintPanel();"  CssClass="myButtons" /></span>

<asp:Panel ID="Panel1" runat="server" >
        <asp:Literal ID="LtrFab_Summary" runat="server"></asp:Literal>
</asp:Panel>
