<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="ExportOrder_Entry_Approval_ReusableApproval_ApproveReusable" Codebehind="ApproveReusableAcc.aspx.cs" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script type="text/javascript">

        function Chk_Select(rowindex) {
            var masterTable = $find("<%= RdGridApproveStatus.ClientID %>").get_masterTableView();
            masterTable.get_dataItems()[rowindex].findElement('ChkSelect').checked = true;
        }
    </script>

    <style type="text/css">
        .dropdown {
            Width: 80px;
            font-family: Calibri;
            font-size: 12px;
        }

        .btnCss {
            font-family: Arial;
            font-weight: bold;
            color: #FFFFFF;
            text-align: center;
            cursor: pointer;
            background: url(../../../../images/btn1.png) 0px 0px no-repeat;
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

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:UpdateProgress runat="server">
        <ProgressTemplate>
            <div class="divWaiting">
                <asp:Image ID="imgWait" runat="server"
                    ImageAlign="Middle" ImageUrl="~/TandAapproval/images/loading123.gif" />
            </div>
        </ProgressTemplate>
    </asp:UpdateProgress>

    <asp:UpdatePanel runat="server" ID="Update1">
        <ContentTemplate>
            <table>
                <tr>
                    <td style="text-align: right">
                        <asp:Button ID="BtnSave" runat="server" Text="Save" OnClick="BtnSave_Click" CssClass="btnCss" /></td>
                </tr>
                <tr>
                    <td>
                        <telerik:RadGrid ID="RdGridApproveStatus" runat="server" AutoGenerateColumns="false" Skin="Office2007" Width="1100px" AllowPaging="true" PageSize="15" OnItemCreated="RdGridApproveStatus_ItemCreated" OnNeedDataSource="RdGridApproveStatus_NeedDataSource">
                            <PagerStyle Mode="NextPrevAndNumeric" />
                            <MasterTableView>
                                <Columns>
                                    <telerik:GridTemplateColumn>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="ChkSelect" runat="server" />
                                            <asp:HiddenField ID="Hid" runat="server" Value='<%# Eval("id") %>' />
                                         
                                            <asp:HiddenField ID="HStyleID" runat="server" Value='<%# Eval("StyleId") %>' />
                                            <asp:HiddenField ID="HAccID" runat="server" Value='<%# Eval("AccID") %>' />
                                            <asp:HiddenField ID="HTypeId" runat="server" Value='<%# Eval("TypeId") %>' />
                                            <asp:HiddenField ID="HSizeID" runat="server" Value='<%# Eval("SizeId") %>' />
                                            <asp:HiddenField ID="HColourId" runat="server" Value='<%# Eval("colourId") %>' />
                                            <asp:HiddenField ID="HUOMId" runat="server" Value='<%# Eval("UOMId") %>' />

                                                <asp:HiddenField ID="HtransferStyleId" runat="server" Value='<%# Eval("Transfered_StyleID") %>' />
                                            <asp:HiddenField ID="HtransferBuyerId" runat="server" Value='<%# Eval("Transfered_BuyerID") %>' />

                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn ItemStyle-Width="80px" HeaderText="Buyer">
                                        <ItemTemplate>
                                            <asp:Label ID="LblBuyer" runat="server" Text='<%# Eval("Buyer")%>'></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>


                                    <telerik:GridTemplateColumn ItemStyle-Width="80px" HeaderText="Style">
                                        <ItemTemplate>
                                            <asp:Label ID="LblStyle" runat="server" Text='<%# Eval("StyleNo")%>'></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn ItemStyle-Width="80px" HeaderText="Key Number">
                                        <ItemTemplate>
                                            <asp:Label ID="LblKey_Number" runat="server" Text='<%# Eval("Key_Number")%>'></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn ItemStyle-Width="80px" HeaderText="Accessory">
                                        <ItemTemplate>
                                            <asp:Label ID="LblAccessory" runat="server" Text='<%# Eval("ACCESSORY")%>'></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn ItemStyle-Width="80px" HeaderText="Type">
                                        <ItemTemplate>
                                            <asp:Label ID="LblType" runat="server" Text='<%# Eval("TYPE")%>'></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn ItemStyle-Width="80px" HeaderText="Size">
                                        <ItemTemplate>
                                            <asp:Label ID="LblSize" runat="server" Text='<%# Eval("SIZEs")%>'></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn ItemStyle-Width="80px" HeaderText="Color">
                                        <ItemTemplate>
                                            <asp:Label ID="LblColour" runat="server" Text='<%# Eval("colour")%>'></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn ItemStyle-Width="80px" HeaderText="Process">
                                        <ItemTemplate>
                                            <asp:Label ID="LblProcess" runat="server" Text='<%# Eval("Process")%>'></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn ItemStyle-Width="80px" HeaderText="Qty" SortExpression="Qty" >
                                        <ItemStyle HorizontalAlign="Right" />
                                        <ItemTemplate>
                                            <asp:Label ID="LblQty" runat="server" Text='<%# Eval("Qty")%>'></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn ItemStyle-Width="80px" HeaderText="UOM">
                                        <ItemTemplate>
                                            <asp:Label ID="LblUOM" runat="server" Text='<%# Eval("UOM")%>'></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>

                                       <telerik:GridTemplateColumn ItemStyle-Width="80px" HeaderText="Target Buyer">
                                        <ItemTemplate>
                                            <asp:Label ID="LblTargetBuyer" runat="server" Text='<%# Eval("TargerBuyer")%>'></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn ItemStyle-Width="80px" HeaderText="Target Style">
                                        <ItemTemplate>
                                            <asp:Label ID="LblTargetStyle" runat="server" Text='<%# Eval("TargerStyle")%>'></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn ItemStyle-Width="80px" HeaderText="Target KeyNumber">
                                        <ItemTemplate>
                                            <asp:Label ID="LblTargetKeyNumber" runat="server" Text='<%# Eval("TargerKeyNumber")%>'></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>


                                    <telerik:GridTemplateColumn ItemStyle-Width="80px" HeaderText="Status">
                                        <ItemTemplate>
                                            <asp:DropDownList ID="DDL_Status" runat="server" CssClass="dropdown">
                                                <asp:ListItem Text="Pending" Value="0">                                  
                                                </asp:ListItem>
                                                <asp:ListItem Text="Confirm" Value="1">                                  
                                                </asp:ListItem>
                                                <asp:ListItem Text="Reject" Value="2">                                  
                                                </asp:ListItem>
                                            </asp:DropDownList>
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

