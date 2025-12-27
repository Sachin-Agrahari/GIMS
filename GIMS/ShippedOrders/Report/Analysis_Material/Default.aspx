<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="True" Inherits="ShippedOrders_Report_Analysis_Material_Default" Codebehind="Default.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Src="MaterialAnalysisUC.ascx" TagName="MaterialAnalysisUC" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style type="text/css">
        .TextBox {
            font-family: Calibri;
            font-size: 12px;
            width: 75px;
        }

        .DropDown {
            font-family: Calibri;
            font-size: 12px;
            width: 80px;
        }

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

          .btnExceute {
            font: bold 12px Arial, Helvetica, sans-serif;
            color: #ff0000;
            text-align: center;
            width: 80px;
            height: 30px;
            cursor: pointer;
            background: url(../../../images/btn1.png) 0px 0px no-repeat;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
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

        function ExecuteCall() {
            var BtnExecute = document.getElementById("<%=BtnExecute.ClientID %>");
            BtnExecute.className = "btnExceute";
         }
         function AfterExecute() {
             var BtnExecute = document.getElementById("<%=BtnExecute.ClientID %>");
             BtnExecute.className = "btn";
        }

    </script>


    <div>
        <center>
            <table width="90%">
                <tr>
                    <td style="text-align: left; padding-right: 5px">
                        <strong>Type : </strong>
                    </td>
                    <td style="text-align: left; padding-right: 5px">
                        <asp:DropDownList ID="DDLSchedule" runat="server" CssClass="DropDown" onchange="ExecuteCall();">
                            <asp:ListItem Text="Monthly" Value="1"></asp:ListItem>
                            <asp:ListItem Text="Quarterly" Value="3"></asp:ListItem>
                            <asp:ListItem Text="Half yearly" Value="6"></asp:ListItem>
                            <asp:ListItem Text="Yearly" Value="12"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td style="text-align: left; padding-right: 5px">
                        <strong>Type Of Report : </strong>
                    </td>
                    <td style="text-align: left; padding-right: 5px">
                        <asp:DropDownList ID="DDlReportType" runat="server" CssClass="DropDown" onchange="ExecuteCall();">
                            <asp:ListItem Text="Buyer" Value="1" Selected="True"></asp:ListItem>
                            <asp:ListItem Text="Premises" Value="2"></asp:ListItem>
                            <asp:ListItem Text="Merchant" Value="3">           
                            </asp:ListItem>
                            <asp:ListItem Text="PDMerchant" Value="4"></asp:ListItem>
                        </asp:DropDownList>

                    </td>
                    <td style="text-align: right; padding-right: 5px">


                        &nbsp;</td>
                    <td style="text-align: right; padding-right: 5px">
                        <%--<asp:ImageButton ID="img_Print" runat="server" Width="30px" Height="30px" AlternateText="Print" CssClass="myButtons"
                            ImageAlign="Middle" ImageUrl="~/images/Print.jpg" ToolTip="Print" OnClientClick="return PrintPanel();" />--%>


                        <asp:Button ID="BtnExecute" runat="server" CssClass="btn" OnClick="BtnExecute_Click" Text="Execute" />

                         <asp:Button ID="Button1" runat="server" CssClass="btn" OnClientClick="return PrintPanel();" Text="Print" />
                    </td>
                    <td style="text-align: left; padding-right: 5px">
                         <asp:Button ID="Button2" runat="server" CssClass="btn" OnClick="Button2_Click" Text="Excel" />
                        <%--<asp:ImageButton ID="ImgBtnExport" runat="server" Height="25px" ImageUrl="~/images/excel_icon.jpg" OnClick="ImgBtnExport_Click" Text="Button" Width="25px" />--%>
                    </td>
                </tr>

                <tr>


                    <td style="text-align: left; padding-right: 5px"><strong>From Date:</strong>
                    </td>
                    <td>
                        <asp:TextBox ID="TxtFromDate" runat="server" CssClass="TextBox" BackColor="White" onchange="ExecuteCall();"></asp:TextBox>
                        <asp:CalendarExtender ID="CalendarExtender1" TargetControlID="TxtFromDate" Format="dd-MMM-yyyy" runat="server"></asp:CalendarExtender>

                    </td>

                    <td style="text-align: left; padding-right: 5px"><strong>TO Date:</strong>
                    </td>
                    <td>
                        <asp:TextBox ID="TxtToDate" runat="server" CssClass="TextBox" BackColor="White" onchange="ExecuteCall();"></asp:TextBox>
                        <asp:CalendarExtender ID="CalendarExtender2" TargetControlID="TxtToDate" Format="dd-MMM-yyyy" runat="server"></asp:CalendarExtender>

                    </td>
                    <td style="text-align: left; padding-right: 5px" colspan="3">


                        &nbsp;</table>
            <asp:Panel ID="Panel1" runat="server">
                <uc1:MaterialAnalysisUC ID="MaterialAnalysisUC1" runat="server" />
                <asp:HiddenField ID="HFDate" runat="server" />
                <asp:HiddenField ID="HTdate" runat="server" />
                <asp:HiddenField ID="HKeys" runat="server" />
            </asp:Panel>
        </center>
    </div>

</asp:Content>

