<%@ Control Language="C#" AutoEventWireup="true" Inherits="Style_Creation" Codebehind="Style_Creation.ascx.cs" %>


<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>


<%--<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>--%>
<style type="text/css">
    .Tbl {
        border: 3px #becbcb solid;
        -webkit-border-radius: 10px;
        -moz-border-radius: 10px;
        border-radius: 10px;
        -moz-box-shadow: 0px -6px 11px 2px #888888;
        -webkit-box-shadow: 0px -6px 11px 2px #888888;
        box-shadow: 0px -6px 11px 2px #888888;
        display: normal;
        width: 500px;
        padding-left: 1px;
    }

    .Button {
        font-family: Calibri;
        font-size: 12px;
        color: white;
        font-weight: bold;
        height: 30px;
        width: 70px;
        background-color: gray;
        border-radius: 10px;
    }
</style>

<style type="text/css">
    .divWaiting {
        position: absolute;
        background-color: #bdb9b9;
        z-index: 2147483647 !important;
        opacity: 0.8;
        overflow: hidden;
        text-align: center;
        top: 0;
        left: 0;
        height: 125%;
        width: 100%;
        padding-top: 20%;
    }

    .auto-style1 {
    }

    .auto-style2 {
        width: 25px;
    }

    .auto-style3 {
        width: 138px;
        height: 45px;
    }

    .auto-style4 {
        height: 45px;
    }
</style>


<table border="1" cellspacing="0" cellpadding="0" bordercolor="#7e7e7e" style="font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse; height: 360px;width: 500px;" >
 <%--   <tr>
        <td class="auto-style1">&nbsp;</td>
        <td colspan="2">&nbsp;</td>
        <td></td>

    </tr>--%>


    <tr>
        <td style="padding-left: 5px" class="auto-style1">Buyer
        </td>
        <td colspan="2">
            <div style="width: 150px; padding-left: 5px; padding-right: 5px">
                <telerik:RadComboBox ID="RCBuyer" runat="server" Skin="Office2007" AutoPostBack="true" OnSelectedIndexChanged="RCBuyer_SelectedIndexChanged">
                </telerik:RadComboBox>
            </div>
        </td>
        <td rowspan="3" style="text-align: center;padding-top:2px">
            <asp:Image ID="ImgSamp" runat="server" Height="110px" Width="120px" AlternateText="Sketch" ToolTip="Sketch" />
            &nbsp;</td>

    </tr>

    <tr>
        <td style="padding-left: 5px" class="auto-style1">Style Number
        </td>
        <td colspan="2">
            <div style="width: 150px; padding-left: 5px; padding-right: 5px">
                <telerik:RadComboBox ID="RCStyle" runat="server" Skin="Office2007" AllowCustomText="true" AutoPostBack="true" OnSelectedIndexChanged="RCStyle_SelectedIndexChanged">
                </telerik:RadComboBox>
            </div>
        </td>

    </tr>
    <tr>
        <td style="padding-left: 5px" class="auto-style1">Style Description
        </td>
        <td colspan="2">
            <div style="width: 148px; padding-left: 5px; padding-right: 10px">
                <telerik:RadTextBox ID="RTStyleDesc" runat="server" Width="150px"></telerik:RadTextBox>
            </div>
        </td>

    </tr>

    <tr>
        <td style="padding-left: 5px" class="auto-style3">Style Design
        </td>
        <td colspan="2" class="auto-style4">
            <div style="width: 148px; padding-left: 5px; padding-right: 10px">
                <telerik:RadTextBox ID="RTStyledesign" runat="server" Width="150px"></telerik:RadTextBox>
            </div>
        </td>

        <td style="text-align: center">
            <asp:FileUpload ID="FileUploadControl2" runat="server" Width="80px" />
            <asp:Button ID="BtnImg2" runat="server" Text="Set" OnClick="BtnImg2_Click" Height="23px" />
        </td>

    </tr>

    <tr style="height: 40px">
        <td style="padding-left: 5px" class="auto-style1">Style Alias
        </td>
        <td colspan="2">
            <div style="width: 148px; padding-left: 5px; padding-right: 10px">
                <telerik:RadTextBox ID="RTStyleAlias" runat="server" Width="150px"></telerik:RadTextBox>
            </div>
        </td>
        <td rowspan="3" style="text-align: center">
            <asp:Image ID="ImgProd" runat="server" Height="110px" Width="120px" AlternateText="Garments Sketch" ToolTip="Garments Sketch"/>
            </td>
    </tr>


    <tr style="height: 40px">
        <td style="padding-left: 5px" class="auto-style1">Style Category / PCD Days&nbsp;
        </td>
        <td style="width: 120px; padding-left: 5px; padding-right: 5px">

            <div style="width: 120px;">
                <telerik:RadComboBox ID="RcStyleCategory" runat="server" Skin="Office2007">
                </telerik:RadComboBox>
            </div>

        </td>
        <td class="auto-style2">
            <div style="width: 25px;">
                <telerik:RadTextBox ID="RTDays" runat="server" Width="20px" Style="text-align: right; padding-right: 2px"></telerik:RadTextBox>
            </div>

        </td>

    </tr>

    <tr style="height: 40px">
        <td style="padding-left: 5px" class="auto-style1">Group Name
        </td>
        <td colspan="2">
            <div style="width: 150px; padding-left: 5px; padding-right: 5px">
                <telerik:RadComboBox ID="RCGroupName" runat="server" Skin="Office2007">
                </telerik:RadComboBox>
            </div>
        </td>

    </tr>

    <tr style="height: 40px">
        <td style="padding-left: 5px" class="auto-style1">Sampling Merchant
        </td>
        <td colspan="2">
            <div style="width: 150px; padding-left: 5px; padding-right: 5px">
                <telerik:RadComboBox ID="RCSMerchant" runat="server" Skin="Office2007">
                </telerik:RadComboBox>
            </div>
        </td>
        <td style="text-align: center">

            <asp:FileUpload ID="FileUploadControl" runat="server" Width="80px" />
            <asp:Button ID="BtnOk1" runat="server" Text="Set" OnClick="BtnOk1_Click" Height="23px" />


        </td>

    </tr>

    <tr style="height: 40px">
        <td style="padding-left: 5px" class="auto-style1">Production Merchant
        </td>
        <td colspan="2">
            <div style="width: 150px; padding-left: 5px; padding-right: 5px">
                <telerik:RadComboBox ID="RcPmerchant" runat="server" Skin="Office2007">
                </telerik:RadComboBox>

              <%--    <asp:DropDownList ID="RcPmerchant" runat="server" Skin="Office2007">
                </asp:DropDownList>--%>
            </div>
        </td>
        <td style="text-align: right; padding-right: 2px">

            <asp:Button ID="BtnSave" runat="server" Text="Save" OnClick="BtnSave_Click" CssClass="Button" Visible="false" />


        </td>

    </tr>


</table>

