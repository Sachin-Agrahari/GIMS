<%@ Page Language="C#" AutoEventWireup="true" Inherits="ExportOrder_Report_FabricGRNDetail_DefaultPopup" Codebehind="DefaultPopup.aspx.cs" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <telerik:RadCodeBlock runat="server" ID="CodeBlock1">
        <script language="javascript" type="text/javascript">

            function Chk_Selected(rowindex) {
                var masterTable = $find("<%= gv_ReqDetail.ClientID %>").get_masterTableView();
                masterTable.get_dataItems()[rowindex].findElement('CHK_Select').checked = true;

            }
        </script>

    </telerik:RadCodeBlock>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></asp:ToolkitScriptManager>
        <center>
                  
        
        <table width="1000px">
             <tr>
                <td style="font-size:19px;font-weight:bold">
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
                    <telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="gv_ReqDetail"
                        runat="server" GridLines="None" Width="1000px"
                        Skin="Office2007" AutoGenerateColumns="False" AllowSorting="True" PageSize="15"
                        AllowAutomaticUpdates="True" PagerStyle-Position="Top"
                        AllowPaging="True"
                        AllowFilteringByColumn="false" AllowCustomPaging="false"
                        OnNeedDataSource="gv_ReqDetail_NeedDataSource" OnItemDataBound="gv_ReqDetail_ItemDataBound" OnItemCreated="gv_ReqDetail_ItemCreated">
                        <PagerStyle Mode="NextPrevAndNumeric" />
                        <HeaderContextMenu EnableTheming="True">
                            <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                        </HeaderContextMenu>
                        <MasterTableView AutoGenerateColumns="False" CommandItemDisplay="Top">
                            <CommandItemTemplate>
                                <table style="width:100%">
                                    <tr>
                                        <td style="padding-right:10px;width:100%">
                                    <asp:Button ID="btn_Update" runat="server" Text="Update" Width="93px" padding="6px 10px" Font-Size="10px"
                                        ValidationGroup="ValidSave1" OnClick="btn_Update_Click" />
                                            </td>
                                    </tr>
                                </table>
                            </CommandItemTemplate>
                            <RowIndicatorColumn>
                                <HeaderStyle Width="20px"></HeaderStyle>
                            </RowIndicatorColumn>
                            <ExpandCollapseColumn>
                                <HeaderStyle Width="20px"></HeaderStyle>
                            </ExpandCollapseColumn>
                            <Columns>
                                <telerik:GridTemplateColumn SortExpression="Select" UniqueName="Select" Visible="true"
                                    EditFormColumnIndex="1" AllowFiltering="false">
                                    <HeaderTemplate>
                                        <asp:CheckBox ID="CHK_HeadSelect" runat="server" onclick="Checked(this,1);" />
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                         <asp:Label ID="lbl_ID" runat="server" Text='<%#Eval("style_fab_id") %>' Visible="false"></asp:Label>
                                        <asp:CheckBox ID="CHK_Select" runat="server" />
                                        <telerik:GridCheckBoxColumnEditor ID="chk_Column" runat="server"></telerik:GridCheckBoxColumnEditor>
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>

                                <telerik:GridBoundColumn UniqueName="buyer" HeaderText="Buyer" DataField="buyer" FilterControlWidth="65px" AutoPostBackOnFilter="true" CurrentFilterFunction="StartsWith">
                                </telerik:GridBoundColumn>
                                 <telerik:GridTemplateColumn HeaderText="Req No." UniqueName="Req_no" DataField="Req_no"
                                            EditFormColumnIndex="1" ItemStyle-HorizontalAlign="Left">
                                            <HeaderStyle Wrap="true" />
                                            <ItemTemplate>
                                                 <asp:Label ID="lbl_ReqNo" runat="server" Text='<%#Eval("Req_no") %>' Visible="true"></asp:Label>
                                              
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn> 
                                 
                                 <telerik:GridBoundColumn UniqueName="Req_date" HeaderText="Req Date" DataField="Req_date"  AllowFiltering="false">
                                </telerik:GridBoundColumn>                                  
                                

                                  <telerik:GridTemplateColumn HeaderText="Fabric" UniqueName="Fabric" DataField="Fabric"
                                            EditFormColumnIndex="1" ItemStyle-HorizontalAlign="Left">
                                            <HeaderStyle Wrap="true" />
                                            <ItemTemplate>
                                                 <asp:Label ID="Label1" runat="server" Text='<%#Eval("Fabric") %>' Visible="false"></asp:Label>
                                                <asp:Label ID="lbl_Fabric" runat="server" Text='<%#Eval("Fabric") %>' Visible="false"></asp:Label>
                                                <asp:DropDownList ID="dd_Fabric" runat="server"   Width="120px"></asp:DropDownList>
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn> 
                                 <telerik:GridTemplateColumn HeaderText="Print" UniqueName="Print" DataField="Print"
                                            EditFormColumnIndex="1" ItemStyle-HorizontalAlign="Left">
                                            <HeaderStyle Wrap="true" />
                                            <ItemTemplate>
                                                 <asp:Label ID="lbl_Print" runat="server" Text='<%#Eval("Print") %>' Visible="false"></asp:Label>
                                                 <asp:Label ID="lbl_PrintReq" runat="server" Text='<%#Eval("PrintReq") %>' Visible="false"></asp:Label>
                                                <asp:DropDownList ID="dd_Print" runat="server"   Width="100px"></asp:DropDownList>
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>
                                   <telerik:GridTemplateColumn HeaderText="Color" UniqueName="Color" DataField="Color"
                                            EditFormColumnIndex="1" ItemStyle-HorizontalAlign="Left">
                                            <HeaderStyle Wrap="true" />
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_Color" runat="server" Text='<%#Eval("Color") %>' Visible="false"></asp:Label>
                                                 <asp:Label ID="lbl_ColorReq" runat="server" Text='<%#Eval("ColorReq") %>' Visible="false"></asp:Label>
                                                <asp:DropDownList ID="dd_Color" runat="server"   Width="100px" ></asp:DropDownList>
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>
                                 <telerik:GridTemplateColumn HeaderText="Quality" UniqueName="Quality" DataField="Quality"
                                            EditFormColumnIndex="1" ItemStyle-HorizontalAlign="Left">
                                            <HeaderStyle Wrap="true" />
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_Quality" runat="server" Text='<%#Eval("Quality") %>' Visible="false"></asp:Label>
                                                <asp:DropDownList ID="dd_Quality" runat="server"   Width="100px"></asp:DropDownList>
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>
                                 
                            
                                <telerik:GridBoundColumn UniqueName="Process" HeaderText="Process" DataField="Process" AllowFiltering="true" FilterControlWidth="45px" AutoPostBackOnFilter="true" CurrentFilterFunction="StartsWith">
                                </telerik:GridBoundColumn>
                              <telerik:GridTemplateColumn HeaderText="Consumption" UniqueName="Consumption" DataField="Consumption"
                                            EditFormColumnIndex="1" ItemStyle-HorizontalAlign="Right">
                                            <HeaderStyle Wrap="true" />
                                            <ItemTemplate>
                                                <asp:TextBox ID="txt_Consumption" runat="server"   Width="50px" MaxLength="9" Text='<%#Eval("Consumption") %>'></asp:TextBox>
                                                  <asp:FilteredTextBoxExtender ID="fte_Consumption" FilterMode="ValidChars" ValidChars="1234567890." runat="server" TargetControlID="txt_Consumption"></asp:FilteredTextBoxExtender>
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>
                                <telerik:GridBoundColumn UniqueName="ReqQty" HeaderText="Req. Qty" DataField="ReqQty" AllowFiltering="false">
                                    <ItemStyle HorizontalAlign="Right" />
                                </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn UniqueName="UOM" HeaderText="UOM" DataField="UOM" FilterControlWidth="45px" AutoPostBackOnFilter="true" CurrentFilterFunction="StartsWith">
                                </telerik:GridBoundColumn>
                                   <telerik:GridBoundColumn UniqueName="RIH" HeaderText="RIH Date" DataField="RIH" AllowFiltering="false">
                                    <ItemStyle HorizontalAlign="Left" />
                                </telerik:GridBoundColumn>

                                 
                                
                            </Columns>
                        </MasterTableView>
                    </telerik:RadGrid>

                     

                </td>
            </tr>
        </table> 
    </center>

    </form>
</body>
</html>
