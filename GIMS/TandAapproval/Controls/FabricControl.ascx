<%@ Control Language="C#" AutoEventWireup="true" Inherits="TandAapproval_Control_FabricControl" Codebehind="FabricControl.ascx.cs" %>

<style type="text/css">
    .style1
    {
        width: 161px;
    }
    .style2
    {
        width: 282px;
    }
</style>
<script language="javascript"  type="text/javascript">
// function findAddress() {
//    if (document.getElementById("DDL_SizeBreakUp") == null )
//    return false;
//    else{
//     var ddlAddress = document.getElementById("DDL_SizeBreakUp");
//     var value = ddlAddress.getAttribute('value');
//     var dllAddressIndex = ddlAddress.selectedIndex;
//     var dllAddressValue = dllAddressIndex.value;
//     var options = dllAddress.options[0];
//            var address = ddlAddress.options[ddlAddress.selectedIndex].value;  // get selected address from dropdownlist
//            showAddress(address); 
//            return false;   // avoid postback
//            }
//    }
</script>

<%--
<%@ Control Language="c#" Inherits="Telerik.GridExamplesCSharp.DataEditing.UserControlEditForm.EmployeeDetails.EmployeeDetails"
    CodeFile="EmployeeDetailsCS.ascx.cs" %>--%>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>
   <%-- <asp:UpdatePanel ID="UpdatePanel1" runat="server">
    <ContentTemplate>--%>
        <table id="Table2" cellspacing="2" cellpadding="1" width="100%" border="1" rules="none"
    style="border-collapse: collapse">
    <tr class="EditFormHeader">
        <td colspan="2">
            <b>Febric Details</b>
        </td>
    </tr>
    <tr>
        <td colspan="2">
            &nbsp;</td>
    </tr>
    <tr>
        <td>
            <table id="Table3" cellspacing="1" cellpadding="1" border="0" 
                style="width: 130%">
                <tr>
                    <td class="style1">
                    </td>
                    <td>
                    </td>
                </tr>
                <tr>
                    <td class="style1">
                        Febric :
                    </td>
                    <td>
                     <asp:DropDownList ID = "DDL_Fabric" runat="server" Width="180px"  OnSelectedIndexChanged="DDL_Fabric_SelectedIndexChanged">
                        </asp:DropDownList> 
                    </td>
                </tr>
                <tr>
                    <td class="style1">
                        Print :
                    </td>
                    <td>
                            <asp:DropDownList ID = "DDL_Print" runat="server"  Width="180px">
                                </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td class="style1">
                        Colour:
                    </td>
                    <td>
                        <asp:DropDownList ID = "DDL_namedos" runat="server" Width="180px">
                                </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td class="style1">
                        Quality:
                    </td>
                    <td>
                       <asp:DropDownList ID = "DDL_QUALITY" runat="server" Width="180px">
                                </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td class="style1">
                        Width:
                    </td>
                    <td>
                         <asp:DropDownList ID = "DDL_width" runat="server" Width="180px">
                                </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td class="style1">
                        Fabric Type</td>
                    <td>
                           <asp:DropDownList ID = "DDL_fabric_type" runat="server" Width="180px">
                                </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td class="style1">
                        Cutting Avg.</td>
                    <td>
                       <telerik:RadTextBox ID = "txtg_CuttingAvg" runat="server" Width="180px" />
                    </td>
                </tr>
                      <tr>
                    <td class="style1">
                        To be process</td>
                    <td>
                         <asp:DropDownList ID = "DDL_fabric_processed" runat="server" Width="180px">
                                </asp:DropDownList>
                     </td>
                </tr>
                      <tr>
                    <td class="style1">
                        Required at</td>
                    <td>
                           <asp:DropDownList ID = "DDL_required_for" runat="server" Width="180px">
                                </asp:DropDownList></td>
                </tr>
                      <tr>
                    <td class="style1">
                        Days Type</td>
                    <td>
                        <asp:DropDownList ID = "DDL_DaysType" runat="server" Width="180px">
                                </asp:DropDownList></td>
                </tr>
                      <tr>
                    <td class="style1">
                        RIH Days</td>
                    <td>
                         <telerik:RadTextBox ID = "txtg_FabricDays" runat="server" Width="180px" /></td>
                </tr>
                      <tr>
                    <td class="style1">
                        Size Breakup</td>
                    <td>
                          <asp:DropDownList ID = "DDL_SizeBreakUp" runat="server" Width="180px" 
                              AutoPostBack="True" 
                              onselectedindexchanged="DDL_SizeBreakUp_SelectedIndexChanged">
                                </asp:DropDownList>
                     </td>
                </tr>
            </table>
        </td>
        <td>
            <table id="Table4" cellspacing="1" cellpadding="1" width="100%" border="0">
                <tr>
                    <td class="style2">
                    </td>
                    <td>
                    </td>
                </tr>
                <tr>
                    <td class="style2">
                        Purchase Type</td>
                    <td>
                               <asp:DropDownList ID = "DDL_purchase_typeStr1" runat="server" Width="180px">
                                </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td class="style2">
                        Sample Average</td>
                    <td>
                      
                       <telerik:RadTextBox ID = "txtg_SAvg" runat="server" Width="180px" />
                      
                    </td>
                </tr>
                <tr>
                    <td class="style2">
                        Remark</td>
                    <td>
                       <telerik:RadTextBox ID = "txtg_Remark" runat="server" Width="180px" />
                    </td>
                </tr>
                <tr>
                    <td class="style2">
                        Cons Unit</td>
                    <td>
                        <asp:DropDownList ID = "DDL_ConsUnit" runat="server" Width="180px">
                                </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td class="style2">
                        Purchase Unit</td>
                    <td>
                         <asp:DropDownList ID = "DDL_PurchaseUnit" runat="server" Width="180px">
                                </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td class="style2">
                        Grey Width</td>
                    <td>
                         <asp:DropDownList ID = "DDL_Greywidth" runat="server" Width="180px">
                                </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td class="style2">
                        Process Type</td>
                    <td>
                        <asp:DropDownList ID = "DDL_ProcessType" runat="server" Width="180px">
                                </asp:DropDownList>
                    </td>
                </tr>
                      <tr>
                    <td class="style2">
                        Color Req.</td>
                    <td>
                        <asp:DropDownList ID = "DDL_ColorReq" runat="server" Width="180px">
                                </asp:DropDownList></td>
                </tr>
                      <tr>
                    <td class="style2">
                        Print Req.</td>
                    <td>
                        <asp:DropDownList ID = "DDL_PrintReq" runat="server" Width="180px">
                                </asp:DropDownList></td>
                </tr>
                      <tr>
                    <td class="style2">
                        Breakup</td>
                    <td>
                         <asp:DropDownList ID = "DDL_BreakUp" runat="server" Width="180px">
                                </asp:DropDownList></td>
                </tr>
                      <tr>
                    <td class="style2">
                        Revised Average;</td>
                    <td>
                               <telerik:RadTextBox ID = "txtg_RevisedAverage" runat="server" Width="180px" /></td>
                </tr>
                      <tr>
                    <td class="style2">
                        &nbsp;</td>
                    <td>
                        <asp:HiddenField ID="Style_Ref_Id" runat ="server" /></td>
                </tr>
            </table>
        </td>
    </tr>
    <tr>
        <td colspan="2">        
            <asp:GridView ID="GVSize" runat="server" CellPadding="4" 
                AutoGenerateColumns="False" 
                style="font-family: 'Times New Roman', Times, serif; font-size: x-small" 
                onprerender="GVSize_PreRender" ForeColor="Black" GridLines="Vertical" 
                onrowdatabound="GVSize_RowDataBound" Visible="false"
                BackColor="White" BorderColor="#DEDFDE" BorderStyle="None" 
                BorderWidth="1px"  >
                <RowStyle BackColor="#F7F7DE" />
                <Columns>
                
                    <asp:TemplateField  HeaderText="Size Type">
                            <ItemTemplate>                                
                                <asp:Label ID="lblSizeType" runat="server"  Text = '<%# Eval("Size_type") %>' />                     
                            </ItemTemplate>
                    </asp:TemplateField>
                    
                    <asp:TemplateField >
                            <ItemTemplate>
                                <asp:TextBox ID="txtS1" runat="server" Width="38px" Text='<%# Eval("avg1") %>' ></asp:TextBox>
                            </ItemTemplate>
                    </asp:TemplateField>
                    
                    <asp:TemplateField >
                            <ItemTemplate>
                                <asp:TextBox ID="txtS2" runat="server" Width="38px" Text='<%# Eval("avg2") %>'  ></asp:TextBox>
                            </ItemTemplate>
                    </asp:TemplateField>
                    
                    <asp:TemplateField >
                            <ItemTemplate>
                                <asp:TextBox ID="txtS3" runat="server" Width="38px" Text='<%# Eval("avg3") %>'  ></asp:TextBox>
                            </ItemTemplate>
                    </asp:TemplateField>
                    
                    <asp:TemplateField >
                            <ItemTemplate>
                                <asp:TextBox ID="txtS4" runat="server" Width="38px"  Text='<%# Eval("avg4") %>' ></asp:TextBox>
                            </ItemTemplate>
                    </asp:TemplateField>
                    
                    <asp:TemplateField >
                            <ItemTemplate>
                                <asp:TextBox ID="txtS5" runat="server" Width="38px" Text='<%# Eval("avg5") %>' ></asp:TextBox>
                            </ItemTemplate>
                    </asp:TemplateField>
                    
                    <asp:TemplateField >
                            <ItemTemplate>
                                <asp:TextBox ID="txtS6" runat="server" Width="38px" Text='<%# Eval("avg6") %>' ></asp:TextBox>
                            </ItemTemplate>
                    </asp:TemplateField>
                    
                    <asp:TemplateField >
                            <ItemTemplate>
                                <asp:TextBox ID="txtS7" runat="server" Width="38px" Text='<%# Eval("avg7") %>' ></asp:TextBox>
                            </ItemTemplate>
                    </asp:TemplateField>
                    
                    <asp:TemplateField >
                            <ItemTemplate>
                                <asp:TextBox ID="txtS8" runat="server" Width="38px" Text='<%# Eval("avg8") %>' ></asp:TextBox>
                            </ItemTemplate>
                    </asp:TemplateField>
                    
                    <asp:TemplateField >
                            <ItemTemplate>
                                <asp:TextBox ID="txtS9" runat="server" Width="38px" Text='<%# Eval("avg9") %>'  ></asp:TextBox>
                            </ItemTemplate>
                    </asp:TemplateField>
                    
                    <asp:TemplateField >
                            <ItemTemplate>
                                <asp:TextBox ID="txtS10" runat="server" Width="38px" Text='<%# Eval("avg10") %>'  > </asp:TextBox>
                            </ItemTemplate>
                    </asp:TemplateField>
                    
                    <asp:TemplateField >
                            <ItemTemplate>
                                <asp:TextBox ID="txtS11" runat="server" Width="38px" Text='<%# Eval("avg11") %>' ></asp:TextBox>
                            </ItemTemplate>
                    </asp:TemplateField>
                    
                    <asp:TemplateField >
                            <ItemTemplate>
                                <asp:TextBox ID="txtS12" runat="server" Width="38px" Text='<%# Eval("avg12") %>' ></asp:TextBox>
                            </ItemTemplate>
                    </asp:TemplateField>
                    
                    <asp:TemplateField >
                            <ItemTemplate>
                                <asp:TextBox ID="txtS13" runat="server" Width="38px"  Text='<%# Eval("avg13") %>' ></asp:TextBox>
                            </ItemTemplate>
                    </asp:TemplateField>
                    
                    <asp:TemplateField >
                            <ItemTemplate>
                                <asp:TextBox ID="txtS14" runat="server" Width="38px"  Text='<%# Eval("avg14") %>' ></asp:TextBox>
                            </ItemTemplate>
                    </asp:TemplateField>
                    
                    <asp:TemplateField >
                            <ItemTemplate>
                                <asp:TextBox ID="txtS15" runat="server" Width="38px"  Text='<%# Eval("avg15") %>' ></asp:TextBox>
                            </ItemTemplate>
                    </asp:TemplateField>

                </Columns>
                <FooterStyle BackColor="#CCCC99" />
                <PagerStyle BackColor="#F7F7DE" ForeColor="Black" HorizontalAlign="Right" />
                <SelectedRowStyle BackColor="#CE5D5A" Font-Bold="True" ForeColor="White" />
                <HeaderStyle BackColor="#6B696B" Font-Bold="True" ForeColor="White" />
                <AlternatingRowStyle BackColor="White" />
            </asp:GridView>
        </td>
    </tr>
    
    <tr>
        <td align="right" colspan="2">
            <asp:Button ID="btnUpdate" Text="Update" runat="server" CommandName="Update" OnClick="btnUpdate_Click" 
               
                 > </asp:Button>
             <%--Visible='<%# DataItem is Telerik.Web.UI.GridInsertionObject %>' >--%>
            <%--CommandArgument = '<%# DataBinder.Eval( Container, "DataItem.ID") %>' --%>
            <asp:Button ID="btnInsert" Text="Insert" runat="server" 
                CommandName="PerformInsert" Visible="False"  /> <%--Visible='<%# DataItem is Telerik.Web.UI.GridInsertionObject %>'--%>
                
            &nbsp;
            <asp:Button ID="btnCancel" Text="Cancel" runat="server" CausesValidation="False"
                CommandName="Cancel"></asp:Button>
        </td>
    </tr>
</table>
 <%--   </ContentTemplate>
    </asp:UpdatePanel>
   --%>