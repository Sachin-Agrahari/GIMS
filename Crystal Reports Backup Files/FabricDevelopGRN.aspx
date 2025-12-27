<%@ Page Language="C#" AutoEventWireup="true" Inherits="SampleOrder_FabricDevelopment_FabricDevelopGRN" Codebehind="FabricDevelopGRN.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script src="/JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>

    <link href="/JS/jqwidgets/styles/jqx.base.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="/JS/jqwidgets/jqxcore.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxdata.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxbuttons.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxscrollbar.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxlistbox.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxcombobox.js"></script>
    <script src="/JS/SampleOrder_Js/FabricDevelopment/FabricDeve-1.3.js"></script>

    <link href="/css/PurchaseOrder/Purchaseorder.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.src.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/igCombo/modernizr-2.8.3.js"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.core.js"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.lob.js"></script>

    <script src="/JS/API/Print_Js.js" type="text/javascript"></script>
    <script src="/JS/API/Colour_Js.js" type="text/javascript"></script>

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

        .fileUpload {
            position: relative;
            overflow: hidden;
            margin: 10px;
        }

            .fileUpload input.upload {
                position: absolute;
                top: 0;
                right: 0;
                margin: 0;
                padding: 0;
                font-size: 20px;
                cursor: pointer;
                opacity: 0;
                filter: alpha(opacity=0);
            }

        .btn-info {
            color: #FFF;
            background-color: #5BC0DE;
            border-color: #46B8DA;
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

        /*li.active a, li.active a:hover {
            padding: 9px 15px;
            display: inline-block;
            border-radius: 10px 10px 0px 0px;
            background: #7FB5DA;
            font-size: 16px;
            font-weight: 600;
            color: #4c4c4c;
            transition: all linear 0.15s;
            text-decoration: none;
        }*/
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
                /*font: 12px/26px Arial, sans-serif;*/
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

</head>
<body>
    <form id="form1" runat="server">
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

            <table style="width: 100%">
                <tr>
                    <td colspan="4" class="MainHeading">
                        <label id="LblmainHeading"></label>
                    </td>

                    <td style="width: 175px"><span style="font-family: Calibri; font-size: 13px; font-weight: bold">Grn_No:</span>
                        <input type="text" id="TxtGRNNO" class="textNormal" style="width: 115px" disabled="disabled" /></td>
                    <td style="width: 175px"><span style="font-family: Calibri; font-size: 13px; font-weight: bold">Grn Date : </span>
                        <input type="text" id="TxtGrnDate" class="textDate"   readonly="readonly" style="width: 80px; text-align: center" />

                    </td>
                    <td colspan="4" align="right" style="width: 350px;">
                        <input type="button" id="BtnPrint" value="Print" class="Button" style="display: none" />
                        <%-- <input type="button" id="BtnNew" value="New" class="Button" style="display: none" />--%>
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

                                    <td class="HeadTD">Vendor</td>
                                    <td class="HeadCol">:</td>
                                    <td>
                                        <input type="text" id="DDLParty" style="width: 135px;" />
                                        <div id="container" style="display: none">
                                            <div id="DvVendorAddress">
                                            </div>
                                        </div>
                                    </td>
                                    <td class="HeadCol">
                                        <span class='ui-icon ui-icon-help' title='Please click to show Party Detail...' id="PartyAddress"></span></td>
                                    <td class="HeadTDSmall" style="width: 50px;">Inv#</td>
                                    <td class="HeadCol">:</td>
                                    <td class="TdContant">
                                        <input id="TxtInvNO" class="textNormal" type="text" style="width: 135px" />
                                    </td>
                                    <td class="HeadTDSmall">Inv Date</td>
                                    <td class="HeadCol">:</td>
                                    <td class="TdContant">
                                        <input id="TxtInvDate" class="textDate" readonly type="text" style="width: 135px" />
                                    </td>
                                    <td class="HeadTDSmall">
                                        <input id="CHkBillable" type="checkbox" />Billable
                                    </td>
                                    <td class="HeadCol"></td>
                                    <td class="TdContant">
                                        <input type="button" id="BtnAuditRemarks" class="Button" value="Remarks" title="Remarks For Audit" style="width: 70px;" />
                                        <input type="button" id="BtnAddrow" class="Button" value="Add" style="display: none" />
                                    </td>
                                </tr>
                                <%--    <tr>
                                    <td class="HeadTDSmall"></td>
                                    <td class="HeadCol"></td>
                                    <td class="TdContant"></td>
                                    <td class="HeadTD"></td>
                                    <td class="HeadCol"></td>
                                    <td class="HeadCol" colspan="2">
                                    <td class="HeadTDSmall" style="width: 50px;"></td>

                                    <td class="HeadCol" id="POHeadCol"><span class='ui-icon ui-icon-help' title='Please click to show PO Help...' id="SpnPoNoHelp"></span></td>
                                    <td class="TdContant"></td>
                                    <td class="TdContant" align="right" colspan="4" style="width: 350px;">
                                       
                                    </td>
                                </tr>--%>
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
                                <%--      <tr>
                                    <td style="width: 690px">
                                    <td></td>
                                    <td></td>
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
                                </tr>--%>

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

        <div id="DVConfirm" style="display: none">
            <label id="Lblmsg">Are you sure to Save  Current GRN ? </label>

        </div>

        <div id="DVConfirmSave" style="display: none">
            <label id="LblmsgSave">Are you sure to Save  Current GRN ? </label>

        </div>

        <div id="DVMainConfirmSave" style="display: none">
            <label id="LblmsgSaveMain">Are you sure to Save  Current GRN ? </label>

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
            <%--style="display: none"--%>
            <table style="width: 100%">
                <tr>
                    <td class="HeadTD">&nbsp;</td>
                    <td class="HeadCol">&nbsp;</td>
                    <td class="HeadTD">&nbsp;</td>
                    <td class="HeadTD">&nbsp;</td>
                    <td class="HeadCol">&nbsp;</td>
                    <td class="HeadTD">&nbsp;</td>
                    <td colspan="6" align="right">
                        <input type="button" id="BtnDeleterow" value="Delete" class="Button" style="display: none" />
                        <input type="button" id="BtnAdd" value="Add" class="Button" />
                    </td>
                    <td align="right">&nbsp;</td>
                </tr>
                <tr>
                    <td class="HeadTD">Fabric*</td>
                    <td class="HeadCol">:</td>
                    <td class="HeadTD">
                        <select id="DDLFabric" class="MDropDown">
                            <option value="0">-Select-</option>
                        </select>
                    </td>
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


                    <td class="HeadTD">Quality</td>
                    <td class="HeadCol">:</td>
                    <td class="HeadTD">
                        <select id="DDLQuality" class="MDropDown">
                            <option value="0">-Select-</option>
                        </select>
                    </td>
                    <td class="HeadTD">&nbsp;</td>

                </tr>
                <tr id="TrProcessWise">

                    <td class="HeadTD">Process</td>
                    <td class="HeadCol">:</td>
                    <td class="HeadTD">
                        <select id="DDLProcess" class="MDropDown">
                            <option value="0">-Select-</option>
                        </select>
                    </td>

                    <td class="HeadTD">Buyer</td>
                    <td class="HeadCol">:</td>
                    <td class="HeadTD">
                        <select id="DDLBuyer" class="MDropDown">
                            <option value="0">-Select-</option>
                        </select>
                    </td>
                    <td class="HeadTD">Style*</td>
                    <td class="HeadCol">:</td>
                    <td class="HeadTD">
                        <select id="DDLStyle" class="MDropDown">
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

                    <td class="HeadTD">&nbsp;</td>
                </tr>
                <tr>
                    <td class="HeadTD">UOM*</td>
                    <td class="HeadCol">:</td>
                    <td class="HeadTD">
                        <select id="DDLUOM" class="MDropDown">
                            <option value="0">-Select-</option>
                        </select>
                    </td>

                    <td class="HeadTD">Order Qty*</td>
                    <td class="HeadCol">:</td>
                    <td class="HeadTD">
                        <input type="text" id="txtOrderQty" class="TxtNumeric" onkeypress="return restrictInput(this, event, integerOnly);"
                            maxlength="10" value="0" />
                    </td>

                    <td class="HeadTD">Rate*</td>
                    <td class="HeadCol">:</td>
                    <td class="HeadTD">
                        <input type="text" id="txtRate" class="TxtNumeric" onkeypress="return restrictInput(this, event, integerOnly);" value="0" maxlength="10" />
                        <label style="display: none">
                            <input type="checkbox" id="ChkApproxRate" />
                            Approx</label>
                    </td>

                    <td class="HeadTD"></td>
                    <td class="HeadCol" colspan="3" rowspan="4">
                        <div class="fileUpload btn btn-info" id="MainDiv1">

                            <img id="imgFabric" src="../../images/No_Image_Available.png" style="width: 160px; height: 160px" onclick="return UploadImag();" />
                            <input type="file" id="txtfileupload1" class="upload" style="width: 189px" accept=".png, .jpg, .jpeg,.pdf" />
                        </div>




                    </td>
                    <%-- <td class="HeadTD">

                    <td class="HeadTD">&nbsp;</td>--%>
                </tr>

                <tr>
                    <td class="HeadTD">HSN Code*</td>
                    <td class="HeadCol">:</td>
                    <td class="HeadTD">
                        <input id="TxtHSNCode" class="TxtNumeric" type="text"
                            onkeypress="return restrictInput(this, event, digitsOnly);" />
                    </td>

                    <td class="HeadTD">SAC Code</td>
                    <td class="HeadCol">:</td>
                    <td class="HeadTD">
                        <input id="TxtSACCode" class="TxtNumeric" type="text"
                            onkeypress="return restrictInput(this, event, digitsOnly);" />
                    </td>

                    <td class="HeadTD">GST %</td>
                    <td class="HeadCol">:</td>
                    <td class="HeadTD">
                        <select id="DDLGSTPer" style="width: 140px; height: 25px;" name="D3">
                            <option value="0">0</option>
                            <option value="5">5</option>
                            <option value="12">12</option>
                            <option value="18">18</option>
                            <option value="28">28</option>
                        </select>
                    </td>

                    <td class="HeadTD"></td>
                    <%--    <td class="HeadCol"></td>
                    <td class="HeadTD">

                    <td class="HeadTD">&nbsp;</td>--%>
                </tr>

                <tr>
                    <td class="HeadTD">CGST</td>
                    <td class="HeadCol">:</td>
                    <td class="HeadTD">
                        <input id="TxtCGST" class="TxtNumeric" value="0" disabled="disabled" type="text" />
                    </td>

                    <td class="HeadTD">SGST</td>
                    <td class="HeadCol">:</td>
                    <td class="HeadTD">
                        <input id="TxtSGST" class="TxtNumeric" value="0" disabled="disabled" type="text" />
                    </td>

                    <td class="HeadTD">IGST</td>
                    <td class="HeadCol">:</td>
                    <td class="HeadTD">
                        <input id="TxtIGST" class="TxtNumeric" value="0" disabled="disabled" type="text" />
                    </td>

                    <td class="HeadTD"></td>
                    <%-- <td class="HeadCol"></td>
                    <td class="HeadTD"></td>

                    <td class="HeadTD">&nbsp;</td>--%>
                </tr>

                <tr>
                    <td class="HeadTD">Remarks</td>
                    <td class="HeadCol">:</td>
                    <td class="HeadTD" colspan="7">
                        <textarea id="TxtRemraks" cols="80" rows="2" class="textRemarks" placeholder="Remarks" onclick="this.select();" style="width: 96%; height: 100px;"></textarea>
                    </td>
                    <td class="HeadTD"></td>
                    <%--        <td class="HeadCol"></td>
                    <td class="HeadTD"></td>
                    <td class="HeadTD">&nbsp;</td>--%>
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

        <div id="DlgGSTDetail" style="width: auto; min-height: 0px; height: 548px; display: none" scrolltop="0" scrollleft="0">

            <table style="width: auto;">
                <tbody>
                    <tr>
                        <td></td>
                        <td></td>
                        <td style="font-weight: bold; font-size: 12px;">
                            <label id="LblGrossQty">Total Value</label></td>
                        <td class="auto-style1">
                            <input id="TxtTotalValue" class="textNumeric" type="text" disabled="disabled" onkeypress="return restrictInput(this, event, integerOnly);">
                        </td>

                    </tr>
               
                    <tr>
                        <td colspan="4">
                            <hr style="background-color: #eee; border: 0 none; color: #eee; height: 1px;" />
                        </td>

                    </tr>
                   
             <%--       <tr>
                        <td></td>
                        <td></td>
                        <td style="font-weight: bold; font-size: 12px;">Discount</td>
                        <td class="auto-style1">
                            <input id="TxtDiscount" class="textNumeric" value="0" onkeypress="return restrictInput(this, event, integerOnly);" maxlength="10" type="text">
                        </td>
                        <td class="auto-style1">&nbsp;</td>

                    </tr>--%>
                   
                    <tr>
                        <td style="font-weight: bold; font-size: 12px; white-space: nowrap" colspan="3" align="right">Other Taxable Amt.
            
                    <select id="DDLTaxablePer" style="width: 40px; height: 25px" onchange="InvoiceAmt()">
                        <option value="0">0</option>
                        <option value="5">5</option>
                        <option value="12">12</option>
                        <option value="18">18</option>
                        <option value="28">28</option>
                    </select>
                        </td>
                        <td class="auto-style1">
                            <input id="TxtOthtaxAmt" class="textNumeric" value="0" style="width: 50px" maxlength="10" type="text"  onblur="InvoiceAmt()" onkeypress="return restrictInput(this, event, NumberWithMinus);">                            
                        </td>

                    </tr>
                    <tr>
                        <td></td>
                        <td style="font-weight: bold; font-size: 12px; text-align: right">Other</td>
                        <td style="font-weight: bold; font-size: 12px;">Non Taxable Amt.</td>
                        <td class="auto-style1">
                            <input id="TxtOthNonTaxableAmt" class="textNumeric" value="0" maxlength="10" type="text" onblur="InvoiceAmt()" onkeypress="return restrictInput(this, event, integerOnly);">
                        </td>

                    </tr>
                    <tr>
                        <td></td>
                        <td></td>
                        <td style="font-weight: bold; font-size: 12px;">Round Off</td>
                        <td class="auto-style1">
                            <input id="TxtRoundOff" class="textNumeric" value="0" onblur="InvoiceAmt()" onkeypress="return restrictInput(this, event, NumberWithMinus);" maxlength="10" type="text">
                        </td>

                    </tr>

                    <tr>
                        <td></td>
                        <td></td>
                        <td style="font-weight: bold; font-size: 12px;">Inv. Amt. </td>
                        <td class="auto-style1">
                            <input id="TxtInvAmt" class="textNumeric" value="0" disabled="disabled" type="text">
                        </td>

                        <td class="auto-style1">&nbsp;</td>

                    </tr>

                     <tr>
                        <td></td>
                        <td></td>
                        <td style="font-weight: bold; font-size: 12px;"></td>
                        <td style="font-weight: bold; font-size: 12px;">
                             <input type="button" id="BtnFinalSave" value="Save" class="Button" onclick="SaveGRN()" />
                        </td>
                        <td class="auto-style1">                          
                        </td>
                    </tr>


                </tbody>
            </table>
        </div>


        <div id="DvPOHelp" style="display: none">
            <table id="GrdPOHelp"></table>
        </div>
    </form>
</body>
</html>
