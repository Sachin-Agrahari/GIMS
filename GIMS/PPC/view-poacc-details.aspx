<%@ Page Language="C#" AutoEventWireup="true" Inherits="PPC_view_poacc_details" Codebehind="view-poacc-details.aspx.cs" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    
   
    

</head>
<body>
    <form id="form1" runat="server">
    <div>
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server">
       </telerik:RadScriptManager>
       <table width ="510px">

<tr><td align ="left" valign="top">
 <asp:Panel ID="dvPlannedDateLog" runat="server" >
<telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="GV_poDtls" runat="server" GridLines="None" Width="495px"
    Skin="Office2007" AutoGenerateColumns="False" PageSize="15"  
        AllowAutomaticUpdates="True" PagerStyle-Position="Top"
        AllowPaging="True" style="margin-bottom: 0px" >
        <PagerStyle Mode="NextPrevAndNumeric" />
<HeaderContextMenu EnableTheming="True">
<CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
</HeaderContextMenu>

<MasterTableView AutoGenerateColumns="False">
<RowIndicatorColumn>
<HeaderStyle Width="20px"></HeaderStyle>
</RowIndicatorColumn>

<ExpandCollapseColumn>
<HeaderStyle Width="20px"></HeaderStyle>
</ExpandCollapseColumn>
  <Columns>
    <telerik:GridBoundColumn UniqueName="ponumber" HeaderText="po no"  DataField="ponumber"> 
       </telerik:GridBoundColumn> 
         <telerik:GridBoundColumn UniqueName="po_date" HeaderText="po_date" dataformatstring="{0:MMMM d, yyyy}" htmlencode="false" DataField="po_date"> 
       </telerik:GridBoundColumn> 
         <telerik:GridBoundColumn UniqueName="ordered_qty" HeaderText="Ordered Qty" DataField="ordered_qty"> 
       </telerik:GridBoundColumn> 
        <telerik:GridBoundColumn UniqueName="reqclose" HeaderText="Balance Qty" DataField="reqclose"> 
       </telerik:GridBoundColumn> 
        </Columns>       
 </MasterTableView>
        <ClientSettings>
            <Selecting AllowRowSelect="True" />
        </ClientSettings>

<FilterMenu EnableTheming="True">
<CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
</FilterMenu>
</telerik:RadGrid>
</asp:Panel>
</td></tr>
</table>
    </div>
    </form>
</body>
</html>
