<%@ Control Language="C#" AutoEventWireup="true" Inherits="ExportOrder_Controls_OrderBreakUpUC" Codebehind="OrderBreakUpUC.ascx.cs" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<%@ Register src="../../Global_Control/BuyerOrderHeader.ascx" tagname="BuyerOrderHeader" tagprefix="uc1" %>

<script language="javascript" type="text/javascript">

    function checkNumeric(control) {
        if (isNaN(control.value)) {
            alert('Please enter  numeric/decimal value.');
            control.value = "0";
            control.focus();
        }

    }

</script>

<style>
    .textbox3 {
     /*background-image: url(images/bg.png);*/
        border: 1px solid #6297BC;
        width: 30px;
        text-align: right;
        tab-size: 4px;
        color: #6297BC;
        height: 13px;
    }

    .TrStyle {
        border-bottom-style: solid;
        border-width: thin;
        border-bottom-color: #D08AD9;
    }

    .Button {
        font-family: Calibri;
        font-size: 12px;
        color: white;
        font-weight: bold;
        height: 30px;
        width: 70px;
        background-color: gray;
    }
</style>

<table style="width:910px">
    <tr>
        <td>
            <uc1:BuyerOrderHeader ID="BuyerOrderHeader1" runat="server" />
        </td>
    </tr>
    <tr>
        <td style="text-align: right">
            <asp:Button ID="btn_Update" runat="server" Text="Update" CssClass="Button" OnClick="btn_Update_Click" />
        </td>
    </tr>
    <tr>
        <td id="hidepanel" colspan="6">
            <telerik:RadGrid ID="RadGrid_OrderBreakup" runat="server" Skin="Office2007" Width="900px" AutoGenerateColumns="false" OnItemDataBound="RadGrid_OrderBreakup_ItemDataBound">
                <MasterTableView>
                    <Columns>
                        <telerik:GridTemplateColumn HeaderText="EDP No." HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left">
                            <ItemTemplate>
                                <asp:Label ID="lbl_EDPNo" runat="server" Text='<%#Eval("EDPNo") %>'></asp:Label><br />
                                <asp:Label ID="lbl_Shipped_Status" runat="server" Text='<%#Eval("Shipp_Status") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="PO No." HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left">
                            <ItemTemplate>
                                <asp:Label ID="lbl_PONo" runat="server" Text='<%#Eval("PONo") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Country" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left">
                            <ItemTemplate>
                                <asp:Label ID="lbl_Country" runat="server" Text='<%#Eval("Country") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Fabric" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left">
                            <ItemTemplate>
                                <asp:Label ID="Label1" runat="server" Text='<%#Eval("Fabric") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Print" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left">
                            <ItemTemplate>
                                <asp:Label ID="lbl_Print" runat="server" Text='<%#Eval("Print") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Color" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left">
                            <ItemTemplate>
                                <asp:Label ID="lbl_Color" runat="server" Text='<%#Eval("Color") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Quality" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left">
                            <ItemTemplate>
                                <asp:Label ID="lbl_Quality" runat="server" Text='<%#Eval("Quality") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Desc" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left">
                            <ItemTemplate>
                                <asp:Label ID="lbl_Desc" runat="server" Text='<%#Eval("Desc") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Ex Factory Date" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left">
                            <ItemTemplate>
                                <asp:Label ID="lbl_ExFactoryDate" runat="server" Text='<%#Eval("ExFactoryDate") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Ex Country Date" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left">
                            <ItemTemplate>
                                <asp:Label ID="lbl_ExCountryDate" runat="server" Text='<%#Eval("ExCountryDate") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Permises" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left">
                            <ItemTemplate>
                                <asp:Label ID="lbl_Permises" runat="server" Text='<%#Eval("PREMISES") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Qty" HeaderStyle-HorizontalAlign="Right" ItemStyle-HorizontalAlign="Right">
                            <ItemTemplate>
                                <asp:Label ID="lbl_Qty" runat="server" Text='<%#Eval("Qty") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Extra %" HeaderStyle-HorizontalAlign="Right" ItemStyle-HorizontalAlign="Right" ItemStyle-Width="65px">
                            <ItemTemplate>
                                <asp:HiddenField ID="HExtraper" runat="server" Value='<%#Eval("ExtraPer") %>' />                               
                                <asp:TextBox ID="txt_Extra" runat="server" Width="35px" onKeyup="checkNumeric(this);" CssClass="textbox3"></asp:TextBox>&nbsp;&nbsp;
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                    </Columns>
                </MasterTableView>
            </telerik:RadGrid>
        </td>
    </tr>
</table>


 