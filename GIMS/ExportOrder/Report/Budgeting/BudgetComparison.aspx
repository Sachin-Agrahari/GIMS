<%@ Page Language="C#" AutoEventWireup="true" Inherits="ExportOrder_Report_Budgeting_BudgetComparison" CodeBehind="BudgetComparison.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script src="/JS/CommnUserControl/jquery-1.7.2.js"></script>
    <script src="../../../JS/MasterPage/MasterPage-3.1.js?v=0.1"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>
    <script src="/JS/CommnUserControl/CommonControl.js"></script>
    <link href="/JS/CommnUserControl/CommonClass.css" rel="stylesheet" />

    <style>
        @media print {
            .pagebreak {
                clear: both;
                page-break-before: always;
            }
        }
    </style>
    <script type="text/javascript">
        $(document).ready(function () {
            $("#btnPrint").click(function () {
                var panel = document.getElementById("dv_ReportPrint");
                var body = panel.innerHTML;

                var printWindow = window.open('', '', 'height=650,width=1200,scrollbars=1');
                printWindow.document.write('<html xmlns="http://www.w3.org/1999/xhtml" moznomarginboxes="" mozdisallowselectionprint=""><body>');
                printWindow.document.write(' <style> @page    {   size:  auto;      margin: 3mm;  }');
                printWindow.document.write('.table { font: normal 11px Arial, Helvetica, sans-serif;border-collapse: collapse;font-size: 12px;font-family: Calibri;}.table ');
                printWindow.document.write('td {padding-left: 3px;padding-right: 3px;}');
                printWindow.document.write('.btnNew {');
                printWindow.document.write('font: bold 11px Arial, Helvetica, sans-serif;');
                printWindow.document.write('color: #FFFFFF;');
                printWindow.document.write('text-align: center;');
                printWindow.document.write('width: 75px;');
                printWindow.document.write('height: 25px; cursor: pointer;');
                printWindow.document.write(' background: url(/images/btn1.png);');
                printWindow.document.write('}');
                printWindow.document.write('.anchertag {        text-decoration: none;color: black;}');
                printWindow.document.write('@media print {  .pagebreak {  clear: both;  page-break-before: always;}     a[href] {  text-decoration: none;color: black;}    }');
                printWindow.document.write('</style>');
         
                printWindow.document.write('<br/><br/>' + body);
                printWindow.document.write('</body></html>');
                printWindow.document.close();

                printWindow.print();
            });
        });



    </script>
</head>
<body>
    <form id="form1" runat="server">
        <center>
    <div id="dvCost" runat="server" style="width:790px;text-align:left;padding-left:70px;" visible="false">
        <b>Costing Report :  </b>
      <%--  <asp:RadioButton runat="server" ID="rdOrderQty" GroupName ="JobWorkCost" Checked="true" Text="OrderQty" > </asp:RadioButton>
        <asp:RadioButton runat="server" GroupName ="JobWorkCost" ID="rdShippedQty" Text="Shipped Qty" > </asp:RadioButton>
        <asp:RadioButton runat="server" GroupName ="JobWorkCost" ID="rdProducedQty" Text="Produced Qty" > </asp:RadioButton>--%>
        <asp:RadioButton runat="server" ID="rdStyleWise" GroupName ="JobWorkCost" Checked="true" Text="Style Wise" > </asp:RadioButton>
        <asp:RadioButton runat="server" ID="rdFRStyleWise" GroupName ="JobWorkCost"  Text="FR Style Wise"  > </asp:RadioButton>
      <%--        <asp:RadioButtonList ID="rdoPriceRange" runat="server" RepeatLayout="Flow">
        <asp:ListItem Value="1">OrderQty</asp:ListItem>
        <asp:ListItem Value="0">Produced Qty</asp:ListItem>
      </asp:RadioButtonList>--%>
            
        <asp:Button ID="btnView" runat="server" Text="Execute" CssClass="btnNew" OnClick="btnView_Click" />
        <input type="button" id="btnPrint" class="btnNew" value="Print" />
    </div>
            <br />
             <input type="button" id="btnSendMail" value="Send Mail"  onclick="setHtmlcontentSession()" class="btn" style="background-color:skyblue; color:white;"/>
    <div style="width:100%;" id="dv_ReportPrint">
       
        <asp:Literal ID="ltrReport" runat="server" />
    </div>
            </center>

     
    </form>


</body>
</html>
