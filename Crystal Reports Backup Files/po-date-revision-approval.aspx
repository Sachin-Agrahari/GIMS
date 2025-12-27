<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="Purchase_po_date_revision_approval" Codebehind="po-date-revision-approval.aspx.cs" %>
<%@ Register assembly="Telerik.Web.UI" namespace="Telerik.Web.UI" tagprefix="telerik" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<script type ="text/javascript">
    function checkValues(sender, args) {
        var objCheckbox = document.getElementById(arrChkHead[0]);
        if (objCheckbox.checked) {
            for (var i = 0; i < arrChk.length; i++) {

                var objChk = document.getElementById(arrChk[i]);
                objChk.checked = true;
            }
        }
        else {
            for (var i = 0; i < arrChk.length; i++) {
                var objChk = document.getElementById(arrChk[i]);
                objChk.checked = false;
            }
        }
    }



    function checkValuesFab(sender, args) {
        var objCheckbox = document.getElementById(arrChkHead[0]);
        if (objCheckbox.checked) {
            for (var i = 0; i < arrChk.length; i++) {

                var objChk = document.getElementById(arrChk[i]);
                objChk.checked = true;
            }
        }
        else {
            for (var i = 0; i < arrChk.length; i++) {
                var objChk = document.getElementById(arrChk[i]);
                objChk.checked = false;
            }
        }
    }

</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<table>
<tr><td align ="left"><h2>PO Date Revision Approval</h2></td></tr>
  <tr>
<td align ="left" width ="420px" ><h2>List of (Imported/Local) Items (Pending/Delayed) upto</h2> </td>
    <td align ="left" width ="78px">
<telerik:RadDatePicker ID="DP_Date" runat ="server" Skin="Office2007" Width="75px" 
            Height="13px" Font-Size="12px" DatePopupButton-Visible="false" 
            Font-Names="Arial" AutoPostBack="True" 
            onselecteddatechanged="DP_Date_SelectedDateChanged"  >
           <DateInput ReadOnly ="true" DateFormat="dd-MMM-yyyy"   ID ="DI_Date" runat="server" 
               DisplayDateFormat="dd-MM-yyyy"  ClientEvents-OnFocus="Popup" 
               Width="75px" AutoPostBack="True"  >
<ClientEvents OnFocus="Popup"></ClientEvents>
           </DateInput>

<Calendar ID="Calendar1" UseRowHeadersAsSelectors="False" UseColumnHeadersAsSelectors="False" runat ="server" ViewSelectorText="x" Skin="Office2007"></Calendar>

<DatePopupButton Visible="False" CssClass="" ImageUrl="" HoverImageUrl=""></DatePopupButton>
           </telerik:RadDatePicker></td>
             <td align ="left" width ="80px" ><h2>
           of Type</h2>
           </td>
           <td align ="left" width ="120px" >
               <asp:DropDownList ID="DDL_Type" runat="server" CssClass="list-box" 
                   onselectedindexchanged="DDL_Type_SelectedIndexChanged" 
                   AutoPostBack="True">
               <asp:ListItem Text ="Accessory" Value ="Accessory"></asp:ListItem>
                <asp:ListItem Text ="Fabric" Value ="Fabric"></asp:ListItem>
              </asp:DropDownList>
           </td>
           
           <td align ="left" width ="35px"><h2>For</h2> </td><td align ="left">
               <asp:DropDownList ID="DDL_Items" runat="server" CssClass="list-box" 
                   onselectedindexchanged="DDL_Items_SelectedIndexChanged" 
                   AutoPostBack="True">
               <asp:ListItem Text ="Both Local & Imported Items" Value ="0"></asp:ListItem>
                <asp:ListItem Text ="Local Items" Value ="2"></asp:ListItem>
                 <asp:ListItem Text ="Imported Items" Value ="1"></asp:ListItem>
               </asp:DropDownList>
           </td>
</tr>
<tr><td colspan ="6">
<telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="GV_PODateRevise" 
        runat="server" GridLines="None" Width="1100px"
    Skin="Office2007" AutoGenerateColumns="False" AllowSorting="True" PageSize="15"  
        AllowAutomaticUpdates="True" PagerStyle-Position="Top" 
        AllowPaging="True" onneeddatasource="GV_PODateRevise_NeedDataSource" 
        AllowFilteringByColumn="True" AllowCustomPaging="true" >
        <PagerStyle Mode="NextPrevAndNumeric" />
       
<HeaderContextMenu EnableTheming="True">
<CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
</HeaderContextMenu>

<MasterTableView AutoGenerateColumns="False" CommandItemDisplay ="TopAndBottom">
<CommandItemTemplate><div>
   <asp:Button ID="BTN_Approve" runat="server"  Text="Approve" Width="78px" padding="6px 10px" Font-Size="10px" 
        OnClick="BTN_Approve_Click" ValidationGroup="ValidSave" />
         <asp:Button ID="BTN_Disapprove" runat="server"  Text="Disapprove" Width="78px" padding="6px 10px" Font-Size="10px" 
        OnClick="BTN_Disapprove_Click" ValidationGroup="ValidSaveClose" />
</div></CommandItemTemplate>
<RowIndicatorColumn>
<HeaderStyle Width="20px"></HeaderStyle>
</RowIndicatorColumn>

<ExpandCollapseColumn>
<HeaderStyle Width="20px"></HeaderStyle>
</ExpandCollapseColumn>
  <Columns>
  <telerik:GridTemplateColumn SortExpression="Select" UniqueName="Select"
       EditFormColumnIndex="1" AllowFiltering="false">
         <HeaderTemplate>  <asp:CheckBox ID="CHK_HeadSelect" runat="server" onclick="checkValues();" /></HeaderTemplate>
           <ItemTemplate>
               <asp:CheckBox ID="CHK_Select" runat="server" />
           <telerik:GridCheckBoxColumnEditor ID="chk_Column" runat ="server"></telerik:GridCheckBoxColumnEditor>
           </ItemTemplate>
          </telerik:GridTemplateColumn>
         <telerik:GridBoundColumn UniqueName="buyer" HeaderText="Buyer" DataField="buyer"  > 
         <ItemStyle Width="10%" Wrap="false"/>
         </telerik:GridBoundColumn> 
         <telerik:GridBoundColumn UniqueName="EDP_NUMBER" HeaderText="EDP_NUMBER" DataField="EDP_NUMBER" AllowFiltering="false" Visible ="false" > 
       </telerik:GridBoundColumn>
       <telerik:GridBoundColumn UniqueName="styleNo" HeaderText="style No" DataField="styleNo" FilterControlWidth="45px"  >
        <ItemStyle Width="10%" /> 
       </telerik:GridBoundColumn> 
       
       <telerik:GridBoundColumn UniqueName="Item1" HeaderText="Item" DataField="Item1" AllowFiltering="false" >
       <HeaderStyle HorizontalAlign ="Center" /> 
        <ItemStyle Width="25%" />
       </telerik:GridBoundColumn> 
       
       <telerik:GridBoundColumn UniqueName="vendor" HeaderText="Vendor" DataField="vendor" AllowFiltering="false"> 
        <ItemStyle Width="20%" />
       </telerik:GridBoundColumn> 
       
       <telerik:GridBoundColumn UniqueName="po_no" HeaderText="PO NO" DataField="po_no" FilterControlWidth="45px" > 
        <ItemStyle Width="6%" />
       </telerik:GridBoundColumn> 
             <telerik:GridBoundColumn UniqueName="Ordered_qty" HeaderText="Ord. Qty" DataField="Ordered_qty" AllowFiltering="false"  > 
         <ItemStyle HorizontalAlign="Center" Width ="6%" /> 
       </telerik:GridBoundColumn> 
       
       <telerik:GridBoundColumn UniqueName="balance_qty" HeaderText="Balance"  DataField="balance_qty" AllowFiltering="false" > 
        <ItemStyle Width="5%" />
       </telerik:GridBoundColumn> 
       
       <telerik:GridBoundColumn UniqueName="deldate" HeaderText="Exp. On" dataformatstring="{0:dd-MM-yyyy}" htmlencode="false" DataField="deldate" AllowFiltering="false" > 
        <ItemStyle Width="6%" />
       </telerik:GridBoundColumn> 
       
        <telerik:GridBoundColumn UniqueName="RIH_NEW" HeaderText="RIH" dataformatstring="{0:dd-MM-yyyy}" htmlencode="false" DataField="RIH_NEW" AllowFiltering="false" > 
         <ItemStyle Width="6%" />
       </telerik:GridBoundColumn> 
          <telerik:GridBoundColumn UniqueName="DaysDelayed" HeaderText="Days Del." DataField="DaysDelayed" AllowFiltering="false" >
           <ItemStyle HorizontalAlign="Center" Width ="4%" /> 
       </telerik:GridBoundColumn> 
        <telerik:GridTemplateColumn HeaderText="Revise Dt" 
       EditFormColumnIndex="1" AllowFiltering="false">
        <ItemStyle Width ="6%" />
           <ItemTemplate>          
           <telerik:RadDatePicker ID="DP_ReviseDate" runat ="server" Skin="Office2007" Width="70px" Height="13px" Font-Size="10px" DatePopupButton-Visible="false"
            DbSelectedDate='<%# DateTime.Parse(Eval("approvedate").ToString()) != System.DateTime.MinValue ? Eval("approvedate") : System.DBNull.Value %>'>
            <DateInput ReadOnly ="true" ClientEvents-OnFocus="Popup"   DateFormat="dd-MM-yyyy" ID ="DI_TargetDt" runat="server" DisplayDateFormat="dd-MM-yyyy" 
           DbSelectedDate='<%# DateTime.Parse(Eval("approvedate").ToString()) != System.DateTime.MinValue ? Eval("approvedate") : System.DBNull.Value %>' />
           </telerik:RadDatePicker>            
               <asp:HiddenField ID="HD_Expon" runat="server" Value ='<%# Eval("deldate") %>' />
               
           </ItemTemplate>
           </telerik:GridTemplateColumn>
           <telerik:GridBoundColumn UniqueName="remarks" HeaderText="remarks" DataField="remarks" AllowFiltering="false" >
           <ItemStyle HorizontalAlign="Center" Width ="6%" /> 
       </telerik:GridBoundColumn> 
       
                    
       </Columns>
       

<EditFormSettings>
<EditColumn UniqueName="EditCommandColumn1"></EditColumn></EditFormSettings></MasterTableView><ClientSettings>
            <Selecting AllowRowSelect="True" />
        </ClientSettings>

<FilterMenu EnableTheming="True">
<CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
</FilterMenu>
</telerik:RadGrid>
<telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="GV_PODateReviseFab" 
        runat="server" GridLines="None" Width="1100px"
    Skin="Office2007" AutoGenerateColumns="False" AllowSorting="True" PageSize="15"  
        AllowAutomaticUpdates="True" PagerStyle-Position="Top" 
        AllowPaging="True" onneeddatasource="GV_PODateReviseFab_NeedDataSource" 
        AllowFilteringByColumn="True" AllowCustomPaging="true" >
        <PagerStyle Mode="NextPrevAndNumeric" />
<HeaderContextMenu EnableTheming="True">
<CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
</HeaderContextMenu>

<MasterTableView AutoGenerateColumns="False" CommandItemDisplay ="TopAndBottom">
<CommandItemTemplate><div>
   <asp:Button ID="BTN_ApproveFab" runat="server"  Text="Approve" Width="78px" padding="6px 10px" Font-Size="10px" 
        OnClick="BTN_ApproveFab_Click" ValidationGroup="ValidSaveFab" />
         <asp:Button ID="BTN_DisapproveFab" runat="server"  Text="Disapprove" Width="78px" padding="6px 10px" Font-Size="10px" 
        OnClick="BTN_DisapproveFab_Click" ValidationGroup="ValidSaveFabClose" />
</div></CommandItemTemplate>
<RowIndicatorColumn>
<HeaderStyle Width="20px"></HeaderStyle>
</RowIndicatorColumn>

<ExpandCollapseColumn>
<HeaderStyle Width="20px"></HeaderStyle>
</ExpandCollapseColumn>
  <Columns>
  <telerik:GridTemplateColumn SortExpression="Select" UniqueName="Select"
       EditFormColumnIndex="1" AllowFiltering="false">
         <HeaderTemplate>  <asp:CheckBox ID="CHK_HeadSelect" runat="server" onclick="checkValuesFab();" /></HeaderTemplate>
           <ItemTemplate>
               <asp:CheckBox ID="CHK_Select" runat="server" />
           <telerik:GridCheckBoxColumnEditor ID="chk_Column" runat ="server"></telerik:GridCheckBoxColumnEditor>
           </ItemTemplate>
          </telerik:GridTemplateColumn>
         <telerik:GridBoundColumn UniqueName="buyer" HeaderText="Buyer" DataField="buyer"  > 
         <ItemStyle Width="15%" />
         </telerik:GridBoundColumn> 
     <%--    <telerik:GridBoundColumn UniqueName="FabricID" HeaderText="FabricID" DataField="FabricID" AllowFiltering="false" Visible ="false" > 
       </telerik:GridBoundColumn>--%>
       <telerik:GridBoundColumn UniqueName="styleNo" HeaderText="style No" DataField="styleNo" FilterControlWidth="45px"  >
        <ItemStyle Width="15%" /> 
       </telerik:GridBoundColumn> 
       
       <telerik:GridBoundColumn UniqueName="Item1" HeaderText="Item" DataField="Item1" AllowFiltering="false" >
     
        <ItemStyle Width="20%" />
       </telerik:GridBoundColumn> 
       
       <telerik:GridBoundColumn UniqueName="vendor" HeaderText="Vendor" DataField="vendor" AllowFiltering="false"> 
        <ItemStyle Width="25%" />
       </telerik:GridBoundColumn> 
       
       <telerik:GridBoundColumn UniqueName="po_no" HeaderText="PO NO" DataField="po_no" FilterControlWidth="45px"  > 
        <ItemStyle Width="8%" />
       </telerik:GridBoundColumn> 
            
       <telerik:GridBoundColumn UniqueName="Ordered_qty" HeaderText="Ord. Qty" DataField="Ordered_qty" AllowFiltering="false"  > 
         <ItemStyle HorizontalAlign="Center" Width ="8%" /> 
       </telerik:GridBoundColumn> 
       
       <telerik:GridBoundColumn UniqueName="balance_qty" HeaderText="Balance"  DataField="balance_qty" AllowFiltering="false" > 
        <ItemStyle Width="5%" />
       </telerik:GridBoundColumn> 
       
       <telerik:GridBoundColumn UniqueName="deldate" HeaderText="Exp. On" dataformatstring="{0:dd-MM-yyyy}" htmlencode="false" DataField="deldate" AllowFiltering="false" > 
        <ItemStyle Width="8%" />
       </telerik:GridBoundColumn> 
       
       <telerik:GridBoundColumn UniqueName="DaysDelayed" HeaderText="Days Del." DataField="DaysDelayed" AllowFiltering="false" >
           <ItemStyle HorizontalAlign="Center" Width ="6%" /> 
       </telerik:GridBoundColumn> 
        <telerik:GridTemplateColumn HeaderText="Revise Dt" 
       EditFormColumnIndex="1" AllowFiltering="false">
        <ItemStyle Width ="6%" />
           <ItemTemplate>
           
           <telerik:RadDatePicker ID="DP_ReviseDate" runat ="server" Skin="Office2007" Width="70px" Height="13px" Font-Size="10px" DatePopupButton-Visible="false"
            DbSelectedDate='<%# DateTime.Parse(Eval("approvedate").ToString()) != System.DateTime.MinValue ? Eval("approvedate") : System.DBNull.Value %>'>
            <DateInput ReadOnly ="true" ClientEvents-OnFocus="Popup"   DateFormat="dd-MM-yyyy" ID ="DI_TargetDt" runat="server" DisplayDateFormat="dd-MM-yyyy" 
           DbSelectedDate='<%# DateTime.Parse(Eval("approvedate").ToString()) != System.DateTime.MinValue ? Eval("approvedate") : System.DBNull.Value %>' />
           </telerik:RadDatePicker>
            
               <asp:HiddenField ID="HD_Expon" runat="server" Value ='<%# Eval("deldate") %>' />
               
           </ItemTemplate>
           </telerik:GridTemplateColumn>
            <telerik:GridBoundColumn UniqueName="remarks" HeaderText="remarks" DataField="remarks" AllowFiltering="false" >
           <ItemStyle HorizontalAlign="Center" Width ="6%" /> 
       </telerik:GridBoundColumn> 
            
                    
       </Columns>

<EditFormSettings>
<EditColumn UniqueName="EditCommandColumn1"></EditColumn></EditFormSettings></MasterTableView>
<ClientSettings>
            <Selecting AllowRowSelect="True" />
        </ClientSettings>

<FilterMenu EnableTheming="True">
<CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
</FilterMenu>
</telerik:RadGrid>
</td></tr>
<tr><td>

<asp:CustomValidator runat="server" id="custValid"  ClientValidationFunction="CheckValidData" 
ValidationGroup="ValidSave" Display="None" ></asp:CustomValidator>
<asp:CustomValidator runat="server" id="custValidFab"  ClientValidationFunction="CheckValidDataFab" 
ValidationGroup="ValidSaveFab" Display="None" ></asp:CustomValidator>

<asp:CustomValidator runat="server" id="custValidClose"  ClientValidationFunction="CheckValidDataClose" 
ValidationGroup="ValidSaveClose" Display="None" ></asp:CustomValidator>
<asp:CustomValidator runat="server" id="custValidFabClose"  ClientValidationFunction="CheckValidDataFabClose" 
ValidationGroup="ValidSaveFabClose" Display="None" ></asp:CustomValidator>


 <asp:HiddenField runat="server" id="hdn12345" />

   
 </td></tr>
</table>
</asp:Content>

