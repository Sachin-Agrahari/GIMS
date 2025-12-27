<%@ Page Language="C#" AutoEventWireup="true" Inherits="TandAapproval_DisapproveRevisedDate" Codebehind="DisapproveRevisedDate.aspx.cs" %>

<%@ Register assembly="Telerik.Web.UI" namespace="Telerik.Web.UI" tagprefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
<title>Richa Group</title>
<link href="css/main.css" rel="stylesheet" type="text/css" />

<telerik:RadCodeBlock ID="RadCodeBlock1" runat="server">
          <script type="text/javascript">
              function CloseAndRebind(args) {
                  //alert(GetRadWindow());
                  GetRadWindow().BrowserWindow.refreshGrid(args);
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

              function CheckValidData(sender, args) {
                  var count = 0;

                  for (var i = 0; i < arrRemarks.length; i++) {

                      var objOrderDt = document.getElementById(arrOrderDt[i]);
                      var objRemarks = document.getElementById(arrRemarks[i]);
                      var objRevisedDt = document.getElementById(arrRevisedDt[i]);

                      if (objRemarks.value == "") {

                          alert('Enter Remark');
                          objRemarks.focus();
                          args.IsValid = false;
                          CheckAllMandatory = "false";
                          break;
                      }
                      else if (objRevisedDt.value == "") {

                          alert('Enter Recommended Date');
                          objRevisedDt.focus();
                          args.IsValid = false;
                          CheckAllMandatory = "false";
                          break;
                      }
                      else {

                          var OrderDt = objOrderDt.value;
                          var RecDt = objRevisedDt.value;
                         
                          if ((Date.parse(OrderDt)) >= (Date.parse(RecDt))) {
                              alert('Recommended date must be greater than Order date!!');
                              args.IsValid = false;
                              CheckAllMandatory = "false";
                              break;
                              }
                          else {
                              CheckAllMandatory = "true";                              
                          }
                      }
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
<tr><td>
<h2>User Disagree Revised Date</h2>

</td>

</tr>
<tr><td >
<telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="GV_TandA" runat="server" GridLines="None" Width="990px"
    Skin="Office2007" AutoGenerateColumns="False" AllowSorting="false" PageSize="15"   
        AllowAutomaticUpdates="True" PagerStyle-Position="Top"
        AllowPaging="True" >
        <PagerStyle Mode="NextPrevAndNumeric" />
<HeaderContextMenu EnableTheming="True">
<CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
</HeaderContextMenu>

<MasterTableView AutoGenerateColumns="False" CommandItemDisplay="TopAndBottom">
<CommandItemTemplate>
<div style="padding: 5px 5px;">
  <asp:Button ID="BTN_Submit" runat="server"  Text="Submit" Width="78px" padding="6px 10px" Font-Size="10px" ValidationGroup="ValidSave" 
                    OnClick="BTN_Submit_Click" />
</div>
</CommandItemTemplate>
<RowIndicatorColumn>
<HeaderStyle Width="20px"></HeaderStyle>
</RowIndicatorColumn>

<ExpandCollapseColumn>
<HeaderStyle Width="20px"></HeaderStyle>
</ExpandCollapseColumn>
  <Columns>
  <telerik:GridTemplateColumn UniqueName="ID" Visible="false"
                        EditFormColumnIndex="1">
                        <ItemTemplate>
                            <asp:Label runat="server" ID="lbl_ID" Text='<%# Eval("ID") %>'></asp:Label>
                        </ItemTemplate>
                        </telerik:GridTemplateColumn>
 
         <telerik:GridTemplateColumn HeaderText="EDP_NUMBER" SortExpression="EDP_NUMBER" UniqueName="EDP_NUMBER" Visible="false"
                        EditFormColumnIndex="1">
                        <ItemTemplate>
                            <asp:Label runat="server" ID="lbl_EDPNo" Text='<%# Eval("EDP_NUMBER") %>'></asp:Label>
                        </ItemTemplate>
                        </telerik:GridTemplateColumn>
             
       <telerik:GridBoundColumn UniqueName="PONo" HeaderText="PO No" DataField="PONo"   > 
       </telerik:GridBoundColumn> 
       
       <telerik:GridBoundColumn UniqueName="Name" HeaderText="Buyer" DataField="Name" > 
       </telerik:GridBoundColumn> 
       
       <telerik:GridBoundColumn UniqueName="STYLENO" HeaderText="Style No" DataField="STYLENO"> 
       </telerik:GridBoundColumn> 
       
       <telerik:GridBoundColumn UniqueName="quantity" HeaderText="Qty" DataField="quantity" > 
       <ItemStyle HorizontalAlign="Right" />
       </telerik:GridBoundColumn> 
       
       <telerik:GridBoundColumn UniqueName="act_name" HeaderText="Activity" DataField="act_name"  > 
       </telerik:GridBoundColumn> 
       
       <telerik:GridBoundColumn UniqueName="TargetDate" HeaderText="Target Dt" DataField="TargetDate" dataformatstring="{0:MMMM d, yyyy}" htmlencode="false" AllowFiltering="false" > 
       </telerik:GridBoundColumn> 
       
        <telerik:GridBoundColumn UniqueName="Status" HeaderText="Status" DataField="Status" AllowFiltering="false" > 
       </telerik:GridBoundColumn> 
          
       <telerik:GridTemplateColumn HeaderText="Remarks" SortExpression="Remarks" UniqueName="Remarks"
       EditFormColumnIndex="1" AllowFiltering="false" >
           <ItemTemplate>
               <telerik:RadTextBox ID="tbRemarks" Runat="server" Skin="Office2007" Width="95px" Height="13px" Font-Size="11px">
               </telerik:RadTextBox>
               <%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Enter Remarks!" 
                      ControlToValidate="tbRemarks"></asp:RequiredFieldValidator>--%>
               
                </ItemTemplate>
                 </telerik:GridTemplateColumn>
                  <telerik:GridTemplateColumn HeaderText="Recommended Dt." SortExpression="RecommendedDate" UniqueName="RecommendedDate"
                    EditFormColumnIndex="1" AllowFiltering="false" >
                  <ItemTemplate>
                  <telerik:RadDatePicker  ID="DP_RevisedDate" runat ="server" Skin="Office2007" Width="95px" Height="13px" Font-Size="10px">
                  <DateInput ReadOnly ="true" DateFormat="dd-MM-yyyy"  ID ="DI_TargetDt" runat="server" DisplayDateFormat="dd-MM-yyyy"  />
                    </telerik:RadDatePicker>
                      <asp:HiddenField ID="HD_OrderDate" runat="server"  Value ='<%# Eval("OrderDate") %>' />
                    
                     <%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Enter Revised date!" 
                      ControlToValidate="DP_RevisedDate"></asp:RequiredFieldValidator>--%>
                    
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
  <tr><td><asp:CustomValidator runat="server" id="custValid"  ClientValidationFunction="CheckValidData" 
ValidationGroup="ValidSave" Display="None" ></asp:CustomValidator></td></tr>

</table>
    </div>
    </form>
</body>
</html>
