<%@ Control Language="C#" AutoEventWireup="true" Inherits="ExportOrder_UpDation_FabricCPLAvgUpdation_FabrciAvgCplWUpdation" Codebehind="FabrciAvgCplWUpdation.ascx.cs" %>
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

    .buttoncs {
        border-color: inherit;
        border-width: 1px;
        font: bold 14px Arial, Helvetica, sans-serif;
        color: gray;
        text-align: center;
        text-decoration: none;
        cursor: pointer;
        border-style: solid;
        border-collapse: collapse;
        height: 24px;
    }
</style>

<script language="JavaScript" type="text/javascript">

    function WidthChecked(btn, val) {
        var grid;
        if (val == 1) {
            grid = $find("<%=grd_ProductionAvg.ClientID %>");
        }

        var masterTable = grid.get_masterTableView();
        var btnValue = btn.checked;
        //if (btn.checked == true) {
        var lblFIT_Width1 = masterTable.get_dataItems()[0].findElement('lblFIT_Width');
        var HCheckFirstWidth = masterTable.get_dataItems()[0].findElement('HCheckFirstWidth');

        if (HCheckFirstWidth.innerHTML == "") {
            for (var i = 0; i < masterTable.get_dataItems().length; i++) {
                var lblFIT_Width = masterTable.get_dataItems()[i].findElement('lblFIT_Width');
                lblFIT_Width.value = lblFIT_Width1.value;
            }
            HCheckFirstWidth.innerHTML = lblFIT_Width1.value;

        }

    }

    function AvgChecked(btn, val) {
        var grid;
        if (val == 1) {
            grid = $find("<%=grd_ProductionAvg.ClientID %>");
        }
        var masterTable = grid.get_masterTableView();
        var btnValue = btn.checked;

        var txtFinalAvg1 = masterTable.get_dataItems()[0].findElement('txtFinalAvg');
        var HCheckFinalAvg = masterTable.get_dataItems()[0].findElement('HCheckFinalAvg');

        if (HCheckFinalAvg.innerHTML == "") {
            for (var i = 0; i < masterTable.get_dataItems().length; i++) {
                var txtFinalAvg = masterTable.get_dataItems()[i].findElement('txtFinalAvg');
                if (txtFinalAvg.value != "" && txtFinalAvg.value == "0") {
                    txtFinalAvg.value = txtFinalAvg1.value;
                }
            }
            HCheckFinalAvg.innerHTML = txtFinalAvg.value;
        }
    }

    function WastageChecked(btn, val) {
        var grid;
        if (val == 1) {
            grid = $find("<%=grd_ProductionAvg.ClientID %>");
        }

        var masterTable = grid.get_masterTableView();
        var btnValue = btn.checked;

        var txtWastage1 = masterTable.get_dataItems()[0].findElement('txtWastage');
        var HCheckWastage = masterTable.get_dataItems()[0].findElement('HCheckWastage');
        if (HCheckWastage.innerHTML == "") {
            for (var i = 0; i < masterTable.get_dataItems().length; i++) {
                var txtWastage = masterTable.get_dataItems()[i].findElement('txtWastage');
                if (txtWastage.value != "" && txtWastage.value == "0") {
                    txtWastage.value = txtWastage1.value;
                }
            }
            HCheckWastage.innerHTML = txtWastage.value;

        }

    }

<%--    function WastageChecked(btn, val) {
        var grid;
        if (val == 1) {
            grid = $find("<%=grd_ProductionAvg.ClientID %>");
        }

        var masterTable = grid.get_masterTableView();
        var btnValue = btn.checked;
        if (btn.checked == true) {
            var txtWastage1 = masterTable.get_dataItems()[0].findElement('txtWastage');
            for (var i = 0; i < masterTable.get_dataItems().length; i++) {
                var txtWastage = masterTable.get_dataItems()[i].findElement('txtWastage');
                txtWastage.value = txtWastage1.value;
            }

        }

    }--%>

    var CountRep = 0;
    function CPLChecked(btn, val) {
        if (CountRep > 1)
            return;

        var grid;
        if (val == 1) {
            grid = $find("<%=grd_ProductionAvg.ClientID %>");
        }

        var masterTable = grid.get_masterTableView();
        var btnValue = btn.checked;

        var txt_cplWastage1 = masterTable.get_dataItems()[0].findElement('txt_cplWastage');
        var HCheckcplWastage = masterTable.get_dataItems()[0].findElement('HCheckcplWastage');
        if (HCheckcplWastage.innerHTML == "") {
            for (var i = 0; i < masterTable.get_dataItems().length; i++) {
                var txt_cplWastage = masterTable.get_dataItems()[i].findElement('txt_cplWastage');
                if (txt_cplWastage.value != "" && txt_cplWastage.value == "0") {
                    txt_cplWastage.value = txt_cplWastage1.value;
                }
            }
            HCheckcplWastage.innerHTML = txt_cplWastage.value;
            CountRep += 1;
        }

    }

    function validatePP() {
        var masterTable = $find("<%=grd_ProductionAvg.ClientID%>").get_masterTableView();
        var count = masterTable.get_dataItems().length;
        var txtPrdAvg;
        var ddl_CutUom;
        var lblWidth;
        var txtWastage;
        var item;
        var Cutting_Avg;
        var txtCplWastage;
        var lblPurchaseUnit;

        //var cut_avg = parseFloat(lbl_S1.innerHTML);
        //var final_avg = parseFloat(txt_CurrentQty1.value);
        for (var i = 0; i < count; i++) {
            item = masterTable.get_dataItems()[i];

            ddl_CutUom = item.findElement("ddl_CutUom");
            lblWidth = item.findElement("lblcwidth");
            txtPrdAvg = item.findElement("txtFinalAvg");
            txtWastage = item.findElement("txtWastage");
            txtCplWastage = item.findElement("txt_cplWastage");
            Cutting_Avg = item.findElement("lblCutAvg");  //Cutting Avg.
            lblPurchaseUnit = item.findElement("lblPurchaseUnit");   //Purchase Unit

            //if (lblPurchaseUnit.innerHTML == "KGS") {

            //}
            //else {
            //    if (lblWidth.value == "0" || lblWidth.value.trim() == "") {
            //        alert('Please Enter Width');
            //        lblWidth.focus();
            //        return false;
            //    }

            //}
            //if (ddl_CutUom.value == "0") {
            //    alert('Please Select Cut. UOM');
            //    ddl_CutUom.focus();
            //    return false;
            //}
            if (txtPrdAvg.value == "0" || txtPrdAvg.value.trim() == "") {
                alert('Please Enter Production Avg.');
                txtPrdAvg.focus();
                return false;
            }

            if (txtPrdAvg.value.trim() != "") {

                var cut_avg = parseFloat(Cutting_Avg.innerHTML);
                var per = cut_avg - ((cut_avg * 10) / 100);
                var perGreater = cut_avg + ((cut_avg * 10) / 100);

                if (txtPrdAvg.value > per) {

                }
                else {
                    alert('FIT Avg.(' + txtPrdAvg.value + ') Is Less Than 10% Of Sample Avg.(' + per + ') ');
                    txtPrdAvg.focus();
                    return false;
                }
                if (txtPrdAvg.value < perGreater) {

                }
                else {

                    alert('FIT Avg.(' + txtPrdAvg.value + ') Is Greater Than 10% Of Sample Avg.(' + perGreater + ') ');
                    txtPrdAvg.focus();
                    return false;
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
                //  return false;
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
                //  return false;
            }
            if (txtCplWastage.value.trim() > 20) {
                alert("CPL Wastage Can Not Be Greater Than 20% .");
                txtCplWastage.value = "0";
                txtCplWastage.focus();
                //  return false;
            }

        }
    }

    var digitsOnly = /[1234567890]/g;
    var integerOnly = /[0-9\.]/g;
    var alphaOnly = /[A-Za-z]/g;
    var usernameOnly = /[0-9A-Za-z\._-]/g;

    function restrictInput(myfield, e, restrictionType, checkdot) {
        if (!e) var e = window.event
        if (e.keyCode) code = e.keyCode;
        else if (e.which) code = e.which;
        var character = String.fromCharCode(code);

        if (myfield.value == "" && code == 46) { this.blur(); return false; }

        // if user pressed esc... remove focus from field...
        if (code == 27 || code == 36 || code == 37 || code == 38 || code == 40) { this.blur(); return false; }

        // ignore if the user presses other keys
        // strange because code: 39 is the down key AND ' key...
        // and DEL also equals .
        if (!e.ctrlKey && code != 9 && code != 8 && code != 36 && code != 37 && code != 38 && (code != 39 || (code == 39 && character == "'")) && code != 40) {
            if (character.match(restrictionType)) {
                if (checkdot == "checkdot") {
                    return !isNaN(myfield.value.toString() + character);
                } else {
                    return true;
                }
            } else {
                return false;
            }
        }
    }



    function MaxValues() {
        alert('sadfasdfasd');
    }
</script>

<table>
    <tr>
        <td>

            <%--<asp:ModalPopupExtender ID="ShowUserInfoModalPopUp" runat="server" BackgroundCssClass="modalBackGround" PopupControlID="pnlmain" BehaviorID="ShowUserInfoModalPopUp" DropShadow="true" TargetControlID="TargetButton" RepositionMode="RepositionOnWindowResizeAndScroll"  Y="25">
            </asp:ModalPopupExtender>--%>

            <asp:Panel ID="pnlmain" runat="server" BackColor="WhiteSmoke">
                <asp:Panel ID="UserInfoPanel" runat="server" ScrollBars="Vertical" Height="600px" CssClass="BorderStyle">

                    <%--  <asp:UpdatePanel ID="UserInfoUpdatePanel" runat="server" UpdateMode="Conditional">
                <ContentTemplate>--%>
                    <%--<uc1:Production_Avg runat="server" ID="Production_Avg" Visible="false" />--%>
                    <table>
                        <tr>
                            <td>
                                <table style="width: 1060px">
                                    <tr>
                                        <td style="width: 333px" class="Label">FIT Closure Avg.</td>
                                        <td style="width: 333px"></td>
                                        <td style="width: 334px; font-family: Calibri; font-size: 13px; color: red; text-align: right;">Don't Include Wastage In Cut Avg.</td>
                                    </tr>
                                    <tr>
                                        <td style="width: 333px; font-family: Verdana; font-weight: bold; font-size: 11px;">Style :
                                            <asp:Label ID="lblStyle" runat="server" Text="Label"></asp:Label>
                                        </td>
                                        <td style="width: 333px; font-family: Calibri; font-size: 14px; color: red; text-align: center"><%--(Please Lock Avg Before PD File Transfer Completion)--%>

                                        </td>
                                        <td style="width: 334px; font-family: Calibri; font-size: 13px; text-align: right;">
                                            <asp:CheckBox ID="ChkLock" runat="server" Text="Lock Fit Avg" Visible="false" />
                                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                            <asp:Button ID="btnFinalSave" runat="server" CssClass="buttoncs" Text="Save" OnClientClick=" return validatePP()" OnClick="btnFinalSave_Click" />
                                            <asp:Button ID="btnclose" runat="server" CssClass="buttoncs" Text="Close" Visible="false" OnClick="btnclose_Click" />
                                        </td>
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
                                <telerik:RadGrid ID="grd_ProductionAvg" runat="server" Skin="Office2007" Height="530px" AutoGenerateColumns="false" OnItemDataBound="grd_ProductionAvg_ItemDataBound">
                                    <MasterTableView>
                                        <RowIndicatorColumn>
                                            <HeaderStyle Width="20px" />
                                        </RowIndicatorColumn>
                                        <ExpandCollapseColumn>
                                            <HeaderStyle Width="20px" />
                                        </ExpandCollapseColumn>
                                        <Columns>
                                            <telerik:GridTemplateColumn HeaderText="Fabric">
                                                <HeaderStyle Font-Bold="true" Width="120px" />
                                                <ItemStyle Width="120px" />
                                                <ItemTemplate>
                                                    <asp:Label ID="lblkeyNoFF" runat="server" Text='<%#Eval("Key_number") %>' Visible="false"></asp:Label>
                                                    <asp:Label ID="lblFabric" runat="server" Text='<%#Eval("FABRIC") %>'></asp:Label>
                                                    <asp:Label ID="lblfabid" runat="server" Text='<%#Eval("FabricID") %>' Visible="false"></asp:Label>
                                                    <asp:Label ID="lblStyle_fab_ID" runat="server" Text='<%#Eval("Style_fab_ID") %>' Visible="false"></asp:Label>
                                                    <asp:Label ID="lblMatType" runat="server" Text='<%#Eval("MatType") %>' Visible="false"></asp:Label>
                                                    <asp:Label ID="lblSizeID" runat="server" Text='<%#Eval("SizeID") %>' Visible="false"></asp:Label>
                                                    <asp:Label ID="lblStyleID" runat="server" Text='<%#Eval("EDPStyle") %>' Visible="false"></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="Print">
                                                <HeaderStyle Font-Bold="true" Width="30px" />
                                                <ItemStyle Width="30px" />
                                                <ItemTemplate>
                                                    <asp:Label ID="lblPrint" runat="server" Text='<%#Eval("printName") %>'></asp:Label>
                                                    <asp:Label ID="lblprintid" runat="server" Text='<%#Eval("PrintID") %>' Visible="false"></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="Colour">
                                                <HeaderStyle Font-Bold="true" Width="30px" />
                                                <ItemStyle Width="30px" />
                                                <ItemTemplate>
                                                    <asp:Label ID="lblcolour" runat="server" Text='<%#Eval("colourName") %>'></asp:Label>
                                                    <asp:Label ID="lblcolourid" runat="server" Text='<%#Eval("ColorID") %>' Visible="false"></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="Quality">
                                                <HeaderStyle Font-Bold="true" Width="30px" />
                                                <ItemStyle Width="30px" />
                                                <ItemTemplate>
                                                    <asp:Label ID="lblQuality" runat="server" Text='<%#Eval("qualityName") %>'></asp:Label>
                                                    <asp:Label ID="lblqualityId" runat="server" Text='<%#Eval("QualityID") %>' Visible="false"></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="Cuttable Width">
                                                <HeaderStyle Font-Bold="true" Width="20px" />
                                                <ItemStyle Width="20px" />
                                                <ItemTemplate>
                                                    <asp:Label ID="lblcwidth" runat="server" Text='<%#Eval("width") %>'></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="Fabric Type">
                                                <HeaderStyle Font-Bold="true" Width="30px" />
                                                <ItemStyle Width="30px" />
                                                <ItemTemplate>
                                                    <asp:Label ID="lblFtype" runat="server" Text='<%#Eval("Fabric_type") %>'></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="Processed Fabric">
                                                <HeaderStyle Font-Bold="true" Width="30px" />
                                                <ItemStyle Width="30px" />
                                                <ItemTemplate>
                                                    <asp:Label ID="lblProcessFabric" runat="server" Text='<%#Eval("Fab_Acc_Process") %>'></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="Purchase Type">
                                                <HeaderStyle Font-Bold="true" Width="30px" />
                                                <ItemStyle Width="30px" />
                                                <ItemTemplate>
                                                    <asp:Label ID="lblPurchaseType" runat="server" Text='<%#Eval("purchase_TypeName") %>'>
                                                    </asp:Label>
                                                    <%-- <asp:Label ID="lblpid" runat="server" Text='<%#Eval("Purchase_type") %>' Visible="false"></asp:Label>--%>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="Cons Unit">
                                                <HeaderStyle Font-Bold="true" Width="50px" />
                                                <ItemStyle Width="30px" />
                                                <ItemTemplate>
                                                    <asp:Label ID="lblconsUnit" runat="server" Text='<%#Eval("iunitName") %>'>
                                                    </asp:Label>
                                                    <asp:Label ID="lblunitId" runat="server" Text='<%#Eval("iunit") %>' Visible="false"></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="Purchase Unit">
                                                <HeaderStyle Font-Bold="true" Width="30px" />
                                                <ItemStyle Width="30px" />
                                                <ItemTemplate>
                                                    <asp:Label ID="lblPurchaseUnit" runat="server" Text='<%#Eval("punitName") %>'></asp:Label>
                                                    <asp:Label ID="lblpunitid" runat="server" Text='<%#Eval("Punit") %>' Visible="false"></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="Width">
                                                <HeaderStyle Font-Bold="true" Width="40px" />
                                                <ItemStyle Width="20px" />
                                                <HeaderTemplate>
                                                    Width <%--<asp:CheckBox ID="ChkcopyRows" runat="server" ToolTip="Copy Width. " onclick="WidthChecked(this,1);" />--%>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:HiddenField ID="HCheckFirstWidth" runat="server" Value='<%#Eval("Fit_Width") %>' />
                                                    <asp:TextBox ID="lblFIT_Width" runat="server" CssClass="text" MaxLength="4" onblur="WidthChecked(this,1);" onkeypress="return restrictInput(this, event, integerOnly);" Text='<%#Eval("Fit_Width") %>' Width="40px"></asp:TextBox>

                                                    <%-- <asp:RangeValidator ID="RangeValidator4" runat="server" ValidationGroup="btnFinalSave" ControlToValidate="lblFIT_Width" Display="Dynamic" ErrorMessage="Value must be less than  10!" MaximumValue="10" MinimumValue="0.0" Type="Double"></asp:RangeValidator>--%>
                                                    <%--<asp:Label ID="lblcutuom" runat="server" Text='<%#Eval("Final_UOM") %>' Visible="false"></asp:Label><asp:Label ID="lbluom" runat="server" Text='<%#Eval("UOM") %>' Visible="false"></asp:Label>--%>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <%--   <telerik:GridTemplateColumn HeaderText="Cut Type">
                                                <HeaderStyle Width="60px" Font-Bold="true" />
                                                <ItemStyle Width="30px" />
                                                <ItemTemplate>
                                                    <asp:DropDownList ID="ddl_Palla" runat="server" CssClass="B_DropDown">
                                                        <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>
                                                        <asp:ListItem Text="END PALLA" Value="1"></asp:ListItem>
                                                    </asp:DropDownList><asp:Label ID="lblEndPalla" runat="server" Visible="false" Text='<%#Eval("Cut_Type") %>'></asp:Label></ItemTemplate>
                                            </telerik:GridTemplateColumn>--%>
                                            <telerik:GridTemplateColumn>
                                                <HeaderStyle Font-Bold="true" HorizontalAlign="Center" Width="60px" />
                                                <HeaderTemplate>
                                                    FIT Avg.
                                                     <%--                                                       <asp:CheckBox ID="ChkcopyRowsAvg" runat="server" ToolTip="Copy Width. " onclick="AvgChecked(this,1);" />--%>
                                                </HeaderTemplate>
                                                <ItemStyle HorizontalAlign="Right" Width="50px" />
                                                <ItemTemplate>
                                                    <%--<asp:Label ID="lbl_RevisedCutAvg" runat="server" Text='<%#Eval("revised_cutting_avg") %>' CssClass="hide"></asp:Label>--%><%--<asp:Label ID="lblFinalAvg" runat="server" Text='<%#Eval("Final_Avg") %>' Visible="false"></asp:Label>--%>

                                                    <asp:Label ID="lblCutAvg" runat="server" Text='<%#Eval("cutting_avg") %>' CssClass="hide"></asp:Label>

                                                    <asp:HiddenField ID="HCheckFinalAvg" runat="server" Value='<%#Eval("Fit_Avg") %>' />
                                                    <asp:TextBox ID="txtFinalAvg" runat="server" CssClass="text" MaxLength="6" onblur="AvgChecked(this,1);" onkeypress="return restrictInput(this, event, integerOnly);" Text='<%#Eval("Fit_Avg") %>' Width="40px"></asp:TextBox>

                                                    <asp:RangeValidator ID="RangeValidator3" runat="server" ValidationGroup="btnFinalSave" ControlToValidate="txtFinalAvg" Display="Dynamic" ErrorMessage="Value must be less than  10!" MaximumValue="10" MinimumValue="0.0" SetFocusOnError="true" Type="Double"></asp:RangeValidator>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                            <%--  <telerik:GridTemplateColumn HeaderText="UOM">
                                                <HeaderStyle Width="60px" Font-Bold="true" />
                                                <ItemStyle Width="30px" />
                                                <ItemTemplate>
                                                    <asp:DropDownList ID="ddl_CutUom" runat="server" CssClass="B_DropDown">
                                                        <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>
                                                        <asp:ListItem Text="KGS" Value="5"></asp:ListItem>
                                                        <asp:ListItem Text="MTR" Value="2"></asp:ListItem>
                                                        <asp:ListItem Text="YRD" Value="14"></asp:ListItem>
                                                    </asp:DropDownList>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>--%>

                                            <telerik:GridTemplateColumn HeaderStyle-Width="80px" HeaderText="Layer/Fabric Wastage (In %)">
                                                <HeaderStyle Font-Bold="true" />
                                                <ItemStyle HorizontalAlign="Right" />
                                                <HeaderTemplate>
                                                    Layer/Fabric Wastage (In %) <%--  <asp:CheckBox ID="ChkcopyRowsWastage" runat="server" ToolTip="Copy Wastage. " onclick="WastageChecked(this,1);" />--%>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:HiddenField ID="HCheckWastage" runat="server" Value='<%#Eval("Fit_Wastage") %>' />
                                                    <asp:Label ID="lblhidvalue" runat="server" CssClass="hide" />
                                                    <asp:TextBox ID="txtWastage" runat="server" CssClass="text" MaxLength="6" onblur="WastageChecked(this,1);" Text='<%#Eval("Fit_Wastage") %>' Width="40px"></asp:TextBox>
                                                    <asp:RangeValidator ID="RangeValidator2" runat="server" ValidationGroup="btnFinalSave" ControlToValidate="txtWastage" Display="Dynamic" ErrorMessage="Value must be less than  30!" MaximumValue="30" MinimumValue="0.0" Type="Double"></asp:RangeValidator>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderStyle-Width="70px" HeaderText=" CPL/Shrinkage Wastage (In %)">
                                                <HeaderStyle Font-Bold="true" />
                                                <ItemStyle HorizontalAlign="Right" />
                                                <HeaderTemplate>
                                                    CPL/Shrinkage Wastage (In %) <%--<asp:CheckBox ID="ChkcopyRowsCPL" runat="server" ToolTip="Copy Wastage. " onclick="CPLChecked(this,1);" />--%>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:HiddenField ID="HCheckcplWastage" runat="server" Value='<%#Eval("Fit_CPL_Per") %>' />
                                                    <asp:TextBox ID="txt_cplWastage" runat="server" CssClass="text" MaxLength="6" onblur="CPLChecked(this,1);" onkeypress="return restrictInput(this, event, integerOnly);" Text='<%#Eval("Fit_CPL_Per") %>' Width="40px"></asp:TextBox>
                                                    <asp:RangeValidator ID="RangeValidator1" runat="server" ValidationGroup="btnFinalSave" ControlToValidate="txt_cplWastage" Display="Dynamic" ErrorMessage="Value must be less than  30!" MaximumValue="30" MinimumValue="0.0" Type="Double"></asp:RangeValidator>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                        </Columns>
                                    </MasterTableView>
                                    <FilterMenu EnableTheming="True" Skin="Office2007">
                                        <CollapseAnimation Duration="200" Type="OutQuint" />
                                    </FilterMenu>
                                    <HeaderContextMenu EnableTheming="True" Skin="Office2007">
                                        <CollapseAnimation Duration="200" Type="OutQuint" />
                                    </HeaderContextMenu>
                                </telerik:RadGrid>



                            </td>
                        </tr>
                    </table>
                    <%--                </ContentTemplate>
            </asp:UpdatePanel>     --%>
                </asp:Panel>
                <table>
                    <tr>
                        <td align="right">
                            <table>
                                <tr>
                                    <td></td>
                                    <td><%--<asp:Button ID="btnCancel" runat="server" Text="Cancel" OnClick="btnCancel_Click" /> --%>
                                        <%--<a href="#" id="Cancel" class="buttoncs" onclick="window.close()">Cancel</a>--%>
                                        
                                    </td>
                                </tr>
                            </table>

                        </td>

                    </tr>
                </table>
            </asp:Panel>
        </td>
    </tr>
</table>
