<%@ Control Language="C#" AutoEventWireup="true" Inherits="TandAapproval_BudgetingSummary"  Codebehind="BudgetingSummary.ascx.cs" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<link href="../Purchase/css/main.css" rel="stylesheet" />


<script type="text/javascript">
    function Checked(btn, val) {
        var grid;
        if (val == 1) {
            grid = $find("<%=GrdBudSummary.ClientID %>");
        }
        else {
            grid = $find("<%=gv_Production.ClientID %>");
        }
        var masterTable = grid.get_masterTableView();
        var btnValue = btn.value;
        for (var i = 0; i < masterTable.get_dataItems().length; i++) {
            var gridItemElement = masterTable.get_dataItems()[i].findElement("ChkSelect");
            if (btnValue == "Check") {
                gridItemElement.checked = false;
                btn.value = "UnCheck";
            }
            else {
                gridItemElement.checked = true;

                btn.value = "Check";
            }
        }
    }
 
    function CheckDiffStyle(btn, val) {
        var grid;
        var CheckStyle;
        grid = $find("<%=GrdBudSummary.ClientID %>");
        var masterTable = grid.get_masterTableView();
        var btnValue = btn.value;
        for (var i = 0; i < masterTable.get_dataItems().length; i++) {
            var gridItemElement = masterTable.get_dataItems()[i].findElement("ChkSelect");
            var GridStyle = masterTable.get_dataItems()[i].findElement("LblStyleNo");
            alert(gridItemElement);
            for (var j = 0; j < masterTable.get_dataItems().length; j++) {
                //if (btnValue == "on") {
                var GridStyleCheck = masterTable.get_dataItems()[j].findElement("LblStyleNo");

                if (GridStyle.innerHTML == GridStyleCheck.innerHTML) {
                    CheckStyle = 1;

                }
                else {

                    CheckStyle = 0;
                    //if (i == 0) {
                    // alert("Can't select more than one style");
                    // return;
                    //}


                }

                //}
            }

        }

        if (CheckStyle == 0) {
            alert("Can't select more than one style");
        }


    }



    function AlertOnButtonClick(sender, args) {
        masterTable = $find("<%= GrdBudSummary.ClientID %>").get_masterTableView();
        var row = masterTable.get_dataItems();
        for (var i = 0; i < row.length; i++) {
            var chk = masterTable.get_dataItems()[i].findElement("ChkSelect");
            if (chk.checked == true) {
                args.isValid = true;
                return;
            }
        }
        args.IsValid = false;
    }

    function AlertOnButtonClick2(sender, args) {
        masterTable = $find("<%= gv_Production.ClientID %>").get_masterTableView();
        var row = masterTable.get_dataItems();
        for (var i = 0; i < row.length; i++) {
            var chk = masterTable.get_dataItems()[i].findElement("ChkSelect");
            if (chk.checked == true) {
                args.isValid = true;
                return;
            }
        }
        args.IsValid = false;
    }


    function Func() {
        PageMethods.Insert();
    }


    function printGrid() {
        var prtContent = document.getElementById('<%= GrdBudSummary.ClientID %>');
        var WinPrint = window.open('', '', 'left=100,top=100,width=1000,height=1000,toolbar=0,scrollbars=1,status=0,resizable=1');
        WinPrint.document.write(prtContent.innerHTML);
        WinPrint.document.close();
        WinPrint.focus();
        WinPrint.print();
        WinPrint.close();
    }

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

    function GridCreated(sender, eventArgs) {
        //gets the main table scrollArea HTLM element  
        var scrollArea = document.getElementById(sender.get_element().id + "_GridData");
        var row = sender.get_masterTableView().get_selectedItems()[0];
        //if the position of the selected row is below the viewable grid area  
        if (row) {
            if ((row.get_element().offsetTop - scrollArea.scrollTop) + row.get_element().offsetHeight + 20 > scrollArea.offsetHeight) {
                //scroll down to selected row  
                scrollArea.scrollTop = scrollArea.scrollTop + ((row.get_element().offsetTop - scrollArea.scrollTop) +
                row.get_element().offsetHeight - scrollArea.offsetHeight) + row.get_element().offsetHeight;
            }
                //if the position of the the selected row is above the viewable grid area  
            else if ((row.get_element().offsetTop - scrollArea.scrollTop) < 0) {
                //scroll the selected row to the top  
                scrollArea.scrollTop = row.get_element().offsetTop;
            }
        }
    }

    function ShowA(targetId) {

        var target1_A = document.getElementById("Expand1_A");
        var target2_A = document.getElementById("Expand2_A");
        var target3_A = document.getElementById("Expand3_A");
        var target4_A = document.getElementById("Expand4_A");
        var target5_A = document.getElementById("Expand5_A");

        var target1_B = document.getElementById("Expand1_B");
        var target2_B = document.getElementById("Expand2_B");


        var target1_C = document.getElementById("Expand1_C");
        var target2_C = document.getElementById("Expand2_C");
        var target3_C = document.getElementById("Expand3_C");

        target1_B.style.display = "none";
        target2_B.style.display = "none";
        target1_C.style.display = "none";
        target2_C.style.display = "none";
        target3_C.style.display = "none";

        target1_A.style.display = "";
        target2_A.style.display = "";
        target3_A.style.display = "";
        target4_A.style.display = "";
        target5_A.style.display = "";


    }

    function ShowB(targetId) {

        var target1_A = document.getElementById("Expand1_A");
        var target2_A = document.getElementById("Expand2_A");
        var target3_A = document.getElementById("Expand3_A");
        var target4_A = document.getElementById("Expand4_A");
        var target5_A = document.getElementById("Expand5_A");

        var target1_B = document.getElementById("Expand1_B");
        var target2_B = document.getElementById("Expand2_B");


        var target1_C = document.getElementById("Expand1_C");
        var target2_C = document.getElementById("Expand2_C");
        var target3_C = document.getElementById("Expand3_C");

        target1_C.style.display = "none";
        target2_C.style.display = "none";
        target3_C.style.display = "none";

        target1_A.style.display = "none";
        target2_A.style.display = "none";
        target3_A.style.display = "none";
        target4_A.style.display = "none";
        target5_A.style.display = "none";
        target1_B.style.display = "";
        target2_B.style.display = "";

    }


    function ShowC(targetId) {

        var target1_A = document.getElementById("Expand1_A");
        var target2_A = document.getElementById("Expand2_A");
        var target3_A = document.getElementById("Expand3_A");
        var target4_A = document.getElementById("Expand4_A");
        var target5_A = document.getElementById("Expand5_A");

        var target1_B = document.getElementById("Expand1_B");
        var target2_B = document.getElementById("Expand2_B");


        var target1_C = document.getElementById("Expand1_C");
        var target2_C = document.getElementById("Expand2_C");
        var target3_C = document.getElementById("Expand3_C");



        target1_A.style.display = "none";
        target2_A.style.display = "none";
        target3_A.style.display = "none";
        target4_A.style.display = "none";
        target5_A.style.display = "none";
        target1_B.style.display = "none";
        target2_B.style.display = "none";

        target1_C.style.display = "";
        target2_C.style.display = "";
        target3_C.style.display = "";

    }



</script>

<style type="text/css">
    .header {
        font-weight: bold;
        position: absolute;
        background-color: #0066BB;
        color: white;
    }

    .auto-style1 {
        float: left;
        width: 50px;
    }

    .modalBackground {
        background-color: dimgrey;
        /*filter: alpha(opacity=50);
            opacity: 0.7;*/
    }
</style>
<style type="text/css">
    .divWaiting {
        position: absolute;
        background-color: #bdb9b9;
        z-index: 2147483647 !important;
        opacity: 0.8;
        overflow: hidden;
        text-align: center;
        top: 0;
        left: 0;
        height: 100%;
        width: 100%;
        padding-top: 20%;
    }
</style>
 

<asp:UpdateProgress ID="UpdateProgress1" DisplayAfter="10"
    runat="server" AssociatedUpdatePanelID="UpdatePanel1">
    <ProgressTemplate>
        <div class="divWaiting">

            <asp:Image ID="imgWait" runat="server"
                ImageAlign="Middle" ImageUrl="~/TandAapproval/images/loading123.gif" />
        </div>
    </ProgressTemplate>
</asp:UpdateProgress>

<asp:UpdatePanel ID="UpdatePanel1" runat="server">
    <ContentTemplate>


        <telerik:RadToolTipManager runat="server" AutoTooltipify="false" ID="RadToolTipProcess"
            Animation="Slide" RelativeTo="Element" Width="270px" Height="100px" HideEvent=""
            AutoCloseDelay="5000" RenderInPageRoot="true"
            ManualClose="True" OnAjaxUpdate="RadToolTipProcess_AjaxUpdate" HideDelay="200" Position="MiddleRight">
        </telerik:RadToolTipManager>
        <%--317BA8--%>
        <table style="width: 1300px">
            <tr>
                <td style="background-color: #317BA8; vertical-align: central">
                    <table>
                        <tr>
                            <td style="width: 60px; float: left">
                                <asp:Button ID="BtnGroup" runat="server" Text="Group By" CssClass="button" OnClick="BtnGroup_Click" />
                            </td>
                            <td style="width: 30px; float: left">
                                <asp:CheckBox ID="chkbox_Permises" runat="server" EnableViewState="false" /></td>
                            <td style="width: 100px; float: left"></td>
                            <td id="td_Buyer" runat="server" style="width: 90px; float: left">
                                <asp:CheckBox ID="chkbox_BuyerName" runat="server" EnableViewState="false" /></td>
                            <td id="td_Brand" runat="server" style="width: 80px; float: left">
                                <asp:CheckBox ID="chkbox_Brand" runat="server" EnableViewState="false" /></td>
                            <td id="td_Style" runat="server" style="width: 90px; float: left">
                                <asp:CheckBox ID="chkbox_Style" runat="server" EnableViewState="false" /></td>
                            <td id="td_Merchant" runat="server" style="width: 95px; float: left">
                                <asp:CheckBox ID="chkbox_Merchant" runat="server" Text="." EnableViewState="false" /></td>
                            <td id="td_Date" runat="server" style="width: 75px; float: left">
                                <asp:TextBox ID="txt_Date" runat="server" OnTextChanged="txt_Date_TextChanged" AutoPostBack="true" Width="70px" Height="18px"></asp:TextBox>
                                <asp:CalendarExtender ID="Calender_Date" runat="server" TargetControlID="txt_Date" PopupButtonID="img_Calender" Format="dd-MMM-yy"></asp:CalendarExtender>
                            </td>

                            <td>
                                <asp:Image ID="img_Calender" runat="server" ImageUrl="~/TandAapproval/images/Cal.jpg" Width="18px" Height="18px" />
                            </td>
                            <td style="width: 0px"></td>
                            <%--<td>
                                <telerik:RadMenu ID="RadMenu_Graph" runat="server"
                                    Style="border-radius: 4px;" Skin="Web20" OnItemClick="RadMenu_Graph_ItemClick">
                                    <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                                </telerik:RadMenu>
                            </td>
                            <td>
                                <telerik:RadMenu ID="RadMenu1" runat="server" OnItemClick="RadMenu1_ItemClick"
                                    Style="border-radius: 4px;" Skin="Web20">
                                    <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                                </telerik:RadMenu>
                            </td>
                            <td>
                                <telerik:RadMenu ID="RadMenuInventory" runat="server"
                                    Style="border-radius: 4px;" Skin="Web20" OnItemClick="RadMenu2_ItemClick">
                                    <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                                </telerik:RadMenu>

                            </td>
                            <td>
                                <telerik:RadMenu ID="RadMenu3" runat="server"
                                    Style="border-radius: 4px;" Skin="Web20" OnItemClick="RadMenu3_ItemClick">
                                    <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                                </telerik:RadMenu>
                            </td>

                            <td>
                                <telerik:RadMenu ID="RadMenu4" runat="server"
                                    Style="border-radius: 4px;" Skin="Web20" OnItemClick="RadMenu4_ItemClick">
                                    <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                                </telerik:RadMenu>
                            </td>--%>
                            <td>
                                <div>
                                    <telerik:RadMenu ID="RadMenu_Bud" runat="server" Skin="Web20" Style="top: 0px; left: 0px; z-index: 10; font-weight: bold" Width="100%"
                                        OnItemClick="RadMenu_Bud_ItemClick" BackColor="#317BA8" ForeColor="White" CollapseAnimation-Type="OutSine" Font-Bold="true" Font-Size="Medium">
                                        <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                                    </telerik:RadMenu>
                                </div>
                            </td>
                            <td style="width: 25px; float: right">
                                <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/images/printerImage.jpg"
                                    Height="25px" Width="25px" OnClientClick="javascript:printDiv('DivSummary');" CssClass="myButtons" />
                            </td>
                            <td style="width: 25px; float: right">
                                <asp:ImageButton ID="ImageButton2" runat="server" ImageUrl="~/images/excel_icon.jpg"
                                    Height="22px" Width="22px" CssClass="myButtons" OnClick="ImageButton2_Click" />
                            </td>

                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td style="width: 1300px">
                    <div id="DivSummary">

                        <telerik:RadGrid ID="GrdBudSummary"
                            runat="server" Skin="Office2007" AutoGenerateColumns="False"
                            AllowSorting="false" ShowFooter="True" AllowAutomaticUpdates="True" AllowFilteringByColumn="true"
                            OnItemDataBound="GrdBudSummary_ItemDataBound" OnNeedDataSource="GrdBudSummary_NeedDataSource" Width="1300px"
                            OnItemCommand="GrdBudSummary_ItemCommand" GroupingEnabled="False" EnableLinqExpressions="false">
                            <HeaderContextMenu EnableTheming="True">
                                <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                            </HeaderContextMenu>
                            <ClientSettings>
                                <Scrolling UseStaticHeaders="true" AllowScroll="true" ScrollHeight="370px"></Scrolling>
                            </ClientSettings>
                            <GroupPanel Text="">
                            </GroupPanel>
                            <MasterTableView AutoGenerateColumns="False" DataKeyNames="Key_number" GroupsDefaultExpanded="False" AllowCustomSorting="true">
                                <RowIndicatorColumn>
                                    <HeaderStyle Width="20px"></HeaderStyle>
                                </RowIndicatorColumn>
                                <ExpandCollapseColumn Display="False">
                                    <HeaderStyle Width="20px"></HeaderStyle>
                                </ExpandCollapseColumn>
                                <FooterStyle BackColor="Gray" ForeColor="White" />
                                <Columns>

                                    <telerik:GridTemplateColumn AllowFiltering="false" UniqueName="Check">
                                        <HeaderStyle Width="25px" HorizontalAlign="Center" />
                                        <HeaderTemplate>
                                            <asp:CheckBox ID="ChkSelectAll" runat="server" onclick="Checked(this,1);" />
                                        </HeaderTemplate>
                                        <HeaderStyle HorizontalAlign="Center"></HeaderStyle>
                                        <ItemStyle HorizontalAlign="Left" Width="25px" />
                                        <ItemTemplate>
                                            <asp:CheckBox ID="ChkSelect" runat="server" CssClass="center-bg" onclick="SelectChecked(1);" />
                                            <asp:Label ID="lbl_id" runat="server" Text='<%#Eval("ID") %>' Visible="false"></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn AutoPostBackOnFilter="true" UniqueName="Premises" HeaderStyle-Width="66px"
                                        CurrentFilterFunction="Contains" ItemStyle-Width="66px" FilterControlWidth="40px" DataField="pREMISES" SortExpression="pREMISES">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <HeaderTemplate>
                                            <table>
                                                <tr>
                                                    <td style="text-align: center;">
                                                        <asp:LinkButton ID="lblPremises" runat="server" CommandName="Sort" Text="Premises" CommandArgument="pREMISES" />
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemStyle HorizontalAlign="Left" />
                                        <ItemTemplate>
                                            <div>
                                                <asp:Label ID="LblpREMISES" runat="server" Text='<%#Eval("pREMISES") %>'></asp:Label>
                                            </div>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridBoundColumn HeaderText="Ship. Date" UniqueName="ShippedDate" ItemStyle-HorizontalAlign="Left" DataField="Final_Ship_Date" ItemStyle-Width="65px" HeaderStyle-Width="65px"
                                        AutoPostBackOnFilter="false" AllowFiltering="false">
                                        <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                    </telerik:GridBoundColumn>

                                    <telerik:GridTemplateColumn AutoPostBackOnFilter="true" UniqueName="Buyer" HeaderStyle-Width="80px"
                                        CurrentFilterFunction="Contains" ItemStyle-Width="80px" FilterControlWidth="50px" DataField="BuyerName" SortExpression="BuyerName">
                                        <HeaderStyle HorizontalAlign="Left" />
                                        <HeaderTemplate>
                                            <table>
                                                <tr>
                                                    <td style="text-align: center; width: 100%">
                                                        <asp:LinkButton ID="lblBuyerName" runat="server" CommandName="Sort" Text="Buyer Name" CommandArgument="BuyerName" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="text-align: right; width: 100%">
                                                        <asp:CheckBox ID="ChkBuyerName" runat="server" Visible="false" />
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemStyle HorizontalAlign="Left" />
                                        <ItemTemplate>
                                            <div>
                                                <asp:Label ID="LblBuyerName" runat="server" Text='<%#Eval("BuyerName") %>'></asp:Label>
                                            </div>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn AutoPostBackOnFilter="true" UniqueName="Brand" HeaderStyle-Width="80px"
                                        CurrentFilterFunction="Contains" ItemStyle-Width="80px" FilterControlWidth="50px" DataField="Brand" SortExpression="Brand">
                                        <HeaderStyle HorizontalAlign="Left" />
                                        <HeaderTemplate>
                                            <table>
                                                <tr>
                                                    <td style="text-align: center;">
                                                        <asp:LinkButton ID="lblBrand" runat="server" CommandName="Sort" Text="Brand" CommandArgument="Brand" />
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemStyle HorizontalAlign="Left" />
                                        <ItemTemplate>
                                            <div>
                                                <asp:Label ID="LblBrand" runat="server" Text='<%#Eval("Brand") %>'></asp:Label>
                                            </div>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn AutoPostBackOnFilter="true" UniqueName="Style" HeaderStyle-Width="70px"
                                        CurrentFilterFunction="Contains" ItemStyle-Width="70px" FilterControlWidth="50px" DataField="StyleNo" SortExpression="StyleNo">
                                        <HeaderStyle HorizontalAlign="Left" />
                                        <HeaderTemplate>
                                            <table>
                                                <tr>
                                                    <td style="text-align: center;">
                                                        <asp:LinkButton ID="lblStyle" runat="server" CommandName="Sort" Text="Style" CommandArgument="StyleNo" ToolTip="" />
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemStyle HorizontalAlign="Left" Width="70px" />
                                        <ItemTemplate>
                                            <div>
                                                <asp:HiddenField ID="hd_StyleImage" runat="server" Value='<%#Eval("StyleImage") %>' />
                                                <asp:Label ID="LblStyleNo" runat="server" Text='<%#Eval("StyleNo") %>'></asp:Label>
                                            </div>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn AutoPostBackOnFilter="true" UniqueName="Merchant" HeaderStyle-Width="80px"
                                        CurrentFilterFunction="Contains" ItemStyle-Width="80px" FilterControlWidth="40px" DataField="Merchant" SortExpression="Merchant">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <HeaderTemplate>
                                            <table>
                                                <tr>
                                                    <td style="text-align: center;">
                                                        <asp:LinkButton ID="lblMerchant" runat="server" CommandName="Sort" Text="Merchant" CommandArgument="Merchant" />
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemStyle HorizontalAlign="Left" Width="80px" />
                                        <ItemTemplate>
                                            <div>
                                                <asp:Label ID="LblMerchant" runat="server" Text='<%#Eval("Merchant") %>'></asp:Label>
                                            </div>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn AllowFiltering="false" SortExpression="Quantity">
                                        <HeaderStyle HorizontalAlign="Center" Width="70" />
                                        <HeaderTemplate>
                                            <asp:LinkButton ID="lblOrderQty" runat="server" CommandName="Sort" Text=" Order Qty" CommandArgument="Quantity" />
                                        </HeaderTemplate>
                                        <ItemStyle HorizontalAlign="Right" Width="70" />
                                        <ItemTemplate>
                                            <div>
                                                <asp:Label ID="LblOrder" runat="server" Text='<%#Eval("Quantity") %>'></asp:Label>
                                            </div>
                                        </ItemTemplate>
                                        <FooterStyle HorizontalAlign="Right" Width="70" />
                                        <FooterTemplate>
                                            <asp:Label ID="LblTotQty" runat="server"></asp:Label>
                                        </FooterTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn AllowFiltering="false" SortExpression="CutQty">
                                        <HeaderStyle HorizontalAlign="Center" Width="60" />
                                        <HeaderTemplate>
                                            <asp:LinkButton ID="lblCutQty" runat="server" CommandName="Sort" Text="Cut Qty" CommandArgument="CutQty" />
                                        </HeaderTemplate>
                                        <ItemStyle HorizontalAlign="Right" Width="60" />
                                        <ItemTemplate>
                                            <div>
                                                <asp:Label ID="LblCutQty" runat="server" Text='<%#Eval("CutQty") %>'></asp:Label>
                                            </div>
                                        </ItemTemplate>
                                        <FooterStyle HorizontalAlign="Right" Width="60" />
                                        <FooterTemplate>
                                            <asp:Label ID="LblTotCutQty" runat="server"></asp:Label>
                                        </FooterTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderText="Shipped" AllowFiltering="false" SortExpression="Shipped_Quantity">
                                        <HeaderStyle HorizontalAlign="Center" Width="60" />
                                        <HeaderTemplate>
                                            <asp:LinkButton ID="lblShipQty" runat="server" CommandName="Sort" Text="Ship Qty" CommandArgument="Shipped_Quantity" />
                                        </HeaderTemplate>
                                        <ItemStyle HorizontalAlign="Right" Width="60" />
                                        <ItemTemplate>
                                            <div>
                                                <asp:Label ID="LblShip" runat="server" Text='<%#Eval("Shipped_Quantity") %>'></asp:Label>
                                            </div>
                                        </ItemTemplate>
                                        <FooterStyle HorizontalAlign="Right" Width="60" />
                                        <FooterTemplate>
                                            <asp:Label ID="LblTotShippedQty" runat="server"></asp:Label>
                                        </FooterTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn AllowFiltering="false" SortExpression="CutPer">
                                        <HeaderStyle HorizontalAlign="Center" Width="50px" />
                                        <HeaderTemplate>
                                            <asp:LinkButton ID="lblCuttoShip" runat="server" CommandName="Sort" Text="Cut to Ship. %" CommandArgument="CutPer" />
                                        </HeaderTemplate>
                                        <ItemStyle HorizontalAlign="Right" Width="50px" />
                                        <ItemTemplate>
                                            <div>
                                                <asp:Label ID="LblCutPer" runat="server" Text='<%# GBmethod.ConvertToFloat(Eval("CutPer").ToString(),2) %>'></asp:Label>
                                            </div>
                                        </ItemTemplate>
                                        <FooterStyle HorizontalAlign="Right" />
                                        <FooterTemplate>
                                            <asp:Label ID="LblCutPer" runat="server"></asp:Label>
                                        </FooterTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn AllowFiltering="false" SortExpression="Avg_Rate_Nu">
                                        <HeaderStyle HorizontalAlign="Center" Width="60" />
                                        <HeaderTemplate>
                                            <asp:LinkButton ID="lblFOB" runat="server" CommandName="Sort" Text="FOB" CommandArgument="Avg_Rate_Nu" />
                                        </HeaderTemplate>
                                        <ItemStyle HorizontalAlign="Right" Width="60" />
                                        <ItemTemplate>
                                            <div>
                                                <asp:Label ID="LblAvg" runat="server" Text='<%# GBmethod.ConvertToFloat(Eval("Avg_Rate_Nu").ToString(),2) %>'></asp:Label>
                                                <asp:Label ID="LblCurrency" runat="server" Text='<%#Eval("Currency_type") %>'></asp:Label>
                                            </div>
                                        </ItemTemplate>
                                        <FooterStyle Width="60" />
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridBoundColumn HeaderText="Conv" UniqueName="ECurr_Conv" DataField="ECurr_Conv" ItemStyle-HorizontalAlign="Right"
                                        AllowFiltering="false">
                                        <HeaderStyle Width="40" />
                                        <ItemStyle HorizontalAlign="Right" Width="40"></ItemStyle>
                                    </telerik:GridBoundColumn>
                                    <telerik:GridTemplateColumn AllowFiltering="false" SortExpression="BudCost" UniqueName="BudCost">
                                        <HeaderStyle HorizontalAlign="Center" Width="40" />
                                        <HeaderTemplate>
                                            <asp:LinkButton ID="lblFOBInr" runat="server" CommandName="Sort" Text="FOB (Inr)" CommandArgument="BudCost" />
                                        </HeaderTemplate>
                                        <ItemStyle HorizontalAlign="Right" Width="40" />
                                        <FooterStyle HorizontalAlign="Right" Width="40px" />
                                        <ItemTemplate>
                                            <div>
                                                <asp:Label ID="lblBudCost" runat="server" Text='<%#Eval("BudCost") %>'></asp:Label>
                                            </div>
                                        </ItemTemplate>

                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn AllowFiltering="false" SortExpression="TActual" UniqueName="TActual">
                                        <HeaderStyle HorizontalAlign="Center" Width="40" />
                                        <HeaderTemplate>
                                            <asp:LinkButton ID="lblActualInr" runat="server" CommandName="Sort" Text=" Cost (Inr)" CommandArgument="TActual" />
                                        </HeaderTemplate>
                                        <ItemStyle HorizontalAlign="Right" Width="40px" />
                                        <FooterStyle HorizontalAlign="Right" Width="40px" />
                                        <ItemTemplate>
                                            <div>
                                                <asp:Label ID="lblActCost" runat="server" Text='<%#Eval("TActual") %>'></asp:Label>
                                            </div>
                                        </ItemTemplate>

                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn AllowFiltering="false" SortExpression="Net" UniqueName="Net">
                                        <HeaderStyle HorizontalAlign="Center" Width="40px" />
                                        <HeaderTemplate>
                                            <asp:LinkButton ID="lblNetInr" runat="server" CommandName="Sort" Text="  Net (Inr)" CommandArgument="Net" />
                                        </HeaderTemplate>
                                        <ItemStyle HorizontalAlign="Right" Width="40px" />
                                        <FooterStyle HorizontalAlign="Right" Width="40px" />
                                        <ItemTemplate>
                                            <div>
                                                <asp:Label ID="lblNet" runat="server" Text='<%# Eval("Net") %>'></asp:Label>
                                            </div>
                                        </ItemTemplate>

                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn AllowFiltering="false" ShowSortIcon="true" SortExpression="NetPer" UniqueName="NetPer">
                                        <HeaderStyle HorizontalAlign="Center" Width="40px" />
                                        <HeaderTemplate>
                                            <asp:LinkButton ID="lblNetper" runat="server" CommandName="Sort" Text="Net (%)" CommandArgument="NetPer" />
                                        </HeaderTemplate>
                                        <ItemStyle HorizontalAlign="Right" Width="40px" />
                                        <FooterStyle HorizontalAlign="Right" Width="40px" />

                                        <ItemTemplate>
                                            <div>
                                                <asp:Label ID="lblNetPer" runat="server" Text='<%# GBmethod.ConvertToFloat(Eval("NetPer").ToString(),1) %>'></asp:Label>
                                            </div>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <div>
                                                <asp:Label ID="lbl_TotalNetPer" runat="server"></asp:Label>
                                            </div>
                                        </FooterTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn AllowFiltering="false" SortExpression="BudAmt" UniqueName="BudAmt">
                                        <HeaderStyle HorizontalAlign="Center" Width="40px" />
                                        <HeaderTemplate>
                                            <asp:LinkButton ID="lblSaleLac" runat="server" CommandName="Sort" Text="Sale (Lac)" CommandArgument="BudAmt" />
                                        </HeaderTemplate>
                                        <ItemStyle HorizontalAlign="Right" Width="40px" />
                                        <ItemTemplate>
                                            <div>
                                                <asp:Label ID="lblBudAm" runat="server" Text='<%# GBmethod.ConvertToFloat(Eval("BudAmt").ToString(),1) %>'></asp:Label>
                                            </div>
                                        </ItemTemplate>
                                        <FooterStyle HorizontalAlign="Right" />
                                        <FooterTemplate>
                                            <asp:Label ID="lblTotBudAm" runat="server" Text=""></asp:Label>
                                        </FooterTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn AllowFiltering="false" SortExpression="ActAmt" UniqueName="ActAmt">
                                        <HeaderStyle HorizontalAlign="Right" Width="40px" />
                                        <HeaderTemplate>
                                            <asp:LinkButton ID="lblCostLac" runat="server" CommandName="Sort" Text="Cost (Lac)" CommandArgument="ActAmt" />
                                        </HeaderTemplate>
                                        <ItemStyle HorizontalAlign="Right" />
                                        <ItemTemplate>
                                            <div>
                                                <asp:Label ID="lblActAmt" runat="server" Text='<%# GBmethod.ConvertToFloat(Eval("ActAmt").ToString(),2) %>'></asp:Label>
                                            </div>
                                        </ItemTemplate>
                                        <FooterStyle HorizontalAlign="Right" />
                                        <FooterTemplate>
                                            <asp:Label ID="lblTotActAmt" runat="server" Text=""></asp:Label>
                                        </FooterTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn AllowFiltering="false" SortExpression="NetAmt" UniqueName="NetAmt">
                                        <HeaderStyle HorizontalAlign="Center" Width="40px" />
                                        <HeaderTemplate>
                                            <asp:LinkButton ID="lblnetLac" runat="server" CommandName="Sort" Text="Net (Lac)" CommandArgument="NetAmt" />
                                        </HeaderTemplate>
                                        <ItemStyle HorizontalAlign="Right" Width="40px" />
                                        <ItemTemplate>
                                            <div>
                                                <asp:Label ID="lblNetAmt" runat="server" Text='<%# GBmethod.ConvertToFloat(Eval("NetAmt").ToString(),1) %>'></asp:Label>
                                            </div>
                                        </ItemTemplate>
                                        <FooterStyle HorizontalAlign="Right" />
                                        <FooterTemplate>
                                            <asp:Label ID="lblTotNetAmt" runat="server" Text=""></asp:Label>
                                        </FooterTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn AllowFiltering="false" SortExpression="LeftOverAmt" UniqueName="LeftOverAmt">
                                        <HeaderStyle HorizontalAlign="Center" Width="40px" />
                                        <HeaderTemplate>
                                            <asp:LinkButton ID="lblLeftOverLac" runat="server" CommandName="Sort" Text="LeftOver (Lac)" CommandArgument="LeftOverAmt" />
                                        </HeaderTemplate>
                                        <ItemStyle HorizontalAlign="Right" Width="40px" />
                                        <ItemTemplate>
                                            <div>
                                                <asp:Label ID="lblLeftAmt" runat="server" Text='<%# GBmethod.ConvertToFloat(Eval("LeftOverAmt").ToString(),1) %>'></asp:Label>
                                            </div>
                                        </ItemTemplate>
                                        <FooterStyle HorizontalAlign="Right" />
                                        <FooterTemplate>
                                            <asp:Label ID="lblTotLeftAmt" runat="server" Text=""></asp:Label>
                                        </FooterTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn AllowFiltering="false" Visible="false">
                                        <ItemStyle HorizontalAlign="Right" />
                                        <ItemTemplate>
                                            <asp:LinkButton ID="LnkKeyDetail" runat="server" Text="Detail"
                                                CommandName="KeyDetail" CommandArgument='<%# Eval("KeyValue") %>' OnClick="LnkKeyDetail_Click" />
                                            <asp:HiddenField ID="HKey_Number" runat="server" Value='<%# Eval("Key_Number") %>' />
                                            <asp:Label ID="lbl_Key_Number" runat="server" Text='<%# Eval("Key_Number") %>' Visible="false" />
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                </Columns>
                                <HeaderStyle Font-Bold="true" />
                            </MasterTableView>
                            <FilterMenu EnableTheming="True" Skin="Telerik">
                                <CollapseAnimation Duration="200" Type="OutQuint" />
                            </FilterMenu>
                        </telerik:RadGrid>

                        <%--===============================================================================================================--%>
                        <telerik:RadGrid ID="GvOCRPRINT"
                            runat="server" Skin="Office2007" AutoGenerateColumns="False"
                            AllowSorting="false" ShowFooter="false" AllowAutomaticUpdates="True" AllowFilteringByColumn="true">
                            <HeaderContextMenu EnableTheming="True">
                                <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                            </HeaderContextMenu>
                            <ClientSettings>
                                <Scrolling UseStaticHeaders="true" AllowScroll="true" ScrollHeight="370px"></Scrolling>
                            </ClientSettings>
                            <GroupPanel Text="">
                            </GroupPanel>
                            <MasterTableView AutoGenerateColumns="False" DataKeyNames="Key_number" GroupsDefaultExpanded="False">
                                <RowIndicatorColumn>
                                    <HeaderStyle Width="20px"></HeaderStyle>
                                </RowIndicatorColumn>
                                <ExpandCollapseColumn Display="False">
                                    <HeaderStyle Width="20px"></HeaderStyle>
                                </ExpandCollapseColumn>
                                <FooterStyle BackColor="Gray" ForeColor="White" />
                                <Columns>
                                    <telerik:GridTemplateColumn AllowFiltering="false" UniqueName="Check">
                                        <HeaderStyle Width="25px" HorizontalAlign="Center" />
                                        <HeaderTemplate>
                                            <asp:CheckBox ID="ChkSelectAll" runat="server" onclick="Checked(this,1);" />
                                        </HeaderTemplate>
                                        <HeaderStyle HorizontalAlign="Center"></HeaderStyle>
                                        <ItemStyle HorizontalAlign="Left" Width="25px" />
                                        <ItemTemplate>
                                            <asp:CheckBox ID="ChkSelect" runat="server" CssClass="center-bg" />
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn AutoPostBackOnFilter="true" UniqueName="Premises" HeaderStyle-Width="66px"
                                        CurrentFilterFunction="Contains" ItemStyle-Width="66px" FilterControlWidth="40px" DataField="pREMISES" SortExpression="pREMISES">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <HeaderTemplate>
                                            <table>
                                                <tr>
                                                    <td style="text-align: center;">
                                                        <asp:LinkButton ID="lblPremises" runat="server" CommandName="Sort" Text="Premises" CommandArgument="pREMISES" />
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemStyle HorizontalAlign="Left" />
                                        <ItemTemplate>
                                            <div>
                                                <asp:Label ID="LblpREMISES" runat="server" Text='<%#Eval("pREMISES") %>'></asp:Label>
                                            </div>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridBoundColumn HeaderText="OCR NO." UniqueName="OCRNO" ItemStyle-HorizontalAlign="Left" DataField="OCRNO" ItemStyle-Width="65px" HeaderStyle-Width="65px"
                                        AutoPostBackOnFilter="false" AllowFiltering="false">
                                        <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                    </telerik:GridBoundColumn>

                                    <telerik:GridBoundColumn HeaderText="Ship. Date" UniqueName="ShippedDate" ItemStyle-HorizontalAlign="Left" DataField="Final_Ship_Date" ItemStyle-Width="65px" HeaderStyle-Width="65px"
                                        AutoPostBackOnFilter="false" AllowFiltering="false">
                                        <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                    </telerik:GridBoundColumn>
                                    <telerik:GridTemplateColumn AutoPostBackOnFilter="true" UniqueName="Buyer" HeaderStyle-Width="80px"
                                        CurrentFilterFunction="Contains" ItemStyle-Width="80px" FilterControlWidth="50px" DataField="BuyerName" SortExpression="BuyerName">
                                        <HeaderStyle HorizontalAlign="Left" />
                                        <HeaderTemplate>
                                            <table>
                                                <tr>
                                                    <td style="text-align: center; width: 100%">
                                                        <asp:LinkButton ID="lblBuyerName" runat="server" CommandName="Sort" Text="Buyer Name" CommandArgument="BuyerName" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="text-align: right; width: 100%">
                                                        <asp:CheckBox ID="ChkBuyerName" runat="server" Visible="false" />
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemStyle HorizontalAlign="Left" />
                                        <ItemTemplate>
                                            <div>
                                                <asp:Label ID="LblBuyerName" runat="server" Text='<%#Eval("BuyerName") %>'></asp:Label>
                                            </div>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn AutoPostBackOnFilter="true" UniqueName="Brand" HeaderStyle-Width="80px"
                                        CurrentFilterFunction="Contains" ItemStyle-Width="80px" FilterControlWidth="50px" DataField="Brand" SortExpression="Brand">
                                        <HeaderStyle HorizontalAlign="Left" />
                                        <HeaderTemplate>
                                            <table>
                                                <tr>
                                                    <td style="text-align: center;">
                                                        <asp:LinkButton ID="lblBrand" runat="server" CommandName="Sort" Text="Brand" CommandArgument="Brand" />
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemStyle HorizontalAlign="Left" />
                                        <ItemTemplate>
                                            <div>
                                                <asp:Label ID="LblBrand" runat="server" Text='<%#Eval("Brand") %>'></asp:Label>
                                            </div>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn AutoPostBackOnFilter="true" UniqueName="Style" HeaderStyle-Width="70px"
                                        CurrentFilterFunction="Contains" ItemStyle-Width="70px" FilterControlWidth="50px" DataField="StyleNo" SortExpression="StyleNo">
                                        <HeaderStyle HorizontalAlign="Left" />
                                        <HeaderTemplate>
                                            <table>
                                                <tr>
                                                    <td style="text-align: center;">
                                                        <asp:LinkButton ID="lblStyle" runat="server" CommandName="Sort" Text="Style" CommandArgument="StyleNo" ToolTip="" />
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemStyle HorizontalAlign="Left" Width="70px" />
                                        <ItemTemplate>
                                            <div>
                                                <asp:HiddenField ID="hd_StyleImage" runat="server" Value='<%#Eval("StyleImage") %>' />
                                                <asp:Label ID="LblStyleNo" runat="server" Text='<%#Eval("StyleNo") %>'></asp:Label>
                                            </div>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn AutoPostBackOnFilter="true" UniqueName="Merchant" HeaderStyle-Width="80px"
                                        CurrentFilterFunction="Contains" ItemStyle-Width="80px" FilterControlWidth="40px" DataField="Merchant" SortExpression="Merchant">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <HeaderTemplate>
                                            <table>
                                                <tr>
                                                    <td style="text-align: center;">
                                                        <asp:LinkButton ID="lblMerchant" runat="server" CommandName="Sort" Text="Merchant" CommandArgument="Merchant" />
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemStyle HorizontalAlign="Left" Width="80px" />
                                        <ItemTemplate>
                                            <div>
                                                <asp:Label ID="LblMerchant" runat="server" Text='<%#Eval("Merchant") %>'></asp:Label>
                                            </div>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn AllowFiltering="false" SortExpression="Quantity">
                                        <HeaderStyle HorizontalAlign="Center" Width="70" />
                                        <HeaderTemplate>
                                            <asp:LinkButton ID="lblOrderQty" runat="server" CommandName="Sort" Text=" Order Qty" CommandArgument="Quantity" />
                                        </HeaderTemplate>
                                        <ItemStyle HorizontalAlign="Right" Width="70" />
                                        <ItemTemplate>
                                            <div>
                                                <asp:Label ID="LblOrder" runat="server" Text='<%#Eval("Quantity") %>'></asp:Label>
                                            </div>
                                        </ItemTemplate>
                                        <FooterStyle HorizontalAlign="Right" Width="70" />
                                        <FooterTemplate>
                                            <asp:Label ID="LblTotQty" runat="server"></asp:Label>
                                        </FooterTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn AllowFiltering="false" SortExpression="CutQty">
                                        <HeaderStyle HorizontalAlign="Center" Width="60" />
                                        <HeaderTemplate>
                                            <asp:LinkButton ID="lblCutQty" runat="server" CommandName="Sort" Text="Cut Qty" CommandArgument="CutQty" />
                                        </HeaderTemplate>
                                        <ItemStyle HorizontalAlign="Right" Width="60" />
                                        <ItemTemplate>
                                            <div>
                                                <asp:Label ID="LblCutQty" runat="server" Text='<%#Eval("CutQty") %>'></asp:Label>
                                            </div>
                                        </ItemTemplate>
                                        <FooterStyle HorizontalAlign="Right" Width="60" />
                                        <FooterTemplate>
                                            <asp:Label ID="LblTotCutQty" runat="server"></asp:Label>
                                        </FooterTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderText="Shipped" AllowFiltering="false" SortExpression="Shipped_Quantity">
                                        <HeaderStyle HorizontalAlign="Center" Width="60" />
                                        <HeaderTemplate>
                                            <asp:LinkButton ID="lblShipQty" runat="server" CommandName="Sort" Text="Ship Qty" CommandArgument="Shipped_Quantity" />
                                        </HeaderTemplate>
                                        <ItemStyle HorizontalAlign="Right" Width="60" />
                                        <ItemTemplate>
                                            <div>
                                                <asp:Label ID="LblShip" runat="server" Text='<%#Eval("Shipped_Quantity") %>'></asp:Label>
                                            </div>
                                        </ItemTemplate>
                                        <FooterStyle HorizontalAlign="Right" Width="60" />
                                        <FooterTemplate>
                                            <asp:Label ID="LblTotShippedQty" runat="server"></asp:Label>
                                        </FooterTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn AllowFiltering="false" SortExpression="CutPer">
                                        <HeaderStyle HorizontalAlign="Center" Width="50px" />
                                        <HeaderTemplate>
                                            <asp:LinkButton ID="lblCuttoShip" runat="server" CommandName="Sort" Text="Cut to Ship. %" CommandArgument="CutPer" />
                                        </HeaderTemplate>
                                        <ItemStyle HorizontalAlign="Right" Width="50px" />
                                        <ItemTemplate>
                                            <div>
                                                <asp:Label ID="LblCutPer" runat="server" Text='<%#Eval("CutPer") %>'></asp:Label>
                                            </div>
                                        </ItemTemplate>
                                        <FooterStyle HorizontalAlign="Right" />
                                        <FooterTemplate>
                                            <asp:Label ID="LblCutPer" runat="server"></asp:Label>
                                        </FooterTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn AllowFiltering="false" SortExpression="Avg_Rate_Nu">
                                        <HeaderStyle HorizontalAlign="Center" Width="60" />
                                        <HeaderTemplate>
                                            <asp:LinkButton ID="lblFOB" runat="server" CommandName="Sort" Text="FOB" CommandArgument="Avg_Rate_Nu" />
                                        </HeaderTemplate>
                                        <ItemStyle HorizontalAlign="Right" Width="60" />
                                        <ItemTemplate>
                                            <div>
                                                <asp:Label ID="LblAvg" runat="server" Text='<%#Eval("Avg_Rate_Nu") %>'></asp:Label>
                                                <asp:Label ID="LblCurrency" runat="server" Text='<%#Eval("Currency_type") %>'></asp:Label>
                                            </div>
                                        </ItemTemplate>
                                        <FooterStyle Width="60" />
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridBoundColumn HeaderText="Conv" UniqueName="ECurr_Conv" DataField="ECurr_Conv" ItemStyle-HorizontalAlign="Right"
                                        AllowFiltering="false">
                                        <HeaderStyle Width="40" />
                                        <ItemStyle HorizontalAlign="Right" Width="40"></ItemStyle>
                                    </telerik:GridBoundColumn>
                                    <telerik:GridTemplateColumn AllowFiltering="false" SortExpression="BudCost" UniqueName="BudCost">
                                        <HeaderStyle HorizontalAlign="Center" Width="40" />
                                        <HeaderTemplate>
                                            <asp:LinkButton ID="lblFOBInr" runat="server" CommandName="Sort" Text="FOB (Inr)" CommandArgument="BudCost" />
                                        </HeaderTemplate>
                                        <ItemStyle HorizontalAlign="Right" Width="40" />
                                        <FooterStyle HorizontalAlign="Right" Width="40px" />
                                        <ItemTemplate>
                                            <div>
                                                <asp:Label ID="lblBudCost" runat="server" Text='<%#Eval("BudCost") %>'></asp:Label>
                                            </div>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <div>
                                                <asp:Label ID="lbl_TotalFOB" runat="server"></asp:Label>
                                            </div>
                                        </FooterTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn AllowFiltering="false" SortExpression="TActual" UniqueName="TActual">
                                        <HeaderStyle HorizontalAlign="Center" Width="40" />
                                        <HeaderTemplate>
                                            <asp:LinkButton ID="lblActualInr" runat="server" CommandName="Sort" Text=" Cost (Inr)" CommandArgument="TActual" />
                                        </HeaderTemplate>
                                        <ItemStyle HorizontalAlign="Right" Width="40px" />
                                        <FooterStyle HorizontalAlign="Right" Width="40px" />
                                        <ItemTemplate>
                                            <div>
                                                <asp:Label ID="lblActCost" runat="server" Text='<%#Eval("TActual") %>'></asp:Label>
                                            </div>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <div>
                                                <asp:Label ID="lblTotalCost" runat="server"></asp:Label>
                                            </div>
                                        </FooterTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn AllowFiltering="false" SortExpression="Net" UniqueName="Net">
                                        <HeaderStyle HorizontalAlign="Center" Width="40px" />
                                        <HeaderTemplate>
                                            <asp:LinkButton ID="lblNetInr" runat="server" CommandName="Sort" Text="  Net (Inr)" CommandArgument="Net" />
                                        </HeaderTemplate>
                                        <ItemStyle HorizontalAlign="Right" Width="40px" />
                                        <FooterStyle HorizontalAlign="Right" Width="40px" />
                                        <ItemTemplate>
                                            <div>
                                                <asp:Label ID="lblNet" runat="server" Text='<%# Eval("Net") %>'></asp:Label>
                                            </div>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <div>
                                                <asp:Label ID="lblTotalNet" runat="server"></asp:Label>
                                            </div>
                                        </FooterTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn AllowFiltering="false" ShowSortIcon="true" SortExpression="NetPer" UniqueName="NetPer">
                                        <HeaderStyle HorizontalAlign="Center" Width="40px" />
                                        <HeaderTemplate>
                                            <asp:LinkButton ID="lblNetper" runat="server" CommandName="Sort" Text="Net (%)" CommandArgument="NetPer" />
                                        </HeaderTemplate>
                                        <ItemStyle HorizontalAlign="Right" Width="40px" />
                                        <FooterStyle HorizontalAlign="Right" Width="40px" />

                                        <ItemTemplate>
                                            <div>
                                                <asp:Label ID="lblNetPer" runat="server" Text='<%# Eval("NetPer") %>'></asp:Label>
                                            </div>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <div>
                                                <asp:Label ID="lbl_TotalNetPer" runat="server"></asp:Label>
                                            </div>
                                        </FooterTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn AllowFiltering="false" SortExpression="BudAmt" UniqueName="BudAmt">
                                        <HeaderStyle HorizontalAlign="Center" Width="40px" />
                                        <HeaderTemplate>
                                            <asp:LinkButton ID="lblSaleLac" runat="server" CommandName="Sort" Text="Sale (Lac)" CommandArgument="BudAmt" />
                                        </HeaderTemplate>
                                        <ItemStyle HorizontalAlign="Right" Width="40px" />
                                        <ItemTemplate>
                                            <div>
                                                <asp:Label ID="lblBudAm" runat="server" Text='<%# Eval("BudAmt") %>'></asp:Label>
                                            </div>
                                        </ItemTemplate>
                                        <FooterStyle HorizontalAlign="Right" />
                                        <FooterTemplate>
                                            <asp:Label ID="lblTotBudAm" runat="server" Text=""></asp:Label>
                                        </FooterTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn AllowFiltering="false" SortExpression="ActAmt" UniqueName="ActAmt">
                                        <HeaderStyle HorizontalAlign="Right" Width="40px" />
                                        <HeaderTemplate>
                                            <asp:LinkButton ID="lblCostLac" runat="server" CommandName="Sort" Text="Cost (Lac)" CommandArgument="ActAmt" />
                                        </HeaderTemplate>
                                        <ItemStyle HorizontalAlign="Right" />
                                        <ItemTemplate>
                                            <div>
                                                <asp:Label ID="lblActAmt" runat="server" Text='<%# Eval("ActAmt") %>'></asp:Label>
                                            </div>
                                        </ItemTemplate>
                                        <FooterStyle HorizontalAlign="Right" />
                                        <FooterTemplate>
                                            <asp:Label ID="lblTotActAmt" runat="server" Text=""></asp:Label>
                                        </FooterTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn AllowFiltering="false" SortExpression="NetAmt" UniqueName="NetAmt">
                                        <HeaderStyle HorizontalAlign="Center" Width="40px" />
                                        <HeaderTemplate>
                                            <asp:LinkButton ID="lblnetLac" runat="server" CommandName="Sort" Text="Net (Lac)" CommandArgument="NetAmt" />
                                        </HeaderTemplate>
                                        <ItemStyle HorizontalAlign="Right" Width="40px" />
                                        <ItemTemplate>
                                            <div>
                                                <asp:Label ID="lblNetAmt" runat="server" Text='<%# Eval("NetAmt") %>'></asp:Label>
                                            </div>
                                        </ItemTemplate>
                                        <FooterStyle HorizontalAlign="Right" />
                                        <FooterTemplate>
                                            <asp:Label ID="lblTotNetAmt" runat="server" Text=""></asp:Label>
                                        </FooterTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn AllowFiltering="false" SortExpression="LeftOverAmt" UniqueName="LeftOverAmt">
                                        <HeaderStyle HorizontalAlign="Center" Width="40px" />
                                        <HeaderTemplate>
                                            <asp:LinkButton ID="lblLeftOverLac" runat="server" CommandName="Sort" Text="LeftOver (Lac)" CommandArgument="LeftOverAmt" />
                                        </HeaderTemplate>
                                        <ItemStyle HorizontalAlign="Right" Width="40px" />
                                        <ItemTemplate>
                                            <div>
                                                <asp:Label ID="lblLeftAmt" runat="server" Text='<%# Eval("LeftOverAmt") %>'></asp:Label>
                                            </div>
                                        </ItemTemplate>
                                        <FooterStyle HorizontalAlign="Right" />
                                        <FooterTemplate>
                                            <asp:Label ID="lblTotLeftAmt" runat="server" Text=""></asp:Label>
                                        </FooterTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn AllowFiltering="false" Visible="false">
                                        <ItemStyle HorizontalAlign="Right" />
                                        <ItemTemplate>
                                            <asp:LinkButton ID="LnkKeyDetail" runat="server" Text="Detail"
                                                CommandName="KeyDetail" CommandArgument='<%# Eval("KeyValue") %>' OnClick="LnkKeyDetail_Click" />
                                            <asp:HiddenField ID="HKey_Number" runat="server" Value='<%# Eval("Key_Number") %>' />
                                            <asp:Label ID="lbl_Key_Number" runat="server" Text='<%# Eval("Key_Number") %>' Visible="false" />
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                </Columns>
                                <HeaderStyle Font-Bold="true" />
                            </MasterTableView>
                            <FilterMenu EnableTheming="True" Skin="Telerik">
                                <CollapseAnimation Duration="200" Type="OutQuint" />
                            </FilterMenu>
                        </telerik:RadGrid>

                        <%--=============================================================================================================================--%>

                        <telerik:RadGrid ID="gv_Production" Visible="false"
                            runat="server" Skin="Office2007" AutoGenerateColumns="False"
                            AllowSorting="false" ShowFooter="True" AllowAutomaticUpdates="True" AllowFilteringByColumn="true"
                            Width="1300px"
                            GroupingEnabled="False" OnNeedDataSource="gv_Production_NeedDataSource" OnItemDataBound="gv_Production_ItemDataBound" OnItemCommand="gv_Production_ItemCommand">
                            <HeaderContextMenu EnableTheming="True">
                                <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                            </HeaderContextMenu>
                            <ClientSettings>
                                <Scrolling UseStaticHeaders="true" AllowScroll="true" ScrollHeight="370px"></Scrolling>
                            </ClientSettings>
                            <GroupPanel Text="">
                            </GroupPanel>
                            <MasterTableView AutoGenerateColumns="False" DataKeyNames="Key_number" GroupsDefaultExpanded="False" AllowCustomSorting="true">
                                <RowIndicatorColumn>
                                    <HeaderStyle Width="20px"></HeaderStyle>
                                </RowIndicatorColumn>
                                <ExpandCollapseColumn Display="False">
                                    <HeaderStyle Width="20px"></HeaderStyle>
                                </ExpandCollapseColumn>
                                <FooterStyle BackColor="Gray" ForeColor="White" />
                                <Columns>
                                    <telerik:GridTemplateColumn AllowFiltering="false" UniqueName="Check">
                                        <HeaderStyle Width="25px" HorizontalAlign="Center" />
                                        <HeaderTemplate>
                                            <asp:CheckBox ID="ChkSelectAll" runat="server" onclick="Checked(this,2);" />
                                        </HeaderTemplate>
                                        <HeaderStyle HorizontalAlign="Center"></HeaderStyle>
                                        <ItemStyle HorizontalAlign="Left" Width="25px" />
                                        <ItemTemplate>
                                            <asp:CheckBox ID="ChkSelect" runat="server" CssClass="center-bg" />
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn AutoPostBackOnFilter="true" UniqueName="Premises" HeaderStyle-Width="66px"
                                        CurrentFilterFunction="Contains" ItemStyle-Width="66px" FilterControlWidth="40px" DataField="pREMISES" SortExpression="pREMISES">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <HeaderTemplate>
                                            <table>
                                                <tr>
                                                    <td style="text-align: center;">
                                                        <asp:LinkButton ID="lblPremises" runat="server" CommandName="Sort" Text="Premises" CommandArgument="pREMISES" />
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemStyle HorizontalAlign="Left" />
                                        <ItemTemplate>
                                            <div>
                                                <asp:Label ID="LblpREMISES" runat="server" Text='<%#Eval("pREMISES") %>'></asp:Label>
                                            </div>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridBoundColumn HeaderText="Ex. Factory Date" UniqueName="DelDate" ItemStyle-HorizontalAlign="Left" DataField="DelDate" ItemStyle-Width="65px" HeaderStyle-Width="65px"
                                        AutoPostBackOnFilter="false" AllowFiltering="false">
                                        <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                    </telerik:GridBoundColumn>
                                    <telerik:GridTemplateColumn AutoPostBackOnFilter="true" UniqueName="Buyer" HeaderStyle-Width="80px"
                                        CurrentFilterFunction="Contains" ItemStyle-Width="80px" FilterControlWidth="50px" DataField="BuyerName" SortExpression="BuyerName">
                                        <HeaderStyle HorizontalAlign="Left" />
                                        <HeaderTemplate>
                                            <asp:LinkButton ID="lblBuyerName" runat="server" CommandName="Sort" Text="Buyer Name" CommandArgument="BuyerName" />
                                        </HeaderTemplate>
                                        <ItemStyle HorizontalAlign="Left" />
                                        <ItemTemplate>
                                            <div>
                                                <asp:Label ID="LblBuyerName" runat="server" Text='<%#Eval("BuyerName") %>'></asp:Label>
                                            </div>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn AutoPostBackOnFilter="true" UniqueName="Brand" HeaderStyle-Width="80px"
                                        CurrentFilterFunction="Contains" ItemStyle-Width="80px" FilterControlWidth="50px" DataField="Brand" SortExpression="Brand">
                                        <HeaderStyle HorizontalAlign="Left" />
                                        <HeaderTemplate>
                                            <table>
                                                <tr>
                                                    <td style="text-align: center;">
                                                        <asp:LinkButton ID="lblBrand" runat="server" CommandName="Sort" Text="Brand" CommandArgument="Brand" />
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemStyle HorizontalAlign="Left" />
                                        <ItemTemplate>
                                            <div>
                                                <asp:Label ID="LblBrand" runat="server" Text='<%#Eval("Brand") %>'></asp:Label>
                                            </div>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn AutoPostBackOnFilter="true" UniqueName="Style" HeaderStyle-Width="70px"
                                        CurrentFilterFunction="Contains" ItemStyle-Width="70px" FilterControlWidth="50px" DataField="StyleNo" SortExpression="StyleNo">
                                        <HeaderStyle HorizontalAlign="Left" />
                                        <HeaderTemplate>
                                            <table>
                                                <tr>
                                                    <td style="text-align: center;">
                                                        <asp:LinkButton ID="lblStyle" runat="server" CommandName="Sort" Text="Style" CommandArgument="StyleNo" ToolTip="" />
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemStyle HorizontalAlign="Left" Width="70px" />
                                        <ItemTemplate>
                                            <div>
                                                <asp:Label ID="lbl_Key_Number" runat="server" Text='<%# Eval("Key_Number") %>' Visible="false" />
                                                <asp:HiddenField ID="hd_StyleImage" runat="server" Value='<%#Eval("StyleImage") %>' />
                                                <asp:Label ID="LblStyleNo" runat="server" Text='<%#Eval("StyleNo") %>'></asp:Label>
                                            </div>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn AutoPostBackOnFilter="true" UniqueName="Merchant" HeaderStyle-Width="80px"
                                        CurrentFilterFunction="Contains" ItemStyle-Width="80px" FilterControlWidth="40px" DataField="Merchant" SortExpression="Merchant">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <HeaderTemplate>
                                            <table>
                                                <tr>
                                                    <td style="text-align: center;">
                                                        <asp:LinkButton ID="lblMerchant" runat="server" CommandName="Sort" Text="Merchant" CommandArgument="Merchant" />
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemStyle HorizontalAlign="Left" Width="80px" />
                                        <ItemTemplate>
                                            <div>
                                                <asp:Label ID="LblMerchant" runat="server" Text='<%#Eval("Merchant") %>'></asp:Label>
                                            </div>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>



                                    <telerik:GridTemplateColumn HeaderText="Order Qty" AllowFiltering="false" ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Center" FooterStyle-HorizontalAlign="Right" ItemStyle-Width="50px" HeaderStyle-Width="50px" FooterStyle-Width="50px">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_OrderQty" runat="server" Text='<%#Eval("OrderQty") %>'></asp:Label>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:Label ID="lbl_TotalOrderQty" runat="server"></asp:Label>
                                        </FooterTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn AllowFiltering="false" SortExpression="CutToday">
                                        <HeaderStyle Width="130" />
                                        <HeaderTemplate>
                                            <table>
                                                <tr>
                                                    <td colspan="3" style="text-align: center">Cutting</td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 40px; padding-left: 0px">
                                                        <asp:LinkButton ID="lnkbtn_Cutting" runat="server" CommandName="Sort" Text="Today" CommandArgument="CutToday" />
                                                    </td>
                                                    <td style="width: 40px; padding-left: 5px">Total</td>
                                                    <td style="width: 45px; padding-left: 10px; float: right">Bal.</td>
                                                </tr>
                                            </table>

                                        </HeaderTemplate>
                                        <ItemStyle Width="130" HorizontalAlign="Center" />
                                        <ItemTemplate>
                                            <div style="width: 35px; float: left; padding-right: 5px; text-align: right;">
                                                <asp:Label ID="Lbl_CutToday" runat="server" Text='<%#Eval("CutToday") %>'></asp:Label>
                                            </div>
                                            <div style="width: 35px; float: left; padding-right: 0px; text-align: right">
                                                <asp:Label ID="lbl_CutTotal" runat="server" Text='<%#Eval("CutTotal") %>'></asp:Label>
                                            </div>
                                            <div style="width: 35px; float: right; padding-right: 5px; text-align: right">
                                                <asp:Label ID="lbl_CutBal" runat="server" Text='<%#Eval("CutBal") %>'></asp:Label>
                                            </div>
                                        </ItemTemplate>
                                        <FooterStyle Width="130" />
                                        <FooterTemplate>
                                            <div style="width: 35px; float: left; padding-right: 5px; text-align: right">
                                                <asp:Label ID="lblTotCutToday" runat="server"></asp:Label>
                                            </div>
                                            <div style="width: 35px; float: left; padding-right: 0px; text-align: right">
                                                <asp:Label ID="lblTot_CutTotal" runat="server"></asp:Label>
                                            </div>

                                        </FooterTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn AllowFiltering="false" SortExpression="StitchToday" UniqueName="Stitch">
                                        <HeaderStyle Width="130" />
                                        <HeaderTemplate>
                                            <table>
                                                <tr>
                                                    <td colspan="3" style="text-align: center">Stitching</td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 40px; padding-left: 0px">
                                                        <asp:LinkButton ID="lnkbtn_Stitching" runat="server" CommandName="Sort" Text="Today" CommandArgument="StitchToday" /></td>
                                                    <td style="width: 40px; padding-left: 5px">Total</td>
                                                    <td style="width: 45px; padding-left: 10px; float: right">Bal.</td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemStyle HorizontalAlign="Right" Width="130" />
                                        <ItemTemplate>
                                            <div style="width: 35px; float: left; padding-right: 5px; text-align: right">
                                                <asp:Label ID="Lbl_StitchToday" runat="server" Text='<%#Eval("StitchToday") %>'></asp:Label>
                                            </div>
                                            <div style="width: 35px; float: left; padding-right: 0px; text-align: right">
                                                <asp:Label ID="lbl_StitchTotal" runat="server" Text='<%#Eval("StitchTotal") %>'></asp:Label>
                                            </div>
                                            <div style="width: 35px; float: right; padding-right: 5px; text-align: right">
                                                <asp:Label ID="lbl_StitchBal" runat="server" Text='<%#Eval("StitchBal") %>'></asp:Label>
                                            </div>
                                        </ItemTemplate>
                                        <FooterStyle Width="130" />
                                        <FooterTemplate>
                                            <div style="width: 35px; float: left; padding-right: 5px; text-align: right">
                                                <asp:Label ID="LblTot_StitchToday" runat="server"></asp:Label>
                                            </div>
                                            <div style="width: 35px; float: left; padding-right: 0px; text-align: right">
                                                <asp:Label ID="lblTot_StitchTotal" runat="server"></asp:Label>
                                            </div>

                                        </FooterTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn AllowFiltering="false" SortExpression="WashToday" UniqueName="Washing">
                                        <HeaderStyle Width="130" />
                                        <HeaderTemplate>
                                            <table>
                                                <tr>
                                                    <td colspan="3" style="text-align: center">Washing</td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 40px; padding-left: 0px">
                                                        <asp:LinkButton ID="lnkbtn_Washing" runat="server" CommandName="Sort" Text="Today" CommandArgument="WashToday" />
                                                    </td>
                                                    <td style="width: 40px; padding-left: 5px">Total</td>
                                                    <td style="width: 45px; padding-left: 10px; float: right">Bal.</td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemStyle HorizontalAlign="Right" Width="130" />
                                        <ItemTemplate>
                                            <div style="width: 35px; float: left; padding-right: 5px; text-align: right">
                                                <asp:Label ID="Lbl_WashToday" runat="server" Text='<%#Eval("WashToday") %>'></asp:Label>
                                            </div>
                                            <div style="width: 35px; float: left; padding-right: 0px; text-align: right">
                                                <asp:Label ID="lbl_WashTotal" runat="server" Text='<%#Eval("WashTotal") %>'></asp:Label>
                                            </div>
                                            <div style="width: 35px; float: right; padding-right: 5px; text-align: right">
                                                <asp:Label ID="lbl_WashBal" runat="server" Text='<%#Eval("WashBal") %>'></asp:Label>
                                            </div>
                                        </ItemTemplate>
                                        <FooterStyle Width="130" />
                                        <FooterTemplate>
                                            <div style="width: 35px; float: left; padding-right: 5px; text-align: right">
                                                <asp:Label ID="LblTot_WashToday" runat="server"></asp:Label>
                                            </div>
                                            <div style="width: 35px; float: left; padding-right: 0px; text-align: right">
                                                <asp:Label ID="lblTot_WashTotal" runat="server"></asp:Label>
                                            </div>
                                        </FooterTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn AllowFiltering="false" SortExpression="FinishToday" UniqueName="Finishing">
                                        <HeaderStyle Width="130" />
                                        <HeaderTemplate>
                                            <table>
                                                <tr>
                                                    <td colspan="3" style="text-align: center">Finishing</td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 40px; padding-left: 0px">
                                                        <asp:LinkButton ID="lnkbtn_Finishing" runat="server" CommandName="Sort" Text="Today" CommandArgument="FinishToday" />
                                                    </td>
                                                    <td style="width: 40px; padding-left: 5px">Total</td>
                                                    <td style="width: 45px; padding-left: 10px; float: right">Bal.</td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemStyle HorizontalAlign="Right" Width="130" />
                                        <ItemTemplate>
                                            <div style="width: 35px; float: left; padding-right: 5px; text-align: right">
                                                <asp:Label ID="Lbl_FinishToday" runat="server" Text='<%#Eval("FinishToday") %>'></asp:Label>
                                            </div>
                                            <div style="width: 35px; float: left; padding-right: 0px; text-align: right">
                                                <asp:Label ID="lbl_FinishTotal" runat="server" Text='<%#Eval("FinishTotal") %>'></asp:Label>
                                            </div>
                                            <div style="width: 35px; float: right; padding-right: 5px; text-align: right">
                                                <asp:Label ID="lbl_FinishBal" runat="server" Text='<%#Eval("FinishBal") %>'></asp:Label>
                                            </div>
                                        </ItemTemplate>
                                        <FooterStyle Width="130" />
                                        <FooterTemplate>
                                            <div style="width: 35px; float: left; padding-right: 5px; text-align: right">
                                                <asp:Label ID="LblTot_FinishToday" runat="server"></asp:Label>
                                            </div>
                                            <div style="width: 35px; float: left; padding-right: 0px; text-align: right">
                                                <asp:Label ID="lblTot_FinishTotal" runat="server"></asp:Label>
                                            </div>
                                        </FooterTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn AllowFiltering="false" SortExpression="PackToday" UniqueName="Packing">
                                        <HeaderStyle Width="130" />
                                        <HeaderTemplate>
                                            <table>
                                                <tr>
                                                    <td colspan="3" style="text-align: center">Packing</td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 40px; padding-left: 0px">
                                                        <asp:LinkButton ID="lnkbtn_Packing" runat="server" CommandName="Sort" Text="Today" CommandArgument="PackToday" />
                                                    </td>
                                                    <td style="width: 40px; padding-left: 5px">Total</td>
                                                    <td style="width: 45px; padding-left: 10px; float: right">Bal.</td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemStyle HorizontalAlign="Right" Width="130" />
                                        <ItemTemplate>
                                            <div style="width: 35px; float: left; padding-right: 5px; text-align: right">
                                                <asp:Label ID="Lbl_PackToday" runat="server" Text='<%#Eval("PackToday") %>'></asp:Label>
                                            </div>
                                            <div style="width: 35px; float: left; padding-right: 0px; text-align: right">
                                                <asp:Label ID="lbl_PackTotal" runat="server" Text='<%#Eval("PackTotal") %>'></asp:Label>
                                            </div>
                                            <div style="width: 35px; float: right; padding-right: 5px; text-align: right">
                                                <asp:Label ID="lbl_PackBal" runat="server" Text='<%#Eval("PackBal") %>'></asp:Label>
                                            </div>
                                        </ItemTemplate>
                                        <FooterStyle Width="130" />
                                        <FooterTemplate>
                                            <div style="width: 35px; float: left; padding-right: 5px; text-align: right">
                                                <asp:Label ID="LblTot_PackToday" runat="server"></asp:Label>
                                            </div>
                                            <div style="width: 35px; float: left; padding-right: 0px; text-align: right">
                                                <asp:Label ID="lblTot_PackTotal" runat="server"></asp:Label>
                                            </div>
                                        </FooterTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridBoundColumn HeaderText="Shipped" DataField="Shipped" AllowFiltering="false">
                                        <HeaderStyle HorizontalAlign="Center" Width="55" />
                                        <ItemStyle HorizontalAlign="Right" Width="55" />
                                        <FooterStyle HorizontalAlign="Right" Width="55" />
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn HeaderText="Un Shipped" DataField="UnShipped" AllowFiltering="false">
                                        <HeaderStyle HorizontalAlign="Center" Width="55" />
                                        <ItemStyle HorizontalAlign="Right" Width="55" />
                                        <FooterStyle HorizontalAlign="Right" Width="55" />
                                    </telerik:GridBoundColumn>
                                </Columns>
                                <HeaderStyle Font-Bold="true" />
                            </MasterTableView>
                            <FilterMenu EnableTheming="True" Skin="Telerik">
                                <CollapseAnimation Duration="200" Type="OutQuint" />
                            </FilterMenu>
                        </telerik:RadGrid>
                    </div>
                </td>
            </tr>
        </table>

        <asp:CustomValidator ID="CustomValidator1" runat="server" ErrorMessage="Please select at least one record." Text="*"
            ClientValidationFunction="AlertOnButtonClick" ForeColor="#317BA8"></asp:CustomValidator>

        <asp:CustomValidator ID="CustomValidator2" runat="server" ErrorMessage="Please select at least one record." Text="*"
            ClientValidationFunction="AlertOnButtonClick2" ForeColor="#317BA8"></asp:CustomValidator>

        <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="true" ValidationGroup="ValidReq" ShowSummary="false" />

        <asp:HiddenField ID="HKeyN" runat="server" />
        <asp:HiddenField ID="HFdate" runat="server" />
        <asp:HiddenField ID="HTodate" runat="server" />

        <asp:GridView ID="GridView1" runat="server" Visible="false">
        </asp:GridView>
        <asp:GridView ID="DataGrid1" runat="server" AutoGenerateColumns="true" Visible="false" AllowPaging="false" AllowSorting="false">
        </asp:GridView>

    </ContentTemplate>
    <Triggers>
        <%--<asp:PostBackTrigger ControlID="RadMenu_Bud" /> --%>
    </Triggers>
</asp:UpdatePanel>
























