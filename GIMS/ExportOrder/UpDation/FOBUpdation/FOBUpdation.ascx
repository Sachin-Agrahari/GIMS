<%@ Control Language="C#" AutoEventWireup="true" Inherits="ExportOrder_UpDation_FOBUpdation_FOBUpdation" Codebehind="FOBUpdation.ascx.cs" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<script language="JavaScript" type="text/javascript">
    var digitsOnly = /[1234567890]/g;
    var integerOnly = /[0-9\.]/g;
    var alphaOnly = /[A-Za-z]/g;
    var usernameOnly = /[0-9A-Za-z\._-]/g;

    function restrictInput(myfield, e, restrictionType, checkdot) {
        if (!e) var e = window.event
        if (e.keyCode) code = e.keyCode;
        else if (e.which) code = e.which;
        var character = String.fromCharCode(code);

        // if user pressed esc... remove focus from field...
        if (code == 27) { this.blur(); return false; }

        // ignore if the user presses other keys
        // strange because code: 39 is the down key AND ' key...
        // and DEL also equals .
        if (!e.ctrlKey && code != 9 && code != 8 && code != 36 && code != 37 && code != 38 && (code != 39 || (code == 39 && character == "'")) && code != 40) {
            if (character.match(restrictionType)) {
                if (checkdot == "checkdot") {
                    return !isNaN(myfield.value.toString() + character);
                } else {
                    return true;
                }
            } else {
                return false;
            }
        }
        var CBuyerMAxQty = document.getElementById('LblMaxRate').innerHTML;
        alert(CBuyerMAxQty);

    }



</script>

<style>
    .dropdown {
        font: 11px Arial, Helvetica, sans-serif;
    }
</style>


<table>
    <tr><td style="text-align:center"><strong>FOB Rate Updation</strong></td></tr>
    <tr>
        <td>

            <telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="GVFOBUpdattion" runat="server"
                Skin="Office2007" GridLines="None" AutoGenerateColumns="False" AllowSorting="True"
                PageSize="15" Width="1000px" AllowAutomaticUpdates="True" PagerStyle-Position="Bottom"
                AllowPaging="True" AllowFilteringByColumn="true" Style="margin-bottom: 0px; margin-left: 5px" MasterTableView-EditFormSettings-EditColumn-AutoPostBackOnFilter="true"
                EnableViewState="true" OnNeedDataSource="GVFOBUpdattion_NeedDataSource" OnItemDataBound="GVFOBUpdattion_ItemDataBound">

                <PagerStyle Mode="NextPrevAndNumeric" />

                <FilterMenu Skin="Office2007" EnableTheming="True">
                    <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                </FilterMenu>

                <HeaderContextMenu EnableTheming="True">
                    <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                </HeaderContextMenu>
                <MasterTableView AutoGenerateColumns="False" CommandItemDisplay="TopAndBottom">

                    <EditFormSettings>
                        <EditColumn AutoPostBackOnFilter="True"></EditColumn>
                    </EditFormSettings>
                    <CommandItemTemplate>
                        <div>
                            <asp:Button ID="BTN_UpdateGrid" runat="server" Text="UPDATE" Width="78px" padding="6px 10px" Font-Size="10px"
                                OnClick="BTN_UpdateGrid_Click" ValidationGroup="ValidSave" />
                        </div>
                    </CommandItemTemplate>
                    <RowIndicatorColumn>
                        <HeaderStyle Width="20px"></HeaderStyle>
                    </RowIndicatorColumn>

                    <ExpandCollapseColumn>
                        <HeaderStyle Width="20px"></HeaderStyle>
                    </ExpandCollapseColumn>
                    <Columns>
                        <telerik:GridTemplateColumn HeaderText="Select" SortExpression="Select" UniqueName="Select"
                            EditFormColumnIndex="1" AllowFiltering="false">
                            <ItemTemplate>
                                <asp:CheckBox ID="CHK_Select" runat="server" />
                                <telerik:GridCheckBoxColumnEditor ID="chk_Column" runat="server"></telerik:GridCheckBoxColumnEditor>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <%--     <telerik:GridBoundColumn UniqueName="buyer" HeaderText="Buyer" DataField="buyer" FilterControlWidth="45px" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true">
                <ItemStyle Width="10%" />
            </telerik:GridBoundColumn>--%>

                        <telerik:GridTemplateColumn HeaderText="Buyer" AllowFiltering="true" DataField="buyer" ItemStyle-Width="10%" FilterControlWidth="45px" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true">
                            <ItemTemplate>
                                <asp:Label ID="lblBuyer" runat="server" Text='<%# Eval("buyer") %>'></asp:Label>
                                <asp:HiddenField ID="HBuyerID" runat="server" Value='<%# Eval("BuyerID") %>' />

                            </ItemTemplate>
                        </telerik:GridTemplateColumn>



                        <telerik:GridTemplateColumn HeaderText="EDPNO" AllowFiltering="false" Visible="false">
                            <ItemTemplate>
                                <asp:Label ID="lblEDPNO" runat="server" Visible="false" Text='<%# Eval("EDP_NUMBER") %>'></asp:Label>

                            </ItemTemplate>
                        </telerik:GridTemplateColumn>

                        <telerik:GridTemplateColumn HeaderText="KEY NUMBER" AllowFiltering="false" Visible="false">
                            <ItemTemplate>
                                <asp:Label ID="lblKEY_NUMBER" runat="server" Visible="false" Text='<%# Eval("KEY_NUMBER") %>'></asp:Label>

                            </ItemTemplate>
                        </telerik:GridTemplateColumn>

                        <telerik:GridBoundColumn UniqueName="styleNo" HeaderText="style No" DataField="styleNo" FilterControlWidth="45px" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true">
                            <ItemStyle Width="6%" />
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn UniqueName="Order_Rec_Date" HeaderText="Order Date" DataFormatString="{0:dd-MMM-yyyy}" HtmlEncode="false" DataField="Order_Rec_Date" AllowFiltering="false">
                            <ItemStyle Width="8%" />
                        </telerik:GridBoundColumn>

                        <telerik:GridBoundColumn UniqueName="Description" HeaderText="Description" DataField="Description" AllowFiltering="false">
                            <ItemStyle Width="8%" />
                        </telerik:GridBoundColumn>


                        <telerik:GridTemplateColumn HeaderText="Qty" AllowFiltering="false" ItemStyle-HorizontalAlign="Right">
                            <ItemTemplate>
                                <asp:Label ID="lblQuantity" runat="server" Text='<%# Eval("Quantity") %>'></asp:Label><br />
                                <asp:Label ID="LblUnit" runat="server" Text='<%# Eval("Unit") %>'></asp:Label>

                            </ItemTemplate>
                        </telerik:GridTemplateColumn>


                        <%-- <telerik:GridBoundColumn UniqueName="Quantity" HeaderText="Qty" DataField="Quantity" AllowFiltering="false">
                <ItemStyle Width="8%" />
            </telerik:GridBoundColumn>

            <telerik:GridBoundColumn UniqueName="Unit" HeaderText="Unit" DataField="Unit" AllowFiltering="false">
                <ItemStyle Width="8%" />
            </telerik:GridBoundColumn>--%>


                        <telerik:GridTemplateColumn HeaderText="FOB Rate" AllowFiltering="false" SortExpression="EDP_WISE_RATE" ItemStyle-Width="4%">
                            <ItemTemplate>
                                <telerik:RadTextBox ID="TB_EDP_WISE_RATE" runat="server" Skin="Office2007" Text='<%# Eval("EDP_WISE_RATE") %>' onkeypress="return restrictInput(this, event, integerOnly);" Width="35px" Height="13px" Font-Size="10px" Style="text-align: right; padding: 5px 5px" OnTextChanged="TB_EDP_WISE_RATE_TextChanged" AutoPostBack="true">
                                </telerik:RadTextBox>
                            </ItemTemplate>

                            <ItemStyle Width="4%"></ItemStyle>
                        </telerik:GridTemplateColumn>

                        <telerik:GridBoundColumn UniqueName="Currency" HeaderText="Currency" HtmlEncode="false" DataField="Currency" AllowFiltering="false">
                            <ItemStyle Width="8%" />
                        </telerik:GridBoundColumn>


                        <telerik:GridTemplateColumn HeaderText="Approx" AllowFiltering="false" SortExpression="Approx">
                            <ItemTemplate>
                                <asp:Label ID="lblApprox" runat="server" Visible="false" Text='<%# Eval("Approx") %>'></asp:Label>
                                <asp:DropDownList ID="ddlApprox" runat="server" CssClass="dropdown">
                                    <asp:ListItem Text="Approx" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="Confirm" Value="0"></asp:ListItem>
                                </asp:DropDownList>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>


                        <telerik:GridBoundColumn UniqueName="ExFactoryDate" HeaderText="Ex-Factory Date" DataField="ExFactoryDate" AllowFiltering="false" DataFormatString="{0:dd-MMM-yyyy}" HtmlEncode="false">
                            <ItemStyle Width="8%" />
                        </telerik:GridBoundColumn>

                        <telerik:GridBoundColumn UniqueName="DeliveryDate" HeaderText="Delivery Date" DataFormatString="{0:dd-MMM-yyyy}" HtmlEncode="false" DataField="DeliveryDate" AllowFiltering="false">
                            <ItemStyle Width="8%" />
                        </telerik:GridBoundColumn>

                        <telerik:GridBoundColumn UniqueName="PCD" HeaderText="PCD" DataFormatString="{0:dd-MMM-yyyy}" HtmlEncode="false" DataField="PCD" AllowFiltering="false">
                            <ItemStyle Width="8%" />
                        </telerik:GridBoundColumn>

                        <telerik:GridBoundColumn UniqueName="First_Mode" HeaderText="Mode" DataField="First_Mode" AllowFiltering="false">
                            <ItemStyle Width="5%" />
                        </telerik:GridBoundColumn>

                        <%--            <telerik:GridBoundColumn UniqueName="Fab_Type" HeaderText="Fabric Type" DataField="Fab_Type" AllowFiltering="false">
                <ItemStyle Width="8%" />
            </telerik:GridBoundColumn>--%>
                    </Columns>
                </MasterTableView>
                <GroupingSettings CaseSensitive="False" />
                <ClientSettings>
                    <Selecting AllowRowSelect="True" />
                </ClientSettings>
            </telerik:RadGrid>
        </td>
    </tr>
</table>
 