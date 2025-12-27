<%@ Control Language="C#" AutoEventWireup="true" Inherits="TandAapproval_Controls_Order_IssueRec_Both" Codebehind="Order_IssueRec_Both.ascx.cs" %>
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

<div id="DivSummary">
    <table style="width: 700px">
        <tr>

            <td style="width: 50px;"></td>
            <td style="width: 600px; text-align: center">
                <asp:Label ID="LblCompName" runat="server" Font-Bold="true" Font-Size="Larger"></asp:Label><br />
                <asp:Label ID="LblAddress" runat="server"></asp:Label><br />
                <asp:Label ID="LblRepName" runat="server" Font-Bold="true" Font-Size="Medium" Text="ORDER WISE ISSUE/RECIEVE REPORT "></asp:Label>
            </td>

            <td style="width: 50px;"></td>

        </tr>
        <tr></tr>
        <tr></tr>
        <tr>


            <td style="width: 200px; padding-left: 20px; font-weight: 700; color: Gray">
                <b>Style No :-</b><asp:Label ID="LblStyle" runat="server" Font-Size="Smaller"></asp:Label>
            </td>
            <td style="font-weight: 700; color: Gray"><b>Key_Number:-</b>
                <asp:Label ID="LblKey" runat="server" Font-Size="Smaller"></asp:Label></td>

        </tr>
        <tr>
            <td style="width: 250px; padding-left: 20px; font-weight: 700; color: Gray"><b>PO No:-</b>
                <asp:Label ID="LblPONO" runat="server" Font-Size="Smaller"></asp:Label>
            </td>
            <td style="width: 300px; font-weight: 700; color: Gray"><b>Fabric :-</b>
                <asp:Label ID="LblFabric" runat="server" Font-Size="Smaller"></asp:Label>
            </td>
            <td style="width: 150px; text-align: right; font-weight: 700; font-size: smaller; color: Gray">
                <asp:Label ID="LblOrderQty" runat="server" Visible="false"></asp:Label>

            </td>
            <td style="width: 150px; text-align: LEFT; padding-left: 20px">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
           <asp:ImageButton ID="ImageButton3" runat="server" ImageUrl="~/images/printerImage.jpg"
               Height="25px" Width="25px" OnClientClick="javascript:printDiv('DivSummary');" CssClass="myButtons" />

                <%--   <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/images/printerImage.jpg"
                Height="25px" Width="25px" OnClientClick="javascript:window.print();" CssClass="myButtons" />--%>
            &nbsp;
            <asp:ImageButton ID="ImageButton2" runat="server" ImageUrl="~/images/excel_icon.jpg"
                Height="22px" Width="22px" CssClass="myButtons" Visible="false" />

            </td>
        </tr>
    </table>

    <asp:HiddenField ID="HCountRecord" runat="server" />
    <asp:DataList ID="DataListOrder" runat="server" OnItemDataBound="DataListOrder_ItemDataBound" Width="650px">
        <ItemTemplate>
            <asp:HiddenField ID="HPONo" runat="server" Value='<%#Eval("Po_no") %>' />
            <asp:HiddenField ID="HTypeFab" runat="server" Value='<%#Eval("FabType") %>' />

            <asp:HiddenField ID="HFabId" runat="server" Value='<%#Eval("FabID") %>' />
            <asp:HiddenField ID="HColorId" runat="server" Value='<%#Eval("ColorId") %>' />
            <asp:HiddenField ID="HPrintID" runat="server" Value='<%#Eval("PrintId") %>' />
            <asp:HiddenField ID="HQualityId" runat="server" Value='<%#Eval("QaulityId") %>' />


            <telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="RdGridIssue" runat="server"
                Skin="Office2007" Width="650" GridLines="none" AutoGenerateColumns="False" AllowSorting="True"
                ShowFooter="True" AllowAutomaticUpdates="True" Style="margin-bottom: 0px; margin-left: 20px"
                AllowAutomaticInserts="True" EnableViewState="true" OnItemDataBound="RdGridIssue_ItemDataBound">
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
                    <HeaderStyle VerticalAlign="Top" />
                    <FooterStyle BackColor="#666666" ForeColor="White" />
                    <CommandItemTemplate>
                    </CommandItemTemplate>
                    <Columns>

                        <telerik:GridTemplateColumn ItemStyle-Width="55px" UniqueName="ChallanNo"
                            ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="Gray"
                            HeaderStyle-BorderStyle="Solid" HeaderStyle-BorderWidth="1px" HeaderStyle-BorderColor="Gray"
                            FooterStyle-BorderStyle="Solid" FooterStyle-BorderWidth="1px" FooterStyle-BorderColor="Gray">
                            <HeaderTemplate>
                                Challan No.
                            </HeaderTemplate>
                            <ItemStyle HorizontalAlign="Left" />
                            <ItemTemplate>
                                <asp:Label ID="LblChallan" runat="server" Text='<%#Eval("Challanno")%>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn UniqueName="ChallanDate" ItemStyle-Width="20px"
                            ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="Gray"
                            HeaderStyle-BorderStyle="Solid" HeaderStyle-BorderWidth="1px" HeaderStyle-BorderColor="Gray"
                            FooterStyle-BorderStyle="Solid" FooterStyle-BorderWidth="1px" FooterStyle-BorderColor="Gray">
                            <HeaderTemplate>
                                Challan Date
                            </HeaderTemplate>
                            <HeaderStyle HorizontalAlign="Left" />
                            <ItemStyle HorizontalAlign="Left" />
                            <FooterStyle HorizontalAlign="Left" />
                            <ItemTemplate>
                                <asp:Label ID="LblChDate" runat="server" Text='<%#Eval("challanDt","{0:dd-MMM-yyyy}") %>'></asp:Label>
                            </ItemTemplate>
                            <FooterTemplate>
                                <asp:Label ID="LblTot" runat="server" Text="Total:-"></asp:Label>
                            </FooterTemplate>
                        </telerik:GridTemplateColumn>



                        <telerik:GridTemplateColumn UniqueName="Width" ItemStyle-Width="20px"
                            ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="Gray"
                            HeaderStyle-BorderStyle="Solid" HeaderStyle-BorderWidth="1px" HeaderStyle-BorderColor="Gray"
                            FooterStyle-BorderStyle="Solid" FooterStyle-BorderWidth="1px" FooterStyle-BorderColor="Gray">
                            <HeaderTemplate>
                                Width    
                            </HeaderTemplate>
                            <HeaderStyle HorizontalAlign="Right" />
                            <ItemStyle HorizontalAlign="Right" />
                            <FooterStyle HorizontalAlign="Right" />
                            <ItemTemplate>
                                <asp:Label ID="LblWidth" runat="server" Text='<%#Eval("Width")%>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>

                        <telerik:GridTemplateColumn UniqueName="UOM" ItemStyle-Width="20px"
                            ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="Gray"
                            HeaderStyle-BorderStyle="Solid" HeaderStyle-BorderWidth="1px" HeaderStyle-BorderColor="Gray"
                            FooterStyle-BorderStyle="Solid" FooterStyle-BorderWidth="1px" FooterStyle-BorderColor="Gray">
                            <HeaderTemplate>
                                UOM    
                            </HeaderTemplate>
                            <HeaderStyle HorizontalAlign="Right" />
                            <ItemStyle HorizontalAlign="Right" />
                            <FooterStyle HorizontalAlign="Right" />
                            <ItemTemplate>
                                <asp:Label ID="LblUOM" runat="server" Text='<%#Eval("UOM") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>

     <%--                   <telerik:GridTemplateColumn UniqueName="Quantity" ItemStyle-Width="20px"
                            ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="Gray"
                            HeaderStyle-BorderStyle="Solid" HeaderStyle-BorderWidth="1px" HeaderStyle-BorderColor="Gray"
                            FooterStyle-BorderStyle="Solid" FooterStyle-BorderWidth="1px" FooterStyle-BorderColor="Gray">
                            <HeaderTemplate>
                                Quantity
                            </HeaderTemplate>
                            <HeaderStyle HorizontalAlign="Right" />
                            <ItemStyle HorizontalAlign="Right" />
                            <FooterStyle HorizontalAlign="Right" />
                            <ItemTemplate>
                                <asp:Label ID="LblIssueQty" runat="server" Text='<%#GBmethod.ConvertToFloat(Eval("Qty_issue").ToString(),1) %>'></asp:Label>
                                <asp:Label ID="LblIssueQty1" runat="server" Text='<%#Eval("Qty_issue1") %>' Visible="false"></asp:Label>
                            </ItemTemplate>
                            <FooterTemplate>
                                <asp:Label ID="LblIssueTotQty" runat="server"></asp:Label>
                            </FooterTemplate>
                        </telerik:GridTemplateColumn>--%>



                        <telerik:GridTemplateColumn UniqueName="Supplier" ItemStyle-Width="255px"
                            ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="Gray"
                            HeaderStyle-BorderStyle="Solid" HeaderStyle-BorderWidth="1px" HeaderStyle-BorderColor="Gray"
                            FooterStyle-BorderStyle="Solid" FooterStyle-BorderWidth="1px" FooterStyle-BorderColor="Gray">
                            <HeaderTemplate>
                                Supplier Name     
                            </HeaderTemplate>
                            <HeaderStyle HorizontalAlign="Left" />
                            <ItemStyle HorizontalAlign="Left" />
                            <FooterStyle HorizontalAlign="Left" />
                            <ItemTemplate>
                                <asp:Label ID="LblSupName" runat="server" Text='<%#Eval("SupName") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>

                           <telerik:GridTemplateColumn UniqueName="L Size" ItemStyle-Width="65px"
                            ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="Gray"
                            HeaderStyle-BorderStyle="Solid" HeaderStyle-BorderWidth="1px" HeaderStyle-BorderColor="Gray"
                            FooterStyle-BorderStyle="Solid" FooterStyle-BorderWidth="1px" FooterStyle-BorderColor="Gray">
                            <HeaderTemplate>
                                L Size 
                            </HeaderTemplate>
                            <HeaderStyle HorizontalAlign="Right"  />
                            <ItemStyle HorizontalAlign="Right"  />
                            <FooterStyle HorizontalAlign="Right" />
                            <ItemTemplate>
                                <asp:Label ID="lblLSize" runat="server" Text='<%#Eval("L_Size") %>'></asp:Label>
                            </ItemTemplate>
                            </telerik:GridTemplateColumn>

                          <telerik:GridTemplateColumn UniqueName="Net" ItemStyle-Width="65px"
                            ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="Gray"
                            HeaderStyle-BorderStyle="Solid" HeaderStyle-BorderWidth="1px" HeaderStyle-BorderColor="Gray"
                            FooterStyle-BorderStyle="Solid" FooterStyle-BorderWidth="1px" FooterStyle-BorderColor="Gray">
                            <HeaderTemplate>
                                Net 
                            </HeaderTemplate>
                            <HeaderStyle HorizontalAlign="Right"  />
                            <ItemStyle HorizontalAlign="Right"  />
                            <FooterStyle HorizontalAlign="Right" />
                            <ItemTemplate>
                                <asp:Label ID="lblLNet" runat="server" Text='<%#Eval("Net") %>'></asp:Label>
                            </ItemTemplate>
                                <FooterTemplate>
                                <asp:Label ID="LblIssueTotQty" runat="server"></asp:Label>
                            </FooterTemplate>
                         </telerik:GridTemplateColumn>


                        <telerik:GridTemplateColumn UniqueName="Remark" ItemStyle-Width="65px"
                            ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="Gray"
                            HeaderStyle-BorderStyle="Solid" HeaderStyle-BorderWidth="1px" HeaderStyle-BorderColor="Gray"
                            FooterStyle-BorderStyle="Solid" FooterStyle-BorderWidth="1px" FooterStyle-BorderColor="Gray">
                            <HeaderTemplate>
                                Remark 
                            </HeaderTemplate>
                            <HeaderStyle HorizontalAlign="Left" />
                            <ItemStyle HorizontalAlign="Left" />
                            <FooterStyle HorizontalAlign="Left" />
                            <ItemTemplate>
                                <asp:Label ID="LblGreyIssue" runat="server" Text="Grey Issue"></asp:Label>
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

            <table style="width: 700px">
                <tr>
                    <td style="width: 15px;"></td>
                    <td style="width: 500px; font-weight: 700; color: Gray"><b>Fabric :-</b>
                        <asp:Label ID="LblIsRecFabric" runat="server" Font-Size="Smaller"></asp:Label>
                    </td>
                    <td style="width: 200px; text-align: right; font-weight: 700; color: Gray"><b>Order Qty:-</b>
                        <asp:Label ID="LblOrderIsRecQty" runat="server" Font-Size="Smaller"></asp:Label>

                    </td>
                    <td style="width: 25px;"></td>
                </tr>
            </table>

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
                    <HeaderStyle VerticalAlign="Top" />
                    <FooterStyle BackColor="#666666" ForeColor="White" />
                    <CommandItemTemplate>
                        <asp:Button ID="btnSubmit" runat="server" Text="Submit" CssClass="button" />

                    </CommandItemTemplate>
                    <Columns>

                        <telerik:GridTemplateColumn HeaderText="Grn No/ Challan No" ItemStyle-Width="55px" UniqueName="GrnNo"
                            ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="Gray"
                            HeaderStyle-BorderStyle="Solid" HeaderStyle-BorderWidth="1px" HeaderStyle-BorderColor="Gray"
                            FooterStyle-BorderStyle="Solid" FooterStyle-BorderWidth="1px" FooterStyle-BorderColor="Gray">
                            <HeaderTemplate>
                                Grn No/ Challan No
                            </HeaderTemplate>
                            <ItemStyle HorizontalAlign="Left" />
                            <ItemTemplate>
                                <asp:Label ID="LblGrNNo" runat="server" Text='<%#Eval("PO_NO") %>'></asp:Label>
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

                        <telerik:GridTemplateColumn HeaderText="Issue Quantity" UniqueName="IssueQuantity"
                            ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="Gray"
                            HeaderStyle-BorderStyle="Solid" HeaderStyle-BorderWidth="1px" HeaderStyle-BorderColor="Gray"
                            FooterStyle-BorderStyle="Solid" FooterStyle-BorderWidth="1px" FooterStyle-BorderColor="Gray">
                            <HeaderTemplate>
                                Issue  Quantity
                            </HeaderTemplate>
                            <HeaderStyle HorizontalAlign="Right" Width="20px" />
                            <ItemStyle HorizontalAlign="Right" Width="20px" />
                            <FooterStyle HorizontalAlign="Right" Width="20px" />
                            <ItemTemplate>
                                <asp:Label ID="LblQTY" runat="server" Text='<%# GBmethod.ConvertToFloat(Eval("Qty_issue").ToString(),1) %>'></asp:Label>
                            </ItemTemplate>
                            <FooterTemplate>
                                <asp:Label ID="LblQTYTOT1" runat="server"></asp:Label>
                            </FooterTemplate>
                        </telerik:GridTemplateColumn>


                        <telerik:GridTemplateColumn HeaderText="Recieve Quantity" UniqueName="RecQuantity"
                            ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="Gray"
                            HeaderStyle-BorderStyle="Solid" HeaderStyle-BorderWidth="1px" HeaderStyle-BorderColor="Gray"
                            FooterStyle-BorderStyle="Solid" FooterStyle-BorderWidth="1px" FooterStyle-BorderColor="Gray">
                            <HeaderTemplate>
                                Recieve Quantity
                            </HeaderTemplate>
                            <HeaderStyle HorizontalAlign="Right" Width="20px" />
                            <ItemStyle HorizontalAlign="Right" Width="20px" />
                            <FooterStyle HorizontalAlign="Right" Width="20px" />
                            <ItemTemplate>
                                <asp:Label ID="LblRecQTY" runat="server" Text='<%# GBmethod.ConvertToFloat(Eval("Recvd_qty").ToString(),1) %>'></asp:Label>
                            </ItemTemplate>
                            <FooterTemplate>
                                <asp:Label ID="LblRecQTYTOT" runat="server"></asp:Label>
                            </FooterTemplate>
                        </telerik:GridTemplateColumn>

                        <telerik:GridTemplateColumn HeaderText="Running Balance" UniqueName="BalQuantity"
                            ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="Gray"
                            HeaderStyle-BorderStyle="Solid" HeaderStyle-BorderWidth="1px" HeaderStyle-BorderColor="Gray"
                            FooterStyle-BorderStyle="Solid" FooterStyle-BorderWidth="1px" FooterStyle-BorderColor="Gray">
                            <HeaderTemplate>
                                Running Balance
                            </HeaderTemplate>
                            <HeaderStyle HorizontalAlign="Right" Width="20px" />
                            <ItemStyle HorizontalAlign="Right" Width="20px" />
                            <FooterStyle HorizontalAlign="Right" Width="20px" />
                            <ItemTemplate>
                                <asp:Label ID="LblBalQTY" runat="server"></asp:Label>
                            </ItemTemplate>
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

                        <telerik:GridTemplateColumn HeaderText="Width" ItemStyle-Width="20px" UniqueName="Width"
                            ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="Gray"
                            HeaderStyle-BorderStyle="Solid" HeaderStyle-BorderWidth="1px" HeaderStyle-BorderColor="Gray"
                            FooterStyle-BorderStyle="Solid" FooterStyle-BorderWidth="1px" FooterStyle-BorderColor="Gray">
                            <HeaderTemplate>
                                Width
                            </HeaderTemplate>
                            <ItemStyle HorizontalAlign="Left" />
                            <ItemTemplate>
                                <asp:Label ID="LblWidth" runat="server" Text='<%#Eval("Width") %>'></asp:Label>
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
                                <asp:Label ID="LblRemarks" runat="server" Text='<%#Eval("Item_Status") %>'></asp:Label>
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

            <br />
            <div style="padding-left: 280px">
                <telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="GVGreySummary" runat="server"
                    Skin="Office2007" Width="200" GridLines="none" AutoGenerateColumns="False" AllowSorting="True"
                    ShowFooter="True" AllowAutomaticUpdates="True" Style="margin-bottom: 0px; margin-left: 20px"
                    AllowAutomaticInserts="True" EnableViewState="true" ShowHeader="False" OnItemDataBound="GVGreySummary_ItemDataBound">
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

                            <telerik:GridTemplateColumn HeaderText="Item_Status" ItemStyle-Width="55px" UniqueName="GrnNo"
                                ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="Gray"
                                HeaderStyle-BorderStyle="Solid" HeaderStyle-BorderWidth="1px" HeaderStyle-BorderColor="Gray"
                                FooterStyle-BorderStyle="Solid" FooterStyle-BorderWidth="1px" FooterStyle-BorderColor="Gray">
                                <HeaderTemplate>
                                    Item Status
                                </HeaderTemplate>
                                <ItemStyle HorizontalAlign="Left" />
                                <ItemTemplate>
                                    <asp:Label ID="LblStatus" runat="server" Text='<%#Eval("Item_Status") %>'></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="LblStatus" runat="server" Text="Running Balance"></asp:Label>
                                </FooterTemplate>

                            </telerik:GridTemplateColumn>

                            <telerik:GridTemplateColumn HeaderText="Qty" ItemStyle-Width="55px" UniqueName="GrnNo"
                                ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="Gray"
                                HeaderStyle-BorderStyle="Solid" HeaderStyle-BorderWidth="1px" HeaderStyle-BorderColor="Gray"
                                FooterStyle-BorderStyle="Solid" FooterStyle-BorderWidth="1px" FooterStyle-BorderColor="Gray">
                                <HeaderTemplate>
                                    Qty
                                </HeaderTemplate>
                                <ItemStyle HorizontalAlign="right" />
                                <ItemTemplate>
                                    <asp:Label ID="LblQty" runat="server" Text='<%#GBmethod.ConvertToFloat(Eval("Qty").ToString(),1) %>'></asp:Label>
                                </ItemTemplate>
                                <FooterStyle HorizontalAlign="Right" />
                                <FooterTemplate>
                                    <asp:Label ID="LblTotSumary" runat="server"></asp:Label>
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
            </div>
        </ItemTemplate>
    </asp:DataList>
</div>

