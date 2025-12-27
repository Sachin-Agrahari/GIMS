<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="Purchase_po_qty_amend_approval" Codebehind="po-qty-amend-approval.aspx.cs" %>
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
            for (var i = 0; i < arrChkFab.length; i++) {

                var objChk = document.getElementById(arrChkFab[i]);
                objChk.checked = true;
            }
        }
        else {
            for (var i = 0; i < arrChkFab.length; i++) {
                var objChk = document.getElementById(arrChkFab[i]);
                objChk.checked = false;
            }
        }
    }

</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<div>
     <table width="990" border="0" cellspacing="0" cellpadding="0" align="center">
     <tr><td>
       
     </td></tr>
<tr><td colspan ="4"  align ="left" nowrap="nowrap"><h2>PO QTY. Amendment Approval for&nbsp;&nbsp; 
               <asp:DropDownList ID="DDL_Type" runat="server" CssClass="list-box" 
                   onselectedindexchanged="DDL_Type_SelectedIndexChanged" 
                   AutoPostBack="True">
               <asp:ListItem Text ="Accessory" Value ="Accessory"></asp:ListItem>
                <asp:ListItem Text ="Fabric" Value ="Fabric"></asp:ListItem>
              </asp:DropDownList></h2>
           </td>
</tr>
<tr><td colspan ="4" height ="250px">
<telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="GV_Accessory" 
        runat="server" GridLines="None" Width="1100px"
    Skin="Office2007" AutoGenerateColumns="False" AllowSorting="True" PageSize="15"  
        AllowAutomaticUpdates="True" PagerStyle-Position="Top" 
        AllowPaging="True" onneeddatasource="GV_Accessory_NeedDataSource" 
        AllowFilteringByColumn="True" AllowCustomPaging="true" >
        
       
        <PagerStyle Mode="NextPrevAndNumeric" />
<HeaderContextMenu EnableTheming="True">
<CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
</HeaderContextMenu>

<MasterTableView AutoGenerateColumns="False" CommandItemDisplay ="Top">
<CommandItemTemplate><div>
   <asp:Button ID="BTN_ApproveAcc" runat="server"  Text="Approve" Width="78px" padding="6px 10px" Font-Size="10px" 
        ValidationGroup="ValidSaveAcc" OnClick="BTN_ApproveAcc_Click" />
         <asp:Button ID="BTN_DisApproveAcc" runat="server"  Text="Disapprove" Width="78px" padding="6px 10px" Font-Size="10px" 
        ValidationGroup="ValidSaveAcc" OnClick="BTN_DisApproveAcc_Click" />
</div></CommandItemTemplate>
<RowIndicatorColumn>
<HeaderStyle Width="20px"></HeaderStyle>
</RowIndicatorColumn>

<ExpandCollapseColumn>
<HeaderStyle Width="20px"></HeaderStyle>
</ExpandCollapseColumn>
  <Columns>
  <telerik:GridTemplateColumn  SortExpression="Select" UniqueName="Select"
       EditFormColumnIndex="1" AllowFiltering="false">   
        <HeaderTemplate>  <asp:CheckBox ID="CHK_HeadSelect" runat="server" onclick="checkValues();" /></HeaderTemplate>   
           <ItemTemplate>
               <asp:CheckBox ID="CHK_Select" runat="server" />          
           </ItemTemplate>
          </telerik:GridTemplateColumn>
          <telerik:GridTemplateColumn  AllowFiltering="false" Visible ="false">
       <ItemTemplate>
               <asp:Label ID="LBL_aid" Runat="server"  Text='<%#Bind("aid") %>'>
               </asp:Label>
                <asp:Label ID="LBL_tid" Runat="server"  Text='<%#Bind("tid") %>'>
               </asp:Label>
                <asp:Label ID="LBL_sid" Runat="server"  Text='<%#Bind("sid") %>'>
               </asp:Label>
                <asp:Label ID="LBL_cid" Runat="server"  Text='<%#Bind("cid") %>'>
               </asp:Label>
               </ItemTemplate>
       </telerik:GridTemplateColumn>
      
        <telerik:GridBoundColumn UniqueName="po_no" HeaderText="PO NO" DataField="po_no" FilterControlWidth="45px" > 
        <ItemStyle Width ="7%" />
       </telerik:GridBoundColumn>       
         <telerik:GridBoundColumn UniqueName="Accessory" HeaderText="Accessory" DataField="Accessory" FilterControlWidth="45px" > 
          <ItemStyle Width ="13%" />
       </telerik:GridBoundColumn>
       <telerik:GridBoundColumn UniqueName="type" HeaderText="Type" DataField="type" FilterControlWidth="45px"  > 
        <ItemStyle Width ="12%" />
       </telerik:GridBoundColumn> 
       
       <telerik:GridBoundColumn UniqueName="sizes" HeaderText="Sizes" DataField="sizes" AllowFiltering="false" >
        <ItemStyle Width ="5%" />
       <HeaderStyle HorizontalAlign ="Center" /> 
       </telerik:GridBoundColumn> 
       
       <telerik:GridBoundColumn UniqueName="name" HeaderText="Color" DataField="name" AllowFiltering="false"> 
        <ItemStyle Width ="7%" />
       </telerik:GridBoundColumn> 
       
       <telerik:GridBoundColumn UniqueName="process" HeaderText="Process" DataField="process" AllowFiltering="false" > 
        <ItemStyle Width ="5%" />
       </telerik:GridBoundColumn> 
       
       <telerik:GridTemplateColumn HeaderText="Ordered Qty"  AllowFiltering="false">
        <ItemStyle Width ="5%" />
               <ItemTemplate>
                   <asp:Label ID="LBL_OrderedQty" runat="server" Text='<%#Bind("Qty") %>' dataformatstring="{0:0.00}" htmlencode="false"></asp:Label>
               </ItemTemplate>
       </telerik:GridTemplateColumn>
       
       <telerik:GridBoundColumn UniqueName="grnextrepcOld" HeaderText="Old Extra%"  DataField="grnextrepcOld" AllowFiltering="false" > 
        <ItemStyle Width ="5%" />
       </telerik:GridBoundColumn>
        <telerik:GridBoundColumn UniqueName="OldExtra" HeaderText="Old Qty" dataformatstring="{0:0.00}" htmlencode="false" DataField="OldExtra" AllowFiltering="false" > 
       <ItemStyle Width ="5%" />     
       </telerik:GridBoundColumn>        
        <telerik:GridTemplateColumn HeaderText="New Extra%" SortExpression="grnextrapc" UniqueName="grnextrapc" AllowFiltering="false">
        <ItemTemplate>
         <asp:Label ID="LBL_NewExtrapc" runat="server" Text='<%#Bind("grnextrapc") %>' dataformatstring="{0:0.00}" htmlencode="false"></asp:Label>
                    
              </ItemTemplate>
       </telerik:GridTemplateColumn>
       <telerik:GridTemplateColumn HeaderText="New Qty"  AllowFiltering="false">
     
           <ItemTemplate>
                   <asp:Label ID="LBL_NewExtraQty" runat="server" Text='<%#Bind("NewExtra") %>' dataformatstring="{0:0.00}" htmlencode="false"></asp:Label>
                    
               </ItemTemplate>
       </telerik:GridTemplateColumn>
       
       
         <telerik:GridTemplateColumn HeaderText="MOQ"  AllowFiltering="false">
     
           <ItemTemplate>
                   <asp:Label ID="LBL_MOQ" runat="server" Text='<%#Bind("MOQ") %>' dataformatstring="{0:0.00}" htmlencode="false"></asp:Label>
               </ItemTemplate>
       </telerik:GridTemplateColumn>
             
       <telerik:GridTemplateColumn HeaderText="Rate"  AllowFiltering="false">
       <ItemTemplate>
               <asp:Label ID="LBL_Rate" Runat="server"  Text='<%#Bind("Rate") %>' dataformatstring="{0:0.00}" htmlencode="false" >
               </asp:Label>
               </ItemTemplate>
       </telerik:GridTemplateColumn>
        <telerik:GridTemplateColumn HeaderText="Reason"  AllowFiltering="false" >
         <ItemStyle Width ="7%" />
              <ItemTemplate>
               <asp:Label ID="tbReason" Runat="server"  Text='<%#Bind("remarks") %>'  >
               </asp:Label>
               </ItemTemplate>              
       </telerik:GridTemplateColumn>    
       
        <telerik:GridTemplateColumn HeaderText="To Approve"  AllowFiltering="false" SortExpression="toApprove" UniqueName="toApprove" >
         <ItemStyle Width ="4%" />
              <ItemTemplate>
               <asp:Label ID="LBL_ToApprove" Runat="server"  Text='<%#Bind("toApprove") %>'  >
               </asp:Label>
               </ItemTemplate>              
       </telerik:GridTemplateColumn>    
       
             
       </Columns>
       </MasterTableView>
 <ClientSettings>
            <Selecting AllowRowSelect="True" />
        </ClientSettings>
<FilterMenu EnableTheming="True">
<CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
</FilterMenu>
</telerik:RadGrid>
<telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="GV_Fabric" 
        runat="server" GridLines="None" Width="1100px"
    Skin="Office2007" AutoGenerateColumns="False" AllowSorting="True" PageSize="15"  
        AllowAutomaticUpdates="True" PagerStyle-Position="Top" 
        AllowPaging="True" 
        AllowFilteringByColumn="True" 
        onneeddatasource="GV_Fabric_NeedDataSource" >
        <PagerStyle Mode="NextPrevAndNumeric" />
<HeaderContextMenu EnableTheming="True">
<CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
</HeaderContextMenu>

<MasterTableView AutoGenerateColumns="False" CommandItemDisplay ="TopAndBottom">
<CommandItemTemplate><div>
    <asp:Button ID="BTN_ApproveFab" runat="server"  Text="Approve" Width="78px" padding="6px 10px" Font-Size="10px" 
        ValidationGroup="ValidSaveAcc" OnClick="BTN_ApproveFab_Click" />
         <asp:Button ID="BTN_DisApproveFab" runat="server"  Text="Disapprove" Width="78px" padding="6px 10px" Font-Size="10px" 
        ValidationGroup="ValidSaveAcc" OnClick="BTN_DisApproveFab_Click" />
</div></CommandItemTemplate>
<RowIndicatorColumn>
<HeaderStyle Width="20px"></HeaderStyle>
</RowIndicatorColumn>

<ExpandCollapseColumn>
<HeaderStyle Width="20px"></HeaderStyle>
</ExpandCollapseColumn>
  <Columns>
  <telerik:GridTemplateColumn  SortExpression="Select" UniqueName="Select"
       EditFormColumnIndex="1" AllowFiltering="false">
       <HeaderTemplate>  <asp:CheckBox ID="CHK_HeadSelect" runat="server" onclick="checkValuesFab();" /></HeaderTemplate>
           <ItemTemplate>
               <asp:CheckBox ID="CHK_Select" runat="server" />
          
           </ItemTemplate>
          </telerik:GridTemplateColumn>
        <telerik:GridTemplateColumn  AllowFiltering="false" Visible ="false">
       <ItemTemplate>
               <asp:Label ID="LBL_aid" Runat="server"  Text='<%#Bind("aid") %>'>
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; </asp:Label>
                <asp:Label ID="LBL_pid" Runat="server"  Text='<%#Bind("pid") %>'>
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; </asp:Label>
                <asp:Label ID="LBL_qid" Runat="server"  Text='<%#Bind("qid") %>'>
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; </asp:Label>
                <asp:Label ID="LBL_cid" Runat="server"  Text='<%#Bind("cid") %>'>
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; </asp:Label>
               </ItemTemplate>
       </telerik:GridTemplateColumn>
        <telerik:GridBoundColumn UniqueName="po_no" HeaderText="PO NO" DataField="po_no" FilterControlWidth="45px" > 
        <ItemStyle Width ="7%" />
       </telerik:GridBoundColumn> 
       <%-- <telerik:GridBoundColumn UniqueName="fpoclose" HeaderText="PO Close" DataField="fpoclose" FilterControlWidth="45px" > 
        <ItemStyle Width ="7%" />
       </telerik:GridBoundColumn>--%>
         <telerik:GridBoundColumn UniqueName="Fabric" HeaderText="Fabric" DataField="Fabric" FilterControlWidth="45px" > 
         <ItemStyle Width ="15%" />
       </telerik:GridBoundColumn>
       <telerik:GridBoundColumn UniqueName="Print" HeaderText="Print" DataField="Print" FilterControlWidth="45px"  > 
       <ItemStyle Width ="5%" />
       </telerik:GridBoundColumn> 
       
       <telerik:GridBoundColumn UniqueName="Quality" HeaderText="Quality" DataField="Quality" AllowFiltering="false" >
       <ItemStyle Width ="15%" />
       <HeaderStyle HorizontalAlign ="Center" /> 
       </telerik:GridBoundColumn> 
       
       <telerik:GridBoundColumn UniqueName="Name" HeaderText="Color" DataField="Name" AllowFiltering="false"> 
       <ItemStyle Width ="15%" />
       </telerik:GridBoundColumn> 
       
       <telerik:GridBoundColumn UniqueName="process" HeaderText="Process" DataField="process" AllowFiltering="false" > 
       <ItemStyle Width ="6%" />
       </telerik:GridBoundColumn> 
         <telerik:GridTemplateColumn HeaderText="Ordered Qty"  AllowFiltering="false">
          <ItemStyle HorizontalAlign="Center" Width ="5%" /> 
               <ItemTemplate>
                   <asp:Label ID="LBL_OrderedQty" runat="server" Text='<%#Bind("Qty") %>' dataformatstring="{0:0.00}" htmlencode="false"></asp:Label></ItemTemplate></telerik:GridTemplateColumn><telerik:GridBoundColumn UniqueName="grnextrepcOld" HeaderText="Old Extra%"  DataField="grnextrepcOld" AllowFiltering="false" > 
       <ItemStyle Width ="5%" />
       </telerik:GridBoundColumn>
        <telerik:GridBoundColumn UniqueName="OldExtra" HeaderText="Old Qty" dataformatstring="{0:0.00}" htmlencode="false" DataField="OldExtra" AllowFiltering="false" > 
        <ItemStyle Width ="5%" />
       </telerik:GridBoundColumn> 
       
        <telerik:GridTemplateColumn HeaderText="New Extra%" SortExpression="grnextrapc" UniqueName="grnextrapc" AllowFiltering="false">
        <ItemStyle Width ="4%" />
               <ItemTemplate>
             <asp:Label ID="LBL_NewExtrapc" runat="server" Text='<%#Bind("grnextrapc") %>' dataformatstring="{0:0.00}" htmlencode="false"></asp:Label></ItemTemplate></telerik:GridTemplateColumn><telerik:GridTemplateColumn HeaderText="New Qty" SortExpression="NewExtra" UniqueName="NewExtra"  AllowFiltering="false">
       <ItemStyle Width="5%" />
               <ItemTemplate>
                   <asp:Label ID="LBL_NewExtraQty" runat="server" Text='<%#Bind("NewExtra") %>' dataformatstring="{0:0.00}" htmlencode="false"></asp:Label></ItemTemplate></telerik:GridTemplateColumn><telerik:GridTemplateColumn HeaderText="MOQ"  AllowFiltering="false">
     
           <ItemTemplate>
                   <asp:Label ID="LBL_MOQ" runat="server" Text='<%#Bind("MOQ") %>' dataformatstring="{0:0.00}" htmlencode="false"></asp:Label></ItemTemplate></telerik:GridTemplateColumn><telerik:GridTemplateColumn HeaderText="Rate"  AllowFiltering="false">
       <ItemTemplate>
               <asp:Label ID="LBL_Rate" Runat="server"  Text='<%#Bind("Rate") %>' dataformatstring="{0:0.00}" htmlencode="false" >
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; </asp:Label>
               </ItemTemplate>
       </telerik:GridTemplateColumn>
        <telerik:GridTemplateColumn HeaderText="Reason"  AllowFiltering="false" >
         <ItemStyle Width ="7%" />
              <ItemTemplate>
                 <asp:Label ID="tbReason" Runat="server"  Text='<%#Bind("remarks") %>'  >
               </asp:Label>
               </ItemTemplate>              
       </telerik:GridTemplateColumn>  
       
        <telerik:GridTemplateColumn HeaderText="To Approve"  AllowFiltering="false" SortExpression="toApprove" UniqueName="toApprove" >
         <ItemStyle Width ="4%" />
              <ItemTemplate>
               <asp:Label ID="LBL_ToApprove" Runat="server"  Text='<%#Bind("toApprove") %>'  >
               </asp:Label>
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
<tr><td colspan ="4">

<asp:CustomValidator runat="server" id="custValidAcc"  ClientValidationFunction="CheckValidDataAcc" 
ValidationGroup="ValidSaveAcc" Display="None" ></asp:CustomValidator><asp:CustomValidator runat="server" id="custValidFab"  ClientValidationFunction="CheckValidDataFab" 
ValidationGroup="ValidSaveFab" Display="None" ></asp:CustomValidator><asp:HiddenField ID="hid" runat="server" />
    <asp:HiddenField ID="HID_Fabric" runat="server" />
   
 </td></tr>
</table>
</div>
</asp:Content>

