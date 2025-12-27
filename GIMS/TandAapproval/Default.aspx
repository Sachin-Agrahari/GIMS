<%@ Page Language="C#" AutoEventWireup="true" Inherits="TandAapproval_Default" Codebehind="Default.aspx.cs" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register src="FabricProcessControl.ascx" tagname="FabricProcessControl" tagprefix="uc1" %>
<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Untitled Page</title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    
        <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
        </asp:ToolkitScriptManager>    
               <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server" PopupControlID="PnlProcessType" TargetControlID="Button1">
      </asp:ModalPopupExtender>
          
        <asp:Panel ID="Panel1" runat="server" >

                    <telerik:RadGrid ID="GV_BOMFab" runat="server" AllowPaging="True" 
                        AllowSorting="True" AutoGenerateColumns="False" 
                       onitemcommand="GV_BOMFab_ItemCommand"                        
                        ShowStatusBar="true" Skin="Office2007" Width="865px" >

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
                                <telerik:GridEditCommandColumn UniqueName="EditCommandColumn">
                                </telerik:GridEditCommandColumn>
                                <telerik:GridBoundColumn AllowFiltering="false" DataField="FABRICNAME" 
                                    FilterControlWidth="45px" HeaderText="FABRIC" UniqueName="FABRIC">
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn AllowFiltering="false" DataField="PrintNAME" 
                                    FilterControlWidth="45px" HeaderText="Print" UniqueName="Print">
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn AllowFiltering="false" DataField="namedos" 
                                    FilterControlWidth="45px" HeaderText="Colour" UniqueName="namedos">
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn AllowFiltering="false" DataField="QUALITYNAME" 
                                    FilterControlWidth="45px" HeaderText="QUALITY" UniqueName="QUALITY">
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn AllowFiltering="false" DataField="width" 
                                    FilterControlWidth="45px" HeaderText="width" UniqueName="width">
                                </telerik:GridBoundColumn>
                                <telerik:GridTemplateColumn HeaderText="Process Type">
                                    <ItemTemplate>                                     
                                            <asp:LinkButton ID="HProcessType" runat="server"
                                            CommandArgument='<%# Eval("ID")  %>' CommandName="ProcessType" CssClass=""
                                            Text='<%# Eval("fabric_type")  %>' />                                            
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridBoundColumn AllowFiltering="false" DataField="fabric_type" 
                                    FilterControlWidth="45px" HeaderText="Fabric Type" UniqueName="fabric_type">
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn AllowFiltering="false" DataField="cutting_avg" 
                                    FilterControlWidth="45px" HeaderText="Cutting Avg." UniqueName="cutting_avg">
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn AllowFiltering="false" DataField="cutting_wastage" 
                                    FilterControlWidth="45px" HeaderText="Cutting Wst." 
                                    UniqueName="cutting_wastage">
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn AllowFiltering="false" DataField="fabric_processed" 
                                    FilterControlWidth="45px" HeaderText="To be process" 
                                    UniqueName="fabric_processed">
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn AllowFiltering="false" DataField="required_for" 
                                    FilterControlWidth="45px" HeaderText="Required at" UniqueName="required_for">
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn AllowFiltering="false" DataField="DaysType" 
                                    FilterControlWidth="45px" HeaderText="Days Type" UniqueName="DaysType">
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn AllowFiltering="false" DataField="FabricDays" 
                                    FilterControlWidth="45px" HeaderText="RIH Days" UniqueName="FabricDays">
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn AllowFiltering="false" DataField="purchase_typeStr1" 
                                    FilterControlWidth="45px" HeaderText="Purchase Type" 
                                    UniqueName="purchase_typeStr1">
                                </telerik:GridBoundColumn>
                                <telerik:GridTemplateColumn HeaderText="SizeBreakUp">
                                    <ItemTemplate>                                     
                                            <asp:LinkButton ID="HSizeBreakUp" runat="server"
                                            CommandArgument='<%# Eval("ID")  %>' CommandName="SizeBreakUp" CssClass=""
                                            Text='<%# Eval("Size_Break")  %>' />                                            
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>     
                                <telerik:GridTemplateColumn>
                                    <ItemTemplate>
                                        <asp:HiddenField ID="Remark" runat="server" Value="Remark" />
                                        <asp:HiddenField ID="ConsUnit" runat="server" Value="ConsUnit" />
                                        <asp:HiddenField ID="PurchaseUnit" runat="server" Value="PurchaseUnit" />
                                        <asp:HiddenField ID="Greywidth" runat="server" Value="Greywidth" />
                                        <asp:HiddenField ID="ColorReq" runat="server" Value="ColorReq" />
                                        <asp:HiddenField ID="ProcessType" runat="server" Value="ProcessType" />
                                        <asp:HiddenField ID="BreakUp" runat="server" Value="BreakUp" />
                                        <asp:HiddenField ID="RevisedAverage" runat="server" Value="RevisedAverage" />
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>
                            </Columns>
                            <EditFormSettings EditFormType="WebUserControl" 
                                UserControlName="FabricControl.ascx">
                                <EditColumn UniqueName="EditCommandColumn1">
                                </EditColumn>
                                <PopUpSettings Modal="True" />
                            </EditFormSettings>                           
               
                            <CommandItemTemplate>
                                <div style="padding: 5px 5px;">
                                    Fabric Consumption
                                </div>
                            </CommandItemTemplate>
                        </MasterTableView>
                        <ClientSettings>
                            <ClientEvents OnPopUpShowing="onPopUpShowing" OnRowDblClick="RowDblClick" />
                        </ClientSettings>
                        <FilterMenu EnableTheming="True">
                            <CollapseAnimation Duration="200" Type="OutQuint" />
                        </FilterMenu>
                    </telerik:RadGrid>          
        </asp:Panel>
        
  
      <asp:Button ID="Button1" runat="server" Text="Button" />
      <asp:Panel ID="PnlProcessType" runat="server" Width="360px">
      <div id ="divProcessType" runat="server" ></div>                
                 <uc1:FabricProcessControl ID="FabricProcessControl2" runat="server" />
      </asp:Panel>
    </div>
    </form>
</body>
</html>
