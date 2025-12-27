<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.Master" AutoEventWireup="true" Inherits="ExportOrder_Entry_IssueChallan_Issue" CodeBehind="MisIssue.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <link href="/css/IssueChallan/IssueChallan_1.0.css" rel="stylesheet" type="text/css" />
    <script src="/JS/Issuechallan/MISIssue-2.3.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />

    <style type="text/css">
        .select {
            font-size: 16px;
            position: relative;
            display: inline-block;
        }


            .select select {
                outline: none;
                -webkit-appearance: none;
                display: block;
                /*padding: 1.2em 3em 1.3em 1.5em;*/
                margin: 0;
                transition: border-color 0.2s;
                /*border: 5px solid #EB5168;*/
                border: 5px solid #FFF;
                border-radius: 5px;
                background: #fff;
                color: black;
                line-height: normal;
                font-family: inherit;
                font-size: inherit;
                line-height: inherit;
                font-weight: bold;
                font-size: 13px;
                width: 131px;
                text-align: left;
            }

            .select .arr {
                background: #fff;
                bottom: 5px;
                position: absolute;
                right: 5px;
                top: 5px;
                width: 50px;
                pointer-events: none;
            }

                .select .arr:before {
                    content: '';
                    position: absolute;
                    top: 50%;
                    right: 24px;
                    margin-top: -5px;
                    pointer-events: none;
                    /*border-top: 10px solid #EB5168;*/
                    border-top: 10px solid black;
                    border-left: 10px solid transparent;
                    border-right: 10px solid transparent;
                    width: auto;
                }

                .select .arr:after {
                    content: '';
                    position: absolute;
                    top: 50%;
                    right: 28px;
                    margin-top: -5px;
                    pointer-events: none;
                    border-top: 6px solid #fff;
                    border-left: 6px solid transparent;
                    border-right: 6px solid transparent;
                    margin-left: 5px;
                }

        th.ui-th-column div {
            white-space: normal !important;
            height: auto !important;
            padding: 2px;
        }

        .ButtonActive {
            background: red;
            border-radius: 6px;
            font-family: Arial;
            color: #FFF;
            font-size: 12px;
            padding: 5px 5px 4px 9px;
            text-decoration: none;
            vertical-align: middle;
        }

        .ui-jqgrid tr.jqgrow td {
            height: 1em !important;
             white-space: normal !important;
        }
      
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <input type="hidden" id="HCompcode" />
    <input type="hidden" id="HMatType" />
    <input type="hidden" id="HLoginName" />
    <input type="hidden" id="HCompname" />
    <input type="hidden" id="HIPAddress" />
    <input type="hidden" id="HComPID" />
    <input type="hidden" id="HIssueType" />
    <div>
        <table style="width: 1061px">
            <tr>
                <td style="text-align: left; font-family: Calibri;" colspan="3">
                    <table>
                        <tr>
                            <td style="text-align: left; font-family: Calibri; font-weight: bold; font-size: 18px; width: 350px">MIS Challan</td>
                            <td style="text-align: left; width: 0px;" class="HeadTD"></td>
                            <td style="text-align: left; width: 0px;"></td>
                            <td style="text-align: left; width: 220px" class="HeadTD"></td>
                            <td style="width: 250px; text-align: left; padding-left: 2px; font-family: Calibri;"></td>
                            <td style="width: 50px">
                                <input type="button" id="btnPrint" style="width: 60px" class="Button" value="Print" />
                            </td>

                            <td>
                                <input type="button" id="BtnNew" class="Button" value="Add" style="width: 60px" />
                            </td>

                            <td style="width: 50px">
                                <input type="button" id="btn_Edit" class="Button" value="Edit" style="width: 60px" />
                            </td>

                            <td>
                                <input type="button" id="btn_Save" class="Button" value="Save" style="width: 60px" />

                            </td>

                        </tr>
                        <tr>
                            <td class="HeadTD" style="vertical-align: top;" colspan="8">Challan No/Date: 
                                <label id="LblChallanNo" style="font-family: Calibri; color: red; font-size: 14px"></label>
                                /<input type="text" id="TxtChallanDate" disabled="disabled" class="textNormal" style="text-align: left; width: 80px" readonly="readonly" />
                            </td>

                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td colspan="3">
                    <hr />
                </td>
            </tr>
            <tr>
                <td style="text-align: right; font-family: Calibri; padding-right: 0px">

                    <table id="TblDet" style="padding-left: 0px; width: 100%">
                        <tr>

                            <td class="HeadTD">Type</td>
                            <td style="float: left; vertical-align: top;">
                                <select id="DDLStatus" class="MDropDown" disabled="disabled" name="D4">
                                    <option value="0" selected="selected">Fresh</option>
                                    <option value="1">Reprocessing</option>
                                    <option value="2">Returned</option>
                                    <option value="3">Reject</option>
                                    <option value="4">Inter Transfer</option>
                                </select>
                            </td>
                            <td class="HeadTD">Party 
                                <br />
                                <span style="width: 78px; font-size: 10px; font-weight: normal;"></span>
                            </td>

                            <td style="float: left; vertical-align: top;">
                                <select id="DDLVendor" class="MDropDown" name="D1" style="width: 168px">
                                    <option value="0">-Select-</option>
                                </select>
                            </td>
                            <td class="HeadTD">Tax Invoice
                                <br />
                                <span style="width: 78px; font-size: 10px; font-weight: normal;"></span>
                            </td>

                            <td style="float: left; vertical-align: top;">
                                <select id="DDLTaxInvoice" class="MDropDown" name="D1" style="width: 60px">
                                    <option value="N">No</option>
                                    <option value="Y" selected="selected">Yes</option>
                                </select>
                            </td>

                            <td class="HeadTD">E-Way Bill No</td>
                            <td class="HeadTD">
                                <input id="txtEwayBillNo" type="text" />
                            </td>
                            <td class="HeadTD">TCS</td>
                            <td class="HeadTD">
                                <input id="TxtTCSPer" type="text" style="width: 30px; text-align: right;" onkeypress="return restrictInput(this, event, integerOnly);" />
                                <input id="TxtTotalTCS" type="text" style="width: 80px;" disabled="disabled" />
                            </td>
                            <td style="vertical-align: top;">
                                <input type="button" id="BtnAdd" value="Add" class="Button" style="width: 102px;" />
                            </td>

                        </tr>

                    </table>

                </td>
            </tr>
            <tr>
                <td style="width: 100%" align="center" colspan="3">
                    <table id="GrdIssueChallan"></table>
                    <div id="GrdIssueChallanpaging"></div>
                </td>
            </tr>
            <tr>
                <td class="HeadTD" style="text-align: right;" colspan="2">Total Amount <input id="TxtShowTotalAmount" type="text" style="width: 80px; text-align:right; font-weight:bold;" readonly="readonly" /></td>
            </tr>
            <tr>
                <td class="HeadTD" style="text-align: right;" colspan="2">GST Amount<input id="TxtShowGSTAmount" type="text" style="width: 80px; text-align:right; font-weight:bold;" readonly="readonly" /></td>
            </tr>
            <tr>
                <td class="HeadTD" style="text-align: right;" colspan="2">TCS Amount<input id="TxtShowTCSAmount" type="text" style="width: 80px; text-align:right; font-weight:bold;" readonly="readonly" /></td>
            </tr>
            <tr>
                <td class="HeadTD" style="text-align: right;" colspan="2">Grand Total<input id="TxtShowGrandAmount" type="text" style="width: 80px; text-align:right; font-weight:bold;" readonly="readonly" /></td>
            </tr>
        </table>
        <div id="DialogAddItem" class="modalbg" style="display: none;">
            <table>

                <tr>
                    <td>Metarial</td>
                    <td colspan="5">
                        <div class="select-editable" style="width: 250px; border-radius: 3px;">
                            <select id="DDLMetarial" name="D2" style="width: 270px; border-radius: 3px;">
                                <option style="display: none"></option>
                            </select>
                            <input id="txtMetarial" type="text" placeholder="-Select-" style="width: 250px" />
                        </div>
                    </td>
                </tr>
                <tr>
                    <td>UOM</td>
                    <td>
                        <div class="select-editable" style="width: 78px; border-radius: 3px;">
                            <select id="DDLUOM" name="D2" style="width: 80px; border-radius: 3px;">
                                <option style="display: none"></option>
                            </select>
                            <input id="txtUOM" type="text" style="width: 61px" placeholder="-Select-" />
                        </div>
                    </td>
                    <td>Rate</td>
                    <td>
                        <div class="select-editable" style="width: 60px; border-radius: 3px;">
                            <input id="TxtRate" type="text" value="0" style="text-align: right; width: 97%;" onkeypress="return restrictInput(this, event, integerOnly);" />
                        </div>
                    </td>
                    <td>Qty</td>
                    <td>
                        <div class="select-editable" style="width: 85px; border-radius: 3px;">
                            <input id="TxtQty" type="text" value="0" style="text-align: right; width: 97%;" onkeypress="return restrictInput(this, event, integerOnly);" />
                        </div>
                    </td>
                </tr>
                <tr>
                    <td>Remark
                    </td>
                    <td colspan="5">
                        <input id="txtRemark" style="width: 265px" type="text" />
                    </td>
                </tr>
                <tr>
                    <td colspan="5"></td>
                    <td style="float: right;">
                        <input type="button" id="BtnAddMore" class="btnNew" value="Add" />
                    </td>
                </tr>
            </table>

        </div>

    </div>
    <div id="DvDialogGST" style="display: none">
        <table>
            <tr>
                <td style="font-family: Calibri; font-size: 11px; font-weight: bold">GST %</td>

                <td>
                    <select id="DDLGSTPer" class="DropDown">
                        <option value="0">-Select-</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td style="font-family: Calibri; font-size: 11px; font-weight: bold">Total Value</td>

                <td>
                    <input type="text" id="TxtTotalValue" class="textNumeric" disabled="disabled" />
                </td>
            </tr>
            <tr>
                <td style="font-family: Calibri; font-size: 11px; font-weight: bold">HSN Code</td>

                <td>
                    <input type="text" id="TxtHSNCode" class="textNormal" />
                </td>
            </tr>
            <tr>
                <td style="font-family: Calibri; font-size: 11px; font-weight: bold">SAC Code</td>

                <td>
                    <input type="text" id="TxtSACCode" class="textNormal" />
                </td>
            </tr>
            <tr>
                <td colspan="2" align="right">
                    <input type="button" id="BtnAddGSTDetail" class="btnNew" value="Add GST" />
                </td>
            </tr>
        </table>
    </div>
    <div id="DVAddGRNItemPopUpEdit" class="modalbg" style="display: none;">
        <input type="hidden" id="HCheckBeackAddEdit" value="1" />
        <table>
            <tr>
                <td class="PopupHeadTD">From Date</td>
                <td>
                    <input type="text" id="txtFDate" class="Edittxt" />
                </td>
                <td class="PopupHeadTD">To Date</td>
                <td>
                    <input type="text" id="txtTDate" class="Edittxt" />
                </td>
                <td class="PopupHeadTD">Challan No:</td>

                <td>
                    <div class="select-editable" style="width: 118px; border-radius: 3px;">
                        <select id="DDLEditChallan" name="DDLGRN" style="width: 120px; border-radius: 3px;">
                        </select>
                        <input id="txtEditChallan" type="text" placeholder="-Select-" style="width: 100px;" />
                    </div>
                </td>
                <td>
                    <input type="button" value="Edit" id="btnEditt" style="float: right" class="btnview" /></td>
            </tr>
            <tr>
                <td style="width: 100%" align="center" colspan="8">
                    <hr />
                </td>
            </tr>
            <tr>
                <td style="width: 100%" align="center" colspan="8">
                    <table id="GrdBGrdSearchEdit"></table>
                </td>
            </tr>
        </table>
    </div>
</asp:Content>

