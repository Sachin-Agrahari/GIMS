<%@ Control Language="C#" AutoEventWireup="true"
    Inherits="TandAapproval_ProductionDetail_UC" Codebehind="ProductionDetailIE.ascx.cs" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Src="~/TandAapproval/Controls/ProdutionManPowerStatus.ascx" TagPrefix="uc1" TagName="ProdutionManPowerStatus" %>

<style type="text/css">
    .styleCL {
        text-align: Left;
        font-family: Raavi;
        font-size: small;
        padding-left: 10px;
    }

    .GridRow {
        font: 12px "segoe ui",arial,sans-serif;
    }
 
    .styleCLR {
        font: normal 11px Arial, Helvetica, sans-serif;
        border-collapse: collapse;
        border: 1px solid #000000;
        padding: 1px;
        color: Black;
        text-align: left;
    }
 
    .loading {
        background-color: #eeeefd;
        height: 100%;
        width: 100%;
        text-align: Left;
    }

        .loading img {
            margin-top: 120px;
            height: 33px;
        }

    .Display {
        display: none;
    }

    .modalBackground {
        background-color: Gray;
    }
</style>
<style type="text/css">
    .style1 {
        border: 1px solid #000000;
        padding: 1px;
    }

    .style2 {
        border: 1px solid #000000;
        padding: 1px;
        color: #000000;
        background-color: #F9F9F9;
    }

    .style15 {
        text-align: Right;
        /*width: 83px;*/
    }

    .div {
        word-spacing: -3px;
        letter-spacing: -3px;
    }

    .span {
        word-spacing: normal;
        letter-spacing: normal;
        display: inline-block;
    }
</style>

<table style="width: 600px">
    <tr>
        <td>

            <asp:Literal ID="Literal1" runat="server"></asp:Literal>
            <asp:HiddenField ID="HTotCost" runat="server" />
            <asp:HiddenField ID="hTotQty" runat="server" />
            <asp:HiddenField ID="HFixed" runat="server" />
            <asp:HiddenField ID="HFCPcs" runat="server" />
            <asp:HiddenField ID="HOrdQty" runat="server" />
            <asp:HiddenField ID="HShipqty" runat="server" />

            <asp:HiddenField ID="HPer" runat="server" />
            <asp:HiddenField ID="Hprod" runat="server" />
        </td>

    </tr>


</table>
