<%@ Page Language="C#" AutoEventWireup="true" Inherits="Purchase_BreakupPage" Codebehind="BreakupPage.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Richa Group</title>
    <link href="css/main.css" rel="stylesheet" type="text/css" />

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

            function isNumberKey(evt) {
                var charCode = (evt.which) ? evt.which : event.keyCode
                if (charCode > 31 && (charCode < 48 || charCode > 57))
                    return false;


                return true;
            }

            function checkValues(sender, args) {
                evt = (evt) ? evt : window.event;
                var charCode = (evt.which) ? evt.which : evt.keyCode;
                if (charCode > 31 && (charCode < 48 || charCode > 57)) {
                    return false;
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

            function GetSelectedNames() {

                var txtgrid = document.getElementById('<%= GV_PODateReviseFab.ClientID%>')
                var txttot = grid.getElementById('TxtQty');
                var amount = 0 * 1;

                for (i = 0; i < txttot.length; i++) {
                    amount = parseFloat(amount) + parseFloat(txttot);
                }

                alert(amount);
            }


        </script>
    </telerik:RadCodeBlock>

    <style type="text/css">
        .loading {
            background-color: #eeeefd;
            height: 100%;
            width: 100%;
            text-align: center;
        }

            .loading img {
                margin-top: 120px;
            }

        .col1 {
            float: left;
            width: 140px;
            margin: 4px 0px 4px 0px;
            padding: 4px 5px 4px 0px;
            height: 14px;
        }
        .DisplayB{
            display:none;
        }
        .col2 {
            float: left;
            width: 280px;
            margin: 4px 0px 4px 0px;
            padding: 4px 0px 4px 0px;
            height: 14px;
        }

        .rcbHeader ul,
        .rcbFooter ul, .rcbItem ul, .rcbHovered ul, .rcbDisabled ul {
            width: 100%;
            display: inline-block;
            margin: 0;
            padding: 0;
            list-style-type: none;
        }

        .multipleRowsColumns .rcbItem, .multipleRowsColumns .rcbHovered {
            float: left;
            margin: 0 1px;
            min-height: 13px;
            overflow: hidden;
            padding: 2px 19px 2px 6px;
            width: 125px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <table width="420" border="0" cellspacing="0" cellpadding="0" align="center">
                <tr>
                    <td>
                        <telerik:RadScriptManager ID="RadScriptManager1" runat="server">
                        </telerik:RadScriptManager>
                    </td>
                </tr>

                <tr>
                    <td>
                        <asp:ValidationSummary ID="ValidationSummary1" runat="server" ValidationGroup="validRevise"
                            ShowMessageBox="True" ShowSummary="False" />
                    </td>
                </tr>
                <tr>
                    <td>&nbsp;
                    </td>

                </tr>
                <tr>
                    <td><span style="font-size: small">PO No-:</span>
                        <asp:Label ID="LblPoNo" runat="server" Font-Size="Small"></asp:Label></td>
                </tr>
                <tr>
                    <td><span style="font-size: small">Item Name-:</span>
                        <asp:Label ID="LblItmName" runat="server" Font-Size="Small"></asp:Label></td>
                </tr>
                <tr>
                    <td><span style="font-size: small">Ordered Qty-:</span>
                       &nbsp;&nbsp; &nbsp;<asp:Label ID="LblOQty" runat="server" Font-Size="Small" ></asp:Label></td>
                </tr>
                
                  <tr>
                    <td><span style="font-size: small">Allocated Qty-:</span>&nbsp;&nbsp;  <asp:Label ID="LblAllocated" runat="server" Font-Size="Small" ></asp:Label></td>
                </tr>

                 <tr>
                    <td><span style="font-size: small">Balance Qty-:</span>
                         &nbsp; &nbsp; <asp:Label ID="LblRemainQty" runat="server" Font-Size="Small" ></asp:Label></td>
                </tr>
                <tr>
                    <td><span style="font-size: small">Minimum Date-:</span>
                         <asp:Label ID="LblMinDate" runat="server" Font-Size="Small" ></asp:Label></td>
                </tr>

                <tr>
                    <td style="text-align: right">
                        <asp:Button ID="BtnShow" runat="server" OnClick="Button1_Click" Text="Show" Visible="false" />
                        <%--<asp:Button ID="BtnSubmit" runat="server" Text="Submit" OnClick="BtnSubmit_Click" OnClientClick="GetSelectedNames();" /></td>--%>
                        <asp:Button ID="BtnSubmit" runat="server" Text="Submit" OnClick="BtnSubmit_Click"  />
                        <asp:Button ID="BtnClose" runat="server" Text="Close"  OnClientClick="CloseAndRebindFab(this);" />
                    </td>
                </tr>
                <tr>
                    <td colspan="4">

                        <telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="GV_PODateReviseFab"
                            runat="server" GridLines="None" Width="420px"
                            Skin="Office2007" AutoGenerateColumns="False" AllowSorting="True" PageSize="15"
                            AllowAutomaticUpdates="False" PagerStyle-Position="Top" MasterTableView-CommandItemDisplay="None"
                            AllowPaging="false" ShowFooter="true"
                            AllowFilteringByColumn="True" AllowCustomPaging="true" OnItemCommand="GV_PODateReviseFab_ItemCommand" OnItemDataBound="GV_PODateReviseFab_ItemDataBound">
                            <PagerStyle Mode="NextPrevAndNumeric" Visible="false" />

                            <FilterMenu Skin="Office2007" EnableTheming="True">
                                <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                            </FilterMenu>

                            <HeaderContextMenu EnableTheming="True">
                                <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                            </HeaderContextMenu>
                            <GroupingSettings CaseSensitive="False"></GroupingSettings>

                            <MasterTableView AutoGenerateColumns="False" CommandItemDisplay="Top">
                                <RowIndicatorColumn>
                                    <HeaderStyle Width="20px"></HeaderStyle>
                                </RowIndicatorColumn>

                                <ExpandCollapseColumn>
                                    <HeaderStyle Width="20px"></HeaderStyle>
                                </ExpandCollapseColumn>
                                <Columns>

                                    <telerik:GridTemplateColumn HeaderText="Breakup Date" AllowFiltering="false">
                                        <HeaderStyle Wrap="true" />
                                        <ItemStyle Width="6%" />
                                        <ItemTemplate>
                                            <telerik:RadDatePicker ID="BreakupDates" runat="server" Skin="Office2007" Width="70px" Height="13px" Font-Size="10px"
                                                DatePopupButton-Visible="false"
                                                DbSelectedDate='<%# Eval("Del_Date") %>'>
                                                <DateInput ReadOnly="true" DateFormat="dd-MMM-yyyy" ClientEvents-OnFocus="Popup" ID="DI_ReviseDt" runat="server"
                                                    DisplayDateFormat="dd-MMM-yyyy"
                                                    DbSelectedDate='<%# Eval("Del_Date") %>' />

                                            </telerik:RadDatePicker>

                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <div style="float: right">
                                                <asp:Label ID="LblLabel" runat="server" Text="Total"></asp:Label>
                                            </div>
                                        </FooterTemplate>

                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn HeaderText="Breakup Qty" AllowFiltering="false">
                                        <ItemStyle Width="1%" />
                                        <ItemTemplate>
                                            <asp:TextBox ID="TxtQty" runat="server" Text='<%# Eval("Qty") %>' Style="text-align: right; width: 98%" onkeypress="return onlyNumbers(event)" MaxLength="5"></asp:TextBox>
                                            <asp:HiddenField ID="HID" runat="server" Value ='<%# Eval("Id") %>' />
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <div style="float: right">
                                                <asp:Label ID="LblTotQty" runat="server"></asp:Label>
                                            </div>
                                        </FooterTemplate>

                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn HeaderText="Delete" AllowFiltering="false">
                                        <ItemStyle Width="1%" />
                                        <ItemTemplate>
                                            <asp:ImageButton ID="BtnDelete" runat="server" OnCommand="BtnDelete_Command" AlternateText="Delete" Height="25px" Width="25px" ImageUrl="~/images/Delete.png" />
                                            <%-- <asp:Button ID="BtnDelete1" runat="server" Text="Delete" OnCommand="BtnDelete_Command" ></asp:Button>--%>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                </Columns>

                            </MasterTableView>

                        </telerik:RadGrid>
                    </td>
                </tr>

            </table>
        </div>
    </form>
</body>
</html>
