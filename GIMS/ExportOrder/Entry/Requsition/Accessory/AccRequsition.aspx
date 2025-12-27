<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true"
    Inherits="ExportOrder_Entry_Requsition_Accessory_AccRequsition" MaintainScrollPositionOnPostback="true" Codebehind="AccRequsition.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style type="text/css">
        .ddCss {
            width: 135px;
            height: 22px;
            font-size: 13px;
            font-family: Calibri;
            text-align: left;
            padding-left: 1px;
            border-radius: 3px;
            box-shadow: 1px 1px 5px #CCC;
            border: 1px solid #CCC;
            padding-bottom: 4px;
        }



        .txtCss {
            width: 130px;
            font-size: 13px;
            font-family: Calibri;
            text-align: left;
            padding-left: 2px;
            height: 22px;
            border-radius: 4px;
            box-shadow: 1px 1px 5px #CCC;
            border: 1px solid #CCC;
        }

        .WaterMarkCss {
            width: 130px;
            font-size: 13px;
            font-family: Calibri;
            text-align: left;
            padding-left: 2px;
            height: 22px;
            border-radius: 4px;
            box-shadow: 1px 1px 5px #CCC;
            border: 1px solid #CCC;
            color: #908b8b;
            font-style: italic;
        }

        .PnlCss {
            border: 3px #becbcb solid;
            -webkit-border-radius: 10px;
            -moz-border-radius: 10px;
            border-radius: 10px;
            -moz-box-shadow: 0px -6px 11px 2px #888888;
            -webkit-box-shadow: 0px -6px 11px 2px #888888;
            box-shadow: 0px -4px 7px 1px #888888;
            display: normal;
        }

        .DivCss {
            width: 1070px;
            height: 35px;
            -webkit-border-radius: 4px;
            -moz-border-radius: 4px;
            border-radius: 8px;
            background-color: #bcdefa;
            text-align: left;
            font-family: Calibri;
            vertical-align: middle;
            font-weight: bold;
            font-size: 18px;
            z-index: 80px;
        }

        .FwdBtnCss {
            font: bold 11px Arial, Helvetica, sans-serif;
            color: #FFFFFF;
            text-align: center;
            width: 233px;
            height: 40px;
            cursor: pointer;
            border: none;
            border-bottom-right-radius: 90px;
            border-top-right-radius: 90px;
            background: url(../../../../images/btn1.png) 0px 0px no-repeat;
        }


        .FwdBtnCss_Disable {
            font: bold 11px Arial, Helvetica, sans-serif;
            color: #FFFFFF;
            text-align: center;
            width: 133px;
            height: 40px;
            cursor: pointer;
            border: none;
            border-bottom-right-radius: 90px;
            border-top-right-radius: 90px;
            background: url(../../../../images/btn_Disable.png) 0px 0px no-repeat;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <br />
    <table width="1070">
        <tr>
            <td style="text-align: left; font-family: Calibri; font-weight: bold; font-size: 18px">Requsition </td>
        </tr>
        <tr>
            <td>
                <hr />
            </td>
        </tr>
    </table>

    <asp:UpdatePanel runat="server" ID="update2">

        <ContentTemplate>
            <table width="1070px">
                <tr>
                    <td style="text-align: left; float: left; font-family: Calibri; vertical-align: top" valign="top">
                        <asp:Panel ID="Panel1" runat="server" CssClass="PnlCss">
                            <table>
                                <tr>
                                    <td style="width: 155px; font-weight: bold">Buyer</td>
                                </tr>
                                <tr>
                                    <td style="width: 155px; float: left">
                                        <asp:TextBox ID="txt_Buyer" runat="server" CssClass="txtCss" AutoPostBack="true" OnTextChanged="txt_Buyer_TextChanged" Width="150px"></asp:TextBox>
                                        <asp:TextBoxWatermarkExtender ID="WaterMark_Buyer" runat="server" WatermarkText="Search by Buyer" TargetControlID="txt_Buyer" WatermarkCssClass="WaterMarkCss"></asp:TextBoxWatermarkExtender>

                                        <asp:Panel ID="Panel6" runat="server" ScrollBars="Auto" Height="150px">
                                            <asp:CheckBoxList ID="cb_Buyer" runat="server" AutoPostBack="true"
                                                OnSelectedIndexChanged="cb_Buyer_SelectedIndexChanged">
                                            </asp:CheckBoxList>
                                        </asp:Panel>
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                    </td>

                    <td style="text-align: left; float: left; font-family: Calibri; vertical-align: top" valign="top">
                        <asp:Panel ID="Panel4" runat="server" CssClass="PnlCss">
                            <table>
                                <tr>
                                    <td style="width: 130px; font-weight: bold">Style No</td>
                                </tr>
                                <tr id="tr_Style" runat="server">

                                    <td style="width: 130px">
                                        <asp:TextBox ID="txt_Style" runat="server" CssClass="txtCss" OnTextChanged="txt_Style_TextChanged" AutoPostBack="true"></asp:TextBox>
                                        <asp:TextBoxWatermarkExtender ID="watermark_Style" runat="server" WatermarkText="Search by Style" TargetControlID="txt_Style" WatermarkCssClass="WaterMarkCss"></asp:TextBoxWatermarkExtender>

                                        <asp:Panel ID="pnl_Style" runat="server" ScrollBars="Auto" Height="150px">
                                            <asp:CheckBoxList ID="cb_Style" runat="server" AutoPostBack="true" OnSelectedIndexChanged="cb_Style_SelectedIndexChanged"></asp:CheckBoxList>
                                        </asp:Panel>
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                    </td>

                    <td style="text-align: left; float: left; font-family: Calibri; vertical-align: top" valign="top">
                        <asp:Panel ID="Panel2" runat="server" CssClass="PnlCss">
                            <table id="td_KeyNumber" runat="server" style="height: 100%">
                                <tr>
                                    <td style="width: 130px; font-weight: bold">Key Number</td>
                                </tr>
                                <tr>

                                    <td style="width: 130px">
                                        <asp:TextBox ID="txt_KeyNumber" runat="server" CssClass="txtCss" AutoPostBack="true" OnTextChanged="txt_KeyNumber_TextChanged"></asp:TextBox>
                                        <asp:TextBoxWatermarkExtender ID="WaterMark_KeyNumber" runat="server" WatermarkText="Search by Key Number" TargetControlID="txt_KeyNumber" WatermarkCssClass="WaterMarkCss"></asp:TextBoxWatermarkExtender>

                                        <asp:Panel ID="pnl_Key_Number" runat="server" ScrollBars="Auto" Height="150px">
                                            <asp:CheckBoxList ID="cb_KeyNumber" runat="server" AutoPostBack="true" OnSelectedIndexChanged="cb_KeyNumber_SelectedIndexChanged"></asp:CheckBoxList>
                                        </asp:Panel>
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                    </td>
                    <td style="text-align: left; float: left; font-family: Calibri; vertical-align: top" valign="top">
                        <asp:Panel ID="Panel7" runat="server" CssClass="PnlCss">
                            <table id="Table1" runat="server" style="height: 100%">
                                <tr>
                                    <td style="width: 130px; font-weight: bold">EDP Number</td>
                                </tr>
                                <tr>

                                    <td style="width: 130px">
                                        <asp:TextBox ID="txt_EDPNumber" runat="server" CssClass="txtCss" AutoPostBack="true" OnTextChanged="txt_EDPNumber_TextChanged"></asp:TextBox>
                                        <asp:TextBoxWatermarkExtender ID="WaterMark_EDPNumber" runat="server" WatermarkText="Search by EDP Number" TargetControlID="txt_EDPNumber" WatermarkCssClass="WaterMarkCss"></asp:TextBoxWatermarkExtender>

                                        <asp:Panel ID="Panel8" runat="server" ScrollBars="Auto" Height="150px">
                                            <asp:CheckBoxList ID="cb_EDPNumber" runat="server" AutoPostBack="true" OnSelectedIndexChanged="cb_EDPNumber_SelectedIndexChanged"></asp:CheckBoxList>
                                        </asp:Panel>
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                    </td>
                    <td style="text-align: left; float: left; font-family: Calibri; vertical-align: top" valign="top">
                        <asp:Panel ID="Panel11" runat="server" CssClass="PnlCss">
                            <table id="Table4" runat="server" style="height: 100%">
                                <tr>
                                    <td style="width: 130px; font-weight: bold">Color</td>
                                </tr>
                                <tr>

                                    <td style="width: 130px">
                                        <asp:TextBox ID="txt_Color" runat="server" CssClass="txtCss" AutoPostBack="true" OnTextChanged="txt_Color_TextChanged"></asp:TextBox>
                                        <asp:TextBoxWatermarkExtender ID="WaterMark_Color" runat="server" WatermarkText="Search by Color" TargetControlID="txt_Color" WatermarkCssClass="WaterMarkCss"></asp:TextBoxWatermarkExtender>

                                        <asp:Panel ID="Panel12" runat="server" ScrollBars="Auto" Height="150px">
                                            <asp:CheckBoxList ID="cb_Color" runat="server" AutoPostBack="true" OnSelectedIndexChanged="cb_Color_SelectedIndexChanged"></asp:CheckBoxList>
                                        </asp:Panel>
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                    </td>
                    <td style="text-align: left; float: left; font-family: Calibri; vertical-align: top" valign="top">
                        <asp:Panel ID="Panel9" runat="server" CssClass="PnlCss">
                            <table id="Table3" runat="server" style="height: 100%">
                                <tr>
                                    <td style="width: 130px; font-weight: bold">Print</td>
                                </tr>
                                <tr>

                                    <td style="width: 130px">
                                        <asp:TextBox ID="txt_Print" runat="server" CssClass="txtCss" AutoPostBack="true" OnTextChanged="txt_Print_TextChanged"></asp:TextBox>
                                        <asp:TextBoxWatermarkExtender ID="WaterMark_Print" runat="server" WatermarkText="Search by Print" TargetControlID="txt_Print" WatermarkCssClass="WaterMarkCss"></asp:TextBoxWatermarkExtender>

                                        <asp:Panel ID="Panel10" runat="server" ScrollBars="Auto" Height="150px">
                                            <asp:CheckBoxList ID="cb_Print" runat="server" AutoPostBack="true" OnSelectedIndexChanged="cb_Print_SelectedIndexChanged"></asp:CheckBoxList>
                                        </asp:Panel>
                                    </td>
                                </tr>


                            </table>
                        </asp:Panel>
                    </td>

                    <td style="text-align: left; float: left; font-family: Calibri; vertical-align: top" valign="top">
                        <asp:Panel ID="Panel3" runat="server" CssClass="PnlCss" Width="130px">
                            <table id="Table2" runat="server" style="height: 100%" width="130px">
                                <tr>
                                    <td style="width: 130px; font-weight: bold">Requsition</td>
                                </tr>
                                <tr>

                                    <td style="width: 130px">
                                        <asp:Panel ID="Panel5" runat="server" ScrollBars="Auto" Height="175px">
                                            <asp:Literal ID="ltr_ReqNoList" runat="server"></asp:Literal>
                                        </asp:Panel>
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                    </td>


                </tr>
            </table>


            <table width="1070px" style="font-family: Arial, Helvetica, sans-serif; font-size: small; border: 1px">
                <tr>
                    <td style="float: left">
                        <table>
                            <tr>
                                <td>
                                    <asp:CheckBoxList ID="chkBox_Key_StyleWise" runat="server" RepeatDirection="Horizontal">
                                        <asp:ListItem Text="KeyWise" Value="1" Selected="True"></asp:ListItem>
                                        <asp:ListItem Text="StyleWise" Value="2"></asp:ListItem>
                                    </asp:CheckBoxList></td>

                            </tr>
                        </table>
                    </td>
                    <td style="float: right">
                        <table width="100%">
                            <tr>
                                <td style="font-weight: bold">Req. No. :</td>
                                <td>
                                    <asp:Label ID="lbl_ReqNo" runat="server" Text="PL14-143264"></asp:Label></td>
                                <td>&nbsp;</td>
                                <td style="font-weight: bold">Del. Date :</td>
                                <td>
                                    <asp:Label ID="lbl_DeliveryDate" runat="server" Text="16-Dec-2014"></asp:Label></td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <telerik:RadGrid ID="RadGrid_Req" runat="server" Skin="Office2007" AutoGenerateColumns="false">
                            <MasterTableView>

                                <Columns>
                                    <telerik:GridTemplateColumn HeaderText="Accessory">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_Accessory" runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderText="Type">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_Type" runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderText="Size">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_Size" runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderText="Colour">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_Colour" runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderText="Total Required">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_TotalRequired" runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderText="Req. Already">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_ReqAlready" runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderText="Req. To be Made">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_ReqToBeMade" runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderText="Current Requistion">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_CurrentRequisition" runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderText="Required Qty">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_RequiredQty" runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderText="Extra %">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_ExtraPercentage" runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderText="Extra Qty">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_ExtraQty" runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderText="Process">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_Process" runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderText="Style">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_Style" runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                </Columns>
                            </MasterTableView>


                        </telerik:RadGrid>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

