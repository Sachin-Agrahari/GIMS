<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="Merchandising_PCDConfirmation" Codebehind="PCDConfirmation.aspx.cs" %>

<%@ Register assembly="Telerik.Web.UI" namespace="Telerik.Web.UI" tagprefix="telerik" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <table>
<tr>
<td><h2>PCD CONFIRMATION</h2></td>
</tr>
<tr><td >
<telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="GV_PCDConfirm" runat="server" GridLines="None" Width="990px"
    Skin="Office2007" AutoGenerateColumns="False" AllowSorting="True" PageSize="15"  
        AllowAutomaticUpdates="True" PagerStyle-Position="Top" 
        AllowPaging="True" onneeddatasource="GV_PCDConfirm_NeedDataSource" 
        AllowFilteringByColumn="True" AllowCustomPaging="true" >
        <PagerStyle Mode="NextPrevAndNumeric" />
<HeaderContextMenu EnableTheming="True">
<CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
</HeaderContextMenu>

<MasterTableView AutoGenerateColumns="False" CommandItemDisplay ="TopAndBottom">
<CommandItemTemplate><div>
   <asp:Button ID="BTN_UpdateGrid" runat="server"  Text="UPDATE" Width="78px" padding="6px 10px" Font-Size="10px" 
        OnClick="BTN_UpdateGrid_Click" />
</div></CommandItemTemplate>
<RowIndicatorColumn>
<HeaderStyle Width="20px"></HeaderStyle>
</RowIndicatorColumn>

<ExpandCollapseColumn>
<HeaderStyle Width="20px"></HeaderStyle>
</ExpandCollapseColumn>
  <Columns>
   <telerik:GridTemplateColumn HeaderText="Select" SortExpression="Select" UniqueName="Select"
       EditFormColumnIndex="1" AllowFiltering="false">
           <ItemTemplate>
               <asp:CheckBox ID="CHK_Select" runat="server" />
           <telerik:GridCheckBoxColumnEditor ID="chk_Column" runat ="server"></telerik:GridCheckBoxColumnEditor>
             
           </ItemTemplate>
         
       </telerik:GridTemplateColumn>
  
  <telerik:GridBoundColumn UniqueName="buyer" HeaderText="Buyer" DataField="buyer" > 
       </telerik:GridBoundColumn> 
       
           
         <telerik:GridTemplateColumn HeaderText="EDP_NUMBER" SortExpression="EDP_NUMBER" UniqueName="EDP_NUMBER" Visible="false"
                        EditFormColumnIndex="1">
                        <ItemTemplate>
                            <asp:Label runat="server" ID="lbl_EDPNo" Text='<%# Eval("EDP_NUMBER") %>'></asp:Label>
                        </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        
                        
                        
                        
       
       <telerik:GridBoundColumn UniqueName="styleNo" HeaderText="style No" DataField="styleNo"   > 
       </telerik:GridBoundColumn> 
       
       <telerik:GridBoundColumn UniqueName="Description" HeaderText="Desc." DataField="Description" AllowFiltering="false" > 
       </telerik:GridBoundColumn> 
       
       <telerik:GridBoundColumn UniqueName="Quantity" HeaderText="Qty" DataField="Quantity" AllowFiltering="false"> 
       </telerik:GridBoundColumn> 
       
       <telerik:GridBoundColumn UniqueName="Unit" HeaderText="Unit" DataField="Unit" AllowFiltering="false" > 
       </telerik:GridBoundColumn> 
       
       <telerik:GridBoundColumn UniqueName="ExFactoryDate" HeaderText="ExFactory Dt" DataField="ExFactoryDate" AllowFiltering="false" > 
       </telerik:GridBoundColumn> 
       
       <telerik:GridBoundColumn UniqueName="DeliveryDate" HeaderText="Delivery Dt" dataformatstring="{0:MMMM d, yyyy}" htmlencode="false" DataField="DeliveryDate" AllowFiltering="false" > 
       </telerik:GridBoundColumn> 
       
       <telerik:GridBoundColumn UniqueName="First_Mode" HeaderText="Mode" DataField="First_Mode" AllowFiltering="false" > 
       </telerik:GridBoundColumn> 
       
        <telerik:GridBoundColumn UniqueName="Order_Rec_Date" HeaderText="Order Rec.Dt" dataformatstring="{0:MMMM d, yyyy}" htmlencode="false" DataField="Order_Rec_Date" AllowFiltering="false" > 
       </telerik:GridBoundColumn> 
       
        <telerik:GridBoundColumn UniqueName="PCD" HeaderText="PCD" dataformatstring="{0:MMMM d, yyyy}" htmlencode="false" DataField="PCD" AllowFiltering="false" > 
       </telerik:GridBoundColumn> 
         <telerik:GridTemplateColumn HeaderText="Revised PCD" AllowFiltering="false">
           <ItemTemplate>
           <telerik:RadDatePicker ID="DP_RevisedPCD" runat ="server" Skin="Office2007" Width="95px" Height="10px" Font-Size="11px">
           <DateInput ReadOnly ="true" DateFormat="dd-MMMM-yyyy" ID ="DI_RevisedPCD" runat="server" DisplayDateFormat="dd-MM-yyyy"  />
           </telerik:RadDatePicker>
           </ItemTemplate>
       </telerik:GridTemplateColumn>
       
        <telerik:GridTemplateColumn HeaderText="Confirm PCD" AllowFiltering="false">
           <ItemTemplate>
               <asp:RadioButtonList ID="RBL_ConfirmPCD" runat="server" RepeatDirection="Horizontal">
               <asp:ListItem Text="Yes" Value="Yes"></asp:ListItem>
               <asp:ListItem Text="No" Value="No"></asp:ListItem>
               </asp:RadioButtonList>
           </ItemTemplate>
       </telerik:GridTemplateColumn>
      
     
               
       </Columns>
       

<EditFormSettings>
<EditColumn UniqueName="EditCommandColumn1"></EditColumn>
</EditFormSettings>
 </MasterTableView>

        <ClientSettings>
            <Selecting AllowRowSelect="True" />
        </ClientSettings>

<FilterMenu EnableTheming="True">
<CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
</FilterMenu>
</telerik:RadGrid>
</td></tr>
</table>
</asp:Content>

