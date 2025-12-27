<%@ Control Language="C#" AutoEventWireup="true" Inherits="TandAapproval_EDPShippedSize" Codebehind="EDPShippedSize.ascx.cs" %>
<link href="css/NewStyle.css" rel="stylesheet" type="text/css" />
<style type="text/css">
    .style8 {
        border: 1px solid black;
    }

    .style10 {
        border: 1px solid black;
    }

    .info {
        font-weight: 700;
        padding-right: 5px;
    }

    .th {
        padding-right: 5px;
    }
</style>
<table runat="server" style="width: 100%; font-family: Calibri" id="ProductWrapper" border="0" cellpadding="2"
    cellspacing="0">
    <tr>
        <td syle="text-align: center;">
            <span class='title'>EDP No:</span>
            <asp:Label CssClass="title" ID="LblEDPNo" runat="server"></asp:Label>
            <hr />

            <table id="tbl" runat="server" style="width: 60%; font-family: Calibri; font-size: small; padding-right: 50px; padding-left: 2px; text-align: right; border: 1px solid black; border-collapse: collapse;">
                <tr class="th">
                    <td style="background-color: #99CCFF" class="style10">
                        <b>Size&nbsp;&nbsp;</b>
                    </td>
                    <td class="style10">
                        <asp:Label ID="lblS1" runat="server" CssClass="th"></asp:Label>
                    </td>
                    <td class="style10">
                        <asp:Label ID="lblS2" runat="server" CssClass="th"></asp:Label>
                    </td>
                    <td class="style10">
                        <asp:Label ID="lblS3" runat="server" CssClass="th"></asp:Label>
                    </td>
                    <td class="style10">
                        <asp:Label ID="lblS4" runat="server" CssClass="th"></asp:Label>
                    </td>
                    <td class="style10">
                        <asp:Label ID="lblS5" runat="server" CssClass="th"></asp:Label>
                    </td>
                    <td class="style10" id="S6" runat="server">
                        <asp:Label ID="lblS6" runat="server" CssClass="th"></asp:Label>
                    </td>
                    <td class="style10" id="S7" runat="server">
                        <asp:Label ID="lblS7" runat="server" CssClass="th"></asp:Label>
                    </td>
                    <td class="style10" id="S8" runat="server">
                        <asp:Label ID="lblS8" runat="server" CssClass="th"></asp:Label>
                    </td>
                    <td class="style10" id="S9" runat="server">
                        <asp:Label ID="lblS9" runat="server" CssClass="th"></asp:Label>
                    </td>
                    <td class="style10" id="S10" runat="server">
                        <asp:Label ID="lblS10" runat="server" CssClass="th"></asp:Label>
                    </td>
                    <td class="style10" id="S11" runat="server">
                        <asp:Label ID="lblS11" runat="server" CssClass="th"></asp:Label>
                    </td>
                    <td class="style10" id="S12" runat="server">
                        <asp:Label ID="lblS12" runat="server" CssClass="th"></asp:Label>
                    </td>
                    <td class="style10" id="S13" runat="server">
                        <asp:Label ID="lblS13" runat="server" CssClass="th"></asp:Label>
                    </td>
                    <td class="style10" id="S14" runat="server">
                        <asp:Label ID="lblS14" runat="server" CssClass="th"></asp:Label>
                    </td>
                    <td class="style10" id="S15" runat="server">
                        <asp:Label ID="lblS15" runat="server" CssClass="th"></asp:Label>
                    </td>
                </tr>
                <tr class="th">
                    <td class="style8">
                        <asp:Label CssClass="info" ID="lblSize_type" runat="server"></asp:Label>
                    </td>
                    <td class="style10">
                        <asp:Label ID="lblP1" runat="server" CssClass="th"></asp:Label>
                    </td>
                    <td class="style10">
                        <asp:Label ID="lblP2" runat="server" CssClass="th"></asp:Label>
                    </td>
                    <td class="style10">
                        <asp:Label ID="lblP3" runat="server" CssClass="th"></asp:Label>
                    </td>
                    <td class="style10">
                        <asp:Label ID="lblP4" runat="server" CssClass="th"></asp:Label>
                    </td>
                    <td class="style10">
                        <asp:Label ID="lblP5" runat="server" CssClass="th"></asp:Label>
                    </td>
                    <td class="style10" id="P6" runat="server">
                        <asp:Label ID="lblP6" runat="server" CssClass="th"></asp:Label>
                    </td>
                    <td class="style10" id="P7" runat="server">
                        <asp:Label ID="lblP7" runat="server" CssClass="th"></asp:Label>
                    </td>
                    <td class="style10" id="P8" runat="server">
                        <asp:Label ID="lblP8" runat="server" CssClass="th"></asp:Label>
                    </td>
                    <td class="style10" id="P9" runat="server">
                        <asp:Label ID="lblP9" runat="server" CssClass="th"></asp:Label>
                    </td>
                    <td class="style10" id="P10" runat="server">
                        <asp:Label ID="lblP10" runat="server" CssClass="th"></asp:Label>
                    </td>
                    <td class="style10" id="P11" runat="server">
                        <asp:Label ID="lblP11" runat="server" CssClass="th"></asp:Label>
                    </td>
                    <td class="style10" id="P12" runat="server">
                        <asp:Label ID="lblP12" runat="server" CssClass="th"></asp:Label>
                    </td>
                    <td class="style10" id="P13" runat="server">
                        <asp:Label ID="lblP13" runat="server" CssClass="th"></asp:Label>
                    </td>
                    <td class="style10" id="P14" runat="server">
                        <asp:Label ID="lblP14" runat="server" CssClass="th"></asp:Label>
                    </td>
                    <td class="style10" id="P15" runat="server">
                        <asp:Label ID="lblP15" runat="server" CssClass="th"></asp:Label>
                    </td>
                </tr>
            </table>

        </td>
    </tr>
</table>
