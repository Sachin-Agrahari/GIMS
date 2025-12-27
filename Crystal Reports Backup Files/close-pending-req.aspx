<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="PPC_close_pending_req" Codebehind="close-pending-req.aspx.cs" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script language="javascript" type="text/javascript">
        function checkValues(sender, args) {
            var objCheckbox = document.getElementById(arrChkHead[0]);
            if (objCheckbox.checked) {
                for (var i = 0; i < arrChk.length; i++) {

                    var objChk = document.getElementById(arrChk[i]);
                    objChk.checked = true;
                }
            }
            else {
                for (var i = 0; i < arrChk.length; i++) {
                    var objChk = document.getElementById(arrChk[i]);
                    objChk.checked = false;
                }
            }
        }

        function Chk_SelectAcc(rowindex) {
            var masterTable = $find("<%= GV_CloseReqAcc.ClientID %>").get_masterTableView();
            masterTable.get_dataItems()[rowindex].findElement('CHK_Select').checked = true;

        }

        function Chk_Select(rowindex) {
            var masterTable = $find("<%= GV_CloseReqFab.ClientID %>").get_masterTableView();
               masterTable.get_dataItems()[rowindex].findElement('CHK_Select').checked = true;

        }

        function Checked(btn, val) {
            var grid;

            grid = $find("<%=GV_CloseReqFab.ClientID %>");
            var masterTable = grid.get_masterTableView();
            var btnValue = btn.value;
            for (var i = 0; i < masterTable.get_dataItems().length; i++) {
                var gridItemElement = masterTable.get_dataItems()[i].findElement("CHK_Select");
                if (btnValue == "Check") {
                    gridItemElement.checked = false;
                    btn.value = "UnCheck";
                }
                else {
                    gridItemElement.checked = true;

                    btn.value = "Check";
                }
            }
        }

      
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <table>
        <tr>
            <td align="left" width="30%">
                <h4>Close Pending Requisition For  </h4></td> 
                <td align="left">
                    <asp:DropDownList ID="DDL_Type" runat="server" CssClass="list-box"
                        OnSelectedIndexChanged="DDL_Type_SelectedIndexChanged" Visible="false"
                        AutoPostBack="True">
                        <asp:ListItem Text="Accessory" Value="Accessory"></asp:ListItem>
                        <asp:ListItem Text="Fabric" Value="Fabric"></asp:ListItem>
                    </asp:DropDownList>
                </td>
                <td align="right">
                    <asp:ImageButton ID="BTN_Excel" runat="server" OnClick="BTN_Excel_Click" ImageUrl="~/images/excel_icon.jpg" Width="25px" Height="25px" /></td>
        </tr>
        <tr>
            <td colspan="3">
             
                <telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="GV_CloseReqAcc"
                    runat="server" GridLines="None" Width="990px"
                    Skin="Office2007" AutoGenerateColumns="False" AllowSorting="True" PageSize="15"
                    AllowAutomaticUpdates="True" PagerStyle-Position="Top"
                    AllowPaging="True"
                    AllowFilteringByColumn="True" AllowCustomPaging="true" OnNeedDataSource="GV_CloseReqAcc_NeedDataSource" OnItemCreated="GV_CloseReqAcc_ItemCreated">
                    <PagerStyle Mode="NextPrevAndNumeric" />
                    <HeaderContextMenu EnableTheming="True">
                        <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                    </HeaderContextMenu>

                    <MasterTableView AutoGenerateColumns="False" CommandItemDisplay="Top">
                        <CommandItemTemplate>
                            <div>

                                <asp:Button ID="BTN_CloseReq" runat="server" Text="Close Requisition" Width="93px" padding="6px 10px" Font-Size="10px"
                                    OnClick="BTN_CloseREQ_Click" ValidationGroup="ValidSave1" />

                            </div>
                        </CommandItemTemplate>
                        <RowIndicatorColumn>
                            <HeaderStyle Width="20px"></HeaderStyle>
                        </RowIndicatorColumn>

                        <ExpandCollapseColumn>
                            <HeaderStyle Width="20px"></HeaderStyle>
                        </ExpandCollapseColumn>
                        <Columns>
                            <telerik:GridTemplateColumn SortExpression="Select" UniqueName="Select"
                                EditFormColumnIndex="1" AllowFiltering="false">
                                <HeaderTemplate>
                                    <asp:CheckBox ID="CHK_HeadSelect" runat="server" onclick="checkValues();" />
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="CHK_Select" runat="server" />
                                    <telerik:GridCheckBoxColumnEditor ID="chk_Column" runat="server"></telerik:GridCheckBoxColumnEditor>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridBoundColumn UniqueName="buyer" HeaderText="Buyer" DataField="buyer" FilterControlWidth="45px" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains">
                                <ItemStyle Width="15%" />
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn UniqueName="Item" HeaderText="Item" DataField="Item" AllowFiltering="false">
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle Width="25%" />
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn UniqueName="Key_Number" HeaderText="Key_Number" DataField="Key_Number" AllowFiltering="false" Visible="false">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn UniqueName="styleNo" HeaderText="style No" DataField="styleNo" FilterControlWidth="45px" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains">
                                <ItemStyle Width="8%" />
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn UniqueName="Process" HeaderText="Process" DataField="Process" AllowFiltering="false">
                                <ItemStyle Width="10%" />
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn UniqueName="UOM" HeaderText="UOM" DataField="UOM" FilterControlWidth="45px" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains">
                                <ItemStyle Width="8%" />
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn UniqueName="Total_Qty" HeaderText="Total Qty" DataField="Total_Qty" AllowFiltering="false">
                                <ItemStyle HorizontalAlign="Center" Width="8%" />
                            </telerik:GridBoundColumn>

                            <telerik:GridTemplateColumn HeaderText="Close PO"
                                EditFormColumnIndex="1" AllowFiltering="false">
                                <HeaderStyle Wrap="true" />
                                <ItemStyle Width="6%" />
                                <ItemTemplate>
                                    <asp:DropDownList ID="DDLClosePO" runat="server" ToolTip="Close Further recieving" Font-Names="Calibri">
                                        <asp:ListItem Text="No" Value="False"></asp:ListItem>
                                        <asp:ListItem Text="Yes" Value="True"></asp:ListItem>
                                    </asp:DropDownList>

                                </ItemTemplate>
                            </telerik:GridTemplateColumn>

                            <telerik:GridBoundColumn UniqueName="reqno" HeaderText="Req. No." DataField="reqno" AllowFiltering="false">
                                <ItemStyle Width="5%" />
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn UniqueName="ExFactoryDate" HeaderText="Req. Date" DataFormatString="{0:dd-MM-yyyy}" HtmlEncode="false" DataField="ExFactoryDate" AllowFiltering="false">
                                <ItemStyle Width="5%" />
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn UniqueName="RequiRase" HeaderText="Req. Raised" DataField="RequiRase" AllowFiltering="false">
                                <ItemStyle Width="5%" />
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn UniqueName="Req_To_Be_Made" HeaderText="Req. To Be Made" DataField="Req_To_Be_Made" AllowFiltering="false">
                                <ItemStyle Width="8%" />
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn UniqueName="DeliveryDate" DataField="DeliveryDate" HeaderText="Delivery Dt." DataFormatString="{0:dd-MM-yyyy}" HtmlEncode="false" AllowFiltering="false">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn UniqueName="PURCHASETYPE" DataField="PURCHASETYPE" AllowFiltering="false" Visible="false">
                            </telerik:GridBoundColumn>
                        </Columns>

                    </MasterTableView>



                </telerik:RadGrid>
                <telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="GV_CloseReqFab"
                    runat="server" GridLines="None" Width="990px"
                    Skin="Office2007" AutoGenerateColumns="False" AllowSorting="True" PageSize="15"
                    AllowAutomaticUpdates="True" PagerStyle-Position="Top"
                    AllowPaging="True"
                    AllowFilteringByColumn="True" AllowCustomPaging="true"
                    OnNeedDataSource="GV_CloseReqFab_NeedDataSource" OnItemCreated="GV_CloseReqFab_ItemCreated">
                    <PagerStyle Mode="NextPrevAndNumeric" />
                    <HeaderContextMenu EnableTheming="True">
                        <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                    </HeaderContextMenu>

                    <MasterTableView AutoGenerateColumns="False" CommandItemDisplay="Top">
                        <CommandItemTemplate>
                            <div>

                                <asp:Button ID="BTN_CloseReqFab" runat="server" Text="Close Requisition" Width="93px" padding="6px 10px" Font-Size="10px"
                                    OnClick="BTN_CloseREQFab_Click" ValidationGroup="ValidSave1" />

                            </div>
                        </CommandItemTemplate>
                        <RowIndicatorColumn>
                            <HeaderStyle Width="20px"></HeaderStyle>
                        </RowIndicatorColumn>

                        <ExpandCollapseColumn>
                            <HeaderStyle Width="20px"></HeaderStyle>
                        </ExpandCollapseColumn>
                        <Columns>
                            <telerik:GridTemplateColumn SortExpression="Select" UniqueName="Select"
                                EditFormColumnIndex="1" AllowFiltering="false">
                                <HeaderTemplate>
                                    <asp:CheckBox ID="CHK_HeadSelect" runat="server" onclick="Checked(this,1);"  />
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="CHK_Select" runat="server" />
                                    <telerik:GridCheckBoxColumnEditor ID="chk_Column" runat="server"></telerik:GridCheckBoxColumnEditor>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>

                            <telerik:GridBoundColumn UniqueName="buyer" HeaderText="Buyer" DataField="buyer" FilterControlWidth="45px" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains">
                                <ItemStyle Width="15%" />
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn UniqueName="Item" HeaderText="Item" DataField="Item" AllowFiltering="false">
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle Width="25%" />
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn UniqueName="Key_Number" HeaderText="Key_Number" DataField="Key_Number" AllowFiltering="false" Visible="false">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn UniqueName="styleNo" HeaderText="style No" DataField="styleNo" FilterControlWidth="45px" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains">
                                <ItemStyle Width="8%" />
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn UniqueName="Process" HeaderText="Process" DataField="Process" AllowFiltering="false">
                                <ItemStyle Width="10%" />
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn UniqueName="UOM" HeaderText="UOM" DataField="UOM" FilterControlWidth="45px" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains">
                                <ItemStyle Width="8%" />
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn UniqueName="Total_Qty" HeaderText="Total Qty" DataField="Total_Qty" AllowFiltering="false">
                                <ItemStyle HorizontalAlign="Center" Width="8%" />
                            </telerik:GridBoundColumn>

                            <telerik:GridTemplateColumn HeaderText="Close PO"
                                EditFormColumnIndex="1" AllowFiltering="false">
                                <HeaderStyle Wrap="true" />
                                <ItemStyle Width="6%" />
                                <ItemTemplate>
                                    <asp:DropDownList ID="DDLClosePO" runat="server" ToolTip="Close Further recieving" Font-Names="Calibri">
                                        <asp:ListItem Text="No" Value="False1"></asp:ListItem>
                                        <asp:ListItem Text="Yes" Value="True"></asp:ListItem>
                                    </asp:DropDownList>

                                </ItemTemplate>
                            </telerik:GridTemplateColumn>

                            <telerik:GridBoundColumn UniqueName="reqno" HeaderText="Req. No." DataField="reqno" AllowFiltering="false">
                                <ItemStyle Width="5%" />
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn UniqueName="ExFactoryDate" HeaderText="Req. Date" DataFormatString="{0:dd-MM-yyyy}" HtmlEncode="false" DataField="ExFactoryDate" AllowFiltering="false">
                                <ItemStyle Width="5%" />
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn UniqueName="RequiRase" HeaderText="Req. Raised" DataField="RequiRase" AllowFiltering="false">
                                <ItemStyle Width="5%" />
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn UniqueName="Req_To_Be_Made" HeaderText="Req. To Be Made" DataField="Req_To_Be_Made" AllowFiltering="false">
                                <ItemStyle Width="8%" />
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn UniqueName="DeliveryDate" DataField="DeliveryDate" HeaderText="Delivery Dt." DataFormatString="{0:dd-MM-yyyy}" HtmlEncode="false" AllowFiltering="false">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn UniqueName="PURCHASETYPE" DataField="PURCHASETYPE" AllowFiltering="false" Display="false" >
                            </telerik:GridBoundColumn>
                        </Columns>


                    </MasterTableView>



                </telerik:RadGrid>

            </td>
        </tr>
    </table>
</asp:Content>

