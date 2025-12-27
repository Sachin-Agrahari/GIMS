<%@ Page Language="C#" AutoEventWireup="true" Inherits="ExportOrder_Report_Budgeting_BudgetComparison" CodeFile="BudgetComparison.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script src="/JS/CommnUserControl/jquery-1.7.2.js"></script>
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
</head>
<body>
    <form id="form1" runat="server">
        <center>
    <div id="dvCost" runat="server" style="width:790px;text-align:left;padding-left:70px;">
        Production Cost Based On:  <asp:RadioButton runat="server" ID="rdOrderQty" GroupName ="JobWorkCost" Checked="true" Text="OrderQty" > </asp:RadioButton>
        <asp:RadioButton runat="server" GroupName ="JobWorkCost" ID="rdShippedQty" Text="Shipped Qty" > </asp:RadioButton>
        <asp:RadioButton runat="server" GroupName ="JobWorkCost" ID="rdProducedQty" Text="Produced Qty" > </asp:RadioButton>

<%--        <asp:RadioButtonList ID="rdoPriceRange" runat="server" RepeatLayout="Flow">
    <asp:ListItem Value="1">OrderQty</asp:ListItem>
    <asp:ListItem Value="0">Produced Qty</asp:ListItem>
</asp:RadioButtonList>--%>

        <asp:Button ID="btnView" runat="server" Text="Execute" OnClick="btnView_Click" />
    </div>
            <br />
    <div style="width:790px;">
        <asp:Literal ID="ltrReport" runat="server" />
    </div>
            </center>
    </form>
</body>
</html>
