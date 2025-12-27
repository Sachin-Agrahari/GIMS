<%@ Control Language="C#" AutoEventWireup="true" Inherits="Production_StyleWiseEntryProd" Codebehind="ProductionEntry_StyleWiseUC.ascx.cs" %>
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

    .textboxSearch {
        background-image: url(images/bg.png);
        border: 1px solid #6297BC;
        width: 150px;
        text-align: left;
    }

    .SearchBtn {
        background-image: url(images/bg.png);
        border: 1px solid #6297BC;
        width: 60px;
        height: 20px;
        text-align: center;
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

    function Validation(index) {
        var masterTable = $find("<%= gv_ProdHourEntry.ClientID %>").get_masterTableView();
        var row = masterTable.get_dataItems();
        var txt_CurrentQty = row[index].findElement("txt_CurrentQty");
        var lbl_BalQty = row[index].findElement("lnkbtn_BalQty");

        if (parseInt(lbl_BalQty.innerHTML) < parseInt(txt_CurrentQty.value)) {
            alert("Current Qty should be less then or equal to Balance Qty.");
            txt_CurrentQty.value = lbl_BalQty.innerHTML;
        }
    }
</script>
 
<div id="div_table">
    <table>
        <tr>

            <td style="text-align: center">

                <asp:Label ID="LblCompName" runat="server" Font-Bold="true" Font-Size="Larger"></asp:Label><br />
                <asp:Label ID="LblAddress" runat="server"></asp:Label><br />
                <asp:Label ID="LblRepName" runat="server" Font-Bold="true" Font-Size="Medium" Text="PRODUCTION ENTRY "></asp:Label>
            </td>
        </tr>
        <tr>
            <td></td>
        </tr>

        <tr>
            <td style="font: small; font-family: Aparajita">
                <span style="float: left; font-family: Calibri"><b>Permises :</b>
                    <asp:Label ID="lbl_Permises" runat="server"></asp:Label>
                    &nbsp; |&nbsp;<b>Line No :</b>
                    <asp:Label ID="lbl_Lineno" runat="server"></asp:Label>
                    &nbsp; |&nbsp;
               <b>Hour No :</b>
                    <asp:Label ID="lbl_Hourno" runat="server"></asp:Label>
                    &nbsp; |&nbsp;
                <b>Date :</b>
                    <asp:Label ID="lbl_Date" runat="server"></asp:Label>
                </span>
                <span style="float: right">
                    <asp:Button ID="btn_View" runat="server" Text="Detail View" CssClass="button-large" OnClick="btn_View_Click" Visible="false" />
                    <asp:Button ID="btn_Save" runat="server" Text="Save" CssClass="button" OnClick="btn_Save_Click" Visible="false" />
                    <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/images/printerImage.jpg"
                        Height="25px" Width="25px" OnClientClick="javascript:printDiv('div_table');" CssClass="myButtons" Visible="false" />
                </span>
            </td>
        </tr>
        <%--   <tr>
            <td>Search item by style:-<asp:TextBox ID="txtSearch" runat="server" CssClass="textbox"></asp:TextBox><asp:Button ID="BtnSearch" runat="server" Text="Search" CssClass="SearchBtn" OnClick="BtnSearch_Click" />
            </td>

        </tr>--%>
        <tr>
            <td>
                <telerik:RadGrid ID="gv_ProdHourEntry" runat="server" ShowFooter="true" Skin="Office2007" AutoGenerateColumns="false" Width="730px"
                    OnItemCreated="gv_ProdHourEntry_ItemCreated" OnItemDataBound="gv_ProdHourEntry_ItemDataBound" OnNeedDataSource="gv_ProdHourEntry_NeedDataSource">
                    <GroupingSettings CaseSensitive="false" />
                    <MasterTableView AllowFilteringByColumn="true">
                        <RowIndicatorColumn>
                            <HeaderStyle Width="20px"></HeaderStyle>
                        </RowIndicatorColumn>
                        <ExpandCollapseColumn>
                            <HeaderStyle Width="20px"></HeaderStyle>
                        </ExpandCollapseColumn>
                        <FooterStyle BackColor="#666666" ForeColor="White" HorizontalAlign="Right" />
                        <Columns>
                            <telerik:GridTemplateColumn HeaderText="Buyer Name" AllowFiltering="false">
                                <HeaderStyle HorizontalAlign="Left" Width="130px" />
                                <ItemStyle HorizontalAlign="Left" Width="130px" />
                                <ItemTemplate>
                                    <asp:Label ID="lbl_Buyer" runat="server" Text='<%#Eval("BuyerName") %>' ></asp:Label>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="Style" AllowFiltering="true" DataField="STYLENO" UniqueName="STYLENO"
                                 AutoPostBackOnFilter="true" CurrentFilterFunction="StartsWith">
                                <HeaderStyle HorizontalAlign="Left" Width="70px" />
                                <ItemStyle HorizontalAlign="Left" Width="70px" />
                                <ItemTemplate>
                                    <asp:Label ID="lbl_Style" runat="server" Text='<%#Eval("STYLENO") %>'></asp:Label>
                                    <asp:Label ID="lbl_StyleID" runat="server" Text='<%#Eval("StyleID") %>' Visible="false"></asp:Label>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                                <telerik:GridTemplateColumn HeaderText="PO NUMBER" HeaderStyle-Width="100px" Visible="true" AllowFiltering="false">
                               <ItemTemplate>
                                   <asp:Label ID="lblPONUmber" runat="server" Text='<%#Eval("PONUMBER") %>'></asp:Label>
                                </ItemTemplate>
                           </telerik:GridTemplateColumn>
                              <telerik:GridTemplateColumn HeaderText="Party Name" HeaderStyle-Width="100px" Visible="true" AllowFiltering="false">
                               <ItemTemplate>
                                   <asp:Label ID="lblpartyName" runat="server" Text='<%#Eval("partyName") %>'></asp:Label>
                                   <asp:HiddenField ID="hidPartyName" runat="server" Value='<%#Eval("party") %>' />
                                </ItemTemplate>
                           </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="Color" Visible="false" AllowFiltering="false">
                                <HeaderStyle HorizontalAlign="Left" Width="100px" />
                                <ItemStyle HorizontalAlign="Left" Width="100px" />
                                <ItemTemplate>
                                    <asp:Label ID="lbl_Color" runat="server" Text='<%#Eval("Color") %>'></asp:Label>
                                    <asp:Label ID="lbl_ColorID" runat="server" Text='<%#Eval("ColorID") %>' Visible="false"></asp:Label>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="Print" Visible="false" AllowFiltering="false">
                                <HeaderStyle HorizontalAlign="Left" Width="50px" />
                                <ItemStyle HorizontalAlign="Left" Width="50px" />
                                <ItemTemplate>
                                    <asp:Label ID="lbl_Print" runat="server" Text='<%#Eval("Print") %>'></asp:Label>
                                    <asp:Label ID="lbl_PrintID" runat="server" Text='<%#Eval("PrintID") %>' Visible="false"></asp:Label>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>

                            <telerik:GridTemplateColumn HeaderText="Plan Qty" AllowFiltering="false">
                                <HeaderStyle HorizontalAlign="Right" Width="70px" />
                                <ItemStyle HorizontalAlign="Right" Width="70px" />
                                <ItemTemplate>
                                    <asp:Label ID="lbl_PlanQTy" runat="server" Text='<%#Eval("PlanQTy") %>'></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lbl_TotalPlanQTy" runat="server"></asp:Label>
                                </FooterTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="Order Qty" AllowFiltering="false">
                                <HeaderStyle HorizontalAlign="Right" Width="70px" />
                                <ItemStyle HorizontalAlign="Right" Width="70px" />
                                <ItemTemplate>
                                    <asp:Label ID="lbl_OrderQTy" runat="server" Text='<%#Eval("OrderQTy") %>'></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lbl_TotalOrderQTy" runat="server"></asp:Label>
                                </FooterTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="Pre Rec Qty" AllowFiltering="false">
                                <HeaderStyle HorizontalAlign="Right" Width="70px" />
                                <ItemStyle HorizontalAlign="Right" Width="70px" />
                                <ItemTemplate>
                                    <asp:Label ID="lbl_RecQTy" runat="server" Text='<%#Eval("RecQTy") %>'></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lbl_TotalRecfQTy" runat="server"></asp:Label>
                                </FooterTemplate>
                            </telerik:GridTemplateColumn>

                             <telerik:GridTemplateColumn HeaderText="Current Rec Qty" AllowFiltering="false">
                                <HeaderStyle HorizontalAlign="Right" Width="70px" />
                                <ItemStyle HorizontalAlign="Right" Width="70px" />
                                <ItemTemplate>
                                    <asp:Label ID="lbl_CQTy" runat="server" Text='<%#Eval("CQty") %>'></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lbl_TotalCfQTy" runat="server"></asp:Label>
                                </FooterTemplate>
                            </telerik:GridTemplateColumn>

                            <telerik:GridTemplateColumn HeaderText="Bal Qty" AllowFiltering="false">
                                <HeaderStyle HorizontalAlign="Right" Width="60px" />
                                <ItemStyle HorizontalAlign="Right" Width="60px" />
                                <ItemTemplate>
                                    <asp:Label ID="lbl_BalQty" runat="server" Text='<%#Eval("BalQty") %>' Visible="false"></asp:Label>
                                    <asp:LinkButton ID="lnkbtn_BalQty" runat="server" Text='<%#Eval("BalQty") %>' OnClick="lnkbtn_BalQty_Click"></asp:LinkButton>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lbl_TotalBalQty" runat="server"></asp:Label>
                                </FooterTemplate>
                            </telerik:GridTemplateColumn>
                          
                            <telerik:GridTemplateColumn HeaderText="Current Qty" Visible="false" AllowFiltering="false">
                                <HeaderStyle HorizontalAlign="Right" Width="70px" />
                                <ItemStyle HorizontalAlign="Right" Width="70px" />
                                <ItemTemplate>
                                    <asp:Label ID="lbl_CurrentQty" runat="server" Text='<%#Eval("CQty") %>' Visible="false"></asp:Label>
                                    <asp:TextBox ID="txt_CurrentQty" runat="server" Width="60px" MaxLength="10" CssClass="textbox" AutoPostBack="false" Text='<%#Eval("CQty") %>'></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" Enabled="true" FilterType="Numbers" TargetControlID="txt_CurrentQty"></asp:FilteredTextBoxExtender>
                                    <%-- <asp:CustomValidator ID="CustomValidator1" runat="server" ErrorMessage="Current Qty should be less then the Balance Qty." ValidationGroup="Validation" Text="*"
                                        ClientValidationFunction="Validation" ForeColor="Red"></asp:CustomValidator>
                                    <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="true" ValidationGroup="Validation" ShowSummary="false" />--%>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lbl_TotalCurrentQty" runat="server"></asp:Label>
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
 

        <%-- <tr>
            <td></td>
        </tr>
        <tr>
            <td></td>
        </tr>

        <tr>
            <td></td>
        </tr>
        <tr>
            <td></td>
        </tr>
          <tr>
            <td style="font: normal; font-family: Aparajita">Advance Search By StyleWise:-<asp:TextBox ID="txtSearch" runat="server" CssClass="textboxSearch"></asp:TextBox>&nbsp;&nbsp;
                <asp:Button ID="BtnSearch" runat="server" Text="Search" CssClass="SearchBtn" OnClick="BtnSearch_Click" />
            </td>

        </tr>

        <tr>
            <td>


                <telerik:RadGrid ID="gv_SearchStyle" runat="server" ShowFooter="true" Skin="Office2007" AutoGenerateColumns="false" Width="730px">
                    <MasterTableView>
                        <RowIndicatorColumn>
                            <HeaderStyle Width="20px"></HeaderStyle>
                        </RowIndicatorColumn>

                        <ExpandCollapseColumn>
                            <HeaderStyle Width="20px"></HeaderStyle>
                        </ExpandCollapseColumn>
                        <FooterStyle BackColor="#666666" ForeColor="White" HorizontalAlign="Right" />
                        <Columns>
                            <telerik:GridTemplateColumn HeaderText="Buyer Name">
                                <HeaderStyle HorizontalAlign="Left" Width="130px" />
                                <ItemStyle HorizontalAlign="Left" Width="130px" />
                                <ItemTemplate>
                                    <asp:Label ID="lbl_Buyer" runat="server" Text='<%#Eval("BuyerName") %>'></asp:Label>
                                    <asp:Label ID="lbl_BuyerID" runat="server" Text='<%#Eval("BuyerName") %>' Visible="false"></asp:Label>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="Style">
                                <HeaderStyle HorizontalAlign="Left" Width="70px" />
                                <ItemStyle HorizontalAlign="Left" Width="70px" />
                                <ItemTemplate>
                                    <asp:Label ID="lbl_Style" runat="server" Text='<%#Eval("STYLENO") %>'></asp:Label>
                                    <asp:Label ID="lbl_StyleID" runat="server" Text='<%#Eval("STYLENO") %>' Visible="false"></asp:Label>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>

                            <telerik:GridTemplateColumn HeaderText="Plan Qty">
                                <HeaderStyle HorizontalAlign="Right" Width="70px" />
                                <ItemStyle HorizontalAlign="Right" Width="70px" />
                                <ItemTemplate>
                                    <asp:Label ID="lbl_PlanQTy" runat="server" Text='<%#Eval("PlanQTy") %>'></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lbl_TotalPlanQTy" runat="server"></asp:Label>
                                </FooterTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="Diff Qty">
                                <HeaderStyle HorizontalAlign="Right" Width="70px" />
                                <ItemStyle HorizontalAlign="Right" Width="70px" />
                                <ItemTemplate>
                                    <asp:Label ID="lbl_DiffQTy" runat="server" Text='<%#Eval("DiffQTy") %>'></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lbl_TotalDiffQTy" runat="server"></asp:Label>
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

                            <telerik:GridTemplateColumn HeaderText="Current Qty">
                                <HeaderStyle HorizontalAlign="Right" Width="70px" />
                                <ItemStyle HorizontalAlign="Right" Width="70px" />
                                <ItemTemplate>
                                    <asp:Label ID="lbl_CurrentQty" runat="server" Text='<%#Eval("CQty") %>' Visible="false"></asp:Label>
                                    <asp:TextBox ID="txt_CurrentQty" runat="server" Width="60px" MaxLength="10" CssClass="textbox" AutoPostBack="true" Text='<%#Eval("CQty") %>'></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" Enabled="true" FilterType="Numbers" TargetControlID="txt_CurrentQty"></asp:FilteredTextBoxExtender>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lbl_TotalCurrentQty" runat="server"></asp:Label>
                                </FooterTemplate>
                            </telerik:GridTemplateColumn>

                        </Columns>
                    </MasterTableView>

                    <ClientSettings>
                        <Selecting />
                    </ClientSettings>

                    <FilterMenu Skin="Office2007" EnableTheming="True">
                        <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                    </FilterMenu>

                    <HeaderContextMenu Skin="Office2007" EnableTheming="True">
                        <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                    </HeaderContextMenu>
                </telerik:RadGrid>
            </td>
        </tr>--%>
        <asp:Label ID="lblholidays" runat="server" Visible="false"></asp:Label>
        <asp:TextBox ID="txtDate" runat="server" Visible="false"></asp:TextBox>
    </table>
</div>

