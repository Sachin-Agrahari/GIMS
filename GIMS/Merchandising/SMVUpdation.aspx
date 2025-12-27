<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="Merchandising_SMVUpdation" Codebehind="SMVUpdation.aspx.cs" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
       <link href="../../../windowfiles/dhtmlwindow.css" rel="stylesheet" />
    <script src="../../../windowfiles/dhtmlwindow.js" type="text/javascript"></script>
    <script type="text/javascript">  
    var number1 = "1234567890."
    function numeric(e, allow) {
        var k;
        k = document.all ? String(e.keyCode) : String(e.which);
        return (allow.indexOf(String.fromCharCode(k)) != -1 || k == 8 || k == 9 || k == 13 || k == 0);
    }
    
   function tabKeypress(e,textboxID,rowindex,allow) 
    {    
               var masterTable = $find("<%= GV_SMVUpdate.ClientID %>").get_masterTableView();             
                var row = masterTable.get_dataItems();
                masterTable.get_dataItems()[rowindex].findElement("CHK_Select").checked = true; 
                
                var k;
                k = document.all ? String(e.keyCode) : String(e.which);
            
                 var num1 = e;
                 
//                 if(isNaN(num1)){
//	                   return (false);
//                 }else{
	                 return (true);
//                 }
    } 
            
        function OnKeyPress(sender, args)
        {
          alert(sender.get_masterTableView().get_selectedItems()[0]._itemIndexHierarchical);
        }

   function ValueChanged(sender, args) {
            var grid = $find("<%= GV_SMVUpdate.ClientID %>");
            if (grid) {
                var MasterTable = grid.get_masterTableView();
                var Rows = MasterTable.get_dataItems();
                for (var i = 0; i < Rows.length; i++) {
                    var row = Rows[i];
                    var getCellText = row.get_cell("TB_Eff").innerHTML;
                    if (getCellText == "TB_Eff") {
                        var TextGirdAmntAlloc = $telerik.findControl(row.get_element(), "TextGirdAmntAlloc");
                        TextGirdAmntAlloc.set_value(row.get_cell("ID").innerHTML);
                    } 
                }
            }
        }
        
    function CheckValidData(sender, args) {
        var count = 0;

        for (var i = 0; i < arrChk.length; i++) {

            var objChk = document.getElementById(arrChk[i]);
            var objSMV = document.getElementById(arrtxtSMV[i]);
            var objEffPer = document.getElementById(arrtxtEffPer[i]);

            if (objChk.checked) {
                ++count;
//                if (objSMV.value == "") {

//                    alert('Enter SMV');
//                    objSMV.focus();
//                    args.IsValid = false;
//                    break;
//                }

//                else if (objEffPer.value == "") {

//                    alert('Enter Eff %');
//                    objEffPer.focus();
//                    args.IsValid = false;
//                    break;
//                }
//                else {

                    args.IsValid = true;
                    
//                }
            }
        }
        if (count == 0) {
            alert("Select Rows To Update");
            args.IsValid = false;
        }
    }
    </script>

    <style type="text/css">
        .style1
        {
            text-align: right;
        }
        .Display
        {
            display: none;
        }
        .modalBackground
        {
            background-color: Gray;
            filter: alpha(opacity=50);
            opacity: 0.7;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <table>
        <tr>
            <td>
                <h2>
                    PRODUCTION TARGET COST UPDATION<asp:Button ID="BtnPOp" runat="server" Text="Button" CssClass="Display" />
                    <asp:Button ID="Button3" runat="server" Text="Button" CssClass="Display" />
                </h2>
            </td>
        </tr>
        <tr>
            <td>
                <asp:Panel ID="PnlSMV" runat="server" ScrollBars="Horizontal" Width="1150px">
                    <telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="GV_SMVUpdate" runat="server"
                        GridLines="None" Width="1140px" Skin="Office2007" AutoGenerateColumns="False"
                        AllowSorting="True" PageSize="15"  PagerStyle-Position="Top"
                        AllowPaging="True" OnNeedDataSource="GV_SMVUpdate_NeedDataSource" AllowFilteringByColumn="True"
                        AllowCustomPaging="true" OnItemDataBound="GV_SMVUpdate_ItemDataBound" OnItemCommand="GV_SMVUpdate_ItemCommand">
                        <PagerStyle Mode="NextPrevAndNumeric" />
                        <HeaderContextMenu EnableTheming="True">
                            <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                        </HeaderContextMenu>
                        <MasterTableView AutoGenerateColumns="False" CommandItemDisplay="TopAndBottom">
                            <RowIndicatorColumn>
                                <HeaderStyle Width="20px"></HeaderStyle>
                            </RowIndicatorColumn>
                            <CommandItemTemplate>
                                <div>
                                    <table width="100%">
                                        <tr valign="middle">
                                            <td align="left" style="width: 400px">
                                                <asp:Button ID="BTN_UpdateGrid" runat="server" Text="UPDATE" Width="78px" padding="6px 10px"
                                                    Font-Size="10px" ValidationGroup="ValidSave" OnClick="BTN_UpdateGrid_Click" />
                                            </td>
                                            <td align="right">
                                                <%if (hdnfilterType.Value == "All")
                                                  {%>
                                                <asp:Button ID="BtnAll" runat="server" Text="●All" Font-Size="10px" BorderStyle="Double"
                                                    Font-Bold="True" CssClass="ActiveRow_Office2007" OnClick="BtnAll_Click" Width="100px" />
                                                <asp:Button ID="BtnPending" runat="server" Text="Pending" Font-Size="10px" BorderStyle="Double"
                                                    Font-Bold="True" CssClass="GridRow_Office2007" OnClick="BtnPending_Click" Width="100px" />
                                                <%}
                                                  else
                                                  { %>
                                                <asp:Button ID="Button1" runat="server" Text="All" CssClass="GridRow_Office2007"
                                                    Font-Size="10px" BorderStyle="Double" Font-Bold="True" OnClick="BtnAll_Click"
                                                    Width="100px" />
                                                <asp:Button ID="Button2" runat="server" Text="●Pending" Font-Size="10px" BorderStyle="Double"
                                                    Font-Bold="True" CssClass="ActiveRow_Office2007" OnClick="BtnPending_Click" Width="100px" />
                                                <%} %>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                            </td>
                                            <td align="right" style="font-size: 11.5px; color: Red">
                                                Enter Target cost for production (do&#39;t enter actual taken from Buyer)
                                            </td>
                                        </tr>
                                    </table>
                                </div>
                            </CommandItemTemplate>
                            <ExpandCollapseColumn>
                                <HeaderStyle Width="20px"></HeaderStyle>
                            </ExpandCollapseColumn>
                            <Columns>
                                <telerik:GridTemplateColumn HeaderText="Select" SortExpression="Select" UniqueName="Select"
                                    EditFormColumnIndex="1" AllowFiltering="false">
                                    <ItemTemplate>
                                        <asp:CheckBox ID="CHK_Select" runat="server" />
                                        <telerik:GridCheckBoxColumnEditor ID="chk_Column" runat="server">
                                        </telerik:GridCheckBoxColumnEditor>
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridBoundColumn UniqueName="buyer" HeaderText="Buyer" DataField="buyer"
                                    FilterControlWidth="48px" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains">
                                    <ItemStyle Width="12%" />
                                </telerik:GridBoundColumn>
                                <telerik:GridTemplateColumn HeaderText="KeyNo" SortExpression="KeyNo" UniqueName="KeyNo"
                                    Visible="false" EditFormColumnIndex="1">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lbl_KeyNo" Text='<%# Eval("Key_Number") %>'></asp:Label>
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridBoundColumn UniqueName="styleNo" HeaderText="style No" DataField="styleNo"
                                    FilterControlWidth="48px" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains">
                                    <ItemStyle Width="12%" />
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn UniqueName="Description" HeaderText="Desc." DataField="Description"
                                    AllowFiltering="false">
                                    <ItemStyle Width="6%" />
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn UniqueName="Quantity" HeaderText="Qty" DataField="Quantity"
                                    AllowFiltering="false">
                                    <ItemStyle Width="5%" />
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn UniqueName="Unit" HeaderText="Unit" DataField="Unit" AllowFiltering="false">
                                    <ItemStyle Width="4%" />
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn UniqueName="DtExFactoryDate" HeaderText="ExFactory Dt" DataField="DtExFactoryDate"
                                    AllowFiltering="false" DataFormatString="{0:dd/MM/yyyy}" HtmlEncode="false">
                                    <ItemStyle Width="10%" />
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn UniqueName="DtDeliveryDate" HeaderText="Delivery Dt" DataFormatString="{0:dd/MM/yyyy}"
                                    HtmlEncode="false" DataField="DtDeliveryDate" AllowFiltering="false">
                                    <ItemStyle Width="10%" />
                                </telerik:GridBoundColumn>
                                <%--       <telerik:GridBoundColumn UniqueName="First_Mode" HeaderText="Mode" DataField="First_Mode" AllowFiltering="false" > 
        <ItemStyle Width ="4%" />
       </telerik:GridBoundColumn> --%>
                                <telerik:GridBoundColumn UniqueName="DtOrder_Rec_Date" HeaderText="Order Rec.Dt"
                                    DataFormatString="{0:dd/MM/yyyy}" HtmlEncode="false" DataField="DtOrder_Rec_Date"
                                    AllowFiltering="false">
                                    <ItemStyle Width="9%" />
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn UniqueName="DtPCD" HeaderText="PCD" DataFormatString="{0:dd/MM/yyyy}"
                                    HtmlEncode="false" DataField="DtPCD" AllowFiltering="false">
                                    <ItemStyle Width="8%" />
                                </telerik:GridBoundColumn>
                                <telerik:GridTemplateColumn HeaderText="SMV" AllowFiltering="false" UniqueName="SMV"
                                    DataField="SMV">
                                    <ItemTemplate>
                                        <telerik:RadTextBox ID="TB_SMV" runat="server" Skin="Office2007" Text='<%# Eval("SMV") %>'
                                            Width="30px" Height="13px" Font-Size="11px" Enabled="false" Visible ="false"  CssClass="style1">
                                        </telerik:RadTextBox>

                                             <a href="#" class="hrefbtnCss"  style="width: 1000px;text-decoration:none;" onfocus="return CheckInput();" 
                                                    onclick="ajaxwin=dhtmlwindow.open('ajaxbox<%#Eval("Key_Number") %>', 'iframe', '../Production/Report/OperationBreakDownReport/DefaultPopup.aspx?Style=<%#Eval("styleNo") %>&Buyer=<%#Eval("buyer") %>&Garment=<%#Eval("Description")%>&Key_number=<%#Eval("Key_Number") %>',
                                                     'OB', 'width=1000px,height=700px,left=200px,top=20px,resize=0,scrolling=1'); return false"  title="OB">
                                                 
                                                    <u><%#Eval("SMV") %></u> </a>

                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridTemplateColumn HeaderText="Eff. %" AllowFiltering="false">
                                    <ItemTemplate>
                                        <telerik:RadTextBox ID="TB_Eff" runat="server" Skin="Office2007" Width="30px" Height="13px" Text='<%# Eval("EFF") %>'
                                            Font-Size="11px" Enabled="false" CssClass="style1">
                                            <%--onkeypress="return numeric(event,number1);">--%>
                                        </telerik:RadTextBox>
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridTemplateColumn HeaderText="IE Target" AllowFiltering="false">
                                    <ItemTemplate>
                                        <telerik:RadTextBox ID="TB_IE_Target" runat="server" Skin="Office2007" Width="30px" Height="13px"
                                            Font-Size="11px"  CssClass="style1" Text='<%# Eval("IE_Cost") %>'
                                            onkeypress="return numeric(event,number1);">
                                        </telerik:RadTextBox>
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridTemplateColumn UniqueName="SampleSMV" HeaderText="Smpl.SMV" DataField="SampleSMV" Visible="false"
                                    AllowFiltering="false" SortExpression="SampleSMV">
                                    <ItemStyle Width="3%" />
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lbl_SampleSMV" Text='<%# Eval("SampleSMV") %>'></asp:Label>
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridTemplateColumn HeaderText="Cutting" AllowFiltering="false">
                                    <ItemTemplate>
                                       <%-- <telerik:RadTextBox ID="TB_Cutting" runat="server" Skin="Office2007" Text='<%# Eval("Cutting") %>'
                                            Width="30px" Height="13px" Font-Size="10px" >
                                        </telerik:RadTextBox>--%>
                                        <asp:TextBox ID="TB_Cutting" runat="server" Skin="Office2007" Text='<%# Eval("Cutting") %>'
                                            Width="30px" Height="13px" Font-Size="10px" CssClass="style1"></asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="FilteredCutting" runat="server" TargetControlID="TB_Cutting" FilterType="Numbers">
                                        </asp:FilteredTextBoxExtender>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Right" />
                                </telerik:GridTemplateColumn>
                                <telerik:GridTemplateColumn HeaderText="Sewing" AllowFiltering="false">
                                    <ItemTemplate>
                                        <%--<telerik:RadTextBox ID="TB_Sewing" runat="server" Skin="Office2007" Text='<%# Eval("SEWING") %>'
                                            Width="30px" Height="13px" Font-Size="10px">
                                        </telerik:RadTextBox>--%>
                                        <asp:TextBox  ID="TB_Sewing" runat="server" Skin="Office2007" Text='<%# Eval("SEWING") %>'
                                            Width="30px" Height="13px" Font-Size="10px" CssClass="style1"> </asp:TextBox>
                                            
                                        <asp:FilteredTextBoxExtender ID="FilteredSewing" runat="server" TargetControlID="TB_Sewing" FilterType="Numbers">
                                        </asp:FilteredTextBoxExtender>
                                    </ItemTemplate>                                    
                                    <ItemStyle HorizontalAlign="Right" />                                    
                                </telerik:GridTemplateColumn>
                                <%--     <telerik:GridTemplateColumn HeaderText="EMBROIDERY (MACHINE)" AllowFiltering="false">
           <ItemTemplate>
               <telerik:RadTextBox ID="TB_EmbroideryMachine" runat="server" Skin="Office2007" Text='<%# Eval("EMBROIDERY_MACHINE") %>' Width="55px" Height="13px" Font-Size="11px" onkeypress="return numeric(event,number1);">
               </telerik:RadTextBox>               
           </ItemTemplate>
       </telerik:GridTemplateColumn>
       --%>
                                <telerik:GridTemplateColumn HeaderText="Embroidery" AllowFiltering="false">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="LB_Embroidery" runat="server" CommandName="KeyNO" CommandArgument='<%# Eval("Key_Number") %>'><%# Eval("Embroidery")%></asp:LinkButton>
                                        <%--       <telerik:RadTextBox ID="TB_EmbroideryHAND" runat="server" Skin="Office2007" Text='<%# Eval("EMBROIDERY_HAND") %>' Width="55px" Height="13px" Font-Size="11px" onkeypress="return numeric(event,number1);">
               </telerik:RadTextBox>--%>
                                    </ItemTemplate>                                    
                                    <ItemStyle HorizontalAlign="Right" />                                    
                                </telerik:GridTemplateColumn>
                                <%--   <telerik:GridTemplateColumn HeaderText="EMBROIDERY (COMPUTER)" AllowFiltering="false">
           <ItemTemplate>
               <telerik:RadTextBox ID="TB_EmbroideryCOMPUTER" runat="server" Skin="Office2007" Text='<%# Eval("EMBROIDERY_COMPUTER") %>' Width="55px" Height="13px" Font-Size="11px" onkeypress="return numeric(event,number1);">
               </telerik:RadTextBox>
           </ItemTemplate>
       </telerik:GridTemplateColumn>
       --%>
                                <telerik:GridTemplateColumn HeaderText="Finishing" AllowFiltering="false">
                                    <ItemTemplate>
                                      <%--  <telerik:RadTextBox ID="TB_Finishing" runat="server" Skin="Office2007" Text='<%# Eval("FINISHING") %>'
                                            Width="30px" Height="13px" Font-Size="11px"  >
                                        </telerik:RadTextBox>--%>
                                        
                                        <asp:TextBox  ID="TB_Finishing" runat="server" Skin="Office2007" Text='<%# Eval("FINISHING") %>'
                                            Width="30px" Height="13px" Font-Size="11px" CssClass="style1" > </asp:TextBox>
                                            
                                         <asp:FilteredTextBoxExtender ID="FilteredFinishing" runat="server" TargetControlID="TB_Finishing" FilterType="Numbers">
                                        </asp:FilteredTextBoxExtender>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Right" />
                                </telerik:GridTemplateColumn>
                                <telerik:GridTemplateColumn HeaderText="Washing" AllowFiltering="false">
                                    <ItemTemplate>
                                       <%-- <telerik:RadTextBox ID="TB_Washing" runat="server" Skin="Office2007" Text='<%# Eval("WASHING") %>'
                                            Width="30px" Height="13px" Font-Size="11px">
                                        </telerik:RadTextBox>--%>
                                        
                                           <asp:TextBox ID="TB_Washing" runat="server" Skin="Office2007" Text='<%# Eval("WASHING") %>'
                                            Width="30px" Height="13px" Font-Size="11px" CssClass="style1"> </asp:TextBox>
                                            
                                        <asp:FilteredTextBoxExtender ID="FilteredWashing" runat="server" TargetControlID="TB_Washing" FilterType="Numbers">
                                        </asp:FilteredTextBoxExtender>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Right" />
                                </telerik:GridTemplateColumn>
                                <telerik:GridTemplateColumn HeaderText="Packing" AllowFiltering="false">
                                    <ItemTemplate>
                                      <%--  <telerik:RadTextBox ID="TB_Packing" runat="server" Skin="Office2007" Text='<%# Eval("PACKING") %>'
                                            Width="30px" Height="13px" Font-Size="11px">
                                        </telerik:RadTextBox>--%>
                                        
                                           <asp:TextBox ID="TB_Packing" runat="server" Skin="Office2007" Text='<%# Eval("PACKING") %>'
                                            Width="30px" Height="13px" Font-Size="11px" CssClass="style1" > </asp:TextBox>
                                            
                                          <asp:FilteredTextBoxExtender ID="FilteredPacking" runat="server" TargetControlID="TB_Packing" FilterType="Numbers">
                                        </asp:FilteredTextBoxExtender>
                                        
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Right" />
                                </telerik:GridTemplateColumn>
                                <telerik:GridTemplateColumn HeaderText="Other" AllowFiltering="false">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="LB_Other" runat="server" CommandName="Other" CommandArgument='<%# Eval("Key_Number") %>'><%# Eval("OTHER")%></asp:LinkButton>
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>
                            </Columns>
                            <EditFormSettings>
                                <EditColumn UniqueName="EditCommandColumn1">
                                </EditColumn>
                            </EditFormSettings>
                        </MasterTableView>
                        
                    </telerik:RadGrid>
                </asp:Panel>
                <asp:CustomValidator runat="server" ID="custValid" ClientValidationFunction="CheckValidData"
                    ValidationGroup="ValidSave" Display="None"></asp:CustomValidator>
            </td>
        </tr>
        <tr>
            <td>
                <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server" TargetControlID="BtnPOp"
                    PopupControlID="PnlEmbroidery" BackgroundCssClass="modalBackground">
                </asp:ModalPopupExtender>
                <asp:Panel ID="PnlEmbroidery" runat="server" ScrollBars="Horizontal" Width="530px"
                    BackColor="Black">
                    <table style="width: 100%; background-position: right">
                        <tr>
                            <td style="background-color: #99CCFF" class="style1">
                                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                &nbsp;
                                <asp:Label ID="LblKeyNo" runat="server" Text="" Visible="false"></asp:Label>
                                <asp:Label ID="LblAccessory" runat="server" Text=""></asp:Label>
                                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                &nbsp; &nbsp; &nbsp;
                                <asp:ImageButton ID="ImageButton1" runat="server" Height="18px" ImageUrl="~/images/index.jpeg"
                                    Width="26px" />
                            </td>
                        </tr>
                        <tr>
                            <td class="style1">
                                <telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="GV_Embroidery" runat="server"
                                    GridLines="None" Width="522px" Skin="Office2007" AutoGenerateColumns="False"
                                    AllowSorting="True" PageSize="15" AllowAutomaticUpdates="True" PagerStyle-Position="Top"
                                    AllowPaging="True" AllowFilteringByColumn="True" AllowCustomPaging="true" OnItemDataBound="GV_SMVUpdate_ItemDataBound"
                                    Style="text-align: center">
                                    <PagerStyle Mode="NextPrevAndNumeric" />
                                    <HeaderContextMenu EnableTheming="True">
                                        <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                                    </HeaderContextMenu>
                                    <MasterTableView AutoGenerateColumns="False" CommandItemDisplay="TopAndBottom">
                                        <CommandItemTemplate>
                                            <div>
                                                <asp:Button ID="BTN_UpdateAcc" runat="server" Text="UPDATE" Width="78px" padding="6px 10px"
                                                    Font-Size="10px" OnClick="BTN_UpdateAcc_Click" />
                                            </div>
                                        </CommandItemTemplate>
                                        <RowIndicatorColumn>
                                            <HeaderStyle Width="20px"></HeaderStyle>
                                        </RowIndicatorColumn>
                                        <ExpandCollapseColumn>
                                            <HeaderStyle Width="20px" />
                                        </ExpandCollapseColumn>
                                        <Columns>
                                            <telerik:GridTemplateColumn HeaderText="KeyNo" UniqueName="KeyNo" AllowFiltering="false"
                                                EditFormColumnIndex="1" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lbl_BID" Text='<%# Eval("ACCESSORYID") %>'></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridBoundColumn UniqueName="EmbroideryType" HeaderText="Accessory" DataField="Accessory"
                                                AllowFiltering="false">
                                                <ItemStyle Width="60%" />
                                            </telerik:GridBoundColumn>
                                            <telerik:GridTemplateColumn HeaderText="Rate" UniqueName="ERate" AllowFiltering="false"
                                                EditFormColumnIndex="2">
                                                <ItemTemplate>
                                                    <telerik:RadTextBox ID="TB_ERate" CssClass="style1" runat="server" Skin="Office2007" Text='<%# Eval("Rate") %>'
                                                        Width="55px" Height="13px" Font-Size="11px" onkeypress="return numeric(event,number1);">
                                                    </telerik:RadTextBox>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                        </Columns>
                                    </MasterTableView>
                                    <GroupingSettings CaseSensitive="False" />
                                    <ClientSettings>
                                        <Selecting AllowRowSelect="True" />
                                    </ClientSettings>
                                    <FilterMenu EnableTheming="True">
                                        <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                                    </FilterMenu>
                                </telerik:RadGrid>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </td>
        </tr>
        <asp:HiddenField ID="hdnfilterType" runat="server" />
    </table>
</asp:Content>
