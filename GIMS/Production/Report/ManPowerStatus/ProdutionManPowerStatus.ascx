<%@ Control Language="C#" AutoEventWireup="true" Inherits="TandAapproval_Controls_ProdutionManPowerStatus" Codebehind="ProdutionManPowerStatus.ascx.cs" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>


<style type="text/css">
    .BorderStyle {
        background-color: #FFFFFF;
        width: 400px;
        height: 150px;
        border: 3px solid #0DA9D0;
        border-radius: 12px;
        padding: 0;
    }

    .modalBackground {
        background-color: Gray;
        filter: alpha(opacity=70);
        opacity: 0.7;
    }

    .None {
        display: none;
    }

    .auto-style1 {
        height: 19px;
    }

    .auto-style2 {
        float: right;
        height: 19px;
    }

    .Dropdown {
        font-family: Calibri;
        font-size: 12px;
        width: 100px;
    }

    .divWaiting {
        position: absolute;
        background-color: #bdb9b9;
        z-index: 2147483647 !important;
        opacity: 0.8;
        overflow: hidden;
        text-align: center;
        top: 0;
        left: 0;
        height: 100%;
        width: 100%;
        padding-top: 20%;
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

<%--<asp:UpdateProgress ID="UpdateProgress1" DisplayAfter="10"
    runat="server" AssociatedUpdatePanelID="update1">
    <ProgressTemplate>
        <div class="divWaiting">
            <asp:Image ID="imgWait" runat="server"
                ImageAlign="Middle" ImageUrl="~/TandAapproval/images/loading123.gif" />
        </div>
    </ProgressTemplate>
</asp:UpdateProgress>--%>
<asp:UpdatePanel ID="update1" runat="server" UpdateMode="Conditional">
    <ContentTemplate>

        <table style="width: 100%">
            <tr>

                <td style="text-align: center; font-family: Calibri; font-size: 20px; font-weight: bold;" colspan="3">
                    <asp:Label ID="lbl_PremiseName" runat="server" />
                    ( 
            <asp:Label ID="lbl_Permises" runat="server" />) 
                </td>
            </tr>
            <tr>
                <td colspan="3" style="text-align: center; font-family: Calibri; font-size: 15px; vertical-align: bottom; text-decoration: underline; font-weight: bold;">Man Power Status With Man & Mc. Ratio 

                </td>
            </tr>
            <tr>
                <td style="text-align: left; font-family: Calibri; font-size: smaller; vertical-align: bottom"><strong>Date</strong> :
            <asp:Label ID="lbl_Date" runat="server" />
                </td>
                <td style="text-align: left; font-family: Calibri; font-size: smaller; vertical-align: bottom">Shift:
            <asp:DropDownList ID="DDLShift" runat="server" CssClass="Dropdown" OnSelectedIndexChanged="DDLShift_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>

                </td>
                <td style="text-align: right; font-family: Calibri; font-size: smaller; vertical-align: bottom"><strong>Department </strong>:
            <asp:Label ID="lbl_Dept" runat="server" />
                    <asp:Label ID="lbl_Style" runat="server" Visible="false" />
                    <asp:Label ID="lbl_LineNo" runat="server" Visible="false" />
                    <asp:HiddenField ID="hd_Lineno" runat="server" />
                    &nbsp;&nbsp;
            <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/images/printerImage.jpg" ImageAlign="Bottom"
                Height="25px" Width="25px" ToolTip="Print" OnClientClick="javascript:window.print();" CssClass="myButtons" />

                </td>
            </tr>
            <tr>
                <td colspan="3">
                    <telerik:RadGrid ID="gv_Prod_ManPower" runat="server" Skin="Office2007" HeaderStyle-HorizontalAlign="Left" AllowSorting="false" ShowHeader="false" ItemStyle-BorderWidth="1px" ItemStyle-BorderStyle="Solid"
                        ItemStyle-HorizontalAlign="Left" HeaderStyle-Font-Bold="true" OnColumnCreated="gv_Prod_ManPower_ColumnCreated" OnItemDataBound="gv_Prod_ManPower_ItemDataBound" OnItemCommand="gv_Prod_ManPower_ItemCommand">
                    </telerik:RadGrid>

                    <table id="tbl_NoRecords" runat="server" style="border: thin solid #000000; width: 100%; background-color: #C0C0C0;" visible="false">
                        <tr>
                            <td style="text-align: left; font-family: Calibri; font-size: medium; vertical-align: bottom; font-weight: bold">No Records Found.</td>
                        </tr>
                    </table>

                </td>
            </tr>
            <tr>
                <td></td>
                <td></td>
                <td style="float: right; font-family: Calibri; font-size: smaller;display:none; border: 1" id="td_3" runat="server">
                    <table>
                        <tr>
                            <td rowspan="4">Summary   &nbsp; &nbsp;</td>

                            <td>Cost (Per PCS.)</td>
                            <td style="float: right; font-family: Calibri; text-align: right">
                                <asp:Label ID="lbl_CosrPErPCS" runat="server" Text="0"></asp:Label></td>
                        </tr>
                        <tr>

                            <td>Addl. Fixed Cost (Per PCS.)</td>
                            <td style="float: right; font-family: Calibri; text-align: right">
                                <asp:Label ID="lbl_FixedCostPerPCS" runat="server" Text="0"></asp:Label></td>
                        </tr>
                        <tr>

                            <td>Total Cost (Per PCS.)</td>
                            <td style="float: right; font-family: Calibri; text-align: right">
                                <asp:Label ID="lbl_TotalCostPerPCS" runat="server" Text="0"></asp:Label></td>
                        </tr>
                        <tr>

                            <td class="auto-style1">Total Manpower</td>
                            <td style="font-family: Calibri; text-align: right" class="auto-style2">
                                <asp:Label ID="lblTotalManPower" runat="server" Text="0"></asp:Label></td>
                        </tr>
                    </table>
                </td>
            </tr>

        </table>


        <asp:Button ID="Button1" runat="server" Text="Button" CssClass="None" />
        <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server" PopupControlID="Panel_StylePer" BackgroundCssClass="modalBackground" TargetControlID="Button1" CancelControlID="image_CloseSettings"></asp:ModalPopupExtender>

        <asp:Panel ID="Panel_StylePer" runat="server" Width="370px" Style="display: none" ScrollBars="Auto">
            <span style="padding-right: 15px; float: right">
                <asp:ImageButton ID="image_CloseSettings" runat="server" Width="15px" Height="20px" ImageUrl="~/TandAapproval/images/ClosebuttonImage.jpg" /></span>
            <br />
            <telerik:RadGrid ID="RadGrid_StylePer" runat="server" Skin="Office2007" Width="360px" AutoGenerateColumns="false">
                <MasterTableView>
                    <Columns>
                        <telerik:GridBoundColumn HeaderText="Line" DataField="Line_no"></telerik:GridBoundColumn>
                        <telerik:GridBoundColumn HeaderText="Style" DataField="StyleNo"></telerik:GridBoundColumn>
                        <telerik:GridBoundColumn HeaderText="Qty" DataField="ProdQty"></telerik:GridBoundColumn>
                        <telerik:GridBoundColumn HeaderText="Percentage" DataField="Time_Percent"></telerik:GridBoundColumn>
                    </Columns>
                </MasterTableView>
            </telerik:RadGrid>
        </asp:Panel>

    </ContentTemplate>
</asp:UpdatePanel>

