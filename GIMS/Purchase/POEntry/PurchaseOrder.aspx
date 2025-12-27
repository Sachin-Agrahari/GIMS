<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.Master" AutoEventWireup="true" Inherits="Purchase_POEntry_PurchaseOrder" CodeFile="PurchaseOrder.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <script type="text/javascript" src="/JS/scripts/jquery-1.11.1.min.js"></script>
    <link rel="stylesheet" href="/JS/jqwidgets/styles/jqx.base.css" type="text/css" />
    <script type="text/javascript" src="/JS/jqwidgets/jqxcore.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxdata.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxbuttons.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxscrollbar.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxlistbox.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxcombobox.js"></script>
    <script src="../../JS/PurchaseOrder_JS/PurchaseOrder-11.9.js" type="text/javascript"></script>
    <link href="../../css/PurchaseOrder/Purchaseorder.css" rel="stylesheet" />
    <link href="../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.src.js" type="text/javascript"></script>
    <script src="../../JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <script src="../../JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <link href="../../JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />
    <link href="../../JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="../../JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="../../JS/CommnUserControl/igCombo/modernizr-2.8.3.js" type="text/javascript"></script>
    <script src="../../JS/CommnUserControl/igCombo/infragistics.core.js" type="text/javascript"></script>
    <script src="../../JS/CommnUserControl/igCombo/infragistics.lob.js" type="text/javascript"></script>

    <style type="text/css">
        .Callocate {
            height: 21px;
            vertical-align: middle;
        }

        .ui-igcombo-list {
            max-height: 280px !important;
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

        .ui-th-ltr, .ui-jqgrid .ui-jqgrid-htable th.ui-th-ltr {
            border-left: 0px none;
            height: 37px;
        }

        .MOQGClass {
            text-align: right;
            width: 90%;
            max-width: 100px;
            min-width: 30px;
        }

        .CurrentPOQtyGClass {
            text-align: right;
            width: 90%;
            max-width: 100px;
            min-width: 48px;
        }

        .RateQtyGClass {
            text-align: right;
            width: 90%;
            max-width: 100px;
            min-width: 40px;
        }

        .textNormal {
            width: 113px;
            font-size: 14px;
            font-family: Calibri;
            text-align: left;
            height: 21px;
            border-radius: 4px;
            /*box-shadow: 1px 1px 5px #CCC;*/
            border: 1px solid #CCC;
        }
    </style>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div style="min-width: 1100px; max-width: 1300px;" id="DvMainPOFab">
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
        <input type="hidden" id="HPOType" />
        <input type="hidden" id="HUserId" />
        <input type="hidden" id="HPrintRights" />
        <input type="hidden" id="HSaveRights" />
        <input type="hidden" id="HIssueRights" />
        <input type="hidden" id="HActualPODate" />
        <input type="hidden" id="HWithFab" value="0" />
        <input type="hidden" id="HMOQBreakup" value="0" />

        <table>
            <tr>
                <td colspan="4" class="MainHeading">
                    <label id="LblmainHeading"></label>
                </td>
                <td class="MainHeading">
                    <label id="LblMode" style="color: red; font-size: 26px; font-weight: bold;">Add Mode</label></td>
                <td colspan="5" align="right">
                    <input type="button" id="BtnPrint" value="Print" class="Button" />
                    <input type="button" id="BtnNew" value="New" class="Button" />
                    <input type="button" id="BtnOpen" value="Open" class="Button" />
                    <input type="button" id="BtnSave" value="Save" class="Button" /></td>
            </tr>

            <tr>
                <td colspan="10" style="width: 1100px;">
                    <input type="checkbox" id="cb1" checked="checked" class="XpandCheck" /><label for="cb1" class="Classlabel" style="display: block; width: 97%;" id="CollapseExpad1"> Filter  </label>
                </td>
            </tr>
            <tr>
                <td colspan="10">
                    <div id="GridFilter">
                        <table>
                            <tr>
                                <td class="HeadTDSmall" style="width: 80px">Fabric Type</td>
                                <td class="HeadCol">:</td>
                                <td class="TdContant" style="width: 130px;">
                                    <select id="DDLFabricType" class="MDropDown">
                                        <option value="0">Grey</option>
                                        <option value="1" selected="selected">Process</option>
                                    </select>
                                </td>
                                <td class="HeadTD" style="width: 80px">Pur. Type</td>
                                <td class="HeadCol">:</td>
                                <td class="HeadCol">
                                    <select id="DDLPurchaseType" class="MDropDown" name="D1">
                                        <option value="2" selected="selected">Local</option>
                                        <option value="1">Imported</option>
                                    </select></td>
                                <td class="HeadTDSmall" style="padding-left: 30px; width: 100px">Purchase Status</td>
                                <td class="HeadCol">:</td>
                                <td >
                                    <select id="DDLPurchaseStatus" class="MDropDown" name="D2" style="width: 100px">
                                        <option value="0">Fresh</option>
                                        <option value="1" selected="selected">Process</option>
                                        <option value="2">Sample</option>
                                        <option value="3">South</option>
                                    </select></td>
                                <td class="HeadTD"><a href="javascript:void(0);" onclick="OpenAddress();" style="text-decoration: none; color: black">Vendor</a></td>

                                <td class="HeadCol">:</td>

                                <td class="TdContant">
                                    <div id="DDLParty"></div>
                                    <div id="DlgVendorAddress">
                                        <div id="DvVendorAddress">
                                        </div>
                                    </div>
                                </td>
                                <td>
                                    <span class='ui-icon ui-icon-help' style="float: left;" title='Please click to show Party Detail...' id="PartyAddress"></span>
                                       <label style="float: left;">MSME No:</label>
                                </td>
                                  <td  > 
                                     <label id="lblMSMENO"></label>
                                    
                                </td>
                            </tr>
                            <tr>
                                <td class="HeadTDSmall" style="width: 80px">PO No. </td>
                                <td class="HeadCol">:</td>
                                <td class="TdContant" style="width: 125px;"><%--XXXX-XXXXX--%>
                                    <input type="checkbox" id="ChkPONO" />
                                    <input type="text" id="TxtPONo" class="textNormal" style="width: 93px" disabled="disabled" />
                                    <label id="LblPONo" class="CPONo" style="display: none"></label>
                                </td>
                                <td class="HeadTD" style="width: 80px">PO Date </td>
                                <td class="HeadCol">:</td>
                                <td class="HeadCol"><%-- --%>
                                    <input type="text" id="DTPODate" class="textDate" disabled="disabled" readonly="readonly" style="text-align: center" /></td>
                                <td class="HeadTDSmall" style="padding-left: 30px;">
                                    <label id="LblReqNoHead">Req. No.</label></td>

                                <td class="HeadCol">
                                    <label id="LblReqNoColon">:</label></td>

                                <td>
                                    <div id="DVReqNO" style="width: 100px;"></div>
                                </td>
                                     <td class="HeadTD" >Category</td>
                                <td colspan="2">
                                       <label id="lblCategory"></label>
                             
                                </td>
                                <td class="TdContant" align="right" colspan="2">
                                    <input type="button" id="BtnExecute" class="Button" value="Execute" />

                                    <input type="button" id="BtnAddrow" value="Add Row" class="Button" style="display: none" />
                                </td>
                            </tr>

                        </table>
                    </div>
                </td>
            </tr>
            <tr>
                <td colspan="10" style="width: 1100px;">
                    <input type="checkbox" id="cb2" class="XpandCheck" /><label for="cb2" class="Classlabel" style="display: block; width: 97%;" id="CollapseExpad2">
                        Detail Information
                    </label>
                </td>
            </tr>
            <tr>
                <td colspan="10" style="width: 1100px;">
                    <div id="GridArea" style="display: none">
                        <table style="width: 1100px;">
                            <tr>
                                <td class="HeadTDSmall">Delivery Date</td>
                                <td class="HeadCol">:</td>
                                <td class="HeadTD">
                                    <input type="text" id="DTDelDate" class="textDate" readonly="readonly" />
                                </td>
                                <td class="HeadTD">Del. End Date </td>
                                <td class="HeadCol">:</td>
                                <td class="HeadTD">
                                    <input type="text" id="DTDelEndDate" class="textDate" readonly="readonly" />
                                </td>
                                <td class="HeadTD">PO Coordinator 
                                </td>
                                <td class="HeadTD">:</td>
                                <td class="HeadTD">
                                    <select id="DDLPOCordinator" class="MDropDown Person" style="border-radius: 3px;" name="D3">
                                    </select></td>

                                <td class="HeadTD">Concern Person</td>

                                <td class="HeadTD">&nbsp;<select id="DDLPOConcernPerson" class="MDropDown Person" style="border-radius: 3px;" name="D4"></select></td>
                            </tr>
                            <tr>
                                <td class="HeadTDSmall">Bulk IH Dt </td>
                                <td class="HeadCol">:</td>
                                <td class="HeadTD">
                                    <input type="text" id="DTBulkDate" class="textDate" readonly="readonly" /></td>

                                <td class="HeadTD">Delivery at</td>
                                <td class="HeadCol">:</td>
                                <td   class="HeadTD">
                                    <select id="DDLDelAt" class="MDropDown" style="border-radius: 3px;" name="D5"></select></td>

                                <td class="HeadTD">Payment Term</td>   
                                <td class="HeadCol">:</td>
                                <td class="HeadTD">
                                      <select id="dllPaymentTerms" class="MDropDown" style="border-radius: 3px;" >
                                        <option value=""></option>
                                        <option value="Delivery Against Payment" title="Delivery Against Payment">DAP</option>                                        
                                        <option value="15 Days">15 Days</option>
                                        <option value="30 Days">30 Days</option>
                                        <option value="45 Days">45 Days</option>
                                        <option value="60 Days">60 Days</option>
                                        <option value="90 Days">90 Days</option>
                                    </select>
                                </td>

                                <td class="HeadTD" colspan="2">
                                    <input type="button" id="BtnImportDetail" value="Import Details" class="Button" hidden="hidden" style="width: 90px;" />
                                    <input type="button" id="BtnaddTaxt" value="Add Tax" class="Button" />
                                    <input type="button" id="BtnShowInstruction" value="Instruction" class="Button" hidden="hidden" />
                                    <input type="button" id="BtnAddRemarks" value="Remarks" class="Button" />

                                    <%--              <input type="button" id="BtnDeleterow" value="Delete Row" class="Button" />--%>
                                    <input type="button" id="BtnCopyrow" value="Copy Row" class="Button" style="display: none" />

                                    <div id="DvRemarks" class="DvRemarks">
                                        <textarea id="TxtPORemarks" cols="46" rows="11" value="" style="border: 1px solid aliceblue; resize: none" onclick="this.select();"></textarea>
                                    </div>
                                    <img src="/images/Maximize.png" id="BTnFull" alt="Maximize minimize" style="width: 24px; height: 24px;" title="Full / Small Screen" />

                                    <span style="font-weight: bold; font-size: 13px; font-family: Calibri;">Total Curr.Qty :- </span>
                                    <label id="LblTotalCurrQty" style="font-weight: bold; font-size: 13px; font-family: Calibri;">0</label>
                                </td>
                            </tr>

                            <tr>
                                <td colspan="11">
                                    <div class="DvPOdetail" style="width: 1100px;" align="center">
                                        <%--overflow: auto--%>
                                        <div id="DvSecondgrid">
                                            <table id="GrdPODetailGrouped"></table>
                                            <div id="GrdPODetailGroupedpaging"></div>
                                        </div>

                                        <div id="Dvfirstgrid">
                                            <table id="GrdPODetail"></table>
                                            <div id="GrdPODetailpaging"></div>
                                        </div>

                                    </div>
                                </td>
                            </tr>

                        </table>
                    </div>
                </td>
            </tr>


        </table>

        <div id="DVAddNewRecord" style="display: none">
            <table>
                <tr>
                    <td class="HeadTD">&nbsp;</td>
                    <td class="HeadCol">&nbsp;</td>
                    <td class="HeadTD">&nbsp;</td>
                    <td class="HeadTD">&nbsp;</td>
                    <td class="HeadCol">&nbsp;</td>
                    <td class="HeadTD">&nbsp;</td>
                    <td align="right" style="padding-right: 10px;" colspan="3">
                        <input type="button" id="BtnDeleterow" value="Delete" class="Button" style="display: none" />
                        <input type="button" id="BtnAdd" value="Add" class="Button" />
                    </td>
                </tr>
                <tr>
                    <td class="HeadTD">Fabric</td>
                    <td class="HeadCol">:</td>
                    <td class="HeadTD">
                        <select id="DDLFabric" class="MDropDown" style="width: 252px;">
                            <option value="0">-Select-</option>
                        </select>
                    </td>

                    <td class="HeadTD">Quality</td>
                    <td class="HeadCol">:</td>
                    <td class="HeadTD">
                        <select id="DDLQuality" class="MDropDown" style="width: 252px;">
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
                    <td class="HeadTD">Width/Fin-Width</td>
                    <td class="HeadCol">:</td>
                    <td class="HeadTD">
                        <select id="DDLWidth" class="MDropDown">
                            <option value="0">-Select-</option>
                        </select>
                        <select id="DDLFinWidth" class="MDropDown">
                            <option value="0">-Select-</option>
                        </select>
                    </td>
                    <td class="HeadTD">L_Size</td>
                    <td class="HeadCol">:</td>
                    <td class="HeadTD">
                        <input type="text" id="TxtL_size" maxlength="3" class="TxtNumeric" onkeypress="return restrictInput(this, event, integerOnly);" onclick="this.select();" onblur="CheckL_Size(this)" value="100" />
                    </td>

                    <td class="HeadTD"></td>
                    <td class="HeadCol"></td>
                    <td class="HeadTD"></td>
                </tr>

                <tr>
                    <td class="HeadTD">Buyer</td>
                    <td class="HeadCol">:</td>
                    <td class="HeadTD">
                        <select id="DDLBuyer" class="MDropDown" style="width: 252px;">
                            <option value="0">-Select-</option>
                        </select>
                    </td>
                    <td class="HeadTD">Style</td>
                    <td class="HeadCol">:</td>
                    <td class="HeadTD">
                        <select id="DDLStyle" class="MDropDown" style="width: 252px;">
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

                    <td class="HeadTD">UOM</td>
                    <td class="HeadCol">:</td>
                    <td class="HeadTD">
                        <select id="DDLUOM" class="MDropDown">
                            <option value="0">-Select-</option>
                        </select>
                    </td>

                    <td class="HeadTD">Rate</td>
                    <td class="HeadCol">:</td>
                    <td class="HeadTD">
                        <input type="text" id="txtRate" class="TxtNumeric" onkeypress="return restrictInput(this, event, integerOnly);" onclick="this.select();" maxlength="7" style="width: 50px" />
                        <input type="checkbox" id="ChkApproxRate" checked="checked" />
                        Approx
                    </td>
                    <td class="HeadTD">Order Qty</td>
                    <td class="HeadCol">:</td>
                    <td class="HeadTD">
                        <input type="text" id="txtOrderQty" class="TxtNumeric" onkeypress="return restrictInput(this, event, integerOnly);" onclick="this.select();" maxlength="6" />
                    </td>

                </tr>

                <tr>
                    <td class="HeadTD">Remarks</td>
                    <td class="HeadCol">:</td>
                    <td class="HeadTD" colspan="7">
                        <textarea id="TxtRemraks" cols="80" rows="2" class="textRemarks" placeholder="Remarks" onclick="this.select();" style="width: 100%"></textarea>
                    </td>
                </tr>
            </table>
        </div>
        <div id="DVIssueRecord" style="display: none">

            <input type="hidden" id="HIssueSelRowId" />
            <input type="hidden" id="HIssueSelUniqueItem" />
            <input type="hidden" id="HIssueSelRowIdAcc" />
            <input type="hidden" id="HIssueAccSelUniqueItem" />

            <div class="tabs">
                <ul class="tab-links">
                    <li id="LIFabricIssue" class="active"><a href="javascript:void(0);">Fabric Issue</a></li>
                    <li id="LIAccessoryIssue"><a href="javascript:void(0);">Accessory Issue</a></li>
                </ul>

                <img src="../../images/Help.png" style="width: 36px; height: 36px; position: absolute; margin-left: 390px;" id="ImgHelp" title="Help Required Please click Here.." onclick="OpenHelpDialog();" />

            </div>

            <table id="TblFabric" style="width: 100%; display: none">
                <tr>
                    <td class="HeadTD" colspan="3">Order Qty:
                        <label id="LblOrderQty" style="font-weight: bold; color: #955a5a;"></label>
                    </td>
                    <td class="HeadTD" colspan="3">
                        <label>
                            <input type="checkbox" id="ChkCopyFromMainItems" />
                            Select From Main Items
                        </label>

                    </td>


                    <td class="HeadTD">&nbsp;</td>
                    <td class="HeadCol">&nbsp;</td>
                    <td colspan="4" align="right">

                        <input type="button" id="BtnIssueNew" value="New" class="Button" />
                        <input type="button" id="BtnIssueDeleterow" value="Delete" class="Button" style="display: none" />
                        <input type="button" id="BtnIssueAdd" value="Add" class="Button" style="display: none" />
                    </td>
                </tr>
                <tr>
                    <td class="HeadTD">Fabric</td>
                    <td class="HeadCol">:</td>
                    <td class="HeadTD">
                        <select id="DDLIssueFabric" class="MDropDown">
                            <option value="0">-Select-</option>
                        </select>
                    </td>

                    <td class="HeadTD">Print</td>
                    <td class="HeadCol">:</td>
                    <td class="HeadTD">
                        <div id="DDLIssuePrint"></div>
                    </td>
                    <td class="HeadTD">Colour</td>
                    <td class="HeadCol">:</td>
                    <td class="HeadTD">
                        <div id="DDLIssueColour"></div>

                    </td>

                    <td class="HeadTD">Quality</td>
                    <td class="HeadCol">:</td>
                    <td class="HeadTD">
                        <select id="DDLIssueQuality" class="MDropDown">
                            <option value="0">-Select-</option>
                        </select>
                    </td>

                </tr>
                <tr id="TrIssueProcessWise">

                    <td class="HeadTD">Process</td>
                    <td class="HeadCol">:</td>
                    <td class="HeadTD">
                        <select id="DDLIssueProcess" class="MDropDown">
                            <option value="0">-Select-</option>
                        </select>
                    </td>

                    <td class="HeadTD">UOM/Conv.</td>
                    <td class="HeadCol">:</td>
                    <td class="HeadTD">
                        <select id="DDLIssueUOM" class="MDropDown" style="width: 65px;">
                            <option value="0">-Select-</option>
                        </select>
                        <input id="txtConvunit" class="TxtNumeric" style="width: 49px;" type="text" value="1" onkeypress="return restrictInput(this, event, integerOnly);" />

                    </td>

                    <td class="HeadTD">Qty(%)</td>
                    <td class="HeadCol">:</td>
                    <td class="HeadTD">
                        <input type="text" id="txtIssueQtyPer" class="TxtNumeric" onkeypress="return restrictInput(this, event, integerOnly);" onclick="this.select();" value="0" />
                    </td>
                    <td class="HeadTD">Ord.Qty</td>
                    <td class="HeadCol">:</td>
                    <td class="HeadTD" style="text-align: left">
                        <label id="LblIssueOrderQty"></label>
                        /
                        <label id="LblIssueOrderQtywithconv"></label>
                    </td>
                </tr>
                <tr>

                    <td class="HeadTD">Width</td>
                    <td class="HeadCol">:</td>
                    <td class="HeadTD">
                        <div id="DDLIssueWidth"></div>

                    </td>

                    <td class="HeadTD">Shrink(%)</td>
                    <td class="HeadCol">:</td>
                    <td class="HeadTD">
                        <input type="text" id="txtShrinkPer" class="TxtNumeric" onkeypress="return restrictInput(this, event, integerOnly);" onclick="this.select();" maxlength="2" />
                    </td>
                    <td class="HeadTD">Total Qty</td>
                    <td class="HeadCol">:</td>
                    <td class="HeadTD" style="text-align: right">
                        <label id="LblTotalQty"></label>

                        <input type="hidden" id="HIssueQtyWithShrink" value="0" />

                    </td>
                    <td colspan="3" style="width: auto; text-align: center; font-size: 13px; font-family: Calibri;">
                        <label>
                            <input type="checkbox" id="ChkIssue" />
                            &nbsp;Issue From Vendor</label>

                    </td>


                </tr>
                <tr>

                    <td class="HeadTD" colspan="12">
                        <div class="DvPOdetailOIssue">
                            <table id="DvPOdetailOIssueDetDetail"></table>
                            <div id="DvPOdetailOIssueDetpaging"></div>
                            <div style="display: none">
                                <table id="DvPOdetailOIssueDetDetailAll"></table>
                                <div id="DvPOdetailOIssueDetAllpaging"></div>
                            </div>

                        </div>
                    </td>

                </tr>

            </table>
            <table id="TblAccessory" style="width: 100%; display: none">
                <tr>
                    <td class="HeadTD" colspan="3">Order Qty:
                        <label id="LblOrderQtyAcc" style="font-weight: bold; color: #955a5a;"></label>
                    </td>
                    <td class="HeadTD">&nbsp;</td>
                    <td class="HeadCol">&nbsp;</td>
                    <td class="HeadTD">&nbsp;</td>
                    <td class="HeadTD">&nbsp;</td>
                    <td class="HeadCol">&nbsp;</td>
                    <td colspan="4" align="right">

                        <input type="button" id="BtnIssueNewAcc" value="New" class="Button" />
                        <input type="button" id="BtnIssueDeleterowAcc" value="Delete" class="Button" style="display: none" />
                        <input type="button" id="BtnIssueAddAcc" value="Add" class="Button" style="display: none" />
                    </td>
                </tr>
                <tr>
                    <td class="HeadTD">Accessory</td>
                    <td class="HeadCol">:</td>
                    <td class="HeadTD">
                        <select id="DDLIssueAccessory" class="MDropDown">
                            <option value="0">-Select-</option>
                        </select>
                    </td>

                    <td class="HeadTD">Type</td>
                    <td class="HeadCol">:</td>
                    <td class="HeadTD">
                        <div id="DDLIssueType"></div>

                    </td>

                    <td class="HeadTD">Size</td>
                    <td class="HeadCol">:</td>
                    <td class="HeadTD">
                        <select id="DDLIssueSize" class="MDropDown">
                            <option value="0">-Select-</option>
                        </select>
                    </td>

                    <td class="HeadTD">Colour</td>
                    <td class="HeadCol">:</td>
                    <td class="HeadTD">
                        <div id="DDLIssueColourAcc"></div>
                    </td>
                </tr>
                <tr id="TrIssueProcessWiseAcc">
                    <td class="HeadTD">Process</td>
                    <td class="HeadCol">:</td>
                    <td class="HeadTD">
                        <select id="DDLIssueProcessAcc" class="MDropDown">
                            <option value="0">-Select-</option>
                        </select>
                    </td>

                    <td class="HeadTD">UOM/Conv</td>
                    <td class="HeadCol">:</td>
                    <td class="HeadTD">
                        <select id="DDLIssueUOMAcc" class="MDropDown" style="width: 65px;">
                            <option value="0">-Select-</option>
                        </select>
                        <input id="txtConvunitAcc" class="TxtNumeric" style="width: 49px;" type="text" value="1" onkeypress="return restrictInput(this, event, integerOnly);" />
                    </td>

                    <td class="HeadTD">Qty(%)</td>
                    <td class="HeadCol">:</td>
                    <td class="HeadTD">
                        <input type="text" id="txtIssueQtyPerAcc" class="TxtNumeric" onkeypress="return restrictInput(this, event, integerOnly);" onclick="this.select();" value="0" />
                    </td>
                    <td class="HeadTD">Ord.Qty</td>
                    <td class="HeadCol">:</td>
                    <td class="HeadTD" style="text-align: right">
                        <label id="LblIssueOrderQtyAcc"></label>
                        /
                        <label id="LblIssueOrderQtyConvAcc"></label>
                    </td>
                </tr>
                <tr>
                    <td class="HeadTD">Shrink(%)</td>
                    <td class="HeadCol">:</td>
                    <td class="HeadTD">
                        <input type="text" id="txtShrinkPerAcc" class="TxtNumeric" onkeypress="return restrictInput(this, event, integerOnly);" onclick="this.select();" maxlength="2" />
                    </td>
                    <td class="HeadTD">Tot.Qty</td>
                    <td class="HeadCol">:</td>
                    <td class="HeadTD" style="text-align: right">
                        <label id="LblTotalQtyAcc"></label>

                    </td>
                    <td colspan="3" style="width: 100px; text-align: center;">
                        <label>
                            <input type="checkbox" id="ChkIssueAcc" />
                            &nbsp;Issue From Vendor</label>

                    </td>
                    <td class="HeadTD"></td>
                    <td class="HeadCol"></td>
                    <td class="HeadTD"></td>

                </tr>
                <tr>

                    <td class="HeadTD" colspan="12">
                        <div class="DvPOdetailOIssue">
                            <table id="DvPOdetailOIssueDetDetailAcc"></table>
                            <div id="DvPOdetailOIssueDetpagingAcc"></div>
                            <div style="display: none">
                                <table id="DvPOdetailOIssueDetDetailAllAcc"></table>
                                <div id="DvPOdetailOIssueDetAllpagingAcc"></div>
                            </div>

                        </div>
                    </td>

                </tr>

            </table>
        </div>
        <div id="DvpopOpenPO" style="display: none">
            <table style="width: 100%">
                <tr>

                    <td class="HeadTD" style="width: 40px;">Party:-</td>
                    <td class="HeadCol" style="width: 120px;">
                        <div id="DDLEditParty"></div>
                    </td>

                    <td class="HeadTD" style="width: 40px;">Buyer:-</td>
                    <td class="HeadCol" style="width: 120px;">
                        <div id="DDLEditBuyer"></div>
                    </td>

                    <td class="HeadTD" style="width: 40px;">Style:-</td>
                    <td class="HeadCol" style="width: 120px;">
                        <div id="DDLEditStyle"></div>
                    </td>
                </tr>
                <tr>
                    <td class="HeadTD" style="width: 80px;">Key Number:-</td>
                    <td class="HeadCol" style="width: 105px;">
                        <div id="DDLEditKeyNo"></div>
                    </td>
                    <td class="HeadTD" style="width: 50px;">PO. No:-</td>
                    <td class="HeadCol" style="width: 120px;">
                        <div id="DDLEditPONo"></div>
                    </td>
                    <td align="center" colspan="2">
                        <input type="button" id="btnSearchPOEDIT" class="Button" value="Search" style="width: 50px" />
                        <input type="button" id="btnshowPOEDIT" class="Button" value="Show" style="width: 50px" />
                    </td>

                </tr>
                <tr>
                    <td colspan="9">
                        <hr style="background-color: #eee; border: 0 none; color: #eee; height: 1px;" />
                    </td>

                </tr>
                <tr>
                    <td colspan="9">
                        <table id="DvPONoEdit"></table>
                        <div id="DvPONoEditpaging"></div>
                    </td>

                </tr>
            </table>
        </div>
    </div>
    <div id="DvinstructionPopup" style="display: none">
        <table>
            <tr>
                <td align="right">
                    <input type="button" value="Save" class="Button" id="BtnSaveInstrunction" />
                </td>
            </tr>
            <tr>
                <td>
                    <table id="DvInstruction"></table>
                    <div id="DvInstructionpaging"></div>
                </td>
            </tr>
        </table>
    </div>
    <div id="DvReportDialog" style="display: none">
        <table style="width: 100%">

            <tr>
                <td>
                    <div id="ChkPrintArea" style="font-family: Calibri; font-size: 12px;"></div>
                    <hr style="background-color: #1a1212; border: 0 none; color: #eee; height: 1px;" />
                </td>
            </tr>

            <tr>
                <td style="font-weight: bold; font-size: 11px;">PO. No. : 
                    <input type="text" id="TxtPrintPONo" class="textNormal" placeholder="Enter From PO# here.." style="width: 150px;" />
                    <input type="text" id="TxtTOPrintPONo" class="textNormal" placeholder="Enter To PO# here.." style="width: 150px;" />
                </td>
            </tr>
            <tr>
                <td style="text-align: left">
                    <label style="font-family: Calibri; font-size: 11px; font-weight: bold;">
                        <input type="checkbox" id="ChkStyleWisePrint" />
                        Style Wise
                    </label>

                    <label style="font-family: Calibri; font-size: 11px; font-weight: bold;">
                        <input type="checkbox" id="ChkWithoutRemarkPrint" />
                        Without Remark
                    </label>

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

            <tr>
                <td style="text-align: left">
                    <label style="font-family: Calibri; font-size: 11px; font-weight: bold;">
                        <input type="checkbox" id="ChkVendorWisePrint" />
                        Vendor Wise
                    </label>

                </td>
            </tr>
            <tr>
                <td>
                    <table id="TblVendorWise" style="display: none">
                        <tr>
                            <td style="font-weight: bold; font-size: 11px">From : </td>
                            <td>
                                <input type="text" id="txtFromDate" style="width: 75px; border: 1px solid gray; border-radius: 5px; height: 22px;" />
                            </td>
                            <td style="font-weight: bold; font-size: 11px">To : </td>
                            <td>
                                <input type="text" id="txtToDate" style="width: 75px; border: 1px solid gray; border-radius: 5px; height: 22px;" />
                            </td>
                            <td style="font-weight: bold; font-size: 11px">Vendor: </td>
                            <td>
                                <div id="DvPrintvendor"></div>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>

            <tr>
                <td class="HeadStyle" align="center">
                    <input type="button" id="BtnPreviewReport" value="Preview" class="btnNew" />
                    <input type="button" id="BtnPrintReport" value="Print" class="btnNew" />

                </td>
            </tr>


        </table>
    </div>
    <%--    <div id="PrintDialog" style="display: none">
        <table>
            <tr>
                <td>
                    <div id="ChkPrintArea"></div>
                </td>
                <td>
                    <input type="button" id="BtnPrintReport" value="Print" class="Button" />

                </td>
            </tr>
        </table>
    </div>--%>

    <div id="DVConfirm" style="display: none">
        <div id="LblMsg">Are you sure to Save  Current Record ?</div>
        <%--   <label id="LblMsg">Are you sure to Save  Current Record ?</label>--%>
    </div>
    <div id="DVAlert" style="display: none">
        <div id="Dvalertmsg" style="font-family: Calibri; font-size: 13px;"></div>
    </div>
    <div id="DVApprox" style="display: none">
        <label>
            <input type="radio" id="ChkApprox" name="ApproxFixed" checked="checked" value="1" />
            Approx</label>
        <label>
            <input type="radio" id="ChkFixed" name="ApproxFixed" value="0" />
            Fixed</label>

    </div>
    <div id="DVDeliveryat" style="display: none">
        GRN and Bill passing displayed in selected Premises
         <br />
        Are you sure to continue ?

    </div>
    <div id="DvItemWiseRemarks" style="display: none">
        <table style="width: 100%">
            <tr>
                <td align="right">
                    <input type="button" id="BtnDonePoItemWiseRemarks" class="Button" value="Done" />
                </td>
            </tr>
            <tr>
                <td>

                    <textarea id="TxtItemWiseRemarks" rows="8" cols="50" style="resize: none; border: 1px solid gray; width: 100%"></textarea>
                </td>
            </tr>
        </table>
    </div>
    <div id="DlgtaxDetail" style="display: none">
        <%--style="display: none"--%>
        <fieldset>
            <legend class="HeadTD">Tax & PI Info:</legend>
            <table>
                <tr>
                    <td class="Headtyle" colspan="2">Total Amount</td>
                    <td>
                        <input type="text" id="TxtTotalAmt" class="TxtNumeric" value="0" onchange="CalculateTax();" onkeypress="return restrictInput(this, event, integerOnly);" onclick="this.select();" readonly="readonly" /></td>
                </tr>
                <tr>
                    <td class="Headtyle" colspan="2">Discount %</td>
                    <td>
                        <input type="text" id="TxtDiscountPer" class="TxtNumeric" value="0" onchange="CalculateTax();" onkeypress="return restrictInput(this, event, integerOnly);" onclick="this.select();" /></td>
                </tr>
                <tr>
                    <td class="Headtyle" colspan="2">GST %</td>
                    <td>
                        <select id="DDLCustomDutyPer" class="MDropDown" onchange="CalculateTax();"></select>
                    </td>
                </tr>
                <tr>
                    <td class="Headtyle" colspan="2">Cartage / Freight(IN Rs.) (Taxable)</td>
                    <td>
                        <input type="text" id="TxtCartagerFreightTaxable" class="TxtNumeric" value="0" onchange="CalculateTax();" onkeypress="return restrictInput(this, event, integerOnly);" onclick="this.select();" /></td>
                </tr>

                <tr>
                    <td class="Headtyle" colspan="2">Cartage / Freight(IN Rs.) (Non Taxable) </td>
                    <td>
                        <input type="text" id="TxtCartagerFreight" class="TxtNumeric" value="0" onchange="CalculateTax();" onkeypress="return restrictInput(this, event, integerOnly);" onclick="this.select();" /></td>
                </tr>
                <tr>
                    <td class="Headtyle" colspan="2">From Type</td>
                    <td>
                        <select id="DDLFType" class="MDropDown"></select></td>
                </tr>
                <tr>
                    <td colspan="3">
                        <hr />
                    </td>
                </tr>
                <tr>
                    <td class="HeadTD" colspan="2">Total</td>
                    <td>
                        <input type="text" id="TxtTotal" value="0" class="TxtNumeric" onkeypress="return restrictInput(this, event, integerOnly);" onclick="this.select();" readonly="readonly" /></td>
                </tr>
                <tr>
                    <td class="HeadTD">TCS %&nbsp;
                    </td>
                    <td align="right">
                        <input type="text" id="TxtTCSPer" value="0" style="width: 40px"
                            class="TxtNumeric" onkeypress="return restrictInput(this, event, integerOnly);" onclick="this.select();" /></td>
                    <td>
                        <input type="text" id="TxtTCSValue" value="0" class="TxtNumeric" onkeypress="return restrictInput(this, event, integerOnly);" onclick="this.select();" readonly="readonly" /></td>
                </tr>
                <tr>
                    <td colspan="3">
                        <hr />
                    </td>
                </tr>
                <tr>
                    <td class="HeadTD" colspan="2">Grand Total</td>
                    <td>
                        <input type="text" id="TxtGrandTotal" value="0" class="TxtNumeric" onkeypress="return restrictInput(this, event, integerOnly);" onclick="this.select();" readonly="readonly" /></td>
                </tr>
                <tr>
                    <td colspan="3">
                        <hr />
                    </td>
                </tr>

                <tr>
                    <td class="Headtyle" colspan="2">PI No.</td>
                    <td>
                        <input type="text" id="TxtPINo" class="textNormal" onclick="this.select();" /></td>

                </tr>

                <tr>
                    <td class="Headtyle" colspan="2">PI Date</td>
                    <td>
                        <input type="text" id="TxtPIDate" class="textDate" readonly="readonly" /></td>
                </tr>

                <tr>
                    <td colspan="3" align="right">
                        <input type="button" id="BtnClose" value="Close" class="Button" />
                    </td>
                </tr>
            </table>
        </fieldset>
    </div>
    <div id="DvStockAllocation" style="display: none">
        <table>
            <tr>
                <td colspan="3" style="font-family: Calibri; font-weight: bold">Item :-
                    <label id="LblStockItem"></label>
                </td>
                <td>
                    <input type="button" id="BtnAllocateStock" class="btnNew" value="Allocate" />
                </td>

                <td colspan="2" style="text-align: right; padding-right: 30px; font-family: Calibri; font-weight: bold">To be Allocate Qty :
                    <label id="LblAllocatedQty">0</label>
                </td>

                <td style="text-align: right; padding-right: 30px; font-family: Calibri; font-weight: bold">Total Allocated:
                    <label id="LblTotalAllocated">0</label>
                </td>

                <td style="text-align: right; padding-right: 30px; font-family: Calibri; font-weight: bold">Bal to Be Allocate Qty :
                    <label id="LblBaltoBeAllocateQty">0</label>
                </td>
            </tr>
            <tr>
                <td colspan="8">
                    <table id="GrdStock"></table>
                    <table id="list"></table>
                </td>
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
           <%-- Please Wait While Loading Data ...--%>
        </div>
    </div>

    <div id="DlgHelpRequired" style="display: none">
        <table>
            <tr>
                <td style="font-family: Calibri; font-weight: bold; font-size: 13px; color: red">Double click On Row to Select Item
                </td>
                <td align="right">
                    <label style="font-family: Calibri; font-size: 11px; font-weight: bold">
                        <input type="checkbox" id="ChkStyleWise" onchange="BindHelpGrid();" />
                        All Items Of Style</label>
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <table id="GrdHelp"></table>
                    <div id="DvGrdHelppaging"></div>
                </td>
            </tr>
        </table>
    </div>

    <div id="DlgImportCurrency" style="display: none">
        <table>
            <tr>
                <td style="font-family: Calibri; font-size: 11px; font-weight: bold">Dlv. Terms</td>
                <td>
                    <select id="DDLImportDlvTerm" class="MDropDown" style="width: 180px;">
                        <option value="0">-Select-</option>
                        <option value="FOB" selected="selected">FOB</option>
                        <option value="CIF">CIF</option>
                        <option value="EXMILL">EXMILL</option>
                        <option value="CYF">CYF</option>
                        <option value="FCA">FCA</option>
                        <option value="CNF">CNF</option>
                        <option value="CPT">CPT</option>
                    </select>

                </td>
                <td style="font-family: Calibri; font-size: 11px; font-weight: bold">Currency</td>
                <td>
                    <select id="DDLImportCurrency" class="MDropDown" style="width: 180px;"></select>
                </td>

            </tr>
            <tr>
                <td style="font-family: Calibri; font-size: 11px; font-weight: bold">Attention</td>
                <td colspan="3">
                    <input id="TxtAttention" type="text" style="width: 416px; height: 25px; border: 1px solid #ccc; border-radius: 4px;" />
                </td>
            </tr>

            <tr>
                <td style="font-family: Calibri; font-size: 11px; font-weight: bold">From</td>
                <td colspan="3">
                    <input id="TxtFrom" type="text" style="width: 416px; height: 25px; border: 1px solid #ccc; border-radius: 4px;" />
                </td>
            </tr>
            <tr>
                <td style="font-family: Calibri; font-size: 11px; font-weight: bold">Mode</td>
                <td colspan="3">
                    <select id="DDLShipmentMode" class="MDropDown" style="width: 180px;">
                        <option selected="selected" value="0">-Select-</option>
                        <option value="Air">Air</option>
                        <option value="C&F Air">C&F Air</option>
                        <option value="Sea">Sea</option>
                        <option value="Air-Sea">Air-Sea</option>
                        <option value="Sea-Air">Sea-Air</option>
                        <option value="By Road">By Road</option>
                        <option value="DMM">DMM</option>

                    </select>
                </td>
            </tr>

        </table>
    </div>

    <div id="DlgMOQpopup" style="display: none">
        <table>
            <tr>
                <td style="font-family: Calibri; font-weight: bold;"><span>MOQ Qty:-</span>
                    <label id="LblMOQQty" style="color: red"></label>
                </td>
                <td style="float: right">
                    <%--    <input type="button" id="BtnSaveMOQBreakup" class="btnNew" value="Save" />--%>
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <table id="GrdBindMOQSplit"></table>
                    <div style="display: none">
                        <table id="GrdBindMOQSplitAll"></table>
                    </div>

                </td>

            </tr>
        </table>

    </div>
</asp:Content>

