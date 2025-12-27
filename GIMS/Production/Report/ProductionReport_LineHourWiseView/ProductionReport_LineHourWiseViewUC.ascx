<%@ Control Language="C#" AutoEventWireup="true" Inherits="TandAapproval_Controls_ProductionHourWiseViewUC" Codebehind="ProductionReport_LineHourWiseViewUC.ascx.cs" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<link href="../css/main.css" rel="stylesheet" />
<script lang="javascript" type="text/javascript">
    function SelectCheckboxes(index) {
        var masterTable = $find("<%= gv_ProdHourEntry.ClientID %>").get_masterTableView();
        var row = masterTable.get_dataItems();
        //var chk = masterTable.get_dataItems()[index].findElement("chk_Row");
        //chk.checked = true;
        alert('Your book is overdue');
    }
</script>
<style>
 
    .textbox {
        background-image: url(images/bg.png);
        border: 1px solid #6297BC;
        width: 150px;
        text-align: right;
    }
</style>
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
<div id="div_table">
    <table>

        <tr>
            <td colspan="4" style="font-family: Calibri; text-align: center">
                <asp:Panel ID="Panal_Header" runat="server" Visible="false">
                    <asp:Label ID="lbl_CompanyName" runat="server" Font-Bold="True" Font-Size="Large"></asp:Label><br />
                    <asp:Label ID="lbl_Address" runat="server" Font-Size="Medium"></asp:Label><br />
                    <asp:Label ID="lbl_ReportName" runat="server" Font-Bold="True" Font-Size="Medium">Hour Wise Production Detail</asp:Label>
                </asp:Panel>
            </td>
        </tr>

        <tr>
            <td>
                <asp:Panel ID="panel_Head" runat="server">
                    <span style="float: left; font-family: Calibri">Permises :
                <asp:Label ID="lbl_Permises" runat="server"></asp:Label>

                        &nbsp; |&nbsp;Line No :
                <asp:Label ID="lbl_Lineno" runat="server"></asp:Label>
                        &nbsp; |&nbsp;
                Hour No :
                <asp:Label ID="lbl_Hourno" runat="server"></asp:Label>

                        &nbsp; |&nbsp;
                Date :
                <asp:Label ID="lbl_Date" runat="server"></asp:Label>
                    </span>
                </asp:Panel>
                <span style="float: right">
                    <asp:Button ID="btn_Save" runat="server" Text="Save" CssClass="button" OnClick="btn_Save_Click" Visible="false" />
                    <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/images/printerImage.jpg"
                        Height="25px" Width="25px" OnClientClick="javascript:printDiv('div_table');" CssClass="myButtons" />
                </span>
            </td>
        </tr>
        <tr>
            <td>
                <telerik:RadGrid ID="gv_ProdHourEntry" runat="server" ShowFooter="true" Skin="Office2007" AutoGenerateColumns="false" Width="730px" OnItemDataBound="gv_ProdHourEntry_ItemDataBound">
                    <MasterTableView>
                        <RowIndicatorColumn>
                            <HeaderStyle Width="20px"></HeaderStyle>
                        </RowIndicatorColumn>

                        <ExpandCollapseColumn>
                            <HeaderStyle Width="20px"></HeaderStyle>
                        </ExpandCollapseColumn>
                        <FooterStyle BackColor="#666666" ForeColor="White" HorizontalAlign="Right" />
                        <Columns>
                            <telerik:GridTemplateColumn HeaderText="Permises">
                                <HeaderStyle HorizontalAlign="Left" Width="90px" />
                                <ItemStyle HorizontalAlign="Left" Width="90px" />
                                <ItemTemplate>
                                    <asp:Label ID="lbl_Permises" runat="server" Text='<%#Eval("Permises") %>'></asp:Label>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="Order No.">
                                <HeaderStyle HorizontalAlign="Left" Width="130px" />
                                <ItemStyle HorizontalAlign="Left" Width="130px" />
                                <ItemTemplate>
                                    <asp:Label ID="lbl_OrderNo" runat="server" Text='<%#Eval("ORderNO") %>'></asp:Label>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>

                            <telerik:GridTemplateColumn HeaderText="Style">
                                <HeaderStyle HorizontalAlign="Left" Width="70px" />
                                <ItemStyle HorizontalAlign="Left" Width="70px" />
                                <ItemTemplate>
                                    <asp:Label ID="lbl_Style" runat="server" Text='<%#Eval("STYLENO") %>'></asp:Label>
                                    <asp:Label ID="lbl_StyleID" runat="server" Text='<%#Eval("StyleID") %>' Visible="false"></asp:Label>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="Color">
                                <HeaderStyle HorizontalAlign="Left" Width="100px" />
                                <ItemStyle HorizontalAlign="Left" Width="100px" />
                                <ItemTemplate>
                                    <asp:Label ID="lbl_Color" runat="server" Text='<%#Eval("ColourName") %>'></asp:Label>
                                    <asp:Label ID="lbl_ColorID" runat="server" Text='<%#Eval("colorID") %>' Visible="false"></asp:Label>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="Order Qty">
                                <HeaderStyle HorizontalAlign="Right" Width="70px" />
                                <ItemStyle HorizontalAlign="Right" Width="70px" />
                                <ItemTemplate>
                                    <asp:Label ID="lbl_OrderQty" runat="server" Text='<%#Eval("OrderQTy") %>'></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lbl_TotalrderQty" runat="server"></asp:Label>
                                </FooterTemplate>
                            </telerik:GridTemplateColumn>

                            <telerik:GridTemplateColumn HeaderText="Current Qty">
                                <HeaderStyle HorizontalAlign="Right" Width="70px" />
                                <ItemStyle HorizontalAlign="Right" Width="70px" />
                                <HeaderTemplate>
                                    <asp:Label ID="lblHeader" runat="server" />
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lbl_CurrentQty" runat="server" Text='<%#Eval("CurrentQty") %>'></asp:Label>
                                    <asp:TextBox ID="txt_CurrentQty" runat="server" Width="40px" MaxLength="10" CssClass="textbox" OnTextChanged="txt_CurrentQty_TextChanged" AutoPostBack="true" Visible="false"></asp:TextBox>
                                    <%--                          <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" Enabled="true" FilterType="Numbers" TargetControlID="txt_CurrentQty" ></asp:FilteredTextBoxExtender>--%>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lbl_TotalCurrentQty" runat="server"></asp:Label>
                                </FooterTemplate>
                            </telerik:GridTemplateColumn>

                            <telerik:GridTemplateColumn HeaderText="Total Rec Qty">
                                <HeaderStyle HorizontalAlign="Right" Width="60px" />
                                <ItemStyle HorizontalAlign="Right" Width="60px" />
                                <ItemTemplate>
                                    <asp:Label ID="lbl_RecQty" runat="server" Text='<%#Eval("RecQTy") %>'></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lbl_TotalRecQty" runat="server"></asp:Label>
                                </FooterTemplate>
                            </telerik:GridTemplateColumn>

                            
                            <telerik:GridTemplateColumn HeaderText="Bal Qty">
                                <HeaderStyle HorizontalAlign="Right" Width="60px" />
                                <ItemStyle HorizontalAlign="Right" Width="60px" />
                                <ItemTemplate>
                                    <asp:Label ID="lbl_BalQty" runat="server" Text='<%#Eval("BalQty") %>'></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lbl_TotalBalQty" runat="server"></asp:Label>
                                </FooterTemplate>
                            </telerik:GridTemplateColumn>
                        </Columns>
                    </MasterTableView>

                    <FilterMenu Skin="Office2007" EnableTheming="True">
                        <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                    </FilterMenu>

                    <HeaderContextMenu Skin="Office2007" EnableTheming="True">
                        <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                    </HeaderContextMenu>
                </telerik:RadGrid>
            </td>
        </tr>

    </table>
</div>
