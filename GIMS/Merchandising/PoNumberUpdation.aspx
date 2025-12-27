<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="Merchandising_PoNumberUpdation" EnableEventValidation="false" Codebehind="PoNumberUpdation.aspx.cs" %>

<%@ Register assembly="Telerik.Web.UI" namespace="Telerik.Web.UI" tagprefix="telerik" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <table>
<tr>
<td><h2>PO NUMBER UPDATION</h2></td>
</tr>
<tr><td >
<telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="GV_POnumber" runat="server" GridLines="None" Width="990px"
    Skin="Office2007" AutoGenerateColumns="False" AllowSorting="True" PageSize="15"  
        AllowAutomaticUpdates="True" PagerStyle-Position="Top" 
        AllowPaging="True" onneeddatasource="GV_POnumber_NeedDataSource" 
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
       
       <telerik:GridBoundColumn UniqueName="First_Mode" HeaderText="Ist Mode" DataField="First_Mode" AllowFiltering="false" > 
       </telerik:GridBoundColumn> 
       
        <telerik:GridBoundColumn UniqueName="Order_Rec_Date" HeaderText="Order Rec.Dt" dataformatstring="{0:MMMM d, yyyy}" htmlencode="false" DataField="Order_Rec_Date" AllowFiltering="false" > 
       </telerik:GridBoundColumn> 
       
        <telerik:GridBoundColumn UniqueName="PCD" HeaderText="PCD" dataformatstring="{0:MMMM d, yyyy}" htmlencode="false" DataField="PCD" AllowFiltering="false" > 
       </telerik:GridBoundColumn> 
       
    
       <telerik:GridTemplateColumn HeaderText="PO Number" SortExpression="ponumber" UniqueName="ponumber"
       EditFormColumnIndex="1" AllowFiltering="false" >
           <ItemTemplate>
              <%-- <asp:TextBox ID="tbPONumber" runat="server"></asp:TextBox>--%>
               <telerik:RadTextBox ID="tbPONumber" Runat="server" Skin="Office2007" Width="75px" Height="10px" Font-Size="11px">
               </telerik:RadTextBox>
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

