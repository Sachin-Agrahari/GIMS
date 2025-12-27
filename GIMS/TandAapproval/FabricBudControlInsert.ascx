<%@ Control Language="C#" AutoEventWireup="true"
    Inherits="TandAapproval_FabricBudControlInsert_UC" EnableTheming="true" Codebehind="FabricBudControlInsert.ascx.cs" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>
<link href="css/NewStyle.css" rel="stylesheet" type="text/css" />
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%--<asp:UpdatePanel ID="UpdatePanel1" runat="server" Visible="True">
    <ContentTemplate>--%>
<style type="text/css">
    .style10
    {
        border: 1px solid gray;
        text-align: left;
    }
    .th
    {
        padding-right: 5px;
    }
    .info
    {
        font-weight: 700;
        padding-right: 5px;
    }
    #Table2
    {
        width: 98%;
    }
     .styleTd
    {
    	border-bottom: 1px solid gray;
        border-left: 1px solid gray;
        border-right: 1px solid gray;
        text-align: left;
    }
   .styleTdExceptBottom
    {
        border-left: 1px solid gray;
        border-right: 1px solid gray;
        text-align: left;
    }
    .style37
    {
        border: 1px solid gray;
        text-align: left;
        width: 403px;
    }
    .style38
    {
        width: 142px;
    }
    .style39
    {
        border-bottom: 1px solid gray;
        border-left: 1px solid gray;
        border-right: 1px solid gray;
        text-align: left;
        width: 172px;
    }
    .style40
    {
        border-left: 1px solid gray;
        border-right: 1px solid gray;
        text-align: left;
        width: 172px;
    }
       .modalBackground
        {
            background-color:Gray;
            filter:alpha(opacity=50);
            opacity:0.7;
        }
    </style>


<asp:ModalPopupExtender ID="ModalPopupExtender2" BackgroundCssClass="modalBackground"
    runat="server" 
    TargetControlID="LnkBreakup" PopupControlID="DivBreakup"   
    BehaviorID="EditModalPopup" >
</asp:ModalPopupExtender>

<asp:ModalPopupExtender ID="ModalBreakup" BackgroundCssClass="modalBackground"
    runat="server" 
    TargetControlID="LnkPReq" PopupControlID="DivEditWindow"   
    BehaviorID="EditModalPopup1">
</asp:ModalPopupExtender>

<asp:ModalPopupExtender ID="ModalSizeable" BackgroundCssClass="modalBackground"
    runat="server" 
    TargetControlID="LnkSizeable" PopupControlID="DivSize"
    BehaviorID="EditModalPopup2">
</asp:ModalPopupExtender>

<div id="DivBreakup" runat="server" style="display: none;">
   fsdfjsdfkld  fdpfjsdp    
</div>

<div id="DivEditWindow" runat="server" style="display: none;">
   fsdfjsdfkld  fdpfjsdp    
</div>

<div id="DivSize" runat="server" style="display: none;">
   fsdfjsdfkld  fdpfjsdp    
</div>


<table id="Table2">
    <tr >
        <td>

            <b>Fabric Budgeting Cost Details</b>
        </td>
    </tr>
    <tr>
        <td>
            <asp:HiddenField ID="Fabric_Id" runat="server" />
            <table style="width: 97%; font-family: Vrinda; font-size: small; padding-right: 50px;
                padding-left: 2px; text-align: right; border: 1px solid black; border-collapse: collapse; 
                color: #666666; height: 242px;" align="center" >
                <tr class="th">
                    <td class="style37">
                        <div style="padding-left: 5px;  width: 150px; float: left;">
                            Fabric/UOM</div>
                        <div style="padding-left: 5px; float: left; ">
                            :
                            <asp:DropDownList ID="DDL_Fabric" runat="server" Width="146px" OnSelectedIndexChanged="DDL_Fabric_SelectedIndexChanged"
                               >
                            </asp:DropDownList>
                        <asp:DropDownList ID="DDL_CUOM" runat="server" Width="70px" >
                        </asp:DropDownList>
                        </div>
                    </td>
                    <td class="style10" rowspan="4">
                       
            <table style="width: 97%; font-family: Vrinda; font-size: small; padding-right: 50px;
                padding-left: 2px;   border-collapse: collapse; 
                color: #666666; ">
                <tr>
                    <td  rowspan="4" class="style38">
                       
                       <div style="padding-left: 5px;  width: 150px; float: left;">
                            Budgeting per piece</div>
                       
                    </td>
                    <td class="style39">
                         <div style="padding-left: 5px;  width: 60px; float: left;">
                             Qty</div>
                       
                        <div style="padding-left: 5px; float: left; ">
                            :
                        <telerik:RadTextBox ID="txt_BudgetedQtyperGarment" runat="server" Width="70px" 
                                />
                        </div> 
                        </td>
                    <td  rowspan="4" align="center">
                         Free of Cost<br />
                        <asp:DropDownList ID="DDL_FreeOfCost" runat="server" Width="70px">
                            <asp:ListItem>No</asp:ListItem>
                            <asp:ListItem>Yes</asp:ListItem>
                        </asp:DropDownList>
                        </td>
                </tr>
                <tr>
                    <td class="style39">
                         <div style="padding-left: 5px;  width: 60px; float: left;">
                             Rate</div>
                        <div style="padding-left: 5px; float: left; ">
                            :
                        <telerik:RadTextBox ID="txt_Rate" runat="server" Width="70px" />
                        </div>
                        </td>
                </tr>
                <tr>
                    <td class="style39">
                        <div style="padding-left: 5px;  width: 60px; float: left;">
                            Value</div>
                        <div style="padding-left: 5px; float: left; ">
                            :
                        <telerik:RadTextBox ID="txt_value" runat="server" Width="70px" /></div>
                        </td>
                </tr>
                <tr>
                    <td class="style40">
                       <div style="padding-left: 5px;  width: 60px; float: left;">
                            %</div>
                        <div style="padding-left: 5px; float: left; ">
                            :
                        <telerik:RadTextBox ID="txt_CostIn" runat="server" Width="70px" /></div>
                        </td>
                </tr>
            </table>
                    </td>
                    <td class="style10" rowspan="10" valign="top">
                              
                              <telerik:RadGrid ID="GV_Process" runat="server" AllowPaging="True" AutoGenerateColumns="False"
                ShowStatusBar="True" Skin="Office2007" Width="360px" AllowAutomaticInserts="True"
                AllowAutomaticUpdates="True" GridLines="None" OnItemDataBound="GV_Process_ItemDataBound">
                <PagerStyle Mode="NextPrevAndNumeric" />
                <HeaderContextMenu EnableTheming="True">
                    <CollapseAnimation Duration="200" Type="OutQuint" />
                </HeaderContextMenu>
                <MasterTableView AutoGenerateColumns="False" CommandItemDisplay="Top">
                    <EditFormSettings>
                        <EditColumn UniqueName="EditCommandColumn1">
                        </EditColumn>
                        <PopUpSettings Modal="true" />
                    </EditFormSettings>
                    <RowIndicatorColumn>
                        <HeaderStyle Width="20px" />
                    </RowIndicatorColumn>
                    <ExpandCollapseColumn>
                        <HeaderStyle Width="20px" />
                    </ExpandCollapseColumn>
                    <Columns>
                        <telerik:GridTemplateColumn HeaderText="Process Type">
                            <ItemTemplate>
                                <asp:DropDownList ID="ddlProcessType" runat="server" Width="100%">
                                </asp:DropDownList>
                                <asp:HiddenField ID="HidID" runat="server" Value='<%# Eval("ID ") %>' />
                                <asp:HiddenField ID="HidProcessType" runat="server" Value='<%# Eval("PRocess_type ") %>' />
                            </ItemTemplate>
                            <ItemStyle Width="150px" />
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Wastage">
                            <ItemTemplate>
                                <asp:TextBox ID="Wastage" runat="server" Width="85%" Text='<%# Eval("Wastage") %>'></asp:TextBox>
                            </ItemTemplate>
                            <ItemStyle Width="100px" />
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Rate">
                            <ItemTemplate>
                                <asp:TextBox ID="Rate" runat="server" Width="85%" Text='<%# Eval("Rate") %>'></asp:TextBox>
                            </ItemTemplate>
                            <ItemStyle Width="50px" />
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Colour Req.">
                            <ItemTemplate>
                                <asp:CheckBox ID="CHKColourReq" runat="server" />
                                <asp:HiddenField ID="HidColor" runat="server" Value='<%# Eval("Colour_Req") %>' />
                            </ItemTemplate>
                            <ItemStyle Width="30px" />
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Print Req.">
                            <ItemTemplate>
                                <asp:CheckBox ID="CHKPrintReq" runat="server" />
                                <asp:HiddenField ID="HidPrint" runat="server" Value='<%# Eval("Print_Req") %>' />
                            </ItemTemplate>
                            <ItemStyle Width="30px" />
                        </telerik:GridTemplateColumn>
                    </Columns>
                    <EditFormSettings EditFormType="WebUserControl" UserControlName="FabricControl.ascx">
                        <EditColumn UniqueName="EditCommandColumn1">
                        </EditColumn>
                        <PopUpSettings Modal="True" />
                    </EditFormSettings>
                    <CommandItemTemplate>
                        <table width="100%">
                            <tr>
                                <td>
                                </td>
                                <td style="font-family: 'Times New Roman', Times, serif; font-size: 13px; font-weight: bold;">
                                    Process Type
                                </td>
                                <td align="right">
                                </td>
                            </tr>                          
                        </table>
                    </CommandItemTemplate>
                </MasterTableView>
                <ClientSettings>
                    <ClientEvents OnPopUpShowing="onPopUpShowing" OnRowDblClick="RowDblClick" />
                </ClientSettings>
                <FilterMenu EnableTheming="True">
                    <CollapseAnimation Duration="200" Type="OutQuint" />
                </FilterMenu>
            </telerik:RadGrid>
                                    
                    </td>
                </tr>
                <tr class="th">
                    <td class="style37">
                        <div style="padding-left: 5px;  width: 150px; float: left;">
                            Print</div>
                              <div style="padding-left: 5px; float: left; ">
                            :
                            <asp:DropDownList ID="DDL_Print" runat="server" Width="146px" OnSelectedIndexChanged="DDL_Fabric_SelectedIndexChanged"
                               >
                            </asp:DropDownList>
                        </div>
                    </td>
                </tr>
                <tr class="th">
                    <td class="style37">
                        <div style="padding-left: 5px;  width: 150px; float: left;">
                            Color</div>
                              <div style="padding-left: 5px; float: left; ">
                            :
                            <asp:DropDownList ID="DDL_Color" runat="server" Width="146px" OnSelectedIndexChanged="DDL_Fabric_SelectedIndexChanged"
                               >
                            </asp:DropDownList>
                        </div>
                    </td>
                </tr>
                <tr class="th">
                    <td class="style37">
                        <div style="padding-left: 5px;  width: 150px; float: left;">
                            Quality/Width/GreyW.</div>
                              <div style="padding-left: 5px; float: left; ">
                            :
                            <asp:DropDownList ID="DDL_Quality" runat="server" Width="110px" OnSelectedIndexChanged="DDL_Fabric_SelectedIndexChanged"
                                >
                            </asp:DropDownList>
                        <asp:DropDownList ID="DDL_Width" runat="server" Width="50px">
                        </asp:DropDownList>
                        <asp:DropDownList ID="DDL_GreyWidth" runat="server" Width="50px">
                        </asp:DropDownList>
                            </div>
                    </td>
                </tr>
                <tr class="th">
                    <td class="style37">
                        <div style="padding-left: 5px;  width: 150px; float: left;">
                            Fabric Type</div>
                              <div style="padding-left: 5px; float: left; ">
                            :
                            <asp:DropDownList ID="DDL_FabricType" runat="server" Width="146px" OnSelectedIndexChanged="DDL_Fabric_SelectedIndexChanged"
                               >
                            </asp:DropDownList>
                        </div>
                    </td>
                    <td class="style10">
                        <div style="padding-left: 5px;  width: 150px; float: left;">
                            PCD</div>
                            
                             <div style="padding-left: 5px; float: left; ">
                            :
                            <telerik:RadTextBox ID="txt_PCD" runat="server" Width="135px"  /></div>
                            
                    </td>
                </tr>
                <tr class="th">
                    <td class="style37">
                        <div style="padding-left: 5px;  width: 150px; float: left;">
                            Purchase Type/UOM</div>
                        <div style="padding-left: 5px; float: left; ">
                            :
                            <asp:DropDownList ID="DDL_PurchaseType" runat="server" Width="145px">
                                <asp:ListItem Value="1">Import</asp:ListItem>
                                <asp:ListItem Value="2">Local</asp:ListItem>
                            </asp:DropDownList>
                        <asp:DropDownList ID="DDL_PUOM" runat="server" Width="70px">
                        </asp:DropDownList>
                        </div>
                    </td>
                    <td class="style10">
                        <div style="padding-left: 5px;  width: 150px; float: left;">
                            RIH Days</div>
                        <div style="padding-left: 5px; float: left; ">
                            :
                            <telerik:RadTextBox ID="txt_RIHDays" runat="server" Width="50px" />
                            <asp:DropDownList ID="DDL_RIHType" runat="server" Width="106px" >
                                <asp:ListItem Value="Before">Before PCD</asp:ListItem>
                                <asp:ListItem Value="After">After PCD</asp:ListItem>
                            </asp:DropDownList>
                            <telerik:RadTextBox ID="txt_RequiredInHouse" runat="server" Width="100px" />
                        </div>
                    </td>
                </tr>
                <tr class="th">
                    <td class="style37">
                        <div style="padding-left: 5px;  width: 150px; float: left;">
                            Required For</div>
                          <div style="padding-left: 5px; float: left; ">
                            :
                            <asp:DropDownList ID="DDL_ReqFor" runat="server" Width="146px" OnSelectedIndexChanged="DDL_Fabric_SelectedIndexChanged"
                               >
                            </asp:DropDownList>
                            </div>
                    </td>
                    <td class="style10">
                        <div style="padding-left: 5px;  width: 150px; float: left;">
                            Lead Time/MOD</div>
                            <div style="padding-left: 5px; float: left; ">
                            :
                            <telerik:RadTextBox ID="txt_LeadTime" runat="server" Width="50px" />
                            <telerik:RadTextBox ID="txt_MustOrderDate" runat="server" Width="100px" />
                        </div>
                        </td>
                        
                </tr>
                <tr class="th">
                    <td class="style10">
                        <div style="padding-left: 5px;  width: 150px; float: left;">
                            Sample/Rev/FinalAvg.</div>
                              <div style="padding-left: 5px; float: left; ">
                            :
                            <telerik:RadTextBox ID="txt_SampleAvg" runat="server" Width="45px"  />
                            <telerik:RadTextBox ID="txtRevAvg" runat="server" Width="45px"  />
                            <telerik:RadTextBox ID="txtFinalAvg" runat="server" Width="45px"  /></div>
                    </td>
                    <td class="style10">
                            <div style="padding-left: 5px;  width: 150px; float: left;">
                                Process</div>
                          <div style="padding-left: 5px; float: left; ">
                            :
                            <asp:DropDownList ID="ddl_Process" runat="server" Width="146px" OnSelectedIndexChanged="DDL_Fabric_SelectedIndexChanged"
                               >
                                <asp:ListItem>Grey</asp:ListItem>
                                <asp:ListItem>Process</asp:ListItem>
                                <asp:ListItem>Process With Fab</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                </tr>
                <tr class="th">
                    <td class="style37">
                        <div style="padding-left: 5px;  width: 150px; float: left;">
                            Authorised Person</div>
                            <div style="padding-left: 5px; float: left; ">
                            :
                            <asp:DropDownList ID="DDLAuthorisedPerson" runat="server" Width="145px"
                                onselectedindexchanged="DDLAuthorisedPerson_SelectedIndexChanged" >
                            </asp:DropDownList>
                        </div>
                    </td>
                    <td class="style10" style="text-align:center">
                        <asp:CheckBox ID="ChkPrintReq" runat="server" 
                            oncheckedchanged="ChkPrintReq_CheckedChanged" />
                        <asp:LinkButton
                            ID="LnkPReq" runat="server" onclick="LnkPReq_Click">PrintReq.</asp:LinkButton>
                        <asp:CheckBox ID="ChkColReq" runat="server" Text="ColorReq." />
                        <asp:CheckBox ID="ChkSizeable" runat="server" />
                        <asp:LinkButton
                            ID="LnkSizeable" runat="server" onclick="LnkPReq_Click" >Sizeable</asp:LinkButton>


<asp:ModalPopupExtender ID="LnkSizeable_ModalPopupExtender" BackgroundCssClass="modalBackground"
    runat="server" 
    TargetControlID="LnkSizeable" PopupControlID="DivBreakup"   
    BehaviorID="EditModalPopup" ></asp:ModalPopupExtender>

                        <asp:CheckBox ID="ChkBreakUp" runat="server" />
                        <asp:LinkButton
                            ID="LnkBreakup" runat="server" onclick="LnkPReq_Click" >Breakup</asp:LinkButton>
                    </td>
                </tr>
                <tr class="th">
                    <td class="style37">
                        
                    </td>
                    <td class="style10">
                            &nbsp;</td>
                </tr>
                </table>
            <br />
            
        </td>
    </tr>
    <tr>
        <td align="right">
   
          
            <asp:Button ID="btnUpdate" Text="Update" runat="server" CommandName="Update" 
                CommandArgument='<%# DataBinder.Eval( Container, "DataItem.ID") %>' 
                Visible="False" />
            <%--Visible='<%# DataItem is Telerik.Web.UI.GridInsertionObject %>' >--%>
            <asp:Button ID="btnInsert" Text="Insert" runat="server" CommandName="PerformInsert"
                Visible="False" />
            <%--Visible='<%# DataItem is Telerik.Web.UI.GridInsertionObject %>'--%>
            &nbsp;
            <asp:Button ID="btnCancel" Text="Cancel" runat="server" CausesValidation="False"
                CommandName="Cancel" Visible="False"></asp:Button>
        </td>
    </tr>
</table>

   
<%--  <telerik:RadWindowManager ID="RadWindowManager1" runat="server" Modal="True" >
    <Windows>
     <telerik:RadWindow ID="windowProcess"  ClientIDMode="Static" runat="server" Width="1020px" Height ="400px"  >  
        <ContentTemplate>
                    <div style="padding: 10px; text-align: center;">
                   
                    </div>
                    <p style="text-align: center;">
                         RadWindow is designed with keyboard support in mind - try tabbing
                         before and after removing the modal background. While the popup is modal
                         you cannot focus the textarea, once the modality is removed the textarea will
                         be the first thing to receive focus because it has tabIndex=1.
                    </p>
               </ContentTemplate>
               
    </telerik:RadWindow>
    </Windows>
    </telerik:RadWindowManager>--%>
    


<%--   </ContentTemplate>
</asp:UpdatePanel>--%>