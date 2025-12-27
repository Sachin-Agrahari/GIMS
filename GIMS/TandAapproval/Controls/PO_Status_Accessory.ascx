<%@ Control Language="C#" AutoEventWireup="true" Inherits="TandAapproval_Controls_PO_Status_Accessory" Codebehind="PO_Status_Accessory.ascx.cs" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<link href="../../css/main.css" rel="stylesheet" />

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

<table style="width: 100%;">

    <tr>
        <td style="text-align: center">
            <%--   <span style="text-align: right; font-size: larger; font: bolder; padding-left: 120px; font-family: Calibri">
                <asp:Label ID="LblCompName" runat="server" Font-Bold="true" Font-Size="Larger" Text="GAURAV INTERNATIONAL"></asp:Label></span><br />
            <span style="text-align: right; font-size: medium; padding-left: 120px; font-family: Calibri">
                <asp:Label ID="LblAddress" runat="server" Text="236,PHASE-1,UDYOG VIHAR,GURGAON"></asp:Label></span><br />--%>
            <span style="text-align: right; font-size: large; font: bold; padding-left: 120px; font-family: Calibri">
                <asp:Label ID="LblRepName" runat="server" Font-Bold="true" Font-Size="Large" Text="ACCESSORY PO-STATUS REPORT "></asp:Label></span>
        </td>
    </tr>
    <tr>
        <td>
            <span style="padding-left: 20px; font-weight: 700; color: Gray; float: left"><b>Style No :-</b><asp:Label ID="LblStyle" runat="server" Font-Size="Smaller"></asp:Label>
                &nbsp; &nbsp; |  &nbsp; &nbsp; <b>Key Number:-</b>
                <asp:Label ID="LblKey" runat="server" Font-Size="Smaller"></asp:Label></span>


            <span style="float: right; padding-right: 0px; vertical-align: central">
                <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/images/printerImage.jpg"
                    Height="25px" Width="25px" OnClientClick="javascript:window.print();" CssClass="myButtons" />
                <%-- <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/images/printerImage.jpg"
                Height="25px" Width="25px" OnClientClick="javascript:window.print();" CssClass="myButtons" />--%>
            &nbsp;
             <asp:ImageButton ID="ImageButton2" runat="server" ImageUrl="~/images/excel_icon.jpg"
                 Height="22px" Width="22px" CssClass="myButtons" Visible="false" /></span>
        </td>
    </tr>
</table>


<br />

<telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="RdGridPO_StatusAcc" runat="server"
    Skin="Office2007" Width="1300" GridLines="none" AutoGenerateColumns="False" AllowSorting="True"
    ShowFooter="true" AllowAutomaticUpdates="True" Style="margin-bottom: 0px; margin-left: 20px; border: none"
    AllowAutomaticInserts="True" EnableViewState="true" ShowHeader="true" OnItemDataBound="RdGridPO_StatusAcc_ItemDataBound"
    OnItemCommand="RdGridPO_StatusAcc_ItemCommand">
    <HeaderContextMenu EnableTheming="True">
        <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
    </HeaderContextMenu>
    <MasterTableView AutoGenerateColumns="False" GroupLoadMode="Server" CommandItemDisplay="None" ShowFooter="true">
        <FooterStyle BackColor="#666666" ForeColor="White" />
        <HeaderStyle BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />

        <Columns>
            <telerik:GridTemplateColumn HeaderText="S.No." UniqueName="SrNo">
                <HeaderStyle Width="8px" />
                <ItemStyle Width="8px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <FooterStyle Width="8px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <ItemTemplate>
                    <%# (Container.ItemIndex+1).ToString() %>
                    <asp:HiddenField ID="hd_Acc_id" runat="server" Value='<%#Eval("Acc_id") %>' />
                    <asp:HiddenField ID="hd_Colour_id" runat="server" Value='<%#Eval("Colour_id") %>' />
                    <asp:HiddenField ID="hd_Type" runat="server" Value='<%#Eval("Type") %>' />
                    <asp:HiddenField ID="hd_Size" runat="server" Value='<%#Eval("Size") %>' />

                </ItemTemplate>
            </telerik:GridTemplateColumn>
            <telerik:GridTemplateColumn HeaderText="Buyer/ Style No." UniqueName="Buyer">
                <HeaderStyle Width="100px" />
                <ItemStyle Width="100px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <FooterStyle Width="100px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <ItemTemplate>
                    <asp:Label ID="lblBuyerStyle" runat="server" Text='<%#Eval("Buyer") %>'></asp:Label>/<asp:Label ID="lbl_STYLENO" runat="server" Text='<%#Eval("STYLENO") %>'></asp:Label>
                </ItemTemplate>
                <FooterTemplate>
                </FooterTemplate>
            </telerik:GridTemplateColumn>
            <telerik:GridTemplateColumn HeaderText="Order No./ Order Dt" UniqueName="PO">
                <HeaderStyle Width="70px" />
                <ItemStyle Width="70px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <FooterStyle Width="70px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <ItemTemplate>
                    <%--<asp:Label ID="Lbl_PONo" runat="server" Text='<%#Eval("PODetail") %>'></asp:Label>--%>
                    <asp:HiddenField ID="HDCompcode" runat="server" Value='<%#Eval("Compcode") %>'></asp:HiddenField>
                    <asp:HiddenField ID="HDPo" runat="server" Value='<%#Eval("Po_NO") %>'></asp:HiddenField>
                    <asp:LinkButton ID="Lbl_PONo" runat="server" Text='<%#Eval("PODetail")  %>' CommandName="POName"></asp:LinkButton>



                </ItemTemplate>
                <FooterTemplate>
                </FooterTemplate>
            </telerik:GridTemplateColumn>
            <telerik:GridTemplateColumn HeaderText="Supplier Name" UniqueName="Vendor">
                <HeaderStyle Width="90px" />
                <ItemStyle Width="90px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <FooterStyle Width="90px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <ItemTemplate>
                    <asp:Label ID="lbl_Vendor" runat="server" Text='<%#Eval("Vendor") %>'></asp:Label>
                </ItemTemplate>
                <FooterTemplate>
                </FooterTemplate>
            </telerik:GridTemplateColumn>
            <telerik:GridTemplateColumn HeaderText="Accessory<br>Type/Size/Color" UniqueName="Item">
                <HeaderStyle Width="100px" />
                <ItemStyle Width="100px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <FooterStyle Width="100px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />

                <ItemTemplate>
                    <asp:Label ID="lbl_Item" runat="server" Text='<%#Eval("MaterialName") %>'></asp:Label>
                </ItemTemplate>
                <FooterTemplate>
                    Total:
                </FooterTemplate>
            </telerik:GridTemplateColumn>

            <telerik:GridTemplateColumn HeaderText="Rate" UniqueName="Rate" Visible="false">
                <HeaderStyle Width="50px" />
                <ItemStyle Width="50px" HorizontalAlign="Right" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <FooterStyle Width="50px" HorizontalAlign="Right" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <ItemTemplate>
                    <asp:Label ID="lbl_Rate" runat="server" Text='<%#GBmethod.ConvertToFloat(Eval("Rate").ToString(),2) %>'></asp:Label>
                </ItemTemplate>
                <FooterTemplate>
                </FooterTemplate>
            </telerik:GridTemplateColumn>

            <telerik:GridTemplateColumn HeaderText="Quantity" ItemStyle-Width="150px" UniqueName="Quantity">
                <ItemStyle HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <FooterStyle HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <HeaderTemplate>
                    <table style="text-align: center; width: 150px;">
                        <tr>
                            <td colspan="3">Quantity</td>
                        </tr>
                        <tr>
                            <td style="width: 50px; padding-right: 5px; text-align: right">Order </td>
                            <td style="width: 50px; padding-left: 20px; text-align: right">Recieved </td>
                            <td style="width: 50px; padding-left: 25px; text-align: right">Balance</td>
                        </tr>
                    </table>
                </HeaderTemplate>
                <ItemStyle HorizontalAlign="Left" />
                <ItemTemplate>
                    <div style="text-align: right; float: left; width: 50px; padding-left: 0px">
                        <asp:Label ID="lbl_order_Qty" runat="server" Text='<%#Eval("ordered_qty") %>'></asp:Label>
                        <br />
                        @
                    <asp:Label ID="lbl_Rate2" runat="server" Text='<%#GBmethod.ConvertToFloat(Eval("Rate").ToString(),2) %>'></asp:Label>
                        <asp:Label ID="lbl_Currency" runat="server" Text='<%# Eval("Currency").ToString() %> '></asp:Label>
                    </div>
                    <div style="text-align: right; float: left; width: 70px; padding-left: 5px">
                        <asp:Label ID="lbl_Rec_Qty" runat="server" Text='<%#GBmethod.ConvertToFloat(Eval("Rec_Qty").ToString(),1) %>'></asp:Label>
                    </div>
                    <div style="text-align: right; float: left; width: 50px; padding-left: 10px">
                        <asp:Label ID="lbl_Bal_Qty" runat="server" Text='<%# GBmethod.ConvertToFloat(Eval("Bal_Qty").ToString(),1) %>'></asp:Label>
                    </div>
                </ItemTemplate>
                <FooterTemplate>
                    <div style="text-align: right; float: left; width: 50px; padding-left: 2px">
                        <asp:Label ID="LblOrderTot" runat="server"></asp:Label>
                    </div>
                    <div style="text-align: right; float: left; width: 70px; padding-left: 5px">
                        <asp:Label ID="LblRecievedTot" runat="server"></asp:Label>
                    </div>
                    <div style="text-align: right; float: left; width: 50px; padding-left: 10px">
                        <asp:Label ID="LblTotBal" runat="server"></asp:Label>
                    </div>
                </FooterTemplate>
            </telerik:GridTemplateColumn>

            <%-- <telerik:GridTemplateColumn HeaderText="Order Qty" UniqueName="Order_Qty">
                <HeaderStyle Width="50px" />
                <ItemStyle Width="50px" HorizontalAlign="Right" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <FooterStyle Width="50px" HorizontalAlign="Right" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <ItemTemplate>
                    <asp:Label ID="lbl_order_Qty" runat="server" Text='<%#Eval("ordered_qty") %>'></asp:Label>
                    @
                    <asp:Label ID="lbl_Rate2" runat="server" Text='<%#Eval("Rate") %>'></asp:Label>
                </ItemTemplate>
            </telerik:GridTemplateColumn>--%>
            <%--    <telerik:GridTemplateColumn HeaderText="Rec. Qty" UniqueName="Rec_Qty">
                <HeaderStyle Width="50px" />
                <ItemStyle Width="50px" HorizontalAlign="Right" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <FooterStyle Width="50px" HorizontalAlign="Right" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <ItemTemplate>
                    <asp:Label ID="lbl_Rec_Qty" runat="server" Text='<%#Eval("Rec_Qty") %>'></asp:Label>
                </ItemTemplate>
            </telerik:GridTemplateColumn>--%>
            <%--  <telerik:GridTemplateColumn HeaderText="Balance Qty" UniqueName="Balance_Qty">
                <HeaderStyle Width="50px" />
                <ItemStyle Width="50px" HorizontalAlign="Right" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <FooterStyle Width="50px" HorizontalAlign="Right" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <ItemTemplate>
                    <asp:Label ID="lbl_Bal_Qty" runat="server" Text='<%# Eval("Bal_Qty") %>'></asp:Label>
                </ItemTemplate>
            </telerik:GridTemplateColumn>--%>
            <telerik:GridTemplateColumn HeaderText="Reorder Qty" UniqueName="Reorder_qty" Visible="false">
                <HeaderStyle Width="50px" />
                <ItemStyle Width="50px" HorizontalAlign="Right" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <FooterStyle Width="50px" HorizontalAlign="Right" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <ItemTemplate>
                    <asp:Label ID="lbl_Reorder_Qty" runat="server" Text='<%#Eval("Reorder_Qty") %>'></asp:Label>
                </ItemTemplate>
                <FooterTemplate>
                    <asp:Label ID="lbl_Reorder_QtyTotal" runat="server"></asp:Label>
                </FooterTemplate>
            </telerik:GridTemplateColumn>
            <telerik:GridTemplateColumn HeaderText="Unit" UniqueName="Unit">
                <HeaderStyle Width="30px" />
                <ItemStyle Width="30px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <FooterStyle Width="30px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <ItemTemplate>
                    <asp:Label ID="lbl_Unit" runat="server" Text='<%#Eval("UOM") %>'></asp:Label>
                </ItemTemplate>
                <FooterTemplate>
                </FooterTemplate>
            </telerik:GridTemplateColumn>
            <telerik:GridTemplateColumn HeaderText="Po Coordinator" UniqueName="Unit">
                <HeaderStyle Width="30px" />
                <ItemStyle Width="30px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <FooterStyle Width="30px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <ItemTemplate>
                    <asp:Label ID="lbl_Po_Coordinator" runat="server" Text='<%#Eval("Po_Coordinator") %>'></asp:Label>
                </ItemTemplate>
                <FooterTemplate>
                </FooterTemplate>
            </telerik:GridTemplateColumn>
            <telerik:GridTemplateColumn UniqueName="DelDate">
                <HeaderStyle Width="70px" HorizontalAlign="Center" />
                <ItemStyle Width="70px" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <FooterStyle Width="70px" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <HeaderTemplate>
                    Delivery Date
                    <br />
                    Start/End
                </HeaderTemplate>
                <ItemTemplate>
                    <asp:Label ID="lbl_Date" runat="server" Text='<%#Eval("Delivery_Date") %>'></asp:Label>

                </ItemTemplate>
                <FooterTemplate>
                </FooterTemplate>
            </telerik:GridTemplateColumn>
            <telerik:GridTemplateColumn UniqueName="RevisedSupplierDate">
                <HeaderStyle Width="110px" HorizontalAlign="Center" />
                <ItemStyle Width="110px" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <FooterStyle Width="110px" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <HeaderTemplate>
                    Revised Supplier Date
                </HeaderTemplate>
                <ItemTemplate>
                    <asp:Label ID="lbl_RevDate" runat="server" Text='<%#Eval("Rev_Del_Date") %>'></asp:Label>
                    <br />
                    <asp:Label ID="lbl_RevDate2" runat="server" Text='<%#Eval("Rev_NuDel_Date") %>'></asp:Label>

                </ItemTemplate>
                <FooterTemplate>
                </FooterTemplate>
            </telerik:GridTemplateColumn>
            <telerik:GridTemplateColumn HeaderText="Delay Remarks" UniqueName="Delay_Remarks">
                <HeaderStyle Width="80px" />
                <ItemStyle Width="80px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <FooterStyle Width="80px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <ItemTemplate>
                    <asp:Label ID="lbl_Delay_Remarks" runat="server" Text='<%#Eval("remark") %>'></asp:Label>
                </ItemTemplate>
                <FooterTemplate>
                </FooterTemplate>
            </telerik:GridTemplateColumn>
        </Columns>
        <HeaderStyle Font-Bold="true" />
    </MasterTableView>
    <GroupingSettings CaseSensitive="False" />
    <ClientSettings>
        <Selecting AllowRowSelect="True" />
    </ClientSettings>
    <FilterMenu EnableTheming="True" Skin="Telerik">
        <CollapseAnimation Duration="200" Type="OutQuint" />
    </FilterMenu>
</telerik:RadGrid>

<div style="width: 100%;">
    <center>
    <div style="width: 400px; text-align: center;" align="center">
        <asp:Literal ID="ltrSummary" runat="server" />
    </div>
        </center>
</div>
