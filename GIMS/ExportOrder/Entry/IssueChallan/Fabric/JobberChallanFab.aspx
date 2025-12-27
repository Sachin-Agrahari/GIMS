<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.Master" AutoEventWireup="true" Inherits="ExportOrder_Entry_IssueChallan_Fabric_JobberChallanFab" CodeBehind="JobberChallanFab.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="../../../../css/IssueChallan/ChallanJobber.css" rel="stylesheet" />
    <script src="../../../../JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>
    
   
    <script src="../../../../JS/Issuechallan/ChallanJobber_Js/ChallanJobberFab-8.3.js" type="text/javascript"></script>
    <link href="../../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="../../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <script src="../../../../JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <script src="../../../../JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <link href="../../../../JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/igCombo/modernizr-2.8.3.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.core.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.lob.js" type="text/javascript"></script>

    <meta name="viewport" content="initial-scale=1" />

    <style type="text/css">

         .CustomizeDialog  {
            height: 700px !important;
            top: 97.5px !important;
        }
        #DVLotDetail{
            height:1200px !important;
        }

        .textNormal {
            border: 1px solid #5FBEE7 !important;
            height: 23px;
        }

        #ChkReportType {
            /*display:none;*/
        }

        .ui-igcombo-list {
            min-height: 300px !important;
        }

        .PnlCss {
            border: 3px #becbcb solid;
            -webkit-border-radius: 10px;
            -moz-border-radius: 10px;
            border-radius: 10px;
            -moz-box-shadow: 0px -6px 11px 2px #888888;
            -webkit-box-shadow: 0px -6px 11px 2px #888888;
            box-shadow: 0px -4px 7px 1px #888888;
            display: normal;
        }

        ::-moz-placeholder { /* Firefox 19+ */
            width: 150px;
            font-size: 11px;
            font-weight: bold;
            font-family: Calibri;
            text-align: left;
            padding-left: 2px;
            height: 20px;
            border-radius: 4px;
            box-shadow: 1px 1px 5px #CCC;
            border: 1px solid #CCC;
            color: #908b8b;
            font-style: italic;
        }

        .txtCss {
            width: 78%;
            font-size: 13px;
            font-family: Calibri;
            text-align: left;
            padding-left: 2px;
            height: 20px;
            border-radius: 4px;
            box-shadow: 1px 1px 5px #CCC;
            border: 1px solid #CCC;
        }

        .txtsmallGrid {
            width: 90%;
            height: 20px;
            font-size: 12px;
            font-family: Calibri;
            text-align: right;
            border: 1px solid #CCC;
        }

        .txtLeftsmallGrid {
            width: 99%;
            height: 20px;
            font-size: 12px;
            font-family: Calibri;
            text-align: left;
            border: 1px solid #CCC;
        }

        hr {
            border: none;
            height: 1px;
            background-color: black;
        }

        .ActiveButton {
            display: inline-block;
            position: relative;
            line-height: normal;
            margin-right: .1em;
            cursor: pointer;
            vertical-align: middle;
            text-align: center;
            overflow: visible;
            background-color: red;
            padding: .4em 1em;
            padding-top: 0.4em;
            padding-right: 1em;
            padding-bottom: 0.4em;
            padding-left: 1em;
        }

        .select-editable {
            position: relative;
            background-color: white;
            border: 1px solid gray;
            width: 120px;
            height: 18px;
            height: 21px;
        }

            .select-editable select {
                position: absolute;
                top: 0px;
                left: 0px;
                font-size: 12px;
                border: none;
                width: 120px;
                font-family: Calibri;
                margin: 0;
                height: 21px;
            }

            .select-editable input {
                position: absolute;
                top: 0px;
                left: 0px;
                width: 107px;
                padding: 1px;
                font-size: 12px;
                border: none;
                height: 19px;
            }

                .select-editable select:focus, .select-editable input:focus {
                    outline: none;
                }

        .HeadStyle {
            font: 11px Arial,Helvetica,sans-serif;
            height: 25px;
            padding-left: 3px;
            font-weight: bold;
        }

        .HeadTDStyle {
            font: 11px Arial,Helvetica,sans-serif;
            height: 25px;
            padding-left: 3px;
        }


        .GrdText {
            font: 11px Arial,Helvetica,sans-serif;
            height: 18px;
            text-align: right;
        }

        .ui-jqgrid .ui-jqgrid-htable th div {
            overflow: hidden;
            position: relative;
            height: auto !important;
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

        .popup {
            position: absolute;
            /*background: #FFFFFF;*/
            z-index: 100000;
        }

        .PopupFlter {
            position: fixed;
            background: white;
            z-index: 100000;
        }

        .Classlabel {
            background-color: #00A2E8;
            border-radius: 5px;
            padding: 3px;
            padding-left: 25px;
            color: white;
        }

        .XpandCheck {
            display: none;
        }


        input[type=checkbox] + .Classlabel:before {
            transform-origin: 25% 50%;
            border: 8px solid transparent;
            border-width: 8px 12px;
            border-left-color: white;
            margin-left: -20px;
            width: 0;
            height: 0;
            display: inline-block;
            text-align: center;
            content: '';
            color: #AAAFAB;
            -webkit-transition: all .5s ease;
            -moz-transition: all .5s ease;
            -o-transition: all .5s ease;
            transition: all .5s ease;
            position: relative;
            margin-top: 1px;
        }

        input[type=checkbox]:checked + .Classlabel:before {
            transform: rotate(90deg) !important;
        }

        .maxl {
            margin: 25px;
        }

        .inline {
            display: inline-block;
        }

            .inline + .inline {
                margin-left: 10px;
            }

        .radio {
            color: #999;
            font-size: 15px;
            position: relative;
        }

            .radio span {
                position: relative;
                padding-left: 20px;
            }

                .radio span:after {
                    content: '';
                    width: 15px;
                    height: 15px;
                    border: 3px solid;
                    position: absolute;
                    left: 0;
                    top: 1px;
                    border-radius: 100%;
                    -ms-border-radius: 100%;
                    -moz-border-radius: 100%;
                    -webkit-border-radius: 100%;
                    box-sizing: border-box;
                    -ms-box-sizing: border-box;
                    -moz-box-sizing: border-box;
                    -webkit-box-sizing: border-box;
                }

            .radio input[type="radio"] {
                cursor: pointer;
                /*position: absolute;*/
                width: 100%;
                height: 100%;
                z-index: 1;
                opacity: 0;
                filter: alpha(opacity=0);
                -ms-filter: "progid:DXImageTransform.Microsoft.Alpha(Opacity=0)";
            }

                .radio input[type="radio"]:checked {
                    color: #0B8;
                    content: '\2713';
                }

                    .radio input[type="radio"]:checked + span {
                        color: #0B8;
                    }

                        .radio input[type="radio"]:checked + span:before {
                            content: '';
                            width: 5px;
                            height: 5px;
                            /*position:absolute;*/
                            background: #0B8;
                            left: 5px;
                            top: 6px;
                            border-radius: 100%;
                            -ms-border-radius: 100%;
                            -moz-border-radius: 100%;
                            -webkit-border-radius: 100%;
                        }

        .DisableBtn {
            font: bold 11px Arial, Helvetica, sans-serif;
            color: #CCC;
            text-align: center;
            width: 75px;
            height: 25px;
            cursor: pointer;
        }

        #jqgh_TblRequisition_BOQty, #jqgh_TblRequisition_cutting_avg, #jqgh_TblRequisition_BalQty, #jqgh_TblRequisition_ExtraPer, #jqgh_TblRequisition_BalQtyWithExtra, #jqgh_TblRequisition_CurrQty {
            text-align: right;
        }

        .CNumber {
            font-family: Calibri;
            font-size: 12px;
            text-align: right;
            width: 80px;
            height: 22px;
            border-radius: 5px;
            border: 1px solid gray;
        }

        .CDDL {
            font-family: Calibri;
            font-size: 12px;
            width: 84px;
            height: 27px;
        }


        .TextBox {
            width: 100%;
            text-align: left;
            resize: none;
            text-transform: uppercase;
            border: 1px solid gray;
            box-sizing: border-box;
            height: 100% !important;
            font-size: 11px;
        }

            .TextBox:focus {
                text-align: left;
                resize: none;
                text-transform: uppercase;
                border: 1px solid gray;
                border-radius: 5px;
                height: 200px !important;
                width: 400px !important;
                position: absolute;
                z-index: 110;
                margin-left: calc(5% - 440px);
                -webkit-animation: fadeIn 1s;
                animation: fadeIn 1s;
                font-size: 11px;
                padding-left: 0px;
            }

        @-webkit-keyframes fadeIn {
            from {
                opacity: 0;
            }

            to {
                opacity: 1;
            }
        }

        @keyframes fadeIn {
            from {
                opacity: 0;
            }

            to {
                opacity: 1;
            }
        }

        [tooltip]:before {
            /* needed - do not touch */
            content: attr(tooltip);
            position: absolute;
            opacity: 0;
            /* customizable */
            transition: all 0.15s ease;
            padding: 10px;
            color: white;
            /*color: #333;*/
            border-radius: 10px;
            box-shadow: 2px 2px 1px silver;
            z-index: 9999;
        }

        [tooltip]:hover:before {
            /* needed - do not touch */
            opacity: 1;
            /* customizable */
            background: #ff6a00;
            margin-top: 14px;
            margin-left: 30px;
        }

        [tooltip]:not([tooltip-persistent]):before {
            pointer-events: none;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <input type="hidden" id="HGstType" />
    <input type="hidden" id="HCurrentValue" />
    <input type="hidden" id="HCompcode" />
    <input type="hidden" id="HUName" />
    <input type="hidden" id="HCompanyName" />
    <input type="hidden" id="HsoftUserName" />
    <input type="hidden" id="HCompID" />
    <input type="hidden" id="HFactory" />
    <input type="hidden" id="HCompany" />
    <input type="hidden" id="HUsername" />
    <input type="hidden" id="HCompname" />
    <input type="hidden" id="HMatType" />
    <input type="hidden" id="HMode" />
    <input type="hidden" id="HSplitPer" />
    <input type="hidden" id="HTransferPer" />
    <input type="hidden" id="HProdSTOCK" value="0" />
    <input type="hidden" id="HdaysRight" />
    <input type="hidden" id="HPartyType" value="" />
    <input type="hidden" id="HDELPER" value="0" />
    <input type="hidden" id="HKnits_Flag" value="N" />
    <input type="hidden" id="HIssueType" value="" />
    <input type="hidden" id="HOldPartyType" value="" />
    <input type="hidden" id="HDeallocate" value="0" />
    <input type="hidden" id="HPartycompwise" value="0" />

    <input type="hidden" id="HEwayBillGen" value="0" />
    <input type="hidden" id="HEwayPrint" value="0" />
    <input type="hidden" id="HEwaycancel" value="0" />

    <table style="margin-bottom: 0px; width: 1067px;" class="tableshadow">
        <tr style="box-shadow: 1px 1px 5px #CCC; border-radius: 2px; border: 1px solid #CCC;">
            <td colspan="2">
                <table style="width: 100%;">
                    <tr>
                        <td style="width: 723px;">
                            <span>
                                <label class="lblTnaGen" style="font-size: 15px" id="LblMainHeading">
                                    Fabric Issue Challan Against Jobber</label>
                            </span>
                            <span style="padding-left: 15px; font-weight: bold;">Challan #:  
                            <label id="LblChallanNo">XXXXXXXXX</label>
                            </span>

                            <span style="padding-left: 10px; font-weight: bold;">Date :  
                            <input type="text" id="txtChallanDt" style="width: 75px; font-family: Calibri; background-color: #e6f7fc; border: 1px solid #d4f5ff;" readonly="readonly" />
                            </span>
                        </td>
                        <td style="width: 260px;">
                            <table style="width: 100%;">
                                <tr>
                                    <td style="text-align: right" colspan="2">
                                        <input type="button" id="btnEwayBill" class="ButtonNormal" value="EwayBill" style="width: 60px" />

                                        <input type="button" id="btnPrint" class="ButtonNormal" value="Print" style="width: 45px" />
                                        <input type="button" id="btnADD" class="ButtonNormal" value="New" style="width: 45px" />
                                        <input type="button" id="btnEDIT" class="ButtonNormal" value="Open" style="width: 45px" />
                                        <input type="button" id="btnSave" class="ButtonNormal" value="Save" style="width: 52px" />
                                    </td>

                                </tr>
                            </table>

                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <input type="checkbox" id="cb1" checked="checked" class="XpandCheck" /><label for="cb1" class="Classlabel" style="display: block; width: 97%;" id="CollapseExpad1"> Filter  </label>
            </td>
        </tr>
        <tr>
            <td style="vertical-align: top" colspan="2">
                <div id="FilterArea">
                    <table style="height: 100%; width: 100%; border-right: none">
                        <tr>
                            <td>

                                <select id="DDLType" style="width: 132px;">
                                    <option value="Process">Process</option>
                                    <option value="Grey">Grey</option>
                                </select>
                            </td>
                            <td>
                                <select id="DDLIssueTo" style="width: 132px;">
                                    <option value="0">Processor</option>
                                    <option value="1" selected="selected">Jobber</option>
                                    <option value="2">General</option>
                                    <option value="3">Other</option>
                                </select>
                            </td>
                            <td>

                                <select id="DDLStatus" style="width: 132px;">
                                    <option value="0">Fresh</option>
                                    <option value="1">Returnable</option>
                                    <option value="2">Reprocessing</option>
                                    <option value="3">Reject</option>
                                    <option value="4">Inter Transfer</option>
                                    <option value="5">Debit Note</option>
                                </select>

                            </td>
                            <td>
                                <select id="DDLPurchaseType" style="width: 132px;">
                                    <option value="0">-Purchase Type-</option>
                                </select>
                            </td>
                            <td colspan="3">
                                <div id="Dv_Party">
                                </div>
                                <div id="container" style="display: none">
                                    <div id="DvVendorAddress">
                                    </div>
                                </div>

                            </td>
                            <td>
                                <span class='ui-icon ui-icon-help' title='Please click to show Party Detail...' id="PartyAddress"></span>

                            </td>
                        </tr>
                        <tr id="Tr1">
                            <td id="TR1TD1">
                                <div id="Dv_Buyer">
                                </div>

                            </td>
                            <td id="TR1TD2">
                                <div id="Dv_Style">
                                </div>

                            </td>
                            <td id="TR1TD3">
                                <div id="Dv_KeyNumber">
                                </div>
                            </td>
                            <td colspan="2" id="TR1TD4">
                                <div id="Dv_Reference">
                                </div>
                            </td>
                            <td>
                                <label id="lblExtra" style="display: none" title="Checked if you have requirement !.. ">
                                    <input type="checkbox" value="0" id="ChkExtra" />
                                    Extra</label>
                            </td>
                            <td rowspan="2" style="vertical-align: bottom">
                                <input type="button" id="BtnExecute" value="Execute" class="ButtonNormal BtnExecute" style="width: 180px;" /></td>
                            <td></td>
                        </tr>
                        <tr id="Tr2">
                            <td>
                                <div id="Dv_Fabric">
                                </div>
                            </td>
                            <td>
                                <div id="Dv_Print">
                                </div>
                            </td>
                            <td>
                                <div id="Dv_Colour">
                                </div>
                            </td>
                            <td>
                                <div id="Dv_Quality">
                                </div>
                            </td>
                            <td>
                                <div id="Dv_Process">
                                </div>
                            </td>
                            <td>
                                <div id="Dv_UOM">
                                </div>
                            </td>
                            <td>&nbsp;</td>
                        </tr>

                    </table>
                </div>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <input type="checkbox" id="cb2" class="XpandCheck" />
                <label for="cb2" class="Classlabel" style="display: block; width: 97%;" id="CollapseExpad2">Entry Area  </label>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <div id="EntryArea" style="width: 100%; box-shadow: 1px 1px 5px #CCC; border-radius: 2px; border: 1px solid #CCC; height: 370px">
                    <table style="width: 97%;">
                        <tr>

                            <td>
                                <div id="DvChallanType">
                                    <select id="ddlChallanType">
                                        <option value="EWAYBILL">EWAY BILL</option>
                                    </select>
                                </div>
                            </td>

                            <td>
                                <input id="txtEwayBillNo" type="text" style="height: 22px; width: 100px; border: 1px solID gray; border-radius: 3px;" placeholder="Eway Bill No" />
                            </td>

                            <td>
                                <div id="DvTaxJob">
                                    <select id="ddltaxJob">
                                        <option value="Y">Tax Invoice</option>
                                        <option value="J" selected="selected">Job Work</option>
                                        <option value="D">Debit</option>
                                        <option value=""></option>
                                    </select>
                                </div>
                            </td>
                            <td>
                                <span style="padding-left: 20px; font-weight: bold;">Total Challan Qty :
                                <label id="lblChallanQty" style="color: red">0</label>
                                </span>
                            </td>
                            <td>
                                <span style="padding-left: 20px; font-weight: bold;">Challan Value :                                
                                <label id="lblChallanValue" style="color: red">0</label>
                                </span>
                            </td>

                            <td>
                                <span id="SpnId" style="font-size: 12px; font-weight: bold">TCS %</span>
                                <input type="text" id="TxtTCSPer" style="height: 22px; width: 30px; border: 1px solID gray; border-radius: 3px; text-align: right" onkeypress="return restrictInput(this, event,  integerOnly,7);" disabled="disabled" value="0" /></td>

                            <td>
                                <input type="text" id="TxtTotalTCS" style="height: 22px; width: 90px; border: 1px solID gray; border-radius: 3px; text-align: right" onkeypress="return restrictInput(this, event,  integerOnly,7);" disabled="disabled" />
                            </td>

                            <td align="right">
                                <input type="button" id="BtnRemarks" class="ButtonNormal" style="width: 65px" value="Remarks" />
                                <div id="DivBigRemarks" style="display: none; resize: none" align="center" class="MainDdl">
                                    <textarea id="TxtRemarks" cols="50" rows="10" style="resize: none"></textarea>
                                </div>
                                <input type="button" id="BtnAddMore" value="Add" class="ButtonNormal" style="width: 50px; display: none" />
                            </td>
                        </tr>
                        <tr>
                            <td colspan="8">
                                <div id="FirstGrid">
                                    <table id="GrdIssueChallan"></table>
                                    <div id="GrdIssueChallanpaging"></div>
                                </div>
                                <div id="SecondGrid" style="display: none">
                                    <table id="GrdIssueChallanDetail"></table>
                                    <div id="GrdIssueChallanDetailpaging"></div>
                                </div>

                            </td>

                        </tr>
                    </table>


                </div>
            </td>
        </tr>
    </table>
    <div id="GeneralItem">
        <table id="TblPopup">
        </table>
    </div>
    <div id="wait">
        <div style="height: 100px">
            <br />
            <br />
            <img src="../../../../images/updateProgress.gif" />

            <br />
            Please Wait While Loading Data ...
        </div>
    </div>
    <div id="DialogStock" style="display: none">
        <div id="DvStock">
        </div>
        <table id="GrdGrnwise" style="display: none"></table>
        <table id="GrdGrnwiseAll" style="display: none"></table>
    </div>
    <div id="DvConfirm" style="overflow: hidden; display: none">
        <h5>Are you sure to save ?</h5>
    </div>
    <div id="DvRate" style="display: none;">
        <center>
            <table style="font-family: Calibri; background-color: #e6f7fc; font-size: 12px; width: 100%">
                <tr>
                    <td>
                        <table>
                            <tr>
                                <td></td>
                                <td></td>
                            </tr>
                            <tr>
                                <td>HSN Code</td>
                                <td>
                                    <span tooltip="Press F2 To HSN Detail.." id="SpnAdvan1">
                                        <input id="txtHSNCode" type="text" onkeypress="return restrictInput(this, event,  integerOnly,7);" class="CNumber" />
                                    </span>

                                </td>

                            </tr>
                            <tr>
                                <td>GST %</td>
                                <td>
                                    <select id="ddlGSTPer" onblur="CalculateValue(0,0)" class="CDDL">
                                        <option value="0">0</option>
                                        <option value="5">5</option>
                                        <option value="12">12</option>
                                        <option value="18">18</option>
                                        <option value="28">28</option>
                                    </select>
                                </td>
                            </tr>
                            <tr>
                                <td>Item Rate (Approx)</td>
                                <td>
                                    <input id="txtItemRate" type="text" onkeypress="return restrictInput(this, event,  integerOnly,5);"
                                        onblur="CalculateValue(0,0)" class="CNumber" />
                                </td>
                            </tr>
                            <tr>
                                <td>Value</td>
                                <td>
                                    <input id="txtValue" type="text" disabled="disabled" class="CNumber" />
                                </td>
                            </tr>

                            <tr>
                                <td>CGST Rate (In %)</td>

                                <td>
                                    <input id="txtCGSTRate" type="text" disabled="disabled" class="CNumber" />
                                </td>
                            </tr>
                            <tr>
                                <td>CGST Amount</td>

                                <td>
                                    <input id="txtCGSTValue" type="text" disabled="disabled" class="CNumber" />
                                </td>
                            </tr>

                            <tr>
                                <td>SGST Rate (In %)</td>

                                <td>
                                    <input id="txtSGSTRate" type="text" disabled="disabled" class="CNumber" /></td>
                            </tr>
                            <tr>
                                <td>SGST Amount</td>
                                <td>
                                    <input id="txtSGSTValue" type="text" disabled="disabled" class="CNumber" /></td>
                            </tr>
                            <tr>
                                <td>IGST Rate (In %)</td>
                                <td>
                                    <input id="txtIGSTRate" type="text" disabled="disabled" class="CNumber" /></td>
                            </tr>
                            <tr>
                                <td>IGST Amount</td>
                                <td>

                                    <input id="txtIGSTValue" type="text" disabled="disabled" class="CNumber" />
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </center>
    </div>
    <div id="DVOpenDialog" style="display: none">
        <table width="100%">
            <tr>

                <td style="width: 97px; font-weight: bold; padding-left: 1px;">Fab. Type :</td>
                <td style="width: 146px;">
                    <select id="DDLFabricTypeEdit" class="MDropDown">
                        <option value="0">Grey</option>
                        <option value="1" selected="selected">Process</option>
                    </select>
                </td>
                <td style="width: 103px; font-weight: bold">Purchase Type :</td>
                <td class="TdContant">
                    <select id="DDLPurchaseTypeEdit" class="MDropDown" name="D5">
                        <option value="2" selected="selected">Local</option>
                        <option value="1">Import</option>

                    </select>
                </td>
                <td style="width: 80px; font-weight: bold">Status :</td>

                <td class="TdContant">
                    <select id="DDLPurchaseStatusEdit" class="MDropDown" name="D1" style="width: 142px">
                        <option value="0" selected="selected">Fresh</option>
                        <option value="1">Reprocessing</option>
                        <option value="2">Returned</option>
                        <option value="3">Inter Transfer</option>
                    </select>
                </td>

            </tr>

            <tr>
                <td colspan="4">
                    <span style="width: 97px; font-weight: bold; padding-left: 4px;">Search Challan#</span> &nbsp;
                    <input type="text" id="txtChallanNo" placeholder="Search Challan# here" class="textNormal" style="width: 138px;" />

                    <span style="color: red; font-size: 15px; font-weight: bold;">OR</span>
                    <span class="HeadStyle">Search Style#</span>
                    <input type="text" id="TxtSearchChallanStyle" placeholder="Search Style# here" class="textNormal" style="width: 137px; margin-left: 8px;" />
                    <input type="button" id="BtnSearch" value="Search" class="btnNew" />


                </td>

                <td align="right" colspan="2">
                    <input type="button" id="BtnShow" value="Show" class="btnNew" style="margin-right: 40px;" />
                </td>
            </tr>
            <tr>
                <td colspan="6">
                    <hr style="border: none; height: 1px; background-color: gray" />
                </td>

            </tr>

            <tr>
                <td colspan="6">
                    <table id="GrdOpenGrid"></table>
                </td>
            </tr>
        </table>

    </div>
    <div id="DvReportDialog" style="display: none">
        <table style="width: 100%">
            <tr>
                <td>
                    <div id="ChkPrintArea" style="font-weight: bold; font-size: 12px; font-family: Calibri"></div>
                    <hr style="background-color: #1a1212; border: 0 none; color: #eee; height: 1px;" />
                </td>
            </tr>

            <tr>
                <td style="font-weight: bold; font-size: 11px;">Challan No. : 
                    <input type="text" id="TxtPrintCHNo" class="textNormal" placeholder="Enter From Challan# here.." style="width: 150px;" />
                    <input type="text" id="TxtTOPrintCHNo" class="textNormal" placeholder="Enter To Challan# here.." style="width: 150px;" />
                </td>
            </tr>
            <tr>
                <td>
                    <table id="TblStyleWise" style="display: none">
                        <tr>
                            <td style="font-weight: bold; font-size: 11px">Buyer : </td>
                            <td>
                                <div id="DvPrintBuyer"></div>
                            </td>
                            <td style="font-weight: bold; font-size: 11px">Style : </td>
                            <td>
                                <div id="DvPrintStyle"></div>
                            </td>
                            <td style="font-weight: bold; font-size: 11px">Key Number: </td>
                            <td>
                                <div id="DvPrintKey_Number"></div>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>

        </table>

    </div>
    <div id="DlgHSNHelp" style="display: none">
        <table id="GrdHSNHelp"></table>
    </div>
    <div id="DlgSupplier" style="display: none">
        <div id="DvSupplier"></div>
    </div>
    <div id="DVLotDetail" style="display: none">
        <table>
            <tr>
                <td align="right">
                    <input type="button" id="BtnAaddLot" class="btnNew" value="Add" /></td>
            </tr>
            <tr>
                <td>
                    <table id="GrdLotEntry"></table>
                </td>
            </tr>
        </table>
    </div>
    <div id="DvDeallocateConfirm" style="overflow: hidden; display: none">
        <h5>Are you sure to Deallocate  ?</h5>
    </div>
    <div id="DVDeallocation" style="display: none">
        <table>
            <tr>
                <td>
                    <label id="LblItem" style="font-family: Calibri; font-size: 12px; color: red"></label>
                </td>
            </tr>
            <tr>
                <td><b>Qty:-</b>
                    <input type="text" id="TxtDealloactedQty" class="textNumeric" value="0" onkeypress="return restrictInput(this, event,  integerOnly,5);" />

                </td>
            </tr>

            <tr>
                <td align="right">
                    <input type="button" id="Btn_deallocate" class="btnNew" value="Deallocate" /></td>
            </tr>

        </table>
    </div>
    <div id="dlg_EwayBil" style="display: none">
        <label id="lblPrintEwayBill">
            <input type="radio" id="RdPrintEwayBill" name="EwayTask" checked="checked" value="1" />
            Print Eway Bill
        </label>
        <label id="lblCancelEwayBill">
            <input type="radio" id="RdCancelEwayBill" name="EwayTask" value="2" />
            Cancel Eway Bill
        </label>

        <div id="DvPrintType">
            <label>
                <input type="radio" id="RdPrintBasic" name="PrintType" checked="checked" value="BASIC" />
                Basic
            </label>
            <label>
                <input type="radio" id="RdPrintDetailed" name="PrintType" value="DETAILED" />
                Detailed
            </label>
        </div>
    </div>
    <div id="DvConfirmEwaybill" style="overflow: hidden; display: none">
        <h5>Are you sure to cancelled Eway Bill ?</h5>
    </div>
    <div id="dialog-leftOverModal1" style="display: none">
    </div>
      <div id="dialog-ToBeReceiveModal1" style="display: none">
    </div>
    <div id="DVToBeIssueDialog" style="display: none">
        <table width="100%">
            <tr>
                <td colspan="4"></td>
                <td align="right" colspan="2">
                    <input type="button" id="BtnToBeIssue" value="View" class="btnNew" style="margin-right: 40px;" />
                    <input type="button" id="BtnToBeIssueSave" value="Save" class="btnNew" style="margin-right: 40px;" />
                </td>
            </tr>
            <tr>
                <td colspan="6">
                    <hr style="border: none; height: 1px; background-color: gray" />
                </td>
            </tr>
            <tr>
                <td colspan="6">
                    <table id="GrdPendingToBeIssue"></table>
                </td>
            </tr>
        </table>
    </div>

</asp:Content>

