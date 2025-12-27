<%@ Control Language="C#" AutoEventWireup="true" Inherits="StyleFabric_OCRSummary" EnableViewState="true" Codebehind="StyleFabri_OCRSummary .ascx.cs" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>






<style type="text/css">
    .modalBackground {
        background-color: Gray;
        filter: alpha(opacity=70);
        opacity: 0.7;
    }


    .modalPopup {
        background-color: #FFFFFF;
        width: 700px;
        height: 190px;
        border: 3px solid #0DA9D0;
        border-radius: 12px;
        padding: 0;
    }

    .RadToolTip {
        background-color: #FFFFFF;
        width: 180px;
        height: 100px;
        border: 3px solid #0DA9D0;
        border-radius: 12px;
        padding: 0;
    }

    .modalPopup .yes, .modalPopup .no {
        height: 23px;
        color: White;
        line-height: 23px;
        text-align: center;
        font-weight: bold;
        cursor: pointer;
        border-radius: 4px;
    }

    .modalPopup .yes {
        background-color: #2FBDF1;
        border: 1px solid #0DA9D0;
    }

    .modalPopup .no {
        background-color: #9F9F9F;
        border: 1px solid #5C5C5C;
    }
</style>

<script language="javascript" type="text/javascript">
   <%-- function ShowStyles(rowindex) {
        var masterTable = $find("<%= gvStyleFabric_Acc.ClientID %>").get_masterTableView();
        var txtReuseable = masterTable.get_dataItems()[rowindex].findElement('txtReuseable');
        var imgbtn_OpenPopup = masterTable.get_dataItems()[rowindex].findElement('imgbtn_OpenPopup');


        if (txtReuseable.value > 0) {
            imgbtn_OpenPopup.hide();
        }
        else {
            imgbtn_OpenPopup.show();
        }
    }--%>


    function SelectheaderCheckboxes(headerchk) {
        var masterTable = $find("<%= gvStyleFabric_Acc.ClientID %>").get_masterTableView();
        var row = masterTable.get_dataItems();
        if (headerchk.checked == true) {
            for (var i = 0; i < row.length; i++) {
                var chk = masterTable.get_dataItems()[i].findElement("chk_Row");
                chk.checked = true;
            }
        }
        else {
            for (var i = 0; i < row.length; i++) {
                var chk = masterTable.get_dataItems()[i].findElement("chk_Row");
                chk.checked = false;
            }
        }
    }

    function AlertOnSaveButton(sender, args) {
        var masterTable = $find("<%= gvStyleFabric_Acc.ClientID %>").get_masterTableView();
        var row = masterTable.get_dataItems();
        for (var i = 0; i < row.length; i++) {
            var chk = masterTable.get_dataItems()[i].findElement("chk_Row");
            if (chk.checked == true) {
                args.isValid = true;
                return;
            }
        }
        args.IsValid = false;
    }

    function SelectCheckboxes(index) {
        var masterTable = $find("<%= gvStyleFabric_Acc.ClientID %>").get_masterTableView();
        var row = masterTable.get_dataItems();
        var chk = masterTable.get_dataItems()[index].findElement("chk_Row");
        chk.checked = true;

    }


</script>
<asp:HiddenField ID="hd_Style" runat="server" />
<telerik:RadToolTipManager runat="server" ID="RadTooTip_FOC" Position="MiddleRight"
    AutoTooltipify="false" Animation="FlyIn" Width="200px" Height="100px" HideEvent="LeaveTargetAndToolTip"
    AutoCloseDelay="5000" Skin="Default" RenderInPageRoot="true"
    RelativeTo="Element" ManualClose="True" OnAjaxUpdate="RadTooTip_FOC_AjaxUpdate" CssClass="">
</telerik:RadToolTipManager>

<telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="gvStyleFabric_Acc" runat="server" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray"
    Skin="Vista" Width="1380px" GridLines="None" AutoGenerateColumns="False" AllowSorting="false" AllowPaging="false" PageSize="10"
    ShowFooter="true" AllowAutomaticUpdates="True" Style="margin-bottom: 0px; margin-left: 20px"
    AllowAutomaticInserts="True" OnItemDataBound="gvStyleFabric_Acc_ItemDataBound" AllowFilteringByColumn="true" OnNeedDataSource="gvStyleFabric_Acc_NeedDataSource" OnItemCreated="gvStyleFabric_Acc_ItemCreated" OnItemCommand="gvStyleFabric_Acc_ItemCommand">

    <MasterTableView CommandItemDisplay="None" AutoGenerateColumns="False" GroupLoadMode="Server" PagerStyle-Mode="NextPrevAndNumeric" PagerStyle-Position="Bottom">
        <RowIndicatorColumn>
            <HeaderStyle Width="20px"></HeaderStyle>
        </RowIndicatorColumn>
        <ExpandCollapseColumn>
            <HeaderStyle Width="20px"></HeaderStyle>
        </ExpandCollapseColumn>

        <FooterStyle BackColor="#666666" ForeColor="White" />
        <CommandItemTemplate>

            <asp:Button ID="btnSubmit" runat="server" Text="Submit" OnClick="btnSubmit_Click" ValidationGroup="ReqField" />
            <asp:CustomValidator ID="CustomValidator1" runat="server" ErrorMessage="Please select at least one record." ValidationGroup="ReqField" Text="*"
                ClientValidationFunction="AlertOnSaveButton" ForeColor="Red"></asp:CustomValidator>
            <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="true" ValidationGroup="ReqField" ShowSummary="false" />
            <span style="float: right">
                <asp:Table ID="tbl_CmdTemplate" runat="server" ForeColor="White">
                    <asp:TableRow>
                        <asp:TableCell>
                            <asp:LinkButton ID="lnbtn_FabLeftProcess" runat="server"></asp:LinkButton>
                        </asp:TableCell>
                        <asp:TableCell>
                            <asp:LinkButton ID="lnbtn_FabDeadProcess" runat="server"></asp:LinkButton>
                        </asp:TableCell>
                        <asp:TableCell>
                            <asp:LinkButton ID="lnbtn_FabIssueProcess" runat="server"></asp:LinkButton>
                        </asp:TableCell>
                        <asp:TableCell>
                            <asp:LinkButton ID="lnbtn_FabLeftNonProcess" runat="server"></asp:LinkButton>
                        </asp:TableCell>
                        <asp:TableCell>
                            <asp:LinkButton ID="lnbtn_FabDeadNonProcess" runat="server"></asp:LinkButton>
                        </asp:TableCell>
                        <asp:TableCell>
                            <asp:LinkButton ID="lnbtn_FabIssueNonProcess" runat="server"></asp:LinkButton>
                        </asp:TableCell>
                        <asp:TableCell>
                            <asp:LinkButton ID="lnbtn_AccLeft" runat="server"></asp:LinkButton>
                        </asp:TableCell>
                        <asp:TableCell>
                            <asp:LinkButton ID="lnbtn_AccDead" runat="server"></asp:LinkButton>
                        </asp:TableCell>
                        <asp:TableCell>
                            <asp:LinkButton ID="lnbtn_AccIssue" runat="server"></asp:LinkButton>
                        </asp:TableCell>
                    </asp:TableRow>
                </asp:Table>
            </span>
        </CommandItemTemplate>
        <Columns>
            <telerik:GridTemplateColumn Visible="false">
                <FooterStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid"></FooterStyle>
                <HeaderStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid"></HeaderStyle>
                <ItemStyle HorizontalAlign="Left" BorderColor="Gray"></ItemStyle>
                <HeaderTemplate>
                    <asp:CheckBox ID="chk_Header" runat="server" onclick="SelectheaderCheckboxes(this);"></asp:CheckBox>All
                </HeaderTemplate>
                <ItemTemplate>
                    <asp:CheckBox ID="chk_Row" runat="server" />
                </ItemTemplate>
            </telerik:GridTemplateColumn>
            <telerik:GridBoundColumn UniqueName="FabAcc" HeaderText="Fabric/Accessory" DataField="Item"
                FilterControlWidth="100px"
                ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="Gray"
                HeaderStyle-BorderStyle="Solid" HeaderStyle-BorderWidth="1px" HeaderStyle-BorderColor="Gray"
                FooterStyle-BorderStyle="Solid" FooterStyle-BorderWidth="1px" FooterStyle-BorderColor="Gray"
                AutoPostBackOnFilter="true" CurrentFilterFunction="StartsWith" AllowSorting="true" FooterText="Total :">
                <FooterStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" HorizontalAlign="Left"></FooterStyle>
                <HeaderStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid"></HeaderStyle>
                <ItemStyle HorizontalAlign="Left" Width="150px"></ItemStyle>
            </telerik:GridBoundColumn>

            <telerik:GridTemplateColumn AllowFiltering="false" UniqueName="Process">
                <FooterStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></FooterStyle>
                <HeaderStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></HeaderStyle>
                <ItemStyle HorizontalAlign="Right" BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></ItemStyle>
                <HeaderTemplate>
                    Process
                </HeaderTemplate>
                <ItemTemplate>
                    <asp:Label ID="lblProcess" runat="server" Text='<%#Eval("Process") %>'></asp:Label>
                    <asp:Label ID="lblWith_FAb" runat="server" Text='<%#Eval("With_FAb") %>'></asp:Label>
                </ItemTemplate>
            </telerik:GridTemplateColumn>

            <%--    <telerik:GridBoundColumn UniqueName="Process" HeaderText="Process" DataField="Process">
                <FooterStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" HorizontalAlign="Left"></FooterStyle>
                <HeaderStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid"></HeaderStyle>
                <ItemStyle HorizontalAlign="Left" Width="40px" BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid"></ItemStyle>
            </telerik:GridBoundColumn>--%>

            <telerik:GridBoundColumn UniqueName="orderQty" HeaderText="Order Qty" DataField="Order_Qty" AllowFiltering="false"
                ItemStyle-Width="30px" ItemStyle-HorizontalAlign="Right" ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="Gray"
                HeaderStyle-BorderStyle="Solid" HeaderStyle-BorderWidth="1px" HeaderStyle-BorderColor="Gray"
                FooterStyle-BorderStyle="Solid" FooterStyle-BorderWidth="1px" FooterStyle-BorderColor="Gray">
                <FooterStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid"></FooterStyle>
                <HeaderStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid"></HeaderStyle>
                <ItemStyle HorizontalAlign="Right" BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="30px"></ItemStyle>
            </telerik:GridBoundColumn>
            <telerik:GridTemplateColumn AllowFiltering="false">
                <HeaderTemplate>
                    <table style="width: 60px">

                        <tr>
                            <td style="width: 30px; text-align: left; padding-left: 3px">Avg. Con.<br />

                                (UOM)</td>

                            <td style="width: 30px; text-align: left; float: right; padding-left: 5px">Req- uired Qty<br />
                                (UOM)</td>
                        </tr>
                    </table>
                </HeaderTemplate>
                <ItemTemplate>
                    <div style="width: 30px; text-align: right; float: left">
                        <asp:Label ID="lblAvg" runat="server" Text='<%#Eval("Consumption") %>'></asp:Label>

                        <br />
                        <asp:Label ID="lblConUOM" runat="server" Text='<%#Eval("ConUOM") %>'></asp:Label>

                    </div>
                    <div style="width: 30px; text-align: right; float: right; padding-right: 5px">
                        <asp:Label ID="lblReqQTY" runat="server" Text='<%#Eval("Req_Qty") %>'></asp:Label>
                        <br />
                        <asp:Label ID="lblPURUOM2" runat="server" Text='<%#Eval("Pur_UOM") %>'></asp:Label>
                        <asp:HiddenField ID="hdOlID" runat="server" Value='<%#Eval("ID") %>' />
                        <asp:HiddenField ID="hdMaterialID" runat="server" Value='<%#Eval("MaterialID") %>' />
                        <asp:HiddenField ID="hdMType" runat="server" Value='<%#Eval("MaterialType") %>' />
                        <asp:HiddenField ID="hdColorID" runat="server" Value='<%#Eval("ColorID") %>' />
                        <asp:HiddenField ID="hdPrintID" runat="server" Value='<%#Eval("PrintID") %>' />
                        <asp:HiddenField ID="hdSize" runat="server" Value='<%#Eval("Size") %>' />
                        <asp:HiddenField ID="hdProcess" runat="server" Value='<%#Eval("Process") %>' />
                        <asp:HiddenField ID="hdImport" runat="server" Value='<%#Eval("Import") %>' />
                        <asp:HiddenField ID="hdComapnyID" runat="server" Value="0" />
                        <asp:HiddenField ID="hdAccType" runat="server" Value='<%#Eval("AccType") %>' />
                        <asp:HiddenField ID="hdQuaityID" runat="server" Value='<%#Eval("QualityID") %>' />
                        <asp:HiddenField ID="hdstyle" runat="server" Value='<%#Eval("Style") %>' />
                        <asp:HiddenField ID="hd_Index" runat="server" Value="<%# Container.ItemIndex %>" />
                        <asp:HiddenField ID="hd_BuyerID" runat="server" Value='<%#Eval("BuyerID") %>' />
                    </div>
                </ItemTemplate>
                <FooterTemplate>
                    <div style="width: 30px; text-align: right; float: left">
                    </div>
                    <div style="width: 30px; text-align: right; float: right; padding-right: 0px">
                        <asp:Label ID="lblTotalReqQTY" runat="server"></asp:Label>
                    </div>
                </FooterTemplate>
                <ItemStyle HorizontalAlign="Right" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                <FooterStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
            </telerik:GridTemplateColumn>
            <telerik:GridTemplateColumn AllowFiltering="false">
                <HeaderTemplate>
                    <table style="width: 110px">
                        <tr>
                            <td style="width: 35px; padding-left: 4px">Reqsn. Raised</td>
                            <td style="width: 35px; padding-left: 5px">MOQ</td>
                            <td style="width: 40px; padding-left: 5px; float: right">Reorder Qty</td>
                        </tr>
                    </table>
                </HeaderTemplate>
                <ItemTemplate>
                    <div style="width: 35px; float: left; text-align: right; padding-right: 0px">
                        <asp:Label ID="lblReqRaiesed" runat="server" Text='<%#Eval("Req_Raised") %>' Visible="false"></asp:Label>
                        <asp:LinkButton ID="lnkbtn_ReqRaiesed" runat="server" Text='<%#Eval("Req_Raised") %>' CommandName="ReqRaised"></asp:LinkButton>
                    </div>
                    <div style="width: 35px; float: left; padding-left: 10px">
                        <asp:Label ID="lblMoq" runat="server" Text='<%#Eval("moq") %>'></asp:Label>
                    </div>
                    <div style="width: 40px; float: left; padding-right: 0px">
                        <asp:Label ID="Label2" runat="server" Text='<%#Eval("Reorder_Qty") %>'></asp:Label>
                    </div>
                </ItemTemplate>
                <FooterTemplate>
                    <div style="width: 35px; float: left">
                        <asp:Label ID="lblTotalReq_Raiesed" runat="server"></asp:Label>
                    </div>
                    <div style="width: 35px; float: left">
                        <asp:Label ID="lblTotal_Moq" runat="server"></asp:Label>
                    </div>
                    <div style="width: 40px; float: left; padding-right: 0px">
                        <asp:Label ID="lblTotalReorder_Qty" runat="server"></asp:Label>
                    </div>
                </FooterTemplate>
                <ItemStyle HorizontalAlign="Center" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                <FooterStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
            </telerik:GridTemplateColumn>
            <telerik:GridTemplateColumn AllowFiltering="false">
                <HeaderTemplate>
                    <div style="text-align: center">
                        PO Qty
                                <br />

                        (UOM)  

                    </div>
                </HeaderTemplate>
                <ItemTemplate>
                    <asp:LinkButton ID="lblPOQTY" runat="server" Text='<%#Eval("Po_Qty") %>' CommandName="POQty"></asp:LinkButton>
                    <%--  <asp:Label ID="lblPOQTY" runat="server" Text='<%#Eval("Po_Qty") %>' Visible="false"></asp:Label>--%>
                    <br />

                    <asp:Label ID="lblPURUOM" runat="server" Text='<%#Eval("Pur_UOM") %>'></asp:Label>

                </ItemTemplate>
                <FooterTemplate>
                    <div style="width: 30px; float: left; padding-right: 0px">
                        <asp:Label ID="lblTotal_POQTY" runat="server"></asp:Label>
                    </div>
                    <div style="width: 30px; float: right">
                    </div>
                </FooterTemplate>
                <ItemStyle HorizontalAlign="Center" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" Width="30px" />
                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" Width="30px" />
                <FooterStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" Width="30px" />
            </telerik:GridTemplateColumn>
            <telerik:GridTemplateColumn AllowFiltering="false">
                <HeaderTemplate>
                    <table style="width: 205px">
                        <tr>
                            <td colspan="5" style="text-align: center">Received</td>
                        </tr>
                        <tr>
                            <td colspan="5"></td>
                        </tr>
                        <tr>
                            <td style="width: 30px; text-align: center">Qty</td>
                            <td style="width: 40px; text-align: left; padding-left: 10px">FOC/ Others</td>
                            <td style="width: 40px; text-align: center; padding-left: 9px">Net Qty</td>
                            <td style="width: 30px; text-align: left; padding-left: 2px">Rate (Rs.)</td>
                            <td style="width: 50px; text-align: right; padding-left: 0px">Amt</td>
                        </tr>
                    </table>
                </HeaderTemplate>
                <ItemTemplate>
                    <div style="width: 30px; text-align: right; float: left; padding-right: 5px">
                        <asp:LinkButton ID="lblRecQty" runat="server" Text='<%#Eval("Rec_Qty") %>' CommandName="lblRecQty"></asp:LinkButton>
                        <%-- <asp:Label ID="lblRecQty" runat="server" Text='<%#Eval("Rec_Qty") %>' Visible="false"></asp:Label>--%>
                    </div>
                    <div style="width: 40px; text-align: right; float: left; padding-right: 5px">

                        <asp:Label ID="lblHandlingCharges" runat="server" Text='<%#Eval("HandlingCharges") %>' Visible="false"></asp:Label>

                        <asp:LinkButton ID="lnkbtn_FOC" runat="server" Text='<%#Eval("HandlingCharges") %>' OnClick="lnkbtn_FOC_Click"> </asp:LinkButton>
                    </div>
                    <div style="width: 40px; text-align: right; float: left; padding-right: 5px">
                        <asp:Label ID="lblNet" runat="server"></asp:Label>
                    </div>
                    <div style="width: 30px; text-align: right; float: left; padding-right: 0px">
                        <asp:Label ID="lblRate" runat="server" Text='<%#Eval("Rate") %>'></asp:Label>
                    </div>
                    <div style="width: 50px; text-align: right; float: right; padding-right: 0px">
                        <asp:Label ID="lblRecAmount" runat="server" Text='<%#Eval("RecAmount") %>'></asp:Label>
                    </div>
                </ItemTemplate>
                <FooterTemplate>
                    <div style="width: 30px; text-align: right; float: left; padding-right: 5px">
                        <asp:Label ID="lblTotal_RecQty" runat="server"></asp:Label>
                    </div>
                    <div style="width: 40px; text-align: right; float: left; padding-right: 5px">
                        <asp:Label ID="lblTotal_HandlingCharges" runat="server"></asp:Label>
                    </div>
                    <div style="width: 40px; text-align: right; float: left; padding-right: 5px">
                        <asp:Label ID="lblTotalNet" runat="server"></asp:Label>
                    </div>
                    <div style="width: 30px; text-align: right; float: left; padding-right: 0px">
                        <span style="color: gray">-</span>
                    </div>
                    <div style="width: 50px; text-align: right; float: right; padding-right: 0px">
                        <asp:Label ID="lblRecTotalAmount" runat="server"></asp:Label>
                    </div>
                </FooterTemplate>
                <ItemStyle HorizontalAlign="Center" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                <FooterStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
            </telerik:GridTemplateColumn>
            <telerik:GridTemplateColumn AllowFiltering="false">
                <FooterStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></FooterStyle>
                <HeaderStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></HeaderStyle>
                <ItemStyle HorizontalAlign="Right" BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></ItemStyle>
                <HeaderTemplate>
                    Bal. Qty to be Rec.
                </HeaderTemplate>
                <ItemTemplate>
                    <asp:Label ID="lblBal_Qty_Rec" runat="server" Text='<%#Eval("Bal_Qty_Rec") %>'></asp:Label>
                </ItemTemplate>
                <FooterTemplate>
                    <asp:Label ID="lblTotal_Bal_Qty_Rec" runat="server"></asp:Label>
                </FooterTemplate>
            </telerik:GridTemplateColumn>
            <telerik:GridTemplateColumn AllowFiltering="false">
                <HeaderStyle Width="65px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                <ItemStyle Width="65px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                <FooterStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                <HeaderTemplate>
                    <table style="width: 65px">
                        <tr>
                            <td colspan="2" style="text-align: center"><b>Extra Rec Against Required</b></td>
                        </tr>
                        <tr>
                            <td colspan="2"></td>
                        </tr>
                        <tr>
                            <td style="width: 30px; text-align: left; padding-left: 10px">Qty</td>
                            <td style="width: 35px; text-align: right; float: right; padding-left: 0px">%</td>
                        </tr>
                    </table>
                </HeaderTemplate>
                <ItemTemplate>
                    <div style="width: 30px; text-align: right; float: left">
                        <asp:Label ID="lblRecAgReqQty" runat="server" Text='<%#Eval("ExtraQtyvalue") %>'></asp:Label>
                        <asp:Label ID="lblGrnQty" runat="server" Text='<%#Eval("Grn_Qty") %>' Visible="false"></asp:Label>
                    </div>
                    <div style="width: 35px; text-align: right; float: right; padding-right: 4px">
                        <asp:Label ID="lblRecAgReqQtyPer" runat="server" Text='<%#Eval("ExtraQtyPer") %>'></asp:Label>
                    </div>
                </ItemTemplate>
                <FooterTemplate>
                    <div style="width: 30px; text-align: right; float: left">
                        <asp:Label ID="lblTotal_RecAgReqQty" runat="server"></asp:Label>
                        <asp:Label ID="lblTotalGrnQty" runat="server" Visible="false"></asp:Label>
                    </div>
                    <div style="width: 35px; text-align: right; float: right; padding-left: 0px">
                        <asp:Label ID="lblTotal_RecAgReqQtyPer" runat="server"></asp:Label>
                    </div>
                </FooterTemplate>
            </telerik:GridTemplateColumn>

            <telerik:GridTemplateColumn AllowFiltering="false">
                <HeaderTemplate>
                    <table style="width: 90px">
                        <tr>
                            <td colspan="2" style="text-align: center"><b>Consumed</b></td>
                        </tr>
                        <tr>
                            <td colspan="2"></td>
                        </tr>
                        <tr>
                            <td style="width: 40px; text-align: left; float: right; padding-left: 15px">Qty</td>
                            <td style="width: 50px; text-align: right; padding-left: 8px">Amt</td>

                        </tr>
                    </table>
                </HeaderTemplate>
                <ItemTemplate>
                    <div style="width: 40px; text-align: right; float: left; padding-right: 0px">
                        <asp:LinkButton ID="lblIssueQty" runat="server" Text='<%#Eval("Issue_Qty") %>' CommandName="lblIssueQty"></asp:LinkButton>
                        <%-- <asp:Label ID="lblIssueQty" runat="server" Text='<%#Eval("Issue_Qty") %>'></asp:Label>--%>
                    </div>
                    <div style="width: 50px; text-align: right; float: right; padding-right: 0px">
                        <asp:Label ID="lblConAmount" runat="server" Text='<%#Eval("ConsumedAmount") %>'></asp:Label>
                    </div>

                </ItemTemplate>
                <FooterTemplate>
                    <div style="width: 40px; text-align: right; float: left; padding-right: 0px">
                        <asp:Label ID="lblTotal_Con_Qty" runat="server"></asp:Label>
                    </div>
                    <div style="width: 50px; text-align: right; float: right; padding-right: 0px">
                        <asp:Label ID="lblConTotalAmount" runat="server"></asp:Label>
                    </div>

                </FooterTemplate>
                <ItemStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                <FooterStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
            </telerik:GridTemplateColumn>
            <telerik:GridTemplateColumn AllowFiltering="false">
                <HeaderTemplate>
                    <table style="width: 70px">
                        <tr>
                            <td colspan="2" style="text-align: center"><b>Stock Transfer</b></td>
                        </tr>
                        <tr>
                            <td colspan="2"></td>
                        </tr>
                        <tr>
                            <td style="width: 30px; text-align: left; padding-left: 8px">Qty</td>
                            <td style="width: 40px; text-align: right; padding-left: 2px">Amt</td>

                        </tr>
                    </table>
                </HeaderTemplate>
                <ItemTemplate>
                    <div style="width: 30px; text-align: right; float: left; padding-right: 0px">
                        <asp:Label ID="lblTransferQty" runat="server" Text='<%#Eval("Transfer_Qty") %>'></asp:Label>
                        <asp:LinkButton ID="lnkbtnInStockTransferQty" runat="server" Text='<%#Eval("Transfer_Qty") %>' OnClick="lnkbtnInStockTransferQty_Click" Visible="true"> </asp:LinkButton>
                    </div>
                    <div style="width: 30px; text-align: right; float: right; padding-right: 2px">
                        <asp:Label ID="lblTransferAmt" runat="server" Text='<%#Eval("GRN_Stock_QTY") %>'></asp:Label>
                    </div>

                </ItemTemplate>
                <FooterTemplate>

                    <div style="width: 30px; text-align: right; float: left; padding-right: 0px">
                        <asp:Label ID="lblTotal_TransferQty" runat="server"></asp:Label>
                        
                    </div>
                    <div style="width: 30px; text-align: right; float: right; padding-right: 2px">
                        <asp:Label ID="lblTotal_TransferAmt" runat="server"></asp:Label>
                    </div>
                </FooterTemplate>
                <ItemStyle HorizontalAlign="Right" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                <FooterStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
            </telerik:GridTemplateColumn>
            <telerik:GridTemplateColumn AllowFiltering="false">
                <HeaderTemplate>
                    <table style="width: 120px">
                        <tr>
                            <td colspan="3" style="text-align: center"><b>Left Over</b></td>
                        </tr>
                        <tr>
                            <td colspan="3"></td>
                        </tr>
                        <tr>
                            <td style="width: 40px; padding-left: 10px">Qty</td>
                            <td style="width: 30px; padding-left: 5px">%</td>
                            <td style="width: 50px; float: right">Amt</td>
                        </tr>
                    </table>
                </HeaderTemplate>
                <ItemTemplate>
                    <div style="width: 40px; text-align: right; float: left;">
                        <asp:Label ID="lblInStockQty" runat="server" Text='<%#Eval("Qty_In_Stock") %>' Visible="false"></asp:Label>
                        <asp:LinkButton ID="lnkbtnInStockQty" runat="server" Text='<%#Eval("Qty_In_Stock") %>' OnClick="lnkbtnInStockQty_Click" Visible="true"> </asp:LinkButton>
                    </div>
                    <div style="width: 30px; text-align: right; float: left; padding-right: 0px">
                        <asp:Label ID="LablblInStockQtyPerel1" runat="server" Text='<%#Eval("Qty_In_StockPer") %>'></asp:Label>
                    </div>
                    <div style="width: 40px; text-align: right; float: right; padding-right: 0px">
                        <asp:Label ID="lblInStockAmount" runat="server" Text='<%#Eval("InStockAmt") %>'></asp:Label>
                    </div>
                </ItemTemplate>
                <FooterTemplate>
                    <div style="width: 40px; text-align: right; float: left;">
                        <asp:Label ID="LblLeftOverQty" runat="server"></asp:Label>
                    </div>
                    <div style="width: 30px; text-align: right; float: left;">
                    </div>
                    <div style="width: 40px; text-align: right; float: right; padding-right: 0px">
                        <asp:Label ID="lblInStockTotalAmount" runat="server"></asp:Label>
                    </div>
                </FooterTemplate>
                <ItemStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Right" />
                <FooterStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
            </telerik:GridTemplateColumn>
            <telerik:GridTemplateColumn HeaderText="Dead Stock" AllowFiltering="false" Visible="false">
                <ItemTemplate>
                    <asp:TextBox ID="txtDeadLock" runat="server" Width="20px" CssClass="input-box-new"></asp:TextBox>
                    <asp:FilteredTextBoxExtender ID="ft_txtDeadLock" runat="server" FilterType="Numbers" TargetControlID="txtDeadLock"></asp:FilteredTextBoxExtender>
                </ItemTemplate>
                <ItemStyle HorizontalAlign="Center" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                <FooterStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
            </telerik:GridTemplateColumn>

            <telerik:GridTemplateColumn AllowFiltering="false" Visible="false">
                <HeaderTemplate>
                    Reuseable
                </HeaderTemplate>
                <ItemTemplate>
                    <%-- <table>
                        <tr>
                            <td>

                                 <asp:TextBox ID="txtReuseable" runat="server" Width="20px" CssClass="input-box-new" OnClientClick="ShowStyles(1);"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="ft_txtReuseable" runat="server" FilterType="Numbers" TargetControlID="txtReuseable"></asp:FilteredTextBoxExtender> 

                            </td>
                            <td style="align-content: center">--%>
                    <asp:ImageButton ID="imgbtn_OpenPopup" runat="server" ImageUrl="~/images/AddImange.jpg" Width="20px" Height="20px" />
                    <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server" BackgroundCssClass="modalBackground" PopupControlID="PanelPopup" TargetControlID="imgbtn_OpenPopup" CancelControlID="btn_ClosePopup"></asp:ModalPopupExtender>

                    <asp:Panel ID="PanelPopup" runat="server" CssClass="modalPopup">
                        <br />
              <%--          <center> 
                            <asp:UpdateProgress ID="UpdateProgress1"
                              AssociatedUpdatePanelID="UpdatePanel1" runat="server" DynamicLayout="true">
                            <ProgressTemplate>           
             <div style="position: fixed; text-align: center; height: 100%; width: 100%; top: 40%; right: 0; left: 0; z-index: 9999999;">
           
                <img src="../images/updateProgress.gif"  width="20px" height="20px"/> 
                 </div>        
        </ProgressTemplate>

    </asp:UpdateProgress></center>--%>
                        <br />


                        <asp:UpdatePanel ID="UpdatePanel1" runat="server" OnUnload="UpdatePanel_Unload">
                            <ContentTemplate>
                                <table>
                                    <tr>
                                        <td></td>
                                        <td></td>
                                        <td></td>
                                        <td></td>
                                    </tr>
                                    <tr>
                                        <td>Issue Qty : 
                                                        <asp:TextBox ID="txtIssueQty" runat="server" Width="20px" CssClass="input-box-new" OnClientClick="ShowStyles(1);"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="ft_txtIssueQty" runat="server" FilterType="Numbers" TargetControlID="txtIssueQty"></asp:FilteredTextBoxExtender>
                                        </td>
                                        <td>Party Name : 
                                                <asp:DropDownList ID="ddPartyName" runat="server" Width="130px" CssClass="input-box-new">
                                                    <asp:ListItem Text="- Select -" Value="0" Selected="True"></asp:ListItem>
                                                </asp:DropDownList>


                                        </td>
                                        <td></td>
                                        <td></td>
                                    </tr>
                                    <tr>
                                        <td></td>
                                        <td></td>
                                        <td></td>
                                        <td></td>
                                    </tr>
                                    <tr>
                                        <td>Left Over : 
                                                        <asp:TextBox ID="txtReuseable" runat="server" Width="20px" CssClass="input-box-new" OnClientClick="ShowStyles(1);"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="ft_txtReuseable" runat="server" FilterType="Numbers" TargetControlID="txtReuseable"></asp:FilteredTextBoxExtender>

                                        </td>


                                        <td>Buyer :
                                            <asp:DropDownList ID="ddBuyer" runat="server" Width="160px" CssClass="input-box-new" AutoPostBack="true" OnSelectedIndexChanged="ddBuyer_SelectedIndexChanged">
                                                <asp:ListItem Text="- Select -" Value="0" Selected="True"></asp:ListItem>
                                            </asp:DropDownList>

                                        </td>
                                        <td>Style :
                                            <asp:DropDownList ID="ddStyle" runat="server" Width="120px" CssClass="input-box-new" AutoPostBack="true" OnSelectedIndexChanged="ddStyle_SelectedIndexChanged">
                                                <asp:ListItem Text="- Select -" Value="0" Selected="True"></asp:ListItem>
                                            </asp:DropDownList>

                                        </td>
                                        <td>Key Number :
                                            <asp:DropDownList ID="ddKeyNumber" runat="server" Width="90px" CssClass="input-box-new">
                                                <asp:ListItem Text="- Select -" Value="0" Selected="True"></asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                    </tr>
                                </table>
                            </ContentTemplate>
                            <Triggers>
                            </Triggers>
                        </asp:UpdatePanel>
                        <br />
                        <br />
                        <center>  <asp:Button ID="btn_ClosePopup" runat="server" Text="Ok" CssClass="yes" /> </center>
                    </asp:Panel>
                    <%-- </td>
                        </tr>
                    </table>--%>
                </ItemTemplate>
                <ItemStyle HorizontalAlign="Center" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" Width="50px" />
                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" Width="50px" HorizontalAlign="Center" />
                <FooterStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" Width="50px" />
            </telerik:GridTemplateColumn>
        </Columns>
        <PagerStyle Mode="NextPrevAndNumeric"></PagerStyle>
        <HeaderStyle Font-Bold="true" VerticalAlign="Middle" HorizontalAlign="Left" />
        <ItemStyle VerticalAlign="Middle" HorizontalAlign="Right" />
    </MasterTableView>
    <GroupingSettings CaseSensitive="False" />
    <ClientSettings>
        <Selecting AllowRowSelect="false" />
    </ClientSettings>
    <FilterMenu EnableTheming="True" Skin="Telerik">
        <CollapseAnimation Duration="200" Type="OutQuint" />
    </FilterMenu>

    <HeaderContextMenu Skin="Office2007" EnableTheming="True">
        <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
    </HeaderContextMenu>
</telerik:RadGrid>




<asp:HiddenField ID="HStFabAccSumary" runat="server" />

<asp:HiddenField ID="HMaterialInventory" runat="server" />



