<%@ Control Language="C#" AutoEventWireup="true"
    Inherits="TandAapproval_FabricControl" Codebehind="AccessoryBudControl.ascx.cs" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>
<link href="css/NewStyle.css" rel="stylesheet" type="text/css" />
<%--<asp:UpdatePanel ID="UpdatePanel1" runat="server" Visible="True">
    <ContentTemplate>--%>
        <table id="Table2" cellspacing="2" cellpadding="1" width="100%" border="1" rules="none"
            style="border-collapse: collapse">
            <tr class="EditFormHeader">
                <td colspan="2">
                    <b>Accessory Budgeting Cost Details</b>
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td>
                    <table id="Table3" cellspacing="1" cellpadding="1" border="0" style="width: 130%">
                        <tr>
                            <td>
                                Accessory&nbsp; :
                            </td>
                            <td>
                                <asp:DropDownList ID="DDL_Fabric" runat="server" Width="180px" OnSelectedIndexChanged="DDL_Fabric_SelectedIndexChanged">
                                </asp:DropDownList>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                Purchase Type :
                            </td>
                            <td>
                                <asp:DropDownList ID="DDL_PurchaseType" runat="server" Width="180px">
                                    <asp:ListItem Value="1">Import</asp:ListItem>
                                    <asp:ListItem Value="2">Local</asp:ListItem>                                    
                                </asp:DropDownList>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                Authorised Person:
                            </td>
                            <td>
                                <asp:DropDownList ID="DDLAuthorisedPerson" runat="server" Width="180px">
                                </asp:DropDownList>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                Budgeted Qty Per Garment :
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txt_BudgetedQtyperGarment" runat="server" 
                                    Width="180px" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                UOM :
                            </td>
                            <td>
                                <asp:DropDownList ID="DDL_UOM" runat="server" Width="180px">
                                </asp:DropDownList>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                Rate :
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txt_Rate" runat="server" Width="180px" 
                                    ontextchanged="txt_Rate_TextChanged" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                Free of Cost :
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txt_FreeCost" runat="server" Width="180px" 
                                    Enabled="False" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                Budgeted Rate Allowed Per Grmt
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txt_BudgetedRatePerGrmt" runat="server" Width="180px" />
                            </td>
                        </tr>
                    </table>
                </td>
                <td>
                    <table id="Table4" cellspacing="1" cellpadding="1" width="100%" border="0">
                        <tr>
                            <td>
                                Cost (In %)
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txt_CostIn" runat="server" Width="180px" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                Lead Time
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txt_LeadTime" runat="server" Width="180px" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                PCD
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txt_PCD" runat="server" Width="180px" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                RIH Days Type
                            </td>
                            <td>
                                <asp:DropDownList ID="DDL_RIHType" runat="server" Width="180px">
                                </asp:DropDownList>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                RIH Days
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txt_RIHDays" runat="server" Width="180px" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                Required In-House Date
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txt_RequiredInHouse" runat="server" Width="180px" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                Must Order Date
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txt_MustOrderDate" runat="server" Width="180px" />
                            </td>
                        </tr>
                        <tr>
                            <td >
                                &nbsp;
                            </td>
                            <td>
                                &nbsp;
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <asp:HiddenField ID="Fabric_Id" runat="server" />
                </td>
            </tr>
            <tr>
                <td align="right" colspan="2">
                    <asp:Button ID="btnUpdate" Text="Update" runat="server" CommandName="Update" 
                        CommandArgument='<%# DataBinder.Eval( Container, "DataItem.ID") %>' />
                    <%--Visible='<%# DataItem is Telerik.Web.UI.GridInsertionObject %>' >--%>
                    <asp:Button ID="btnInsert" Text="Insert" runat="server" CommandName="PerformInsert"
                        Visible="False" />
                    <%--Visible='<%# DataItem is Telerik.Web.UI.GridInsertionObject %>'--%>
                    &nbsp;
                    <asp:Button ID="btnCancel" Text="Cancel" runat="server" CausesValidation="False"
                        CommandName="Cancel"></asp:Button>
                </td>
            </tr>
        </table>
 <%--   </ContentTemplate>
</asp:UpdatePanel>--%>