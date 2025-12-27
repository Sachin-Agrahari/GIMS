<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.Master" AutoEventWireup="true" Inherits="ExportOrder_Entry_GRN_GRN_Fab" CodeFile="GRN_Fab.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <link href="/JS/jqwidgets/styles/jqx.base.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="/JS/jqwidgets/jqxcore.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxdata.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxbuttons.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxscrollbar.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxlistbox.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxcombobox.js"></script>
    <script src="/JS/GRN/GRN_AgainstPO/GRN_Fab-13.7.js" type="text/javascript"></script>
    <link href="/css/PurchaseOrder/Purchaseorder.css" rel="stylesheet" />

<%--        <script src="http://www.guriddo.net/demo/js/jquery.min.js" type="text/javascript"></script>
    <script src="http://www.guriddo.net/demo/js/trirand/jquery.jqGrid.min.js" type="text/javascript"></script>--%>

    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.src.js" type="text/javascript"></script>

<%--    
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>--%>
     

    <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/igCombo/modernizr-2.8.3.js" type="text/javascript" ></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.core.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.lob.js" type="text/javascript"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxmenu.js" ></script>
    


    <style type="text/css">
        .MDropDown {
            width: 141px;
            height: 25px;
            font-size: 14px;
            font-family: Calibri;
            text-align: left;
            padding-left: 1px;
            border-radius: 1px;
            border: 1px solid #CCC;
            padding-bottom: 4px;
            margin-top: 3px;
        }
          #DVLotDetail{
            height:800px !important;
        }

        .TxtNumeric {
            width: 136px;
            font-size: 13px;
            font-family: Calibri;
            text-align: right;
            height: 21px;
            border-radius: 4px;
            box-shadow: 1px 1px 5px #CCC;
            border: 1px solid #CCC;
        }

        .ui-igcombo-list {
            max-height: 450px !important;
        }

        /*.ui-igcombo-list-overflow {
            position: relative;
            overflow-x: hidden;
            overflow-y: auto;
        }*/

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
            z-index: 1005;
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

        .Classlabel:hover {
            cursor: pointer;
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

        .tabs {
            width: 100%;
            display: inline-block;
            margin-left: -40px;
        }
        /*----- Tab Links -----*/
        /* Clearfix */
        .tab-links:after {
            display: block;
            /*clear: both;*/
            content: '';
        }

        .tab-links li {
            margin: 0px 0px;
            float: left;
            list-style: none;
            text-decoration: none;
        }

        .tab-links a {
            padding: 9px 15px;
            display: inline-block;
            border-radius: 10px 10px 0px 0px;
            background: #BAC7D1;
            font-size: 16px;
            font-weight: 600;
            color: #4c4c4c;
            transition: all linear 0.15s;
            text-decoration: none;
        }

            .tab-links a:hover {
                background: #a7cce5;
                text-decoration: none;
            }

        li.active a, li.active a:hover {
            padding: 9px 15px;
            display: inline-block;
            border-radius: 10px 10px 0px 0px;
            background: #7FB5DA;
            font-size: 16px;
            font-weight: 600;
            color: #4c4c4c;
            transition: all linear 0.15s;
            text-decoration: none;
        }
        /*----- Content of Tabs -----*/
        .tab-content {
            padding: 15px;
            border-radius: 3px;
            box-shadow: -1px 1px 1px rgba(0,0,0,0.15);
            background: #fff;
        }

        .tab {
            display: none;
        }

            .tab.active {
                display: block;
            }

        .slideThree input[type=checkbox] {
            visibility: hidden;
        }

        .slideThree {
            width: 60px !important;
            height: 26px;
            background: #00a2e8;
            /*margin: 2px auto;*/
            -webkit-border-radius: 50px;
            -moz-border-radius: 50px;
            border-radius: 50px;
            position: relative;
            -webkit-box-shadow: inset 0px 1px 1px rgba(0,0,0,0.5), 0px 1px 0px rgba(255,255,255,0.2);
            -moz-box-shadow: inset 0px 1px 1px rgba(0,0,0,0.5), 0px 1px 0px rgba(255,255,255,0.2);
            box-shadow: inset 0px 1px 1px rgba(0,0,0,0.5), 0px 1px 0px rgba(255,255,255,0.2);
        }

            .slideThree:after {
                content: 'OFF';
                font: 12px/26px Arial, sans-serif;
                color: #f5f5f5;
                position: absolute;
                right: 5px;
                z-index: 0;
                font-weight: bold;
                text-shadow: 1px 1px 0px rgba(255,255,255,.15);
            }

            .slideThree:before {
                content: 'ON';
                font: 12px/26px Arial, sans-serif;
                color: #4bde4b;
                position: absolute;
                left: 10px;
                z-index: 0;
                font-weight: bold;
            }

            .slideThree label {
                display: block;
                width: 25px;
                height: 20px;
                -webkit-border-radius: 50px;
                -moz-border-radius: 50px;
                border-radius: 50px;
                -webkit-transition: all .4s ease;
                -moz-transition: all .4s ease;
                -o-transition: all .4s ease;
                -ms-transition: all .4s ease;
                transition: all .4s ease;
                cursor: pointer;
                position: absolute;
                top: 3px;
                left: 3px;
                z-index: 1;
                -webkit-box-shadow: 0px 2px 5px 0px rgba(0,0,0,0.3);
                -moz-box-shadow: 0px 2px 5px 0px rgba(0,0,0,0.3);
                box-shadow: 0px 2px 5px 0px rgba(0,0,0,0.3);
                background: #fcfff4;
                background: -webkit-linear-gradient(top, #fcfff4 0%, #dfe5d7 40%, #b3bead 100%);
                background: -moz-linear-gradient(top, #fcfff4 0%, #dfe5d7 40%, #b3bead 100%);
                background: -o-linear-gradient(top, #fcfff4 0%, #dfe5d7 40%, #b3bead 100%);
                background: -ms-linear-gradient(top, #fcfff4 0%, #dfe5d7 40%, #b3bead 100%);
                background: linear-gradient(top, #fcfff4 0%, #dfe5d7 40%, #b3bead 100%);
                filter: progid:DXImageTransform.Microsoft.gradient( startColorstr='#fcfff4', endColorstr='#b3bead',GradientType=0 );
            }

            .slideThree input[type=checkbox]:checked + label {
                left: 30px;
            }


        .info {
            position: absolute;
            display: none;
            z-index: 105;
            left: 0;
            top: 0;
            width: 0;
            height: 0;
            background-color: black;
            border: 1px solid white;
            color: white;
            font-weight: normal;
            padding: 8px;
        }

        .HeadStyle {
            font-family: Calibri;
            font-weight: bold;
            font-size: 12px;
        }

        .ui-jqgrid-sdiv .ui-jqgrid-ftable .footrow input {
            background-color: #bcbcbc;
            background-image: none;
        }

        .ui-th-ltr, .ui-jqgrid .ui-jqgrid-htable th.ui-th-ltr {
            border-left: 0px none;
            height: 37px;
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div style="min-width: 1100px; max-width: 1200px;">
        <input type="hidden" id="HCompcode" />
        <input type="hidden" id="HKnits_Flag" />
        <input type="hidden" id="HMatType" />
        <input type="hidden" id="HPOCoordinator" value="0" />
        <input type="hidden" id="HDecimal" />
        <input type="hidden" id="HStockType" />
        <input type="hidden" id="HCompany" />
        <input type="hidden" id="HFactory" />
        <input type="hidden" id="HUsername" />
        <input type="hidden" id="HCompname" />
        <input type="hidden" id="HMaxOrderPrice" />
        <input type="hidden" id="HGRNType" />
        <input type="hidden" id="HUserId" />
        <input type="hidden" id="HDelPer" value="0" />
        <input type="hidden" id="HActualPODate" />
        <input type="hidden" id="HGSTType" />
        <input type="hidden" id="HImport" value="2" />
        <input type="hidden" id="HRatePer" value="0" />
        <input type="hidden" id="HBreakGRNPer" value="0" />

        <table style="width: 100%">
            <tr>
                <td colspan="4" class="MainHeading">
                    <label id="LblmainHeading"></label>
                </td>

                <td style="width: 175px"><span style="font-family: Calibri; font-size: 13px; font-weight: bold">Grn_No:</span>
                    <input type="text" id="TxtGRNNO" class="textNormal" style="width: 115px" disabled="disabled" /></td>
                <td style="width: 175px"><span style="font-family: Calibri; font-size: 13px; font-weight: bold">Grn Date : </span>
                    <input type="text" id="TxtGrnDate" class="textDate" readonly="readonly" style="width: 80px; text-align: center" />

                </td>
                <td colspan="4" align="right" style="width: 350px;">
                    <input type="button" id="BtnPrint" value="Print" class="Button" style="display: none" />
                    <input type="button" id="BtnNew" value="New" class="Button" style="display: none" />
                    <input type="button" id="BtnOpen" value="Open" class="Button" style="display: none" />
                    <input type="button" id="BtnSave" value="Save" class="Button" style="display: none" /></td>
            </tr>
            <tr>
                <td colspan="10">
                    <input type="checkbox" id="cb1" checked="checked" class="XpandCheck" /><label for="cb1" class="Classlabel" style="display: block; width: 97%;" id="CollapseExpad1"> Filter  </label>
                </td>
            </tr>
            <tr>
                <td colspan="10">
                    <div id="GridFilter">
                        <table style="width: 100%">
                            <tr>
                                <td class="HeadTDSmall">Fabric Type</td>
                                <td class="HeadCol">:</td>
                                <td class="TdContant">
                                    <select id="DDLFabricType" class="MDropDown">
                                        <option value="Grey">Grey</option>
                                        <option value="Process" selected="selected">Process</option>
                                    </select>
                                </td>

                                <td class="HeadTD" id="TdPurchaseName" style="width: 80px;">Pur. Type</td>
                                <td class="HeadCol" id="TdPurchaseCOl">:</td>
                                <td class="TdContant" id="TdPurchaseDDL" colspan="2">
                                    <select id="DDLPurchaseType" class="MDropDown" name="D5" style="width: 200px;">
                                        <option value="2" selected="selected">Local</option>
                                        <option value="1">Import</option>
                                    </select>
                                </td>

                                <td class="HeadTDSmall" style="width: 85px;">Status</td>
                                <td class="HeadCol">:</td>
                                <td class="TdContant">
                                    <select id="DDLPurchaseStatus" class="MDropDown" name="D1" style="width: 200px;">
                                        <option value="0" selected="selected">Fresh</option>
                                        <option value="1">Reprocessing</option>
                                        <option value="2">Returned</option>
                                        <option value="3">Inter Transfer</option>

                                    </select>
                                    <%--<option value="3">Reject</option> Remove By Pawans Sir No Required IN GRN --%> 
                                </td>

                              

                                <td class="HeadTD" colspan="2" >

                                    <div class="slideThree">
                                        <input type="checkbox" value="None" id="ChkBillable" name="check" checked="checked" />

                                        <label for="ChkBillable"></label>
                                        <span style='padding-left: 50px; position: absolute'>Billable</span>
                                    </div>

                                </td>
                                <td class="HeadTD" style="width: 150px;">
                                    <div class="slideThree" id="DvWidthWise">
                                        <input type="checkbox" value="None" id="ChkWidthWise" name="check" checked="checked" />

                                        <label for="ChkWidthWise"></label>
                                        <span style='padding-left: 50px; width: 120px; position: absolute'>Width Wise</span>
                                    </div>
                                </td>
                                  <td class="HeadTD" id="TdPurchaseNameBlank" style="display: none" ></td>

                                <%--    <td class="HeadCol" id="TdPurchaseCOlBlank" style="display:none"></td>
                                <td class="HeadCol" id="TdPurchaseDDLBlank" style="display:none"></td>--%>
                            </tr>
                            <tr>
                                <td class="HeadTDSmall">Recvd Against</td>
                                <td class="HeadCol">:</td>
                                <td class="TdContant">

                                    <select id="DDLRecvdAgainst" class="MDropDown" name="D2">
                                        <option value="Purchase Order" selected="selected">Purchase Order</option>
                                        <option value="Processor">Processor</option>
                                        <%--  <option value="2">Jobber</option>--%>
                                        <option value="Issue Challan">Issue Challan</option>

                                    </select>
                                </td>
                                <td class="HeadTD">Vendor</td>
                                <td class="HeadCol">:</td>
                                <td class="HeadCol">
                                    <input type="text" id="DDLParty" />
                                    <div id="container" style="display: none">
                                        <div id="DvVendorAddress">
                                        </div>
                                    </div>

                                </td>
                                <td class="HeadCol">
                                    <span class='ui-icon ui-icon-help' title='Please click to show Party Detail...' id="PartyAddress"></span></td>
                                <td class="HeadTDSmall" style="width: 50px;">Bill In</td>
                                <td class="HeadCol">:</td>
                                <td class="TdContant">
                                    <input type="text" id="DDLBillIn" />
                                </td>
                                      <td class="HeadTDSmall"><label class="Company" >Company</label></td>
                                <td class="HeadCol"><label class="Company" >:</label>
                                    
                                </td>
                                <td class="TdContant" colspan="2" >
                                    <span  class="Company" ><input type="text" id="DDLCompany" /></span></td>
                            </tr>

                            <tr>
                                <td class="HeadTDSmall">Challan No</td>
                                <td class="HeadCol"></td>
                                <td class="TdContant">
                                    <input type="text" id="txtChallanNO" class="textNormal" style="width: 137px" />
                                </td>
                                <td class="HeadTD">Challan Date</td>
                                <td class="HeadCol">:</td>
                                <td class="HeadCol" colspan="2">
                                    <input type="text" id="TxtChallanDate" class="textNormal" style="width: 139px" /></td>
                                <td class="HeadTDSmall" style="width: 50px;">
                                    <label id="LblPONoHead">PO. No.</label>
                                    <input type="checkbox" id="ChkWithoutBalOpen" value="1" />
                                </td>

                                <td class="HeadCol" id="POHeadCol"><span class='ui-icon ui-icon-help' title='Please click to show PO Help...' id="SpnPoNoHelp"></span></td>
                                <td class="TdContant">
                                    <input type="text" id="DVPONO" />
                                </td>
                             <td class="HeadTDSmall">Sample</td>
                                <td class="HeadCol">:</td>
                                <td class="TdContant" colspan="2">
                                    <select id="DDLSample" class="MDropDown" name="D4">
                                        <option value="Sample">Sample</option>
                                        <option value="Sample(L)">Sample(L)</option>
                                        <option value="Sample(P)">Sample(P)</option>
                                        <option value="Sample(S)">Sample(S)</option>
                                        <option value="" selected="selected"></option>

                                    </select></td>
                            </tr>

                            <tr>
                                <td class="HeadTDSmall">&nbsp;</td>
                                <td class="HeadCol">&nbsp;</td>
                                <td class="TdContant">
                                    &nbsp;</td>
                                <td class="HeadTD">&nbsp;</td>
                                <td class="HeadCol">&nbsp;</td>
                                <td class="HeadCol" colspan="2">
                                    &nbsp;</td>
                                <td class="HeadTDSmall" style="width: 50px;">
                                    &nbsp;</td>

                                <td class="HeadCol" id="POHeadCol">&nbsp;</td>
                                <td class="TdContant">
                                    &nbsp;</td>
                                  <td class="TdContant" align="right" colspan="4" style="width: 350px;">
                                    <input type="button" id="BtnAuditRemarks" class="Button" value="Remarks" title="Remarks For Audit" style="width: 60px;" />
                                    <input type="button" id="BtnInvoiceDetail" class="Button" value="Invoice" style="width: 50px;" />
                                    <input type="button" id="BtnImportGSTDetail" class="Button" value="Import GST" style="display: none; width: 70px;" />
                                    <input type="button" id="BtnBaleDetail" class="Button" value="Bale Detail" style="display: none; width: 50px;" />
                                    <input type="button" id="BtnExecute" class="Button" value="Execute" style="width: 70px;" />
                                    <input type="button" id="BtnAddrow" class="Button" value="Add" style="display: none" />
                                </td>
                            </tr>
                        </table>
                    </div>
                </td>
            </tr>
            <tr>
                <td colspan="10">
                    <input type="checkbox" id="cb2" class="XpandCheck" /><label for="cb2" class="Classlabel" style="display: block; width: 97%;" id="CollapseExpad2">
                        Detail Information
                    </label>
                </td>
            </tr>
            <tr>
                <td colspan="10" align="center">
                    <div id="GridArea" style="display: none">
                        <table style="width: 100%;">
                            <tr>
                                <td style="width: 690px">
                                <td></td>
                                <td></td>
                                <td></td>

                                <td style="font-weight: bold; font-size: 12px;">Total Qty :-</td>
                                <td style="font-weight: bold; font-size: 12px;">
                                    <label id="LblTotalQty">0</label>
                                </td>
                                <td style="font-weight: bold; font-size: 12px;">Total Amount :-</td>
                                <td style="font-weight: bold; font-size: 12px;">
                                    <label id="LblTotalAmt">0</label>
                                </td>
                                <td style="width: 150px"></td>
                                <td></td>
                                <td></td>
                            </tr>

                            <tr>
                                <td colspan="11">
                                    <div class="DvPOdetail" align="center">

                                        <div id="Dvfirstgrid">
                                            <table id="GrdGRNGrouped"></table>
                                            <div id="GrdGRNGroupedpaging"></div>
                                        </div>

                                        <div id="DvSecondgrid" style="display: none">
                                            <table id="GrdGRNDetail"></table>
                                            <div id="GrdGRNDetailpaging"></div>
                                        </div>

                                    </div>
                                </td>
                            </tr>

                        </table>
                    </div>
                </td>
            </tr>
        </table>

    </div>
    <div id="DVOpenDialog" style="display: none">
        <table width="100%">
            <tr>

                <td style="width: 80px; font-weight: bold">Fabric Type :</td>
                <td>
                    <select id="DDLFabricTypeEdit" class="MDropDown">
                        <option value="0">Grey</option>
                        <option value="1" selected="selected">Process</option>
                    </select>
                </td>
                <td style="width: 105px; font-weight: bold">Purchase Type :</td>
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
                    <%--              <option value="3">Reject</option> Remove By Pawans Sir No Required IN GRN --%> 
                </td>
                <td style="width: 105px; font-weight: bold">Recvd Against :</td>

                <td class="TdContant">
                    <select id="DDLRecvdAgainstEdit" class="MDropDown" name="D2">
                        <option value="Purchase Order" selected="selected">Purchase Order</option>
                        <option value="Processor">Processor</option>

                        <option value="Issue Challan">Issue Challan</option>

                    </select>
                </td>
            </tr>

            <tr>
                <td colspan="6">
                    <span class="HeadStyle">Search GRN#</span> &nbsp;
                    <input type="text" id="TxtSearchGRNEdit" placeholder="Search GRN# here" class="textNormal" style="width: 138px;" />

                    <span style="color: red; font-size: 15px; font-weight: bold;">OR</span>
                    <span class="HeadStyle">Search Style#</span>
                    <input type="text" id="TxtSearchGRNStyle" placeholder="Search Style# here" class="textNormal" style="width: 137px; margin-left: 8px;" />
                    <input type="button" id="BtnSearch" value="Search" class="btnNew" />


                </td>

                <td align="right" colspan="2">
                    <input type="button" id="BtnShow" value="Show" class="btnNew" style="margin-right: 40px;" />
                </td>
            </tr>
            <tr>
                <td colspan="8">
                    <hr style="border: none; height: 1px; background-color: gray" />
                </td>

            </tr>

            <tr>
                <td colspan="8">
                    <table id="TblGRNOpen"></table>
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
                <td style="font-weight: bold; font-size: 11px;">GRN. No. : 
                    <input type="text" id="TxtPrintGRNNo" class="textNormal" placeholder="Enter From GRN# here.." style="width: 150px;" />
                    <input type="text" id="TxtTOPrintGRNNo" class="textNormal" placeholder="Enter To GRN# here.." style="width: 150px;" />
                </td>
            </tr>
            <tr style="display: none">
                <td style="text-align: left">
                    <label style="font-family: Calibri; font-size: 11px; font-weight: bold;">
                        <input type="checkbox" id="ChkStyleWisePrint" />
                        Style Wise
                    </label>
                </td>
            </tr>
            <tr style="display: none">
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
    <div id="DVConfirm" style="display: none">
        <label id="Lblmsg">Are you sure to Save  Current GRN ? </label>

    </div>
    <div id="DVConfirmSave" style="display: none">
        <label id="LblmsgSave">Are you sure to Save  Current GRN ? </label>

    </div>
    <div id="DVMainConfirmSave" style="display: none">
        <label id="LblmsgSaveMain">Are you sure to Save  Current GRN ? </label>

    </div>
        <div id="DVAlert" style="display: none">
        <div id="Dvmsg" style="width: 500px; overflow-wrap: break-word;"></div>
    </div>

    <%--  display: none--%>
    <div id="DlgInvoiceDetail" style="width: auto; min-height: 0px; height: 548px; display: none" class="ui-dialog-content ui-widget-content" scrolltop="0" scrollleft="0">
        <table>
            <tbody>

                <tr>
                    <td>
                        <span style="font-weight: bold; font-size: 12px;">Inv#</span>
                    </td>
                    <td>
                        <input id="TxtInvNO" class="textNormal" type="text" style="width: 135px">
                    </td>
                    <td>
                        <span style="font-weight: bold; font-size: 12px;">Inv Date</span>
                    </td>
                    <td class="auto-style1">
                        <input id="TxtInvDate" class="textDate" type="text" style="width: 135px">
                    </td>
                </tr>
                <tr>
                    <td>
                        <span style="font-weight: bold; font-size: 12px;">Gate Entry#</span>
                    </td>
                    <td>
                        <input id="TxtGateEntryNo" class="textNormal" type="text" style="width: 135px">
                    </td>
                    <td>
                        <span style="font-weight: bold; font-size: 12px;">Gate Entry Date</span>
                    </td>
                    <td class="auto-style1">
                        <input id="TxtGateEntryDate" class="textDate" type="text" style="width: 135px">
                    </td>

                </tr>
                <tr style="display: none">
                    <%--not Required By Pawan sir--%>
                    <td>
                        <span style="font-weight: bold; font-size: 12px;">Party Challan#</span>
                    </td>
                    <td>
                        <input id="TxtPartyChallanNo" class="textNormal" type="text" style="width: 135px"></td>
                    <td>
                        <span style="font-weight: bold; font-size: 12px;">Party Challan Date</span>
                    </td>
                    <td>
                        <input id="TxtPartyChallanDate" class="textDate" type="text" style="width: 135px">
                    </td>
                </tr>
                <tr id="TrShipMentDetail1" style="display: none">
                    <td style="font-weight: bold; font-size: 12px;">Ship Mode</td>
                    <td>
                        <select id="DDLShipMode" class="MDropDown" style="width: 140px;"></select>
                    </td>
                    <td style="font-weight: bold; font-size: 12px;">Name Of Transporter</td>
                    <td>
                        <select id="DDLTransporterName" class="MDropDown" style="width: 140px;"></select>
                    </td>
                </tr>
                <tr id="TrShipMentDetail2" style="display: none">
                    <td style="font-weight: bold; font-size: 12px;">Ship Bill #</td>
                    <td>
                        <input id="TxtShipBillNo" class="textNormal" type="text" style="width: 135px">
                    </td>
                    <td style="font-weight: bold; font-size: 12px;">Ship Bill Date</td>
                    <td>
                        <input id="TxtShipBillDate" class="textDate" type="text" style="width: 135px">
                    </td>
                </tr>
            </tbody>
        </table>
    </div>
    <div id="DlgGSTDetail" style="width: auto; min-height: 0px; height: 548px; display: none" scrolltop="0" scrollleft="0">

        <table style="width: auto;">
            <tbody>
                <tr>
             
                    <td style="font-weight: bold; font-size: 12px;">
                        <label id="LblGrossQty">Gross Qty</label></td>
                    <td class="auto-style1">
                        <input id="TxtGrossQty" class="textNumeric" type="text" onkeypress="return restrictInput(this, event, integerOnly);"/>
                    </td>

                </tr>
                <tr id="TrEmbQty" style="display: none">
                 
                    <td style="font-weight: bold; font-size: 12px;">Emb Qty</td>
                    <td class="auto-style1">
                        <input id="TxtEmbQty" class="textNumeric" disabled="disabled" type="text"/>
                    </td>

                </tr>
                <tr>
             
                    <td style="font-weight: bold; font-size: 12px;">Net Qty</td>
                    <td class="auto-style1">
                        <input id="TxtNetQty" class="textNumeric" disabled="disabled" type="text"/></td>
                </tr>

                <tr>
           
                    <td style="font-weight: bold; font-size: 12px;">HSN Code</td>
                    <td class="auto-style1">
                        <input id="TxtHSNCode" class="textNormal" type="text" style="width: 117px" onkeypress="return restrictInput(this, event, digitsOnly);"/></td>
                    <td></td>
                      <td style="font-weight: bold; font-size: 12px;">SAC Code</td>
                    <td class="auto-style1">
                        <input id="TxtSACCode" class="textNormal" type="text" style="width: 117px" onkeypress="return restrictInput(this, event, digitsOnly);"/></td>
                </tr>
            
                <tr>
                    <td colspan="5">
                        <hr style="background-color: #eee; border: 0 none; color: #eee; height: 1px;" />
                    </td>
                </tr>

                <tr>
                  
                    <td style="font-weight: bold; font-size: 12px;">Currency/Exec.</td>
                    <td class="auto-style1">
                        <select id="DDLCurrencyConv" style="width: 44%; height: 25px;" name="D3"></select>
                        <input id="TxtExeRate" class="textNumeric" value="0" style="width: 50px; height: 20px; vertical-align: top;" maxlength="10" type="text" onkeypress="return restrictInput(this, event, integerOnly);"/>
                    </td>
                    <td></td>
                    <td style="font-weight: bold; font-size: 12px; width: 150px;"    >Rate/Value In (<label id="LblCurrencyType">$</label>)</td>
                    <td class="auto-style1">
                        <input id="TxtCurrRate" class="textNumeric" value="0" style="width: 50px; height: 20px; vertical-align: top;" maxlength="10" type="text" onkeypress="return restrictInput(this, event, integerOnly);" disabled="disabled"/>
                        <input id="TxtCurrValue" class="textNumeric" value="0" style="width: 50px; height: 20px; vertical-align: top;" maxlength="10" type="text" onkeypress="return restrictInput(this, event, integerOnly);" disabled="disabled"/>
                    </td>

                </tr>
             

                <tr>
                    <td colspan="5">
                        <hr style="background-color: #eee; border: 0 none; color: #eee; height: 1px;" />
                    </td>

                </tr>
                <tr>
             
                    <td style="font-weight: bold; font-size: 12px;">GST %</td>
                    <td class="auto-style1">
                        <select id="DDLGSTPer" style="width: 121px; height: 25px;" name="D3">
                            <option value="0">0</option>
                            <option value="5">5</option>
                            <option value="12">12</option>
                            <option value="18">18</option>
                            <option value="28">28</option>
                        </select>

                    </td>

                </tr>


                <tr>
              
                    <td style="font-weight: bold; font-size: 12px;">Rate In ( INR )</td>
                    <td class="auto-style1">
                        <input id="TxtRateINR" class="textNumeric" value="0" maxlength="10" type="text" onkeypress="return restrictInput(this, event, integerOnly);" disabled="disabled"/>
                    </td>
                </tr>

                <tr>
                  
                    <td style="font-weight: bold; font-size: 12px;">Disc % / Tot. Disc.</td>
                    <td class="auto-style1">
                        <input id="TxtDiscount" class="textNumeric" value="0" onkeypress="return restrictInput(this, event, integerOnly);" maxlength="10" type="text" style="width: 43px"/>

                        <input id="TxtDiscountTotal" class="textNumeric" value="0" onkeypress="return restrictInput(this, event, integerOnly);" maxlength="10" type="text" style="width: 60px;"/>
                    </td>

                    <td class="auto-style1">&nbsp;</td>

                </tr>

                <tr>                 
                    <td style="font-weight: bold; font-size: 12px;">CGST</td>
                    <td class="auto-style1">
                        <input id="TxtCGST" class="textNumeric" value="0" disabled="disabled" type="text"/>
                    </td>
                    <td> </td>                    
                    <td style="font-weight: bold; font-size: 12px;">SGST</td>
                    <td class="auto-style1">
                        <input id="TxtSGST" class="textNumeric" value="0" disabled="disabled" type="text"/>
                    </td>
                </tr>
                
                <tr>
                     
                    <td style="font-weight: bold; font-size: 12px;">IGST</td>
                    <td class="auto-style1">
                        <input id="TxtIGST" class="textNumeric" value="0" disabled="disabled" type="text"/>
                    </td>

                </tr>
                <tr>
                    <td style="font-weight: bold; font-size: 12px; white-space: nowrap"   align="right">Other Taxable Amt.
            
                        <select id="DDLTaxablePer" style="width: 40px; height: 25px">
                            <option value="0">0</option>
                            <option value="5">5</option>
                            <option value="12">12</option>
                            <option value="18">18</option>
                            <option value="28">28</option>
                        </select>
                    </td>
                    <td class="auto-style1">
                        <input id="TxtOthtaxAmt" class="textNumeric" value="0" style="width: 50px" maxlength="10" type="text" onkeypress="return restrictInput(this, event, NumberWithMinus);"/>
                        <input id="TxttotalTaxableAmt" class="textNumeric" value="0" style="width: 50px;" disabled="disabled" type="text"/>
                    </td>
                     <td style="font-weight: bold; font-size: 12px; text-align: right">Other</td>
                    <td style="font-weight: bold; font-size: 12px;">Non Taxable Amt.</td>
                    <td class="auto-style1">
                        <input id="TxtOthNonTaxableAmt" class="textNumeric" value="0" maxlength="10" type="text" onkeypress="return restrictInput(this, event, integerOnly);"/>
                    </td>
                </tr>
            
                   <tr id="TRTCSDetail">
                   
                    <td style="font-weight: bold; font-size: 12px;">TCS % / Total TCS</td>
                    <td class="auto-style1">
                        <input id="TxtTCSPer" class="textNumeric" value="0" onkeypress="return restrictInput(this, event, integerOnly);" maxlength="10" type="text" style="width: 43px"/>

                        <input id="TxtTotalTCS" class="textNumeric" value="0" onkeypress="return restrictInput(this, event, integerOnly);" maxlength="10" type="text" style="width: 60px;"/>
                    </td>

                    <td class="auto-style1">&nbsp;</td>

                </tr>

                <tr> 
                    <td style="font-weight: bold; font-size: 12px;">Round Off</td>
                    <td class="auto-style1">
                        <input id="TxtRoundOff" class="textNumeric" value="0" onkeypress="return restrictInput(this, event, NumberWithMinus);" maxlength="10" type="text"/>
                    </td>

                </tr>

              

                <tr> 
                    <td style="font-weight: bold; font-size: 12px;">Inv. Amt. </td>
                    <td class="auto-style1">
                        <input id="TxtInvAmt" class="textNumeric" value="0" disabled="disabled" type="text"/>
                    </td>

                    <td class="auto-style1">&nbsp;</td>

                </tr>
                 <tr class="AssIGST">
                    <td colspan="5">
                        <hr style="background-color: #eee; border: 0 none; color: #eee; height: 1px;" />
                    </td>
                </tr>

                
                  <tr class="AssIGST">
                    <td style="font-weight: bold; font-size: 12px;">Assessable Taxable </td>
                    <td class="auto-style1">
                        <input id="txtAssTaxableValue" class="textNumeric" value="0" onblur="calAssGSTValue();" onkeypress="return restrictInput(this, event, integerOnly);" maxlength="15" type="text"   />
                    </td>
                    <td class="auto-style1">&nbsp;</td>
                    <td style="font-weight: bold; font-size: 12px;">Assessable IGST </td>
                    <td class="auto-style1">
                        <select id="DDLAssIGSTPer" style="width: 40px; height: 25px" onchange="calAssGSTValue();">
                            <option value="0">0</option>
                            <option value="5">5</option>
                            <option value="12">12</option>
                            <option value="18">18</option>
                            <option value="28">28</option>
                        </select>
                        <input id="TxtAssIGSTValue" class="textNumeric" value="0" disabled="disabled" onkeypress="return restrictInput(this, event, integerOnly);" maxlength="15" type="text" style="width: 60px;" />
                    </td>
                </tr>

            </tbody>
        </table>
    </div>
    <%-- Import GST and Normal GST Open in two place by pawan sir mere pass jagah nahi tha --%>
    <div id="DlgImportGSTDetail" style="width: auto; min-height: 0px; height: 548px; display: none" scrolltop="0" scrollleft="0">
        <table style="width: auto;">
            <tbody>
                <tr>
                    <td rowspan="17">
                        <table>
                            <tr>
                                <td colspan="2" style="font-weight: bold; font-size: 12px;">Value (In US$)</td>
                                <td align="right">
                                    <input id="TxtValueINUSB" class="textNumeric" value="0" style="width: 50px; height: 20px; vertical-align: top;" maxlength="10" type="text" onkeypress="return restrictInput(this, event, integerOnly);">
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2" style="font-weight: bold; font-size: 12px;">Exchange Rate</td>
                                <td align="right">
                                    <input id="TxtExchRateB" class="textNumeric" value="1" style="width: 50px; height: 20px; vertical-align: top;" maxlength="10" type="text" onkeypress="return restrictInput(this, event, integerOnly);">
                                </td>
                            </tr>

                            <tr>
                                <td colspan="2" style="font-weight: bold; font-size: 12px;">Value (In INR)</td>
                                <td align="right">
                                    <input id="TxtValueININRB" class="textNumeric" value="0" style="width: 50px; height: 20px; vertical-align: top;" maxlength="10" type="text" onkeypress="return restrictInput(this, event, integerOnly);" disabled="disabled">
                                </td>
                            </tr>

                            <tr>
                                <td colspan="3">
                                    <table id="GrdIGSTBreakup"></table>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="3">
                                    <hr style="background-color: #eee; border: 0 none; color: #eee; height: 1px;" />
                                </td>
                            </tr>

                            <tr>
                                <td colspan="2" style="font-weight: bold; font-size: 12px;">Port</td>
                                <td align="right">
                                    <select id="DDLPort" class="DropDown" style="width: 116px;"></select>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2" style="font-weight: bold; font-size: 12px;">Bill of Entry</td>
                                <td align="right">
                                    <input id="txtBillOfEntry" class="textNormal" type="text">
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2" style="font-weight: bold; font-size: 12px;">Bill of Entry Date</td>

                                <td align="right">
                                    <input id="txtBillOfEntryDate" class="textNormal" type="text">
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </tbody>
        </table>
    </div>
    <div id="DlgExtrareceivingDetail" style="width: auto; min-height: 0px; height: 548px; display: none" class="ui-dialog-content ui-widget-content">
        <table>
            <tr>

                <td style="font-weight: bold; font-size: 12px;">Grn No</td>
                <td>
                    <input id="TxtPGrnNo" class="textNormal" disabled="disabled" type="text" style="width: 137px; text-align: center">
                </td>
                <td></td>
                <td></td>
                <td></td>
                <td></td>
                <td></td>
            </tr>
            <tr>

                <td style="font-weight: bold; font-size: 12px;">Grn Date</td>
                <td>
                    <input id="TxtPGrnDate" class="textNormal" type="text" disabled="disabled" style="width: 137px; text-align: center">
                </td>
                <td></td>
                <td></td>
                <td></td>
                <td></td>
                <td></td>
            </tr>
            <tr>

                <td style="font-weight: bold; font-size: 12px;">PO Qty</td>
                <td>
                    <input id="TxtPOQty" class="TxtNumeric" type="text" value="0" onkeypress="return restrictInput(this, event, integerOnly);" disabled="disabled">
                </td>
                <td></td>
                <td></td>
                <td></td>
                <td></td>
                <td></td>
            </tr>
            <tr>

                <td style="font-weight: bold; font-size: 12px;">GRN Qty</td>
                <td>
                    <input id="TxtGRNQty" class="TxtNumeric" type="text" value="0" onkeypress="return restrictInput(this, event, integerOnly);" disabled="disabled">
                </td>
                <td></td>
                <td></td>
                <td></td>
                <td></td>
                <td></td>
            </tr>
            <tr>
                <td colspan="2">
                    <hr style="background-color: #eee; border: 0 none; color: #eee; height: 1px;" />
                </td>

            </tr>
            <tr>

                <td style="font-weight: bold; font-size: 12px; color: red">Extra Qty</td>
                <td>
                    <input id="TxtExtraQty" class="TxtNumeric" type="text" style="font-weight: bold; font-size: 12px; color: red" onkeypress="return restrictInput(this, event, integerOnly);" disabled="disabled">
                </td>
                <td></td>
                <td></td>
                <td></td>
                <td></td>
                <td></td>
            </tr>
            <tr>
                <td colspan="2">
                    <hr style="background-color: #eee; border: 0 none; color: #eee; height: 1px;" />
                </td>

            </tr>
            <tr>

                <td style="font-weight: bold; font-size: 12px;">Reason</td>
                <td>
                    <select id="DDLReason" class="DropDown" style="width: 141px; height: 25px;">
                        <option value="0">-Select-</option>
                    </select>

                </td>
                <td></td>
                <td></td>
                <td></td>
                <td></td>
                <td></td>
            </tr>
            <tr>

                <td style="font-weight: bold; font-size: 12px;">Fresh Qty</td>
                <td>
                    <input id="TxtFreshQty" class="TxtNumeric" type="text" value="0" onkeypress="return restrictInput(this, event, integerOnly);" disabled="disabled">
                </td>
                <td style="font-weight: bold; font-size: 12px; text-align: center">Qty Return </td>
                <td style="font-weight: bold; font-size: 12px; text-align: center">Debit Challan#</td>
                <td style="font-weight: bold; font-size: 12px; text-align: center">Debit Challan Dt.</td>
                <td style="font-weight: bold; font-size: 12px; text-align: center">Debit Note #</td>
                <td style="font-weight: bold; font-size: 12px; text-align: center">Debit Note Dt.</td>
            </tr>
            <tr>

                <td style="font-weight: bold; font-size: 12px;">Free Of Cost</td>
                <td>
                    <input id="TxtFreeOfCost" class="TxtNumeric" type="text" value="0" onkeypress="return restrictInput(this, event, integerOnly);" onkeyup="CalculateFreshQty(this,0);">
                </td>
                <td></td>
                <td></td>
                <td></td>
                <td>
                    <input id="TxtFreeOfCostDebitNoteno" class="textNormal" type="text" disabled="disabled"></td>
                <td>
                    <input id="TxtFreeOfCostDebitNoteDate" class="textDate" type="text" style="width: 80px" disabled="disabled"></td>
            </tr>
            <tr>

                <td style="font-weight: bold; font-size: 12px;">Debit Qty</td>
                <td>
                    <input id="TxtDebitQty" class="TxtNumeric" type="text" value="0" onkeypress="return restrictInput(this, event, integerOnly);" onkeyup="CalculateFreshQty(this,1);">
                </td>
                <td>
                    <select id="DDLDebitQtyReturn" class="DropDown" style="width: 50px;" disabled="disabled">
                        <option value="No">No</option>
                        <option value="Yes">Yes</option>
                    </select></td>
                <td>
                    <select id="DDLDebitQtyDebitChallanNo" class="DropDown" style="width: 110px;" disabled="disabled">
                        <option value="0">-Select-</option>
                    </select>

                </td>
                <td>
                    <input id="TxtDebitDebitchallanDate" class="textDate" type="text" style="width: 80px" disabled="disabled"></td>
                <td>
                    <input id="TxtDebitDebitDebitNoteno" class="textNormal" type="text" disabled="disabled"></td>
                <td>
                    <input id="TxtDebitDebitDebitNoteDate" class="textDate" type="text" style="width: 80px" disabled="disabled"></td>
            </tr>
            <tr>

                <td style="font-weight: bold; font-size: 12px;">Cut & Waste</td>
                <td>
                    <input id="TxtCutWaste" class="TxtNumeric" type="text" value="0" onkeypress="return restrictInput(this, event, integerOnly);" onkeyup="CalculateFreshQty(this,2);">
                </td>
                <td>
                    <select id="DDLCutWasteReturn" class="DropDown" style="width: 50px;" disabled="disabled">
                        <option value="No">No</option>
                        <option value="Yes">Yes</option>
                    </select></td>
                <td>
                    <select id="DDLCutWasteChallanNo" class="DropDown" style="width: 110px;" disabled="disabled">
                        <option value="0">-Select-</option>
                    </select>
                </td>
                <td>
                    <input id="TxtCutWasteDebitchallanDate" class="textDate" type="text" style="width: 80px" disabled="disabled"></td>
                <td>
                    <input id="TxtCutwasteDebitNoteno" class="textNormal" type="text" disabled="disabled"></td>
                <td>
                    <input id="TxtCutwasteDebitNoteDate" class="textDate" type="text" style="width: 80px" disabled="disabled"></td>
            </tr>
            <tr>

                <td style="font-weight: bold; font-size: 12px;">Total Qty</td>
                <td>
                    <input id="TxtTotalQty" class="TxtNumeric" type="text" value="0" onkeypress="return restrictInput(this, event, integerOnly);" disabled="disabled">
                </td>
                <td></td>
                <td></td>
                <td></td>
                <td></td>
                <td></td>
            </tr>
        </table>
    </div>
    <div id="wait" class="modal">
        <div>
            <br />
            <br />

            <img src='/images/updateProgress.gif' alt="Wait" />
            <br />
            Please wait a moment..          
        </div>
    </div>
    <div id="DvItemWiseRemarks" style="display: none">
        <table>
            <tr>
                <td>
                    <textarea id="TxtItemWiseRemarks" rows="7" cols="68" style="resize: none; border: 1px solid gray; font-family: cursive; height: 160px; width: 100%;"></textarea>
                </td>
            </tr>
        </table>
    </div>
    <div id="DVGeneralAddNewRecord" style="display: none">
        <table style="width: 100%">
            <tr>
                <td class="HeadTD">&nbsp;</td>
                <td class="HeadCol">&nbsp;</td>
                <td class="HeadTD">&nbsp;</td>
                <td class="HeadTD">&nbsp;</td>
                <td class="HeadCol">&nbsp;</td>
                <td class="HeadTD">&nbsp;</td>
                <td colspan="3" align="right">
                    <input type="button" id="BtnDeleterow" value="Delete" class="Button" style="display: none" />
                    <input type="button" id="BtnAdd" value="Add" class="Button" />
                </td>
            </tr>
            <tr>
                <td class="HeadTD">Fabric</td>
                <td class="HeadCol">:</td>
                <td class="HeadTD" style="width: 250px;">
                    <select id="DDLFabric" class="MDropDown" style="width: 235px;">
                        <option value="0">-Select-</option>
                    </select>
                </td>

                <td class="HeadTD">Quality</td>
                <td class="HeadCol">:</td>
                <td class="HeadTD">
                    <select id="DDLQuality" class="MDropDown" style="width: 235px;">
                        <option value="0">-Select-</option>
                    </select>
                </td>

                <td class="HeadTD">Process</td>
                <td class="HeadCol">:</td>
                <td class="HeadTD">
                    <select id="DDLProcess" class="MDropDown">
                        <option value="0">-Select-</option>
                    </select>
                </td>
            </tr>
            <tr id="TrProcessWise">
                <td class="HeadTD">Print</td>
                <td class="HeadCol">:</td>
                <td class="HeadTD">
                    <div id="DDLPrint"></div>



                </td>
                <td class="HeadTD">Colour</td>
                <td class="HeadCol">:</td>
                <td class="HeadTD">
                    <div id="DDLColour"></div>

                </td>

                <td class="HeadTD">With Fab</td>
                <td class="HeadCol">:</td>
                <td class="HeadTD">
                    <select id="DDLWithFab" class="MDropDown">
                        <%--    <option value="0">-Select-</option>--%>
                        <option value="1" selected="selected">N</option>
                        <option value="2">Y</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="HeadTD">Width</td>
                <td class="HeadCol">:</td>
                <td class="HeadTD">
                    <select id="DDLWidth" class="MDropDown">
                        <option value="0">-Select-</option>
                    </select>
                </td>
                <td class="HeadTD">L_Size</td>
                <td class="HeadCol">:</td>
                <td class="HeadTD">
                    <input type="text" id="TxtL_size" maxlength="3" class="TxtNumeric" onkeypress="return restrictInput(this, event, integerOnly);" onclick="this.select();" onblur="CheckL_Size(this)" value="100" />
                </td>

                <td class="HeadTD">Purchase Type</td>
                <td class="HeadCol">:</td>
                <td class="HeadTD">
                    <select id="DDLPurchaseTypeRowWise" class="MDropDown" name="D5">
                        <option value="2" selected="selected">Local</option>
                        <option value="1">Import</option>

                    </select>
                </td>


                <%-- <td class="HeadCol"></td>
                <td class="HeadTD"></td>--%>
            </tr>

            <tr>
                <td class="HeadTD">Buyer</td>
                <td class="HeadCol">:</td>
                <td class="HeadTD">
                    <select id="DDLBuyer" class="MDropDown" style="width: 235px;">
                        <option value="0">-Select-</option>
                    </select>
                </td>
                <td class="HeadTD">Style</td>
                <td class="HeadCol">:</td>
                <td class="HeadTD">
                    <select id="DDLStyle" class="MDropDown" style="width: 235px;">
                        <option value="0">-Select-</option>
                    </select>
                </td>

                <td class="HeadTD">Key Number</td>
                <td class="HeadCol">:</td>
                <td class="HeadTD">
                    <select id="DDLKeyNumber" class="MDropDown">
                        <option value="0">-Select-</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="HeadTD">Rate</td>
                <td class="HeadCol">:</td>
                <td class="HeadTD">
                    <input type="text" id="txtRate" class="TxtNumeric" onkeypress="return restrictInput(this, event, integerOnly);" value="0" maxlength="10" />
                    <label style="display: none">
                        <input type="checkbox" id="ChkApproxRate" />
                        Approx</label>
                </td>
                <td class="HeadTD">Order Qty</td>
                <td class="HeadCol">:</td>
                <td class="HeadTD">
                    <input type="text" id="txtOrderQty" class="TxtNumeric" onkeypress="return restrictInput(this, event, integerOnly);"
                        maxlength="10" value="0" />
                </td>

                <td class="HeadTD">UOM</td>
                <td class="HeadCol">:</td>
                <td class="HeadTD">
                    <select id="DDLUOM" class="MDropDown">
                        <option value="0">-Select-</option>
                    </select>
                </td>
            </tr>
            <tr id="TrImportCurrency" style="display: none">
                <td class="HeadTD">Currency</td>
                <td class="HeadCol">:</td>
                <td class="HeadTD">
                    <select id="DDLCurrency" class="MDropDown">
                        <option value="0">-Select-</option>
                    </select>
                </td>
                <td class="HeadTD">Currency Type</td>
                <td class="HeadCol">:
                </td>
                <td class="HeadTD">
                    <select id="DDLCurrencyType" class="MDropDown">
                        <option value="0">-Select-</option>
                        <option value="1">FOB</option>
                        <option value="2">CIF</option>
                        <option value="3">EXMILL</option>
                        <option value="4">CYF</option>
                        <option value="5">FCA</option>
                    </select></td>

                <td class="HeadTD">&nbsp;</td>
                <td class="HeadCol">&nbsp;</td>
                <td class="HeadTD">
                    <label>
                        <input type="checkbox" id="chkFOC" />&nbsp;&nbsp;FOC</label>

                </td>
            </tr>
            <tr>
                <td class="HeadTD">Remarks</td>
                <td class="HeadCol">:</td>
                <td class="HeadTD" colspan="7">
                    <textarea id="TxtRemraks" cols="80" rows="2" class="textRemarks" placeholder="Remarks" onclick="this.select();" style="width: 100%; height: 100px;"></textarea>
                </td>
            </tr>
        </table>
    </div>
    <div id="DvAuditRemarks" style="display: none">
        <table>
            <tr>
                <td>
                    <textarea id="TxtAuditRemarks" rows="8" cols="70" style="resize: none; border: 1px solid gray; font-family: cursive; width: 566px; height: 237px; border-radius: 5px;"></textarea>
                </td>
            </tr>
        </table>
    </div>
    <div id="DVBaleDetail" style="display: none">
        <table>
            <tr>
                <td align="right">
                    <input type="button" id="BtnSaveBaleEntry" class="btnNew" value="Save" /></td>
            </tr>
            <tr>
                <td>
                    <table id="GrdBaleEntry"></table>
                </td>
            </tr>
        </table>
    </div>
    <div id="DvPOHelp" style="display: none">
        <table id="GrdPOHelp"></table>
    </div>

    <div id="DlgGRNBreakup" style="display: none">
        <table style="width: 970px;">
            <tr>
                <td style="font-family: Calibri; font-weight: bold; font-size: 14px;" colspan="5">
                    <label id="LblMaterial"></label>
                </td>
                <td align="right">
                    <span style="font-family: Calibri; font-weight: bold; font-size: 16px;">To be Break Qty: </span>
                    <input type="text" id="TxtToBeBreakQty" value="0" style="text-align: right; width: 80px; border: 1px solid gray; height: 25px; border-radius: 5px;" onkeypress="return restrictInput(this, event, integerOnly);" onclick="select();" />
                </td>
            </tr>
            <tr>
                <td colspan="6">
                    <hr style="border: none; height: 1px; background-color: gray" />
                </td>
            </tr>

            <tr>
                <td style="font-family: Calibri; font-weight: bold; font-size: 16px;" colspan="2">
                    <label>
                        <input type="radio" id="RdStyle" name="TransferGRN" checked="checked" value="0" />
                        Transfer in  Style
                    </label>
                </td>
                <td style="font-family: Calibri; font-weight: bold; font-size: 16px;" colspan="2">
                    <label>
                        <input type="radio" id="RdNOStyle" name="TransferGRN" value="1" />
                        Transfer in  NO-Style
                    </label>
                </td>
                <td style="font-family: Calibri; font-weight: bold; font-size: 16px;" colspan="2">
                    <label>
                        <input type="radio" id="RdLiability" name="TransferGRN" value="2" />
                        Transfer in Liability
                    </label>
                </td>
            </tr>

            <tr id="RowBuyerStyle">
                <td><span style="font-family: Calibri; font-weight: bold; font-size: 12px;">Buyer</span>

                </td>
                <td>
                    <div id="Dv_Buyer"></div>
                </td>
                <td><span style="font-family: Calibri; font-weight: bold; font-size: 12px;">Style</span>

                </td>
                <td>
                    <div id="Dv_Style"></div>
                </td>
                <td><span style="font-family: Calibri; font-weight: bold; font-size: 12px;">Key# </span>

                </td>
                <td>
                    <div id="Dv_KeyNumber"></div>
                </td>
            </tr>
            <tr>
                <td colspan="6">
                    <br />
                </td>
            </tr>
            <tr>
                <td></td>
                <td></td>
                <td></td>
                <td></td>
                <td colspan="2" align="right">
                    <input type="button" id="BtnBreakGRN" value="Break" class="btnNew" />
                    <input type="button" id="BtnClose" value="Close" class="btnNew" />
                </td>
            </tr>

        </table>
    </div>

     <div id="DvBaleEntry" style="display: none">
         <input id="btnAddNewBale" type="button" value="Add" />
           <table id="jqGrid"></table>
            <div id="jqGridPager"></div>
     </div>

        <div id="dialog-ToBeReceiveModal1" style="display: none">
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
</asp:Content>

