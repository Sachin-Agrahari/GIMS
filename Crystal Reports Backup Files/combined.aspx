<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="PPC_combined" Codebehind="combined.aspx.cs" %>

<%@ Register assembly="Telerik.Web.UI" namespace="Telerik.Web.UI" tagprefix="telerik" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

    <script language ="javascript" type ="text/javascript">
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

//              var objChk = document.getElementById(arrChk[i]);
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

      function refreshGrid(arg) {
          if (!arg) {
              $find("<%= RadAjaxManager1.ClientID %>").ajaxRequest("Rebind");
          }
      }
      function refreshGridFab(arg) {
          if (!arg) {
              $find("<%= RadAjaxManager1.ClientID %>").ajaxRequest("RebindFab");
          }
      }    
            
                          
     
  </script>
  
  
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <table>
<tr>
<td width ="85%" ><h2>&nbsp;Revised PCD / SMV / Effeciency / Prod. End Dt. Updation</h2></td><td  align ="right" width ="15%">
        <asp:ImageButton ID="BTN_Excel" runat="server" ImageUrl="~/PPC/images/downloadxls.png" Width ="126" 
            onclick="BTN_Excel_Click" /></td>
</tr>
<tr><td colspan ="2" align ="center" >
<telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="GV_Combined" 
        runat="server" GridLines="None" Width="1200px"
    Skin="Office2007" AutoGenerateColumns="False" AllowSorting="True" PageSize="15"  
        AllowAutomaticUpdates="True" PagerStyle-Position="Top" 
        AllowPaging="True" onneeddatasource="GV_Combined_NeedDataSource" 
        AllowFilteringByColumn="True" AllowCustomPaging="true" 
        onitemdatabound="GV_Combined_ItemDataBound" 
        onitemcommand="GV_Combined_ItemCommand" >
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
  <telerik:GridTemplateColumn HeaderText="Select" SortExpression="Select" UniqueName="Select"
       EditFormColumnIndex="1" AllowFiltering="false">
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
       <telerik:GridTemplateColumn HeaderText="Grp"  AllowFiltering="false">
         <ItemStyle Width ="2%" />
          <ItemTemplate>
                <asp:ImageButton ID="IMG_Group" runat="server" ImageUrl="~/Purchase/images/join1.gif" CommandName ="IMG_Group_Click" />
          </ItemTemplate>
         </telerik:GridTemplateColumn>
       
         <telerik:GridTemplateColumn HeaderText="FOB Rate" AllowFiltering="false" SortExpression="EDP_WISE_RATE" >
           <ItemTemplate>
               <telerik:RadTextBox ID="TB_EDP_WISE_RATE" runat="server" Enabled ="false" Skin="Office2007" Text='<%# Eval("EDP_WISE_RATE") %>' onkeypress="return numeric(event,number1);"   Width="35px" Height="13px" Font-Size="10px">
               </telerik:RadTextBox>              
           </ItemTemplate>
       </telerik:GridTemplateColumn>
        
        <telerik:GridBoundColumn UniqueName="currency" htmlencode="false" DataField="currency" AllowFiltering="false" > 
         <ItemStyle Width="8%" />
       </telerik:GridBoundColumn> 
       
       <telerik:GridTemplateColumn HeaderText="Approx" AllowFiltering="false" SortExpression="Approx" >
           <ItemTemplate>
           <asp:Label ID="lblApprox" runat ="server"  Visible ="false" Text='<%# Eval("Approx") %>'></asp:Label>
              <asp:DropDownList ID="ddlApprox" runat ="server" CssClass ="input-box" Enabled="false"  >
                    <asp:ListItem Text ="Confirm" Value ="0"></asp:ListItem>
              <asp:ListItem Text ="Approx" Value ="1" ></asp:ListItem>
            
              </asp:DropDownList>              
           </ItemTemplate>
       </telerik:GridTemplateColumn>
       
         <telerik:GridTemplateColumn HeaderText="Revised PCD" AllowFiltering="false">
          <ItemStyle Width="8%" />
           <ItemTemplate>           
              <telerik:RadDatePicker ID="DP_RevisedPCD"  runat ="server" Skin="Office2007" Width="70px" Height="13px" Font-Size="10px" DatePopupButton-Visible="false" DbSelectedDate='<%# DateTime.Parse(Eval("ML_PCD").ToString()) != System.DateTime.MinValue ? Eval("ML_PCD") : System.DBNull.Value %>' MinDate ="1/1/1900 12:00:00 AM" >
           <DateInput ReadOnly ="true" DateFormat="dd-MM-yyyy" ClientEvents-OnFocus="Popup" ID ="DI_RevisedPCD" runat="server" DisplayDateFormat="dd-MM-yyyy" DbSelectedDate='<%# DateTime.Parse(Eval("ML_PCD").ToString()) != System.DateTime.MinValue ? Eval("ML_PCD") : System.DBNull.Value %>'  />         </telerik:RadDatePicker>           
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
            <telerik:RadDatePicker ID="DP_ProdEndDt"  runat ="server" Skin="Office2007" Width="70px" Height="13px" Font-Size="10px" DatePopupButton-Visible="false" DbSelectedDate='<%# DateTime.Parse(Eval("ProdEndDt").ToString()) != System.DateTime.MinValue ? Eval("ProdEndDt") : System.DBNull.Value %>'>
           <DateInput ReadOnly ="true" DateFormat="dd-MM-yyyy" ClientEvents-OnFocus="Popup" ID ="DI_ProdEndDt" runat="server" DisplayDateFormat="dd-MM-yyyy" DbSelectedDate='<%# DateTime.Parse(Eval("ProdEndDt").ToString()) != System.DateTime.MinValue ? Eval("ProdEndDt") : System.DBNull.Value %>'  />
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
ValidationGroup="ValidSave" Display="None" ></asp:CustomValidator>    

 </td></tr>
 <tr><td><telerik:RadWindowManager ID="RadWindowManager1" runat="server" Modal="True" >
    <Windows>
     <telerik:RadWindow ID="windowTnA" runat="server" VisibleOnPageLoad="false" Width="1100px" Height ="450px" 
      VisibleStatusbar="false" Skin="Office2007"
        NavigateUrl="grp-combined.aspx">
    </telerik:RadWindow>
    </Windows>
    </telerik:RadWindowManager><telerik:RadAjaxManager ID="RadAjaxManager1" runat="server" onajaxrequest="RadAjaxManager1_AjaxRequest">
   </telerik:RadAjaxManager></td></tr>
</table>
</asp:Content>

