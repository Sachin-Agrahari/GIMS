<%@ Page Language="C#" AutoEventWireup="true" Inherits="ExportOrder_Entry_OrderBreakup" CodeBehind="OrderBreakup.aspx.cs" %>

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

    <script src="/JS/OrderBreakup_js/OrderBreakup-9.4.js"></script>
    <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>
    <link href="/css/Orderbreakup/OrderBreakupNormal-1.0.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/Date.js"></script>

    <script src="../../../JS/API/Colour_Js.js"></script>
    <script src="../../../JS/API/Print_Js-1.0.js"></script>


    <style type="text/css">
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
        <input type="hidden" id="HKey_Number" />
        <input type="hidden" id="HStyleId" />
        <input type="hidden" id="HStyle_Category" />
        <input type="hidden" id="HPCDDays" />
        <input type="hidden" id="HCheckHoliday" />
        <input type="hidden" id="HStyleType" />
        <input type="hidden" id="HBuyerMaxRate" />

        <input type="hidden" id="HProdQty" />
        <input type="hidden" id="HRCcount" />
        <input type="hidden" id="HRFcount" />
        <input type="hidden" id="HShipQty" />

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
        <input type="hidden" id="HBoBreakup" />
        <input type="hidden" id="HholdEnable" />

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
                    <td style="font-size: smaller; text-align: Left; width: 145px; white-space: nowrap"><b>PRICE :-</b>
                        <input type="text" id="TxtPRICE" class="text_val" onkeypress="return restrictInput(this, event, integerOnly);" />
                        <select id="DDLRateType" style="width: 65px; height: 24px; vertical-align: top;">
                            <option value="2" selected="selected">-Select-</option>
                            <option value="0">ACTUAL</option>
                            <option value="1">TBD</option>
                        </select>
                    </td>

                    <td style="font-size: smaller; text-align: Left; width: 65px"><b>Curr.:-</b>
                        <label id="LblCurrencyType"></label>
                    </td>
                    <td style="font-size: smaller; text-align: Left; width: 120px"><b>Ord.Qty:-</b>
                        <input type="text" id="TxtorderQty" class="text_val" onkeypress="return restrictInput(this, event, integerOnly);">
                        <label id="LblOrderType"></label>
                    </td>
                    <td style="font-size: smaller; text-align: right; width: 140px; white-space: nowrap">
                        <input type="button" id="BTNPreview" class="Button" value="Preview" title="Preview" />
                        <input type="button" id="BTNAddEDp" class="Button" value="Add EDP" title="Add new EDP" />
                        <input type="button" id="BtnFinalSave" class="Button" value="Final Save" title="Final Save" />
                    </td>
                </tr>
                <tr>
                    <td colspan="7">
                        <table id="GrdMainOrderBreakup"></table>
                    </td>
                </tr>
                <tr>
                    <td colspan="7">
                        <section>
                            <table class="TbLPanel" border="1" cellpadding="0" cellspacing="0" style="border-collapse: collapse; border-color: #a6c9e2" hidden="hidden">

                                <tr>
                                    <td style="font-size: smaller; text-align: right" colspan="6">
                                        <input type="button" id="BtnStyleSplit" value="Change Style" style="width: 100px;" onclick="OpenSplit()" class="Button" title="Change Style" />
                                        <input type="button" id="BtnDelete" value="Delete" class="Button" title="Delete selected EDP" />
                                        <input type="button" id="BtnCopy" value="Copy" class="Button" title="Copy of selected record" />
                                        <input type="button" id="BTNUpdate" value="Add" class="Button" title="Update record in above grid" />
                                    </td>
                                </tr>
                                <tr>
                                    <td class="Col1Headtext">EDP#/GroupEDP# </td>
                                    <td class="Col1HeadValue">
                                        <input type="text" id="TxtEDPNo" style="width: 80px" disabled="disabled" class="text" />
                                        <input type="text" id="HgroupNm" style="width: 80px" disabled="disabled" class="text" />
                                        <%-- <input type="hidden" id="HgroupNm" />--%>
                                    </td>
                                    <td class="Col2Headtext">ExFactoryDate <span style="color: Red; font-size: 10px">*</span> </td>
                                    <td class="Col2HeadValue">
                                        <input type="text" id="TxtExFactoryDate" class="textdate" disabled="disabled" readonly="readonly" tabindex="8">
                                    </td>
                                    <td class="Col3Headtext">1st Mode <span style="color: Red; font-size: 10px">*</span></td>
                                    <td class="Col3HeadValue">
                                        <select id="DDL_FirstMode" class="dropdown" disabled="disabled" style="width: 100px;" tabindex="14">
                                            <option selected="selected" value="0">-Select-</option>
                                            <option value="1">Air</option>
                                            <option value="2">C&F Air</option>
                                            <option value="3">Sea</option>
                                            <option value="4">Air-Sea</option>
                                            <option value="5">Sea-Air</option>
                                            <option value="6">By Road</option>
                                            <option value="7">DMM</option>
                                            <option value="8">FEDEX </option>
                                            <option value="9">FRANCHISE</option>
                                            <option value="10">AIR-DIRECT</option>
                                            <option value="11">AIR COLLECT</option>
                                            <option></option>
                                        </select>
                                        <select id="DDL_FirstModePayment" class="dropdown" disabled="disabled" style="width: 100px; float: right;"  tabindex="14">
                                            <option selected="selected" value="0">-Select-</option>
                                            <option value="OUR COST">OUR COST</option>
                                            <option value="MILL COST">MILL COST</option>
                                            <option value="BUYER COST">BUYER COST</option>  
                                        </select>
                                    </td>
                                    <td class="Col4Headtext" style="display: none">Partial/Shipped Qty </td>
                                    <td class="Col4Headtext" style="display: none;">
                                        <input type="text" id="TxtPShippedQty" disabled="disabled" class="text_val" />

                                    </td>

                                </tr>
                                <tr>
                                    <td class="Col1Headtext">Po#/PoType/PO Date</td>
                                    <td style="font-size: smaller; text-align: Left">
                                        <input type="text" id="TxtPO_No" disabled="disabled" class="text" tabindex="1" />
                                        <select id="DDLPOType" class="S_DropDown">
                                            <option value="">-Select- </option>
                                            <option value="Bulk">Bulk</option>
                                            <option value="Extraction">Extraction</option>
                                            <option value="ECOM">ECOM</option>
                                            <option value="Internet">Internet </option>
                                            <option value="Pre-Pack">Pre-Pack</option>
                                            <option value="Retail">Retail</option>
                                            <option value="Catalogue">Catalogue </option>
                                            <option value="Direct">Direct </option>
                                            <option value="Amazon">Amazon </option>
                                            <option value="Kohls">Kohls </option>
                                            <option value="EU">EU </option>
                                            <option value="Wholesale">Wholesale </option>
                                            <option value="Liverpool">Liverpool </option>
                                            <option value="O/Seas">O/Seas </option>
                                        </select>
                                        <input type="text" id="TxtPO_Date" class="textdate" disabled="disabled" tabindex="9" />
                                    </td>
                                    <td class="Col2Headtext">ExCountry/Actual Del. Date <span style="color: Red; font-size: 10px">*</span></td>
                                    <td class="Col2HeadValue">
                                        <input type="text" id="TxtExCountryDate" class="textdate" disabled="disabled" tabindex="9" />
                                        /
                                        <input type="text" id="TxtBuyerDelDate" class="textdate" disabled="disabled" />
                                    </td>
                                    <td class="Col3Headtext">1st Quantity <span style="color: Red; font-size: 10px">*</span></td>
                                    <td class="Col3HeadValue">
                                        <input type="text" id="TxtFQty" class="text_val" disabled="disabled" tabindex="15">
                                    </td>
                                    <td class="Col4Headtext" style="display: none">Costing Reference</td>
                                    <td class="Col4HeadValue" style="display: none">
                                        <input type="text" id="TxtCostRef" disabled="disabled" class="text">
                                    </td>
                                </tr>
                                <tr>
                                    <td class="Col1Headtext">Country <span style="color: Red; font-size: 10px">*</span></td>
                                    <td class="Col1HeadValue">
                                        <select id="DDL_Country" disabled="disabled" style="width:70px;"  tabindex="2"></select>
                                        
                                    </td>
                                    <td class="Col2Headtext">NDC Date <span style="color: Red; font-size: 10px">*</span></td>
                                    <td class="Col2HeadValue">
                                        <input type="text" id="TxtNDCDate" class="textdate" style="width: 80px;" />
                                    </td>
                                    <td class="Col3Headtext">Prod Premises <span style="color: Red; font-size: 10px">*</span></td>
                                    <td class="Col3HeadValue">
                                        <select id="DDL_Premises" class="dropdown" disabled="disabled" style="font-size: Small" tabindex="16">
                                        </select>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="Col1Headtext">Segments</td>
                                    <td class="Col1HeadValue">
                                       <select id="ddlActSegments" title="Select Segments">
                                            <option value="0">- Select - </option>
                                            <option value="Woven">Woven </option>
                                            <option value="Knitted">Knitted </option>
                                            <option value="Sweater">Sweater </option>
                                            <option value="Leather">Leather </option>
                                            <option value="Accessories">Accessories </option>
                                            <option value="Garments">Garments </option>
                                            <option value="Home Furnishing">Home Furnishing </option>
                                        </select></td>
                                    <td class="Col2Headtext">&nbsp;</td>
                                    <td class="Col2HeadValue">
                                        &nbsp;</td>
                                    <td class="Col3Headtext">Packing Type</td>
                                    <td class="Col3HeadValue">
                                           <select id="ddlPackingType" class="dropdown" title="Select Hanger Pack / Normal">
                                            <option value=""> </option>
                                            <option value="HANGER PACK">HANGER PACK</option>
                                            <option value="NORMAL">NORMAL</option>
                                        </select>

                                    </td>
                                </tr>
                                <tr>
                                    <td class="Col1Headtext">Fabric <span style="color: Red; font-size: 10px">*</span></td>
                                    <td style="font-size: smaller; text-align: Left">
                                        <select id="DDL_Fabric" disabled="disabled" class="dropdown" tabindex="3"></select>
                                    </td>
                                    <td class="Col2Headtext">PCD <span style="color: Red; font-size: 10px">*</span></td>
                                    <td class="Col2HeadValue">
                                        <input type="text" id="TxtPCDDate" class=" textdate" disabled="disabled">
                                    </td>

                                    <td class="Col3Headtext">Shipped Mode</td>
                                    <td class="Col3HeadValue">
                                        <select id="DDL_ShippedMode" disabled="disabled" class="dropdown">
                                            <option selected="selected" value="1"></option>
                                            <option value="2">C&F Air</option>
                                            <option value="3">Sea</option>
                                            <option value="4">Air-Sea</option>
                                            <option value="5">Sea-Air</option>
                                            <option value="6">By Road</option>
                                            <option value="7">DMM</option>
                                            <option value="8">FEDEX </option>
                                            <option value="9">FRANCHISE</option>
                                            <option value="10">AIR-DIRECT</option>
                                            <option value="11">AIR COLLECT</option>
                                        </select>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="Col1Headtext">Print</td>
                                    <td style="font-size: smaller; text-align: Left">
                                        <div id="DDL_Print"></div>

                                    </td>
                                    <td class="Col2Headtext">Qty <span style="color: Red; font-size: 10px">*</span></td>
                                    <td style="font-size: 12px; font-family: Calibri">

                                        <input type="text" id="TxtQty" disabled="disabled" class="text_val" tabindex="10" onkeypress="return restrictInput(this, event, integerOnly);">
                                        <%--  <input type="radio" id="rbl_Set_PopupPCS" name="rbl_Set_Popup" value="0" checked="checked"  /> PCS                                        
                                        <input type="radio" id="rbl_Set_PopupSet" name="rbl_Set_Popup" value="1" />  Set--%>
                                        <select id="DDL_Type" disabled="disabled" class=" S_DropDown" style="width: 45px">
                                        </select>
                                        <input type="text" id="TxtSetValue" class="text_val" value="1" hidden="hidden">

                                        <input type="hidden" id="HActSetVal" class="text_val" value="1">
                                    </td>

                                    <td class="Col3Headtext">Status <span style="color: Red; font-size: 10px">*</span></td>
                                    <td class="Col3HeadValue">

                                        <select id="DDL_Status" class="dropdown" disabled="disabled" tabindex="17">
                                            <option value=" " selected="selected"></option>
                                            <option value="Un Shipped">Un Shipped</option>
                                            <option value="Partial">Partial</option>
                                            <%-- <option value="Hold">Hold</option>--%>
                                           <%-- <option value="Cancelled">Cancelled</option>--%>
                                            <%--      <option value="Job Recd">Job Recd</option>
                                            <option value="Short Shipped">Short Shipped</option>--%>
                                        </select>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="Col1Headtext">Color</td>
                                    <td style="font-size: smaller; text-align: Left" class="auto-style1">
                                        <div id="DDL_Color"></div>
                                        <%--   <div class="select-editable" style="width: 120px; border-radius: 10px;">
                                            <select id="DDL_Color" disabled="disabled" class="dropdown" tabindex="5">
                                            </select>
                                            <input type="text" id="TxtColour" value="-Select-"
                                                onfocus="if(this.value.trim()=='-Select-') this.value='';"
                                                onblur="if(this.value.trim()=='') this.value='-Select-';" onclick="this.select();">
                                        </div>--%>
                                    </td>
                                    <td class="Col2Headtext">Extra % <span style="color: Red; font-size: 10px">*</span></td>
                                    <td class="Col2HeadValue">
                                        <input type="text" id="TxtExtra" disabled="disabled" class="text_val" maxlength="4" tabindex="11">
                                    </td>
                                    <td class="Col3Headtext">Previous Mode</td>
                                    <td class="Col3HeadValue">
                                        <select id="DDL_PMode" disabled="disabled" class="dropdown" tabindex="18">
                                            <option value="0">-Select-</option>
                                            <option value="1">Air</option>
                                            <option value="2">C&F Air</option>
                                            <option value="3">Sea</option>
                                            <option value="4">Air-Sea</option>
                                            <option value="5">Sea-Air</option>
                                            <option value="6">By Road</option>
                                            <option value="7">DMM</option>
                                        </select>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="Col1Headtext">Quality <span style="color: Red; font-size: 10px">*</span></td>
                                    <td style="font-size: smaller; text-align: Left">

                                        <select id="DDL_Quality" disabled="disabled" class="dropdown" tabindex="6">
                                            <option value="0">-Select-</option>
                                        </select>
                                    </td>
                                    <td class="Col2Headtext" style="width: 155px;">Order Price /To be Confirm <span style="color: Red; font-size: 10px">*</span></td>
                                    <td class="Col2HeadValue">
                                        <select id="DDLPriceType" class="S_DropDown" style="font-size: Small" disabled="disabled" tabindex="12">
                                            <option value="2" selected="selected">-Select-</option>
                                            <option value="0">ACTUAL</option>
                                            <option value="1">TBD</option>
                                        </select>
                                        <input type="text" id="TxtOrderPrice" class="text_val" disabled="disabled"
                                            onkeypress="return restrictInput(this, event, integerOnly);" tabindex="13">
                                        <label id="LblCurrency" style="font-family: Calibri; font-size: 11px; font-weight: bold"></label>
                                        <input type="text" id="txtRateConfirm_date" class="textdate" tabindex="9" title="To Be Confirm Date">
                                    </td>
                                    <td class="Col3Headtext">Dlv Terms</td>
                                    <td class="Col3HeadValue">
                                        <select id="DDL_DelTerms" class="dropdown" disabled="disabled" tabindex="19">
                                            <option value="0" selected="selected">-Select-</option>
                                            <option value="1">FOB</option>
                                            <option value="2">CIF</option>
                                            <option value="3">C&F</option>
                                            <option value="4">FCA</option>
                                        </select>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="Col1Headtext">Description <span style="color: Red; font-size: 10px">*</span></td>
                                    <td style="font-size: smaller; text-align: Left">
                                        <select id="DDL_Desc" disabled="disabled" class="dropdown" tabindex="7">
                                        </select>
                                    </td>
                                    <td class="Col2Headtext">Long Desc.</td>
                                    <td class="Col2HeadValue">
                                        <select id="LongDDL_Desc" disabled="disabled" class="dropdown" tabindex="7">
                                        </select></td>
                                    <td class="Col3Headtext">Store</td>
                                    <td class="Col3HeadValue">
                                        <select id="DDL_Store" disabled="disabled" class="dropdown" tabindex="20">
                                            <option value="0">-Select-</option>
                                        </select>

                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="6">
                                        <div id="Dv_EdpSize">
                                        </div>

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
