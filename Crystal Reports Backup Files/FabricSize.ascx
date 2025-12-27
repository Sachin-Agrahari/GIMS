<%@ Control Language="C#" AutoEventWireup="true" Inherits="TandAapproval_FabricSize" Codebehind="FabricSize.ascx.cs" %>
<%@ Register TagPrefix="asp" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

<link href="css/NewStyle.css" rel="stylesheet" type="text/css" />
<style type="text/css">
    .style8
    {
        border: 1px solid black;
    }
    .style10
    {
        border: 1px solid black;
        text-align: center;
    }
    .style11
    {
        border: 1px solid black;
        padding-right: 5px;
    }
    .info
    {
        font-weight: 700;
        padding-right: 5px;
    }
    .th
    {
    	 padding-right: 5px;      
    }
</style>

<table runat="server" style="width: 70%; background-color:White" 
    id="ProductWrapper" border="0" cellpadding="2"
    cellspacing="0">
    <tr>
        <td syle="text-align: center;">
            <span class='title'>EDP No:</span>
            <asp:Label CssClass="title" ID="LblEDPNo" runat="server"></asp:Label>
           
        </td>
        <td syle="text-align: center;" style="text-align: right">
                <asp:Button ID="Btn_CloseBreakUp" runat="server" Text="X" padding="6px 10px"
                Font-Size="10px" onclick="Btn_Close_Click" BackColor="Transparent" 
                BorderStyle="None" style="font-weight: 700; font-size: small" />
           
        </td>
    </tr>
    <tr>
        <td colspan="2">    
         <hr />
            <table 
                style="width: 72%; font-family: Vrinda; font-size: small; padding-right: 50px;
                padding-left: 2px; text-align: right; border: 1px solid black; border-collapse: collapse;">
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
                    <td class="style11">
                        <asp:TextBox ID="lblP1" runat="server" Width="52px"></asp:TextBox>
                    </td>
                    <td class="style11">
                        <asp:TextBox ID="lblP2" runat="server" Width="52px"></asp:TextBox>
                    </td>
                    <td class="style11">
                        <asp:TextBox ID="lblP3" runat="server" Width="52px"></asp:TextBox>
                    </td>
                    <td class="style11">
                        <asp:TextBox ID="lblP4" runat="server" Width="52px"></asp:TextBox>
                    </td>
                    <td class="style11">
                        <asp:TextBox ID="lblP5" runat="server" Width="52px"></asp:TextBox>
                    </td>
                    <td class="style11" id="P6" runat="server">
                        <asp:TextBox ID="lblP6" runat="server" Width="52px"></asp:TextBox>
                    </td>
                    <td class="style11" id="P7" runat="server">
                        <asp:TextBox ID="lblP7" runat="server" Width="52px"></asp:TextBox>
                    </td>
                    <td class="style11" id="P8" runat="server">
                        <asp:TextBox ID="lblP8" runat="server" Width="52px"></asp:TextBox>
                    </td>
                    <td class="style11" id="P9" runat="server">
                        <asp:TextBox ID="lblP9" runat="server" Width="52px"></asp:TextBox>
                    </td>
                    <td class="style11" id="P10" runat="server">
                        <asp:TextBox ID="lblP10" runat="server" Width="52px"></asp:TextBox>
                    </td>
                    <td class="style11" id="P11" runat="server">
                        <asp:TextBox ID="lblP11" runat="server" Width="52px"></asp:TextBox>
                    </td>
                    <td class="style11" id="P12" runat="server">
                        <asp:TextBox ID="lblP12" runat="server" Width="52px"></asp:TextBox>
                    </td>
                    <td class="style11" id="P13" runat="server">
                        <asp:TextBox ID="lblP13" runat="server" Width="52px"></asp:TextBox>
                    </td>
                    <td class="style11" id="P14" runat="server">
                        <asp:TextBox ID="lblP14" runat="server" Width="52px"></asp:TextBox>
                    </td>
                    <td class="style11" id="P15" runat="server">
                        <asp:TextBox ID="lblP15" runat="server" Width="52px"></asp:TextBox>
                    </td>
                </tr>
            </table>
        </td>
    </tr>
</table>
