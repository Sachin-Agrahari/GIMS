<%@ Control Language="C#" AutoEventWireup="true" Inherits="TandAapproval_Controls_Order_Issue" Codebehind="Order_Issue.ascx.cs" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<script type="text/javascript">
    function printDiv(divID) {
        //Get the HTML of div
        var divElements = document.getElementById(divID).innerHTML;
        //Get the HTML of whole page
        var oldPage = document.body.innerHTML;

        //Reset the page's HTML with div's HTML only
        document.body.innerHTML =
          "<html><head><title></title></head><body>" +
          divElements + "</body>";
        //Print Page
        window.print();
        //Restore orignal HTML
        document.body.innerHTML = oldPage;
    }
</script>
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
<div id="DivOrd_Issue" style="width: 700px">
    <table style="width: 700px;">
        <tr>

            <td style="width: 200px;"></td>
            <td style="width: 400px; text-align: center">
                <asp:Label ID="LblCompName" runat="server" Font-Bold="true" Font-Size="Larger"></asp:Label><br />
                <asp:Label ID="LblAddress" runat="server"></asp:Label><br />
                <asp:Label ID="LblRepName" runat="server" Font-Bold="true" Font-Size="Medium" Text="FABRIC RECIEVE PO-STATUS REPORT "></asp:Label>
            </td>

            <td style="width: 100px;"></td>

        </tr>
        <tr></tr>

        <tr>
            <td style="width: 200px; padding-left: 20px; font-weight: 700; color: Gray"><b>PO No :-</b><asp:Label ID="LblPoNo" runat="server" Font-Size="Smaller"></asp:Label>
            </td>
            <td style="width: 400px; color: Gray"><b>Fabric:-</b>
                <asp:Label ID="LblFab" runat="server" Font-Size="Smaller"></asp:Label></td>

            <td style="width: 100px; font-size: smaller; color: Gray">
                <asp:Label ID="LblParty" runat="server" Visible="false"></asp:Label></td>
        </tr>

        <tr>
            <td style="width: 200px; padding-left: 20px; font-weight: 700; color: Gray"><b>Style No :-</b><asp:Label ID="LblStyle" runat="server" Font-Size="Smaller"></asp:Label>
            </td>

            <td style="width: 400px; font-weight: 600; color: Gray"><b>Key_Number:-</b>
                <asp:Label ID="LblKey" runat="server" Font-Size="Smaller"></asp:Label>

            </td>
            <td style="width: 100px;">&nbsp;
            <asp:ImageButton ID="ImageButton2" runat="server" ImageUrl="~/images/excel_icon.jpg"
                Height="22px" Width="22px" CssClass="myButtons" Visible="false" />

                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            &nbsp;&nbsp;
                <asp:ImageButton ID="ImageButton3" runat="server" ImageUrl="~/images/printerImage.jpg"
                    Height="25px" Width="25px" OnClientClick="javascript:printDiv('DivOrd_Issue');" CssClass="myButtons" />

                <%-- <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/images/printerImage.jpg"
                Height="25px" Width="25px" OnClientClick="javascript:window.print();" CssClass="myButtons" />--%>
            </td>
        </tr>
    </table>


    <telerik:RadGrid ID="RdGridOrderIssueOnly" runat="server" AllowAutomaticInserts="True" AllowAutomaticUpdates="True" AllowSorting="True" AutoGenerateColumns="False" EnableViewState="true" GridLines="none" GroupingSettings-CaseSensitive="false" OnItemDataBound="RdGridOrderIssueOnly_ItemDataBound" ShowFooter="True" ShowHeader="true" Skin="Office2007" Style="margin-bottom: 0px; margin-left: 20px" Width="700">
        <HeaderContextMenu EnableTheming="True">
            <CollapseAnimation Duration="200" Type="OutQuint" />
        </HeaderContextMenu>
        <MasterTableView AutoGenerateColumns="False" GroupLoadMode="Server">
            <RowIndicatorColumn>
                <HeaderStyle Width="20px" />
            </RowIndicatorColumn>
            <ExpandCollapseColumn>
                <HeaderStyle Width="20px" />
            </ExpandCollapseColumn>
            <FooterStyle BackColor="#666666" ForeColor="White" />
            <CommandItemTemplate>
                <asp:Button ID="btnSubmit" runat="server" CssClass="button" Text="Submit" />
            </CommandItemTemplate>
            <Columns>
                <telerik:GridTemplateColumn HeaderText="Challan No" ItemStyle-Width="20px" UniqueName="GrnNo"
                    ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="Gray"
                    HeaderStyle-BorderStyle="Solid" HeaderStyle-BorderWidth="1px" HeaderStyle-BorderColor="Gray"
                    FooterStyle-BorderStyle="Solid" FooterStyle-BorderWidth="1px" FooterStyle-BorderColor="Gray">
                    <HeaderTemplate>
                        Challan No
                    </HeaderTemplate>
                    <ItemStyle HorizontalAlign="Left" />
                    <ItemTemplate>
                        <asp:Label ID="LblGrNNo" runat="server" Text='<%#Eval("Challanno") %>'></asp:Label>
                        <asp:HiddenField ID="HFabType" runat="server" Value='<%#Eval("FabType") %>' />
                        <asp:HiddenField ID="HPono" runat="server" Value='<%#Eval("Po_No") %>' />
                        <asp:HiddenField ID="Hsupname" runat="server" Value='<%#Eval("SupName") %>' />
                        <%-- <asp:HiddenField ID="Hfabtype" runat="server"  value='<%#Eval("FabType") %>' />--%>
                    </ItemTemplate>
                </telerik:GridTemplateColumn>
                <telerik:GridTemplateColumn HeaderText="Date" ItemStyle-Width="20px" UniqueName="GDate"
                    ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="Gray"
                    HeaderStyle-BorderStyle="Solid" HeaderStyle-BorderWidth="1px" HeaderStyle-BorderColor="Gray"
                    FooterStyle-BorderStyle="Solid" FooterStyle-BorderWidth="1px" FooterStyle-BorderColor="Gray">
                    <HeaderTemplate>
                        Challan Date
                    </HeaderTemplate>
                    <ItemStyle HorizontalAlign="Left" />
                    <ItemTemplate>
                        <asp:Label ID="LblGDate" runat="server" Text='<%#Eval("Challandt","{0:dd-MMM-yyyy}") %>'></asp:Label>
                    </ItemTemplate>
                </telerik:GridTemplateColumn>
                <telerik:GridTemplateColumn HeaderText="Quantity" ItemStyle-Width="10px" UniqueName="Quantity"
                    ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="Gray"
                    HeaderStyle-BorderStyle="Solid" HeaderStyle-BorderWidth="1px" HeaderStyle-BorderColor="Gray"
                    FooterStyle-BorderStyle="Solid" FooterStyle-BorderWidth="1px" FooterStyle-BorderColor="Gray">
                    <HeaderTemplate>
                        Quantity
                    </HeaderTemplate>
                    <ItemStyle HorizontalAlign="Right" />
                    <ItemTemplate>
                        <asp:Label ID="LblQTY" runat="server" Text='<%#GBmethod.ConvertToFloat(Eval("Qty_issue").ToString(),1) %>'></asp:Label>
                    </ItemTemplate>
                    <FooterStyle HorizontalAlign="Right" />
                    <FooterTemplate>
                        <asp:Label ID="LblQTYTOT" runat="server"></asp:Label>
                    </FooterTemplate>
                </telerik:GridTemplateColumn>
                <telerik:GridTemplateColumn HeaderText="UOM" ItemStyle-Width="10px" UniqueName="UOM"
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
                <telerik:GridTemplateColumn HeaderText="Width" ItemStyle-Width="10px" UniqueName="Width"
                    ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="Gray"
                    HeaderStyle-BorderStyle="Solid" HeaderStyle-BorderWidth="1px" HeaderStyle-BorderColor="Gray"
                    FooterStyle-BorderStyle="Solid" FooterStyle-BorderWidth="1px" FooterStyle-BorderColor="Gray">
                    <HeaderTemplate>
                        Width
                    </HeaderTemplate>
                    <ItemStyle HorizontalAlign="right" />
                    <ItemTemplate>
                        <asp:Label ID="LblWidth" runat="server" Text='<%#Eval("Width") %>'></asp:Label>
                    </ItemTemplate>
                </telerik:GridTemplateColumn>
                <telerik:GridTemplateColumn HeaderText="Supplier Name" ItemStyle-Width="120px" UniqueName="SupName"
                    ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="Gray"
                    HeaderStyle-BorderStyle="Solid" HeaderStyle-BorderWidth="1px" HeaderStyle-BorderColor="Gray"
                    FooterStyle-BorderStyle="Solid" FooterStyle-BorderWidth="1px" FooterStyle-BorderColor="Gray">
                    <HeaderTemplate>
                        Supplier Name
                    </HeaderTemplate>
                    <ItemStyle HorizontalAlign="Left" />
                    <ItemTemplate>
                        <asp:Label ID="LblPartyname" runat="server" Text='<%#Eval("PARTYNAME") %>'></asp:Label>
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
</div>


