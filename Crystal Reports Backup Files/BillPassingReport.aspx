<%@ Page Language="C#" AutoEventWireup="true" Inherits="ExportOrder_UpDation_Invoice_Detail_BillPassingReport" Codebehind="BillPassingReport.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style>
        .ts_Class {
            font-size: 12px;
            font-family: Arial;
            color: #000000;
            font-weight: 700;
        }

        .ts_Class2 {
            font-family: Arial;
            font-size: 12px;
        }
    </style>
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
            <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/images/printerImage.jpg" ImageAlign="Right"
                Height="25px" Width="25px" ToolTip="Print" OnClientClick="javascript:window.print();" CssClass="myButtons" />
        </div>
        <div>
            <asp:Literal runat="server" ID="LiteralBillReport"></asp:Literal>
           
        </div>
    </form>
</body>
</html>
