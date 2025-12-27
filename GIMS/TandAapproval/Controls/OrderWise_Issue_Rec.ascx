<%@ Control Language="C#" AutoEventWireup="true" Inherits="TandAapproval_Controls_OrderWise_Issue_Rec" Codebehind="OrderWise_Issue_Rec.ascx.cs" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>



<table style="width: 700px">
    <tr>

        <td style="width: 50px;"></td>
        <td style="width: 600px; text-align: center">
            <asp:Label ID="LblCompName" runat="server" Font-Bold="true" Font-Size="Larger"></asp:Label><br />
            <asp:Label ID="LblAddress" runat="server"></asp:Label><br />
            <asp:Label ID="LblRepName" runat="server" Font-Bold="true" Font-Size="Medium" Text="FABRIC RECIEVE PO-STATUS REPORT "></asp:Label>
        </td>

        <td style="width: 50px;"></td>

    </tr>
    <tr></tr>
    <tr></tr>
    <tr>


        <td style="width: 150px; padding-left: 20px;  color: Gray"><B>Style No :-</B><asp:Label ID="LblStyle" runat="server"  Font-Size="Smaller"></asp:Label>
        </td>
        <td style="font-weight: 700; color: Gray"><b>Key_Number:-</b>
            <asp:Label ID="LblKey" runat="server" Font-Size="Smaller"></asp:Label></td>

    </tr>
    <tr>
        <td style="width: 200px; padding-left: 20px; font-weight: 700; color: Gray">PONo:-
            <asp:Label ID="LblPONO" runat="server" Font-Size="Smaller"></asp:Label>
        </td>
        <td style="width: 300px; font-weight: 700; color: Gray"><b>Fabric:-</b>
            <asp:Label ID="LblFabric" runat="server" Font-Size ="Smaller"></asp:Label>
        </td>
     
         <td style="width: 200px; text-align: right; font-weight: 700; color: Gray;padding-left:8px"><b>Order Qty:-</b>
            <asp:Label ID="LblOrderQty" runat="server" Font-Size="Smaller"></asp:Label>

        </td>
        <td style="width: 150px; text-align:left; padding-left:2px">
           &nbsp; &nbsp;&nbsp;&nbsp;&nbsp;<asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/images/printerImage.jpg"
                Height="25px" Width="25px" OnClientClick="javascript:window.print();" CssClass="myButtons" />
            &nbsp;
            <asp:ImageButton ID="ImageButton2" runat="server" ImageUrl="~/images/excel_icon.jpg"
                Height="22px" Width="22px" CssClass="myButtons" Visible="false" />

        </td>
    </tr>
</table>

<asp:DataList ID="DataListOrder" runat="server" OnItemDataBound="DataListOrder_ItemDataBound" Width="650px">
    <ItemTemplate>
        <asp:HiddenField ID="HPONo" runat="server" Value='<%#Eval("Po_no") %>' />
        <asp:HiddenField ID="HTypeFab" runat="server" Value='<%#Eval("FabType") %>' />



        <telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="RdGridOrderIssue_Rec" runat="server"
            Skin="Office2007" Width="650" GridLines="none" AutoGenerateColumns="False" AllowSorting="True"
            ShowFooter="True" AllowAutomaticUpdates="True" Style="margin-bottom: 0px; margin-left: 20px"
            AllowAutomaticInserts="True" EnableViewState="true" ShowHeader="true" OnItemDataBound="RdGridOrderIssue_Rec_ItemDataBound">
            <HeaderContextMenu EnableTheming="True">
                <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
            </HeaderContextMenu>
            <MasterTableView AutoGenerateColumns="False" GroupLoadMode="Server">
                <RowIndicatorColumn>
                    <HeaderStyle Width="20px"></HeaderStyle>
                </RowIndicatorColumn>
                <ExpandCollapseColumn>
                    <HeaderStyle Width="20px"></HeaderStyle>
                </ExpandCollapseColumn>

                <FooterStyle BackColor="#666666" ForeColor="White" />
                <CommandItemTemplate>
                    <asp:Button ID="btnSubmit" runat="server" Text="Submit" CssClass="button" />

                </CommandItemTemplate>
                <Columns>

                    <telerik:GridTemplateColumn HeaderText="Grn No /Challan No" ItemStyle-Width="60px" UniqueName="GrnNo"
                        ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="Gray"
                        HeaderStyle-BorderStyle="Solid" HeaderStyle-BorderWidth="1px" HeaderStyle-BorderColor="Gray" 
                        FooterStyle-BorderStyle="Solid" FooterStyle-BorderWidth="1px" FooterStyle-BorderColor="Gray">
                        <HeaderTemplate>                            
                        Grn No Challan No
                        </HeaderTemplate>
                        <ItemStyle HorizontalAlign="Left" />
                        <ItemTemplate>
                            <asp:Label ID="LblGrNNo" runat="server" Text='<%#Eval("Grn_no") %>'></asp:Label>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>

                    <telerik:GridTemplateColumn HeaderText="Date" ItemStyle-Width="20px" UniqueName="GDate"
                        ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="Gray"
                        HeaderStyle-BorderStyle="Solid" HeaderStyle-BorderWidth="1px" HeaderStyle-BorderColor="Gray"
                        FooterStyle-BorderStyle="Solid" FooterStyle-BorderWidth="1px" FooterStyle-BorderColor="Gray">
                        <HeaderTemplate>
                            Date
                        </HeaderTemplate>
                        <ItemStyle HorizontalAlign="Left" />
                        <ItemTemplate>
                            <asp:Label ID="LblGDate" runat="server" Text='<%#Eval("Challandt","{0:dd-MMM-yyyy}") %>'></asp:Label>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>

                    <telerik:GridTemplateColumn HeaderText="Invoice No" ItemStyle-Width="20px" UniqueName="InVoiceNo"
                        ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="Gray"
                        HeaderStyle-BorderStyle="Solid" HeaderStyle-BorderWidth="1px" HeaderStyle-BorderColor="Gray"
                        FooterStyle-BorderStyle="Solid" FooterStyle-BorderWidth="1px" FooterStyle-BorderColor="Gray">
                        <HeaderTemplate>
                            Invoice No
                        </HeaderTemplate>
                        <ItemStyle HorizontalAlign="Left" />
                        <ItemTemplate>
                            <asp:Label ID="LblInvoiceNo" runat="server" Text='<%#Eval("Invoice_no") %>'></asp:Label>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>

                    <telerik:GridTemplateColumn HeaderText="Date" ItemStyle-Width="20px" UniqueName="InvDate"
                        ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="Gray"
                        HeaderStyle-BorderStyle="Solid" HeaderStyle-BorderWidth="1px" HeaderStyle-BorderColor="Gray"
                        FooterStyle-BorderStyle="Solid" FooterStyle-BorderWidth="1px" FooterStyle-BorderColor="Gray">
                        <HeaderTemplate>
                            Date
                        </HeaderTemplate>
                        <ItemStyle HorizontalAlign="Left" />
                        <ItemTemplate>
                            <asp:Label ID="LblInvoiceDate" runat="server" Text='<%#Eval("invoice_dt","{0:dd-MMM-yyyy}") %>'></asp:Label>
                        </ItemTemplate>
                        <FooterTemplate>
                            Total:-
                        </FooterTemplate>
                    </telerik:GridTemplateColumn>

                    <telerik:GridTemplateColumn HeaderText="Quantity" UniqueName="Quantity"
                        ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="Gray"
                        HeaderStyle-BorderStyle="Solid" HeaderStyle-BorderWidth="1px" HeaderStyle-BorderColor="Gray"
                        FooterStyle-BorderStyle="Solid" FooterStyle-BorderWidth="1px" FooterStyle-BorderColor="Gray">
                        <HeaderTemplate>
                            Quantity
                        </HeaderTemplate>
                        <HeaderStyle HorizontalAlign="Right" Width="30px" />
                        <ItemStyle HorizontalAlign="Right" Width="30px" />
                        <FooterStyle HorizontalAlign="Right" Width="30px" />
                        <ItemTemplate>
                            <asp:Label ID="LblQTY" runat="server" Text='<%#GBmethod.ConvertToFloat(Eval("Recvd_qty").ToString(),1) %>'></asp:Label>
                        </ItemTemplate>
                        <FooterTemplate>
                            <asp:Label ID="LblQTYTOT" runat="server"></asp:Label>
                        </FooterTemplate>
                    </telerik:GridTemplateColumn>

                    <telerik:GridTemplateColumn HeaderText="UOM" ItemStyle-Width="20px" UniqueName="UOM"
                        ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="Gray"
                        HeaderStyle-BorderStyle="Solid" HeaderStyle-BorderWidth="1px" HeaderStyle-BorderColor="Gray"
                        FooterStyle-BorderStyle="Solid" FooterStyle-BorderWidth="1px" FooterStyle-BorderColor="Gray">
                        <HeaderTemplate>
                            UOM
                        </HeaderTemplate>
                        <ItemStyle HorizontalAlign="Left" />
                        <ItemTemplate>
                            <asp:Label ID="LblUOM" runat="server" Text='<%#Eval("uom") %>'></asp:Label>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>

                    <telerik:GridTemplateColumn HeaderText="Width" ItemStyle-Width="20px" UniqueName="Width"
                        ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="Gray"
                        HeaderStyle-BorderStyle="Solid" HeaderStyle-BorderWidth="1px" HeaderStyle-BorderColor="Gray"
                        FooterStyle-BorderStyle="Solid" FooterStyle-BorderWidth="1px" FooterStyle-BorderColor="Gray">
                        <HeaderTemplate>
                            Width
                        </HeaderTemplate>
                        <ItemStyle HorizontalAlign="right" />
                        <ItemTemplate>
                            <div style="padding-right:5px">
                                <asp:Label ID="LblWidth" runat="server" Text='<%#Eval("Width") %>'></asp:Label>
                            </div>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>

                    <telerik:GridTemplateColumn HeaderText="Remarks" ItemStyle-Width="20px" UniqueName="Remarks"
                        ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="Gray"
                        HeaderStyle-BorderStyle="Solid" HeaderStyle-BorderWidth="1px" HeaderStyle-BorderColor="Gray"
                        FooterStyle-BorderStyle="Solid" FooterStyle-BorderWidth="1px" FooterStyle-BorderColor="Gray">
                        <HeaderTemplate>
                            Remarks
                        </HeaderTemplate>
                        <ItemStyle HorizontalAlign="Left" />
                        <ItemTemplate>
                            <asp:Label ID="LblRemarks" runat="server" Text='<%#Eval("remark") %>'></asp:Label>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>

                    <telerik:GridTemplateColumn UniqueName="RecStatus"
                        ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="Gray"
                        HeaderStyle-BorderStyle="Solid" HeaderStyle-BorderWidth="1px" HeaderStyle-BorderColor="Gray"
                        FooterStyle-BorderStyle="Solid" FooterStyle-BorderWidth="1px" FooterStyle-BorderColor="Gray">
                        <HeaderTemplate>
                            Status
                        </HeaderTemplate>
                        <HeaderStyle HorizontalAlign="Left" Width="57px" />
                        <ItemStyle HorizontalAlign="Left" Width="57px" />
                        <FooterStyle HorizontalAlign="Left" Width="57px" />
                        <ItemTemplate>
                            <asp:Label ID="LblStatus" runat="server" Text='<%#Eval("Item_Status") %>'></asp:Label>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>


                </Columns>
                <HeaderStyle Font-Bold="true" />
            </MasterTableView>
            <GroupingSettings CaseSensitive="False" />
            <ClientSettings AllowDragToGroup="true">
                <Selecting AllowRowSelect="True" />
            </ClientSettings>
            <FilterMenu EnableTheming="True" Skin="Telerik">
                <CollapseAnimation Duration="200" Type="OutQuint" />
            </FilterMenu>
        </telerik:RadGrid>
        <%--<div style="padding-left: 262px" >--%>
        <telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="RdGridIssue" runat="server"
            Skin="Office2007" Width="187" GridLines="none" AutoGenerateColumns="False" AllowSorting="True"
            ShowFooter="True" AllowAutomaticUpdates="True" Style="margin-bottom: 0px; margin-left: 20px"
            AllowAutomaticInserts="True" EnableViewState="true" ShowHeader="true" OnItemDataBound="RdGridIssue_ItemDataBound" MasterTableView-ShowHeader="false" Visible="false">
            <HeaderContextMenu EnableTheming="True">
                <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
            </HeaderContextMenu>
            <MasterTableView AutoGenerateColumns="False" GroupLoadMode="Server">
                <RowIndicatorColumn>
                    <HeaderStyle Width="20px"></HeaderStyle>
                </RowIndicatorColumn>
                <ExpandCollapseColumn>
                    <HeaderStyle Width="20px"></HeaderStyle>
                </ExpandCollapseColumn>

                <FooterStyle BackColor="#666666" ForeColor="White" />
                <CommandItemTemplate>
                </CommandItemTemplate>
                <Columns>

                    <telerik:GridTemplateColumn ItemStyle-Width="20px" UniqueName="Status"
                        ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="Gray"
                        HeaderStyle-BorderStyle="Solid" HeaderStyle-BorderWidth="1px" HeaderStyle-BorderColor="Gray"
                        FooterStyle-BorderStyle="Solid" FooterStyle-BorderWidth="1px" FooterStyle-BorderColor="Gray">
                        <HeaderTemplate>
                        </HeaderTemplate>
                        <ItemStyle HorizontalAlign="Left" />
                        <ItemTemplate>
                            <asp:Label ID="LblStatus" runat="server" Text='<%#Eval("status") %>'></asp:Label>
                        </ItemTemplate>
                        <FooterTemplate>
                            <asp:Label ID="LblTot" runat="server" Text="Total"></asp:Label><br />
                            <hr />
                            <asp:Label ID="LblTotAll" runat="server" Text="Net Recieve"></asp:Label>
                        </FooterTemplate>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn UniqueName="Qty_Issue"
                        ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="Gray"
                        HeaderStyle-BorderStyle="Solid" HeaderStyle-BorderWidth="1px" HeaderStyle-BorderColor="Gray"
                        FooterStyle-BorderStyle="Solid" FooterStyle-BorderWidth="1px" FooterStyle-BorderColor="Gray">
                        <HeaderTemplate>
                        </HeaderTemplate>
                        <HeaderStyle HorizontalAlign="Right" Width="57px" />
                        <ItemStyle HorizontalAlign="Right" Width="57px" />
                        <FooterStyle HorizontalAlign="Right" Width="57px" />
                        <ItemTemplate>
                            <asp:Label ID="LblQtyIssue" runat="server" Text='<%#GBmethod.ConvertToFloat(Eval("Qty_issue").ToString(),1) %>'></asp:Label>
                        </ItemTemplate>
                        <FooterTemplate>
                            <asp:Label ID="LblQtyIssueTOT" runat="server"></asp:Label><br />
                            <hr />
                            <asp:Label ID="LblAllTot" runat="server"></asp:Label>
                        </FooterTemplate>
                    </telerik:GridTemplateColumn>




                </Columns>
                <HeaderStyle Font-Bold="true" />
            </MasterTableView>
            <GroupingSettings CaseSensitive="False" />
            <ClientSettings AllowDragToGroup="true">
                <Selecting AllowRowSelect="True" />
            </ClientSettings>
            <FilterMenu EnableTheming="True" Skin="Telerik">
                <CollapseAnimation Duration="200" Type="OutQuint" />
            </FilterMenu>
        </telerik:RadGrid>
        <%-- </div>--%>
    </ItemTemplate>
</asp:DataList>