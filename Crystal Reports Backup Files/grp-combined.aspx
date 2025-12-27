<%@ Page Language="C#" AutoEventWireup="true" Inherits="PPC_grp_combined" Codebehind="grp-combined.aspx.cs" %>
<%@ Register assembly="Telerik.Web.UI" namespace="Telerik.Web.UI" tagprefix="telerik" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
     <link href="css/main.css" rel="stylesheet" type="text/css" />
    <script language ="javascript" type ="text/javascript">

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
        function Popup(sender, args) {
            sender.Owner.showPopup();
        }
             



        var number1 = "1234567890."
        function numeric(e, allow) {
            var k;
            k = document.all ? String(e.keyCode) : String(e.which);
            return (allow.indexOf(String.fromCharCode(k)) != -1 || k == 8 || k == 9 || k == 13 || k == 0);
        }
        function Popup(sender, args) {
            sender.Owner.showPopup();
        }
        function CheckValidData(sender, args) {
            var count = 0;

//          for (var i = 0; i < arrChk.length; i++) {

            //  var objChk = document.getElementById(arrChk[i]);
//              var objRevisedPCD = document.getElementById(arrRevisedPCD[i]);
//              var objSMV = document.getElementById(arrSMV[i]);
//              var objEFF = document.getElementById(arrEFF[i]);
//              var objProdEndDT = document.getElementById(arrProdEndDt[i]);


            if (objChk.checked) {
                  ++count;
//                  if (objRevisedPCD.value == "") {

//                      alert('Enter Revised PCD');
//                      objRevisedPCD.focus();
//                      args.IsValid = false;
//                      CheckAllMandatory = "false";
//                      break;
//                  }

//                  else if (objSMV.value == "") {

//                      alert('Enter SMV in Numeric');
//                      objSMV.focus();
//                      args.IsValid = false;
//                      CheckAllMandatory = "false";
//                      break;
//                  }
//                  else if (objEFF.value == "") {

//                      alert('Enter Effeciency Percentage');
//                      objEFF.focus();
//                      args.IsValid = false;
//                      CheckAllMandatory = "false";
//                      break;
//                  }
//                  else if (objProdEndDT.value == "") {

//                      alert('Enter Production End Date');
//                      objProdEndDT.focus();
//                      args.IsValid = false;
//                      CheckAllMandatory = "false";
//                      break;
//                  }
//                  else {
//                      //                           var PickDate=objPickDate.value;
//                      //                           var DeliveryDate=objDeliveryDate.value;
//                      //            
//                      //                           if(Date.parse(PickDate)>Date.parse(DeliveryDate)){                         
//                      //                              
//                      //                              alert('Delivery date must be greater than pick date');
//                      //                              args.IsValid=false;                              
//                      //                              CheckAllMandatory="false";
//                      //                              break;
//                      //                          }
//                      //                          else 
//                      //                          {
//                      CheckAllMandatory = "true";
//                  } 
//              }
          }
          if (count == 0) {
              alert("Select Rows To Update");
              CheckAllMandatory = "false";
              args.IsValid = false;
          }
      }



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
      
      
  </script>
</head>
<body>
    <form id="form1" runat="server">
    <table>
     <tr><td>
         <telerik:RadScriptManager ID="RadScriptManager1" runat="server">
         </telerik:RadScriptManager>
     </td></tr>
<tr>
<td width ="85%"><h2>PCD / SMV / EFFECIENCY / PROD END DT.&nbsp; APPROVAL FORM</h2></td><td  align ="right" width ="15%">
        &nbsp;</td>
</tr>
 <tr><td colspan ="2" align ="center">
       <table width ="100%">
       <tr><td colspan ="6"><asp:Label ID="lblError" runat ="server" ForeColor="Red"></asp:Label></td></tr>
       <tr><td class ="grey-text">FOB Rate</td><td class ="grey-text">Approx</td><td class ="grey-text">Revised PCD</td><td class ="grey-text">SMV</td><td class ="grey-text">EFF.%</td><td class ="grey-text">Prod End Date</td></tr>       
       <tr><td> <telerik:RadTextBox ID="TB_EDP_WISE_RATE" runat="server" Skin="Office2007" Text='<%# Eval("EDP_WISE_RATE") %>' onkeypress="return numeric(event,number1);"   Width="35px" Height="13px" Font-Size="10px"></telerik:RadTextBox>
       <asp:RequiredFieldValidator ID="rf1" runat ="server" ValidationGroup="ValidSave" ControlToValidate="TB_EDP_WISE_RATE" ErrorMessage ="Fill FOB Rate"></asp:RequiredFieldValidator>
       
       </td>
       <td>  <asp:DropDownList ID="ddlApprox" runat ="server" CssClass ="input-box">
              <asp:ListItem Text ="Approx" Value ="1"></asp:ListItem>
              <asp:ListItem Text ="Confirm" Value ="0"></asp:ListItem>
              </asp:DropDownList> </td>
       <td> <telerik:RadDatePicker ID="DP_RevisedPCD" runat ="server" Skin="Office2007" Width="70px" Height="13px" Font-Size="11px" DatePopupButton-Visible="false">
           <DateInput ReadOnly ="true" DateFormat="dd-MM-yyyy"  ClientEvents-OnFocus="Popup" ID ="DI_RevisedPCD" runat="server" DisplayDateFormat="dd-MM-yyyy"  />
           </telerik:RadDatePicker></td>
           <td><telerik:RadTextBox ID="TB_SMV" runat="server" Skin="Office2007" Text='<%# Eval("SMV") %>' onkeypress="return numeric(event,number1);"   Width="35px" Height="13px" Font-Size="10px">
               </telerik:RadTextBox></td>
               <td>   <telerik:RadTextBox ID="TB_Eff" runat="server" Skin="Office2007"  Width="35px" Height="10px" onkeypress="return numeric(event,number1);">
               </telerik:RadTextBox></td>
               <td> <telerik:RadDatePicker ID="DP_ProdEndDt" runat ="server" Skin="Office2007" Width="70px" Height="10px" Font-Size="11px" DatePopupButton-Visible="false">
           <DateInput ReadOnly ="true" DateFormat="dd-MMMM-yyyy"  ClientEvents-OnFocus="Popup" ID ="DI_ProdEndDt" runat="server" DisplayDateFormat="dd-MM-yyyy"  />
           </telerik:RadDatePicker></td>
       </tr>
       </table>
     </td></tr>
<tr><td colspan ="2" align ="center">
<telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="GV_Combined" 
        runat="server" GridLines="None" Width="1060px"
    Skin="Office2007" AutoGenerateColumns="False" AllowSorting="True" PageSize="15"  
        AllowAutomaticUpdates="True" PagerStyle-Position="Top" 
        AllowPaging="True" onneeddatasource="GV_Combined_NeedDataSource" 
        AllowFilteringByColumn="True" AllowCustomPaging="true" 
        onitemdatabound="GV_Combined_ItemDataBound" >
        <PagerStyle Mode="NextPrevAndNumeric" />
<HeaderContextMenu EnableTheming="True">
<CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
</HeaderContextMenu>

<MasterTableView AutoGenerateColumns="False" CommandItemDisplay ="TopAndBottom">
<CommandItemTemplate><div>
   <asp:Button ID="BTN_UpdateGrid" runat="server"  Text="UPDATE" Width="78px" padding="6px 10px" Font-Size="10px" 
        OnClick="BTN_UpdateGrid_Click" ValidationGroup="ValidSave" />
</div></CommandItemTemplate>
<RowIndicatorColumn>
<HeaderStyle Width="20px"></HeaderStyle>
</RowIndicatorColumn>

<ExpandCollapseColumn>
<HeaderStyle Width="20px"></HeaderStyle>
</ExpandCollapseColumn>
  <Columns>
  <telerik:GridTemplateColumn  UniqueName="Select"
       EditFormColumnIndex="1" AllowFiltering="false">
          <HeaderTemplate>  <asp:CheckBox ID="CHK_HeadSelect" runat="server" onclick="checkValues();" /></HeaderTemplate>
           <ItemTemplate>
               <asp:CheckBox ID="CHK_Select" runat="server" />
           <telerik:GridCheckBoxColumnEditor ID="chk_Column" runat ="server"></telerik:GridCheckBoxColumnEditor>
           </ItemTemplate>
          </telerik:GridTemplateColumn>
  <telerik:GridBoundColumn UniqueName="buyer" HeaderText="Buyer" DataField="buyer" FilterControlWidth="45px"  > 
  <ItemStyle Width="8%" />
       </telerik:GridBoundColumn> 
       <telerik:GridBoundColumn UniqueName="EDP_NUMBER" HeaderText="EDP_NUMBER" DataField="EDP_NUMBER" AllowFiltering="false" Visible ="false" > 
       </telerik:GridBoundColumn>
        <telerik:GridBoundColumn UniqueName="KEY_NUMBER" HeaderText="KEY_NUMBER" DataField="KEY_NUMBER" AllowFiltering="false" Visible ="false" > 
       </telerik:GridBoundColumn>
       <telerik:GridBoundColumn UniqueName="styleNo" HeaderText="style No" DataField="styleNo" FilterControlWidth="45px"  > 
       <ItemStyle Width="6%" />
       </telerik:GridBoundColumn> 
       
       <telerik:GridBoundColumn UniqueName="Description" HeaderText="Desc." DataField="Description" AllowFiltering="false" > 
        <ItemStyle Width="8%" />
       </telerik:GridBoundColumn> 
      
       
       <telerik:GridBoundColumn UniqueName="Quantity" HeaderText="Qty" DataField="Quantity" AllowFiltering="false"> 
        <ItemStyle Width="8%" />
       </telerik:GridBoundColumn> 
       
       <telerik:GridBoundColumn UniqueName="Unit" HeaderText="Unit" DataField="Unit" AllowFiltering="false" > 
        <ItemStyle Width="8%" />
       </telerik:GridBoundColumn> 
       
       <telerik:GridBoundColumn UniqueName="ExFactoryDate" HeaderText="ExFactory" DataField="ExFactoryDate" AllowFiltering="false" dataformatstring="{0:dd-MMM-yyyy}" htmlencode="false" > 
        <ItemStyle Width="8%" />
       </telerik:GridBoundColumn> 
       
       <telerik:GridBoundColumn UniqueName="DeliveryDate" HeaderText="Delivery" dataformatstring="{0:dd-MMM-yyyy}" htmlencode="false" DataField="DeliveryDate" AllowFiltering="false" > 
        <ItemStyle Width="8%" />
       </telerik:GridBoundColumn> 
       
       <telerik:GridBoundColumn UniqueName="First_Mode" HeaderText="Mode" DataField="First_Mode" AllowFiltering="false" > 
        <ItemStyle Width="5%" />
       </telerik:GridBoundColumn> 
       
        <telerik:GridBoundColumn UniqueName="Order_Rec_Date" HeaderText="Order Rec.Dt" dataformatstring="{0:dd-MMM-yyyy}" htmlencode="false" DataField="Order_Rec_Date" AllowFiltering="false" > 
         <ItemStyle Width="8%" />
       </telerik:GridBoundColumn> 
       
        <telerik:GridBoundColumn UniqueName="PCD" HeaderText="PCD" dataformatstring="{0:dd-MMM-yyyy}" htmlencode="false" DataField="PCD" AllowFiltering="false" > 
         <ItemStyle Width="8%" />
       </telerik:GridBoundColumn> 
       
        <telerik:GridBoundColumn UniqueName="Fab_Type" HeaderText="Fabric Type" DataField="Fab_Type" AllowFiltering="false" > 
         <ItemStyle Width="8%" />
       </telerik:GridBoundColumn> 
             
         <telerik:GridTemplateColumn HeaderText="FOB Rate" AllowFiltering="false" SortExpression="EDP_WISE_RATE" >
           <ItemTemplate>
               <telerik:RadTextBox ID="TB_EDP_WISE_RATE" runat="server" Skin="Office2007" Text='<%# Eval("EDP_WISE_RATE") %>' onkeypress="return numeric(event,number1);"   Width="35px" Height="13px" Font-Size="10px">
               </telerik:RadTextBox>              
           </ItemTemplate>
       </telerik:GridTemplateColumn>
       <telerik:GridTemplateColumn HeaderText="Approx" AllowFiltering="false" SortExpression="Approx" >
           <ItemTemplate>
           <asp:Label ID="lblApprox" runat ="server" Visible ="false" Text='<%# Eval("Approx") %>'></asp:Label>
              <asp:DropDownList ID="ddlApprox" runat ="server" CssClass ="input-box">
              <asp:ListItem Text ="Approx" Value ="1"></asp:ListItem>
              <asp:ListItem Text ="Confirm" Value ="0"></asp:ListItem>
              </asp:DropDownList>              
           </ItemTemplate>
       </telerik:GridTemplateColumn>
       
         <telerik:GridTemplateColumn HeaderText="Revised PCD" AllowFiltering="false">
          <ItemStyle Width="8%" />
           <ItemTemplate>
           <telerik:RadDatePicker ID="DP_RevisedPCD" runat ="server" Skin="Office2007" Width="70px" Height="13px" Font-Size="11px" DatePopupButton-Visible="false">
           <DateInput ReadOnly ="true" DateFormat="dd-MM-yyyy"  ClientEvents-OnFocus="Popup" ID ="DI_RevisedPCD" runat="server" DisplayDateFormat="dd-MM-yyyy"  />
           </telerik:RadDatePicker>
           </ItemTemplate>
       </telerik:GridTemplateColumn>
        <telerik:GridTemplateColumn HeaderText="SMV" AllowFiltering="false" SortExpression="SMV">
           <ItemTemplate>
               <telerik:RadTextBox ID="TB_SMV" runat="server" Skin="Office2007" Text='<%# Eval("SMV") %>' onkeypress="return numeric(event,number1);"   Width="35px" Height="13px" Font-Size="10px">
               </telerik:RadTextBox>
           </ItemTemplate>
       </telerik:GridTemplateColumn>
       <telerik:GridTemplateColumn HeaderText="Eff. %" AllowFiltering="false" >
           <ItemTemplate>
               <telerik:RadTextBox ID="TB_Eff" runat="server" Skin="Office2007"  Width="35px" Height="10px" onkeypress="return numeric(event,number1);">
               </telerik:RadTextBox>
           </ItemTemplate>
       </telerik:GridTemplateColumn>
        <telerik:GridTemplateColumn HeaderText="Prod.End Dt." AllowFiltering="false">
           <ItemTemplate>
           <telerik:RadDatePicker ID="DP_ProdEndDt" runat ="server" Skin="Office2007" Width="70px" Height="10px" Font-Size="11px" DatePopupButton-Visible="false">
           <DateInput ReadOnly ="true" DateFormat="dd-MMMM-yyyy"  ClientEvents-OnFocus="Popup" ID ="DI_ProdEndDt" runat="server" DisplayDateFormat="dd-MM-yyyy"  />
           </telerik:RadDatePicker>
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
<tr><td>

<asp:CustomValidator runat="server" id="custValid"  ClientValidationFunction="CheckValidData" 
ValidationGroup="ValidSave" Display="None"></asp:CustomValidator>    

 </td></tr>
 
</table>
    </form>
</body>
</html>
