<%@ Page Language="C#" AutoEventWireup="true" Inherits="Production_New_View_Palla_ProductionPallaEntryOrder" CodeFile="ProductionPallaEntryOrder.aspx.cs" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="/css/CommonProduction/PaallaProdEntery.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-1.7.2.js"></script>
    <script src="/JS/CommonProduEntry/Palla_JS/ProductuonPallaEntryOrder-4.2.js"></script>
    <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/Date.js"></script>

    <link rel="stylesheet" href="/JS/jqwidgets/styles/jqx.base.css" type="text/css" />
    <script type="text/javascript" src="/JS/scripts/jquery-1.11.1.min.js"></script>

    <script type="text/javascript" src="/JS/jqwidgets/jqxcore.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxdata.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxbuttons.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxscrollbar.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxlistbox.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxcombobox.js"></script>

    <script src="/JS/CommnUserControl/CommonControl-1.0.js"></script>

    <style>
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
                width: 145px;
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
    </style>
</head>
<body>
    <form id="form1" runat="server" method="post">
        <input id="HSelectMultiRequiredfor" type="hidden" />
        <input id="HMultiRequiredfor" type="hidden" />
        <input type="hidden" id="Hdept_id" />
        <input type="hidden" id="Hedit" />
        <input type="hidden" id="HDept" />
        <input type="hidden" id="HDate" />
        <input type="hidden" id="HStyleID" />
        <input type="hidden" id="HPremises" />
        <input type="hidden" id="HKeyNo" />
        <input type="hidden" id="HStyleName" />
        <input type="hidden" id="HProcessName" />
        <input type="hidden" id="HBuyer" />
        <input type="hidden" id="HJobber" />
        <input type="hidden" id="HchallanNo" />
        <input type="hidden" id="HCompcode" />
        <input type="hidden" id="HEdpNumber" />
        <input type="hidden" id="HtextRate" />
        <input type="hidden" id="HLoginname" />
        <input type="hidden" id="HPrint" />
        <input type="hidden" id="HOrderType" />
        <input type="hidden" id="HSizeType" />
        <input type="hidden" id="HProcessType" />

        <input type="hidden" id="HReceived" />
        <input type="hidden" id="HSpecialPer" />

        <div id="DVProdDetail">
            <style scoped>
                .ui-jqgrid .ui-jqgrid-htable th div {
                    height: 51px !important;
                }
            </style>
            <table style="width: 945px; padding-left: 9px;">

                <tr id="hideChallanno">
                    <td class="Name" style="width: 180px;">Challan Number</td>
                    <td style="width: 256px;">
                        <label id="lblGenchallaneno" style="color: #09F; font-size: 14px;"></label>
                    </td>
                    <td class="Name">Date</td>
                    <td style="width: 200px;">
                        <label id="lblDate" style="color: #09F; display: none"></label>
                        <select id="DDLChallanDate" class="DropDown">
                        </select>
                    </td>
                    <td class="Name" style="width: 69px">
                        <label id="LblAddEdit" style="display: none"></label>
                    </td>
                    <%--<td style="width: 83px;">
                       
                    </td>--%>
                    <td colspan="2" style="width: 146px; white-space: nowrap" align="right">
                        <input type="button" id="BrnPtint" value="Print" class="btnCssPage" style="display: none" />
                        <input type="button" id="btnSaveRateCheck" value="Save" class="btnCssPage" />

                    </td>
                </tr>
                
                <tr>

                    <td class="Name">Buyer</td>
                    <td>
                        <label id="lblBuyer" style="font-family: Calibri; font-size: 13px;"></label>
                    </td>
                    <td class="Name">Style</td>
                    <td>
                        <label id="lblStyle" style="font-family: Calibri; font-size: 13px;"></label>
                    </td>
                    <td class="Name">Key Number</td>
                    <td colspan="2">
                        <label id="lblKeynumber" style="font-family: Calibri; font-size: 13px;"></label>
                    </td>
                </tr>

                <tr>
                    <td class="Name" style="width: 176px;">Jobber
                    </td>
                    <td style="width: 400px" colspan="3">
                        <div class="select-editable" style="width: 400px">
                            <select id="DDlJobber" style="width: 400px"></select>
                        </div>
                    </td>
                    <td class="Name">Delivery Date</td>
                    <td colspan="2">
                        <label id="lblDeliveryDate" style="font-family: Calibri; font-size: 13px;"></label>
                    </td>

                </tr>
                <tr>
                    <td colspan="2" style="text-align: right; padding-right: 30px;">
                        <label id="lblJobberAddress" style="font-size: 10px;"></label>
                    </td>
                    <td class="Name" style="width: 162px">Alias Name</td>
                    <td style="width: 356px;">
                        <label id="lblAliasName" style="font-size: 11px;"></label>
                    </td>
                    <td class="Name">Floor</td>
                    <td colspan="2">
                        <select id="ddlFloor"></select>
                    </td>
                </tr>


                <tr>
                    <td>
                        <div class="select" id="DvMisc">
                            <span class="arr"></span>
                            <select id="DDLGSTChallanHead" title="Select GST HEAD" disabled="disabled">
                            </select>
                        </div>

                    </td>

                    <td>
                        <input id="txtBillHeadValue" class="TxtRemarks" type="text" style="border: 1px solid #1F96B6;" /></td>

                    <td class="Name" style="width: 190px;">Garment Value (Approx)</td>
                    <td>
                        <%--    <input id="txtApproxRate" class="TxtRemarks" onkeypress="return RestrictAndFocus(1,1,this, event, integerOnly);" type="text" style="text-align: right;width: 50px;border: 1px solid #1F96B6; " />
                        <input id="ApproxValue" class="TxtRemarks" onkeypress="return RestrictAndFocus(1,1,this, event, integerOnly);" type="text" style="text-align: right;border: 1px solid #1F96B6; " />--%>
                        <input id="txtApproxRate" class="TxtRemarks" onkeypress="return RestrictAndFocus(1,1,this, event, integerOnly);" onblur="cal_GarmentValue()" type="text" style="text-align: right; width: 50px; border: 1px solid #1F96B6;" />
                        <input id="ApproxValue" class="TxtRemarks" onkeypress="return RestrictAndFocus(1,1,this, event, integerOnly);" type="text" readonly="readonly" style="text-align: right; border: 1px solid #1F96B6;" />

                    </td>
                    <td class="Name" style="width: 162px">
                        <label id="lblEmbTypeTxt" class="embType">Emb Type</label></td>
                    <td colspan="2">
                        <label id="lblEmbType" style="font-family: Calibri; font-size: 13px;" class="embType"></label>
                    </td>
                </tr>

                <tr>
                    <td class="Name">TaxInvoice /JobWork</td>
                    <td>
                        <select id="ddlReq_TaxInvoice" class="DropDown">
                            <option value="N">No</option>
                            <option value="Y">Tax Invoice</option>
                            <option value="J">Job Work</option>
                        </select>
                    </td>
                    <td class="Name">Remarks</td>
                    <td class="auto-style2">
                        <textarea id="txtareaREmark" style="border: 1px solid #1F96B6; width: 193px; height: 24px; resize: none"></textarea></td>
                    <td class="Name">
                        <label class="MRequired">Process to be Done</label>
                    </td>
                    <td style="border: 1px solid; border-color: red;" colspan="2">
                        <div id="dvProcessFor" class="MRequired" style="float: left;"></div>
                    </td>
                </tr>

            </table>
            <table style="margin-top: 0px;">
                <tr>
                    <td colspan="5">

                        <table>
                            <tr>
                                <td class="auto-style1">
                                    <table id="BindGridPallaOrder"></table>
                                    <div id="Pagging"></div>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>

        </div>
        <div id="PopupAwingJobWorkCost" style="display: none">
            <table style="width: 256px; height: 105px; margin-top: -6px;">
                <tr>
                    <td>
                        <label class="Jobcost">Work Type:</label></td>
                    <td>
                        <select id="DllJobwork" style="width: 118px; border: 1px solid #808080;">
                            <option value="Job Work">Job Work</option>
                        </select>
                    </td>
                </tr>
                <tr>
                    <td>
                        <label class="Jobcost">Cost Type: </label>
                    </td>
                    <td>
                        <select id="Dllcosttype" style="width: 118px; border: 1px solid #808080;">
                            <option value="Approx">Approx</option>
                            <option value="Fixed">Fixed</option>
                            <option value="No Billing">No Billing</option>
                        </select>
                    </td>
                </tr>
                <tr>
                    <td>
                        <label class="Jobcost">Job Work Cost </label>
                    </td>
                    <td>
                        <%-- onkeypress="return restrictInput(this, event, integerOnly);"--%>
                        <input type="text" id="txtCost" value="0" style="border: 1px solid #808080; width: 60px; text-align: right" onfocus="this.select();" />
                        <input type="hidden" id="HtxtoldCost" />
                    </td>
                </tr>

                <tr>
                    <td>
                        <label class="Jobcost">HSN CODE </label>
                    </td>
                    <td>
                        <%-- onkeypress="return restrictInput(this, event, integerOnly);"--%>
                        <input type="text" id="txtHSNCODE" value="0" style="border: 1px solid #808080; width: 60px; text-align: right" onfocus="this.select();" />
                    </td>
                </tr>

                <%--      <tr>
                    <td>
                        <label class="Jobcost">Garment value </label>
                    </td>
                    <td>
                        <input type="text" id="txtGarmentValue" value="0" style="border: 1px solid #808080; width: 60px; text-align: right" onfocus="this.select();" />
                    </td>
                </tr>--%>
                <tr>
                    <td></td>
                    <td>
                        <input type="button" id="BtnSaveRate" value="Save" class="btnCssPage" />
                        <input type="button" style="width: 60px;" id="BtnCancelRate" value="Cancel" class="btnCssPage" />
                    </td>
                </tr>
            </table>
        </div>

        <div id="confirm-message-dialog" title="Warning">
            <p id="confirm-message-dialog-message"></p>
        </div>

        <div id="grd_ProductionAvg" style="display: none">

            <div style="width: 500px; padding-bottom: 5px;">
                <label>Production Avg. (After PP)</label>
                <input type="button" id="btnFinalSave" value="Save & Exit" onclick="return validatePP()" class="FinalSave" />
            </div>
            <table id="grdProductionAvg">
            </table>
            <div id="ProPagging"></div>
        </div>
        <div id="DivBindGridProdIssue" style="display: none">
            <table id="BindGridProdIssue"></table>
            <div id="ChekPagging"></div>
        </div>

        <div id="dialog" title="Confirmation Required" style="display: none; font-size: 12px;">
        </div>

    </form>
</body>
</html>
