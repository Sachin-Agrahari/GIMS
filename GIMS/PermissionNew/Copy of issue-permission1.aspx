<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" CodeFile="Copy of issue-permission1.aspx.cs" Inherits="Permission_issue_permission1" %>
<%@ Register assembly="Telerik.Web.UI" namespace="Telerik.Web.UI" tagprefix="telerik" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <link href="css/main.css" rel="stylesheet" type="text/css" />

  <link href="../lw/lightwindow.css" rel="stylesheet" type="text/css" />
    <script src="../lw/prototype.js" type="text/javascript"></script>
    <script src="../lw/effects.js" type="text/javascript"></script>
    <script src="../lw/lightwindow.js" type="text/javascript"></script>

    
    
<script language="javascript" type="text/javascript" >
    function openwindow(test) {
        alert(test);
        location.href = location.href;
    }
    
    </script>
    
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div >
<table width ="900px" cellpadding="2" cellspacing="1" bgcolor="#d6d6d8" border="0" class="table-txts">
<tr><td bgcolor="white"><h2>Issue Permissions to User</h2></td></tr>
<tr ><td width="100%"  bgcolor="white">
<table width="100%" cellpadding="2" cellspacing="1" bgcolor="#d6d6d8" border="0" class="table-txts">
<tr><td  bgcolor="white" align ="right">Select User: </td>
<td bgcolor="white">
    <asp:DropDownList CssClass="list-box" ID="ddl_users" runat="server" AutoPostBack="True" 
        onselectedindexchanged="ddl_users_SelectedIndexChanged">
    </asp:DropDownList>
</td><td bgcolor="white" class="heading-text">
    <asp:LinkButton ID="LBL_Edit" runat="server" CssClass="blk-text" onclick="LBL_Edit_Click"  ></asp:LinkButton>
    </td></tr></table>
<table width="100%" cellpadding="2" cellspacing="1" bgcolor="#d6d6d8" border="0" class="table-txts">
<tr><td bgcolor="#cfe1f7" width ="300px"><b>Form</b></td>
<td bgcolor="#cfe1f7" width ="210"><b>Parent</b></td>
<td bgcolor="#cfe1f7"><b>View</b></td>
<td bgcolor="#cfe1f7"><b>Accessory/Fabric</b></td>
<td bgcolor="#cfe1f7"><b>Local/imported</b></td></tr>
<tr><td bgcolor="white">PO NUMBER UPDATION</td>
<td bgcolor="white">MERCHANDISING</td>
<td bgcolor="white">
    <asp:CheckBox ID="chk1" runat="server" /></td>
<td bgcolor="white">
               &nbsp;</td>
<td bgcolor="white">
    &nbsp;</td>
</tr>

<tr><td bgcolor="white">SMV UPDATION</td>
<td bgcolor="white">MERCHANDISING</td>
<td bgcolor="white">
    <asp:CheckBox ID="chk2" runat="server" /></td>
<td bgcolor="white">
               &nbsp;</td>
<td bgcolor="white">
    &nbsp;</td>
</tr>

<tr><td bgcolor="white">PO CLOSURE APPROVAL</td>
<td bgcolor="white">MERCHANDISING</td>
<td bgcolor="white">
    <asp:CheckBox ID="chk3" runat="server" /></td>
<td bgcolor="white">
               <asp:DropDownList ID="DDL_Type3" runat="server" CssClass="list-box" >
               <asp:ListItem Text ="Accessory" Value ="Accessory"></asp:ListItem>
                <asp:ListItem Text ="Fabric" Value ="Fabric"></asp:ListItem>
                 <asp:ListItem Text ="Both" Value ="Both"></asp:ListItem>
              </asp:DropDownList>
           
</td>
<td bgcolor="white">
  <asp:DropDownList ID="DDL_item3" runat="server" CssClass="list-box" >
               <asp:ListItem Text ="Local" Value ="Local"></asp:ListItem>
                <asp:ListItem Text ="Imported" Value ="Imported"></asp:ListItem>
                 <asp:ListItem Text ="Both" Value ="Both"></asp:ListItem>
              </asp:DropDownList>
</td>
</tr>

<tr><td bgcolor="white">PO DATE REVISION APPROVAL</td>
<td bgcolor="white">MERCHANDISING</td>
<td bgcolor="white">
    <asp:CheckBox ID="chk4" runat="server" /></td>
<td bgcolor="white">
               <asp:DropDownList ID="DDL_Type4" runat="server" CssClass="list-box" >
               <asp:ListItem Text ="Accessory" Value ="Accessory"></asp:ListItem>
                <asp:ListItem Text ="Fabric" Value ="Fabric"></asp:ListItem>
                 <asp:ListItem Text ="Both" Value ="Both"></asp:ListItem>
              </asp:DropDownList>
           
</td>
<td bgcolor="white">
  <asp:DropDownList ID="DDL_item4" runat="server" CssClass="list-box" >
               <asp:ListItem Text ="Local" Value ="Local"></asp:ListItem>
                <asp:ListItem Text ="Imported" Value ="Imported"></asp:ListItem>
                 <asp:ListItem Text ="Both" Value ="Both"></asp:ListItem>
              </asp:DropDownList>
</td>
</tr>

<tr><td bgcolor="white">PO QTY. AMMENDMENT APPROVAL</td>
<td bgcolor="white">MERCHANDISING</td>
<td bgcolor="white">
    <asp:CheckBox ID="chk5" runat="server" /></td>
<td bgcolor="white">
               <asp:DropDownList ID="DDL_Type5" runat="server" CssClass="list-box" >
               <asp:ListItem Text ="Accessory" Value ="Accessory"></asp:ListItem>
                <asp:ListItem Text ="Fabric" Value ="Fabric"></asp:ListItem>
                 <asp:ListItem Text ="Both" Value ="Both"></asp:ListItem>
              </asp:DropDownList>
           
</td>
<td bgcolor="white">
    &nbsp;</td>
</tr>

<tr><td bgcolor="white">PURCHASE ORDER AMENDMENT</td>
<td bgcolor="white">PURCHASE</td>
<td bgcolor="white">
    <asp:CheckBox ID="chk6" runat="server" /></td>
<td bgcolor="white">
               <asp:DropDownList ID="DDL_Type6" runat="server" CssClass="list-box" >
               <asp:ListItem Text ="Accessory" Value ="Accessory"></asp:ListItem>
                <asp:ListItem Text ="Fabric" Value ="Fabric"></asp:ListItem>
                 <asp:ListItem Text ="Both" Value ="Both"></asp:ListItem>
              </asp:DropDownList>
           
</td>
<td bgcolor="white">
  <asp:DropDownList ID="DDL_item6" runat="server" CssClass="list-box" >
               <asp:ListItem Text ="Local" Value ="Local"></asp:ListItem>
                <asp:ListItem Text ="Imported" Value ="Imported"></asp:ListItem>
                 <asp:ListItem Text ="Both" Value ="Both"></asp:ListItem>
              </asp:DropDownList>
</td>
</tr>

<tr><td bgcolor="white">PCD/SMV/EFF./PROD.END.DT. APPROVAL FORM</td>
<td bgcolor="white">PPC</td>
<td bgcolor="white">
    <asp:CheckBox ID="chk7" runat="server" /></td>
<td bgcolor="white">
               &nbsp;</td>
<td bgcolor="white">
    &nbsp;</td>
</tr>

<tr><td bgcolor="white">CLOSE REQUISITION TO RAISE</td>
<td bgcolor="white">PPC</td>
<td bgcolor="white">
    <asp:CheckBox ID="chk8" runat="server" /></td>
<td bgcolor="white">
               <asp:DropDownList ID="DDL_Type8" runat="server" CssClass="list-box" >
               <asp:ListItem Text ="Accessory" Value ="Accessory"></asp:ListItem>
                <asp:ListItem Text ="Fabric" Value ="Fabric"></asp:ListItem>
                 <asp:ListItem Text ="Both" Value ="Both"></asp:ListItem>
              </asp:DropDownList>
           
</td>
<td bgcolor="white">
    &nbsp;</td>
</tr>

<tr><td bgcolor="white">CLOSE PO TO RAISE</td>
<td bgcolor="white">PPC</td>
<td bgcolor="white">
    <asp:CheckBox ID="chk9" runat="server" /></td>
<td bgcolor="white">
               <asp:DropDownList ID="DDL_Type9" runat="server" CssClass="list-box" >
               <asp:ListItem Text ="Accessory" Value ="Accessory"></asp:ListItem>
                <asp:ListItem Text ="Fabric" Value ="Fabric"></asp:ListItem>
                 <asp:ListItem Text ="Both" Value ="Both"></asp:ListItem>
              </asp:DropDownList>
           
</td>
<td bgcolor="white">
    &nbsp;</td>
</tr>

<tr><td bgcolor="white">PURCHASE ORDER</td>
<td bgcolor="white">PPC</td>
<td bgcolor="white">
    <asp:CheckBox ID="chk15" runat="server" /></td>
<td bgcolor="white">
               &nbsp;</td>
<td bgcolor="white">
    &nbsp;</td>
</tr>

<tr><td bgcolor="white">USER TNA APPROVAL</td>
<td bgcolor="white">TIME &amp; ACTION UPDATION</td>
<td bgcolor="white">
    <asp:CheckBox ID="chk10" runat="server" /></td>
<td bgcolor="white">
               &nbsp;</td>
<td bgcolor="white">
    &nbsp;</td>
</tr>

<tr><td bgcolor="white">APPROVE TNA BY MERCHANT</td>
<td bgcolor="white">TIME &amp; ACTION UPDATION</td>
<td bgcolor="white">
    <asp:CheckBox ID="chk11" runat="server" /></td>
<td bgcolor="white">
               &nbsp;</td>
<td bgcolor="white">
    &nbsp;</td>
</tr>

<tr><td bgcolor="white">TNA UPDATION</td>
<td bgcolor="white">TIME &amp; ACTION UPDATION</td>
<td bgcolor="white">
    <asp:CheckBox ID="chk12" runat="server" /></td>
<td bgcolor="white">
               &nbsp;</td>
<td bgcolor="white">
    &nbsp;</td>
</tr>


<tr><td bgcolor="white">BUYERWISE PERFORMANCE</td>
<td bgcolor="white">TIME &amp; ACTION MONITORING</td>
<td bgcolor="white">
    <asp:CheckBox ID="chk13" runat="server" /></td>
<td bgcolor="white">
               &nbsp;</td>
<td bgcolor="white">
    &nbsp;</td>
</tr>

<tr><td bgcolor="white">MERCHANTWISE PERFORMANCE</td>
<td bgcolor="white">TIME &amp; ACTION MONITORING</td>
<td bgcolor="white">
    <asp:CheckBox ID="chk14" runat="server" /></td>
<td bgcolor="white">
               &nbsp;</td>
<td bgcolor="white">
    &nbsp;</td>
</tr>

<tr><td bgcolor="white">TIME &amp; ACTION MENU</td>
<td bgcolor="white">TIME &amp; ACTION MONITORING</td>

<td bgcolor="white" colspan="3">
    <asp:CheckBoxList ID="CheckBoxList1" runat="server">
        <asp:ListItem Value="Budgeting" Text="Budgeting"></asp:ListItem>
        <asp:ListItem Value="BOM" Text="Bill Of Material"></asp:ListItem>
        <asp:ListItem Value="TS" Text="Trim Status"></asp:ListItem>
        <asp:ListItem Value="FS" Text="Fabric Status"></asp:ListItem>
        <asp:ListItem Value="TNA" Text="TNA"></asp:ListItem>
        <asp:ListItem Value="MR" Text="Merchant Report"></asp:ListItem>
        <asp:ListItem Value="PS" Text="Production Status"></asp:ListItem>
    </asp:CheckBoxList>
</td>

</tr>

<tr><td colspan="5" align ="center" bgcolor="white">
 
    <asp:Button ID="BTN_Submit" runat="server" Text="Submit" 
        onclick="BTN_Submit_Click" /></td></tr>

</table>
</td></tr></table>
</div>


   
</asp:Content>

