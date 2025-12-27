<%@ Control Language="C#" AutoEventWireup="true" Inherits="TandAapproval_Controls_IE_ManPowerCostingUC" Codebehind="IE_ManPowerCosting.ascx.cs" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<link href="../Purchase/css/main.css" rel="stylesheet" />

<link href="../../../windowfiles/dhtmlwindow.css" rel="stylesheet" />
<script src="../../../windowfiles/dhtmlwindow.js" type="text/javascript"></script>
<link href="../../../JS/CommnUserControl/CommonClass.css" rel="stylesheet" />

<script type="text/javascript">

    function printDiv(divID) {
        //Get the HTML of div
        var divElements = document.getElementById(divID).innerHTML;
        //Get the HTML of whole page
        var oldPage = document.body.innerHTML;
        //Reset the page's HTML with div's HTML only
        document.body.innerHTML =
          "<html><head><title></title></head><body>" +
          divElements + "</body>";
        //Print Page

        window.print();
        //Restore orignal HTML
        document.body.innerHTML = oldPage;
    }

    function printDiv2(divID) {
        //Get the HTML of div
        var divElements = document.getElementById(divID).innerHTML;
        //Get the HTML of whole page
        var oldPage = document.body.innerHTML;
        //Reset the page's HTML with div's HTML only
        document.body.innerHTML =
          "<html><head><title></title></head><body>" +
          divElements + "</body>";
        //Print Page

        window.print();
        //Restore orignal HTML
        document.body.innerHTML = oldPage;

    }

    function printpage(Ctrl) {
        var panel = $("#" + Ctrl).html();//.toString().replace('cellpadding="0"', 'cellpadding="2"');

        var printWindow = window.open('', '', 'height=650,width=1200,scrollbars=1');
        printWindow.document.write('<html xmlns="http://www.w3.org/1999/xhtml" moznomarginboxes="" mozdisallowselectionprint=""><head>');
        printWindow.document.write(' <style>  @page    {   size:  auto;      margin: 0mm;  }  @media print {a:after {display: none !important;}}');
        printWindow.document.write('a { text-decoration: none ;color:black   }    a:hover    {        color:white;        text-decoration:none;        cursor:pointer;    }');
        printWindow.document.write('</style>');

        printWindow.document.write('<title>IE Summary Report</title>');
        printWindow.document.write('</head><body>');
        printWindow.document.write(panel);
        printWindow.document.write('</body></html>');

        setTimeout(function () {
            printWindow.print();
        }, 500);
        setTimeout(function () {
            printWindow.close();
        }, 500);

        return false;
    }


</script>
<style type="text/css">
    .divider {
        position: absolute;
        left: 50%;
        top: 10%;
        bottom: 10%;
        border-left: 1px solid white;
    }
</style>

<div>
    <table style="width:100%;">
        <tr>
            <td>
                <span style="float: right">
                    <asp:ImageButton ID="ImageButton2" runat="server" ImageUrl="~/images/printerImage.jpg" Visible="false"
                        Height="25px" Width="25px" OnClientClick="javascript:printpage('Prod_Manpoer');" CssClass="myButtons" /></span>
            </td>
        </tr>
        <tr>
            <td>
                <telerik:RadGrid ID="gv_ManpowerCosting"
                    runat="server" Skin="Office2007" AutoGenerateColumns="False" Visible="false"
                    AllowSorting="True" ShowFooter="True" AllowAutomaticUpdates="True" AllowFilteringByColumn="false"
                    Width="1200px"
                    GroupingEnabled="False" OnItemDataBound="gv_ManpowerCosting_ItemDataBound" OnPreRender="RadGrid1_PreRender" >
                    <HeaderContextMenu EnableTheming="True">
                        <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                    </HeaderContextMenu>
                    <GroupPanel Text="">
                    </GroupPanel>
                    <MasterTableView AutoGenerateColumns="False" GroupsDefaultExpanded="False">

                        <RowIndicatorColumn>
                            <HeaderStyle Width="20px"></HeaderStyle>
                            <ItemStyle Height="18px" />
                        </RowIndicatorColumn>
                        <ExpandCollapseColumn Display="False">
                            <HeaderStyle Width="20px"></HeaderStyle>
                        </ExpandCollapseColumn>
                        <FooterStyle BackColor="Gray" ForeColor="White" Height="10px" />
                        <Columns>

                            <telerik:GridTemplateColumn AutoPostBackOnFilter="true" UniqueName="Date" HeaderText="Date">
                                <HeaderStyle HorizontalAlign="Left" Width="80px" />
                                <ItemStyle HorizontalAlign="Left" Width="80px" />
                                <ItemTemplate>
                                    <asp:Label ID="lbl_Date" runat="server" Text='<%#Eval("PlanDate") %>'></asp:Label>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn AutoPostBackOnFilter="true" UniqueName="PremisesName" HeaderText="Premises">
                                <HeaderStyle HorizontalAlign="Left" Width="66px" />
                                <ItemStyle HorizontalAlign="Left" Width="66px" />
                                <ItemTemplate>
                                    <asp:Label ID="lbl_Premises" runat="server" Text='<%#Eval("PREMISESNAME") + Eval("Shift").ToString()  %>'></asp:Label>
                                    <%-- <asp:Label ID="lbl_Key_Number" runat="server" Text='<%# Eval("Key_Number") %>' Visible="false" />

                    <asp:Label ID="LblStyleNo" runat="server" Text='<%#Eval("StyleNo") %>' Visible="false"></asp:Label>--%>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn AllowFiltering="false">
                                <HeaderStyle Width="130" />
                                <ItemStyle Width="130" HorizontalAlign="Center" />
                                <FooterStyle Width="130" />
                                <HeaderTemplate>
                                    <table>
                                        <tr>
                                            <td colspan="3" style="text-align: center">Cutting</td>
                                        </tr>
                                        <tr>
                                            <td style="width: 40px; padding-left: 10px">Qty
                                            </td>
                                            <td style="width: 40px; padding-left: 5px">Total</td>
                                            <td style="width: 45px; text-align: right; float: right">Avg. Cost</td>
                                        </tr>
                                    </table>
                                </HeaderTemplate>
                                <ItemTemplate>



                                    <div style="width: 35px; float: left; padding-right: 5px; text-align: right;">
                                        <asp:Label ID="Lbl_CutQty" runat="server" Text='<%#Eval("CUTTING_Qty") %>'></asp:Label>

                                    </div>
                                    <div style="width: 35px; float: left; padding-left: 10px; text-align: right;">
                                        <asp:Label ID="lbl_CutCost" runat="server" Text='<%#Eval("CUTTING_Cost") %>'></asp:Label>
                                    </div>
                                    <div style="width: 35px; float: right; padding-right: 5px; text-align: right;">
                                        <%--<asp:Label ID="lbl_CutAvg" runat="server" Text='<%# GBmethod.ConvertToFloat(Eval("CUTTING_AvgCost").ToString(),2) %>'></asp:Label>--%>

                                        <a href="#" class="hrefbtnCss" style="width: 200px; text-decoration: none;" onfocus="return CheckInput();"
                                            onclick="window.open('../ManPowerStatus/ProductionManPowerStatus.aspx?Dept=CUTTING&Date=<%#Eval("PlanDate") %>&Premises=<%#Eval("Premises") %>&Lineno=&Style=', 'IE ManPower', 'width=890px,height=580px,left=220px,top=100px,resize=1,scrolling=1'); return false" title="IE ManPower">
                                            <asp:Label ID="lbl_CutAvg" runat="server" Text='<%# GBmethod.ConvertToFloat(Eval("CUTTING_AvgCost").ToString(),2) %>' Font-Underline="true"></asp:Label>
                                        </a>


                                    </div>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <div style="width: 35px; float: left; padding-right: 5px; text-align: right;">
                                        <asp:Label ID="Lbl_TotalCutQty" runat="server"></asp:Label>
                                    </div>
                                    <div style="width: 35px; float: left; padding-left: 10px; text-align: right">
                                        <asp:Label ID="lbl_TotalCutCost" runat="server"></asp:Label>
                                    </div>
                                    <div style="width: 35px; float: right; padding-right: 5px; text-align: right">
                                        <asp:Label ID="lbl_TotalCutAvg" runat="server"></asp:Label>
                                   </div>                                
                                </FooterTemplate>
                              
                            </telerik:GridTemplateColumn>

                            <telerik:GridTemplateColumn AllowFiltering="false">
                                <HeaderStyle Width="140" />
                                <ItemStyle Width="140" HorizontalAlign="Center" />
                                <FooterStyle Width="140" />
                                <HeaderTemplate>
                                    <table>
                                        <tr>
                                            <td colspan="3" style="text-align: center">Sewing</td>
                                        </tr>
                                        <tr>
                                            <td style="width: 47px; padding-left: 10px">Qty
                                            </td>
                                            <td style="width: 47px; padding-left: 10px">Total</td>
                                            <td style="width: 45px; text-align: right; float: right">Avg. Cost</td>
                                        </tr>
                                    </table>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <div style="width: 35px; float: left; padding-right: 2px; text-align: right;">
                                        <asp:Label ID="Lbl_SewQty" runat="server" Text='<%#Eval("SEWING_Qty") %>'></asp:Label>
                                    </div>
                                    <div style="width: 45px; float: left; padding-left: 18px; text-align: right;">
                                        <asp:Label ID="lbl_SewCost" runat="server" Text='<%#Eval("SEWING_Cost") %>'></asp:Label>
                                    </div>
                                    <div style="width: 45px; float: right; padding-right: 5px; text-align: right">
                                        <%--<a =href="=\'#\' onClick=\'' + ../StyleWise_Costing/DefaultPopup.aspx?Dept=Sewing + "&Date='<%#Eval("PlanDate") %>' + "&Premises=" + dt.Rows[i]["Compcode"].ToString() + "&Line="" +"','mywindow','width=800,height=400,scrollbars=1')\"> ></a> <asp:Label ID="lbl_SewAvg" runat="server" Text='<%#Eval("SEWING_AvgCost") %>'></asp:Label>--%>

                                        <%--   <a href="#" onclick="javascript:window.open('../StyleWise_Costing/DefaultPopup.aspx?Dept=Sewing&Date=<%#Eval("PlanDate") %>&Premises=<%#Eval("Premises") %> ','mywindow' 'width=800px,height=400px,scrolling=1');">
                                            <asp:Label ID="Label1" runat="server" Text='<%#Eval("SEWING_AvgCost") %>'></asp:Label></a>--%>

                                        <a href="#" class="hrefbtnCss" style="width: 200px; text-decoration: none;" onfocus="return CheckInput();"
                                            onclick="window.open('../ManPowerStatus/ProductionManPowerStatus.aspx?Dept=Sewing&Date=<%#Eval("PlanDate") %>&Premises=<%#Eval("Premises") %>&Lineno=&Style=', 'IE ManPower', 'width=890px,height=580px,left=220px,top=100px,resize=1,scrolling=1'); return false" title="IE ManPower">
                                            <asp:Label ID="lbl_SewAvg" runat="server" Text='<%# GBmethod.ConvertToFloat(Eval("SEWING_AvgCost").ToString(),2) %>' Font-Underline="true"></asp:Label>
                                        </a>


                                    </div>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <div style="width: 35px; float: left; padding-right: 2px; text-align: right;">
                                        <asp:Label ID="Lbl_TotalSewQty" runat="server"></asp:Label>
                                    </div>
                                    <div style="width: 45px; float: left; padding-left: 18px; text-align: right">
                                        <asp:Label ID="lbl_TotalSewCost" runat="server"></asp:Label>
                                    </div>
                                    <div style="width: 35px; float: right; padding-right: 5px; text-align: right">
                                        <asp:Label ID="lbl_TotalSewAvg" runat="server"></asp:Label>
                                    </div>
                                </FooterTemplate>
                            </telerik:GridTemplateColumn>

                            <telerik:GridTemplateColumn AllowFiltering="false">
                                <HeaderStyle Width="130" />
                                <ItemStyle Width="130" HorizontalAlign="Center" />
                                <FooterStyle Width="130" />
                                <HeaderTemplate>
                                    <table>
                                        <tr>
                                            <td colspan="3" style="text-align: center">Embroidery</td>
                                        </tr>
                                        <tr>
                                            <td style="width: 40px; padding-left: 10px">Qty
                                            </td>
                                            <td style="width: 40px; padding-left: 5px">Total</td>
                                            <td style="width: 45px; text-align: right; float: right">Avg. Cost</td>
                                        </tr>
                                    </table>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <div style="width: 35px; float: left; padding-right: 5px; text-align: right;">
                                        <asp:Label ID="Lbl_EmbroideryQty" runat="server" Text='<%#Eval("EMBROIDERY_Qty") %>'></asp:Label>
                                    </div>
                                    <div style="width: 35px; float: left; padding-left: 10px; text-align: right">
                                        <asp:Label ID="lbl_EmbroiderytCost" runat="server" Text='<%#Eval("EMBROIDERY_Cost") %>'></asp:Label>
                                    </div>
                                    <div style="width: 35px; float: right; padding-right: 5px; text-align: right">
                                        <%--<asp:Label ID="lbl_EmbroideryAvg" runat="server" Text='<%# GBmethod.ConvertToFloat(Eval("EMBROIDERY_AvgCost") .ToString(),2)%>'></asp:Label>--%>


                                        <a href="#" class="hrefbtnCss" style="width: 200px; text-decoration: none;" onfocus="return CheckInput();"
                                            onclick="window.open('../ManPowerStatus/ProductionManPowerStatus.aspx?Dept=EMBROIDERY&Date=<%#Eval("PlanDate") %>&Premises=<%#Eval("Premises") %>&Lineno=&Style=', 'IE ManPower', 'width=890px,height=580px,left=220px,top=100px,resize=1,scrolling=1'); return false" title="IE ManPower">
                                            <asp:Label ID="lbl_EmbroideryAvg" runat="server" Text='<%# GBmethod.ConvertToFloat(Eval("EMBROIDERY_AvgCost").ToString(),2) %>' Font-Underline="true"></asp:Label>
                                        </a>


                                    </div>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <div style="width: 35px; float: left; padding-right: 5px; text-align: right;">
                                        <asp:Label ID="Lbl_TotalEmbroideryQty" runat="server"></asp:Label>
                                    </div>
                                    <div style="width: 35px; float: left; padding-left: 10px; text-align: right">
                                        <asp:Label ID="lbl_TotalEmbroideryCost" runat="server"></asp:Label>
                                    </div>
                                    <div style="width: 35px; float: right; padding-right: 5px; text-align: right">
                                        <asp:Label ID="lbl_TotalEmbroideryAvg" runat="server"></asp:Label>
                                    </div>
                                </FooterTemplate>
                            </telerik:GridTemplateColumn>

                            <telerik:GridTemplateColumn AllowFiltering="false">
                                <HeaderStyle Width="130" />
                                <ItemStyle Width="130" HorizontalAlign="Center" />
                                <FooterStyle Width="130" />
                                <HeaderTemplate>
                                    <table>
                                        <tr>
                                            <td colspan="3" style="text-align: center">Finishing</td>
                                        </tr>
                                        <tr>
                                            <td style="width: 40px; padding-left: 10px">Qty
                                            </td>
                                            <td style="width: 40px; padding-left: 5px">Total</td>
                                            <td style="width: 45px; text-align: right; float: right">Avg. Cost</td>
                                        </tr>
                                    </table>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <div style="width: 35px; float: left; padding-right: 5px; text-align: right;">
                                        <asp:Label ID="Lbl_FinishQty" runat="server" Text='<%#Eval("FINISHING_Qty") %>'></asp:Label>
                                    </div>
                                    <div style="width: 35px; float: left; padding-left: 10px; text-align: right">
                                        <asp:Label ID="lbl_FinishCost" runat="server" Text='<%#Eval("FINISHING_Cost") %>'></asp:Label>
                                    </div>
                                    <div style="width: 35px; float: right; padding-right: 5px; text-align: right">
                                        <%--<asp:Label ID="lbl_FinishAvg" runat="server" Text='<%# GBmethod.ConvertToFloat(Eval("FINISHING_AvgCost").ToString(),2) %>'></asp:Label>--%>

                                        <a href="#" class="hrefbtnCss" style="width: 200px; text-decoration: none;" onfocus="return CheckInput();"
                                            onclick="window.open('../ManPowerStatus/ProductionManPowerStatus.aspx?Dept=FINISHING&Date=<%#Eval("PlanDate") %>&Premises=<%#Eval("Premises") %>&Lineno=&Style=', 'IE ManPower', 'width=890px,height=580px,left=220px,top=100px,resize=1,scrolling=1'); return false" title="IE ManPower">
                                            <asp:Label ID="lbl_FinishAvg" runat="server" Text='<%# GBmethod.ConvertToFloat(Eval("FINISHING_AvgCost").ToString(),2) %>' Font-Underline="true"></asp:Label>
                                        </a>


                                    </div>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <div style="width: 35px; float: left; padding-right: 5px; text-align: right;">
                                        <asp:Label ID="Lbl_TotalFinishQty" runat="server"></asp:Label>
                                    </div>
                                    <div style="width: 35px; float: left; padding-left: 10px; text-align: right">
                                        <asp:Label ID="lbl_TotalFinishCost" runat="server"></asp:Label>
                                    </div>
                                    <div style="width: 35px; float: right; padding-right: 5px; text-align: right">
                                        <asp:Label ID="lbl_TotalFinishAvg" runat="server"></asp:Label>
                                    </div>
                                </FooterTemplate>
                            </telerik:GridTemplateColumn>

                            <telerik:GridTemplateColumn AllowFiltering="false">
                                <HeaderStyle Width="130" />
                                <ItemStyle Width="130" HorizontalAlign="Center" />
                                <FooterStyle Width="130" />
                                <HeaderTemplate>
                                    <table>
                                        <tr>
                                            <td colspan="3" style="text-align: center">Washing</td>
                                        </tr>
                                        <tr>
                                            <td style="width: 40px; padding-left: 10px">Qty
                                            </td>
                                            <td style="width: 40px; padding-left: 5px">Total</td>
                                            <td style="width: 45px; text-align: right; float: right">Avg. Cost</td>
                                        </tr>
                                    </table>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <div style="width: 35px; float: left; padding-right: 5px; text-align: right;">
                                        <asp:Label ID="Lbl_WashQty" runat="server" Text='<%#Eval("WASHING_Qty") %>'></asp:Label>
                                    </div>
                                    <div style="width: 35px; float: left; padding-left: 10px; text-align: right">
                                        <asp:Label ID="lbl_WashCost" runat="server" Text='<%#Eval("WASHING_Cost") %>'></asp:Label>
                                    </div>
                                    <div style="width: 35px; float: right; padding-right: 5px; text-align: right">
                                        <%--<asp:Label ID="lbl_WashAvg" runat="server" Text='<%#GBmethod.ConvertToFloat(Eval("WASHING_AvgCost").ToString(),2) %>'></asp:Label>--%>

                                        <a href="#" class="hrefbtnCss" style="width: 200px; text-decoration: none;" onfocus="return CheckInput();"
                                            onclick="window.open('../ManPowerStatus/ProductionManPowerStatus.aspx?Dept=WASHING&Date=<%#Eval("PlanDate") %>&Premises=<%#Eval("Premises") %>&Lineno=&Style=', 'IE ManPower', 'width=890px,height=580px,left=220px,top=100px,resize=1,scrolling=1'); return false" title="IE ManPower">
                                            <asp:Label ID="lbl_WashAvg" runat="server" Text='<%# GBmethod.ConvertToFloat(Eval("WASHING_AvgCost").ToString(),2) %>' Font-Underline="true"></asp:Label>
                                        </a>

                                    </div>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <div style="width: 35px; float: left; padding-right: 5px; text-align: right;">
                                        <asp:Label ID="Lbl_TotalWashQty" runat="server"></asp:Label>
                                    </div>
                                    <div style="width: 35px; float: left; padding-left: 10px; text-align: right">
                                        <asp:Label ID="lbl_TotalWashCost" runat="server"></asp:Label>
                                    </div>
                                    <div style="width: 35px; float: right; padding-right: 5px; text-align: right">
                                        <asp:Label ID="lbl_TotalWashAvg" runat="server"></asp:Label>
                                    </div>
                                </FooterTemplate>
                            </telerik:GridTemplateColumn>

                            <telerik:GridTemplateColumn AllowFiltering="false">
                                <HeaderStyle Width="130" />
                                <ItemStyle Width="130" HorizontalAlign="Center" />
                                <FooterStyle Width="130" />
                                <HeaderTemplate>
                                    <table>
                                        <tr>
                                            <td colspan="3" style="text-align: center">Packing</td>
                                        </tr>
                                        <tr>
                                            <td style="width: 40px; padding-left: 10px">Qty
                                            </td>
                                            <td style="width: 40px; padding-left: 5px">Total</td>
                                            <td style="width: 45px; text-align: right; float: right">Avg. Cost</td>
                                        </tr>
                                    </table>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <div style="width: 35px; float: left; padding-right: 5px; text-align: right;">
                                        <asp:Label ID="Lbl_PackQty" runat="server" Text='<%#Eval("PACKING_Qty") %>'></asp:Label>
                                    </div>
                                    <div style="width: 35px; float: left; padding-left: 10px; text-align: right">
                                        <asp:Label ID="lbl_PackCost" runat="server" Text='<%#Eval("PACKING_Cost") %>'></asp:Label>
                                    </div>
                                    <div style="width: 35px; float: right; padding-right: 5px; text-align: right">
                                        <%--  <asp:Label ID="lbl_PackAvg" runat="server" Text='<%#GBmethod.ConvertToFloat(Eval("PACKING_AvgCost").ToString(),2) %>'></asp:Label>--%>

                                        <a href="#" class="hrefbtnCss" style="width: 200px; text-decoration: none;" onfocus="return CheckInput();"
                                            onclick="window.open('../ManPowerStatus/ProductionManPowerStatus.aspx?Dept=PACKING&Date=<%#Eval("PlanDate") %>&Premises=<%#Eval("Premises") %>&Lineno=&Style=', 'IE ManPower', 'width=890px,height=580px,left=220px,top=100px,resize=1,scrolling=1'); return false" title="IE ManPower">
                                            <asp:Label ID="lbl_PackAvg" runat="server" Text='<%# GBmethod.ConvertToFloat(Eval("PACKING_AvgCost").ToString(),2) %>' Font-Underline="true"></asp:Label>
                                        </a>

                                    </div>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <div style="width: 35px; float: left; padding-right: 5px; text-align: right;">
                                        <asp:Label ID="Lbl_TotalPackQty" runat="server"></asp:Label>
                                    </div>
                                    <div style="width: 35px; float: left; padding-left: 10px; text-align: right">
                                        <asp:Label ID="lbl_TotalPackCost" runat="server"></asp:Label>
                                    </div>
                                    <div style="width: 35px; float: right; padding-right: 5px; text-align: right">
                                        <asp:Label ID="lbl_TotalPackAvg" runat="server"></asp:Label>
                                    </div>
                                </FooterTemplate>
                            </telerik:GridTemplateColumn>


                            <telerik:GridTemplateColumn AutoPostBackOnFilter="true" UniqueName="Total_Qty" HeaderText="Total Qty">
                                <HeaderStyle HorizontalAlign="Right" Width="80px" />
                                <ItemStyle HorizontalAlign="Right" Width="80px" />
                                <FooterStyle HorizontalAlign="Right" Width="80px" />
                                <ItemTemplate>
                                    <asp:Label ID="lbl_Total_Qty" runat="server" Text='<%#Eval("Total_Qty") %>'></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lbl_SumTotal_Qty" runat="server"></asp:Label>
                                </FooterTemplate>
                            </telerik:GridTemplateColumn>
                        </Columns>
                        <HeaderStyle Font-Bold="true" />
                    </MasterTableView>
                    <FilterMenu EnableTheming="True" Skin="Telerik">
                        <CollapseAnimation Duration="200" Type="OutQuint" />
                    </FilterMenu>
                </telerik:RadGrid>
                <asp:Literal ID="Literal1" runat="server"></asp:Literal>
            </td>
        </tr>
        <tr>
            <td style="text-align: right">
            <%--    <asp:Label ID="lblNarration" runat="server" Font-Bold="true"></asp:Label>--%>
            </td>
        </tr>
    </table>
</div>
<br />
<br />
<br />
<div id="Prod_Manpoer" style="display:none;">
    <%--<asp:Literal ID="Literal1" runat="server"></asp:Literal>--%>
</div>
