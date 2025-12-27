<%@ Control Language="C#" AutoEventWireup="true" Inherits="TandAapproval_Controls_FabricAcc_Req_StatusReport" Codebehind="FabricAcc_Req_StatusReport.ascx.cs" %>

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
<span
    style="padding-left: 22px; font-weight: 700; font-size: smaller; color: Gray; float: left">Style No :-<asp:Label ID="LblStyle" runat="server"></asp:Label>
    &nbsp; &nbsp; |  &nbsp; &nbsp; Key Number:-
            <asp:Label ID="LblKey" runat="server"></asp:Label></span>
<span style="float: right; padding-right: 80px; vertical-align: central">
    <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/images/printerImage.jpg"
        Height="25px" Width="25px" OnClientClick="javascript:window.print();" CssClass="myButtons" />
    &nbsp;
            <asp:ImageButton ID="ImageButton2" runat="server" ImageUrl="~/images/excel_icon.jpg"
                Height="22px" Width="22px" CssClass="myButtons" Visible="false" /></span>
<br />
<br />
<telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="gv_FabricAcc_Req_StatusReport" runat="server"
    Skin="Office2007" Width="1300" GridLines="none" AutoGenerateColumns="False" AllowSorting="True"
    ShowFooter="false" AllowAutomaticUpdates="True" Style="margin-bottom: 0px; margin-left: 20px; border: none"
    AllowAutomaticInserts="True" EnableViewState="true" ShowHeader="true" OnItemDataBound="gv_FabricAcc_Req_StatusReport_ItemDataBound" OnItemCommand="gv_FabricAcc_Req_StatusReport_ItemCommand">
    <HeaderContextMenu EnableTheming="True">
        <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
    </HeaderContextMenu>
    <MasterTableView AutoGenerateColumns="False" GroupLoadMode="Server" CommandItemDisplay="None" ShowFooter="false">
        <FooterStyle BackColor="#666666" ForeColor="White" />
        <HeaderStyle BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />

        <Columns>
            <telerik:GridTemplateColumn HeaderText="S.No." UniqueName="SrNo">
                <HeaderStyle Width="8px" />
                <ItemStyle Width="8px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <FooterStyle Width="8px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <ItemTemplate>
                    <%# (Container.ItemIndex+1).ToString() %>
                    <asp:HiddenField ID="hd_Mat_id" runat="server" Value='<%#Eval("Mat_ID") %>' />
                    <asp:HiddenField ID="hd_Colour_id" runat="server" Value='<%#Eval("Colour") %>' />
                    <asp:HiddenField ID="hd_AccType" runat="server" Value='<%#Eval("AccType") %>' />
                    <asp:HiddenField ID="hd_Size" runat="server" Value='<%#Eval("Size") %>' />
                    <asp:HiddenField ID="hd_Color" runat="server" Value='<%#Eval("Quality") %>' />
                    <asp:HiddenField ID="hd_Print" runat="server" Value='<%#Eval("Print") %>' />
                    <asp:HiddenField ID="hd_Compcode" runat="server" Value='<%#Eval("Compcode") %>' />
                    <asp:HiddenField ID="hd_MatType" runat="server" Value='<%#Eval("MatType") %>' />
                </ItemTemplate>
            </telerik:GridTemplateColumn>
            <telerik:GridTemplateColumn HeaderText="Req. No." UniqueName="Req_No">
                <HeaderStyle Width="70px" />
                <ItemStyle Width="70px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <FooterStyle Width="70px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <ItemTemplate>
                    <asp:LinkButton ID="Lbl_Req_No" runat="server" Text='<%#Eval("Req_No") %>' CommandName="LblReq_No"></asp:LinkButton>
                </ItemTemplate>
            </telerik:GridTemplateColumn>
            <telerik:GridTemplateColumn HeaderText="Req_Date" UniqueName="Req_Date">
                <HeaderStyle Width="100px" />
                <ItemStyle Width="100px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <FooterStyle Width="100px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <ItemTemplate>
                    <asp:Label ID="lbl_Req_Date" runat="server" Text='<%#Eval("Req_Date") %>'></asp:Label>
                </ItemTemplate>
            </telerik:GridTemplateColumn>
            <telerik:GridTemplateColumn HeaderText="Buyer" UniqueName="Buyer">
                <HeaderStyle Width="100px" />
                <ItemStyle Width="100px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <FooterStyle Width="100px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />

                <ItemTemplate>
                    <asp:Label ID="lbl_Buyer" runat="server" Text='<%#Eval("Buyer") %>'></asp:Label>
                </ItemTemplate>
            </telerik:GridTemplateColumn>
            <telerik:GridTemplateColumn HeaderText="Style" UniqueName="Style">
                <HeaderStyle Width="90px" />
                <ItemStyle Width="90px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <FooterStyle Width="90px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <ItemTemplate>
                    <asp:Label ID="lbl_Style" runat="server" Text='<%#Eval("Style") %>'></asp:Label>
                </ItemTemplate>
            </telerik:GridTemplateColumn>
            <telerik:GridTemplateColumn HeaderText="Item" UniqueName="Item">
                <HeaderStyle Width="150px" />
                <ItemStyle Width="150px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <FooterStyle Width="150px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <ItemTemplate>
                    <asp:Label ID="lbl_Item" runat="server" Text='<%#Eval("MaterialName") %>'></asp:Label>
                </ItemTemplate>
            </telerik:GridTemplateColumn>
            <telerik:GridTemplateColumn HeaderText="Process" UniqueName="Process">
                <HeaderStyle Width="50px" />
                <ItemStyle Width="50px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <FooterStyle Width="50px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <ItemTemplate>
                    <asp:Label ID="lbl_Process" runat="server" Text='<%#Eval("Process") %>'></asp:Label>
                </ItemTemplate>
            </telerik:GridTemplateColumn>
            <telerik:GridTemplateColumn HeaderText="Req. Qty" UniqueName="Req_Qty">
                <HeaderStyle Width="50px" />
                <ItemStyle Width="50px" HorizontalAlign="Right" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <FooterStyle Width="50px" HorizontalAlign="Right" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <ItemTemplate>
                    <asp:Label ID="lbl_Req_Qty" runat="server" Text='<%#Eval("Req_Qty") %>'></asp:Label>
                </ItemTemplate>
            </telerik:GridTemplateColumn>
            <telerik:GridTemplateColumn HeaderText="Unit" UniqueName="Unit">
                <HeaderStyle Width="30px" />
                <ItemStyle Width="30px" HorizontalAlign="Right" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <FooterStyle Width="30px" HorizontalAlign="Right" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <ItemTemplate>
                    <asp:Label ID="lbl_Unit" runat="server" Text='<%# Eval("UNITS") %>'></asp:Label>
                </ItemTemplate>
            </telerik:GridTemplateColumn>
        <%--    <telerik:GridTemplateColumn HeaderText="Extra Qty" UniqueName="Extra_qty">
                <HeaderStyle Width="50px" />
                <ItemStyle Width="50px" HorizontalAlign="Right" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <FooterStyle Width="50px" HorizontalAlign="Right" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <ItemTemplate>
                    <asp:Label ID="lbl_Extra_qty" runat="server" Text='<%#Eval("Extra_Qty") %>'></asp:Label>
                </ItemTemplate>
            </telerik:GridTemplateColumn>--%>
            <telerik:GridTemplateColumn HeaderText="Po Qty" UniqueName="Po_Qty">
                <HeaderStyle Width="50px" />
                <ItemStyle Width="50px" HorizontalAlign="Right" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <FooterStyle Width="50px" HorizontalAlign="Right" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <ItemTemplate>
                    <asp:Label ID="lbl_Po_Qty" runat="server" Text='<%#Eval("PO_Qty") %>'></asp:Label>
                </ItemTemplate>
            </telerik:GridTemplateColumn>
            <telerik:GridTemplateColumn UniqueName="Po No.">
                <HeaderStyle Width="70px" />
                <ItemStyle Width="70px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <FooterStyle Width="70px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <HeaderTemplate>
                    PO No.
                </HeaderTemplate>
                <ItemTemplate>
                    <asp:Label ID="lbl_PO_No" runat="server" Text='<%#Eval("PO_NO") %>'></asp:Label>
                </ItemTemplate>
            </telerik:GridTemplateColumn>
            <telerik:GridTemplateColumn HeaderText="PO Date" UniqueName="PO_Date">
                <HeaderStyle Width="80px" />
                <ItemStyle Width="80px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <FooterStyle Width="80px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <ItemTemplate>
                    <asp:Label ID="lbl_PO_Date" runat="server" Text='<%#Eval("PO_Date") %>'></asp:Label>
                </ItemTemplate>
            </telerik:GridTemplateColumn>
            <telerik:GridTemplateColumn HeaderText="Status" UniqueName="Status">
                <HeaderStyle Width="80px" />
                <ItemStyle Width="80px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <FooterStyle Width="80px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <ItemTemplate>
                    <asp:Label ID="lbl_Status" runat="server" Text='<%#Eval("status") %>'></asp:Label>
                </ItemTemplate>
            </telerik:GridTemplateColumn>
            <telerik:GridTemplateColumn HeaderText="Authorized By" UniqueName="Authorized_By">
                <HeaderStyle Width="80px" />
                <ItemStyle Width="80px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <FooterStyle Width="80px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <ItemTemplate>
                    <asp:Label ID="lbl_Authorized_By" runat="server" Text='<%#Eval("AuthorizedBy") %>'></asp:Label>
                </ItemTemplate>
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

