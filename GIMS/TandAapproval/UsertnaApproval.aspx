<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="TandAapproval_UsertnaApproval" Codebehind="UsertnaApproval.aspx.cs" %>

<%@ Register assembly="Telerik.Web.UI" namespace="Telerik.Web.UI" tagprefix="telerik" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
  
    <style type="text/css">
        .style1
        {
            height: 62px;
        }
    </style>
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
                if (objChk.checked) {
                    ++count;

                }
            }

            if (count == 0) {
                alert("Select Rows To Approve/Disapprove");
                CheckAllMandatory = "false";
                args.IsValid = false;
            }
        }
 
  </script>
     <telerik:RadCodeBlock ID="RadCodeBlock1" runat="server">
    <script language="javascript" type="text/javascript">
        function refreshGrid(arg) {
            if (!arg) {
                $find("<%= RadAjaxManager1.ClientID %>").ajaxRequest("Rebind");
            }
        } 
    </script>
   </telerik:RadCodeBlock>
                    
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <table>
<tr><td>
<h2>User Time & Action Approval</h2>

</td>

</tr>
<tr><td >
  <telerik:RadAjaxManager ID="RadAjaxManager1" runat="server" onajaxrequest="RadAjaxManager1_AjaxRequest">
   </telerik:RadAjaxManager>
<telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="GV_TandA" runat="server" GridLines="None" Width="990px"
    Skin="Office2007" AutoGenerateColumns="False" AllowSorting="True" PageSize="15"   
        AllowAutomaticUpdates="True" PagerStyle-Position="Top"
        AllowPaging="True" onneeddatasource="GV_TandA_NeedDataSource" 
        AllowFilteringByColumn="True" >
        <PagerStyle Mode="NextPrevAndNumeric" />
<HeaderContextMenu EnableTheming="True">
<CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
</HeaderContextMenu>

<MasterTableView AutoGenerateColumns="False"  CommandItemDisplay="TopAndBottom">
 <CommandItemTemplate>
            <div style="padding: 5px 5px;">
              <asp:Button ID="BTN_Approve" runat="server"  Text="Approve" Width="78px" padding="6px 10px" Font-Size="10px" 
        OnClick="BTN_Approve_Click" ValidationGroup="ValidSave" />
        
          <asp:Button ID="BTN_DisApprove" runat="server"  Text="Disapprove" Width="78px" padding="6px 10px" Font-Size="10px" 
        OnClick="BTN_DisApprove_Click" ValidationGroup="ValidSave" />
            </div></CommandItemTemplate>
<RowIndicatorColumn>
<HeaderStyle Width="20px"></HeaderStyle>
</RowIndicatorColumn>

<ExpandCollapseColumn>
<HeaderStyle Width="20px"></HeaderStyle>
</ExpandCollapseColumn>
  <Columns>
   <telerik:GridTemplateColumn UniqueName="Select"   EditFormColumnIndex="1" AllowFiltering="false" >
       <HeaderTemplate>  <asp:CheckBox ID="CHK_HeadSelect" runat="server" onclick="checkValues();" /></HeaderTemplate>
        <ItemStyle Width="4%" />
           <ItemTemplate>
          
               <asp:CheckBox ID="CHK_Select" runat="server" />
             
           </ItemTemplate>
         
       </telerik:GridTemplateColumn>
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
                        
                        
                        
                        
       
       <telerik:GridBoundColumn UniqueName="PONo" HeaderText="PO No" DataField="PONo" FilterControlWidth="45px"  > 
       <ItemStyle Width="20%" />
       </telerik:GridBoundColumn> 
       
       <telerik:GridBoundColumn UniqueName="Name" HeaderText="Buyer" DataField="Name"  FilterControlWidth="45px"> 
       <ItemStyle Width="18%" />
       </telerik:GridBoundColumn> 
       
       <telerik:GridBoundColumn UniqueName="STYLENO" HeaderText="Style No" DataField="STYLENO" FilterControlWidth="45px"> 
       <ItemStyle Width="17%" />
       </telerik:GridBoundColumn> 
       
       <telerik:GridBoundColumn UniqueName="quantity" HeaderText="Qty" DataField="quantity" AllowFiltering="false" > 
       <ItemStyle Width="5%" HorizontalAlign="Right" />
       </telerik:GridBoundColumn> 
       
       <telerik:GridBoundColumn UniqueName="act_name" HeaderText="Activity" DataField="act_name" AllowFiltering="false" >
       <ItemStyle Width="13%" /> 
       </telerik:GridBoundColumn> 
       
       <telerik:GridBoundColumn UniqueName="TargetDate" HeaderText="Target Dt" DataField="TargetDate" dataformatstring="{0:MMMM d, yyyy}" htmlencode="false" AllowFiltering="false" > 
       <ItemStyle Width="15%" />
       </telerik:GridBoundColumn> 
       
        <telerik:GridBoundColumn UniqueName="Status" HeaderText="Status" DataField="Status" AllowFiltering="false" > 
        <ItemStyle Width="15%" />
        </telerik:GridBoundColumn> 
        <telerik:GridBoundColumn UniqueName="OrderDate" HeaderText="OrderDate" DataField="OrderDate" AllowFiltering="false" Visible ="false" dataformatstring="{0:MMMM d, yyyy}" htmlencode="false" > 
        </telerik:GridBoundColumn> 
    
                     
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
<tr><td class="style1">
 
   <telerik:RadWindowManager ID="RadWindowManager1" runat="server" Modal="True" >
    <Windows>
     <telerik:RadWindow ID="windowTnA" runat="server" VisibleOnPageLoad="false" Width="1020px" Height ="400px"  VisibleStatusbar="false" Skin="Office2007"
        NavigateUrl="DisapproveRevisedDate.aspx">
    </telerik:RadWindow>
    </Windows>
    </telerik:RadWindowManager>
</td></tr>
</table>   
   
</asp:Content>

