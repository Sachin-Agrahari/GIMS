<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="Production_New_Entry_Order_MerchantExporter_MerchantExporter" Codebehind="MerchantExporter.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src="../../../../JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>
    <script src="../../../../JS/ShipmentOrder/MerchantExporter-1.2.js" type="text/javascript"></script>
    <link href="../../../../css/ShipmentOrder/Shipmentorder.css" rel="stylesheet" />
    <link href="../../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="../../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <script src="../../../../JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <link href="../../../../JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />
    <script src="../../../../JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <script src="../../../../JS/CommnUserControl/jquery.maskedinput-1.3.js" type="text/javascript"></script>


</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <label id="LblMainTitle" style="font-weight: bold"></label>
    <div id="tabs-container" style="width: 96%; margin-top: 19px;">

        <ul class="tabs-menu" id="tabs" style="height: 32px;">

            <li class="current" id="ChallDet"><a href="#tab-1" name="tab1" id="Tab1">Challan Details</a></li>
            <li id="ShpcartonDet"><a href="#tab-2" name="tab2" id="tabb2">Shipment And Carton Detail</a></li>
            <span style="padding-right: 68px; float: right">
                <input type="button" id="BtnNew" value="New" class="btn" />
                <input type="button" id="BtnOpen" value="Open" class="btn" />
                <input type="button" id="BtnImport" value="Import" class="btn" />
                <input type="button" id="BtnDelete" value="Delete" class="btn" />
                <input type="button" id="BtnPrint" value="Print" class="btn" />
                <input type="button" id="Btn_Save" value="Save" class="btn" />
            </span>
        </ul>
        <div class="tab" id="content" style="width: 94%;">

            <div id="tab1">

                <table width="1200px">

                    <tr>
                        <td class="HeadingP">Jobber
                        </td>
                        <td>
                            <select id="DDLJobber" class="B_DropDown"></select></td>
                        <td class="HeadingP">Challan No
                            /Date
                        </td>
                        <td>
                            <input type="text" id="txtChallanNo" />
                            <input type="hidden" id="HCompcode" />
                            <input type="hidden" id="HDeptId" />
                            <input type="hidden" id="HActualRate" />
                            <input type="hidden" id="CheckImport" />
                            <input type="hidden" id="HLoginName" />
                            <input type="hidden" id="CheckSaveBTN" />
                            <input type="hidden" id="HImportedChallan" />
                            <input type="hidden" id="HCurrentDate" />
         
                            /   <label id="LblChallanDate"></label>
                        </td>

                        <td class="HeadingP">Buyer
                        </td>
                        <td>
                         
                            <select id="DDBuyer" class="B_DropDown" name="D1">
                            </select></td>
                    </tr>
                    <tr>
                        <td class="HeadingP"></td>
                        <td colspan="5">
                            <label id="LblJobberAddress" style="font-size: 11px;"></label>
                        </td>
                    </tr>
                    <tr>

                        
                        <td class="HeadingP">Style
                        </td>
                        <td>
                            <%-- <select id="DDLStyle" class="B_DropDown"></select>--%>

                            <div id="DivStyle" style="width: 140px;white-space: nowrap;">
                                <div class="input-group" style="width: 165px">
                                    <input type="text" id="TxtStyle" style="height: 23px;" class="form-control" />
                                    <span class="input-group-addon">
                                        <img src="../../../../images/DwnArro.png" style="width: 17px; height: 21px" />
                                    </span>
                                </div>
                                <div id="DDL_Style" class="Stylemultiselect" style="width: 160px; height: 285px; margin-top: 0px; z-index: 9990; position: absolute">
                                    <div id="DDLStyle" style="width: 162px; height: 285px; overflow: auto; z-index: 9990; margin-left: 11px; position: relative; font-family: Calibri; font-size: 13px">
                                        <input type="checkbox" id="StyleSelAll" class="txtStyle" />
                                        Select All<br />
                                    </div>
                                </div>
                            </div>


                        </td>

                        <td class="HeadingP">Key Number
                        </td>
                        <td>
                            <div id="DivKeyNumber" style="width: 140px;white-space: nowrap;">
                                <div class="input-group" style="width: 165px">
                                    <input type="text" id="TxtKeyNumber" style="height: 23px" class="form-control" />
                                    <span class="input-group-addon">
                                        <img src="../../../../images/DwnArro.png" style="width: 17px; height: 21px" />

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
                        <td class="HeadingP">PO No.</td>
                        <td>                            
                                  <div id="DivPoNo" style="width: 140px;white-space: nowrap;">
                                <div class="input-group" style="width: 165px">
                                    <input type="text" id="TxtPONo" style="height: 23px" class="form-control" />
                                    <span class="input-group-addon">
                                        <img src="../../../../images/DwnArro.png" style="width: 17px; height: 21px" />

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
                        <td colspan="3">
                            <textarea id="TxtRemarks" rows="1" class="TxtRemark" cols="" style="height: 25px; width: 82%; resize: none"></textarea>
                        </td>
                        <td class="HeadingP">Mafg. From</td>
                        <td style="padding-right: 20px; width: 150px;">
                      
                            <select id="MainProdPremises"   class="ProdPremises" style="width: 163px;height: 23px;">
                                  
                                </select>


                        </td>
                    </tr>


                </table>

                <table style="width: 1220px; margin-left: -19px">
                    <tr>
                        <td style="width: 1220px">
                            <table id="GrdShipmentChallanDetail"></table>
                            <div id="GrdShipmentChallanDetailpaging"></div>
                        </td>
                    </tr>
                    <tr>
                        <td align="right">

                            <%--<input type="button" id="BTNNext" value="Next"  class="btn" />--%>
                        </td>
                    </tr>
                </table>


            </div>
            <div id="tab2">
                <table style="width: 100%;display:none" id="SecondTab" >
                    <tr>
                        <td class="Heading">Vehicle No.</td>
                        <td>
                            <input type="text" id="TxtVehicleNo" class="textBox" disabled="disabled" />
                        </td>
                        <td class="Heading">Shipped Mode</td>
                        <td>
                            <div style="width: 142px">

                                <select id="RCBShippedMode" class="NormalDropDown" disabled="disabled">
                                    <option value="1">Air</option>
                                    <option value="2">C&F Air</option>
                                    <option value="3">Sea</option>
                                    <option value="4">Air-Sea</option>
                                    <option value="5">Sea-Air</option>
                                    <option value="6">By Road</option>
                                </select>


                            </div>
                        </td>

                        <td class="Heading">Buyer Address <span style="font-size: 15px; color: red">*</span></td>
                        <td>
                            <div style="width: 142px">
                                <select id="RCBBuyerAddress" class="NormalDropDown" disabled="disabled"></select>


                            </div>
                        </td>

                    </tr>

                    <tr>
                        <td class="Heading">Currency <span style="font-size: 15px; color: red">*</span></td>
                        <td>
                            <div style="width: 142px">

                                <select id="RCBCurrency" class="NormalDropDown" disabled="disabled"></select>


                            </div>

                        </td>
                        <td class="Heading">S. Tax</td>
                        <td>
                            <input type="text" id="TxtStax" class="textBoxNumeric" onkeypress="return restrictInput(this, event, integerOnly);" disabled="disabled" />

                        </td>

                        <td class="Heading">Container No.</td>
                        <td>
                            <input type="text" id="TxtContainerNo" class="textBox" disabled="disabled" />


                        </td>

                    </tr>

                    <tr>
                        <td class="Heading">Currency Rate</td>
                        <td>
                            <input type="text" id="TxtCurrencyRate" class="textBoxNumeric" onkeypress="return restrictInput(this, event, integerOnly);" disabled="disabled" />


                        </td>
                        <td class="Heading">Disc.</td>
                        <td>
                            <input type="text" id="TxtDiscount" class="textBoxNumeric" onkeypress="return restrictInput(this, event, integerOnly);" disabled="disabled" />

                        </td>

                        <td class="Heading">Driver Name</td>
                        <td>
                            <div style="width: 142px">
                                <input type="text" id="TxtDriverName" class="textBox" disabled="disabled" />


                            </div>
                        </td>

                    </tr>

                    <tr>
                        <td class="Heading">Duty</td>
                        <td>
                            <input type="text" id="TxtDuty" class="textBoxNumeric" onkeypress="return restrictInput(this, event, integerOnly);" disabled="disabled" />


                        </td>
                        <td class="Heading">Penalty</td>
                        <td>
                            <input type="text" id="TxtPenalty" class="textBoxNumeric" onkeypress="return restrictInput(this, event, integerOnly);" disabled="disabled" />

                        </td>

                        <td class="Heading">Driver ID</td>
                        <td>
                            <input type="text" id="TxtDriverID" class="textBox" disabled="disabled" />

                        </td>

                    </tr>

                    <tr>
                        <td class="Heading">Freight</td>
                        <td>
                            <div style="width: 142px">

                                <select id="RCBFreight" class="NormalDropDown" disabled="disabled">
                                    <option value="1">To Pay</option>
                                    <option value="2">Prepaid</option>

                                </select>



                            </div>

                        </td>
                        <td class="Heading">Freight</td>
                        <td>
                            <input type="text" id="TxtFreight" class="textBoxNumeric" onkeypress="return restrictInput(this, event, integerOnly);" disabled="disabled" />

                        </td>

                        <td class="Heading">Final Dest.</td>
                        <td>
                            <div style="width: 142px">
                                <select id="RCBFinalDestination" class="NormalDropDown" disabled="disabled">
                                </select>


                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td class="Heading" style="text-align: left; width: 100px">
                            <input type="checkbox" id="ChkOwnVehicle" disabled="disabled" />
                            Own Vehicle
                        </td>
                        <td colspan="5">&nbsp;</td>
                    </tr>


                    <tr>
                        <td colspan="6" align="center" style="padding-left: 10px;">
                            <input type="button" id="BtnAdd" value="Add" style="float: right" class="btn" disabled="disabled" />

                        </td>

                    </tr>
                    <tr>
                        <td colspan="6">

                            <div class="CSSTableGenerator">
                                <table id="TblCartonDet" width="100%">
                                    <tr>


                                        <td style="text-align: left;">
                                            <label class="tdlblhead">Inv No.</label>
                                        </td>
                                        <td>
                                            <label class="tdlblhead">Type</label></td>
                                        <td style="text-align: left;">
                                            <label class="tdlblhead">Description</label></td>
                                        <td>
                                            <label class="tdlblhead">Length</label></td>
                                        <td>
                                            <label class="tdlblhead">Width</label></td>
                                        <td>
                                            <label class="tdlblhead">Height</label></td>
                                        <td style="text-align: center">
                                            <label style="text-align: center" class="tdlblhead">UOM</label></td>
                                        <td>
                                            <label class="tdlblhead">Ctns</label></td>
                                        <td>
                                            <label class="tdlblhead">Vol Weight <span style="color: red">*</span></label></td>
                                        <td>
                                            <label class="tdlblhead">Gross Weight <span style="color: red">*</span></label></td>
                                        <td>
                                            <label class="tdlblhead">Net Weight</label></td>
                                        <td>
                                            <label class="tdlblhead">Net Net Weight</label></td>

                                        <td>
                                            <label class="tdlblhead">Action</label></td>

                                    </tr>
                                    <tr style="border-bottom: 0px" class="trtext">
                                        <td align="left">
                                            <select id="DDLInvNo" class="NormalDropDown" disabled="disabled"></select></td>
                                        <td>
                                            <input type="text" id="TxtType" class="tdSmalltextBox" disabled="disabled" /></td>
                                        <td>
                                            <select id="DDLDesc" class="NormalDropDown" disabled="disabled"></select></td>
                                        <td align="left">
                                            <input type="text" id="TxtLength" class="tdSmalltextBox" value="0" onchange="GetVolWeight();" disabled="disabled" /></td>
                                        <td>
                                            <input type="text" id="TxtWidth" class="tdSmalltextBox" value="0" onchange="GetVolWeight();" disabled="disabled" /></td>
                                        <td>
                                            <input type="text" id="TxtHeight" class="tdSmalltextBox" value="0" onchange="GetVolWeight();" disabled="disabled" /></td>
                                        <td>
                                            <input type="text" id="TxtUOM" class="tdSmalltextBox" value="CMS" disabled="disabled" style="text-align: center" /></td>
                                        <td>
                                            <input type="text" id="TxtCartons" class="tdSmalltextBox" value="0" onchange="GetVolWeight();" disabled="disabled" /></td>
                                        <td>
                                            <input type="text" id="TxtVolWeight" class="tdSmalltextBox" value="0" onchange="GetVolWeight();" disabled="disabled" /></td>
                                        <td>
                                            <input type="text" id="TxtGWeight" class="tdSmalltextBox" value="0" disabled="disabled" /></td>
                                        <td>
                                            <input type="text" id="TxtNetWeight" class="tdSmalltextBox" value="0" disabled="disabled" /></td>
                                        <td>
                                            <input type="text" id="TxtNetNetWeight" class="tdSmalltextBox" value="0" disabled="disabled" /></td>
                                        <td></td>
                                    </tr>
                                    <tr style="background-color: #C9E1E6;">
                                        <td colspan="13" align="left"></td>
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

        <div id="FYdialog" style="display:none">
            Are you sure to delete ?
        </div>
    </div>
</asp:Content>

