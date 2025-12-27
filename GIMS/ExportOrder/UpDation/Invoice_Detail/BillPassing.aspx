<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="ExportOrder_UpDation_Invoice_Detail_BillPassing" Codebehind="BillPassing.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src="../../../JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>
    <script src="../../../JS/BillPassing/BillPassing-10.1.js" type="text/javascript"></script>
    <script src="../../../JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="../../../JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <link href="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <link href="../../../css/BillPass/BillPassing.css" rel="stylesheet" />
    <link href="../../../JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />

    <style type="text/css">
        .auto-style1 {
            width: 114px;
        }

        .noclose .ui-dialog-titlebar-close {
            display: none;
        }

        #wait {
            text-align: center;
            display: none;
            width: 200px;
            height: 89px;
            border: 0px solid black;
            position: absolute;
            top: 50%;
            left: 50%;
            padding: 2px;
        }


        .ui-jqgrid .ui-jqgrid-htable th div {
            overflow: hidden;
            position: relative;
            height: 35px !important;
        }
        .auto-style2 {
            font-family: Calibri;
            font-size: 13px;
            font-weight: bold;
            text-align: left;
            padding-left: 2px;
            color: #444;
            width: 56px;
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div>
        <label id="HlblMatType" style="display: none"></label>
        <label id="HlblCompCode" style="display: none"></label>
        <label id="HlblCompanyName" style="display: none"></label>
        <label id="HlblLoginName" style="display: none"></label>
        <label id="HsoftUserName" style="display: none"></label>
        <input type="hidden" id="HGRNNos" />
        <input type="hidden" id="txtBillbale" />
        <input type="hidden" id="HFinYear" />
        <div style="height: 10px;">
            <strong>
                <label id="LblMainHeading"></label>
            </strong>
        </div>
        <table style="width: 940px; margin-top: 10px;">
            <tr>
                <td class="auto-style1">
                    <label class="lblbilpass">Invoice No</label>
                    <label id="LblMatType" style="display: none"></label>
                </td>
                <td>
                    <%--<input type="text" id="txtInvoiceNo" class="txtbillpass" onkeypress="return restrictInvoiceNo(this, event, integerOnly);"  />--%>
                    <input type="text" id="txtInvoiceNo" class="txtbillpass" />
                </td>
                <td>
                    <label class="lblbilpass">Bill Type</label>
                </td>
                <td>
                    <select id="ddlBillType" class="dllbillpasstype"></select>

                </td>
                <td colspan="2" style="text-align: right">
                    <span style="text-align: left; font-family: Calibri; font-size: 14px; padding-right: 4px">

                        <label id="LblFinYearHead" style="display: none">Year:</label>
                        <a href="javascript:void(0)" id="AFinYear">
                            <label id="LblFinYear"></label>
                        </a>
                    </span>
                    <input type="button" id="btnsearch" class="btnbillpass" value="Search" />
                    <input type="button" id="btnnew" class="btnbillpass" value="New" />
                    <input type="button" id="BttnSave" class="btnbillpass" value="Save" />
                    <input type="button" id="btntagGrn" class="btnbillpass" value="TAG GRN" /></td>
            </tr>
            <tr>
                <td>

                    <label class="lblbilpass">Invoice Date</label>
                </td>
                <td>
                    <input type="text" id="txtInvoicedate" class="txtbillpass" /></td>
                <td>
                    <label class="lblbilpass">Pass Date</label>
                </td>
                <td>
                    <input type="text" id="txtpassdate" class="txtbillpass" /></td>
                <td style="float: right;">
                    <label class="lblbilpass">Vendor</label>
                </td>
                <td align="right">
                    <select id="ddlvendor" class="dllbillpass"></select></td>
            </tr>
        </table>
        <table style="width: 1000px; height: 300px; box-shadow: 1px 1px 5px #CCC; border-radius: 2px; border: 1px solid #CCC;">
            <tr>
                <td>
                    <table id="Grid1BillPassing"></table>
                    <div id="Grid1BillPassingPagging"></div>
                </td>
            </tr>
        </table>
        <table style="width: 1000px;">
            <tr>
                <td class="tdHead">Remarks</td>
                <td colspan="11" style="text-align: left">
                    <input id="TxtRemarks" class="TxtRemark" style="width: 98.2%;" />

                </td>
                <td class="tdHead">Total Amount</td>
                <td align="right">

                    <input id="TxtTotalAmount" class="txtNumericOuter" onkeypress="return restrictInput(this, event, integerOnly);" disabled="disabled" />

                </td>
            </tr>

            <tr>


                <td class="tdHead" colspan="2">&nbsp;</td>


                <td class="tdHead">&nbsp;</td>
                <td class="tdHead">Other Charges (Non Taxable)</td>
                <td colspan="2">
                    <input id="TxtOther_NT" class="txtNumericOuter" onkeypress="return restrictInput(this, event, integerOnly);" /></td>
                <td class="tdHead" colspan="2">Other Charges
                    <select id="DDLTaxType" name="D3" style="width: 50px; border-radius: 3px;">
                        <option value=""></option>
                        <option value="5">5</option>
                        <option value="12">12</option>
                        <option value="18">18</option>
                        <option value="28">28</option>
                    </select>
                </td>
                <td class="tdHead" colspan="3">Other Charges (Taxable)</td>


                <td class="tdHead">&nbsp;
                     <input id="TxtFreightOthersCGST" class="txtNumericOuter" onkeypress="return restrictInput(this, event, integerOnly);" style="display: none" value="0" />
                    <input id="TxtFreightOthersSGST" class="txtNumericOuter" onkeypress="return restrictInput(this, event, integerOnly);" style="display: none" value="0" />
                    <input id="TxtFreightOthersIGST" class="txtNumericOuter" onkeypress="return restrictInput(this, event, integerOnly);" style="display: none" value="0" />
                    <label id="LblMaxCGSTPer" style="display: none">0</label>
                    <label id="LblMaxSGSTPer" style="display: none">0</label>
                    <label id="LblMaxIGSTPer" style="display: none">0</label>
                </td>
                <td class="tdHead">
                    <input id="TxtFreightOthers" class="txtNumericOuter" onkeypress="return restrictInput(this, event, integerOnly);" /></td>
                <td align="right">
                    <input id="TxtTotalFreightGST" class="txtNumericOuter" onkeypress="return restrictInput(this, event, integerOnly);" disabled="disabled" />


                </td>

            </tr>

            <tr>
                <td class="tdHead" colspan="2">&nbsp;</td>
                <td class="tdHead">&nbsp;</td>
                <td class="tdHead">CGST</td>
                <td colspan="2">
                    <input id="TXTCGSTvalue" class="txtNumericOuter" onkeypress="return restrictInput(this, event, integerOnly);" disabled="disabled" /></td>
                <td class="auto-style2">SGST</td>
                <td class="tdHead">
                    <input id="TxtSGSTvalue" class="txtNumericOuter" onkeypress="return restrictInput(this, event, integerOnly);" disabled="disabled" /></td>
                <td class="tdHead" colspan="2">IGST</td>


                <td class="tdHead">
                    <input id="TXtIGSTValue" class="txtNumericOuter" onkeypress="return restrictInput(this, event, integerOnly);" disabled="disabled" /></td>
                <td class="tdHead">&nbsp;</td>
                <td class="tdHead">Total GST</td>
                <td align="right">
                    <input id="TxtTotalGST" class="txtNumericOuter" onkeypress="return restrictInput(this, event, integerOnly);" disabled="disabled" /></td>

            </tr>
            <tr>
                <td class="tdHead" colspan="2">
                    &nbsp;</td>
                <td class="tdHead">&nbsp;</td>
                <td class="tdHead">Other</td>
                <td colspan="2">
                    <input id="TxtOther" class="txtNumericOuter" onkeypress="return restrictInput(this, event, integerOnly);" /></td>
                <td class="auto-style2">Discount</td>
                <td class="tdHead">
                    <input id="TxtDiscount" class="txtNumericOuter" onkeypress="return restrictInput(this, event, integerOnly);" /></td>
                <td class="tdHead" colspan="2">Debit</td>


                <td class="tdHead">
                    <input id="TxtDebit" class="txtNumericOuter" onkeypress="return restrictInput(this, event, integerOnly);" style="color: red" /></td>
                <td class="tdHead">&nbsp;</td>
                <td class="tdHead">Total Taxes </td>
                <td align="right">
                    <input id="TxttaxTotal" class="txtNumericOuter" onkeypress="return restrictInput(this, event, integerOnly);" /></td>

            </tr>

            <tr>
                <td colspan="4" style="font-family: Calibri; font-weight: bold; font-size: large; color: red; text-align: right; padding-right: 10px; ">
                    <input id="TxtExcise" class="txtNumericOuter" onkeypress="return restrictInput(this, event, integerOnly);" style="display: none" />
                    <input id="TxtSalTax" class="txtNumericOuter" onkeypress="return restrictInput(this, event, integerOnly);" style="display: none" />
                    <label id="lblhideId" style="display: none"></label>


                    <label id="LblSyntax" title="Difference amount treat as Debit Amount">Difference amount treat as Debit Amount</label></td>
                <td  class="auto-style2" style="font-family: Calibri; font-weight: bold;  text-align: left;width:33px;">
                    TCS %</td>
                <td class="tdHead" style="font-family: Calibri;text-align: left;"><%--disabled="disabled"--%>
                    <input id="TxtTCSPer" class="txtNumericOuter" onkeypress="return restrictInput(this, event, integerOnly);"  style="width:35px;" /></td>
                <td class="auto-style2" style="font-family: Calibri; font-weight: bold;  text-align: Left;">TCS Value</td>
                <td class="tdHead" style="text-align: left">
                    <input id="TxtTCSValue" class="txtNumericOuter" onkeypress="return restrictInput(this, event, integerOnly);" disabled="disabled" /></td>
                <td class="tdHead" style="text-align: right">&nbsp;</td>
                <td class="tdHead" style="text-align: left">Round Off</td>
                <td class="tdHead" style="">
                    <input id="TxtRoundOff" class="txtNumericOuter" onkeypress="return restrictInputWithnegative(this, event, integerOnly);" style="color: red" /></td>
                <td>&nbsp;</td>
                <td class="tdHead">Invoice Amount&nbsp;</td>
                <td align="right">
                    <input id="TxtCalInvamount" class="txtNumericOuter" onkeypress="return restrictInput(this, event, integerOnly);" style="color: blue;" />
                    <label id="LblCalAmount" style="display: none"></label>
                    <label id="lblOther" style="display: none"></label>
                    <label id="lblStax" style="display: none"></label>

                </td>
            </tr>
            <tr id="tblPassGrn">
                <td colspan="12" class="tdHead" style="text-align: right; padding-right: 9px;">
                    <input type="hidden" id="HPermission" value="0" />
                    Pending Debit Remark
                    <input id="TxtPendingDebitRemark" class="txtNumericOuter" style="color: red; width: 300px; text-align: left;" />
                </td>
                <td class="tdHead">Pending Debit (Amt)</td>
                <td align="right">
                    <input id="TxtPendingDebitAmt" class="txtNumericOuter" onkeypress="return restrictInput(this, event, integerOnly);" style="color: red" />
                </td>
            </tr>
        </table>
    </div>

    <div id="SearchGrid" style="display: none">

        <table>
            <tr>
                <td>
                    <table id="tbl1">
                        <tr>

                            <td style="text-align: left; font-family: Calibri; font-size: 13px">
                                <input type="radio" id="RBSearchCriteria1" name="RBSearchCriteria" value="1" checked="checked" />Invoice No
                    <input type="radio" id="RBSearchCriteria2" name="RBSearchCriteria" value="2" />GRN No
                    <input type="radio" id="RBSearchCriteria3" name="RBSearchCriteria" value="3" />Challan No                     

                            </td>
                            <td style="text-align: left; padding-left: 8px;">
                                <input type="text" id="TxtSearchvalue" style="border: 1px solid #2E6E9E; font-family: Calibri; font-size: 12px" />
                            </td>

                            <td style="text-align: left; width: 0px">
                                <input type="button" id="BtnSearchCriteria" value="Search" class="btncssadd" />

                            </td>

                            <td>
                                <input id="btnadd" name="BtnView" type="button" value="View" class="btncssadd" style="margin-top: 0px" /></td>

                        </tr>


                    </table>
                </td>

            </tr>
            <tr>
                <td>
                    <table id="tbl2">

                        <tr>
                            <td style="text-align: left; font-family: Calibri; font-size: 13px">
                                <input type="radio" id="GridSearchCriteria1" name="GridSearchCriteria" value="1" checked="checked" />Invoice No
                                <input type="radio" id="GridSearchCriteria2" name="GridSearchCriteria" value="2" />GRN No
                                <input type="radio" id="GridSearchCriteria3" name="GridSearchCriteria" value="3" />Challan No                     

                            </td>
                            <td style="text-align: left; padding-left: 8px;">
                                <input type="text" id="TxtGridSearchvalue" style="border: 1px solid #2E6E9E; font-family: Calibri; font-size: 12px" />
                            </td>

                            <td style="text-align: left; width: 0px;">
                                <input type="button" id="BtnGridSearchCriteria" value="Search" class="btncssadd" />
                            </td>

                            <td>
                                <input id="BtnsearchGrid" name="BtnView" type="button" value="View" class="btncssadd" style="margin-top: 0px" /></td>
                        </tr>

                    </table>
                </td>


            </tr>
        </table>

        <table width="100%">
            <tr>
                <td colspan="4" align="right" width="100%"></td>
            </tr>
        </table>
        <table style="width: 900px;">
            <tr>
                <td>
                    <table id="Grid1SearchBlPass"></table>
                    <div id="Grid1Pagging"></div>
                </td>
            </tr>
        </table>
    </div>
    <div id="dialog" title="" style="display: none">
        Are you sure to Delete?
    </div>

    <div id="boxes">
        <div id="FYdialog" class="window" style="display: none">


            <table border="1" cellpadding="0" cellspacing="0">

                <tr>
                    <td colspan="2" style="height: 30px; width: 170px; padding-left: 5px">Financial Year</td>

                    <td colspan="2" style="height: 30px; width: 170px; padding-left: 5px">

                        <select id="DDLFinyear" class="Select"></select></td>

                </tr>
                <tr style="height: 50px;">
                    <td colspan="4" align="center">
                        <input type="button" id="BtnSubmit" value="Set" class="btnbillpass" />
                    </td>
                </tr>
            </table>


        </div>
        <%-- <div id="mask">
        </div>--%>
    </div>

    <div id="DialogDebitNote" style="display: none; text-align: right;">
        <input id="btnSaveDebitNo" type="button" class="btnbillpass" value="Save" />
        <table id="GrdDebitNote"></table>
        <div id="GrdDebitNotePagging"></div>
    </div>

    <div id="wait">
        <div style="height: 500px">
            <br />
            <br />
            <img src="/images/updateProgress.gif" />
            <br />
            Please Wait While Loading Data ...
        </div>
    </div>


    <div id="DvDialogGST" style="display: none;">
        <table style="width: 100%">
            <tr>
                <td class="tdHead">Value In (US$) </td>
                <td style="text-align: right;">
                    <input type="text" id="TxtImpUSValue" class="txtNumericOuter" onkeypress="return restrictInput(this, event, integerOnly);" disabled="disabled" value="0" />
                </td>
            </tr>
            <tr>
                <td class="tdHead">Exchange Rate</td>
                <td style="text-align: right;">
                    <input type="text" id="TxtExchangeRate" class="txtNumericOuter" onkeypress="return restrictInput(this, event, integerOnly);" disabled="disabled" value="0" />
                </td>
            </tr>
            <tr style="border-bottom: solid;">
                <td class="tdHead" style="border-bottom: 1px solid;">Value (In INR) </td>
                <td style="border-bottom: 1px solid; text-align: right;">
                    <input type="text" id="TxtImpValue" class="txtNumericOuter" onkeypress="return restrictInput(this, event, integerOnly);" disabled="disabled" value="0" />
                </td>
            </tr>
            <tr>
                <td class="tdHead">Assessable Value</td>
                <td style="text-align: right;">
                    <input type="text" id="TxtImpAssessable" class="txtNumericOuter" onkeypress="return restrictInput(this, event, integerOnly);" value="0" />
                </td>
            </tr>
            <tr style="display: none;">
                <td class="tdHead">Freight</td>
                <td style="text-align: right;">
                    <input type="text" id="TxtImpFreight" class="txtNumericOuter" onkeypress="return restrictInput(this, event, integerOnly);" value="0" />
                </td>
            </tr>
            <tr style="display: none;">
                <td class="tdHead">Insurance</td>
                <td style="text-align: right;">
                    <input type="text" id="TxtImpInsurance" class="txtNumericOuter" onkeypress="return restrictInput(this, event, integerOnly);" value="0" />
                </td>
            </tr>
            <tr>
                <td class="tdHead">Basic Custom Duty </td>
                <td style="text-align: right;">
                    <input type="text" id="TxtImpOther" class="txtNumericOuter" onkeypress="return restrictInput(this, event, integerOnly);" value="0" />
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <table style="border: 1px solid black; width: 450px;" cellsping="0">
                        <tr class="tdHead">
                            <td></td>
                            <td></td>
                            <td style="width: 75px">Taxable Value</td>
                            <td style="width: 40px">IGST %</td>
                            <td style="width: 75px; text-align: right">Amt.</td>
                        </tr>
                        <tr>
                            <td rowspan="5" class="tdHead">IGST Breakup </td>
                            <td class="tdHead">
                                <select id="ddlGrnNo-1"></select>
                            </td>
                            <td>
                                <input id="txtTaxable1" value="" style="width: 75px" class="txtNumericOuter" onblur="AmountMatch(1)" onkeypress="return restrictInput(this, event, integerOnly);" /></td>
                            <td>
                                <select id="ddlGstper1" class="GstPer" onchange="AmountMatch(1)"></select></td>
                            <td style="text-align: right;">
                                <input id="lblAmt1" value="" onchange="TotalIGSTAmount()" class="txtNumericOuter" style="width: 75px" /></td>
                        </tr>
                        <tr>
                            <td class="tdHead">
                                <select id="ddlGrnNo-2"></select>
                            </td>
                            <td>
                                <input id="txtTaxable2" value="" style="width: 75px" class="txtNumericOuter" onblur="AmountMatch(2)" onkeypress="return restrictInput(this, event, integerOnly);" /></td>
                            <td>
                                <select id="ddlGstper2" class="GstPer" onchange="AmountMatch(2)"></select></td>
                            <td style="text-align: right;">
                                <input id="lblAmt2" value="" onchange="TotalIGSTAmount()" class="txtNumericOuter" style="width: 75px" /></td>
                        </tr>
                        <tr>
                            <td class="tdHead">
                                <select id="ddlGrnNo-3"></select>
                            </td>
                            <td>
                                <input id="txtTaxable3" value="" style="width: 75px" class="txtNumericOuter" onblur="AmountMatch(3)" onkeypress="return restrictInput(this, event, integerOnly);" /></td>
                            <td>
                                <select id="ddlGstper3" class="GstPer" onchange="AmountMatch(3)"></select></td>
                            <td style="text-align: right;">
                                <input id="lblAmt3" value="" onchange="TotalIGSTAmount()" class="txtNumericOuter" style="width: 75px" /></td>
                        </tr>
                        <tr>
                            <td class="tdHead">
                                <select id="ddlGrnNo-4"></select>
                            </td>
                            <td>
                                <input id="txtTaxable4" value="" style="width: 75px" class="txtNumericOuter" onblur="AmountMatch(4)" onkeypress="return restrictInput(this, event, integerOnly);" /></td>
                            <td>
                                <select id="ddlGstper4" class="GstPer" onchange="AmountMatch(4)"></select></td>
                            <td style="text-align: right;">
                                <input id="lblAmt4" value="" onchange="TotalIGSTAmount()" class="txtNumericOuter" style="width: 75px" /></td>
                        </tr>
                        <tr>
                            <td class="tdHead">
                                <select id="ddlGrnNo-5"></select>
                            </td>
                            <td>
                                <input id="txtTaxable5" value="" style="width: 75px" class="txtNumericOuter" onblur="AmountMatch(5)" onkeypress="return restrictInput(this, event, integerOnly);" /></td>
                            <td>
                                <select id="ddlGstper5" class="GstPer" onchange="AmountMatch(5)"></select></td>
                            <td style="text-align: right;">
                                <input id="lblAmt5" value="" onchange="TotalIGSTAmount()" class="txtNumericOuter" style="width: 75px" /></td>
                        </tr>
                        <tr>
                            <td></td>
                            <td class="tdHead">Totals</td>
                            <td>
                                <input type="text" id="TxtImpIGSTAmount" class="txtNumericOuter" onkeypress="return restrictInput(this, event, integerOnly);" disabled="disabled" /></td>
                            <td></td>
                            <td style="text-align: right;">
                                <input id="lblTotalIGSTAmt" onchange="TotalIGSTAmount()" class="txtNumericOuter" value="" style="width: 75px" /></td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr style="display: none;">
                <td class="tdHead">IGST %</td>
                <td>
                    <input type="text" id="TxtImpIGSTPer" class="txtNumericOuter" onkeypress="return restrictInput(this, event, integerOnly);" value="0" />
                </td>
            </tr>
            <tr style="display: none;">
                <td class="tdHead">IGST Amount</td>
                <td></td>
            </tr>

            <tr>
                <td class="tdHead">Total Amount</td>
                <td style="text-align: right;">
                    <input type="text" id="TxtImpTotalAmount" class="txtNumericOuter" onkeypress="return restrictInput(this, event, integerOnly);" disabled="disabled" value="0" />
                </td>
            </tr>

        </table>
    </div>
</asp:Content>

