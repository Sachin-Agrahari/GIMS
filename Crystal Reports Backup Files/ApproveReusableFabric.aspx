<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="ExportOrder_Entry_Approval_ReusableApproval_ApproveReusableFabric" Codebehind="ApproveReusableFabric.aspx.cs" %>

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
                                            <asp:HiddenField ID="HFabricID" runat="server" Value='<%# Eval("Fabid") %>' />
                                            <asp:HiddenField ID="HPrintId" runat="server" Value='<%# Eval("PrintId") %>' />
                                            <asp:HiddenField ID="HColourID" runat="server" Value='<%# Eval("ColourId") %>' />
                                            <asp:HiddenField ID="HQualityId" runat="server" Value='<%# Eval("QID") %>' />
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

                                    <%--    <telerik:GridTemplateColumn ItemStyle-Width="80px" HeaderText="PO No">
                                        <ItemTemplate>
                                            <asp:Label ID="LblPoNo" runat="server" Text='<%# Eval("Po_no")%>'></asp:Label>
                                           

                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>--%>

                                    <telerik:GridTemplateColumn ItemStyle-Width="80px" HeaderText="Key Number">
                                        <ItemTemplate>
                                            <asp:Label ID="LblKey_Number" runat="server" Text='<%# Eval("Key_Number")%>'></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn ItemStyle-Width="80px" HeaderText="Fabric">
                                        <ItemTemplate>
                                            <asp:Label ID="LblFabric" runat="server" Text='<%# Eval("Fabric")%>'></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn ItemStyle-Width="80px" HeaderText="Print">
                                        <ItemTemplate>
                                            <asp:Label ID="LblPrint" runat="server" Text='<%# Eval("Print")%>'></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn ItemStyle-Width="80px" HeaderText="colour">
                                        <ItemTemplate>
                                            <asp:Label ID="LblColour" runat="server" Text='<%# Eval("Colour")%>'></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn ItemStyle-Width="80px" HeaderText="Quality">
                                        <ItemTemplate>
                                            <asp:Label ID="LblQuality" runat="server" Text='<%# Eval("Quality")%>'></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn ItemStyle-Width="80px" HeaderText="Process">
                                        <ItemTemplate>
                                            <asp:Label ID="LblProcess" runat="server" Text='<%# Eval("Process")%>'></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn ItemStyle-Width="80px" HeaderText="Qty" SortExpression="Qty">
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

