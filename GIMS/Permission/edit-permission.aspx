<%@ Page Language="C#" AutoEventWireup="true" Inherits="Permission_edit_permission" Codebehind="edit-permission.aspx.cs" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="css/main.css" rel="stylesheet" type="text/css" />
    
</head>
<body>
    <form id="form1" runat="server">
    <div>
    
        <%--<asp:Table ID="Table1" runat="server" width ="850px" cellpadding="2" cellspacing="1" bgcolor="#d6d6d8" border="0" class="table-txts">
        <asp:TableRow  bgcolor="#cfe1f7">
            <asp:TableCell><b>
                Form
            </b></asp:TableCell>
            <asp:TableCell><b>
                Parent
            </b></asp:TableCell>
            <asp:TableCell><b>
                View
            </b></asp:TableCell>
            <asp:TableCell><b>
                Accessory/Fabric
            </b></asp:TableCell>
            <asp:TableCell><b>
                Local/imported
            </b></asp:TableCell>
            <asp:TableCell><b>
                Update
            </b></asp:TableCell>   
        </asp:TableRow>
        <asp:TableRow><asp:TableCell bgcolor="white">PO NUMBER UPDATION</asp:TableCell>
<asp:TableCell bgcolor="white">MERCHANDISING</asp:TableCell>
<asp:TableCell bgcolor="white">
    <asp:CheckBox ID="CheckBox1" runat="server" /><asp:Label ID="Label1" runat="server" Visible ="false"></asp:Label></asp:TableCell>
<asp:TableCell bgcolor="white">
               &nbsp;</asp:TableCell>
<asp:TableCell bgcolor="white">&nbsp;
    </asp:TableCell><asp:TableCell bgcolor="white">
        
    <asp:LinkButton ID="LinkButton1" runat="server" onclick="lnk1_Click" CssClass ="blk-text" >Update</asp:LinkButton></asp:TableCell>
</asp:TableRow>

<asp:TableRow><asp:TableCell bgcolor="white">SMV UPDATION</asp:TableCell>
<asp:TableCell bgcolor="white">MERCHANDISING</asp:TableCell>
<asp:TableCell bgcolor="white">
    <asp:CheckBox ID="CheckBox2" runat="server" /><asp:Label ID="Label2" runat="server" Visible ="false" /></asp:TableCell>
<asp:TableCell bgcolor="white">
               &nbsp;</asp:TableCell>
<asp:TableCell bgcolor="white">
    &nbsp;</asp:TableCell><asp:TableCell bgcolor="white">
    <asp:LinkButton ID="LinkButton2" runat="server" onclick="lnk2_Click" CssClass="blk-text" >Update</asp:LinkButton></asp:TableCell>
</asp:TableRow>

<asp:TableRow><asp:TableCell bgcolor="white">PO CLOSURE APPROVAL</asp:TableCell>
<asp:TableCell bgcolor="white">MERCHANDISING</asp:TableCell>
<asp:TableCell bgcolor="white">
    <asp:CheckBox ID="CheckBox3" runat="server" /><asp:Label ID="Label3" runat="server" Visible ="false" /></asp:TableCell>
<asp:TableCell bgcolor="white">
               <asp:DropDownList ID="DropDownList1" runat="server" CssClass="list-box" >
               <asp:ListItem Text ="Accessory" Value ="Accessory"></asp:ListItem>
                <asp:ListItem Text ="Fabric" Value ="Fabric"></asp:ListItem>
                 <asp:ListItem Text ="Both" Value ="Both"></asp:ListItem>
              </asp:DropDownList>
           
</asp:TableCell>
<asp:TableCell bgcolor="white">
  <asp:DropDownList ID="DropDownList2" runat="server" CssClass="list-box" >
               <asp:ListItem Text ="Local" Value ="Local"></asp:ListItem>
                <asp:ListItem Text ="Imported" Value ="Imported"></asp:ListItem>
                 <asp:ListItem Text ="Both" Value ="Both"></asp:ListItem>
              </asp:DropDownList>
</asp:TableCell><asp:TableCell bgcolor="white">
   <asp:LinkButton ID="LinkButton3" runat="server" onclick="lnk3_Click" CssClass="blk-text" >Update</asp:LinkButton></asp:TableCell>
</asp:TableRow>

<asp:TableRow><asp:TableCell bgcolor="white">PO DATE REVISION APPROVAL</asp:TableCell>
<asp:TableCell bgcolor="white">MERCHANDISING</asp:TableCell>
<asp:TableCell bgcolor="white">
    <asp:CheckBox ID="CheckBox4" runat="server" /><asp:Label ID="Label4" runat="server" Visible ="false" /></asp:TableCell>
<asp:TableCell bgcolor="white">
               <asp:DropDownList ID="DropDownList3" runat="server" CssClass="list-box" >
               <asp:ListItem Text ="Accessory" Value ="Accessory"></asp:ListItem>
                <asp:ListItem Text ="Fabric" Value ="Fabric"></asp:ListItem>
                 <asp:ListItem Text ="Both" Value ="Both"></asp:ListItem>
              </asp:DropDownList>
           
</asp:TableCell>
<asp:TableCell bgcolor="white">
  <asp:DropDownList ID="DropDownList4" runat="server" CssClass="list-box" >
               <asp:ListItem Text ="Local" Value ="Local"></asp:ListItem>
                <asp:ListItem Text ="Imported" Value ="Imported"></asp:ListItem>
                 <asp:ListItem Text ="Both" Value ="Both"></asp:ListItem>
              </asp:DropDownList>
</asp:TableCell><asp:TableCell bgcolor="white">
   <asp:LinkButton ID="LinkButton4" runat="server" onclick="lnk4_Click" CssClass="blk-text">Update</asp:LinkButton></asp:TableCell>
</asp:TableRow>

<asp:TableRow><asp:TableCell bgcolor="white">PO QTY. AMMENDMENT APPROVAL</asp:TableCell>
<asp:TableCell bgcolor="white">MERCHANDISING</asp:TableCell>
<asp:TableCell bgcolor="white">
    <asp:CheckBox ID="CheckBox5" runat="server" /><asp:Label ID="Label5" runat="server" Visible ="false" /></asp:TableCell>
<asp:TableCell bgcolor="white">
               <asp:DropDownList ID="DropDownList5" runat="server" CssClass="list-box" >
               <asp:ListItem Text ="Accessory" Value ="Accessory"></asp:ListItem>
                <asp:ListItem Text ="Fabric" Value ="Fabric"></asp:ListItem>
                 <asp:ListItem Text ="Both" Value ="Both"></asp:ListItem>
              </asp:DropDownList>
           
</asp:TableCell>
<asp:TableCell bgcolor="white">
    &nbsp;</asp:TableCell><asp:TableCell bgcolor="white">
  <asp:LinkButton ID="LinkButton5" runat="server" onclick="lnk5_Click" CssClass="blk-text" >Update</asp:LinkButton></asp:TableCell>
</asp:TableRow>

<asp:TableRow><asp:TableCell bgcolor="white">PURCHASE ORDER AMENDMENT</asp:TableCell>
<asp:TableCell bgcolor="white">PURCHASE</asp:TableCell>
<asp:TableCell bgcolor="white">
    <asp:CheckBox ID="CheckBox6" runat="server" /><asp:Label ID="Label6" runat="server" Visible ="false" /></asp:TableCell>
<asp:TableCell bgcolor="white">
               <asp:DropDownList ID="DropDownList6" runat="server" CssClass="list-box" >
               <asp:ListItem Text ="Accessory" Value ="Accessory"></asp:ListItem>
                <asp:ListItem Text ="Fabric" Value ="Fabric"></asp:ListItem>
                 <asp:ListItem Text ="Both" Value ="Both"></asp:ListItem>
              </asp:DropDownList>
           
</asp:TableCell>
<asp:TableCell bgcolor="white">
  <asp:DropDownList ID="DropDownList7" runat="server" CssClass="list-box" >
               <asp:ListItem Text ="Local" Value ="Local"></asp:ListItem>
                <asp:ListItem Text ="Imported" Value ="Imported"></asp:ListItem>
                 <asp:ListItem Text ="Both" Value ="Both"></asp:ListItem>
              </asp:DropDownList>
</asp:TableCell><asp:TableCell bgcolor="white">
   <asp:LinkButton ID="LinkButton6" runat="server" onclick="lnk6_Click" CssClass="blk-text">Update</asp:LinkButton></asp:TableCell>
</asp:TableRow>

<asp:TableRow><asp:TableCell bgcolor="white">PCD/SMV/EFF./PROD.END.DT. APPROVAL FORM</asp:TableCell>
<asp:TableCell bgcolor="white">PPC</asp:TableCell>
<asp:TableCell bgcolor="white">
    <asp:CheckBox ID="CheckBox7" runat="server" /><asp:Label ID="Label7" runat="server" Visible ="false" /></asp:TableCell>
<asp:TableCell bgcolor="white">
               &nbsp;</asp:TableCell>
<asp:TableCell bgcolor="white">
    &nbsp;</asp:TableCell><asp:TableCell bgcolor="white">
    <asp:LinkButton ID="LinkButton7" runat="server" onclick="lnk7_Click" CssClass="blk-text" >Update</asp:LinkButton></asp:TableCell>
</asp:TableRow>

<asp:TableRow><asp:TableCell bgcolor="white">CLOSE REQUISITION TO RAISE</asp:TableCell>
<asp:TableCell bgcolor="white">PPC</asp:TableCell>
<asp:TableCell bgcolor="white">
    <asp:CheckBox ID="CheckBox8" runat="server" /><asp:Label ID="Label8" runat="server" Visible ="false" /></asp:TableCell>
<asp:TableCell bgcolor="white">
               <asp:DropDownList ID="DropDownList8" runat="server" CssClass="list-box" >
               <asp:ListItem Text ="Accessory" Value ="Accessory"></asp:ListItem>
                <asp:ListItem Text ="Fabric" Value ="Fabric"></asp:ListItem>
                 <asp:ListItem Text ="Both" Value ="Both"></asp:ListItem>
              </asp:DropDownList>
           
</asp:TableCell>
<asp:TableCell bgcolor="white">
    &nbsp;</asp:TableCell><asp:TableCell bgcolor="white">
    <asp:LinkButton ID="LinkButton8" runat="server" onclick="lnk8_Click" CssClass="blk-text" >Update</asp:LinkButton></asp:TableCell>
</asp:TableRow>

<asp:TableRow><asp:TableCell bgcolor="white">CLOSE PO TO RAISE</asp:TableCell>
<asp:TableCell bgcolor="white">PPC</asp:TableCell>
<asp:TableCell bgcolor="white">
    <asp:CheckBox ID="CheckBox9" runat="server" /><asp:Label ID="Label9" runat="server" Visible ="false" /></asp:TableCell>
<asp:TableCell bgcolor="white">
               <asp:DropDownList ID="DropDownList9" runat="server" CssClass="list-box" >
               <asp:ListItem Text ="Accessory" Value ="Accessory"></asp:ListItem>
                <asp:ListItem Text ="Fabric" Value ="Fabric"></asp:ListItem>
                 <asp:ListItem Text ="Both" Value ="Both"></asp:ListItem>
              </asp:DropDownList>
           
</asp:TableCell>
<asp:TableCell bgcolor="white">
    &nbsp;</asp:TableCell><asp:TableCell bgcolor="white">
    <asp:LinkButton ID="LinkButton9" runat="server" onclick="lnk9_Click" CssClass="blk-text" >Update</asp:LinkButton></asp:TableCell>
</asp:TableRow>

<asp:TableRow><asp:TableCell bgcolor="white">PURCHASE ORDER</asp:TableCell>
<asp:TableCell bgcolor="white">PPC</asp:TableCell>
<asp:TableCell bgcolor="white">
    <asp:CheckBox ID="CheckBox10" runat="server" /><asp:Label ID="Label10" runat="server" 
        Visible ="false" /></asp:TableCell>
<asp:TableCell bgcolor="white">
               &nbsp;</asp:TableCell>
<asp:TableCell bgcolor="white">
    &nbsp;</asp:TableCell><asp:TableCell bgcolor="white">
    <asp:LinkButton ID="LinkButton10" runat="server" onclick="lnk16_Click" CssClass="blk-text" >Update</asp:LinkButton></asp:TableCell>
</asp:TableRow>

<asp:TableRow><asp:TableCell bgcolor="white">USER TNA APPROVAL</asp:TableCell>
<asp:TableCell bgcolor="white">TIME & ACTION UPDATION</asp:TableCell>
<asp:TableCell bgcolor="white">
    <asp:CheckBox ID="CheckBox11" runat="server" /><asp:Label ID="Label11" runat="server" Visible ="false" /></asp:TableCell>
<asp:TableCell bgcolor="white">
               &nbsp;</asp:TableCell>
<asp:TableCell bgcolor="white">
    &nbsp;</asp:TableCell><asp:TableCell bgcolor="white">
   <asp:LinkButton ID="LinkButton11" runat="server" onclick="lnk10_Click" CssClass="blk-text" >Update</asp:LinkButton></asp:TableCell>
</asp:TableRow>

<asp:TableRow><asp:TableCell bgcolor="white">APPROVE TNA BY MERCHANT</asp:TableCell>
<asp:TableCell bgcolor="white">TIME & ACTION UPDATION</asp:TableCell>
<asp:TableCell bgcolor="white">
    <asp:CheckBox ID="CheckBox12" runat="server" /><asp:Label ID="Label12" runat="server" Visible ="false" /></asp:TableCell>
<asp:TableCell bgcolor="white">
               &nbsp;</asp:TableCell>
<asp:TableCell bgcolor="white">
    &nbsp;</asp:TableCell><asp:TableCell bgcolor="white">
    <asp:LinkButton ID="LinkButton12" runat="server" onclick="lnk11_Click" 
            CssClass="blk-text" >Update</asp:LinkButton></asp:TableCell>
</asp:TableRow>

<asp:TableRow><asp:TableCell bgcolor="white">TNA UPDATION</asp:TableCell>
<asp:TableCell bgcolor="white">TIME & ACTION UPDATION</asp:TableCell>
<asp:TableCell bgcolor="white">
    <asp:CheckBox ID="CheckBox13" runat="server" /><asp:Label ID="Label13" runat="server" Visible ="false" /></asp:TableCell>
<asp:TableCell bgcolor="white">
               &nbsp;</asp:TableCell>
<asp:TableCell bgcolor="white">
    &nbsp;</asp:TableCell><asp:TableCell bgcolor="white">
   <asp:LinkButton ID="LinkButton13" runat="server" onclick="lnk12_Click" CssClass="blk-text" >Update</asp:LinkButton></asp:TableCell>
</asp:TableRow>

<asp:TableRow><asp:TableCell bgcolor="white">BUYERWISE PERFORMANCE</asp:TableCell>
<asp:TableCell bgcolor="white">TIME & ACTION MONITORING</asp:TableCell>
<asp:TableCell bgcolor="white">
    <asp:CheckBox ID="CheckBox14" runat="server" /><asp:Label ID="Label14" runat="server" Visible ="false" /></asp:TableCell>
<asp:TableCell bgcolor="white">
               &nbsp;</asp:TableCell>
<asp:TableCell bgcolor="white">
    &nbsp;</asp:TableCell><asp:TableCell bgcolor="white">
   <asp:LinkButton ID="LinkButton14" runat="server" CssClass="blk-text" onclick="lnk13_Click" >Update</asp:LinkButton></asp:TableCell>
</asp:TableRow>

<asp:TableRow><asp:TableCell bgcolor="white">MERCHANTWISE PERFORMANCE</asp:TableCell>
<asp:TableCell bgcolor="white">TIME & ACTION MONITORING</asp:TableCell>
<asp:TableCell bgcolor="white">
    <asp:CheckBox ID="chk14" runat="server" /><asp:Label ID="LBL14" runat="server" Visible ="false" /></asp:TableCell>
<asp:TableCell bgcolor="white">
               &nbsp;</asp:TableCell>
<asp:TableCell bgcolor="white">
    &nbsp;</asp:TableCell><asp:TableCell bgcolor="white">
   <asp:LinkButton ID="lnk14" runat="server" CssClass="blk-text" onclick="lnk14_Click" >Update</asp:LinkButton></asp:TableCell>
</asp:TableRow>

<asp:TableRow><asp:TableCell bgcolor="white">TIME & ACTION MENU</asp:TableCell>
<asp:TableCell bgcolor="white">TIME & ACTION MONITORING</asp:TableCell>

<asp:TableCell bgcolor="white" colspan="3">
<asp:Label ID="lbl15" runat="server" Visible ="false" />
    <asp:CheckBoxList ID="CheckBoxList1" runat="server">
        <asp:ListItem Value="Budgeting" Text="Budgeting"></asp:ListItem>
        <asp:ListItem Value="BOM" Text="Bill Of Material"></asp:ListItem>
        <asp:ListItem Value="TS" Text="Trim Status"></asp:ListItem>
        <asp:ListItem Value="FS" Text="Fabric Status"></asp:ListItem>
        <asp:ListItem Value="TNA" Text="TNA"></asp:ListItem>
        <asp:ListItem Value="MR" Text="Merchant Report"></asp:ListItem>
        <asp:ListItem Value="PS" Text="Production Status"></asp:ListItem>
    </asp:CheckBoxList>
</asp:TableCell>
<asp:TableCell bgcolor="white">
   <asp:LinkButton ID="lnk15" runat="server" CssClass="blk-text" 
        onclick="lnk15_Click" >Update</asp:LinkButton></asp:TableCell>
</asp:TableRow>
        </asp:Table>--%>
        
        
    <table width ="850px" cellpadding="2" cellspacing="1" bgcolor="#d6d6d8" border="0" class="table-txts">
    <tr><td bgcolor="white" colspan ="6" align ="left"><h2>Edit User Permissions</h2></td></tr>
    <tr><td bgcolor="white" colspan ="6">User :&nbsp; <asp:Label ID="LBL_User" runat="server"></asp:Label>
        <br />    
                    </td></tr>
<tr><td bgcolor="#cfe1f7" ><b>Form</b></td><td bgcolor="#cfe1f7" ><b>Parent</b></td><td bgcolor="#cfe1f7" ><b>View</b></td>
<td bgcolor="#cfe1f7"><b>Accessory/Fabric</b></td><td bgcolor="#cfe1f7"><b>Local/imported</b></td><td bgcolor="#cfe1f7"><b>Update</b></td>

</tr>
<tr><td bgcolor="white">PO NUMBER UPDATION</td>
<td bgcolor="white">MERCHANDISING</td>
<td bgcolor="white">
    <asp:CheckBox ID="chk1" runat="server" /><asp:Label ID="LBL1" runat="server" Visible ="false"></asp:Label></td>
<td bgcolor="white">
               &nbsp;</td>
<td bgcolor="white">
    </td><td bgcolor="white">
        
    <asp:LinkButton ID="lnk1" runat="server" onclick="lnk1_Click" CssClass ="blk-text" >Update</asp:LinkButton></td>
</tr>

<tr><td bgcolor="white">SMV UPDATION</td>
<td bgcolor="white">MERCHANDISING</td>
<td bgcolor="white">
    <asp:CheckBox ID="chk2" runat="server" /><asp:Label ID="LBL2" runat="server" Visible ="false" /></td>
<td bgcolor="white">
               &nbsp;</td>
<td bgcolor="white">
    &nbsp;</td><td bgcolor="white">
    <asp:LinkButton ID="lnk2" runat="server" onclick="lnk2_Click" CssClass="blk-text" >Update</asp:LinkButton></td>
</tr>

<tr><td bgcolor="white">PO CLOSURE APPROVAL</td>
<td bgcolor="white">MERCHANDISING</td>
<td bgcolor="white">
    <asp:CheckBox ID="chk3" runat="server" /><asp:Label ID="LBL3" runat="server" Visible ="false" /></td>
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
</td><td bgcolor="white">
   <asp:LinkButton ID="lnk3" runat="server" onclick="lnk3_Click" CssClass="blk-text" >Update</asp:LinkButton></td>
</tr>

<tr><td bgcolor="white">PO DATE REVISION APPROVAL</td>
<td bgcolor="white">MERCHANDISING</td>
<td bgcolor="white">
    <asp:CheckBox ID="chk4" runat="server" /><asp:Label ID="LBL4" runat="server" Visible ="false" /></td>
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
</td><td bgcolor="white">
   <asp:LinkButton ID="lnk4" runat="server" onclick="lnk4_Click" CssClass="blk-text">Update</asp:LinkButton></td>
</tr>

<tr><td bgcolor="white">PO QTY. AMMENDMENT APPROVAL</td>
<td bgcolor="white">MERCHANDISING</td>
<td bgcolor="white">
    <asp:CheckBox ID="chk5" runat="server" /><asp:Label ID="LBL5" runat="server" Visible ="false" /></td>
<td bgcolor="white">
               <asp:DropDownList ID="DDL_Type5" runat="server" CssClass="list-box" >
               <asp:ListItem Text ="Accessory" Value ="Accessory"></asp:ListItem>
                <asp:ListItem Text ="Fabric" Value ="Fabric"></asp:ListItem>
                 <asp:ListItem Text ="Both" Value ="Both"></asp:ListItem>
              </asp:DropDownList>
           
</td>
<td bgcolor="white">
    &nbsp;</td><td bgcolor="white">
  <asp:LinkButton ID="lnk5" runat="server" onclick="lnk5_Click" CssClass="blk-text" >Update</asp:LinkButton></td>
</tr>

<tr><td bgcolor="white">PURCHASE ORDER AMENDMENT</td>
<td bgcolor="white">PURCHASE</td>
<td bgcolor="white">
    <asp:CheckBox ID="chk6" runat="server" /><asp:Label ID="LBL6" runat="server" Visible ="false" /></td>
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
</td><td bgcolor="white">
   <asp:LinkButton ID="lnk6" runat="server" onclick="lnk6_Click" CssClass="blk-text">Update</asp:LinkButton></td>
</tr>

<tr><td bgcolor="white">PCD/SMV/EFF./PROD.END.DT. APPROVAL FORM</td>
<td bgcolor="white">PPC</td>
<td bgcolor="white">
    <asp:CheckBox ID="chk7" runat="server" /><asp:Label ID="LBL7" runat="server" Visible ="false" /></td>
<td bgcolor="white">
               &nbsp;</td>
<td bgcolor="white">
    &nbsp;</td><td bgcolor="white">
    <asp:LinkButton ID="lnk7" runat="server" onclick="lnk7_Click" CssClass="blk-text" >Update</asp:LinkButton></td>
</tr>

<tr><td bgcolor="white">CLOSE REQUISITION TO RAISE</td>
<td bgcolor="white">PPC</td>
<td bgcolor="white">
    <asp:CheckBox ID="chk8" runat="server" /><asp:Label ID="LBL8" runat="server" Visible ="false" /></td>
<td bgcolor="white">
               <asp:DropDownList ID="DDL_Type8" runat="server" CssClass="list-box" >
               <asp:ListItem Text ="Accessory" Value ="Accessory"></asp:ListItem>
                <asp:ListItem Text ="Fabric" Value ="Fabric"></asp:ListItem>
                 <asp:ListItem Text ="Both" Value ="Both"></asp:ListItem>
              </asp:DropDownList>
           
</td>
<td bgcolor="white">
    &nbsp;</td><td bgcolor="white">
    <asp:LinkButton ID="lnk8" runat="server" onclick="lnk8_Click" CssClass="blk-text" >Update</asp:LinkButton></td>
</tr>

<tr><td bgcolor="white">CLOSE PO TO RAISE</td>
<td bgcolor="white">PPC</td>
<td bgcolor="white">
    <asp:CheckBox ID="chk9" runat="server" /><asp:Label ID="LBL9" runat="server" Visible ="false" /></td>
<td bgcolor="white">
               <asp:DropDownList ID="DDL_Type9" runat="server" CssClass="list-box" >
               <asp:ListItem Text ="Accessory" Value ="Accessory"></asp:ListItem>
                <asp:ListItem Text ="Fabric" Value ="Fabric"></asp:ListItem>
                 <asp:ListItem Text ="Both" Value ="Both"></asp:ListItem>
              </asp:DropDownList>
           
</td>
<td bgcolor="white">
    &nbsp;</td><td bgcolor="white">
    <asp:LinkButton ID="lnk9" runat="server" onclick="lnk9_Click" CssClass="blk-text" >Update</asp:LinkButton></td>
</tr>

<tr><td bgcolor="white">PURCHASE ORDER</td>
<td bgcolor="white">PPC</td>
<td bgcolor="white">
    <asp:CheckBox ID="chk15" runat="server" /><asp:Label ID="LBL16" runat="server" 
        Visible ="false" /></td>
<td bgcolor="white">
               &nbsp;</td>
<td bgcolor="white">
    &nbsp;</td><td bgcolor="white">
    <asp:LinkButton ID="lnk16" runat="server" onclick="lnk16_Click" CssClass="blk-text" >Update</asp:LinkButton></td>
</tr>

<tr><td bgcolor="white">USER TNA APPROVAL</td>
<td bgcolor="white">TIME & ACTION UPDATION</td>
<td bgcolor="white">
    <asp:CheckBox ID="chk10" runat="server" /><asp:Label ID="LBL10" runat="server" Visible ="false" /></td>
<td bgcolor="white">
               &nbsp;</td>
<td bgcolor="white">
    &nbsp;</td><td bgcolor="white">
   <asp:LinkButton ID="lnk10" runat="server" onclick="lnk10_Click" CssClass="blk-text" >Update</asp:LinkButton></td>
</tr>

<tr><td bgcolor="white">APPROVE TNA BY MERCHANT</td>
<td bgcolor="white">TIME & ACTION UPDATION</td>
<td bgcolor="white">
    <asp:CheckBox ID="chk11" runat="server" /><asp:Label ID="LBL11" runat="server" Visible ="false" /></td>
<td bgcolor="white">
               &nbsp;</td>
<td bgcolor="white">
    &nbsp;</td><td bgcolor="white">
    <asp:LinkButton ID="lnk11" runat="server" onclick="lnk11_Click" 
            CssClass="blk-text" >Update</asp:LinkButton></td>
</tr>

<tr><td bgcolor="white">TNA UPDATION</td>
<td bgcolor="white">TIME & ACTION UPDATION</td>
<td bgcolor="white">
    <asp:CheckBox ID="chk12" runat="server" /><asp:Label ID="LBL12" runat="server" Visible ="false" /></td>
<td bgcolor="white">
               &nbsp;</td>
<td bgcolor="white">
    &nbsp;</td><td bgcolor="white">
   <asp:LinkButton ID="lnk12" runat="server" onclick="lnk12_Click" CssClass="blk-text" >Update</asp:LinkButton></td>
</tr>

<tr><td bgcolor="white">BUYERWISE PERFORMANCE</td>
<td bgcolor="white">TIME & ACTION MONITORING</td>
<td bgcolor="white">
    <asp:CheckBox ID="chk13" runat="server" /><asp:Label ID="LBL13" runat="server" Visible ="false" /></td>
<td bgcolor="white">
               &nbsp;</td>
<td bgcolor="white">
    &nbsp;</td><td bgcolor="white">
   <asp:LinkButton ID="lnk13" runat="server" CssClass="blk-text" onclick="lnk13_Click" >Update</asp:LinkButton></td>
</tr>

<tr><td bgcolor="white">MERCHANTWISE PERFORMANCE</td>
<td bgcolor="white">TIME & ACTION MONITORING</td>
<td bgcolor="white">
    <asp:CheckBox ID="chk14" runat="server" /><asp:Label ID="LBL14" runat="server" Visible ="false" /></td>
<td bgcolor="white">
               &nbsp;</td>
<td bgcolor="white">
    &nbsp;</td><td bgcolor="white">
   <asp:LinkButton ID="lnk14" runat="server" CssClass="blk-text" onclick="lnk14_Click" >Update</asp:LinkButton></td>
</tr>

<tr><td bgcolor="white">TIME & ACTION MENU</td>
<td bgcolor="white">TIME & ACTION MONITORING</td>

<td bgcolor="white" colspan="3">
<asp:Label ID="lbl15" runat="server" Visible ="false" />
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
<td bgcolor="white">
   <asp:LinkButton ID="lnk15" runat="server" CssClass="blk-text" 
        onclick="lnk15_Click" >Update</asp:LinkButton></td>
</tr>
</table>
    </div>
    </form>
</body>
</html>
