<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="ExportOrder_UpDation_Invoice_Detail_ProdBillPassing" Codebehind="ProdBillPassing.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src="../../../JS/CommnUserControl/jquery-1.7.2.js"></script>
    <script src="../../../JS/BillPassing/ProdBillPassing-2.3.js"></script>
    <script src="../../../JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="../../../JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <link href="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>
    <link href="../../../css/BillPass/ProdBillPassing.css" rel="stylesheet" />
    <link href="../../../JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <input type="hidden" id="HCompcode" />
    <input type="hidden" id="HSelKeyNumber" value="" />
    <input type="hidden" id="HSelPoProcess" value="" />
    <input type="hidden" id="HCompany" />
    <input type="hidden" id="HFactory" />
    <input type="hidden" id="HUsername" />
    <input type="hidden" id="HCompname" />
    <input type="hidden" id="HMode" />
    <input type="hidden" id="HTabType1" value="0" />
    <input type="hidden" id="HTabType2" value="0" />
    <input type="hidden" id="HTabType3" value="0" />
    <input type="hidden" id="HPermission" />

    <input type="hidden" id="HTaxtType" />

    <div>
        <table style="width: 940px; margin-top: 10px;">
            <tr>
                <td colspan="10">
                    <div style="height: 30px;">
                        <table style="width: 100%">
                            <tr>
                                <td>
                                    <strong>
                                        <label id="LblMainHeading" style="font-size: 17px;">Production Bill Passing</label>
                                    </strong>
                                </td>
                                <td class="tdHead">Ledger# :
                                <label id="LblProdLedgNo">XXXXXXXXXXXXXXX</label>
                                </td>
                                <td class="tdHead">Ledger dt 
                                    <input type="text" id="TxtProdledgdate" class="txtbillpass" />
                                </td>
                                <td style="text-align: right;">

                                    <input type="button" id="BtnAdd" class="btnbillpass" value="Add" />
                                    <input type="button" id="BtnModify" class="btnbillpass" value="Modify" />
                                    <input type="button" id="BtnSearch" class="btnbillpass" value="Search" hidden="hidden" />
                                    <input type="button" id="BtnDelete" class="btnbillpass" value="Delete" hidden="hidden" />
                                    <input type="button" id="BtnSave" class="btnbillpass" value="Save" />
                                    <input type="button" id="BtnPrint" class="btnbillpass" value="Print" hidden="hidden" />

                                </td>
                            </tr>
                        </table>

                    </div>

                </td>
            </tr>
            <tr>
                <td>
                    <label class="custom-select">
                        <div class="select-editable" style="width: 129px; border-radius: 3px;">
                            <select id="DDLBuyer" name="D2" style="width: 130px; border-radius: 3px;">
                                <option value="0">-Select-</option>
                            </select>
                            <input id="txtBuyer" type="text" value="-Buyer-" onfocus="if(this.value.trim()=='-Buyer-') this.value='';" onblur="if(this.value.trim()=='') this.value='-Buyer-';" onclick="this.select();" />
                        </div>
                    </label>
                </td>
                <td>
                    <input type="hidden" id="HStyleId" />
                    <label class="custom-select">
                        <div class="select-editable" style="width: 129px; border-radius: 3px;">
                            <select id="DDLStyle" name="D2" style="width: 130px; border-radius: 3px;">
                                <option style="display: none"></option>
                            </select>
                            <input id="txtStyleNO" type="text" value="-Style-" onfocus="if(this.value.trim()=='-Style-') this.value='';" onblur="if(this.value.trim()=='') this.value='-Style-';" onclick="this.select();" />
                        </div>
                        <div id="DDL_Style" class="MainDdl" style="width: 175px; height: 285px; margin-top: 0px; z-index: 9990; position: absolute; display: none">
                            <div id="DVStyle" style="width: 175px; height: 285px; overflow: auto; z-index: 9990; margin-left: 2px; text-align: left; position: relative; font-family: Calibri; font-size: 13px" class="MainDiv">
                                <input id="StyleNoSelAll" onchange="CheckedStyleAll();" type="checkbox" />Select All
                                        <br />
                            </div>
                        </div>
                    </label>
                </td>
                <td>
                    <label class="custom-select">
                        <div class="select-editable" style="width: 129px; border-radius: 3px;">
                            <select id="DDLKeyNumber" name="D2" style="width: 130px; border-radius: 3px;">
                                <option style="display: none"></option>
                            </select>
                            <input id="txtKeyNumber" type="text" value="-Key Number-" onfocus="if(this.value.trim()=='-Key Number-') this.value='';" onblur="if(this.value.trim()=='') this.value='-Key Number-';" onclick="this.select();" />
                        </div>
                        <div id="DDL_KeyNumber" class="MainDdl" style="width: 175px; height: 285px; margin-top: 0px; z-index: 9990; position: absolute; display: none">
                            <div id="DVKeyNumber" style="width: 175px; height: 285px; overflow: auto; z-index: 9990; margin-left: 2px; text-align: left; position: relative; font-family: Calibri; font-size: 13px" class="MainDiv">
                                <input id="KeyNumberSelAll" onchange="CheckedKeyNumberAll();" type="checkbox" />Select All
                                        <br />
                            </div>
                        </div>
                    </label>
                </td>
                <td>
                    <label class="custom-select">
                        <div class="select-editable" style="width: 129px; border-radius: 3px;">
                            <select id="DDLJobber" name="D2" style="width: 130px; border-radius: 3px;">
                                <option value="0">-Select-</option>
                            </select>
                            <input id="txtJobber" type="text" value="-Jobber-" onfocus="if(this.value.trim()=='-Jobber-') this.value='';" onblur="if(this.value.trim()=='') this.value='-Jobber-';" onclick="this.select();" readonly="readonly" />
                        </div>
                    </label>

                </td>

                <td>
                    <input type="hidden" id="HPoProcesstype" />
                    <label class="custom-select">
                        <div class="select-editable" style="width: 129px; border-radius: 3px;">
                            <select id="DDLProcess" name="D2" style="width: 130px; border-radius: 3px;">
                                <option style="display: none"></option>
                            </select>
                            <input id="txtProcess" type="text" value="-Process-" onfocus="if(this.value.trim()=='-Process-') this.value='';" onblur="if(this.value.trim()=='') this.value='-Process-';" onclick="this.select();" readonly="readonly" />
                        </div>
                        <%-- <div id="DDL_Process" class="MainDdl" style="width: 175px; height: 285px; margin-top: 0px; z-index: 9990; position: absolute; display: none">
                            <div id="DVProcess" style="width: 175px; height: 285px; overflow: auto; z-index: 9990; margin-left: 2px; text-align: left; position: relative; font-family: Calibri; font-size: 13px" class="MainDiv">
                                <input id="ProcessSelAll" onchange="CheckedProcessAll();" type="checkbox" />Select All
                                        <br />
                            </div>
                        </div>--%>
                    </label>
                </td>

                <td>
                    <input type="hidden" id="HUnit" />
                    <label class="custom-select">
                        <div class="select-editable" style="width: 129px; border-radius: 3px;">
                            <select id="DDLUnit" name="D2" style="width: 130px; border-radius: 3px;">
                                <option style="display: none"></option>
                            </select>
                            <input id="txtUnit" type="text" value="-Unit-" onfocus="if(this.value.trim()=='-Unit-') this.value='';" onblur="if(this.value.trim()=='') this.value='-Unit-';" onclick="this.select();" readonly="readonly" />
                        </div>
                    </label>
                </td>
                <td></td>

            </tr>

            <tr>
                <td colspan="10">
                    <article>

                        <div id="tab-outer">
                            <div style="float: left; width: 500px;">
                                <ul id="tab-wrapper">
                                    <li class="active"><a href="#tab1" id="LProd">Production</a></li>
                                    <li><a href="#tab2" id="Linv">Inventory</a></li>
                                    <li><a href="#tab3" id="LInvSummary">Inventory Summary</a></li>
                                    <p style="float: right; padding-right: 30px; font-weight: bold; color: red; font-family: Calibri; font-size: 18px;">
                                        <label id="LblBillmessage" hidden="hidden">Bill has been entered in A/c</label>
                                    </p>

                                </ul>
                            </div>
                            <div style="float: left">

                                <input id="txtBillNo" type="text" value="-Bill No-" onfocus="if(this.value.trim()=='-Bill No-') this.value='';"
                                    onblur="if(this.value.trim()=='') this.value='-Bill No-';" onclick="this.select();"
                                    onkeypress="return restrictBillNo(this, event, integerOnly);" class="txtbillpass" />

                                <input id="txtBillDate" type="text" class="txtbillpass" />

                                <input id="txtHSN_CODE" type="text" placeholder="-HSN CODE-" onkeypress="return restrictInputWithnegative(this, event, integerOnly);" value="" class="txtbillpass" />
                                <input id="txtSAC_CODE" type="text" style="margin-left: 10px;" onkeypress="return restrictInputWithnegative(this, event, integerOnly);" placeholder="-SAC CODE-" value="" class="txtbillpass" />
                            </div>
                        </div>
                        <div id="tab-body">
                            <div id="tab1">
                                <table style="width: 944px; height: 175px; box-shadow: 1px 1px 5px #CCC; border-radius: 6px; border: 1px solid #CCC;"
                                    cellpaddding="0" cellspacing="0">
                                    <tr>
                                        <%--<td style="border: 1px solid #00a2e8; width: 40%; height: 150px; vertical-align: top">--%>
                                        <td style="width: 40%; height: 150px; vertical-align: top">
                                            <fieldset style="height: 150px;">
                                                <legend id="Legend1">Fabrication Order</legend>
                                                <table id="GrdOrder"></table>
                                            </fieldset>


                                        </td>
                                        <td style="width: 60%; vertical-align: top">
                                            <fieldset style="height: 150px;">
                                                <legend id="Legend2">Fabrication Receiving</legend>

                                                <table id="GrdReceiving"></table>
                                            </fieldset>
                                        </td>

                                    </tr>

                                    <tr hidden="hidden" id="ExpandAlteration">
                                        <td colspan="2">
                                            <img src="../../../images/plus1.png" id="IdExpandAlteration" />&nbsp;&nbsp;
                                            <label id="IdExpandAlterationText">Alteration Process</label>
                                        </td>
                                    </tr>

                                    <tr id="TRAlteration" hidden="hidden">
                                        <td style="vertical-align: top; height: 125px">
                                            <fieldset style="height: 125px;">
                                                <legend id="Legend3">Fabrication Alteration Order</legend>

                                                <table id="GrdAlterationOrder"></table>
                                            </fieldset>
                                        </td>
                                        <td style="vertical-align: top">
                                            <fieldset style="height: 125px;">
                                                <legend id="Legend4">Fabrication Alteration Receiving</legend>
                                                <table id="GrdAlterationReceiving"></table>
                                            </fieldset>
                                        </td>

                                    </tr>

                                    <tr hidden="hidden" id="ExpandOther">
                                        <td colspan="2">
                                            <img src="../../../images/plus1.png" id="IdExpandOther" />&nbsp;&nbsp;
                                            <label id="IdExpandText">Other Process</label>
                                        </td>
                                    </tr>
                                    <tr id="TRReturnReject" hidden="hidden">
                                        <td style="vertical-align: top; height: 125px">
                                            <fieldset style="height: 125px;">
                                                <legend id="Legend5">Fabrication Alteration Return</legend>

                                                <table id="GrdAlterationreturn"></table>
                                            </fieldset>
                                        </td>
                                        <td style="vertical-align: top">
                                            <fieldset style="height: 125px;">
                                                <legend id="Legend6">Fabrication Alteration Reject</legend>
                                                <table id="GrdAlterationReject"></table>
                                            </fieldset>
                                        </td>

                                    </tr>

                                    <tr hidden="hidden" id="ExpandProdSummary">
                                        <td colspan="2">
                                            <img src="../../../images/plus1.png" id="ImgSummary" />&nbsp;&nbsp;
                                            <label id="LblProdSummary">Production Summary</label>
                                        </td>
                                    </tr>
                                    <tr id="TRProductionSummary" hidden="hidden">
                                        <td colspan="2">
                                            <fieldset>
                                                <legend>Production Summary</legend>
                                                <table style="width: 50%">
                                                    <tr>
                                                        <td>
                                                            <label id="Summary1" class="Summary">Fabrication Order</label></td>
                                                        <td>:</td>
                                                        <td style="text-align: right">
                                                            <label id="LblFabOrder" class="Summary">0</label>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <label id="Summary2" class="Summary">Fabrication Received </label>
                                                        </td>
                                                        <td>:</td>
                                                        <td style="text-align: right">
                                                            <label id="LblFabReceived" class="Summary">0</label>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <label id="Summary3" class="Summary">Fabrication Alteration Order</label></td>
                                                        <td>:</td>
                                                        <td style="text-align: right">
                                                            <label id="LblFabAltOrder" class="Summary">0</label>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <label id="Summary4" class="Summary">Fabrication Alteration Received</label></td>
                                                        <td>:</td>
                                                        <td style="text-align: right">
                                                            <label id="LblFabAltReceived" class="Summary">0</label>
                                                        </td>
                                                    </tr>

                                                    <tr>
                                                        <td>
                                                            <label id="Summary5" class="Summary">Fabrication Alteration Return</label></td>
                                                        <td>:</td>
                                                        <td style="text-align: right">
                                                            <label id="LblFabAltReturn" class="Summary">0</label>
                                                        </td>
                                                    </tr>

                                                    <tr>
                                                        <td>
                                                            <label id="Summary6" class="Summary">Fabrication Alteration Reject</label></td>
                                                        <td>:</td>
                                                        <td style="text-align: right">
                                                            <label id="LblFabAltReject" class="Summary">0</label>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </fieldset>

                                        </td>
                                    </tr>
                                </table>


                            </div>
                            <div id="tab2" style="display: none;">
                                <table style="width: 944px; height: 266px; box-shadow: 1px 1px 5px #CCC; border-radius: 6px; border: 1px solid #CCC;"
                                    cellpaddding="0" cellspacing="0">
                                    <tr>
                                        <td style="width: 99%; height: 150px; vertical-align: top" align="center">
                                            <fieldset style="height: 150px;">
                                                <legend id="LegendInv1">Accessory Issued against</legend>
                                                <table id="GrdInventoryIssued"></table>
                                            </fieldset>
                                        </td>
                                    </tr>

                                    <tr>
                                        <td style="width: 99%; height: 150px; vertical-align: top" align="center">
                                            <fieldset style="height: 150px;">
                                                <legend id="LegendInv2">Accessory Returned</legend>
                                                <table id="GrdInventoryIssued2"></table>
                                            </fieldset>
                                        </td>
                                    </tr>
                                </table>
                            </div>
                            <div id="tab3" style="display: none;">
                                <table style="width: 944px; height: 266px; box-shadow: 1px 1px 5px #CCC; border-radius: 6px; border: 1px solid #CCC;"
                                    cellpaddding="0" cellspacing="0">
                                    <tr>

                                        <td colspan="2">
                                            <fieldset style="height: 40px; width: 882px; margin-left: 20px;">
                                                <legend id="LegendS2">Debit Note Details</legend>
                                                Debit Note.
                                                <input type="text" id="TxtDebitNote" class="txtbillpass" />

                                                Debit Date.
                                                <input type="text" id="TxtDebitDate" class="txtbillpass" />
                                                Debit Amt.
                                                <input type="text" id="TxtDebitAmt" class="txtNumericOuter" onkeypress="return restrictInput(this, event, integerOnly);" />
                                            </fieldset>
                                        </td>
                                    </tr>

                                    <tr>
                                        <td colspan="2" align="center">
                                            <table id="GrdinventorySummary"></table>

                                        </td>

                                    </tr>
                                </table>
                            </div>
                            <table id="TblDetail" style="width: 944px; height: 110px; box-shadow: 1px 1px 5px #CCC; border-radius: 6px; border: 1px solid #CCC;">
                                <tr>
                                    <td>
                                        <table>
                                            <tr>
                                                <td class="tdHead">Bill Qty&nbsp; </td>
                                                <td>

                                                    <input id="txtBiilQty" type="text" value="0" class="txtNumericOuter" readonly="readonly" onkeypress="return restrictInput(this, event, integerOnly);" /></td>
                                                <td class="tdHead">Total Discount

                                                </td>
                                                <td>
                                                    <input id="txtTotalDisc" type="text" value="0" class="txtNumericOuter" onkeypress="return restrictInput(this, event, integerOnly);" />

                                                </td>
                                                <td class="tdHead">
                                                    <%--Other Charges--%>
                                                    Total Amt.
                                                </td>
                                                <td align="right">
                                                    <%--     <input id="txtOther" type="text" value="0" class="txtNumericOuter" onkeypress="return restrictInput(this, event, integerOnly);" />--%>
                                                    <input id="TxtCalQty" type="text" value="0" class="txtNumericOuter" readonly="readonly" onkeypress="return restrictInput(this, 
event, integerOnly);" />
                                                </td>

                                            </tr>

                                            <tr>
                                                <td class="tdHead">&nbsp;</td>
                                                <td class="tdHead">&nbsp;</td>
                                                <td class="tdHead" colspan="2">Other Charges (Taxable)</td>
                                                <td class="tdHead"></td>
                                                <td align="right">
                                                    <input id="TxtFreightPer" class="txtNumericOuter" onkeypress="return restrictInput(this, event, integerOnly);" />
                                                    <%--         <input id="TxtFreightOthers" class="txtNumericOuter" onkeypress="return restrictInput(this, event, integerOnly);" readonly="readonly"/>--%>

                                                </td>
                                            </tr>

                                            <tr>
                                                <td class="tdHead">GST %</td>
                                                <td class="tdHead">CGST</td>
                                                <td class="tdHead">SGST</td>
                                                <td class="tdHead">IGST</td>
                                                <td class="tdHead">&nbsp;</td>
                                                <td>&nbsp;</td>
                                            </tr>


                                            <tr>
                                                <td class="tdHead">
                                                    <label class="custom-select">
                                                        <select id="DDLTaxType" name="D3" style="width: 75px; border-radius: 3px;">
                                                            <option value="0">-Select-</option>
                                                        </select></label></td>
                                                <td class="tdHead">
                                                    <input id="TXTCGSTvalue" class="txtNumericOuter" onkeypress="return restrictInput(this, event, integerOnly);" readonly="readonly" /></td>
                                                <td class="tdHead">
                                                    <input id="TxtSGSTvalue" class="txtNumericOuter" onkeypress="return restrictInput(this, event, integerOnly);" readonly="readonly" /></td>
                                                <td class="tdHead">
                                                    <input id="TXtIGSTValue" class="txtNumericOuter" readonly="readonly" onkeypress="return restrictInput(this, event, integerOnly);" /></td>
                                                <td class="tdHead">Total Taxes</td>
                                                <td align="right">
                                                    <input id="TxtTotalGST" class="txtNumericOuter" onkeypress="return restrictInput(this, event, integerOnly);" readonly="readonly" /></td>
                                            </tr>



                                            <tr>
                                                <td class="tdHead">&nbsp;</td>
                                                <td class="tdHead">&nbsp;</td>
                                                <td class="tdHead" colspan="3">Other Charges (Non Taxable)</td>
                                                <td align="right">
                                                    <input id="TxtOther_NT" class="txtNumericOuter" onkeypress="return restrictInput(this, event, integerOnly);" /></td>
                                            </tr>


                                            <tr>
                                                <td class="tdHead"></td>
                                                <td class="tdHead">&nbsp;</td>
                                                <td class="tdHead">Round Off</td>
                                                <td class="tdHead">
                                                    <input id="TxtRoudOff" class="txtNumericOuter" onkeypress="return restrictInputWithNegative(this, event, integerOnly);" /></td>
                                                <td class="tdHead">Total Value</td>
                                                <td align="right">
                                                    <input id="txtTotalVal" type="text" value="0" class="txtNumericOuter" readonly="readonly" onkeypress="return restrictInput(this, event, integerOnly);" /></td>
                                            </tr>

                                            <tr>
                                                <td colspan="6">
                                                    <input id="TxtRemarks" type="text" value="-Remarks-" onfocus="if(this.value.trim()=='-Remarks-') this.value='';" onblur="if(this.value.trim()=='') this.value='-Remarks-';" onclick="this.select();" class="TxtRemark" />

                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td align="center">
                                        <div style="height: 222px; width: 320px; box-shadow: 1px 1px 5px #CCC; border-radius: 6px; border: 1px solid #CCC;">
                                            <table id="GrdSummary"></table>
                                        </div>
                                    </td>
                                </tr>


                            </table>
                        </div>
                    </article>
                </td>
            </tr>
        </table>
    </div>
    <div id="DialogOpen" style="display: none">
        <table style="width: 100%">
            <tr>
                <td>

                    <label class="custom-select">
                        <div class="select-editable" style="width: 129px; border-radius: 3px;">
                            <select id="DDLSBuyer" name="D2" style="width: 130px; border-radius: 3px;">
                                <option value="0">-Select-</option>
                            </select>
                            <input id="txtSBuyer" type="text" value="-Buyer-" onfocus="if(this.value.trim()=='-Buyer-') this.value='';" onblur="if(this.value.trim()=='') this.value='-Buyer-';" onclick="this.select();" />
                        </div>
                    </label>

                    <label class="custom-select">
                        <div class="select-editable" style="width: 129px; border-radius: 3px;">
                            <select id="DDLSStyle" name="D2" style="width: 130px; border-radius: 3px;">
                                <option value="0">-Select-</option>
                            </select>
                            <input id="txtSStyle" type="text" value="-Style-" onfocus="if(this.value.trim()=='-Style-') this.value='';" onblur="if(this.value.trim()=='') this.value='-Style-';" onclick="this.select();" />
                        </div>
                    </label>

                    <label class="custom-select">
                        <div class="select-editable" style="width: 129px; border-radius: 3px;">
                            <select id="DDLSKeyNO" name="D2" style="width: 130px; border-radius: 3px;">
                                <option value="0">-Select-</option>
                            </select>
                            <input id="txtSKeyNO" type="text" value="-Key Number-" onfocus="if(this.value.trim()=='-Key Number-') this.value='';" onblur="if(this.value.trim()=='') this.value='-Key Number-';" onclick="this.select();" />
                        </div>
                    </label>
                    <label class="custom-select">
                        <div class="select-editable" style="width: 129px; border-radius: 3px;">
                            <select id="DDLSProcess" name="D2" style="width: 130px; border-radius: 3px;">
                                <option value="0">-Select-</option>
                            </select>
                            <input id="txtSProcess" type="text" value="-Process-" onfocus="if(this.value.trim()=='-Process-') this.value='';" onblur="if(this.value.trim()=='') this.value='-Process-';" onclick="this.select();" />
                        </div>
                    </label>
                    <label class="custom-select">
                        <div class="select-editable" style="width: 129px; border-radius: 3px;">
                            <select id="DDLProdChallanNo" name="D2" style="width: 130px; border-radius: 3px;">
                                <option value="0">-Select-</option>
                            </select>
                            <input id="txtProdChallanNo" type="text" value="-Ledger No-" onfocus="if(this.value.trim()=='-Ledger No-') this.value='';" onblur="if(this.value.trim()=='') this.value='-Ledger No-';" onclick="this.select();" />
                        </div>
                    </label>
                </td>
                <td></td>
                <td colspan="6" style="text-align: right;">
                    <input type="button" id="btnShow" value="Show" class="btnbillpass" /></td>
            </tr>
            <tr>
                <td colspan="8">
                    <hr style="border: 0; height: 0; border-top: 1px solid rgba(0, 0, 0, 0.1); border-bottom: 1px solid rgba(255, 255, 255, 0.3);" />
                </td>
            </tr>

            <tr>
                <td colspan="8">
                    <table id="GrdChallanEdit"></table>
                </td>
            </tr>
        </table>
    </div>

    <div id="DialogConfirm" style="display: none">
        <label id="LblMsg"></label>
    </div>
</asp:Content>

