<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="Production_New_Entry_Order_ShipmentOrder_ShipmentOrder_Local"
     CodeFile="ShipmentOrder_Local.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <script src="../../../../JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>
    <script src="../../../../JS/ShipmentOrder/ShipmentOrder_Local-1.2.js" type="text/javascript"></script>
    <link href="../../../../css/ShipmentOrder/Shipmentorder.css" rel="stylesheet" />
    <link href="../../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="../../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <script src="../../../../JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <link href="../../../../JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />
    <script src="../../../../JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.maskedinput-1.3.js" type="text/javascript"></script>

    
    <link href="/JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/igCombo/modernizr-2.8.3.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.core.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.lob.js" type="text/javascript"></script>

    <style>
        #jqgh_GrdShipmentChallanDetail_invno {
            text-align: left;
        }
        /*#jqgh_GrdShipmentChallanDetail_invno {
            text-align: left;
        }
        .ui-datepicker-prev, .ui-datepicker-next{
            display: none;
        }*/
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <label id="LblMainTitle" style="font-weight: bold; font-size: 18px">SHIPMENT ORDER (LOCAL)</label>
    
    <div id="tabs-container" style="width: 98%; margin-top: 19px;">

        <ul class="tabs-menu" id="tabs" style="height: 32px;">

            <li class="current" id="ChallDet"><a href="#tab-1" name="tab1" id="Tab1">Challan Details</a></li>
            <li id="ShpcartonDet"><a href="#tab-2" name="tab2" id="tabb2">Shipment And Carton Detail</a></li>
            <span class="HeadingP" style="float: left; padding-left: 20px">Challan No
                            /Date</span>
            <span style="font-family: Calibri; font-weight: bold; font-size: 14px; color: blue">
                <label id="LblChallanNo">XXXXXXXXXXXXXX</label>/  
                <select id="ddlChallanDt">
                    <option value="01-Nov-2017">01-Nov-2017</option>
                    <option value="31-Oct-2017">31-Oct-2017</option>
                </select>
                <label id="LblChallanDate">XXXXXXXXX</label>
            </span>
            <span style="padding-right: 68px; float: right">
                <input type="button" id="BtnNew" value="New" class="btn Button" />
                <input type="button" id="BtnOpen" value="Open" class="btn Button" />
                <%--     <input type="button" id="BtnImport" value="Import" class="btn" />--%>

                <input type="button" id="BtnPrint" value="Print" class="btn Button" />
                <input type="button" id="Btn_Save" value="Save" class="btn ButtonHide" />
                <input type="button" id="BtnDelete" value="Delete" class="btn ButtonHide" />
            </span>
        </ul>
        <div class="tab" id="content" style="width: 95%;">
            <div id="tab1">

                <table style="max-width: 1200px; width: 100%">

                    <tr>
                        <td class="HeadingP">&nbsp;</td>
                        <td>
                            <input id="chkTobePrint" type="checkbox" checked="checked" style="display:none;" name="chkTobePrint" value="1" />
                            <%--Jobber to be print--%>

                        </td>
                        <td class="HeadingP">&nbsp;</td>
                        <td style="font-family: Calibri; font-weight: bold; font-size: 14px; color: blue" colspan="2">&nbsp;</td>


                       
                        <td class="HeadingP">
                            <label class="Company">Company</label></td>
                        <td><span class="Company">
                            <input type="text" id="DDLCompany" />
                        </span></td>
                    </tr>

                    <tr>
                        <td class="HeadingP">Jobber
                        </td>
                        <td>
                            <select id="DDLJobber" class="B_DropDown" style="width: 262px"></select></td>
                        <td class="HeadingP">Work. From
                        </td>
                        <td style="font-family: Calibri; font-weight: bold; font-size: 14px; color: blue" colspan="2">

                            <select id="MainWorkFrom" class="B_DropDown ProdPremises" style="width: 163px;">
                            </select>
                            <input type="hidden" id="HCompcode" />
                            <input type="hidden" id="HDeptId" />
                            <input type="hidden" id="HActualRate" />
                            <input type="hidden" id="CheckImport" />
                            <input type="hidden" id="HLoginName" />
                            <input type="hidden" id="CheckSaveBTN" />
                            <input type="hidden" id="HImportedChallan" />
                            <input type="hidden" id="HCurrentDate" />
                            <input type="hidden" id="Hprefix_c" />
                            <input type="hidden" id="HExtraQty" />
                            <input type="hidden" id="HallselEdps" />
                        </td>


                        <td class="HeadingP">Buyer
                        </td>
                        <td>

                            <select id="DDBuyer" class="B_DropDown" name="D1">
                            </select></td>
                    </tr>
                    <tr>
                        <td class="HeadingP"></td>
                        <td colspan="6">
                            <label id="LblJobberAddress" style="font-size: 11px;"></label>
                        </td>
                    </tr>
                    <tr>
                        <td class="HeadingP">Style
                        </td>
                        <td>
                            <%-- <select id="DDLStyle" class="B_DropDown"></select>--%>

                            <div id="DivStyle" style="width: 240px; white-space: nowrap;">
                                <div class="input-group" style="width: 244px">
                                    <input type="text" id="TxtStyle" style="height: 25px; width: 240px; border: 1px solid #ccc;" class="form-control" readonly="readonly" />
                                    <span class="input-group-addon">
                                        <img src="../../../../images/DwnArro.png" style="width: 17px;" />
                                    </span>
                                </div>
                                <div id="DDL_Style" class="Stylemultiselect" style="width: 240px; height: 285px; margin-top: 0px; z-index: 9990; position: absolute">
                                    <div id="DDLStyle" style="width: 240px; height: 285px; overflow: auto; z-index: 9990; margin-left: 11px; position: relative; font-family: Calibri; font-size: 13px">
                                        <input type="checkbox" id="StyleSelAll" class="txtStyle" />
                                        Select All<br />
                                    </div>
                                </div>
                            </div>


                        </td>

                        <td class="HeadingP">Key Number
                        </td>
                        <td>
                            <div id="DivKeyNumber" style="width: 140px; white-space: nowrap;">
                                <div class="input-group" style="width: 165px">
                                    <input type="text" id="TxtKeyNumber" style="height: 25px; width: 140px; border: 1px solid #ccc;" class="form-control" readonly="readonly" />
                                    <span class="input-group-addon">
                                        <img src="../../../../images/DwnArro.png" style="width: 17px;" />

                                    </span>
                                </div>
                                <div id="DDL_KeyNumber" class="Stylemultiselect" style="width: 160px; height: 285px; margin-top: 0px; z-index: 9990; position: absolute;">
                                    <div id="DDLKeyNumber" style="width: 162px; height: 285px; overflow: auto; z-index: 9990; margin-left: 11px; position: relative; font-family: Calibri; font-size: 13px">
                                        <input type="checkbox" id="KeyNumberSelAll" class="txtKeyNumber" />
                                        Select All<br />
                                    </div>
                                </div>

                            </div>
                        </td>
                        <td>
                            <input type="button" id="BtnEdpWise" value="EDP Wise" class="btn" title="Show EDP Wise Data !" hidden="hidden" /></td>
                        <td class="HeadingP">PO No.</td>
                        <td>
                            <div id="DivPoNo" style="width: 140px; white-space: nowrap;">
                                <div class="input-group" style="width: 165px">
                                    <input type="text" id="TxtPONo" style="height: 25px; width: 140px; border: 1px solid #ccc;" class="form-control" readonly="readonly" />
                                    <span class="input-group-addon">
                                        <img src="../../../../images/DwnArro.png" style="width: 17px;" />

                                    </span>
                                </div>
                                <div id="DDL_PONo" class="Stylemultiselect" style="width: 160px; height: 285px; margin-top: 0px; z-index: 9990; position: absolute;">
                                    <div id="DDLPONUmber" style="width: 162px; height: 285px; overflow: auto; z-index: 9990; margin-left: 11px; position: relative; font-family: Calibri; font-size: 13px">
                                        <input type="checkbox" id="PONumberSelAll" class="TxtPONumber" />
                                        Select All<br />
                                    </div>
                                </div>
                            </div>



                        </td>
                    </tr>

                    <tr>
                        <td class="HeadingP">Remarks
                        </td>
                        <td colspan="4">
                            <textarea id="TxtRemarks" rows="1" class="TxtRemark" cols="" style="height: 25px; width: 82%; resize: none" onclick="this.select();"></textarea>

                        </td>
                        <td class="HeadingP">Mafg. From</td>
                        <td style="padding-right: 20px; width: 150px;">

                            <select id="MainProdPremises" class="B_DropDown ProdPremises" style="width: 163px;">
                            </select>


                        </td>
                    </tr>


                </table>

                <div id="dvGrd">
                    <table id="GrdShipmentChallanDetail"></table>
                    <div id="GrdShipmentChallanDetailpaging"></div>
                </div>

            </div>
            <div id="tab2" style="width: 95%" align="left">
                <table style="width: 100%; display: none; margin-left: 0px" id="TblSecondtab">
                    <tr>
                        <td class="Heading">Vehicle No.</td>
                        <td>
                            <input type="text" id="TxtVehicleNo" class="textBox" />
                        </td>
                        <td class="Heading">Shipped Mode</td>
                        <td>
                            <div style="width: 142px">
                                <select id="RCBShippedMode" class="NormalDropDown">
                                    <option value="1">Air</option>
                                    <option value="2">C&F Air</option>
                                    <option value="3" selected="selected">Sea</option>
                                    <option value="4">Air-Sea</option>
                                    <option value="5">Sea-Air</option>
                                    <option value="6">By Road</option>
                                </select>
                            </div>
                        </td>
                        <td class="Heading">Buyer Address </td>
                        <td>
                            <div style="width: 142px">
                                <select id="RCBBuyerAddress" class="NormalDropDown"></select>
                            </div>
                        </td>
                    </tr>

                    <tr>
                        <td class="Heading">E-WayBill No.</td><%-- <span style="font-size: 15px; color: red">*</span>--%>
                        <td>
                            <div style="width: 142px">                               

                                <input type="text" id="TxtEwayBill" class="textBoxNumeric" />

                            </div>

                        </td>
                        <td class="Heading">S. Tax</td>
                        <td>
                            <input type="text" id="TxtStax" class="textBoxNumeric" onkeypress="return restrictInput(this, event, integerOnly);" />

                        </td>

                        <td class="Heading">Container No.</td>
                        <td>
                            <input type="text" id="TxtContainerNo" class="textBox" />


                        </td>

                    </tr>

                    <tr>
                        <td class="Heading">Currency/ Rate
                             <span style="font-size: 15px; color: red">*</span>
                        </td>
                        <td>
                            <select id="RCBCurrency" style="width: 60px;" class="NormalDropDown"></select>
                            <input type="text" id="TxtCurrencyRate" disabled="disabled" style="width: 78px;" class="textBoxNumeric" value="1" 
                                onkeypress="return restrictInput(this, event, integerOnly);" />
                        </td>
                        <td class="Heading">
                            <select id="ddl_Disc_head">
                                <option value="1" selected="selected">Disc.(%)</option>
                                <option value="2">Disc.(Amount)</option>
                            </select>
                        </td>
                        <td>

                            <input type="text" id="TxtDiscount" class="textBoxNumeric" onkeypress="return restrictInput(this, event, integerOnly);" />

                        </td>

                        <td class="Heading">Driver Name</td>
                        <td>
                            <div style="width: 142px">
                                <input type="text" id="TxtDriverName" class="textBox" />


                            </div>
                        </td>

                    </tr>

                    <tr>
                        <td class="Heading">Duty</td>
                        <td>
                            <input type="text" id="TxtDuty" class="textBoxNumeric" onkeypress="return restrictInput(this, event, integerOnly);" />


                        </td>
                        <td class="Heading">Penalty</td>
                        <td>
                            <input type="text" id="TxtPenalty" class="textBoxNumeric" onkeypress="return restrictInput(this, event, integerOnly);" />

                        </td>

                        <td class="Heading">Driver ID</td>
                        <td>
                            <input type="text" id="TxtDriverID" class="textBox" />

                        </td>

                    </tr>

                    <tr>
                        <td class="Heading">Freight</td>
                        <td>
                            <div style="width: 142px">

                                <select id="RCBFreight" class="NormalDropDown">
                                    <option value="1">To Pay</option>
                                    <option value="2">Prepaid</option>

                                </select>



                            </div>

                        </td>
                        <td class="Heading">Freight</td>
                        <td>
                            <input type="text" id="TxtFreight" class="textBoxNumeric" onkeypress="return restrictInput(this, event, integerOnly);" />

                        </td>

                        <td class="Heading">Final Dest.</td>
                        <td>
                            <div style="width: 142px">
                                <select id="RCBFinalDestination" class="NormalDropDown">
                                </select>


                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td class="Heading" style="text-align: left; width: 100px">
                            <input type="checkbox" id="ChkOwnVehicle" />
                            Own Vehicle
                        </td>
                        <td></td>
                        <td class="Heading" >
                            <input type="checkbox" id="ChkCourier" />
                            By Courier</td>
                        <td colspan="3">&nbsp;</td>
                    </tr>
                    <tr>
                        <td colspan="6" align="center" style="padding-left: 10px; width: 1200px;">
                            <div class="CSSTableGenerator"></div>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="6" align="center" style="padding-left: 10px; width: 1200px; height: 30px;"></td>
                    </tr>
                    <tr>
                        <td class="Heading">Total CBM</td>
                        <td>
                            <div style="width: 142px">
                                <input type="text" id="txtTotalCBM" class="textBoxNumeric" onkeypress="return restrictInput(this, event, integerOnly);" />
                            </div>

                        </td>
                        <td class="Heading">Total Gross Weight </td>
                        <td>
                            <input type="text" id="txtTotalGrossW" class="textBoxNumeric" onkeypress="return restrictInput(this, event, integerOnly);" />
                        </td>

                        <td class="Heading">Total Net Weight </td>
                        <td>
                            <div style="width: 142px">
                                <input type="text" id="txtTotalNetW" class="textBoxNumeric" onkeypress="return restrictInput(this, event, integerOnly);" />
                            </div>
                        </td>
                    </tr>


                    <tr style="display: none;">
                        <td colspan="6" align="center" style="padding-left: 10px;">
                            <input type="button" id="BtnAdd" value="Add" style="float: right" class="btn" />

                        </td>

                    </tr>
                    <tr style="display: none;">
                        <td colspan="6">

                            <div class="CSSTableGenerator">
                                <table id="TblCartonDet" style="width: 100%">
                                    <tr>


                                        <td style="text-align: left;">
                                            <label class="tdlblhead">Inv No.</label>
                                        </td>
                                        <td>
                                            <label class="tdlblhead">Type</label></td>
                                        <td style="text-align: left;">
                                            <label class="tdlblhead">Description</label></td>
                                        <td>
                                            <label class="tdlblhead">Length<span style="color: red">*</span></label></td>
                                        <td>
                                            <label class="tdlblhead">Width<span style="color: red">*</span></label></td>
                                        <td>
                                            <label class="tdlblhead">Height<span style="color: red">*</span></label></td>
                                        <td style="text-align: center">
                                            <label style="text-align: left" class="tdlblhead">UOM</label></td>
                                        <td>
                                            <label class="tdlblhead">Ctns<span style="color: red">*</span></label></td>
                                        <td>
                                            <label class="tdlblhead">Vol Weight <span style="color: red">*</span></label></td>
                                        <td>
                                            <label class="tdlblhead">Gross Weight <span style="color: red">*</span></label></td>
                                        <td>
                                            <label class="tdlblhead">Net Weight</label></td>
                                        <td>
                                            <label class="tdlblhead">Net Net Weight</label></td>
                                        <td>
                                            <label class="tdlblhead">CBM</label></td>
                                        <td>
                                            <label class="tdlblhead">Action</label></td>

                                    </tr>
                                    <tr style="border-bottom: 0px" class="trtext">
                                        <td align="left" style="width: 10% !important">
                                            <select id="DDLInvNo" class="NormalDropDown" style="width: 100% !important"></select></td>
                                        <td style="width: 8% !important">
                                            <input type="text" id="TxtType" class="tdSmalltextBox" style="width: 100% !important; text-align: left" onclick="this.select();" /></td>
                                        <td style="width: 10% !important">
                                            <select id="DDLDesc" class="NormalDropDown" style="width: 100% !important"></select></td>
                                        <td align="left" style="width: 8% !important">
                                            <input type="text" id="TxtLength" class="tdSmalltextBox" value="0" onchange="GetVolWeight();" onblur="CalculateCBM()" style="width: 100% !important" onkeypress="return restrictInput(this, event, integerOnly);" onclick="this.select();" /></td>
                                        <td style="width: 8% !important">
                                            <input type="text" id="TxtWidth" class="tdSmalltextBox" value="0" onchange="GetVolWeight();" onblur="CalculateCBM()" style="width: 100% !important" onkeypress="return restrictInput(this, event, integerOnly);" onclick="this.select();" /></td>
                                        <td style="width: 8% !important">
                                            <input type="text" id="TxtHeight" class="tdSmalltextBox" value="0" onchange="GetVolWeight();" onblur="CalculateCBM()" style="width: 100% !important" onkeypress="return restrictInput(this, event, integerOnly);" onclick="this.select();" /></td>
                                        <td style="width: 6% !important">
                                            <input type="text" id="TxtUOM" class="tdSmalltextBox" value="CMS" disabled="disabled" style="text-align: left; width: 100% !important" onclick="this.select();" /></td>
                                        <td style="width: 5% !important">
                                            <input type="text" id="TxtCartons" class="tdSmalltextBox" value="0" onchange="GetVolWeight();" onblur="CalculateCBM()" style="text-align: right; width: 100% !important" onkeypress="return restrictInput(this, event, integerOnly);" onclick="this.select();" /></td>
                                        <td style="width: 8% !important">
                                            <input type="text" id="TxtVolWeight" class="tdSmalltextBox" value="0" onchange="GetVolWeight();" style="text-align: right; width: 100% !important" onkeypress="return restrictInput(this, event, integerOnly);" onclick="this.select();" /></td>
                                        <td style="width: 8% !important">
                                            <input type="text" id="TxtGWeight" class="tdSmalltextBox" value="0" style="text-align: right; width: 100% !important" onkeypress="return restrictInput(this, event, integerOnly);" onclick="this.select();" /></td>
                                        <td style="width: 8% !important">
                                            <input type="text" id="TxtNetWeight" class="tdSmalltextBox" value="0" style="text-align: right; width: 100% !important" onkeypress="return restrictInput(this, event, integerOnly);" onclick="this.select();" /></td>
                                        <td style="width: 8% !important">
                                            <input type="text" id="TxtNetNetWeight" class="tdSmalltextBox" value="0" style="text-align: right; width: 100% !important" onkeypress="return restrictInput(this, event, integerOnly);" onclick="this.select();" /></td>
                                        <td style="width: 8% !important">
                                            <input type="text" id="TxtCBM" class="tdSmalltextBox" value="0" disabled="disabled" style="text-align: right; width: 100% !important"
                                                onkeypress="return restrictInput(this, event, integerOnly);" onclick="this.select();" /></td>
                                        <td></td>
                                    </tr>
                                    <tr style="background-color: #C9E1E6;">
                                        <td colspan="14" align="left"></td>
                                    </tr>
                                </table>

                            </div>
                        </td>

                    </tr>
                    <tr>
                        <td colspan="6">
                            <input type="button" id="BtnBack" value="Back" class="hide" /></td>
                    </tr>
                </table>
            </div>
        </div>
    </div>
    <div id="SearchGrid" style="display: none">
        <table style="width: 100%; margin-top: -15px;">
            <tr>
                <td colspan="4" align="center" style="font-family: Calibri; font-size: 18px; font-weight: bold; padding-left: 180px;">
                    <label id="LblpopTitle" style="font-family: Calibri; font-size: 15px"></label>
                </td>
                <td colspan="2"></td>
            </tr>
            <tr>
                <td colspan="6" align="center" style="font-family: Calibri; font-size: 15px"></td>
            </tr>


            <tr>

                <td style="font-family: Calibri; font-size: 15px; width: 40px">Party:
                </td>
                <td style="width: 150px">
                    <select id="DDLParty" style="font-family: Calibri; font-size: 15px; width: 150px; border: 1px solid black"></select>

                </td>
                <td style="font-family: Calibri; font-size: 15px; width: 80px">Challan No:
                </td>
                <td style="width: 90px">
                    <div class="select-editable">
                        <select id="DDLChallanno"></select>
                        <input type="text" id="TxtChallanno" />
                    </div>


                </td>

                <td style="width: 90px">
                    <input type="button" id="BtnGetChallanOnServer" value="Search" class="btn" />
                </td>
                <td style="width: 50px">
                    <input type="button" id="BtnShow" value="Show" class="btn" />
                </td>
            </tr>
            <tr>
                <td colspan="6" align="center" style="font-family: Calibri; font-size: 15px">
                    <br />
                </td>
            </tr>

            <tr>
                <td colspan="6" align="center" style="padding-left: 10px;">
                    <table id="GrdSearchChallan"></table>
                    <div id="GrdSearchChallanPagging"></div>
                </td>
            </tr>
        </table>
    </div>

    <div id="DvEDPWiseGrd" align="center" style="display: none">
        <table id="GrdEdpWise"></table>
        <div id="GrdEdpWisepaging"></div>
        <input type="button" id="BtnSetEDPWise" value="Execute" class="btn" />
    </div>
    <div id="DvDeleteConfirm" style="display: none">
        Are you sure to delete current Challan ?
    </div>
</asp:Content>

