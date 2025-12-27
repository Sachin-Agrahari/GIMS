<%@ Control Language="C#" AutoEventWireup="true"
    Inherits="TandAapproval_ProductionBudControl" Codebehind="ProductionBudControl.ascx.cs" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>
<link href="css/NewStyle.css" rel="stylesheet" type="text/css" />
<%--<asp:UpdatePanel ID="UpdatePanel1" runat="server" Visible="True">
    <ContentTemplate>--%>
    
        <table id="Table2" cellspacing="2" cellpadding="1" width="100%" border="1" rules="none"
            style="border-collapse: collapse">
            <tr class="EditFormHeader">
                <td colspan="2">
                    <b>Production Budgeting Cost Details</b>
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td>
                    <table id="Table3" cellspacing="1" cellpadding="1" border="0" 
                        style="width: 125%">
                        <tr>
                            <td>
                                Production&nbsp; :
                            </td>
                            <td>
                                <asp:DropDownList ID="DDL_Fabric" runat="server" Width="180px">
                                </asp:DropDownList>
                            </td>
                            <td>
                                &nbsp;</td>
                        </tr>
                        <tr>
                            <td>
                                Rate :
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txt_Rate" runat="server" Width="180px" 
                                  />
                            </td>
                            <td>
                                &nbsp;</td>
                        </tr>
                        <tr>
                            <td>
                                Cost (In %)
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txt_CostIn" runat="server" Width="180px" />
                            </td>
                            <td>
                                &nbsp;</td>
                        </tr>
                    </table>
                </td>
                <td>
                    &nbsp;</td>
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