<%@ Page Title="" Language="C#"  AutoEventWireup="true" Inherits="Purchase_PoQtyChange" Codebehind="PoQtyChange.aspx.cs" %>
<%@ Register assembly="Telerik.Web.UI" namespace="Telerik.Web.UI" tagprefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
<title>Richa Group</title>
<link href="css/main.css" rel="stylesheet" type="text/css" />   
 <style type ="text/css">
.col1
{
    float: left;
    width: 140px;
    margin: 4px 0px 4px 0px;
    padding: 4px 5px 4px 0px;
    height:14px;

}

.col2
{
    float: left;
    width: 280px;
    margin: 4px 0px 4px 0px;
    padding: 4px 0px 4px 0px;
    height:14px;
}
.rcbHeader ul,
.rcbFooter ul,.rcbItem ul, .rcbHovered ul, .rcbDisabled ul
{
    width: 100%;
    display: inline-block;
    margin: 0;
    padding: 0;
    list-style-type: none;
}
 .multipleRowsColumns .rcbItem, .multipleRowsColumns .rcbHovered
        {
            float: left;
            margin: 0 1px;
            min-height: 13px;
            overflow: hidden;
            padding: 2px 19px 2px 6px;
            width: 125px;
        }
   
    .loading
    {
        background-color: #eeeefd;
        height: 100%;
        width: 100%;
        text-align: center;
    }
    .loading img
    {
        margin-top: 120px;
        
    }
 
</style>
 <telerik:RadCodeBlock ID="RadCodeBlock" runat="server">
 <script type="text/javascript">
     function CloseAndRebind(args) {
         //alert(GetRadWindow());
         GetRadWindow().BrowserWindow.refreshGrid(args);
         GetRadWindow().close();
     }
     function CloseAndRebindFab(args) {
         //alert(GetRadWindow());
         GetRadWindow().BrowserWindow.refreshGridFab(args);
         GetRadWindow().close();
     }

     function GetRadWindow() {
         var oWindow = null;
         if (window.radWindow) oWindow = window.radWindow; //Will work in Moz in all cases, including clasic dialog
         else if (window.frameElement.radWindow) oWindow = window.frameElement.radWindow; //IE (and Moz as well)

         return oWindow;
     }

     function CancelEdit() {
         GetRadWindow().close();
     }
    function roundNumber(num, dec) {
        var result = Math.round(num * Math.pow(10, dec)) / Math.pow(10, dec);
        return result;
    }
    function newExtraAccessory(sender, args) {
        var cell = sender.get_element().parentNode.parentNode; // Get the corresponding index
        var index = cell.parentNode.rowIndex;
        var grid = $find("<%=GV_Accessory.ClientID %>");
        var MasterTable = grid.get_masterTableView();
        var totalrows = document.getElementById('<%=hid.ClientID%>').value;
        var row;
        if (parseInt(totalrows) > 15) {
            row = MasterTable.get_dataItems()[index - 4];
        }
        else {
            row = MasterTable.get_dataItems()[index - 3];
        }
        var labelNewExtra = row.findElement("LBL_NewExtra"); //accessing standard asp.net server controls
        var labelOrderedQty = row.findElement("LBL_OrderedQty"); //accessing standard asp.net server controls
        var TextboxNewExtra = row.findElement("tbNewExtra"); //accessing standard asp.net server controls
        var HiddenNewExtra = row.findElement("HID_Acc_NewExtra"); //accessing standard asp.net server controls
        if (TextboxNewExtra.value != "") {
            labelNewExtra.innerHTML = roundNumber((parseFloat(TextboxNewExtra.value) * parseFloat(labelOrderedQty.innerHTML)) / 100, 4);
            HiddenNewExtra.value = roundNumber((parseFloat(TextboxNewExtra.value) * parseFloat(labelOrderedQty.innerHTML)) / 100, 4);
        }
        else {
            labelNewExtra.innerHTML = "";
            HiddenNewExtra.value = "";
        }

    }
    function newExtraFabric(sender, args) {
        var cell = sender.get_element().parentNode.parentNode; // Get the corresponding index
        var index = cell.parentNode.rowIndex;
        var grid = $find("<%=GV_Fabric.ClientID %>");
        var MasterTable = grid.get_masterTableView();
        var totalrows = document.getElementById('<%=HID_Fabric.ClientID%>').value;
        var row;
        if (parseInt(totalrows) > 15) {
            row = MasterTable.get_dataItems()[index - 4];
        }
        else {
            row = MasterTable.get_dataItems()[index - 3];
        }
        var labelNewExtra = row.findElement("LBL_NewExtra"); //accessing standard asp.net server controls
        var labelOrderedQty = row.findElement("LBL_OrderedQty"); //accessing standard asp.net server controls
        var TextboxNewExtra = row.findElement("tbNewExtra"); //accessing standard asp.net server controls
        var HiddenNewExtra = row.findElement("HID_Acc_NewExtra"); //accessing standard asp.net server controls
        if (TextboxNewExtra.value != "") {
            labelNewExtra.innerHTML = roundNumber((parseFloat(TextboxNewExtra.value) * parseFloat(labelOrderedQty.innerHTML)) / 100, 4);
            HiddenNewExtra.value = roundNumber((parseFloat(TextboxNewExtra.value) * parseFloat(labelOrderedQty.innerHTML)) / 100, 4);
        }
        else {
            labelNewExtra.innerHTML = "";
            HiddenNewExtra.value = "";
        }

    }
    var number1 = "1234567890."
    function numeric(e, allow) {
        var k;
        k = document.all ? String(e.keyCode) : String(e.which);
        return (allow.indexOf(String.fromCharCode(k)) != -1 || k == 8 || k == 9 || k == 13 || k == 0);
    }
    function CheckValidDataAcc(sender, args) {
        var count = 0;

        for (var i = 0; i < arrChkAcc.length; i++) {

            var objChkAcc = document.getElementById(arrChkAcc[i]);
            var objNewExtraAcc = document.getElementById(arrtbNewExtraAcc[i]);
            var objMOQAcc = document.getElementById(arrtbMOQAcc[i]);
            var objReasonAcc = document.getElementById(arrtbReasonAcc[i]);
            var objRateAcc = document.getElementById(arrtbRateAcc[i]);

            if (objChkAcc.checked) {
                ++count;
                if (objNewExtraAcc.value == "") {

                    alert('Enter New Extra %');
                    objNewExtraAcc.focus();
                    args.IsValid = false;
                    CheckAllMandatory = "false";
                    break;
                }

                else if (objMOQAcc.value == "") {

                    alert('Enter MOQ');
                    objMOQAcc.focus();
                    args.IsValid = false;
                    CheckAllMandatory = "false";
                    break;
                }
                else if (objRateAcc.value == "") {

                    alert('Enter Rate');
                    objRateAcc.focus();
                    args.IsValid = false;
                    CheckAllMandatory = "false";
                    break;
                }
                else if (objReasonAcc.value == "") {

                    alert('Enter Reason');
                    objReasonAcc.focus();
                    args.IsValid = false;
                    CheckAllMandatory = "false";
                    break;
                }
                
                else {

                    CheckAllMandatory = "true";
                }
            }
        }
        if (count == 0) {
            alert("Select Rows To Save");
            CheckAllMandatory = "false";
            args.IsValid = false;
        }
    }




    function ValidRateAcc(sender, args) {
        var count = 0;

        for (var i = 0; i < arrChkAcc.length; i++) {

            var objChkAcc = document.getElementById(arrChkAcc[i]);
            var objReasonAcc = document.getElementById(arrtbReasonAcc[i]);
            var objRateAcc = document.getElementById(arrtbRateAcc[i]);

             if (objRateAcc.value == "") {

                    alert('Enter Rate');
                    objRateAcc.focus();
                    args.IsValid = false;
                    CheckAllMandatory = "false";
                    break;
                }
                else if (objReasonAcc.value == "") {

                    alert('Enter Reason');
                    objReasonAcc.focus();
                    args.IsValid = false;
                    CheckAllMandatory = "false";
                    break;
                }

                else {

                    CheckAllMandatory = "true";
                }
            }
        
        if (count == 0) {
            alert("Select Rows To Save");
            CheckAllMandatory = "false";
            args.IsValid = false;
        }
    }
    
    
    
    
    
    

    function CheckValidDataFab(sender, args) {
        var count = 0;

        for (var i = 0; i < arrChkFab.length; i++) {

            var objChkFab = document.getElementById(arrChkFab[i]);
            var objNewExtraFab = document.getElementById(arrtbNewExtraFab[i]);
            var objMOQFab = document.getElementById(arrtbMOQFab[i]);
            var objReasonFab = document.getElementById(arrtbReasonFab[i]);
            var objRateFab = document.getElementById(arrtbRateFab[i]);

            if (objChkFab.checked) {
                ++count;
                if (objNewExtraFab.value == "") {

                    alert('Enter New Extra %');
                    objNewExtraFab.focus();
                    args.IsValid = false;
                    CheckAllMandatory = "false";
                    break;
                }

                else if (objMOQFab.value == "") {

                    alert('Enter MOQ');
                    objMOQFab.focus();
                    args.IsValid = false;
                    CheckAllMandatory = "false";
                    break;
                }
                else if (objRateFab.value == "") {

                    alert('Enter Rate');
                    objRateFab.focus();
                    args.IsValid = false;
                    CheckAllMandatory = "false";
                    break;
                }
                else if (objReasonFab.value == "") {

                    alert('Enter Reason');
                    objReasonFab.focus();
                    args.IsValid = false;
                    CheckAllMandatory = "false";
                    break;
                }
                
                else {

                    CheckAllMandatory = "true";
                }
            }
        }
        if (count == 0) {
            alert("Select Rows To Save");
            CheckAllMandatory = "false";
            args.IsValid = false;
        }
    }




    function CheckValidDataFab(sender, args) {
        var count = 0;

        for (var i = 0; i < arrChkFab.length; i++) {

            var objChkFab = document.getElementById(arrChkFab[i]);
            var objReasonFab = document.getElementById(arrtbReasonFab[i]);
            var objRateFab = document.getElementById(arrtbRateFab[i]);

            if (objChkFab.checked) {
                ++count;
                 if (objRateFab.value == "") {

                    alert('Enter Rate');
                    objRateFab.focus();
                    args.IsValid = false;
                    CheckAllMandatory = "false";
                    break;
                }
                else if (objReasonFab.value == "") {

                    alert('Enter Reason');
                    objReasonFab.focus();
                    args.IsValid = false;
                    CheckAllMandatory = "false";
                    break;
                }

                else {

                    CheckAllMandatory = "true";
                }
            }
        }
        if (count == 0) {
            alert("Select Rows To Save");
            CheckAllMandatory = "false";
            args.IsValid = false;
        }
    }
    
    
    
               
    
</script>
</telerik:RadCodeBlock>
 
</head>
<body>
    <form id="form1" runat="server">
    <div>
     <table width="990" border="0" cellspacing="0" cellpadding="0" align="center">
     <tr><td>
         <telerik:RadScriptManager ID="RadScriptManager1" runat="server">
         </telerik:RadScriptManager>
     </td></tr>
<tr><td colspan ="4" align ="left"><h2>PO QTY. Amendment</h2></td></tr>
<tr><td class="blk-text">Approval From:</td></tr>
<tr>

 
<td > <telerik:RadComboBox runat="server"  ID="CB_Approval" Height="190px" Width ="480px"
        Skin="Office2007" EnableLoadOnDemand="true" MarkFirstMatch="true"
        HighlightTemplatedItems="true"    DataValueField="Email" 
        DataTextField="Login">
        
        <HeaderTemplate>
            <ul style="line-height:14px;">
                <li class="col1">Approval By</li>
                <li class="col2">Email</li>
            </ul>
        </HeaderTemplate>
        
        <ItemTemplate>
        
          <ul style="line-height:14px;">
                <li class="col1">
                    <%# DataBinder.Eval(Container.DataItem, "Login")%></li>
                <li class="col2">
                    <%# DataBinder.Eval(Container.DataItem, "Email")%></li>
             
            </ul>
        </ItemTemplate>
      
<CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
      
    </telerik:RadComboBox>
    </td>
    <td align ="left">
        &nbsp;</td>

</tr>
<tr><td colspan ="4" height ="250px">
<telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="GV_Accessory" 
        runat="server" GridLines="None" Width="1100px"
    Skin="Office2007" AutoGenerateColumns="False" AllowSorting="True" PageSize="15"  
        AllowAutomaticUpdates="True" PagerStyle-Position="Top" 
        AllowPaging="True" 
        AllowFilteringByColumn="True" AllowCustomPaging="true" 
        onneeddatasource="GV_Accessory_NeedDataSource" >
        <PagerStyle Mode="NextPrevAndNumeric" />
<HeaderContextMenu EnableTheming="True">
<CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
</HeaderContextMenu>

<MasterTableView AutoGenerateColumns="False" CommandItemDisplay ="Top">
<CommandItemTemplate><div>
   <asp:Button ID="BTN_SaveAcc" runat="server"  Text="Save" Width="78px" padding="6px 10px" Font-Size="10px" 
        ValidationGroup="ValidSaveAcc" OnClick="BTN_SaveAcc_Click" />
        
         <asp:Button ID="BTN_AmmendRate" runat="server"  Text="Ammend Rate Only" Width="100px" padding="6px 10px" Font-Size="10px" 
         ValidationGroup="ValidRateAcc" OnClick="BTN_AmmendRate_Click" />
         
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
      
           <ItemTemplate>
               <asp:CheckBox ID="CHK_Select" runat="server" />
          
           </ItemTemplate>
          </telerik:GridTemplateColumn>
          <telerik:GridBoundColumn UniqueName="POaccID" HeaderText="POaccID" DataField="POaccID" AllowFiltering="false" Visible ="false" > 
       </telerik:GridBoundColumn> 
          
        <telerik:GridBoundColumn UniqueName="po_no" HeaderText="PO NO" DataField="po_no" FilterControlWidth="45px" > 
        <ItemStyle Width ="7%" />
       </telerik:GridBoundColumn> 
        <telerik:GridBoundColumn UniqueName="fpoclose" HeaderText="Close" DataField="fpoclose" AllowFiltering="false" > 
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
       
       <telerik:GridBoundColumn UniqueName="grnextrapc_Double" HeaderText="Old Extra%"  DataField="grnextrapc_Double" AllowFiltering="false" > 
        <ItemStyle Width ="5%" />
       </telerik:GridBoundColumn>
        <telerik:GridBoundColumn UniqueName="OldExtra" HeaderText="Old Qty" dataformatstring="{0:0.00}" htmlencode="false" DataField="OldExtra" AllowFiltering="false" > 
       <ItemStyle Width ="5%" />     
       </telerik:GridBoundColumn> 
       
        <telerik:GridTemplateColumn HeaderText="New Extra%" SortExpression="grnextrapc" UniqueName="grnextrapc" AllowFiltering="false">
       
               <ItemTemplate>
               <telerik:RadTextBox ID="tbNewExtra" Runat="server" Text='<%#Bind("grnextrapc") %>' Skin="Office2007" Width="75px" Height="13px"
                Font-Size="11px" onkeypress="return numeric(event,number1);">
                <ClientEvents OnValueChanged ="newExtraAccessory" />
               </telerik:RadTextBox>
               </ItemTemplate>
       </telerik:GridTemplateColumn>
       <telerik:GridTemplateColumn HeaderText="New Qty"  AllowFiltering="false">
     
           <ItemTemplate>
                   <asp:Label ID="LBL_NewExtra" runat="server"  dataformatstring="{0:0.00}" htmlencode="false"></asp:Label>
                     <asp:HiddenField ID="HID_Acc_NewExtra" runat="server" />
               </ItemTemplate>
       </telerik:GridTemplateColumn>
         <telerik:GridTemplateColumn HeaderText="MOQ"  AllowFiltering="false">
        
               <ItemTemplate>
               <telerik:RadTextBox ID="tbMOQ" Runat="server" Skin="Office2007" Width="75px" Height="13px" Font-Size="11px" onkeypress="return numeric(event,number1);">
               </telerik:RadTextBox>
               </ItemTemplate>
       </telerik:GridTemplateColumn>
       <telerik:GridTemplateColumn HeaderText="Rate"  AllowFiltering="false">
        
               <ItemTemplate>
               <telerik:RadTextBox ID="tbRate" Runat="server" Skin="Office2007"  Text='<%#Bind("Rate") %>' dataformatstring="{0:0.00}" htmlencode="false" Width="75px" Height="13px" Font-Size="11px" onkeypress="return numeric(event,number1);">
               </telerik:RadTextBox>
               </ItemTemplate>
       </telerik:GridTemplateColumn>
        <telerik:GridTemplateColumn HeaderText="Reason"  AllowFiltering="false">
         <ItemStyle Width ="7%" />
               <ItemTemplate>
               <telerik:RadTextBox ID="tbReason" Runat="server" Skin="Office2007" Width="75px" Height="13px" Font-Size="11px">
               </telerik:RadTextBox>
               </ItemTemplate>
       </telerik:GridTemplateColumn>          
       </Columns>
       </MasterTableView>
<FilterMenu EnableTheming="True" style="z-index:1000000;">
<CollapseAnimation Type="OutQuint" Duration="200" ></CollapseAnimation>
</FilterMenu>
</telerik:RadGrid>
<telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="GV_Fabric" 
        runat="server" GridLines="None" Width="1100px"
    Skin="Office2007" AutoGenerateColumns="False" AllowSorting="True" PageSize="15"  
        AllowAutomaticUpdates="True" PagerStyle-Position="Top" 
        AllowPaging="True" 
        AllowFilteringByColumn="True" AllowCustomPaging="true" 
        onneeddatasource="GV_Fabric_NeedDataSource" >
        <PagerStyle Mode="NextPrevAndNumeric" />
<HeaderContextMenu EnableTheming="True">
<CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
</HeaderContextMenu>

<MasterTableView AutoGenerateColumns="False" CommandItemDisplay ="TopAndBottom">
<CommandItemTemplate><div>
   <asp:Button ID="BTN_SaveFab" runat="server"  Text="Save" Width="78px" padding="6px 10px" Font-Size="10px" 
        ValidationGroup="ValidSaveFab" OnClick="BTN_SaveFab_Click" />
         <asp:Button ID="BTN_AmmendRateFab" runat="server"  Text="Ammend Rate Only" Width="100px" padding="6px 10px" Font-Size="10px" 
          ValidationGroup="ValidRateFab"  OnClick="BTN_AmmendRate_Fab_Click" />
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
       
           <ItemTemplate>
               <asp:CheckBox ID="CHK_Select" runat="server" />
          
           </ItemTemplate>
          </telerik:GridTemplateColumn>
          <telerik:GridBoundColumn UniqueName="POFabID" HeaderText="POFabID" DataField="POFabID" AllowFiltering="false" Visible ="false" > 
       </telerik:GridBoundColumn> 
        <telerik:GridBoundColumn UniqueName="po_no" HeaderText="PO NO" DataField="po_no" FilterControlWidth="45px" > 
        <ItemStyle Width ="7%" />
       </telerik:GridBoundColumn> 
        <telerik:GridBoundColumn UniqueName="fpoclose" HeaderText="PO Close" DataField="fpoclose" FilterControlWidth="45px" > 
        <ItemStyle Width ="7%" />
       </telerik:GridBoundColumn>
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
                   <asp:Label ID="LBL_OrderedQty" runat="server" Text='<%#Bind("Qty") %>' dataformatstring="{0:0.00}" htmlencode="false"></asp:Label>
               </ItemTemplate>
       </telerik:GridTemplateColumn>
           
       <telerik:GridBoundColumn UniqueName="grnextrapc_Double" HeaderText="Old Extra%"  DataField="grnextrapc_Double" AllowFiltering="false" > 
       <ItemStyle Width ="5%" />
       </telerik:GridBoundColumn>
        <telerik:GridBoundColumn UniqueName="OldExtra" HeaderText="Old Qty" dataformatstring="{0:0.00}" htmlencode="false" DataField="OldExtra" AllowFiltering="false" > 
        <ItemStyle Width ="5%" />
       </telerik:GridBoundColumn> 
       
        <telerik:GridTemplateColumn HeaderText="New Extra%" SortExpression="grnextrapc" UniqueName="grnextrapc" AllowFiltering="false">
        <ItemStyle Width ="5%" />
               <ItemTemplate>
               <telerik:RadTextBox ID="tbNewExtra" Runat="server" Text='<%#Bind("grnextrapc") %>' Skin="Office2007" Width="75px" Height="13px"
                Font-Size="11px" onkeypress="return numeric(event,number1);">
                   <ClientEvents OnValueChanged ="newExtraFabric" />
               </telerik:RadTextBox>
               </ItemTemplate>
       </telerik:GridTemplateColumn>
       
       <telerik:GridTemplateColumn HeaderText="New Qty"  AllowFiltering="false">
       <ItemStyle Width="5%" />
               <ItemTemplate>
                   <asp:Label ID="LBL_NewExtra" runat="server"  dataformatstring="{0:0.00}" htmlencode="false"></asp:Label>
                   <asp:HiddenField ID="HID_Acc_NewExtra" runat="server" />
               </ItemTemplate>
       </telerik:GridTemplateColumn>
       
         <telerik:GridTemplateColumn HeaderText="MOQ"  AllowFiltering="false">
         <ItemStyle Width ="5%" />
               <ItemTemplate>
               <telerik:RadTextBox ID="tbMOQ" Runat="server" Skin="Office2007" Width="75px" Height="13px" Font-Size="11px" onkeypress="return numeric(event,number1);">
               </telerik:RadTextBox>
               </ItemTemplate>
       </telerik:GridTemplateColumn>
        <telerik:GridTemplateColumn HeaderText="Rate"  AllowFiltering="false">
          <ItemStyle Width ="7%" />
               <ItemTemplate>
               <telerik:RadTextBox ID="tbRate" Runat="server" Skin="Office2007"  Text='<%#Bind("Rate") %>' dataformatstring="{0:0.00}" htmlencode="false" Width="75px" Height="13px" Font-Size="11px" onkeypress="return numeric(event,number1);">
               </telerik:RadTextBox>
               </ItemTemplate>
       </telerik:GridTemplateColumn>
        <telerik:GridTemplateColumn HeaderText="Reason"  AllowFiltering="false">
        <ItemStyle Width ="10%" />
               <ItemTemplate>
               <telerik:RadTextBox ID="tbReason" Runat="server" Skin="Office2007" Width="75px" Height="13px" Font-Size="11px">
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
<tr><td colspan ="4">

<asp:CustomValidator runat="server" id="custValidAcc"  ClientValidationFunction="CheckValidDataAcc" 
ValidationGroup="ValidSaveAcc" Display="None" ></asp:CustomValidator>    
<asp:CustomValidator runat="server" id="custValidFab"  ClientValidationFunction="CheckValidDataFab" 
ValidationGroup="ValidSaveFab" Display="None" ></asp:CustomValidator>

<asp:CustomValidator runat="server" id="custValidRate"  ClientValidationFunction="CheckValidRateAcc" 
ValidationGroup="ValidRateAcc" Display="None" ></asp:CustomValidator>    
<asp:CustomValidator runat="server" id="custValidRateFab"  ClientValidationFunction="CheckValidRateFab" 
ValidationGroup="ValidRateFab" Display="None" ></asp:CustomValidator>

<%--<telerik:RadAjaxManager ID="RadAjaxManager1" runat="server">
                <AjaxSettings>
                    <telerik:AjaxSetting AjaxControlID="GV_Accessory">
                        <UpdatedControls>
                            <telerik:AjaxUpdatedControl ControlID="GV_Accessory" LoadingPanelID="AjaxLoadingPanel" />
                        </UpdatedControls>                        
                    </telerik:AjaxSetting>
                      <telerik:AjaxSetting AjaxControlID="GV_Fabric">
                        <UpdatedControls>
                            <telerik:AjaxUpdatedControl ControlID="GV_Fabric" LoadingPanelID="AjaxLoadingPanel" />
                        </UpdatedControls>                        
                    </telerik:AjaxSetting>
                    
                    <telerik:AjaxSetting AjaxControlID="CB_Type">
                        <UpdatedControls>
                            <telerik:AjaxUpdatedControl ControlID="GV_Accessory" LoadingPanelID="AjaxLoadingPanel" />
                        </UpdatedControls>                        
                    </telerik:AjaxSetting>
                    <telerik:AjaxSetting AjaxControlID="CB_Type">
                        <UpdatedControls>
                            <telerik:AjaxUpdatedControl ControlID="GV_Fabric" LoadingPanelID="AjaxLoadingPanel" />
                        </UpdatedControls>                        
                    </telerik:AjaxSetting>
                      <telerik:AjaxSetting AjaxControlID="CB_Type">
                        <UpdatedControls>
                            <telerik:AjaxUpdatedControl ControlID="CB_PO" LoadingPanelID="AjaxLoadingPanel" />
                        </UpdatedControls>                        
                    </telerik:AjaxSetting>
                    
                     <telerik:AjaxSetting AjaxControlID="BTN_Go_Click">
                        <UpdatedControls>
                            <telerik:AjaxUpdatedControl ControlID="GV_Accessory" LoadingPanelID="AjaxLoadingPanel" />
                        </UpdatedControls>                        
                    </telerik:AjaxSetting>
                     <telerik:AjaxSetting AjaxControlID="BTN_Go_Click">
                        <UpdatedControls>
                            <telerik:AjaxUpdatedControl ControlID="GV_Fabric" LoadingPanelID="AjaxLoadingPanel" />
                        </UpdatedControls>                        
                    </telerik:AjaxSetting>
                </AjaxSettings>
            </telerik:RadAjaxManager>--%>
            
            <%--<telerik:RadAjaxLoadingPanel ID="AjaxLoadingPanel" runat="server" 
            Transparency="20" HorizontalAlign="Center" ScrollBars="Auto" ZIndex="900">
            <div class="loading">
                <asp:Image ID="ImageLoading" runat="server" ImageUrl="images/loading.gif"  />
            </div>
        </telerik:RadAjaxLoadingPanel>--%> 
    <asp:HiddenField ID="hid" runat="server" />
    <asp:HiddenField ID="HID_Fabric" runat="server" />
   
 </td></tr>
</table>
</div></form></body></html>
