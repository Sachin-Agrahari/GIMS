<%@ Control Language="C#" AutoEventWireup="true" Inherits="Purchase_Entry_RequsitionDetail_Fab_MaterialReceived_DefaultUC" Codebehind="DefaultUC.ascx.cs" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>


<center>
       
        
        <table width="1000px">
             <tr>
                <td  style="font-size:19px;font-weight:bold">
                   <asp:Label ID="lbl_Heading" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td >
                    <asp:Label ID="lbl_Style" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="gv_MatRec"
                        runat="server" GridLines="None" Width="1000px"
                        Skin="Office2007" AutoGenerateColumns="False" AllowSorting="True" PageSize="15"
                        AllowAutomaticUpdates="True" PagerStyle-Position="Top"
                        AllowPaging="True"
                        AllowFilteringByColumn="false" AllowCustomPaging="false" OnNeedDataSource="gv_MatRec_NeedDataSource"
                        >
                        <PagerStyle Mode="NextPrevAndNumeric" />
                        <HeaderContextMenu EnableTheming="True">
                            <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                        </HeaderContextMenu>
                        <MasterTableView AutoGenerateColumns="False" CommandItemDisplay="None">
                             
                            <RowIndicatorColumn>
                                <HeaderStyle Width="20px"></HeaderStyle>
                            </RowIndicatorColumn>
                            <ExpandCollapseColumn>
                                <HeaderStyle Width="20px"></HeaderStyle>
                            </ExpandCollapseColumn>
                            <Columns>
                                 <telerik:GridBoundColumn UniqueName="buyer" HeaderText="Buyer No." DataField="buyer" FilterControlWidth="65px" AutoPostBackOnFilter="true" CurrentFilterFunction="StartsWith">
                                </telerik:GridBoundColumn>  
                                <telerik:GridBoundColumn UniqueName="Grn_no" HeaderText="GRN No." DataField="Grn_no" FilterControlWidth="65px" AutoPostBackOnFilter="true" CurrentFilterFunction="StartsWith">
                                </telerik:GridBoundColumn>

                                   <telerik:GridBoundColumn UniqueName="Grn_dt" HeaderText="GRN Date" DataField="Grn_dt" FilterControlWidth="65px" AutoPostBackOnFilter="true" CurrentFilterFunction="StartsWith">
                                </telerik:GridBoundColumn>

                                   <telerik:GridBoundColumn UniqueName="Fabric" HeaderText="Fabric" DataField="Fabric" FilterControlWidth="65px" AutoPostBackOnFilter="true" CurrentFilterFunction="StartsWith">
                                </telerik:GridBoundColumn>

                                   <telerik:GridBoundColumn UniqueName="Print" HeaderText="Print" DataField="Print" FilterControlWidth="65px" AutoPostBackOnFilter="true" CurrentFilterFunction="StartsWith">
                                </telerik:GridBoundColumn>

                                   <telerik:GridBoundColumn UniqueName="Colour" HeaderText="Colour" DataField="Colour" FilterControlWidth="65px" AutoPostBackOnFilter="true" CurrentFilterFunction="StartsWith">
                                </telerik:GridBoundColumn>

                                   <telerik:GridBoundColumn UniqueName="quality" HeaderText="quality" DataField="quality" FilterControlWidth="65px" AutoPostBackOnFilter="true" CurrentFilterFunction="StartsWith">
                                </telerik:GridBoundColumn>

                                   <telerik:GridBoundColumn UniqueName="Recvd_qty" HeaderText="Received Qty" DataField="Recvd_qty" FilterControlWidth="65px" AutoPostBackOnFilter="true" CurrentFilterFunction="StartsWith">
                                </telerik:GridBoundColumn>

                                   <telerik:GridBoundColumn UniqueName="UOM" HeaderText="UOM" DataField="UOM" FilterControlWidth="65px" AutoPostBackOnFilter="true" CurrentFilterFunction="StartsWith">
                                </telerik:GridBoundColumn> 
                                
                            </Columns>
                        </MasterTableView>
                    </telerik:RadGrid>

                     

                </td>
            </tr>
        </table> 
    </center>
