<%@ Control Language="C#" AutoEventWireup="true" Inherits="ExportOrder_Report_FabricFinalAvgDetail_FabricFinalAvgDet_UC" CodeBehind="FabricFinalAvgDet.ascx.cs" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>


<style type="text/css">
    .auto-st {
        font-size: small;
        font-weight: 700;
    }
</style>
<style type="text/css">
    .modalBackGround {
        background-color: gray;
        filter: alpha(opacity=50);
        opacity: 0.7;
    }

    .BorderStyle {
        background-color: #FFFFFF;
        border: 3px solid #0DA9D0;
        border-radius: 12px;
        padding: 0;
    }
</style>
<style>
    .textbox {
        background-image: url(images/bg.png);
        border: 1px solid #6297BC;
        width: 30px;
        text-align: center;
        tab-size: 4px;
        color: #6297BC;
        height: 13px;
    }

    .lblTot {
        font-weight: bold;
        font-family: Calibri;
        font-size: 13px;
        width: 50px;
    }

    .ordername {
        font-size: 18px;
        font-family: Calibri;
        font-weight: bold;
    }

    .tdmain {
        width: 400px;
    }

    .text {
        font-size: 11px;
        font-family: Calibri;
        text-align: left;
        padding-left: 2px;
        height: 15px;
        border-radius: 4px;
        box-shadow: 1px 1px 5px #CCC;
        border: 1px solid #CCC;
    }

    .td {
        font-size: 14px;
        font-family: Calibri;
        width: 120px;
    }


    .auto-style3 {
        width: 60px;
    }

    .auto-style4 {
        font-size: 14px;
        font-family: Calibri;
        width: 60px;
    }

    .display {
        display: normal;
    }

    .hide {
        display: none;
    }


    .LineNo {
        font-size: 13px;
        font-family: Verdana;
        font-weight: bold;
    }

    .tdButton {
        font-size: 13px;
        font-family: Verdana;
    }

    .B_DropDown {
        height: 20px;
        font-size: 11px;
        font-family: Calibri;
        text-align: left;
        padding-left: 1px;
        border-radius: 3px;
        box-shadow: 1px 1px 5px #CCC;
        border: 1px solid #CCC;
        padding-bottom: 4px;
    }

    .Label {
        font-size: 20px;
        font-family: Calibri;
        font-weight: bold;
        text-decoration: underline;
    }


    .textbox2 {
        background-image: url(images/bg.png);
        border: 1px solid #faab09;
        width: 30px;
        text-align: center;
        tab-size: 4px;
        color: #6297BC;
        height: 13px;
    }

    .TrStyle {
        border-bottom-style: solid;
        border-width: thin;
        border-bottom-color: #D08AD9;
    }

    .tdcomman {
        font-size: 14px;
        font-family: Calibri;
    }

    .text {
        font-size: 11px;
        font-family: Calibri;
        text-align: right;
        padding-left: 2px;
        height: 15px;
        border-radius: 4px;
        box-shadow: 1px 1px 5px #CCC;
        border: 1px solid #CCC;
    }
</style>
<script language="JavaScript" type="text/javascript">
    function validatePP() {
        var masterTable = $find("<%=grd_ProductionAvg.ClientID%>").get_masterTableView();
        var count = masterTable.get_dataItems().length;
        var txtPrdAvg;
        var ddl_CutUom;
        var lblWidth;
        var txtWastage;
        var item;
        var ddl_Palla;
        var Cutting_Avg;
        var txtCplWastage;
        var lblPurchaseUnit;

        //var cut_avg = parseFloat(lbl_S1.innerHTML);
        //var final_avg = parseFloat(txt_CurrentQty1.value);
        for (var i = 0; i < count; i++) {
            item = masterTable.get_dataItems()[i];

            ddl_CutUom = item.findElement("ddl_CutUom");
            lblWidth = item.findElement("lblWidth");
            txtPrdAvg = item.findElement("txtFinalAvg");
            txtWastage = item.findElement("txtWastage");
            ddl_Palla = item.findElement("ddl_Palla");
            txtCplWastage = item.findElement("txt_cplWastage");
            Cutting_Avg = item.findElement("lbl_RevisedCutAvg");  //Cutting Avg.
            lblPurchaseUnit = item.findElement("lblPurchaseUnit");   //Purchase Unit

            if (lblPurchaseUnit.innerHTML == "KGS") {

            }
            else {
                if (lblWidth.value == "0" || lblWidth.value.trim() == "") {
                    alert('Please Enter Width');
                    lblWidth.focus();
                    return false;
                }

            }
            if (ddl_CutUom.value == "0") {
                alert('Please Select Cut. UOM');
                ddl_CutUom.focus();
                return false;
            }
            if (txtPrdAvg.value == "0" || txtPrdAvg.value.trim() == "") {
                alert('Please Enter Production Avg.');
                txtPrdAvg.focus();
                return false;
            }

            if (txtPrdAvg.value.trim() != "" & ddl_Palla.value == "0") {
                var cut_avg = parseFloat(Cutting_Avg.innerHTML);
                var per = cut_avg - ((cut_avg * 25) / 100);
                var perGreater = cut_avg + ((cut_avg * 25) / 100);

                if (txtPrdAvg.value > per) {

                }
                else {
                //    alert('Final Avg.(' + txtPrdAvg.value + ') Is Less Than 25% Of Cutting Avg.(' + cut_avg + ') ');
                  //  txtPrdAvg.focus();
                 //   return false;
                }
                if (txtPrdAvg.value < perGreater) {

                }
                else {

                  //  alert('Final Avg.(' + txtPrdAvg.value + ') Is Greater Than 25% Of Cutting Avg.(' + cut_avg + ') ');
                //    txtPrdAvg.focus();
                //    return false;
                }

            }

            //if (txtWastage.value.trim() == "0" || txtWastage.value.trim() == "") {
            //    alert('Please Enter Layer Wastage Upto 20%');
            //    txtWastage.focus();
            //    return false;
            //}

            if (txtWastage.value.trim() > 20) {
                alert(' Layer Wastage Can Not Be Greater Than 20 %.');
                txtWastage.value = "0";
                txtWastage.focus();
                return false;
            }
            //if (txtCplWastage.value.trim() =="0" || txtCplWastage.value.trim() =="")
            //{
            //    alert("Please Enter CPL Wastage Upto 20%");
            //    txtCplWastage.focus();
            //    return false;
            //}
            if (txtCplWastage.value.trim() < 0) {
                alert("CPL Wastage Can Be Less Than Zero");
                txtCplWastage.focus();
                return false;
            }
            if (txtCplWastage.value.trim() > 20) {
                alert("CPL Wastage Can Not Be Greater Than 20% .");
                txtCplWastage.value = "0";
                txtCplWastage.focus();
                return false;
            }

        }
    }
</script>
<table style="width: 500px">
    <tr>
        <td colspan="4">
            <asp:HiddenField ID="HFabric" runat="server" />
            <asp:HiddenField ID="HPrint" runat="server" />
            <asp:HiddenField ID="Hcolor" runat="server" />
            <asp:HiddenField ID="HQuality" runat="server" />

            <telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="GvFabFinalDet" runat="server" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray"
                Skin="Office2007" GridLines="None" AutoGenerateColumns="False" AllowSorting="false" AllowPaging="false" PageSize="10"
                ShowFooter="true" AllowAutomaticUpdates="True" Style="margin-bottom: 0px; margin-left: 0px" AllowFilteringByColumn="False" Width="1100px">

                <MasterTableView CommandItemDisplay="None" AutoGenerateColumns="False" GroupLoadMode="Server" PagerStyle-Mode="NextPrevAndNumeric"
                    PagerStyle-Position="Bottom" AllowMultiColumnSorting="true">
                    <RowIndicatorColumn>
                        <HeaderStyle Width="20px"></HeaderStyle>
                    </RowIndicatorColumn>
                    <ExpandCollapseColumn>
                        <HeaderStyle Width="20px"></HeaderStyle>
                    </ExpandCollapseColumn>

                    <FooterStyle BackColor="#666666" ForeColor="White" />

                    <Columns>

                        
                        <telerik:GridTemplateColumn AllowFiltering="false" HeaderText="Premises">
                            <FooterStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="50px"></FooterStyle>
                            <HeaderStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="50px"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></ItemStyle>

                            <ItemTemplate>
                                <asp:LinkButton ID="LblPremises" runat="server" Text='<%#Eval("CompCode") %>' OnClick="LblChallanNo_Click"></asp:LinkButton>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>

                        <telerik:GridTemplateColumn AllowFiltering="false" HeaderText="Challan No">
                            <FooterStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="100px"></FooterStyle>
                            <HeaderStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="100px"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></ItemStyle>

                            <ItemTemplate>
                                <asp:LinkButton ID="LblChallanNo" runat="server" Text='<%#Eval("Ch_ord_no") %>' OnClick="LblChallanNo_Click"></asp:LinkButton>
                            </ItemTemplate>

                        </telerik:GridTemplateColumn>

                        <telerik:GridTemplateColumn AllowFiltering="false" HeaderText="Challan Date">
                            <FooterStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></FooterStyle>
                            <HeaderStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px" HorizontalAlign="Center"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="LblChallanDt" runat="server" Text='<%#Eval("Ch_Ord_Dt") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>

                        <telerik:GridTemplateColumn AllowFiltering="false" HeaderText="Color">
                            <FooterStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="80px"></FooterStyle>
                            <HeaderStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="80px"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="LblColor" runat="server" Text='<%#Eval("Color") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>

                        <telerik:GridTemplateColumn AllowFiltering="false" HeaderText="Print">
                            <FooterStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="80px"></FooterStyle>
                            <HeaderStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="80px"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></ItemStyle>

                            <ItemTemplate>
                                <asp:Label ID="lblFabIssue" runat="server" Text='<%#Eval("Print") %>'></asp:Label>
                            </ItemTemplate>
                            <FooterTemplate>
                                <asp:Label ID="lblTotal_Bal_Qty_Rec1" runat="server"></asp:Label>
                            </FooterTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn AllowFiltering="false" HeaderText="Qty">
                            <FooterStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></FooterStyle>
                            <HeaderStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Right" BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></ItemStyle>

                            <ItemTemplate>
                               <%-- <asp:Label ID="lblQty" runat="server" Text='<%# Gr.ConvertToFloat(Eval("Qty").ToString(),1) %>'></asp:Label> OnClick="lblQty_Click" --%>

                                <asp:LinkButton ID="lblQty" runat="server" Text='<%# Gr.ConvertToFloat(Eval("Qty").ToString(),1) %>' ></asp:LinkButton>

                            </ItemTemplate>
                            <FooterTemplate>
                                <asp:Label ID="lblTotal_Bal_Qty_Rec" runat="server"></asp:Label>
                            </FooterTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn AllowFiltering="false" HeaderText="Final Avg">
                            <FooterStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></FooterStyle>
                            <HeaderStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Right" BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></ItemStyle>

                            <ItemTemplate>
                                <asp:Label ID="lblBal_Qty_Rec" runat="server" Text='<%# Gr.ConvertToFloat(Eval("Final_Avg").ToString(),2) %>'></asp:Label>
                            </ItemTemplate>
                            <FooterTemplate>
                                <%-- <asp:Label ID="lblTotal_Bal_Qty_Rec2" runat="server"></asp:Label>--%>
                                <asp:Label ID="lblMeanAvg" runat="server" Text="" CssClass="auto-st"></asp:Label>
                            </FooterTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn AllowFiltering="false" HeaderText="Fabric Qty">
                            <FooterStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></FooterStyle>
                            <HeaderStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px" HorizontalAlign="Center"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Right" BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></ItemStyle>

                            <ItemTemplate>
                                <asp:Label ID="lblQtyAvg" runat="server" Text='<%# Gr.ConvertToFloat(Eval("QtyAvg").ToString(),1)   %>'></asp:Label>
                            </ItemTemplate>
                            <FooterTemplate>
                                <asp:Label ID="lblTotalQtyAvg" runat="server"></asp:Label>
                            </FooterTemplate>
                        </telerik:GridTemplateColumn>

                        <telerik:GridTemplateColumn AllowFiltering="false" HeaderText="CPL Wastage %">
                            <FooterStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="20px"></FooterStyle>
                            <HeaderStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="20px" HorizontalAlign="Center"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Right" BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="20px"></ItemStyle>

                            <ItemTemplate>
                                <asp:Label ID="lblCPl_Wastage" runat="server" Text='<%#  Gr.ConvertToFloat(Eval("CPl_Wastage").ToString(),1) %>' Width="20px"></asp:Label>
                            </ItemTemplate>
                            <FooterTemplate>
                                <asp:Label ID="LblMinCPL" runat="server" Text="" CssClass="auto-st"></asp:Label>
                            </FooterTemplate>

                        </telerik:GridTemplateColumn>

                        <telerik:GridTemplateColumn AllowFiltering="false" HeaderText="CPL Qty">
                            <FooterStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="30px"></FooterStyle>
                            <HeaderStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="30px" HorizontalAlign="Center"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Right" BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="20px"></ItemStyle>

                            <ItemTemplate>
                                <asp:Label ID="lblCPl_Qty" runat="server" Text='<%# Gr.ConvertToFloat(Eval("CPLQty").ToString(),1) %>' Width="30px"></asp:Label>
                                <asp:HiddenField ID="hidkeyNo" runat="server" Value='<%#Eval("keyNo") %>' />
                            </ItemTemplate>
                            <FooterTemplate>
                                <asp:Label ID="lblTotalCPl_Qty" runat="server" Width="30px"></asp:Label>

                            </FooterTemplate>
                        </telerik:GridTemplateColumn>



                        <telerik:GridTemplateColumn AllowFiltering="false" HeaderText="Layer Wastage %">
                            <FooterStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="20px"></FooterStyle>
                            <HeaderStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="20px" HorizontalAlign="Center"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Right" BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="20px"></ItemStyle>

                            <ItemTemplate>
                                <asp:Label ID="lblWastage" runat="server" Text='<%# Eval("Cut_Wastage") %>' Width="20px"></asp:Label>
                            </ItemTemplate>
                            <FooterTemplate>
                                <asp:Label ID="LblMinWastage" runat="server" Text="" CssClass="auto-st"></asp:Label>
                            </FooterTemplate>

                        </telerik:GridTemplateColumn>

                        <telerik:GridTemplateColumn AllowFiltering="false" HeaderText="Wastage Qty">
                            <FooterStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="40px"></FooterStyle>
                            <HeaderStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="40px" HorizontalAlign="Center"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Right" BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="40px"></ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lblWastage_oth" runat="server" Text='<%# Gr.ConvertToFloat(Eval("WastageQty").ToString(),1) %>' Width="40px"></asp:Label>
                            </ItemTemplate>
                            <FooterTemplate>
                                <asp:Label ID="lblTotalWastage" runat="server"></asp:Label>
                            </FooterTemplate>
                        </telerik:GridTemplateColumn>

                        <telerik:GridTemplateColumn AllowFiltering="false" HeaderText="Fabric with wastage Qty">
                            <FooterStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="20px"></FooterStyle>
                            <HeaderStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="20px"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Right" BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="40px"></ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lblWastage2" runat="server" Text='<%# Gr.ConvertToFloat(Eval("FabricQtyWithWastage").ToString(),1) %>' Width="60px"></asp:Label>
                            </ItemTemplate>
                            <FooterTemplate>
                                <asp:Label ID="lblTotalFabWastage" runat="server"></asp:Label>
                            </FooterTemplate>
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

        </td>
    </tr>



    <%--    <tr>
        <td style="width: 300px">&nbsp;</td>
        <td style="width: 300px">&nbsp;</td>
   
        
        <td style="text-align: right; width: 300px"><span class="auto-st">&nbsp;</span><asp:Label ID="Label2" runat="server" Text="Mean Avg. without wastage :-" CssClass="auto-st"></asp:Label>
            <span class="auto-st">&nbsp;</span></td>

        <td style="text-align: right; padding-right:5px"><span class="auto-st">&nbsp;</span>
        </td>
    </tr>

    <tr>
        <td style="width: 300px">&nbsp;</td>
        <td style="width: 500px">&nbsp;</td>
       
        
        <td style="text-align: right"><span class="auto-st">&nbsp;</span><asp:Label ID="LblMinCPLText" runat="server" Text="Mean CPL :-" CssClass="auto-st"></asp:Label>
            <span class="auto-st">&nbsp;</span></td>

        <td style="text-align: right; padding-right:5px"><span class="auto-st">&nbsp;</span>
        </td>
    </tr>

    <tr>
        <td style="width: 300px">&nbsp;</td>
        <td style="width: 300px">&nbsp;</td>
 
      
        <td style="text-align: right"><span class="auto-st">&nbsp;</span><asp:Label ID="Label1" runat="server" Text="Mean Wastage % :-" CssClass="auto-st"></asp:Label>
            <span class="auto-st">&nbsp;</span></td>

        <td style="text-align: right; padding-right:5px"><span class="auto-st">&nbsp;</span>
        </td>
    </tr>--%>
</table>


<%--AfterPP Grid--%>
<table>
    <tr>
        <td>
            <asp:Button ID="TargetButton" runat="server" Style="display: none" />
            <%--<asp:ModalPopupExtender ID="ShowUserInfoModalPopUp" runat="server" BackgroundCssClass="modalBackGround" PopupControlID="pnlmain" BehaviorID="ShowUserInfoModalPopUp" DropShadow="true" TargetControlID="TargetButton" RepositionMode="RepositionOnWindowResizeAndScroll"  Y="25">
            </asp:ModalPopupExtender>--%>
            <asp:ModalPopupExtender ID="ShowUserInfoModalPopUp" runat="server" BackgroundCssClass="modalBackGround" PopupControlID="pnlmain" BehaviorID="ShowUserInfoModalPopUp" DropShadow="true" TargetControlID="TargetButton" RepositionMode="RepositionOnWindowResizeAndScroll" Y="25"></asp:ModalPopupExtender>
            <asp:Panel ID="pnlmain" runat="server" CssClass="hide" BackColor="WhiteSmoke">
                <table width="100%">
                    <tr>
                        <td align="right">
                            <table>
                                <tr>
                                    <td>
                                          <asp:CheckBox ID="ChkCloseAvg" runat="server" Text="Confirm Avg." />
                                        <asp:CheckBox ID="ChkExfectinAll" runat="server" Checked="true" Text="Effect in All" />
                                    </td>

                                    <td>
                                        <asp:Button ID="btnFinalSave" runat="server" CssClass="tdButton" Text="Save & Exit" OnClientClick=" return validatePP()" OnClick="btnFinalSave_Click" /></td>
                                    <td>    <a href="#" id="Cancel" onclick="$find('ShowUserInfoModalPopUp').hide(); return false;">Exit</a></td>
                                </tr>
                            </table>

                        </td>

                    </tr>
                </table>

                <asp:Panel ID="UserInfoPanel" runat="server" ScrollBars="Auto" Height="600px" CssClass="BorderStyle">

                    <%--  <asp:UpdatePanel ID="UserInfoUpdatePanel" runat="server" UpdateMode="Conditional">
                <ContentTemplate>--%>
                    <%--<uc1:Production_Avg runat="server" ID="Production_Avg" Visible="false" />--%>

                    <table>
                        <tr>
                            <td>
                                <table style="width: 1000px">
                                    <tr>
                                        <td style="width: 333px" class="Label">Final Avg. (After Cutting)</td>
                                        <td style="width: 333px"></td>
                                        <td style="width: 334px; font-family: Calibri; font-size: 13px; color: red;">Don't Include Wastage In Cut Avg.</td>
                                    </tr>
                                </table>
                            </td>

                            <%--<td class="Label">Final Avg. (After Cutting)
                            </td>
                             <td   style="font-family:Calibri; font-size:11px; color:red; ">Don't Include Wastage In Cut Avg.</td>--%>

                        </tr>
                        <tr>
                            <td>
                                <asp:ListBox ID="lstStyle_fabId_y" runat="server" Visible="false"></asp:ListBox>
                                <asp:ListBox ID="lstStyle_fabId_N" runat="server" Visible="false"></asp:ListBox>
                                <asp:Label ID="lbltimecheck" runat="server" Visible="false"></asp:Label>
                                <telerik:RadGrid ID="grd_ProductionAvg" runat="server" Skin="Office2007" Height="600px" AutoGenerateColumns="false" OnItemDataBound="grd_ProductionAvg_ItemDataBound">
                                    <MasterTableView>
                                        <Columns>
                                            <telerik:GridTemplateColumn HeaderText="Fabric">
                                                <HeaderStyle Width="30px" Font-Bold="true" />
                                                <ItemStyle Width="30px" />
                                                <ItemTemplate>
                                                    <asp:Label ID="lblkeyNoFF" runat="server" Visible="false" Text='<%#Eval("Key_number") %>'></asp:Label>
                                                    <asp:Label ID="lblFabric" runat="server" Text='<%#Eval("fabricName") %>'></asp:Label>
                                                    <asp:Label ID="lblfabid" runat="server" Text='<%#Eval("Fabric") %>' Visible="false"></asp:Label>
                                                    <asp:Label ID="lblStyleId" runat="server" Text='<%#Eval("StyleId") %>' Visible="false"></asp:Label>
                                                    <asp:Label ID="lblStyle_Fab_ID" runat="server" Text='<%#Eval("Style_Fab_ID") %>' Visible="false"></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="Print">
                                                <HeaderStyle Width="30px" Font-Bold="true" />
                                                <ItemStyle Width="30px" />
                                                <ItemTemplate>
                                                    <asp:Label ID="lblPrint" runat="server" Text='<%#Eval("printName") %>'></asp:Label>
                                                    <asp:Label ID="lblprintid" runat="server" Text='<%#Eval("print") %>' Visible="false"></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="Colour">
                                                <HeaderStyle Width="30px" Font-Bold="true" />
                                                <ItemStyle Width="30px" />
                                                <ItemTemplate>
                                                    <asp:Label ID="lblcolour" runat="server" Text='<%#Eval("colourName") %>'></asp:Label>
                                                    <asp:Label ID="lblcolourid" runat="server" Text='<%#Eval("Colour") %>' Visible="false"></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="Quality">
                                                <HeaderStyle Width="30px" Font-Bold="true" />
                                                <ItemStyle Width="30px" />
                                                <ItemTemplate>
                                                    <asp:Label ID="lblQuality" runat="server" Text='<%#Eval("qualityName") %>'></asp:Label>
                                                    <asp:Label ID="lblqualityId" runat="server" Text='<%#Eval("QUALITY") %>' Visible="false"></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="Cuttable Width">
                                                <HeaderStyle Width="20px" Font-Bold="true" />
                                                <ItemStyle Width="20px" />
                                                <ItemTemplate>
                                                    <asp:Label ID="lblcwidth" runat="server" Text='<%#Eval("width") %>'></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="Fabric Type">
                                                <HeaderStyle Width="30px" Font-Bold="true" />
                                                <ItemStyle Width="30px" />
                                                <ItemTemplate>
                                                    <asp:Label ID="lblFtype" runat="server" Text='<%#Eval("Fabric_type") %>'></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="Processed Fabric">
                                                <HeaderStyle Width="30px" Font-Bold="true" />
                                                <ItemStyle Width="30px" />
                                                <ItemTemplate>
                                                    <asp:Label ID="lblProcessFabric" runat="server" Text='<%#Eval("Fab_Acc_Process") %>'></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="Purchase Type">
                                                <HeaderStyle Width="30px" Font-Bold="true" />
                                                <ItemStyle Width="30px" />
                                                <ItemTemplate>
                                                    <asp:Label ID="lblPurchaseType" runat="server" Text='<%#Eval("purchase_TypeName") %>'></asp:Label>
                                                    <asp:Label ID="lblpid" runat="server" Text='<%#Eval("Purchase_type") %>' Visible="false"></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="Cons Unit">
                                                <HeaderStyle Width="50px" Font-Bold="true" />
                                                <ItemStyle Width="30px" />
                                                <ItemTemplate>
                                                    <asp:Label ID="lblconsUnit" runat="server" Text='<%#Eval("iunitName") %>'></asp:Label>
                                                    <asp:Label ID="lblunitId" runat="server" Text='<%#Eval("iunit") %>' Visible="false"></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="Purchase Unit">
                                                <HeaderStyle Width="30px" Font-Bold="true" />
                                                <ItemStyle Width="30px" />
                                                <ItemTemplate>
                                                    <asp:Label ID="lblPurchaseUnit" runat="server" Text='<%#Eval("punitName") %>'></asp:Label>
                                                    <asp:Label ID="lblpunitid" runat="server" Text='<%#Eval("Punit") %>' Visible="false"></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="Width">
                                                <HeaderStyle Width="40px" Font-Bold="true" />
                                                <ItemStyle Width="20px" />
                                                <ItemTemplate>
                                                    <asp:Label ID="lblPP_Width" runat="server" Text='<%#Eval("PP_Width") %>' Visible="false"></asp:Label>
                                                    <asp:TextBox ID="lblWidth" runat="server" Text='<%#Eval("FA_Width") %>' CssClass="text" Width="40px" onkeypress="return restrictInput(this, event, integerOnly);" MaxLength="4" ></asp:TextBox>
                                                    <asp:Label ID="lblcutuom" runat="server" Text='<%#Eval("Final_UOM") %>' Visible="false"></asp:Label>
                                                    <asp:Label ID="lbluom" runat="server" Text='<%#Eval("UOM") %>' Visible="false"></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="Cut. UOM">
                                                <HeaderStyle Width="60px" Font-Bold="true" />
                                                <ItemStyle Width="30px" />
                                                <ItemTemplate>
                                                    <asp:DropDownList ID="ddl_CutUom" runat="server" CssClass="B_DropDown" >
                                                        <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>
                                                        <asp:ListItem Text="KGS" Value="5"></asp:ListItem>
                                                        
                                                        <asp:ListItem Text="MTR" Value="2"></asp:ListItem>
                                                        <asp:ListItem Text="YRD" Value="14"></asp:ListItem>
                                                        <asp:ListItem Text="PCS" Value="6"></asp:ListItem>
                                                    </asp:DropDownList>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="Cut Type">
                                                <HeaderStyle Width="60px" Font-Bold="true" />
                                                <ItemStyle Width="30px" />
                                                <ItemTemplate>
                                                    <asp:DropDownList ID="ddl_Palla" runat="server" CssClass="B_DropDown" Enabled="false">

                                                        <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>
                                                        <asp:ListItem Text="END PALLA" Value="1"></asp:ListItem>
                                                    </asp:DropDownList>
                                                    <asp:Label ID="lblEndPalla" runat="server" Visible="false" Text='<%#Eval("Cut_Type") %>'></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridTemplateColumn HeaderText="Final Avg. (After Cutting)">
                                                <HeaderStyle Font-Bold="true" />
                                                <ItemStyle HorizontalAlign="Right" />

                                                <ItemTemplate>
                                                    <asp:Label ID="lbl_RevisedCutAvg" runat="server" Text='<%#Eval("revised_cutting_avg") %>' CssClass="hide"></asp:Label>
                                                    <asp:Label ID="lblCutAvg" runat="server" Text='<%#Eval("Cutting_Avg") %>' CssClass="hide"></asp:Label>
                                                    <asp:Label ID="lblFinalAvg" runat="server" Text='<%#Eval("Final_Avg") %>' Visible="false"></asp:Label>
                                                    <asp:TextBox ID="txtFinalAvg" runat="server" Text='<%#Eval("Final_Avg") %>' CssClass="text" Width="40px" onkeypress="return restrictInput(this, event, integerOnly);" MaxLength="6"></asp:TextBox>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText=" Layer Wastage (In %)" HeaderStyle-Width="70px">
                                                <HeaderStyle Font-Bold="true" />
                                                <ItemStyle HorizontalAlign="Right" />
                                                <ItemTemplate>
                                                    <asp:Label ID="lblhidvalue" runat="server" CssClass="hide" />
                                                    <asp:Label ID="lbl_wastage" runat="server" Text='<%#Eval("cut_wastage") %>' Visible="false"></asp:Label>
                                                    <asp:TextBox ID="txtWastage" MaxLength="6" runat="server" Text='<%#Eval("cut_wastage") %>' CssClass="text" Width="40px" onkeypress="return restrictInput(this, event, integerOnly);"></asp:TextBox>
                                                </ItemTemplate>

                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText=" CPL Wastage (In %)" HeaderStyle-Width="70px">
                                                <HeaderStyle Font-Bold="true" />
                                                <ItemStyle HorizontalAlign="Right" />
                                                <ItemTemplate>

                                                    <asp:Label ID="lbl_CPLWastage" runat="server" Text='<%#Eval("CPL_wastage") %>' Visible="false"></asp:Label>
                                                    <asp:TextBox ID="txt_cplWastage" MaxLength="6" runat="server" Text='<%#Eval("CPL_wastage") %>' CssClass="text" Width="40px" onkeypress="return restrictInput(this, event, integerOnly);"></asp:TextBox>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                        </Columns>
                                    </MasterTableView>

                                </telerik:RadGrid>
                            </td>
                        </tr>
                    </table>
                    <%--                </ContentTemplate>
            </asp:UpdatePanel>     --%>
                </asp:Panel>

            </asp:Panel>
        </td>
    </tr>
</table>
