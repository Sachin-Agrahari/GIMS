<%@ Control Language="C#" AutoEventWireup="true" Inherits="ExportOrder_UpDation_IEStyleSMVUpdation_StyleSMV" Codebehind="StyleSMV.ascx.cs" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

 <telerik:RadCodeBlock ID="RadCodeBlock1" runat="server">
        <script type="text/javascript">
            function CloseAndRebind(args) {
                //alert(GetRadWindow());
                GetRadWindow().BrowserWindow.refreshGrid(args);
                GetRadWindow().close();
            }
            function CloseAndRebindFab(args) {
                //alert(GetRadWindow());
                GetRadWindow().BrowserWindow.refreshGridFab(args);
                GetRadWindow().close();
            }

            function GetRadWindow() {
                var oWindow = null;
                if (window.radWindow) oWindow = window.radWindow; //Will work in Moz in all cases, including clasic dialog
                else if (window.frameElement.radWindow) oWindow = window.frameElement.radWindow; //IE (and Moz as well)

                return oWindow;
            }

            function CancelEdit() {
                GetRadWindow().close();
            }
            function Popup(sender, args) {
                sender.Owner.showPopup();
            }

            function jsDecimals(e) {

                var evt = (e) ? e : window.event;
                var key = (evt.keyCode) ? evt.keyCode : evt.which;
                if (key != null) {
                    key = parseInt(key, 10);
                    if ((key < 48 || key > 57) && (key < 96 || key > 105)) {
                        if (!jsIsUserFriendlyChar(key, "Decimals")) {
                            return false;
                        }
                    }
                    else {
                        if (evt.shiftKey) {
                            return false;
                        }
                    }
                }
                return true;
            }

            function onlyNumbers(event) {
                var charCode = (event.which) ? event.which : event.keyCode
                if (charCode > 31 && (charCode < 36 || charCode > 57)) {
                    return false;
                }

                return true;
            }


            function ConfirmFinalSave() {

                var r = confirm("Are you sure ? Do you  want Delete row!");
                if (r == true) {
                    return true;
                } else {
                    return false;
                }
            }


        </script>
    </telerik:RadCodeBlock>
    <style type="text/css">
        .txtCss {
            width: 75px;
            font-size: 13px;
            font-family: Calibri;
            text-align: right;
            padding-left: 2px;
            height: 20px;
            border-radius: 4px;
            box-shadow: 1px 1px 5px #CCC;
            border: 1px solid #CCC;
        }

        .DropDown {
            width: 150px;
            font-size: 13px;
            font-family: Calibri;
            height: 20px;
            border-radius: 4px;
            box-shadow: 1px 1px 5px #CCC;
            border: 1px solid #CCC;
        }

        .Button {
            font-family: Calibri;
            font-size: 12px;
            color: white;
            font-weight: bold;
            height: 30px;
            width: 70px;
            background-color: gray;
            border-radius: 6px;
        }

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
    </style>


   <table  border="0" cellspacing="0" cellpadding="0" style="font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse; border: #7e7e7e; border: thin; width:385px" class ="Tbl">                         

                <tr>
                    <td style="text-align:right;padding-right:2px">
                        <asp:DropDownList ID="DDLBuyer" runat="server" CssClass="DropDown" AutoPostBack="true" OnSelectedIndexChanged="DDLBuyer_SelectedIndexChanged" Visible="false">
                        </asp:DropDownList>
                        <asp:DropDownList ID="DDLStyle" runat="server" CssClass="DropDown" TabIndex="1" Visible="false">
                        </asp:DropDownList>
                        <asp:Button ID="BtnSubmit" runat="server" Text=" save " CssClass="Button" OnClick="BtnSubmit_Click" Visible="false" />
                    </td>
                </tr>
                <tr>
                    <td style="border: none">
                        <telerik:RadGrid ID="GVStyle_IE_Target" runat="server" Width="500px" GridLines="Both" Skin="Office2007" AutoGenerateColumns="False" Height="200px" ClientSettings-Scrolling-AllowScroll="true" ClientSettings-Scrolling-UseStaticHeaders="true" ClientSettings-Scrolling-SaveScrollPosition="true" OnItemCommand="GVStyle_IE_Target_ItemCommand">
                            <MasterTableView>
                                <RowIndicatorColumn>
                                    <HeaderStyle Width="20px"></HeaderStyle>
                                </RowIndicatorColumn>

                                <ExpandCollapseColumn>
                                    <HeaderStyle Width="20px"></HeaderStyle>
                                </ExpandCollapseColumn>
                                <Columns>


                                    <telerik:GridTemplateColumn UniqueName="QtyDate" HeaderText="Date" HeaderStyle-Width="80px">
                                        <ItemTemplate>
                                            <%--    <asp:TextBox ID="TxtDate" runat="server" Width="80px" SkinID="Office2007" BorderColor="#99CCFF" Font-Names="Calibri" Font-Size="Small" AutoPostBack="True" BorderStyle="Ridge"></asp:TextBox>
                                <asp:CalendarExtender ID="Cal_DateForm" runat="server" TargetControlID="TxtDate" Format="dd-MMM-yyyy"></asp:CalendarExtender>--%>

                                            <telerik:RadDatePicker ID="RdDate" runat="server" Skin="Office2007" Width="70px" Height="13px" Font-Size="10px"
                                                DatePopupButton-Visible="false"
                                                DbSelectedDate='<%# Eval("Date") %>' TabIndex="2">
                                                <DateInput ReadOnly="true" DateFormat="dd-MMM-yyyy" ClientEvents-OnFocus="Popup" ID="DatePopup" runat="server"
                                                    DisplayDateFormat="dd-MMM-yyyy"
                                                    DbSelectedDate='<%# Eval("Date") %>' />

                                            </telerik:RadDatePicker>


                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="Qty_UP_To" HeaderText="Qty UP To" HeaderStyle-Width="75px">
                                        <ItemTemplate>
                                            <asp:TextBox ID="TxtQtyUPTO" runat="server" CssClass="txtCss" Text='<%# Eval("Qty_Up_To") %>' onkeypress="return onlyNumbers(event)" TabIndex="3" />
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="IE_Target" HeaderText="IE Target" HeaderStyle-Width="75px">
                                        <ItemTemplate>
                                            <asp:TextBox ID="TxtIE_Target" runat="server" CssClass="txtCss" Text='<%# Eval("IE_Target") %>' onkeypress="return onlyNumbers(event)" TabIndex="4" />
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="Insert" HeaderText="Add new" HeaderStyle-Width="75px">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="LnkAdd_New" runat="server" Text=" Add New" CommandName="Add" TabIndex="5"></asp:LinkButton>

                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn UniqueName="Delete" HeaderText="Delete Row" HeaderStyle-Width="75px">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="LnkDelete_Row" runat="server" Text="Delete" CommandName="Delete"  OnClientClick="return ConfirmFinalSave();"></asp:LinkButton>
                                            <asp:HiddenField ID="HRowNumber" runat="server" Value='<%#Eval("Row_number") %>' />
                                            <asp:HiddenField ID="HUniqueiD" runat="server" Value='<%#Eval("ID") %>' />
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>

                                </Columns>
                            </MasterTableView>

                            <FilterMenu EnableTheming="True">
                                <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                            </FilterMenu>

                            <HeaderContextMenu EnableTheming="True">
                                <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                            </HeaderContextMenu>
                        </telerik:RadGrid>
                    </td>
                </tr>
            </table>
