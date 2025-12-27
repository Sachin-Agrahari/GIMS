<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="Production_StyleWise_Costing_Default" Codebehind="Default.aspx.cs" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../Linking_Controls/Costing_Links.ascx" TagName="Costing_Links" TagPrefix="uc1" %>
<%@ Register Src="StyleWiseCosting_Rep.ascx" TagName="StyleWiseCosting_Rep" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <script type="text/javascript">
        function PrintPanel() {
            var panel = document.getElementById("<%=Panel1.ClientID %>");
            var printWindow = window.open('', '', 'height=600,width=800,scrollbars=1');
            printWindow.document.write('<html><head><title>DIV Contents</title>');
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

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <table style="width: 90%">
        <tr>
            <td colspan="2">

                <uc1:Costing_Links ID="Costing_Links1" runat="server" Visible="False" />

            </td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td></td>
        </tr>
        <tr>
            <td colspan="2">
                <table style="width: 50%">
                    <tr>
                        <td>Premises</td>
                        <td>:</td>
                        <td>
                            <asp:DropDownList ID="ddl_Premises" runat="server">
                                <asp:ListItem Text="All" Value="All"></asp:ListItem>
                            </asp:DropDownList></td>
                        <td>Date</td>
                        <td>:</td>
                        <td>
                        <%--    <telerik:RadDatePicker ID="PDate" runat="server"
                                Skin="Office2007" Width="90px" Height="13px" Font-Size="10px"
                                DatePopupButton-Visible="true">
                                <DateInput ReadOnly="true" DateFormat="dd-MMM-yyyy" ID="PDIDate" runat="server" DisplayDateFormat="dd-MMM-yyyy" />
                            </telerik:RadDatePicker>--%>
                              <asp:TextBox ID="PDate" runat="server" Width="90px" Height="13px" Font-Size="10px" ></asp:TextBox>
                            <asp:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="PDate" Format="dd-MMM-yyyy" ></asp:CalendarExtender>

                        </td>
                        <td>Department</td>
                        <td>:</td>
                        <td>
                            <asp:DropDownList ID="DDLDept" runat="server" Width="80px" Font-Names="Calibri" CssClass="Office2007"></asp:DropDownList></td>

                        <td>
                            <asp:Button ID="Btn_View" runat="server" Text="View" OnClick="Btn_View_Click" CssClass="button" /></td>
                        <td>
                            <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/images/printerImage.jpg"
                                Height="25px" Width="25px" OnClientClick="return PrintPanel();" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td colspan="2" style="text-align: center; padding-left: 200px">
                <asp:Panel ID="Panel1" runat="server">
                    <uc2:StyleWiseCosting_Rep ID="StyleWiseCosting_Rep1" runat="server" />
                </asp:Panel>
            </td>
        </tr>

    </table>
</asp:Content>

