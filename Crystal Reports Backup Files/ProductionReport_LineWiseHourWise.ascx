<%@ Control Language="C#" AutoEventWireup="true" Inherits="Production_New_ProductionReport_LineHourWiseView_ProductionReport_LineWiseHourWise" Codebehind="ProductionReport_LineWiseHourWise.ascx.cs" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<link href="../../../../css/main.css" rel="stylesheet" />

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
      .Bold
  {
   text-transform: uppercase;
  }
    .LineNo
    {
         font-size:13px; font-family:Verdana;
         font-weight:bold;
    }
    .BorderStyle
    {
        text-align:Right; Width:70px; border-style:Solid; border-width:1px;  border-color:gray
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
    function PrintPanel() {
        var panel = document.getElementById("<%=Panel1.ClientID %>");
          var printWindow = window.open('', '', 'height=650,width=1200,scrollbars=1');
          printWindow.document.write('<html><head><title>DIV Contents</title>');
          printWindow.document.write('</head><body>');

          printWindow.document.write('</body></html>');
          printWindow.document.write(panel.innerHTML);
          printWindow.document.close();
          setTimeout(function () {
              printWindow.print();
          }, 500);
          setTimeout(function () {
              printWindow.close();
          }, 500);
          return false;
      }

    function Validation(index) {
        var masterTable = $find("<%= Grd_StyleWise.ClientID %>").get_masterTableView();
        var row = masterTable.get_dataItems();
        var txt_CurrentQty = row[index].findElement("txt_CurrentQty_st");
        var lbl_BalQty = row[index].findElement("lnkbtn_BalQty_st");

        if (parseInt(lbl_BalQty.innerHTML) < parseInt(txt_CurrentQty.value)) {
            alert("Current Qty should be less then or equal to Balance Qty.");
            txt_CurrentQty.value = lbl_BalQty.innerHTML;
        }
    }
    function checkNumeric(control) {
        if (isNaN(control.value)) {
            alert('Please Enter  Numeric Value.');
            control.value = "0";
            control.focus();
        }
    }
</script>
 
<asp:Panel ID="Panel1" runat="server">

<div id="div_table">
    <table  style="width:900px">
        <tr>
           
            <td style="text-align: center">

                <asp:Label ID="LblCompName" runat="server" Font-Bold="true" Font-Size="Larger"></asp:Label><br />
                <asp:Label ID="LblAddress" runat="server"></asp:Label><br />
                <asp:Label ID="LblRepName" runat="server" Font-Bold="true" Font-Size="Medium" Text="PRODUCTION ENTRY "></asp:Label>
            </td>
        </tr>
        <tr>
            <td>
                <table>
                    <tr>
                        <td style="width:600px"></td>
                          
                        <td align="right"  style="width:300px"><asp:LinkButton ID="lbledit" Visible="false" runat="server" OnClick="lbledit_Click" Text="Edit Mode"></asp:LinkButton>
                           
                        </td>      
                    </tr>
                </table>
            </td>
        </tr>

        <tr>
            <td style="font: small; font-family: Aparajita">
                <span style="float: left; font-family: Calibri"><b>Permises :</b>
                    <asp:Label ID="lbl_Permises" runat="server"></asp:Label>
                  <asp:Label ID="lblLine" runat="server" CssClass="LineNo" Text=" | Line Number :"></asp:Label>  <asp:Label ID="lbl_Lineno" runat="server" ></asp:Label>
                    &nbsp; |&nbsp;
               <b>Hour No :</b>
                    <asp:Label ID="lbl_Hourno" runat="server"></asp:Label>
                    &nbsp; |&nbsp;
                <b>Date :</b>
                    <asp:Label ID="lbl_Date" runat="server"></asp:Label>
                </span>
                <span style="float: right">
                    <asp:Button ID="btn_View" runat="server" Text="Detail View" CssClass="button myButtons" OnClick="btn_View_Click" Visible="false" />&nbsp;
                    <asp:Button ID="btn_Save" runat="server" Text="Save" CssClass="button myButtons" OnClick="btn_Save_Click" Visible="false" />
                    <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/images/printerImage.jpg"
                        Height="25px" Width="25px" OnClientClick="return PrintPanel();" CssClass="myButtons"  />
                </span>
            </td>
        </tr>
        <tr>
            <td>
                <telerik:RadGrid ID="gv_ProdHourEntry" runat="server"  ShowFooter="true" Skin="Office2007" AutoGenerateColumns="false" Width="900px" Visible="true"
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
                                <HeaderStyle HorizontalAlign="Left" Width="110px" BorderStyle="Solid" BorderWidth="1" BorderColor="Gray" />
                                <ItemStyle HorizontalAlign="Left" Width="110px" BorderStyle="Solid" BorderWidth="1" BorderColor="Gray" />
                                <ItemTemplate>
                                    <asp:Label ID="lbl_Buyer" runat="server" Text='<%#Eval("BuyerName") %>' ></asp:Label>
                                      
                                 
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="Style" AllowFiltering="true" DataField="STYLENO" UniqueName="STYLENO" 
                                 AutoPostBackOnFilter="true" CurrentFilterFunction="StartsWith"  >
                                
                               
                                <HeaderStyle HorizontalAlign="Left" Width="100px"  BorderStyle="Solid" BorderWidth="1" BorderColor="Gray" />
                                <ItemStyle HorizontalAlign="Left" Width="100px" BorderStyle="Solid" BorderWidth="1" BorderColor="Gray"  />
                              
                                <ItemTemplate>
                                    <asp:Label ID="lbl_Style" runat="server" Text='<%#Eval("STYLENO") %>'   ></asp:Label>
                                    <asp:Label ID="lbl_StyleID" runat="server" Text='<%#Eval("StyleID") %>' Visible="false"></asp:Label>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                           
                            <telerik:GridTemplateColumn HeaderText="Plan Qty" AllowFiltering="false">
                                <HeaderStyle   BorderColor="Gray" BorderWidth="1" BorderStyle="Solid" HorizontalAlign="Right" Width="30px" />
                                <ItemStyle   BorderColor="Gray" BorderWidth="1" BorderStyle="Solid" HorizontalAlign="Right" Width="30px" />
                                <FooterStyle   BorderColor="Gray" BorderWidth="1" BorderStyle="Solid" HorizontalAlign="Right" Width="30px"/>
                                <ItemTemplate>
                                    <asp:Label ID="lbl_PlanQTy" runat="server" Text='<%#Eval("PlanQTy") %>'></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lbl_TotalPlanQTy" runat="server"></asp:Label>
                                </FooterTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="Order Qty" AllowFiltering="false">
                                <HeaderStyle  BorderColor="Gray" BorderWidth="1" BorderStyle="Solid" HorizontalAlign="Right" Width="30px" />
                                <ItemStyle  BorderColor="Gray" BorderWidth="1" BorderStyle="Solid" HorizontalAlign="Right" Width="30px"/>
                                <FooterStyle  BorderColor="Gray" BorderWidth="1" BorderStyle="Solid" HorizontalAlign="Right" Width="30px" />
                                <ItemTemplate>
                                    <asp:Label ID="lbl_OrderQTy" runat="server" Text='<%#Eval("OrderQTy") %>'></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lbl_TotalOrderQTy" runat="server"></asp:Label>
                                </FooterTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="Pre Rec Qty" AllowFiltering="false">
                                <HeaderStyle  BorderColor="Gray" BorderWidth="1" BorderStyle="Solid" HorizontalAlign="Right" Width="30px"/>
                                <ItemStyle BorderColor="Gray" BorderWidth="1" BorderStyle="Solid" HorizontalAlign="Right" Width="30px" />
                                <FooterStyle  BorderColor="Gray" BorderWidth="1" BorderStyle="Solid" HorizontalAlign="Right" Width="30px"/>
                                <ItemTemplate>
                                    <asp:Label ID="lbl_RecQTy" runat="server" Text='<%#Eval("RecQTy") %>'></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lbl_TotalRecfQTy" runat="server"></asp:Label>
                                </FooterTemplate>
                            </telerik:GridTemplateColumn>

                             <telerik:GridTemplateColumn HeaderText="Current Rec Qty" AllowFiltering="false">
                                <HeaderStyle  BorderColor="Gray" BorderWidth="1" BorderStyle="Solid" HorizontalAlign="Right" Width="30px"/>
                                <ItemStyle BorderColor="Gray" BorderWidth="1" BorderStyle="Solid" HorizontalAlign="Right" Width="30px" />
                                 <FooterStyle BorderColor="Gray" BorderWidth="1" BorderStyle="Solid" HorizontalAlign="Right" Width="30px" />
                                <ItemTemplate>
                                    <asp:Label ID="lbl_CQTy" runat="server" Text='<%#Eval("CQty") %>'></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lbl_TotalCfQTy" runat="server"></asp:Label>
                                </FooterTemplate>
                            </telerik:GridTemplateColumn>

                            <telerik:GridTemplateColumn HeaderText="Bal Qty" AllowFiltering="false">
                                <HeaderStyle  BorderColor="Gray" BorderWidth="1" BorderStyle="Solid" HorizontalAlign="Right" Width="30px" />
                                <ItemStyle BorderColor="Gray" BorderWidth="1" BorderStyle="Solid" HorizontalAlign="Right" Width="30px" />
                                <FooterStyle  BorderColor="Gray" BorderWidth="1" BorderStyle="Solid" HorizontalAlign="Right" Width="30px"/>
                                <ItemTemplate>
                                    <asp:Label ID="lbl_BalQty" runat="server" Text='<%#Eval("BalQty") %>' Visible="false"></asp:Label>
                                    <asp:LinkButton ID="lnkbtn_BalQty" runat="server" Text='<%#Eval("BalQty") %>' OnClick="lnkbtn_BalQty_Click"></asp:LinkButton>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lbl_TotalBalQty" runat="server"></asp:Label>
                                </FooterTemplate>
                            </telerik:GridTemplateColumn>
                          
                            <telerik:GridTemplateColumn HeaderText="Current Qty" Visible="false" AllowFiltering="false">
                                <HeaderStyle BorderColor="Gray" BorderWidth="1" BorderStyle="Solid" HorizontalAlign="Right" Width="30px" />
                               
                                <ItemStyle BorderColor="Gray" BorderWidth="1" BorderStyle="Solid" HorizontalAlign="Right" Width="30px" />
                                <FooterStyle BorderColor="Gray" BorderWidth="1" BorderStyle="Solid" HorizontalAlign="Right" Width="30px" />
                                <ItemTemplate>
                                    <asp:Label ID="lbl_CurrentQty" runat="server" Text='<%#Eval("CQty") %>' Visible="false"></asp:Label>
                                    <asp:TextBox ID="txt_CurrentQty" runat="server" Width="60px" MaxLength="10" CssClass="textbox" AutoPostBack="false" Text='<%#Eval("CQty") %>' onKeyup="checkNumeric(this);"></asp:TextBox>
                                   <%-- <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" Enabled="true" FilterType="Numbers" TargetControlID="txt_CurrentQty"></asp:FilteredTextBoxExtender>--%>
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

        <tr><td></td></tr>
        <tr>
            <td>
                <telerik:RadGrid ID="Grd_StyleWise" runat="server"  ShowFooter="true" Skin="Office2007" AutoGenerateColumns="false" Width="900px" Visible="false"
                    OnItemCreated="Grd_StyleWise_ItemCreated" OnItemDataBound="Grd_StyleWise_ItemDataBound" OnNeedDataSource="Grd_StyleWise_NeedDataSource">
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
                                <HeaderStyle HorizontalAlign="Left" Width="110px" BorderStyle="Solid" BorderWidth="1" BorderColor="Gray" />
                                <ItemStyle HorizontalAlign="Left" Width="110px" BorderStyle="Solid" BorderWidth="1" BorderColor="Gray" />
                                <ItemTemplate>
                                    <asp:Label ID="lbl_Buyer_St" runat="server" Text='<%#Eval("BuyerName") %>' ></asp:Label>
                                    <asp:Label ID="lblbuyerid" runat="server" Text='<%#Eval("buyerid") %>' Visible="false"></asp:Label>
                                  
                                 
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="Style" AllowFiltering="true" DataField="STYLENO" UniqueName="STYLENO" 
                                 AutoPostBackOnFilter="true" CurrentFilterFunction="StartsWith" >
                                           
                                <HeaderStyle HorizontalAlign="Left" Width="100px"  BorderStyle="Solid" BorderWidth="1" BorderColor="Gray" />
                                <ItemStyle HorizontalAlign="Left" Width="100px" BorderStyle="Solid" BorderWidth="1" BorderColor="Gray" />
                                <ItemTemplate>
                                    <asp:Label ID="lbl_Style_st" runat="server" Text='<%#Eval("STYLENO") %>'></asp:Label>
                                    <asp:Label ID="lbl_StyleID_st" runat="server" Text='<%#Eval("StyleID") %>' Visible="false"></asp:Label>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="Color"  AllowFiltering="false" >
                                <HeaderStyle HorizontalAlign="Left" Width="100px" BorderStyle="Solid" BorderWidth="1" BorderColor="Gray" />
                                <ItemStyle HorizontalAlign="Left" Width="100px" BorderStyle="Solid" BorderWidth="1" BorderColor="Gray" />
                                <ItemTemplate>
                                    <asp:Label ID="lbl_Color_st" runat="server" Text='<%#Eval("Color") %>'></asp:Label>
                                    <asp:Label ID="lbl_ColorID_st" runat="server" Text='<%#Eval("ColorID") %>' Visible="false"></asp:Label>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="Print"  AllowFiltering="false">
                                <HeaderStyle HorizontalAlign="Left" Width="50px" BorderStyle="Solid" BorderWidth="1" BorderColor="Gray" />
                                <ItemStyle HorizontalAlign="Left" Width="50px" BorderStyle="Solid" BorderWidth="1" BorderColor="Gray" />
                                <ItemTemplate>
                                    <asp:Label ID="lbl_Print_st" runat="server" Text='<%#Eval("Print") %>'></asp:Label>
                                    <asp:Label ID="lbl_PrintID_st" runat="server" Text='<%#Eval("PrintID") %>' Visible="false"></asp:Label>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                             <telerik:GridTemplateColumn HeaderText="Key Number"  AllowFiltering="false">
                                <HeaderStyle HorizontalAlign="Left" Width="50px" BorderStyle="Solid" BorderWidth="1" BorderColor="Gray" />
                                <ItemStyle HorizontalAlign="Left" Width="50px" BorderStyle="Solid" BorderWidth="1" BorderColor="Gray" />
                                <ItemTemplate>
                                    <asp:Label ID="lbl_keyNo_st" runat="server" Text='<%#Eval("Key_Number") %>'></asp:Label>
                                   
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>

                            <telerik:GridTemplateColumn HeaderText="Plan Qty" AllowFiltering="false">
                                <HeaderStyle   BorderColor="Gray" BorderWidth="1" BorderStyle="Solid" HorizontalAlign="Right" Width="30px" />
                                <ItemStyle   BorderColor="Gray" BorderWidth="1" BorderStyle="Solid" HorizontalAlign="Right" Width="30px" />
                                <FooterStyle   BorderColor="Gray" BorderWidth="1" BorderStyle="Solid" HorizontalAlign="Right" Width="30px"/>
                                <ItemTemplate>
                                    <asp:Label ID="lbl_PlanQTy_st" runat="server" Text='<%#Eval("PlanQTy") %>'></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lbl_TotalPlanQTy_st" runat="server"></asp:Label>
                                </FooterTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="Order Qty" AllowFiltering="false">
                                <HeaderStyle  BorderColor="Gray" BorderWidth="1" BorderStyle="Solid" HorizontalAlign="Right" Width="30px" />
                                <ItemStyle  BorderColor="Gray" BorderWidth="1" BorderStyle="Solid" HorizontalAlign="Right" Width="30px"/>
                                <FooterStyle  BorderColor="Gray" BorderWidth="1" BorderStyle="Solid" HorizontalAlign="Right" Width="30px" />
                                <ItemTemplate>
                                    <asp:Label ID="lbl_OrderQTy_st" runat="server" Text='<%#Eval("OrderQTy") %>'></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lbl_TotalOrderQTy_st" runat="server"></asp:Label>
                                </FooterTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="Pre Rec Qty" AllowFiltering="false">
                                <HeaderStyle  BorderColor="Gray" BorderWidth="1" BorderStyle="Solid" HorizontalAlign="Right" Width="30px"/>
                                <ItemStyle BorderColor="Gray" BorderWidth="1" BorderStyle="Solid" HorizontalAlign="Right" Width="30px" />
                                <FooterStyle  BorderColor="Gray" BorderWidth="1" BorderStyle="Solid" HorizontalAlign="Right" Width="30px"/>
                                <ItemTemplate>
                                    <asp:Label ID="lbl_RecQTy_st" runat="server" Text='<%#Eval("RecQTy") %>'></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lbl_TotalRecfQTy_st" runat="server"></asp:Label>
                                </FooterTemplate>
                            </telerik:GridTemplateColumn>

                             <telerik:GridTemplateColumn HeaderText="Current Rec Qty" AllowFiltering="false">
                                <HeaderStyle  BorderColor="Gray" BorderWidth="1" BorderStyle="Solid" HorizontalAlign="Right" Width="30px"/>
                                <ItemStyle BorderColor="Gray" BorderWidth="1" BorderStyle="Solid" HorizontalAlign="Right" Width="30px" />
                                 <FooterStyle BorderColor="Gray" BorderWidth="1" BorderStyle="Solid" HorizontalAlign="Right" Width="30px" />
                                <ItemTemplate>
                                    <asp:Label ID="lbl_CQTy_st" runat="server" Text='<%#Eval("CQty") %>'></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lbl_TotalCfQTy_st" runat="server"></asp:Label>
                                </FooterTemplate>
                            </telerik:GridTemplateColumn>

                            <telerik:GridTemplateColumn HeaderText="Bal Qty" AllowFiltering="false">
                                <HeaderStyle  BorderColor="Gray" BorderWidth="1" BorderStyle="Solid" HorizontalAlign="Right" Width="30px" />
                                <ItemStyle BorderColor="Gray" BorderWidth="1" BorderStyle="Solid" HorizontalAlign="Right" Width="30px" />
                                <FooterStyle  BorderColor="Gray" BorderWidth="1" BorderStyle="Solid" HorizontalAlign="Right" Width="30px"/>
                                <ItemTemplate>
                                    <asp:Label ID="lbl_BalQty_st" runat="server" Text='<%#Eval("BalQty") %>' Visible="false" ></asp:Label>
                                    <asp:LinkButton ID="lnkbtn_BalQty_st" runat="server" Text='<%#Eval("BalQty") %>' OnClick="lnkbtn_BalQty_st_Click"></asp:LinkButton>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lbl_TotalBalQty_st" runat="server"></asp:Label>
                                </FooterTemplate>
                            </telerik:GridTemplateColumn>
                          
                            <telerik:GridTemplateColumn HeaderText="Current Qty"  AllowFiltering="false">
                                <HeaderStyle BorderColor="Gray" BorderWidth="1" BorderStyle="Solid" HorizontalAlign="Right" Width="30px" />
                               
                                <ItemStyle BorderColor="Gray" BorderWidth="1" BorderStyle="Solid" HorizontalAlign="Right" Width="30px" />
                                <FooterStyle BorderColor="Gray" BorderWidth="1" BorderStyle="Solid" HorizontalAlign="Right" Width="30px" />
                                <ItemTemplate>
                                   <%-- <asp:Label ID="lbl_CurrentQty_st" runat="server" Text='<%#Eval("CQty") %>' ></asp:Label>--%>
                                    <asp:TextBox ID="txt_CurrentQty_st" runat="server" Width="60px" MaxLength="10" CssClass="textbox" AutoPostBack="false" Text='<%#Eval("CQty") %>' onKeyup="checkNumeric(this);"></asp:TextBox>
                                   <%-- <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" Enabled="true" FilterType="Numbers" TargetControlID="txt_CurrentQty"></asp:FilteredTextBoxExtender>--%>
                                    <%-- <asp:CustomValidator ID="CustomValidator1" runat="server" ErrorMessage="Current Qty should be less then the Balance Qty." ValidationGroup="Validation" Text="*"
                                        ClientValidationFunction="Validation" ForeColor="Red"></asp:CustomValidator>
                                    <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="true" ValidationGroup="Validation" ShowSummary="false" />--%>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lbl_TotalCurrentQty_st" runat="server"></asp:Label>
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
                <asp:Label ID="lblchallanno" runat="server"  Visible="false"></asp:Label>
                 <asp:Label ID="lblholidays" runat="server" Visible="false"></asp:Label>
                <asp:TextBox ID="txtDate" runat="server" Visible="false"></asp:TextBox>
            </td>
        </tr>
     
    </table>
</div>
    
</asp:Panel>