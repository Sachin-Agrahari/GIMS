<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="Production_IE_Manpower_Costing_1Default" Codebehind="1Default.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<%@ Register Src="../Linking_Controls/Costing_Links.ascx" TagName="Costing_Links" TagPrefix="uc1" %>
<%@ Register Src="IE_ManPowerCosting.ascx" TagName="IE_ManPowerCosting" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script type="text/javascript">
        function printDiv(divID) {
            //Get the HTML of div
            var divElements = document.getElementById(divID).innerHTML;
            var printWindow = window.open('', '', 'height=600,width=800,scrollbars=1');
            printWindow.document.write('<html><head><title></title></head><body>' + divElements + '</body></html>');
            printWindow.document.close();

            setTimeout(function () {
                printWindow.print();
            }, 500);
            setTimeout(function () {
                printWindow.close();
            }, 500);

        }
    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <table style="width: 90%">
        <tr>
            <td colspan="2">
                <uc1:Costing_Links ID="Costing_Links1" runat="server" Visible="false" />
            </td>
        </tr>
        <tr>
            <td></td>
            <td></td>
        </tr>
        <tr>
            <td colspan="2">
                <table style="width: 70%">
                    <tr>
                        <td>Premises</td>
                        <td>:</td>
                        <td>
                            <asp:DropDownList ID="ddl_Premises" runat="server" Width="90px">
                                <asp:ListItem Text="All" Value="All"></asp:ListItem>
                            </asp:DropDownList></td>
                        <td>From Date</td>
                        <td>:</td>
                        <td>
                            <asp:TextBox ID="RadDatePicker1" runat="server" Width="90px" Height="13px" Font-Size="10px"></asp:TextBox>
                            <asp:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="RadDatePicker1" Format="dd-MMM-yyyy"></asp:CalendarExtender>
                            <%--
                            <telerik:RadDatePicker ID="RadDatePicker1" runat="server"
                                Skin="Office2007" Width="120px" Height="13px" Font-Size="10px"
                                DatePopupButton-Visible="true">
                                <DateInput ReadOnly="true" DateFormat="dd-MMM-yyyy" ID="DateInput1" runat="server" DisplayDateFormat="dd-MMM-yyyy" />
                            </telerik:RadDatePicker>--%>
                        </td>
                        <td>To Date</td>
                        <td>:</td>
                        <td>
                            <asp:TextBox ID="RadDatePicker2" runat="server" Width="90px" Height="13px" Font-Size="10px"></asp:TextBox>
                            <asp:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="RadDatePicker2" Format="dd-MMM-yyyy"></asp:CalendarExtender>

                            <%--     <telerik:RadDatePicker ID="RadDatePicker2" runat="server"
                                Skin="Office2007" Width="120px" Height="13px" Font-Size="10px"
                                DatePopupButton-Visible="true">
                                <DateInput ReadOnly="true" DateFormat="dd-MMM-yyyy" ID="DateInput2" runat="server" DisplayDateFormat="dd-MMM-yyyy" />
                            </telerik:RadDatePicker>--%>
                        </td>
                        <td>
                            <asp:DropDownList ID="ddl_Department" runat="server"  Width="90px">
                                <asp:ListItem Text="All" Value="All"></asp:ListItem>
                                <asp:ListItem Text="Cutting" Value="Cutting"></asp:ListItem>
                                <asp:ListItem Text="Sewing" Value="Sewing"></asp:ListItem>
                                <asp:ListItem Text="Embroidery" Value="Embroidery"></asp:ListItem>
                                <asp:ListItem Text="Finishing" Value="Finishing"></asp:ListItem>
                                <asp:ListItem Text="Washing" Value="Washing"></asp:ListItem>
                                <asp:ListItem Text="Packing" Value="Packing"></asp:ListItem>
                            </asp:DropDownList>

<%--                            <asp:ListBox ID="ddl_Department" runat="server"  Width="90px" SelectionMode="Multiple" >
                              <asp:ListItem Text="test1"></asp:ListItem>
                              <asp:ListItem Text="test2"></asp:ListItem>
                              <asp:ListItem Text="test3"></asp:ListItem>
                            </asp:ListBox>--%>


                        </td>
                        <td>
                            <asp:DropDownList ID="ddl_ReportType" runat="server" Width="90px">
                                <asp:ListItem Text="Detail" Value="1"></asp:ListItem>
                                <asp:ListItem Text="Summary" Value="2"></asp:ListItem>
                            </asp:DropDownList></td>
                        <td>
                            <asp:Button ID="btn_View" runat="server" Text="View" OnClick="btn_View_Click" CssClass="button" />&nbsp;
                            <asp:Button ID="btn_Excel" runat="server" Text="Excel" OnClick="btn_Excel_Click" CssClass="button" />

                        </td>
                        <td>
                            <img src="/images/printerImage.jpg" style="height: 25px; width: 25px;" onclick="printpage('div1');" />
                            <asp:ImageButton ID="ImageButton4" runat="server" ImageUrl="~/images/printerImage.jpg"
                                Height="25px" Width="25px" OnClientClick="javascript:printpage('Prod_Manpoer');" Visible="false" CssClass="myButtons" /></td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <div id="div1">
                    <uc2:IE_ManPowerCosting ID="IE_ManPowerCosting1" runat="server" />
                </div>
            </td>
        </tr>

    </table>
</asp:Content>

