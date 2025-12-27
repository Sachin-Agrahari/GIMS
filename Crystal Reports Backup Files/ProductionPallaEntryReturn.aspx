<%@ Page Language="C#" AutoEventWireup="true" Inherits="Production_Palla_ProductionPallaEntryReturn" Codebehind="ProductionPallaEntryReturn.aspx.cs" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">

    <title></title>
    <link href="/css/CommonProduction/PaallaProdEntery.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-1.7.2.js"></script>
    <script src="/JS/CommonProduEntry/Palla_JS/ProductuonPallaEntryReturn-2.4.js"></script>
    <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />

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
                    <td class="Name" style="width: 256px;">Challan Number</td>
                    <td style="width: 211px;">
                        <label id="lblGenchallaneno" style="color: #09F"></label>
                    </td>
                    <td class="Name">Date</td>
                    <td style="width: 200px;">
               <%--         <label id="lblDate" style="color: #09F"></label>--%>
                          <label id="lblDate" style="color: #09F;display:none"></label>
                        <select id="DDLChallanDate" class="DropDown">                            
                        </select> 
                    </td>
        
                    <td  style="width: 200px" >
                          <label id="LblAddEdit" style="display: none"></label>
                        <input type="button" id="btnSaveRateCheck" value="Save" class="btnCssPage" style="float: right;" />
                        </td> 
                    <td>
                       
                         <input type="button" id="BtnPrint" value="Print" class="btnCssPage" style="float: right;" />
                    </td>
                </tr>
                <tr>
                    <td class="Name" style="width: 176px;">From Party
                    </td>
                    <td style="width: 200px">
                        <div class="select-editable">
                            <select id="DDlJobber" style="width: 200px"></select>
                        </div>
                    </td>
                    <td class="Name" style="width: 162px">To Party</td>
                    <td style="width: 356px;">
                        <div class="select-editable">
                            <select id="DDlToParty" style="width: 200px"></select>
                        </div>
                    </td>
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
                    <td class="Name">Enter Remark&nbsp;</td>
                    <td class="auto-style2">
                        <textarea id="txtareaREmark" style="border: 1px solid #1F96B6; resize: none; width: 200px; height: 35px" rows="5"></textarea>
                    </td>
                    <td class="Name" style="width: 162px">
                        Garment Value (Approx)                      
                    </td>
                    <td>
                        <input id="txtApproxRate" class="TxtRemarks" onkeypress="return RestrictAndFocus(1,1,this, event, integerOnly);" onblur="cal_GarmentValue()" type="text" style="text-align: right;width: 50px;border: 1px solid #1F96B6; " />
                        <input id="ApproxValue" class="TxtRemarks" onkeypress="return RestrictAndFocus(1,1,this, event, integerOnly);" type="text" readonly="readonly" style="text-align: right;border: 1px solid #1F96B6; " />
                    </td>
                    <td>
                        <select id="DDLGSTChallanHead" title="Select GST HEAD" disabled="disabled">
                        </select>
                    </td>
                    <td>
                        <input id="txtBillHeadValue" class="TxtRemarks" type="text" style="border: 1px solid #1F96B6; " />
                    </td>
                </tr>
                <tr>
                    <td class="Name">&nbsp;</td>
                    <td class="auto-style2">
                        &nbsp;</td>
                    <td class="Name" style="width: 162px">
                          <label id="lblEmbTypeTxt" style="display: none">Emb Type</label></td>
                    <td>
                         <label id="lblEmbType" style="font-family: Calibri; font-size: 13px; display: none"></label>
                    </td>
                    <td>&nbsp;</td>
                    <td>&nbsp;</td>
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

    </form>
</body>
</html>
