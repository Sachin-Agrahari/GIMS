<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="TandAapproval_StyleFabAccSummaryDetails" Codebehind="StyleFabAccSummaryDetails.aspx.cs" %>

<%@ Register Src="StyleFabric_AccSummaryStatus.ascx" TagName="StyleFabric_AccSummaryStatus" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <table style="width: 80%">
        <tr>
            <td style="width: 20%">Buyer :
                        <asp:DropDownList ID="ddBuyer" runat="server" Width="100px" CssClass="input-box-new" AutoPostBack="True" OnSelectedIndexChanged="ddBuyer_SelectedIndexChanged"></asp:DropDownList>
            </td>
            <td style="width: 20%">Brand : 
                        <asp:DropDownList ID="ddBrand" runat="server" Width="100px" CssClass="input-box-new" AutoPostBack="True" OnSelectedIndexChanged="ddBrand_SelectedIndexChanged"></asp:DropDownList>
            </td>
            <td style="width: 20%">Style : 
                        <asp:DropDownList ID="ddStyle" runat="server" Width="100px" CssClass="input-box-new" AutoPostBack="True" OnSelectedIndexChanged="ddStyle_SelectedIndexChanged"></asp:DropDownList>
            </td>
            <td style="width: 20%">Key Number : 
                        <asp:DropDownList ID="ddKeyNumber" runat="server" Width="100px" CssClass="input-box-new"></asp:DropDownList>
            </td>
            <td style="width: 10%">
                <asp:Button ID="btnShow" runat="server" Text="Show" OnClick="btnShow_Click" />
            </td>
            <td style="width: 10%">
                <asp:Button ID="btnSave" runat="server" Text="Save" OnClick="btnSave_Click " />
            </td>
        </tr>
    </table>
    <br />
    <br />
    <div>
        <uc1:StyleFabric_AccSummaryStatus ID="StyleFabric_AccSummaryStatus1" runat="server" />
    </div>
    <br />
    <br />
</asp:Content>

