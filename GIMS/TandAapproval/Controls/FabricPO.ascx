<%@ Control Language="C#" AutoEventWireup="true" Inherits="TandAapproval_Controls_FabricPO" Codebehind="FabricPO.ascx.cs" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<style>
    .NCel {
        text-align: right;
    }
</style>
<%--<script src="http://ajax.aspnetcdn.com/ajax/jquery/jquery-1.5.1.js" type="text/javascript"></script>
<script src="../../ToolTip/Free%20-%20Updated/js/jtip.js"></script>
<script src="../../ToolTip/Free%20-%20Updated/js/jquery.js"></script>
<link href="../../ToolTip/Free%20-%20Updated/css/global.css" rel="stylesheet" />--%>

<script type="text/javascript">

    function Chk_Select(rowindex) {
        var masterTable = $find("<%= GV_Req.ClientID %>").get_masterTableView();
        masterTable.get_dataItems()[rowindex].findElement('CHK_Select').checked = true;
    }

    function ChkCPlShrinkage(rowindex) {
        var masterTable = $find("<%= GV_Req.ClientID %>").get_masterTableView();
        masterTable.get_dataItems()[rowindex].findElement('CHK_Select').checked = true;
    }


    function Chk_GreyWidth(rowindex) {
        var masterTable = $find("<%= GV_Req.ClientID %>").get_masterTableView();
        if (masterTable.get_dataItems()[rowindex].findElement('HGreyWidth').innerHtml > masterTable.get_dataItems()[rowindex].findElement('txtGreywidth').value && masterTable.get_dataItems()[rowindex].findElement('HGreyWidth').innerHtml <> 0);
        alert("Max Grey Witdh is "+ masterTable.get_dataItems()[rowindex].findElement('HGreyWidth').innerHtml +  " For This Style");
    }

    function KeyP(rowindex) {
        var masterTable = $find("<%= GV_Req.ClientID %>").get_masterTableView();       // masterTable.get_dataItems()[rowindex].findElement('txtacceptablewidth').animate({ width: 200 }, 500);

        masterTable.get_dataItems()[rowindex].findElement('txtacceptablewidth').width = 200;


    }

    function showConfirm(Grade) {
        if (confirm("You are about to overrite the existing pay grade, contine overriting?") == true) {
            __doPostBack('<%= this.BtnYes.ClientID %>', "true");
            return false;
        }
        return false;
    }


</script>
<style type="text/css">
    .modalBackground {
        background-color: Gray;
        filter: alpha(opacity=50);
        opacity: 0.7;
    }
</style>
<br />
<asp:Button ID="BtnSave" runat="server" Text="Save" OnClick="BtnSave_Click" />


<asp:HiddenField ID="hdnfilterType" runat="server" />

<telerik:RadGrid ID="GV_Req" runat="server" Skin="Office2007" Width="1250px" AllowFilteringByColumn="true"
    EnableLinqExpressions="false " EnableViewState="true" OnItemCreated="GV_Req_ItemCreated" OnNeedDataSource="GV_Req_NeedDataSource" AllowPaging="True" PageSize="20">
    <MasterTableView AutoGenerateColumns="false" CommandItemDisplay="Top">
        <CommandItemTemplate>
            <table>
                <tr>
                    <td style="text-align: right">
                        <%if (hdnfilterType.Value == "P")
                          {%>
                        <asp:Button ID="Button13" runat="server" Text="All" BorderStyle="Double" CssClass="GridRow_Office2007"
                            OnClick="All_Click" Width="100px" />
                        <asp:Button ID="Button3" runat="server" Text="Approved" CssClass="GridRow_Office2007"
                            BorderStyle="Double" OnClick="BtnComplete_Click" Width="100px" />
                        <asp:Button ID="Button4" runat="server" Text="UnApproved" CssClass="GridRow_Office2007"
                            BorderStyle="Double" OnClick="BtnDue_Click" Width="100px" />
                        <asp:Button ID="Button6" runat="server" Text="●Pending" CssClass="ActiveRow_Office2007"
                            BorderStyle="Double" OnClick="BtnDelayed_Click" Width="100px" />
                        <%}
                          else if (hdnfilterType.Value == "Y")
                          {%>
                        <asp:Button ID="Button11" runat="server" Text="All" BorderStyle="Double" CssClass="GridRow_Office2007"
                            OnClick="All_Click" Width="100px" />
                        <asp:Button ID="BtnComplete" runat="server" Text="●Approved" BorderStyle="Double"
                            CssClass="ActiveRow_Office2007" OnClick="BtnComplete_Click" Width="100px" />
                        <asp:Button ID="BtnDue" runat="server" Text="UnApproved" CssClass="GridRow_Office2007" BorderStyle="Double"
                            OnClick="BtnDue_Click" Width="100px" />
                        <asp:Button ID="BtnDelayed" runat="server" Text="Pending" CssClass="GridRow_Office2007"
                            BorderStyle="Double" OnClick="BtnDelayed_Click" Width="100px" />
                        <%}
                          else if (hdnfilterType.Value == "N")
                          { %>
                        <asp:Button ID="Button12" runat="server" Text="All" BorderStyle="Double" CssClass="GridRow_Office2007"
                            OnClick="All_Click" Width="100px" />
                        <asp:Button ID="Button1" runat="server" Text="Approved" CssClass="GridRow_Office2007"
                            BorderStyle="Double" OnClick="BtnComplete_Click" Width="100px" />
                        <asp:Button ID="Button2" runat="server" Text="●UnApproved" CssClass="ActiveRow_Office2007"
                            BorderStyle="Double" OnClick="BtnDue_Click" Width="100px" />
                        <asp:Button ID="Button5" runat="server" Text="Pending" CssClass="GridRow_Office2007"
                            BorderStyle="Double" OnClick="BtnDelayed_Click" Width="100px" />
                        <%}
                          else
                          { %>
                        <asp:Button ID="Button14" runat="server" Text="●All" BorderStyle="Double" CssClass="ActiveRow_Office2007"
                            OnClick="All_Click" Width="100px" />
                        <asp:Button ID="Button15" runat="server" Text="Approved" BorderStyle="Double" CssClass="GridRow_Office2007"
                            OnClick="BtnComplete_Click" Width="100px" />
                        <asp:Button ID="Button16" runat="server" Text="UnApproved" CssClass="GridRow_Office2007"
                            BorderStyle="Double" OnClick="BtnDue_Click" Width="100px" />
                        <asp:Button ID="Button17" runat="server" Text="Pending" CssClass="GridRow_Office2007"
                            BorderStyle="Double" OnClick="BtnDelayed_Click" Width="100px" />
                        <%} %></td>
                </tr>
            </table>

        </CommandItemTemplate>

        <RowIndicatorColumn Visible="True">
            <HeaderStyle Width="20px"></HeaderStyle>
        </RowIndicatorColumn>

        <ExpandCollapseColumn>
            <HeaderStyle Width="20px"></HeaderStyle>
        </ExpandCollapseColumn>

        <Columns>
            <telerik:GridTemplateColumn SortExpression="Select" UniqueName="Select"
                EditFormColumnIndex="1" AllowFiltering="false">
                <ItemTemplate>
                    <asp:HiddenField ID="HReqID" runat="server" Value='<%# Eval("ReqID") %>' />
                    <asp:HiddenField ID="HFabId" runat="server" Value='<%# Eval("FabId") %>' />

                    <asp:CheckBox ID="CHK_Select" runat="server" />
                </ItemTemplate>
            </telerik:GridTemplateColumn>

            <telerik:GridBoundColumn UniqueName="CompCode" HeaderText="CompCode" DataField="CompCode" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true"
                ItemStyle-Width="40px" FilterControlWidth="40px" HeaderStyle-Width="40px">
                <HeaderStyle Width="40px"></HeaderStyle>

                <ItemStyle Width="40px"></ItemStyle>
            </telerik:GridBoundColumn>

            <telerik:GridTemplateColumn HeaderText="Req. No." UniqueName="Req_no" DataField="Req_no" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true"
                FilterControlWidth="60px">
                <ItemTemplate>
                    <asp:Label ID="lblReqNo" runat="server" Width="70px" Text='<%# Eval("Req_no") %>'></asp:Label><br />
                    <asp:Label ID="lblRdate" runat="server" Width="70px" Text='<%# Eval("Req_date") %>'></asp:Label>
                </ItemTemplate>
                <ItemStyle HorizontalAlign="Center" Width="70px" />
                <HeaderStyle Width="70px" />
            </telerik:GridTemplateColumn>

            <telerik:GridBoundColumn UniqueName="Merchant" HeaderText="Merchant" DataField="Merchant" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" ItemStyle-Width="100px">
                <ItemStyle Width="100px"></ItemStyle>
            </telerik:GridBoundColumn>

            <telerik:GridBoundColumn UniqueName="Buyer" HeaderText="Buyer" DataField="Buyer" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true">
            </telerik:GridBoundColumn>

            <telerik:GridTemplateColumn HeaderText="Style/Delv. Dt." HeaderStyle-HorizontalAlign="Left" DataField="StyleNO"
                CurrentFilterFunction="Contains" AutoPostBackOnFilter="true">
                <ItemTemplate>
                    <asp:Label ID="lblStyle" runat="server" Width="70px" Text='<%# Eval("StyleNo") %>'></asp:Label><br />
                    <asp:Label ID="lblDeliveryDate" runat="server" Width="70px" Text='<%# Eval("DeliveryDate") %>'></asp:Label>
                </ItemTemplate>
                <ItemStyle HorizontalAlign="Left" Width="70px" />
                <HeaderStyle Width="70px" />
            </telerik:GridTemplateColumn>

            <telerik:GridBoundColumn UniqueName="Fabric" HeaderText="Fabric" DataField="item" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" ItemStyle-Width="400px">
                <ItemStyle Width="400px"></ItemStyle>
            </telerik:GridBoundColumn>

            <telerik:GridBoundColumn UniqueName="Type" HeaderText="Type" AllowFiltering="false" DataField="Process" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true">
            </telerik:GridBoundColumn>

            <telerik:GridTemplateColumn HeaderText="Bo Qty / Avg / Required" HeaderStyle-HorizontalAlign="Center" AllowFiltering="false" Display="false">
                <ItemTemplate>
                    <%--     <asp:Label ID="Label1" runat="server" Width="100px" Text='<%# Eval("BO_Qty") %>'></asp:Label>
                    @<asp:Label ID="Label2" runat="server" Width="100px" Text='<%# Eval("Cutting_avg") %>'></asp:Label>--%>
                    <%--=<asp:Label ID="lblReq" runat="server" Width="100px" Text='<%# Math.Round(Convert.ToDouble(Eval("BO_Qty"))  *  Convert.ToDouble(Eval("Cutting_avg")),0) %>'></asp:Label>--%>
                    <%# Eval("BO_Qty") %><br />
                    @<%# Eval("Cutting_avg") %><br />
                    =<%# Math.Round(Convert.ToDouble(Eval("BO_Qty"))  *  Convert.ToDouble(Eval("Cutting_avg")),0) %>
                </ItemTemplate>
                <ItemStyle HorizontalAlign="Center" Width="100px" />
                <HeaderStyle Width="100px"></HeaderStyle>
            </telerik:GridTemplateColumn>


            <%--    <telerik:GridBoundColumn UniqueName="BO Qty" HeaderText="BOQty" AllowFiltering="false" DataField="BO_Qty" ItemStyle-CssClass="NCel" HeaderStyle-HorizontalAlign="Right">
            </telerik:GridBoundColumn>

            <telerik:GridBoundColumn UniqueName="Avg" HeaderText="Avg" AllowFiltering="false" DataField="Cutting_avg" ItemStyle-CssClass="NCel" HeaderStyle-HorizontalAlign="Right">
            </telerik:GridBoundColumn>--%>

            <telerik:GridTemplateColumn HeaderText="Extra % / Extra Qty" HeaderStyle-HorizontalAlign="Center" AllowFiltering="false" Display="false">
                <ItemTemplate>
                    <%# Eval("Extra") %>%
                    <br />
                    <br />
                    <%# Math.Round(((Convert.ToDouble(Eval("BO_Qty"))  *  Convert.ToDouble(Eval("Cutting_avg"))) * Convert.ToDouble(Eval("Extra")))/100,0) %>
                </ItemTemplate>
                <ItemStyle HorizontalAlign="Center" Width="100px" />
                <HeaderStyle Width="100px"></HeaderStyle>
            </telerik:GridTemplateColumn>


            <%--      <telerik:GridBoundColumn UniqueName="Extra" HeaderText="Extra" AllowFiltering="false" DataField="Extra" ItemStyle-CssClass="NCel" HeaderStyle-HorizontalAlign="Right">
            </telerik:GridBoundColumn>--%>


            <telerik:GridTemplateColumn HeaderText="Total Req" HeaderStyle-HorizontalAlign="Center" AllowFiltering="false">
                <ItemTemplate>

                    <a href="Controls/FabricPo_Tooltip.aspx?width=360&BO=<%# Eval("BO_Qty") %>&Avg=<%# Eval("Cutting_avg") %>&Req=<%# Math.Round(Convert.ToDouble(Eval("BO_Qty"))  *  Convert.ToDouble(Eval("Cutting_avg")),0) %>&Extra=<%# Eval("Extra") %>&ExtraQty=<%# Math.Round(((Convert.ToDouble(Eval("BO_Qty"))  *  Convert.ToDouble(Eval("Cutting_avg"))) * Convert.ToDouble(Eval("Extra")))/100,0) %>&Total=<%# (Math.Round(Convert.ToDouble(Eval("BO_Qty"))  *  Convert.ToDouble(Eval("Cutting_avg")),0)) +  Math.Round(((Convert.ToDouble(Eval("BO_Qty"))  *  Convert.ToDouble(Eval("Cutting_avg"))) * Convert.ToDouble(Eval("Extra")))/100,0) %>"
                        class="jTip" id='<%#Container.ItemIndex %>' name="">
                        <%# (Math.Round(Convert.ToDouble(Eval("BO_Qty"))  *  Convert.ToDouble(Eval("Cutting_avg")),0)) +  Math.Round(((Convert.ToDouble(Eval("BO_Qty"))  *  Convert.ToDouble(Eval("Cutting_avg"))) * Convert.ToDouble(Eval("Extra")))/100,0) %>
                    </a>
                    <%-- <div style="display: none;">
                        <div id="demo2_tip">

                            <table border="1" cellspacing="0" cellpadding="3" bordercolor="#7e7e7e" style="font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;">
                                <tr>
                                    <td style="background-color: #c0c0c0;">
                                        <span style='text-align: left; font-weight: bold;'>Bo Qty</span></td>
                                    <td style="background-color: #c0c0c0;"><span style='text-align: left; font-weight: bold;'>Avg.</span></td>
                                    <td style="background-color: #c0c0c0;"><span style='text-align: left; font-weight: bold;'>Required</span></td>
                                    <td style="background-color: #c0c0c0;"><span style='text-align: left; font-weight: bold;'>Extra</span></td>
                                    <td style="background-color: #c0c0c0;"><span style='text-align: left; font-weight: bold;'>Extra Qty</span></td>
                                    <td style="background-color: #c0c0c0;"><span style='text-align: left; font-weight: bold;'>Total Req.</span>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="right" valign="top" style="padding-right: 3px"><%# Eval("BO_Qty") %></td>
                                    <td align="right" valign="top" style="padding-right: 3px"><%# Eval("Cutting_avg") %></td>
                                    <td align="right" valign="top" style="padding-right: 3px"><%# Math.Round(Convert.ToDouble(Eval("BO_Qty"))  *  Convert.ToDouble(Eval("Cutting_avg")),0) %></td>
                                    <td align="right" valign="top" style="padding-right: 3px"><%# Eval("Extra") %> </td>
                                    <td align="right" valign="top" style="padding-right: 3px"><%# Math.Round(((Convert.ToDouble(Eval("BO_Qty"))  *  Convert.ToDouble(Eval("Cutting_avg"))) * Convert.ToDouble(Eval("Extra")))/100,0) %></td>
                                    <td align="right" valign="top" style="padding-right: 3px"><%# (Math.Round(Convert.ToDouble(Eval("BO_Qty"))  *  Convert.ToDouble(Eval("Cutting_avg")),0)) +  Math.Round(((Convert.ToDouble(Eval("BO_Qty"))  *  Convert.ToDouble(Eval("Cutting_avg"))) * Convert.ToDouble(Eval("Extra")))/100,0) %></td>
                                </tr>
                            </table>


                        </div>
                    </div>--%>
                </ItemTemplate>
                <ItemStyle HorizontalAlign="Center" Width="150px" />
                <HeaderStyle Width="100px"></HeaderStyle>
            </telerik:GridTemplateColumn>



            <telerik:GridBoundColumn UniqueName="CurrentReq" HeaderText="Current Req." AllowFiltering="false" DataField="Req_Qty" ItemStyle-CssClass="NCel" HeaderStyle-HorizontalAlign="Right">
                <HeaderStyle HorizontalAlign="Right"></HeaderStyle>

                <ItemStyle CssClass="NCel"></ItemStyle>
            </telerik:GridBoundColumn>

            <telerik:GridTemplateColumn HeaderText="Req. Remark" HeaderStyle-HorizontalAlign="Center" AllowFiltering="false">
                <ItemTemplate>
                    <asp:Label ID="lblRemark" runat="server" Width="50px" Text="View" ToolTip='<%# Eval("Remark") %>'></asp:Label>
                </ItemTemplate>

                <HeaderStyle HorizontalAlign="Center"></HeaderStyle>

                <ItemStyle HorizontalAlign="Center" />
            </telerik:GridTemplateColumn>

            <telerik:GridBoundColumn UniqueName="CutableWidth" HeaderText="Cutable Width Required." DataField="Width" ItemStyle-CssClass="NCel"
                AllowFiltering="false" HeaderStyle-HorizontalAlign="Right" HeaderStyle-ForeColor="Red">
                <HeaderStyle HorizontalAlign="Right" ForeColor="Red"></HeaderStyle>

                <ItemStyle CssClass="NCel"></ItemStyle>
            </telerik:GridBoundColumn>

            <telerik:GridTemplateColumn HeaderText="CPL Req." HeaderStyle-HorizontalAlign="Center" AllowFiltering="false">
                <ItemTemplate>
                    <asp:Label ID="lblCPLReq" runat="server" Text='<%# Eval("cplReq") %>' />
                </ItemTemplate>

                <HeaderStyle HorizontalAlign="Center"></HeaderStyle>
            </telerik:GridTemplateColumn>

            <telerik:GridTemplateColumn HeaderText="Available. Width" HeaderStyle-HorizontalAlign="Right" ItemStyle-HorizontalAlign="Right" AllowFiltering="false" Resizable="true">
                <ItemTemplate>
                    <asp:Label ID="lblacceptablewidth" runat="server" Text='<%# Eval("Acp_Width") %>' Visible="false" CssClass="NCel" />

                    <asp:TextBox ID="txtacceptablewidth" runat="server" Text='<%# Eval("Acp_Width") %>' MaxLength="3" Width="40px" CssClass="NCel" />
                    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterType="Numbers,Custom" ValidChars="." TargetControlID="txtacceptablewidth"></asp:FilteredTextBoxExtender>
                </ItemTemplate>

                <HeaderStyle HorizontalAlign="Right"></HeaderStyle>

                <ItemStyle HorizontalAlign="Right"></ItemStyle>
            </telerik:GridTemplateColumn>

            <telerik:GridTemplateColumn HeaderText="Finish Width" HeaderStyle-HorizontalAlign="Right" ItemStyle-HorizontalAlign="Right" AllowFiltering="false" Resizable="true">
                <ItemTemplate>
                    <asp:Label ID="lblFinalwidth" runat="server" Text='<%# Eval("Fin_Width") %>' Visible="false" CssClass="NCel" />

                    <asp:TextBox ID="txtFin_Width" runat="server" Text='<%# Eval("Fin_Width") %>' MaxLength="3" Width="40px" CssClass="NCel" />
                    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" FilterType="Numbers,Custom" ValidChars="." TargetControlID="txtFin_Width" ></asp:FilteredTextBoxExtender>
                </ItemTemplate>

                <HeaderStyle HorizontalAlign="Right"></HeaderStyle>

                <ItemStyle HorizontalAlign="Right"></ItemStyle>
            </telerik:GridTemplateColumn>

            <telerik:GridTemplateColumn HeaderText="Grey. Width" HeaderStyle-HorizontalAlign="Right" ItemStyle-HorizontalAlign="Right" AllowFiltering="false" Resizable="true">
                <ItemTemplate>
                    <asp:HiddenField ID="HGreyWidth" runat="server" Value='<%# Eval("PGreyWidth") %>' />
                    <asp:Label ID="lblGreywidth" runat="server" Text='<%# Eval("Acp_Grey_Width") %>' Visible="false" CssClass="NCel" />
                    <asp:TextBox ID="txtGreywidth" runat="server" Text='<%# Eval("Acp_Grey_Width") %>' MaxLength="3" Width="40px" CssClass="NCel" />

                    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtGreywidth" FilterType="Numbers, Custom" ValidChars="."></asp:FilteredTextBoxExtender>
                </ItemTemplate>

                <HeaderStyle HorizontalAlign="Right"></HeaderStyle>

                <ItemStyle HorizontalAlign="Right"></ItemStyle>
            </telerik:GridTemplateColumn>


            <telerik:GridTemplateColumn HeaderText="CPL/Shr% <br/> Allowed <hr> Requested" HeaderStyle-ForeColor="Red" HeaderStyle-HorizontalAlign="Center" AllowFiltering="false" Resizable="true">
                <ItemTemplate>
                    <%-- <asp:Label ID="LblCPL" runat="server" Text='<%#Eval("CPLReq") %>' />--%>
                    <asp:HiddenField ID="HHoldCPL" runat="server" Value='<%#Eval("CPL_Per") %>' />
                    <asp:TextBox ID="txtAllow" runat="server" Width="40px" CssClass="NCel" Text='<%# Eval("Allow_Per_CPL").ToString() %>' Enabled="false" />
                    <asp:TextBox ID="TXTCPL" runat="server" CssClass="NCel" Width="40px" Text='<%#Eval("CPL_Per") %>' Enabled='<%# Eval("CPLReq").ToString() == "Yes" ? true : false %>' />
                    <asp:TextBox ID="TextBox1" runat="server" CssClass="NCel" Width="40px" Text='<%#Eval("CPL_Per") %>' Visible="false"  />
                    <asp:CompareValidator ID="CompareValidator1" runat="server" ErrorMessage="CPL Can not be more than allowed" ControlToCompare="TextBox1" ControlToValidate="TXTCPL" Display="Dynamic" Type="Integer" Operator="LessThanEqual"></asp:CompareValidator>

                    
                    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" TargetControlID="TXTCPL" FilterType="Numbers, Custom" ValidChars="."></asp:FilteredTextBoxExtender>

                </ItemTemplate>
                <HeaderStyle HorizontalAlign="Center"></HeaderStyle>
                <ItemStyle HorizontalAlign="Center" />
            </telerik:GridTemplateColumn>

            <telerik:GridTemplateColumn HeaderText="Comments" HeaderStyle-HorizontalAlign="Center" AllowFiltering="false" Resizable="true">
                <ItemTemplate>
                    <asp:Label ID="lblComments" runat="server" Text='<%# Eval("Acp_Width_Comments").ToString() %>' ToolTip='<%# Eval("Acp_Width_Comments").ToString() %>' Visible="false" />
                    <asp:TextBox ID="txtComments" runat="server" Text='<%# Eval("Acp_Width_Comments") %>' TextMode="MultiLine" Width="100px" CssClass="NCel" />
                </ItemTemplate>
                <HeaderStyle HorizontalAlign="Center"></HeaderStyle>
            </telerik:GridTemplateColumn>

        </Columns>

    </MasterTableView>
    <ClientSettings AllowColumnHide="true" ReorderColumnsOnClient="false">
        <Selecting AllowRowSelect="false" />
        <Resizing AllowColumnResize="true" AllowRowResize="true" />
    </ClientSettings>
    <PagerStyle AlwaysVisible="True" />
    <FilterMenu EnableTheming="True">
        <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
    </FilterMenu>

    <HeaderContextMenu EnableTheming="True">
        <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
    </HeaderContextMenu>
</telerik:RadGrid>




<asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server" TargetControlID="Button2" PopupControlID="Pnl
    CPLMaster"
    CancelControlID="BtnNo" BackgroundCssClass="modalBackground">
</asp:ModalPopupExtender>
<asp:Button ID="Button2" runat="server" Style="display: none" />


<asp:Panel ID="PnlConfirmCPLMaster" runat="server" Style="display: none; text-align: right" ScrollBars="Auto" Height="100px" Width="220px" BackColor="White">

    <table>
        <tr>
            <td style="font-family: Calibri; font-size: small">Do you Want to  Update CPL into  master ?
            </td>
        </tr>
        <tr>
            <td>
                <asp:HiddenField ID="HSelFabID" runat="server" />

                <asp:HiddenField ID="HSelCPLValue" runat="server" />
                <asp:HiddenField ID="HOldCpl" runat="server" />

            </td>
        </tr>
        <tr>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td align="right">
                <asp:Button ID="BtnYes" runat="server" Text="Yes" OnClick="BtnYes_Click" />
                <asp:Button ID="BtnNo" runat="server" Text="NO" />
            </td>
        </tr>
    </table>
</asp:Panel>
