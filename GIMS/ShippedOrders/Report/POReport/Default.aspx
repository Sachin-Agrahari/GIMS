<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="True" Inherits="ShippedOrders_Report_POReport_Default" Codebehind="Default.aspx.cs" %>

<%@ Register Src="../../../TandAapproval/Controls/PO_Status.ascx" TagName="PO_Status" TagPrefix="uc2" %>
<%@ Register Src="FillterWebControl.ascx" TagName="FillterWebControl" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <table style="width: 1200px">
        <tr>
            <td>
                <uc1:FillterWebControl ID="FillterWebControl1" runat="server" />
            </td>
        </tr>
        <tr>
            <td>
                <uc2:PO_Status ID="PO_Status1" runat="server" />
            </td>
        </tr>
    </table>


</asp:Content>

