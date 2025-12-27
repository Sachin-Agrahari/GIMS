<%@ Page Language="C#" AutoEventWireup="true" Inherits="Production_New_View_Palla_ProductionPallaEntryDispatch" CodeFile="ProductionPallaEntryDispatch.aspx.cs" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <link href="/css/CommonProduction/PaallaProdEntery.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-1.7.2.js"></script>
    <script src="/JS/CommonProduEntry/Palla_JS/ProductuonPallaEntryDispatch-3.1.js"></script>
    <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />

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
          <input type="hidden" id="HSpecialPer" />

        <div id="DVProdDetail">

            <style scoped>
                .ui-jqgrid .ui-jqgrid-htable th div {
                    height: 51px !important;
                }
            </style>

            <table style="width: 945px; padding-left: 9px;">
                <tr id="hideChallanno" style="width: 176px;">
                    <td class="Name" style="width: 180px;">Challan Number</td>
                    <td style="width: 256px;">
                        <label id="lblGenchallaneno" style="color: #09F"></label>
                    </td>
                    <td class="Name">Date</td>
                    <td style="width: 200px;">
                        <%--<label id="lblDate" style="color: #09F"></label>--%>

                       <label id="lblDate" style="color: #09F; display: none"></label>
                        <select id="DDLChallanDate" class="DropDown">
                        </select>

                    </td>
                    <td class="Name"  colspan="2">
                        <label id="LblAddEdit" style="display: none"></label>
                   <%-- </td>
                    <td>--%>
                        <input type="button" id="btnSaveRateCheck" value="Save" class="btnCssPage" style="float: right;" />
                        <input type="button" id="BrnPtint" value="Print" class="btnCssPage" style="float: right; display: none" />
                    </td>
                </tr>
                <tr>
                    <td class="Name" style="width: 176px;">Jobber
                    </td>
                    <td colspan="3">
                        <%--<div class="select-editable">--%>
                        <select id="DDlJobber" style="width: 400px"></select>
                        <%--</div>--%>
                    </td>
                    <%--<td Style="width: 162px"></td>
                    <td style="width: 356px;">
                       
                    </td>--%>
                     <td class="Name">Ship To</td>
                    <td><select id="DDlShipToParty" style="width: 200px" name="D1"></select></td>
                
                </tr>
         
                <tr>
                    <td class="Name" style="width: 176px;">From Party</td>
                    <td colspan="3">
                        <select id="DDlFormParty" style="width: 400px"></select>
                    </td>
                    <%--<td class="Name" style="width: 162px">&nbsp;</td>
                    <td style="width: 356px;">&nbsp;</td>--%>
                       <td class="Name">Delivery Date</td>
                    <td>
                        <label id="lblDeliveryDate" style="font-family: Calibri; font-size: 13px;"></label>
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
                    <td>
                        <label id="lblKeynumber" style="font-family: Calibri; font-size: 13px;"></label>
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
                        <input id="txtBillHeadValue" class="TxtRemarks" type="text" /></td>

                    <td class="Name">Garment Value (Approx)</td>
                    <td>
                        <%--<input id="ApproxValue" class="TxtRemarks" onkeypress="return RestrictAndFocus(1,1,this, event, integerOnly);" type="text" style="text-align: right;" />--%>

                        <input id="txtApproxRate" class="TxtRemarks" onkeypress="return RestrictAndFocus(1,1,this, event, integerOnly);" onblur="cal_GarmentValue()" type="text" style="text-align: right;width: 50px;border: 1px solid #1F96B6; " />
                        <input id="ApproxValue" class="TxtRemarks" onkeypress="return RestrictAndFocus(1,1,this, event, integerOnly);" type="text" readonly="readonly" style="text-align: right;border: 1px solid #1F96B6;width: 70px; " />

                    </td>
                    <td class="Name">TaxInvoice /JobWork</td>
                    <td>
                        <select id="ddlReq_TaxInvoice">
                            <option value="N">No</option>
                            <option value="Y">Tax Invoice</option>
                            <option value="J">Job Work</option>
                        </select>
                    </td>
                </tr>
                <tr>
                    <td class="Name">Enter Remark&nbsp;</td>
                    <td class="auto-style2">
                        <textarea id="txtareaREmark" style="border: 1px solid #1F96B6; resize: none; width: 200px; height: 35px" rows="5"></textarea>
                    </td>
                    <td class="Name" style="width: 162px">
                        <label id="lblEmbTypeTxt" style="display: none">Emb Type</label>
                        HSN CODE
                    </td>
                    <td>
                        <label id="lblEmbType" style="font-family: Calibri; font-size: 13px; display: none"></label>
                         <input type="text" id="txtHSNCODE" value="0" style="border: 1px solid #808080; width: 60px; text-align: right" onfocus="this.select();" /> 
                    </td>
                    <td class="Name">GST</td>
                    <td>
                              <select id="ddlGSTPer" style="width: 100px;">
                                                <option value="0">0</option>
                                                <option value="5">5</option>
                                                <option value="12">12</option>
                                                <option value="18">18</option>
                                                <option value="28">28</option>
                                            </select>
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
    </form>
</body>
</html>
