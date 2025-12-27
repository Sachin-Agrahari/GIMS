<%@ Page Language="C#" AutoEventWireup="true" Inherits="TandAapproval_TNA_logDetails" Codebehind="logDetails.aspx.cs" %>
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
 <asp:Panel ID="PnlLogs" GroupingText="Logs"  Width="835px"  runat="server">
<table width ="825px">

<tr>

<td align ="left" valign="top">
  <!--<asp:Panel ID="dvStatusChangeLog"  runat="server" GroupingText="Status Date"></asp:Panel>-->
<asp:Label ID="lblName" runat="server"></asp:Label><br /><br />
<telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="GV_StatusChangeLog" runat="server" GridLines="None" Width="100%"
    Skin="Office2007" AutoGenerateColumns="False" PageSize="15"  
        AllowAutomaticUpdates="True" PagerStyle-Position="Top"
        AllowPaging="True" style="margin-bottom: 0px"  >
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
  <telerik:GridBoundColumn UniqueName="PreviousStatus" HeaderText="Status Log" DataField="PreviousStatus"> 
       </telerik:GridBoundColumn> 
         <telerik:GridBoundColumn UniqueName="Status_Remark" HeaderText="Status Remark" DataField="Status_Remark"> 
       </telerik:GridBoundColumn> 
         <telerik:GridBoundColumn UniqueName="RevisedDate" HeaderText="Date Time" DataField="RevisedDate"> 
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

 
</td>
</tr>
</table>
</asp:Panel>
     
</div>
    </form>
</body>
</html>
