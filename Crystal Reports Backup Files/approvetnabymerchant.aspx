<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="TandAapproval_approvetnabymerchant" Codebehind="approvetnabymerchant.aspx.cs" %>
<%@ Register assembly="Telerik.Web.UI" namespace="Telerik.Web.UI" tagprefix="telerik" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<script language ="javascript" type ="text/javascript">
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
              
 

    function CheckValidData(sender, args) {
        var count = 0;

        for (var i = 0; i < arrChk.length; i++) {

            var objChk = document.getElementById(arrChk[i]);
            var objOrderDt = document.getElementById(arrOrderDt[i]);
            var objTargetDt = document.getElementById(arrTargetDt[i]);

            if (objChk.checked) {
                ++count;
                if (objTargetDt.value == "") {

                    alert('Enter Target Date');
                    objTargetDt.focus();
                    args.IsValid = false;
                    CheckAllMandatory = "false";
                    break;
                }
                else {

                    var OrderDt = objOrderDt.value;
                    var TargetDt = objTargetDt.value;

                    if ((Date.parse(OrderDt)) >= (Date.parse(TargetDt))) {
                        alert('Target date must be greater than Order date!!');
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

        if (count == 0) {
            alert("Select Rows To Approve");
            CheckAllMandatory = "false";
            args.IsValid = false;
        }
    }
         
                          
     
  </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <table>
<tr><td>
<h2>Approve Time & Action By Merchant</h2>

</td>

</tr>
<tr><td >
<telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="GV_TandA" runat="server" GridLines="None" Width="990px"
    Skin="Office2007" AutoGenerateColumns="False" AllowSorting="True" PageSize="15"  
        AllowAutomaticUpdates="True" PagerStyle-Position="Top"
        AllowPaging="True" onneeddatasource="GV_TandA_NeedDataSource" 
        ShowFooter="True" AllowFilteringByColumn="True" style="margin-bottom: 0px">
        <PagerStyle Mode="NextPrevAndNumeric" />
<HeaderContextMenu EnableTheming="True">
<CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
</HeaderContextMenu>

<MasterTableView AutoGenerateColumns="False" CommandItemDisplay="TopAndBottom">
<CommandItemTemplate>
<div style="padding: 5px 5px;">
<asp:Button ID="BTN_Approve" runat="server"  Text="Approve" Width="78px" padding="6px 10px" Font-Size="10px"  ValidationGroup="ValidSave"
        OnClick="BTN_Approve_Click" />
</div>
</CommandItemTemplate>
<RowIndicatorColumn>
<HeaderStyle Width="20px"></HeaderStyle>
</RowIndicatorColumn>

<ExpandCollapseColumn>
<HeaderStyle Width="20px"></HeaderStyle>
</ExpandCollapseColumn>

  <Columns>
   <telerik:GridTemplateColumn UniqueName="Select"
       EditFormColumnIndex="1" AllowFiltering="false">
       <HeaderTemplate>  <asp:CheckBox ID="CHK_HeadSelect" runat="server" onclick="checkValues();" /></HeaderTemplate>
           <ItemTemplate>
               <asp:CheckBox ID="CHK_Select" runat="server" />
           <telerik:GridCheckBoxColumnEditor ID="chk_Column" runat ="server"></telerik:GridCheckBoxColumnEditor>
                  
           </ItemTemplate>
         
       </telerik:GridTemplateColumn>
        <telerik:GridTemplateColumn HeaderText="ID" SortExpression="ID" UniqueName="ID" Visible="false"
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
 
       <telerik:GridBoundColumn UniqueName="PONo" HeaderText="PO No" DataField="PONo"  FilterControlWidth="45px"  >
       <ItemStyle Width ="7%" Wrap="false"  /> 
       </telerik:GridBoundColumn> 
       
       <telerik:GridBoundColumn UniqueName="Name" HeaderText="Buyer" DataField="Name" FilterControlWidth="45px" > 
       <ItemStyle Width ="15%" Wrap="false" /> 
       </telerik:GridBoundColumn> 
       
       <telerik:GridBoundColumn UniqueName="STYLENO" HeaderText="Style No" DataField="STYLENO" AllowFiltering="false"> 
       <ItemStyle Width ="10%" /> 
       </telerik:GridBoundColumn> 
       
       <telerik:GridBoundColumn UniqueName="quantity" HeaderText="Qty" DataField="quantity" AllowFiltering="false"  > 
       <ItemStyle Width ="4%" HorizontalAlign="Right" /> 
       </telerik:GridBoundColumn> 
       
       <telerik:GridBoundColumn UniqueName="act_name" HeaderText="Activity" DataField="act_name" AllowFiltering="false" > 
       <ItemStyle Width ="17%" Wrap="false"  /> 
       </telerik:GridBoundColumn> 
        <telerik:GridBoundColumn UniqueName="RecommendedDate" HeaderText="Recomd. Dt." DataField="RecommendedDate" dataformatstring="{0:MMM d, yyyy}" htmlencode="false" AllowFiltering="false" > 
        <ItemStyle Width ="10%" />
        <HeaderStyle Wrap="false" /> 
       </telerik:GridBoundColumn> 
         <telerik:GridTemplateColumn HeaderText="Target Dt" SortExpression="TargetDate" UniqueName="TargetDate"
       EditFormColumnIndex="1" AllowFiltering="false">
        <ItemStyle Width ="10%" /> 
           <ItemTemplate>
           <telerik:RadDatePicker ID="DP_TargetDate" runat ="server" Skin="Office2007" Width="95px" Height="13px" Font-Size="10px" 
           SelectedDate='<%# DateTime.Parse(Eval("TargetDate").ToString()) != System.DateTime.MinValue ? Eval("TargetDate") : System.DBNull.Value %>'>
          
           <DateInput ReadOnly ="true"  DateFormat="dd-MM-yyyy" ID ="DI_TargetDt" runat="server" DisplayDateFormat="dd-MM-yyyy" 
           DbSelectedDate='<%# DateTime.Parse(Eval("TargetDate").ToString()) != System.DateTime.MinValue ? Eval("TargetDate") : System.DBNull.Value %>' />
        
         </telerik:RadDatePicker>
                <asp:HiddenField ID="HD_OrderDate" runat="server"  Value ='<%# Eval("OrderDate") %>' />
           </ItemTemplate>
           </telerik:GridTemplateColumn>
       
       
        <telerik:GridBoundColumn UniqueName="Status" HeaderText="Status" DataField="Status" AllowFiltering="false" > 
         <ItemStyle Width ="10%" /> 
       </telerik:GridBoundColumn> 
       
        <telerik:GridTemplateColumn HeaderText="Remarks" SortExpression="Remarks" UniqueName="Remarks" AllowFiltering="false">
         <ItemStyle Width ="10%" /> 
                        <ItemTemplate>
                            <asp:Label runat="server" ID="lbl_Remarks" Text='<%# Eval("Remarks") %>'></asp:Label>
                        </ItemTemplate>
         </telerik:GridTemplateColumn>
              
       
    
       <telerik:GridTemplateColumn  AllowFiltering="false" >
        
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
</asp:Content>

