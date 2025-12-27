<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="SampleOrder_SampleChallanRec" Codebehind="SampleChallanRec.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <script src="../../JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>
    <script src="../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <link href="../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" type="text/css" />
    <script src="../../JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="../../JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <link href="../../JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" type="text/css" />
    <script src="../../JS/SampleOrder_Js/SampleChallanRec/SampleChallanRec-2.4.js" type="text/javascript"></script>
    <link href="../../css/SampleBuyerOrder/SampleBuyerOrder.css" rel="stylesheet" type="text/css" />
    <script src="../../JS/SampleOrder_Js/Permission_Js.js" type="text/javascript"></script>

    <style type="text/css">
        #TblReport td {
            padding-left: 3px;
            padding-right: 3px;
        }

        #TblReport th {
            padding-left: 3px;
            padding-right: 3px;
        }
    </style>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <input type="hidden" id="HDesignType" />
    <input type="hidden" id="HCompcode" />
    <input type="hidden" id="HIPAddress" />
    <input type="hidden" id="HLoginName" />
    <input type="hidden" id="HBoughtOwn" />
    <input type="hidden" id="HCountPageload" />
    <input type="hidden" id="HSelBuyer" />
    <input type="hidden" id="HSelBrand" />
    <input type="hidden" id="HSelStyle" />
    <input type="hidden" id="HSelMerchant" />
    <input type="hidden" id="HSelPartyId" />
    <input type="hidden" id="HCompanyId" />
    <input type="hidden" id="HWindowUserName" />
    <input type="hidden" id="HEditRight" value="0" />
    <input type="hidden" id="HSelIDs" value="0" />

    <table>
        <tr>

            <td style="width: 220px">
                <select class="dropdown-content" id="DDLHead">
                    <option value="0">BOUGHT SAMPLE </option>
                    <option value="1">DESIGN SAMPLE </option>
                    <option value="2">PRODUCTION STYLE  </option>
                    <option value="3" selected="selected">SAMPLE CHALLAN </option>
                </select>
                <%--    <label id="lblmainheading">SAMPLE PURCHASE DETAIL</label>--%>
                          
            </td>
            <td style="width: 50px;">
                <select class="DropDown" id="DDLStatus" style="width: 100px; height: 27px">
                    <option value="1" selected="selected">Pending</option>
                    <%--<option value="2">Returned</option>
                    <option value="3">Posted In Account</option>--%>
                </select>
            </td>
            <td style="width: 250px" align="left">
                <input id="txtSearch" type="text" placeholder="Search" />
                <span id="SpnDate">From Date :
                    <input type="text" id="TxtFDate" placeholder="From Date" class="textDate" style="width: 80px;" />
                    To :
                    <input type="text" id="TxtTDate" placeholder="To Date" class="textDate" style="width: 80px;" />
                </span>
            </td>
            <td style="width: 218px" align="right">
                <input type="button" id="BTnCrystalReport" value="Report" class="Button" style="border: 1px solid gray; height: 27px; display: none" />

                <%-- <input type="button" id="BtnReport" value="Report" class="Button" style="border: 1px solid gray; height: 27px; display: none" />--%>
                <input type="button" id="BtnView" value="View" class="Button" style="border: 1px solid gray; height: 27px;" />
                <input type="button" id="BtnGenerate" value="Generate" class="DisableButton" disabled="disabled" />
                <input type="button" id="BtnChallanRec" value="Save" class="DisableButton" disabled="disabled" />
            </td>
        </tr>
        <tr>
            <td colspan="7" align="center">
                <div id="DivMainGrd">
                    <table id="GrdSampleBuyerOrder"></table>
                    <div id="GrdSampleBuyerOrderpaging"></div>
                </div>


            </td>
        </tr>
    </table>
    <div id="DivaddSampleBuyer" style="display: none">
        <table style="width: 850px">
            <tr>
                <td class="Heading">Ref No :</td>
                <td class="Heading" style="padding-left: 1px !important">
                    <label id="LblRefNo" style="font-size: 14px;"></label>
                </td>
                <td></td>
                <td></td>
                <td>&nbsp;</td>
                <td>&nbsp;</td>
                <td></td>
                <td align="right" style="padding-right: 4px">
                    <input type="button" id="BtnSave" value="Save" class="Button" />


                </td>
            </tr>
            <tr>
                <td class="Heading" style="width: 60px">Buyer <span style="color: red; font-weight: bold; font-size: 11px">*</span></td>
                <td>
                    <div class="select-editable" style="width: 118px; border-radius: 3px;">
                        <input id="TxtBuyer" type="text" placeholder="-Select-" onclick="this.select();" style="position: absolute; z-index: 99999;" />
                        <select id="DDLBuyer" class="BDropDropDown" style="position: absolute; z-index: 9999;"></select>

                    </div>

                </td>
                <td class="Heading" style="width: 70px">Brand</td>
                <td>
                    <div class="select-editable" style="width: 118px; border-radius: 3px;">
                        <input id="TxtBrand" type="text" placeholder="-Select-" onclick="this.select();" style="position: absolute; z-index: 99999;" />
                        <select id="DDLBrand" class="BDropDropDown" style="position: absolute; z-index: 9999;"></select>

                    </div>
                </td>
                <td class="Heading" style="width: 95px">Style <span style="color: red; font-weight: bold; font-size: 11px">*</span></td>
                <td>
                    <input type="text" id="TxtNewStyle" class="Normaltext" onclick="this.select();" /></td>
                <td class="Heading" style="width: 70px">Desc. <span style="color: red; font-weight: bold; font-size: 11px">*</span></td>
                <td>
                    <div class="select-editable" style="width: 118px; border-radius: 3px;">
                        <input id="TxtDesc" type="text" placeholder="-Select-" onclick="this.select();" style="position: absolute; z-index: 99999;" />
                        <select id="DDLDesc" class="BDropDropDown" name="D1" style="position: absolute; z-index: 9999;"></select>

                    </div>

                </td>
            </tr>
            <tr>
                <td class="Heading">Size</td>
                <td>
                    <input type="text" id="TxtSize" class="Normaltext" onclick="this.select();" style="width: 60px !important" /></td>
                <td class="Heading">Price/Curr. <span style="color: red; font-weight: bold; font-size: 11px">*</span></td>
                <td>
                    <input type="text" id="TxtPrice" class="Numerictext" onclick="this.select();" onkeypress="return restrictInput(this, event, integerOnly);" />
                    <select id="DDLCurrency" class="BDropDown" name="DDLCurrency" style="width: 56px"></select>


                </td>
                <td class="Heading">Purchase Date <span style="color: red; font-weight: bold; font-size: 11px">*</span></td>
                <td>
                    <input type="text" id="TxtpurchaseDate" class="Datetext" onclick="this.select();" /></td>

                <td class="Heading">Purchased By <span style="color: red; font-weight: bold; font-size: 11px">*</span></td>
                <td>
                    <div class="select-editable" style="width: 118px; border-radius: 3px;">
                        <select id="DDLPurchasedBy" class="BDropDropDown" name="D2" style="position: absolute; z-index: 9800;">
                        </select>
                        <input id="TxtPurchasedBy" onclick="this.select();" placeholder="-Select-" type="text" style="position: absolute; z-index: 9900;" />
                    </div>
                </td>
            </tr>
            <tr>
                <td class="Heading">Fabric <span style="color: red; font-weight: bold; font-size: 11px">*</span></td>
                <td>
                    <div class="select-editable" style="width: 118px; border-radius: 3px;">
                        <select id="DDLFabric" class="BDropDropDown" style="position: absolute; z-index: 9800;"></select>
                        <input id="TxtFabric" type="text" placeholder="-Select-" onclick="this.select();" style="position: absolute; z-index: 9900;" />
                    </div>


                </td>
                <td class="Heading">Print</td>
                <td>
                    <div class="select-editable" style="width: 118px; border-radius: 3px;">
                        <select id="DDLPrint" class="BDropDropDown" style="position: absolute; z-index: 9800;"></select>
                        <input id="TxtPrint" type="text" placeholder="-Select-" onclick="this.select();" style="position: absolute; z-index: 9900;" />
                    </div>

                </td>
                <td class="Heading">Colour</td>
                <td>
                    <div class="select-editable" style="width: 118px; border-radius: 3px;">
                        <select id="DDLColour" class="BDropDropDown" style="position: absolute; z-index: 9800;"></select>
                        <input id="TxtColour" type="text" placeholder="-Select-" onclick="this.select();" style="position: absolute; z-index: 9900;" />
                    </div>
                </td>

                <td class="Heading">Quality</td>
                <td>
                    <div class="select-editable" style="width: 118px; border-radius: 3px;">
                        <input id="TxtQuality" type="text" placeholder="-Select-" onclick="this.select();" style="position: absolute; z-index: 9600;" />
                        <select id="DDLQuality" class="BDropDropDown" style="position: absolute; z-index: 9578;"></select>

                    </div>

                </td>
            </tr>
            <tr>
                <td class="Heading">Season</td>
                <td>
                    <input type="text" class="Normaltext" id="TxtSeason" style="text-transform: uppercase" /></td>
                <td></td>
                <td></td>
                <td></td>
                <td></td>
                <td></td>
                <td></td>
            </tr>
            <tr>
                <td class="Heading">Remarks</td>
                <td colspan="7">
                    <textarea id="TxtRemarks" cols="94" rows="3" style="resize: none; text-transform: uppercase" placeholder="Remarks"></textarea>
                </td>
            </tr>
            <tr>
                <td colspan="8" align="center">
                    <table>
                        <tr>

                            <td>

                                <div class="fileUpload btn btn-info" id="MainDiv1">
                                    <span>Upload</span>
                                    <input type="file" id="txtfileupload1" class="upload" style="width: 189px" accept=".png, .jpg, .jpeg,.pdf" onchange="UploadImag1(1,this);" />
                                </div>
                                <div id="DivPic1" style="border: 1px solid black; display: none" class="zoomin frame"></div>

                            </td>
                            <td>

                                <div class="fileUpload btn btn-info" id="MainDiv2">
                                    <span>Upload</span>
                                    <input type="file" id="txtfileupload2" class="upload" style="width: 189px" accept=".png, .jpg, .jpeg,.pdf" onchange="UploadImag1(2,this);" />
                                </div>
                                <div id="DivPic2" style="border: 1px solid black; display: none" class="zoomin frame"></div>
                            </td>
                            <td>

                                <div class="fileUpload btn btn-info" id="MainDiv3">
                                    <span>Upload</span>
                                    <input type="file" id="txtfileupload3" class="upload" style="width: 189px" accept=".png, .jpg, .jpeg,.pdf" onchange="UploadImag1(3,this);" />
                                </div>
                                <div id="DivPic3" style="border: 1px solid black; display: none" class="zoomin frame"></div>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>

    </div>
    <div id="DialogChallanGen" style="display: none">
        <table>
            <tr>
                <td class="Heading">Challlan# :</td>
                <td class="Heading">
                    <label id="LblChallanNo"></label>
                </td>

                <td class="Heading">Challlan Date :</td>
                <td class="Heading">
                    <label id="LblChallanDate" style="display:none;"></label>
                    <select id="DDlChallanDate"></select>
                </td>

            </tr>
            <tr>
                <td colspan="4">
                    <hr style="height: 1px; border: none; background-color: black" />
                </td>

            </tr>
            <tr>
                <td>
                    <span style="font-weight: bold; font-size: 12px;">Inv#</span>
                </td>
                <td>
                    <input type="text" id="TxtInvNO" class="textNormal" />
                </td>
                <td>
                    <span style="font-weight: bold; font-size: 12px;">Inv Date</span>
                </td>
                <td>
                    <input type="text" id="TxtInvDate" class="textDate" />
                </td>

            </tr>
            <tr>
                <td>
                    <span style="font-weight: bold; font-size: 12px;">Gate Entry#</span>

                </td>
                <td>
                    <input type="text" id="TxtGateEntryNo" class="textNormal" /></td>
                <td>
                    <span style="font-weight: bold; font-size: 12px;">Gate Entry Date</span>
                </td>
                <td>
                    <input type="text" id="TxtGateEntryDate" class="textDate" /></td>

            </tr>
            <tr>
                <td>
                    <span style="font-weight: bold; font-size: 12px;">Party Challan#</span>
                </td>
                <td>
                    <input type="text" id="TxtPartyChallanNo" class="textNormal" /></td>
                <td>
                    <span style="font-weight: bold; font-size: 12px;">Party Challan Date</span>
                </td>
                <td>
                    <input type="text" id="TxtPartyChallanDate" class="textDate" /></td>

            </tr>
            <%--            <tr>
                <td>  <span style="font-weight: bold; font-size: 12px;"> Tax Invoice</span></td>
                <td>
                    <select id="DDLTaxInvoice">
                        <option value="Y">Billable</option>
                        <option value="N">Non Billable</option>
                    </select>
                </td>
                <td style="font-weight: bold; font-size: 12px;">&nbsp;</td>
                <td>
                    &nbsp;</td>

            </tr>--%>
            <tr>
                <td>
                    <%--<span style="font-weight: bold; font-size: 12px;">Type</span>--%>

                </td>
                <td>
                    <%-- <select id="DDLTaxInvoice" class="DropDown" style="height: 25px;">
                        <option value="Y">Billable</option>
                        <option value="N">Non Billable</option>
                    </select>--%>
                </td>
                <td style="font-weight: bold; font-size: 12px;">Total</td>
                <td>
                    <input type="text" id="TxtTotal" class="textNumeric" disabled="disabled" />
                </td>

            </tr>
            <tr>
                <td></td>
                <td></td>
                <td style="font-weight: bold; font-size: 12px;">CGST</td>
                <td>
                    <input type="text" id="TxtCGST" class="textNumeric" value="0" disabled="disabled" />
                </td>

            </tr>
            <tr>
                <td></td>
                <td></td>
                <td style="font-weight: bold; font-size: 12px;">SGST</td>
                <td>
                    <input type="text" id="TxtSGST" class="textNumeric" value="0" disabled="disabled" />
                </td>

            </tr>
            <tr>
                <td></td>
                <td></td>
                <td style="font-weight: bold; font-size: 12px;">IGST</td>
                <td>
                    <input type="text" id="TxtIGST" class="textNumeric" value="0" disabled="disabled" />
                </td>

            </tr>
            <tr>
                <td></td>
                <%--<td style="font-weight: bold; font-size: 12px;text-align:right"> Other</td>--%>
                <td style="font-weight: bold; font-size: 12px;" align="right" colspan="2">Other Taxable Amt.
                    <select id="DDLTaxablePer" style="width: 40px;">
                    </select>
                </td>
                <td>
                    <input type="text" id="TxtOthtaxAmt" class="textNumeric" value="0" style="width: 52px" maxlength="5" />
                    <input type="text" id="TxttotalTaxableAmt" class="textNumeric" value="0" style="width: 52px;" disabled="disabled" />
                </td>

            </tr>
            <tr>
                <td></td>
                <td style="font-weight: bold; font-size: 12px; text-align: right">Other</td>
                <td style="font-weight: bold; font-size: 12px;">Non Taxable Amt.</td>
                <td>
                    <input type="text" id="TxtOthNonTaxableAmt" class="textNumeric" value="0" maxlength="5" />
                </td>

            </tr>
            <tr>
                <td></td>
                <td></td>
                <td style="font-weight: bold; font-size: 12px;">Round Off</td>
                <td>
                    <input type="text" id="TxtRoundOff" class="textNumeric" value="0" onkeypress="return restrictInput(this, event, NumberWithMinus);" maxlength="5" />
                </td>

            </tr>
            <tr>
                <td></td>
                <td></td>
                <td style="font-weight: bold; font-size: 12px;">Discount</td>
                <td>
                    <input type="text" id="TxtDiscount" class="textNumeric" value="0" onkeypress="return restrictInput(this, event, integerOnly);" maxlength="5" />
                </td>

            </tr>
            <tr>
                <td></td>
                <td></td>
                <td style="font-weight: bold; font-size: 12px;">Inv. Amt. </td>
                <td>
                    <input type="text" id="TxtInvAmt" class="textNumeric" value="0" disabled="disabled" />
                </td>

            </tr>
            <tr>
                <td colspan="4">
                    <textarea id="TxtRemark" cols="62" rows="4" style="resize: none; text-transform: uppercase" class="textRemarks" placeholder="Remarks"></textarea>
                </td>

            </tr>
            <tr>
                <td colspan="4" align="right">
                    <input type="button" id="BtnReportPrint" value="Print" class="Button" style="border: 1px solid gray; height: 27px;" />
                    <input type="button" id="BtnSaveNewChallan" value="Save" class="Button" />
                </td>
            </tr>
        </table>
    </div>
    <div id="DvDialogGST" style="display: none">
        <table>
            <tr>
                <td><span style="font-family: Calibri;font-weight: bold; font-size: 11px;">Type</span></td>
                <td>
                    <select id="DDLTaxInvoice" class="DropDown" style="height: 25px;">
                        <option value="Y">Billable</option>
                        <option value="N">Non Billable</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td style="font-family: Calibri; font-size: 11px; font-weight: bold">Total Bal. Qty.</td>

                <td>
                    <input type="text" id="TxtTotalBalQty" class="textNumeric" onkeypress="return restrictInput(this, event, integerOnly);" disabled="disabled" />
                </td>
            </tr>
            <tr>
                <td style="font-family: Calibri; font-size: 11px; font-weight: bold">Rate</td>

                <td>
                    <input type="text" id="TxtRate" class="textNumeric" onkeypress="return restrictInput(this, event, integerOnly);" maxlength="5" />
                </td>
            </tr>
            <tr>
                <td style="font-family: Calibri; font-size: 11px; font-weight: bold">Rec. Qty</td>

                <td>
                    <input type="text" id="TxtRecQty" class="textNumeric" onkeypress="return restrictInput(this, event, integerOnly);" />
                </td>
            </tr>
            <tr>
                <td style="font-family: Calibri; font-size: 11px; font-weight: bold">Total Value</td>

                <td>
                    <input type="text" id="TxtTotalValue" class="textNumeric" disabled="disabled" />
                </td>
            </tr>
            <tr>
                <td style="font-family: Calibri; font-size: 11px; font-weight: bold">GST %</td>

                <td>
                    <select id="DDLGSTPer" class="DropDown">
                        <option value="0">-Select-</option>
                    </select>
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
    <div id="DvConfirm" style="display: none">
        <label id="LblConfirmMsg"></label>
    </div>
    <div id="DvReport">
    </div>
</asp:Content>

