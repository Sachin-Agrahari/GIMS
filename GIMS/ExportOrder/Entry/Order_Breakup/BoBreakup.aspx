<%@ Page Language="C#" AutoEventWireup="true" Inherits="ExportOrder_Entry_OrderBreakup_BoBreakup" Codebehind="BoBreakup.aspx.cs" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <title></title>

    <script src="../../../JS/CommnUserControl/jquery-1.7.2.js"></script>
    <link href="../../../JS/jqwidgets/styles/jqx.base.css" rel="stylesheet" />
    <script type="text/javascript" src="/JS/jqwidgets/jqxcore.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxdata.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxbuttons.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxscrollbar.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxlistbox.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxcombobox.js"></script>
    <script src="/JS/OrderBreakup_js/BoBreakup-1.2.js"></script>
    <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>
    <link href="/css/Orderbreakup/OrderBreakupNormal-1.0.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/Date.js"></script>

    <script src="../../../JS/API/Colour_Js-1.0.js"></script>
    <script src="../../../JS/API/Print_Js-1.0.js"></script>

    <style type="text/css">
        .Col1HeadValue {
            width: 220px;
        }

        #GrdMainOrderBreakup tr {
            cursor: pointer !important;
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
    </style>
</head>
<body>
    <form id="form1" runat="server">

        <input type="hidden" id="HCompcode" />
        <input type="hidden" id="BoBreak_ID" />
        <input type="hidden" id="HEdp_Number" />

        <input type="hidden" id="HSTATUS" />
        <input type="hidden" id="HFIRST_MODE" />
        <input type="hidden" id="Hord_rate" />

        <input type="hidden" id="HKey_Number" />
        <input type="hidden" id="HStyleId" />
        <input type="hidden" id="HStyle_Category" />
        <input type="hidden" id="HPCDDays" />
        <input type="hidden" id="HCheckHoliday" />
        <input type="hidden" id="HStyleType" />
        <input type="hidden" id="HBuyerMaxRate" />
        <input type="hidden" id="HProdQty" />
        <input type="hidden" id="HActQuantity" />
        <input type="hidden" id="HSelectedRow" />
        <input type="hidden" id="HMaxEDPNo" />
        <input type="hidden" id="HCompany" />
        <input type="hidden" id="HFactory" />
        <input type="hidden" id="HUsername" />
        <input type="hidden" id="HCompname" />
        <input type="hidden" id="HBuyerId" />
        <input type="hidden" id="HDel_term" />
        <input type="hidden" id="HLoseFlag" value="0" />
        <input type="hidden" id="HMinExfactdate" />
        <input type="hidden" id="HEditPCD" />

        <div style="padding-left: 12px; width: 950px">

            <table style="width: 950px;">
                <tr>
                    <td style="font-size: smaller; text-align: Left; width: 85px"><b>Key#:-</b>
                        <label id="LblKey_number"></label>
                    </td>
                    <td style="font-size: smaller; text-align: Left; width: 150px"><b>Buyer:- </b>
                        <label id="LblBuyerName"></label>
                    </td>
                    <td style="font-size: smaller; text-align: Left; width: 140px"><b>Style:- </b>
                        <label id="LblStyle"></label>
                    </td>
                    <td style="font-size: smaller; text-align: Left; width: 145px; white-space: nowrap">
                        <b>Ord.Qty:-</b>
                        <input type="text" id="TxtorderQty" class="text_val" disabled="disabled" onkeypress="return restrictInput(this, event, integerOnly);">
                    </td>
                    <td style="font-size: smaller; text-align: Left; width: 65px"></td>
                    <td style="font-size: smaller; text-align: Left; width: 120px"></td>
                    <td style="font-size: smaller; text-align: right; width: 140px; white-space: nowrap">

                        <input type="button" id="BTNAddEDp" class="Button" value="Add EDP" title="Add new EDP" />
                        <input type="button" id="BtnFinalSave" class="Button" value="Final Save" title="Final Save" />
                    </td>
                </tr>
                <tr>
                    <td colspan="7">
                        <div style="width: 1048px;">
                            <table id="GrdMainOrderBreakup"></table>
                        </div>
                    </td>
                </tr>
                <tr>
                    <td colspan="7">
                        <section>
                            <%--hidden="hidden" class="TbLPanel --%>
                            <table border="1" cellpadding="0" cellspacing="0" style="border-collapse: collapse; border-color: #a6c9e2; width: 1053px;">
                                <tr>
                                    <td class="Col1Headtext">EDP# </td>
                                    <td class="Col1HeadValue">
                                        <label id="lblEdpNo"></label>
                                    </td>
                                    <td style="font-size: smaller; text-align: right" colspan="6">
                                        <input type="button" id="BtnDelete" value="Delete" class="Button" title="Delete selected EDP" />
                                        <input type="button" id="BtnCopy" value="Copy" class="Button" title="Copy of selected record" />
                                        <input type="button" id="BTNUpdate" value="Add" class="Button" title="Update record in above grid" />
                                    </td>
                                </tr>
                                <tr>
                                    <td class="Col1Headtext">EDP#/GroupEDP# </td>
                                    <td class="Col1HeadValue">
                                        <input type="text" id="TxtBreakEDPNo" style="width: 80px" disabled="disabled" class="text" />
                                        <input type="text" id="HBreakgroupNm" style="width: 80px" disabled="disabled" class="text" />
                                        <%-- <input type="hidden" id="HgroupNm" />--%>
                                    </td>
                                    <td class="Col2Headtext">ExFactoryDate <span style="color: Red; font-size: 10px">*</span> </td>
                                    <td class="Col2HeadValue" colspan="3">
                                        <input type="text" id="TxtExFactoryDate" class="textdate" disabled="disabled" readonly="readonly" tabindex="8">
                                    </td>
                                    <td class="Col3Headtext">1st Mode <span style="color: Red; font-size: 10px">*</span></td>
                                    <td class="Col3HeadValue">
                                        <select id="DDL_FirstMode" class="dropdown" disabled="disabled" tabindex="14">
                                            <option selected="selected" value="0">-Select-</option>
                                            <option value="1">Air</option>
                                            <option value="2">C&F Air</option>
                                            <option value="3">Sea</option>
                                            <option value="4">Air-Sea</option>
                                            <option value="5">Sea-Air</option>
                                            <option value="6">By Road</option>
                                            <option value="7">DMM</option>
                                            <option></option>
                                        </select>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="Col1Headtext">Po#/PoType/PO Date</td>
                                    <td style="font-size: smaller; text-align: Left">
                                        <input type="text" id="TxtPO_No" disabled="disabled" class="text" tabindex="1" />
                                        <select id="DDLPOType" class="S_DropDown" style="width: 67px; height: 25px; padding-bottom: 0px;">
                                            <option value="0">-Select- </option>
                                            <option value="Internet">Internet </option>
                                            <option value="Retail">Retail</option>
                                            <option value="Extraction">Extraction</option>
                                            <option value="Bulk">Bulk</option>
                                            <option value="Pre-Pack">Pre-Pack</option>

                                        </select>
                                        <input type="text" id="TxtPO_Date" class="textdate" disabled="disabled" style="width: 70px;" tabindex="9" />
                                    </td>
                                    <td class="Col2Headtext">ExCountry Date <span style="color: Red; font-size: 10px">*</span></td>
                                    <td class="Col2HeadValue" colspan="3">
                                        <input type="text" id="TxtExCountryDate" class="textdate" disabled="disabled" tabindex="9">
                                    </td>
                                    <td class="Col3Headtext">Status <span style="color: Red; font-size: 10px">*</span></td>
                                    <td class="Col3HeadValue">

                                        <select id="DDL_Status" class="dropdown" disabled="disabled" tabindex="17">
                                            <option value=" "></option>
                                            <option value="Un Shipped">Un Shipped</option>
                                            <option value="Partial">Partial</option>
                                            <%--      <option value="Job Recd">Job Recd</option>  selected="selected"
                                            <option value="Short Shipped">Short Shipped</option>--%>
                                        </select>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="Col1Headtext">Qty / Avg Rate <span style="color: Red; font-size: 10px">*</span></td>
                                    <td class="Col1HeadValue">
                                        <input type="text" id="TxtQty" class="text_val" style="width: 60px;" tabindex="10" onkeypress="return restrictInput(this, event, integerOnly);">
                                        <input type="text" id="TxtOrderPrice" class="text_val" style="width: 60px;"
                                            onkeypress="return restrictInput(this, event, integerOnly);" tabindex="13">
                                    </td>
                                    <td class="Col2Headtext">Buyer Delivery Date <span style="color: Red; font-size: 10px">*</span></td>
                                    <td class="Col2HeadValue" colspan="3">
                                        <input type="text" id="TxtBuyerDelDate" class="textdate" disabled="disabled">
                                    </td>
                                    <td class="Col3Headtext">Country</td>
                                    <td class="Col3Headtext">
                                        <select id="DDL_Country" class="dropdown"  name="D1" tabindex="2">
                                        </select></td>
                                </tr>
                                <tr>
                                    <td class="Col1Headtext"></td>
                                    <td style="font-size: smaller; text-align: Left">&nbsp;</td>
                                    <td class="Col2Headtext"></td>
                                    <td class="Col2HeadValue" colspan="3">&nbsp;</td>
                                    <td class="Col3Headtext"></td>
                                    <td class="Col3Headtext"></td>
                                </tr>
                                <tr>
                                    <td style="font-size: smaller; text-align: Left" colspan="8">
                                        <table border="1" cellpadding="0" cellspacing="0" style="border-collapse: collapse; border-color: #a6c9e2; width: 750px;">
                                            <tr style="text-align: center; font-weight: bold;">
                                                <td style="width: 114px; height: 23px;">
                                                    <label id="lblsize_type"></label>
                                                </td>
                                                <td>
                                                    <label id="lblS1">S1</label>
                                                </td>
                                                <td>
                                                    <label id="lblS2"></label>
                                                </td>
                                                <td>
                                                    <label id="lblS3"></label>
                                                </td>
                                                <td>
                                                    <label id="lblS4"></label>
                                                </td>
                                                <td>
                                                    <label id="lblS5"></label>
                                                </td>
                                                <td>
                                                    <label id="lblS6"></label>
                                                </td>
                                                <td>
                                                    <label id="lblS7"></label>
                                                </td>
                                                <td>
                                                    <label id="lblS8"></label>
                                                </td>
                                                <td>
                                                    <label id="lblS9"></label>
                                                </td>
                                                <td>
                                                    <label id="lblS10"></label>
                                                </td>
                                                <td>
                                                    <label id="lblS11"></label>
                                                </td>
                                                <td>
                                                    <label id="lblS12"></label>
                                                </td>
                                                <td>
                                                    <label id="lblS13"></label>
                                                </td>
                                                <td>
                                                    <label id="lblS14"></label>
                                                </td>
                                                <td>
                                                    <label id="lblS15"></label>
                                                </td>
                                            </tr>
                                            <tr style="text-align: center;">
                                                <td style="font-weight: bold;">Qty </td>
                                                <td>
                                                    <input id="txtS1" type="text" style="width: 35px; text-align: right;" onkeypress="return restrictInput(this, event, integerOnly);" />
                                                </td>
                                                <td>
                                                    <input id="txtS2" type="text" style="width: 35px; text-align: right;" onkeypress="return restrictInput(this, event, integerOnly);" />
                                                </td>
                                                <td>
                                                    <input id="txtS3" type="text" style="width: 35px; text-align: right;" onkeypress="return restrictInput(this, event, integerOnly);" />
                                                </td>
                                                <td>
                                                    <input id="txtS4" type="text" style="width: 35px; text-align: right;" onkeypress="return restrictInput(this, event, integerOnly);" />
                                                </td>
                                                <td>
                                                    <input id="txtS5" type="text" style="width: 35px; text-align: right;" onkeypress="return restrictInput(this, event, integerOnly);" />
                                                </td>
                                                <td>
                                                    <input id="txtS6" type="text" style="width: 35px; text-align: right;" onkeypress="return restrictInput(this, event, integerOnly);" />
                                                </td>
                                                <td>
                                                    <input id="txtS7" type="text" style="width: 35px; text-align: right;" onkeypress="return restrictInput(this, event, integerOnly);" />
                                                </td>
                                                <td>
                                                    <input id="txtS8" type="text" style="width: 35px; text-align: right;" onkeypress="return restrictInput(this, event, integerOnly);" />
                                                </td>
                                                <td>
                                                    <input id="txtS9" type="text" style="width: 35px; text-align: right;" onkeypress="return restrictInput(this, event, integerOnly);" />
                                                </td>
                                                <td>
                                                    <input id="txtS10" type="text" style="width: 35px; text-align: right;" onkeypress="return restrictInput(this, event, integerOnly);" />
                                                </td>
                                                <td>
                                                    <input id="txtS11" type="text" style="width: 35px; text-align: right;" onkeypress="return restrictInput(this, event, integerOnly);" />
                                                </td>
                                                <td>
                                                    <input id="txtS12" type="text" style="width: 35px; text-align: right;" onkeypress="return restrictInput(this, event, integerOnly);" />
                                                </td>
                                                <td>
                                                    <input id="txtS13" type="text" style="width: 35px; text-align: right;" onkeypress="return restrictInput(this, event, integerOnly);" />
                                                </td>
                                                <td>
                                                    <input id="txtS14" type="text" style="width: 35px; text-align: right;" onkeypress="return restrictInput(this, event, integerOnly);" />
                                                </td>
                                                <td>
                                                    <input id="txtS15" type="text" style="width: 35px; text-align: right;" onkeypress="return restrictInput(this, event, integerOnly);" />
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                            <br />
                        </section>
                    </td>
                </tr>
            </table>
            <div id="DVConfirm">
                <label id="Lblmsg" style="font-family: Calibri; font-size: 12px;"></label>

            </div>
        </div>

        <div id="DVStyleChange" style="display: none;">
            <table style="font-weight: bold;">
                <tr>
                    <td style="width: 180px; text-align: left;">Change Style
                    </td>
                    <td></td>
                </tr>
                <tr>
                    <td>
                        <div id='dv_SplitStyle1' class="splitStyle">
                        </div>
                        <div style="font-size: 12px; font-family: Verdana;" id="selectionlog"></div>
                    </td>
                    <td>
                        <select id="DDLSplitStyleType1" style="width: 80px; height: 27px;" title="Select  Style type">
                            <option value=""></option>
                            <option value="MISSY">MISSY</option>
                            <option value="MAMA">MAMA</option>
                            <option value="PETITE">PETITE</option>
                            <option value="TALL">TALL</option>
                            <option value="CURVY">CURVY</option>
                        </select>
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <input id="btnChangeStyle" type="button" class="Button" style="width: 100px; float: right;" value="Change Style" />
                    </td>
                </tr>
            </table>
        </div>

        <div id="wait">
            <div>
                <br />
                <br />

                <img src='/images/updateProgress.gif' alt="Wait" />
                <br />
                Please wait a moment..     
            </div>
        </div>


    </form>
</body>
</html>
