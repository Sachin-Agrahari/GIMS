<%@ Page Language="C#" AutoEventWireup="true" Inherits="Production_New_View_Palla_ProductionPallaEntryReceived" CodeFile="ProductionPallaEntryReceived.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <link href="/css/CommonProduction/PaallaProdEntery.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-1.7.2.js"></script>
    <script src="/JS/CommonProduEntry/Palla_JS/ProductuonPallaEntryReceived-2.9.js"></script>
    <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />

    <link href="/JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/igCombo/modernizr-2.8.3.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.core.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.lob.js" type="text/javascript"></script>

    <style>
        .ui-datepicker {
            width: 14em !important;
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
                <tr id="hideChallanno">
                    <td class="Name">Challan Number</td>
                    <td>
                        <label id="lblGenchallaneno" style="color: #09F"></label>
                    </td>
                    <td class="Name">Date</td>
                    <td>
                        <label id="lblDate" style="color: #09F; display: none"></label>
                        <select id="DDLChallanDate" class="DropDown">
                        </select>
                    </td>
                    <td class="Name">
                        <label class="Company">Company</label>

                    </td>
                    <td class="Name">
                        <span class="Company">
                            <input type="text" id="DDLCompany" />
                        </span></td>
                    <td>
                        <label id="LblAddEdit" style="display: none"></label>
                        <input type="button" id="btnSaveRateCheck" value="Save" class="btnCssPage" style="float: right;" />
                    </td>
                </tr>
                <tr>
                    <td class="Name">Jobber
                    </td>
                    <td colspan="3">
                        <div class="select-editable" style="width: 400px">
                            <select id="DDlJobber" style="width: 400px"></select>
                        </div>
                    </td>
                    <%-- <td class="Name" style="width: 162px"></td>
                    <td style="width: 356px;">
                  
                    </td>--%>
                    <td class="Name">Delivery Date</td>

                    <td colspan="2">
                        <label id="lblDeliveryDate" style="font-family: Calibri; font-size: 13px;"></label>
                    </td>
                </tr>
                <tr>
                    <td class="Name">Alias Name</td>
                    <td colspan="3">
                        <label id="lblAliasName" style="font-size: 11px;"></label>
                    </td>
                    <%--        <td class="Name" style="width: 162px">&nbsp;</td>
                    <td style="width: 356px;">
                        &nbsp;</td>--%>
                    <td class="Name">Floor</td>

                    <td colspan="2">
                        <select id="ddlFloor"></select>

                    </td>
                </tr>
                <tr>
                    <td class="Name">Buyer</td>
                    <td>
                        <label id="lblBuyer" style="font-family: Calibri; font-size: 13px;"></label>
                    </td>
                    <td class="Name">Style/KeyNo</td>
                    <td>
                        <label id="lblStyle" style="font-family: Calibri; font-size: 13px;"></label>
                        / 
                        <label id="lblKeynumber" style="font-family: Calibri; font-size: 13px;"></label>
                    </td>
                    <td class="Name">
                        <label id="lblEmbTypeTxt" style="display: none">Emb Type</label></td>

                    <td colspan="2">
                        <label id="lblEmbType" style="font-family: Calibri; font-size: 13px;"></label>
                    </td>

                </tr>

                <tr>
                    <td class="Name">Enter Remark&nbsp;</td>
                    <td class="auto-style2">
                        <textarea id="txtareaREmark" style="border: 1px solid #1F96B6; resize: none; width: 200px; height: 35px" rows="5"></textarea>
                    </td>
                    <td class="Name">Invoice No </td>
                    <td>
                        <input type="text" id="txtinvcno" style="border: 1px solid #1F96B6; resize: none; width: 150px;" />
                    </td>
                    <td class="Name">Invoice Date</td>

                    <td colspan="2">
                        <input type="text" id="txtinvcdate" style="border: 1px solid #1F96B6; resize: none; width: 100px;" /></td>
                </tr>

            </table>
            <table style="margin-top: 0px;">
                <tr>
                    <td colspan="5">

                        <table>
                            <tr>
                                <td>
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
                <%--  <tr>
                    <td class="Jobcost" style="color: #09F" colspan="2">Sewing Job Work Cost
                        <hr />
                    </td>
                </tr>--%>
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
                        <%--onkeypress="return restrictInput(this, event, integerOnly);"--%>
                        <input type="text" id="txtCost" value="0" style="border: 1px solid #808080; width: 60px; text-align: right" onfocus="this.select();" />
                        <input type="hidden" id="HtxtoldCost" />
                    </td>
                </tr>
                <tr>
                    <td></td>
                    <td>
                        <input type="button" id="BtnSaveRate" value="Save" class="btnCssPage" />
                        <input type="button" style="width: 60px;" id="BtnCancelRate" value="Cancel" class="btnCssPage" />
                    </td>
                </tr>
            </table>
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

    </form>
</body>
</html>
