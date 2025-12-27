<%@ Page Language="C#" AutoEventWireup="true" Inherits="Production_New_View_Palla_ProductionPallaEntryReject" Codebehind="ProductionPallaEntryReject.aspx.cs" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">

    <title></title>

    <link href="/css/CommonProduction/PaallaProdEntery.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-1.7.2.js"></script>
    <script src="/JS/CommonProduEntry/Palla_JS/ProductuonPallaEntryReject-1.6.js"></script>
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
        <input type="hidden" id="HEdpno" />
        <input type="hidden" id="HBuyerID" />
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
                        <label id="lblGenchallaneno" style="color: #09F; font-size: 13px;"></label>
                    </td>
                    <td class="Name">Date</td>
                    <td style="width: 200px;">
                        <%--        <label id="lblDate" style="color: #09F; font-size: 13px;"></label>--%>
                        <label id="lblDate" style="color: #09F; display: none"></label>
                        <select id="DDLChallanDate" class="DropDown">
                        </select>
                    </td>
                    <td class="Name" style="width: 200px">
                        <label id="LblAddEdit" style="display: none"></label>
                    </td>
                    <td>
                        <input type="button" id="btnSaveRateCheck" value="Save" class="btnCssPage" style="float: right;" />

                    </td>
                </tr>
                <tr>
                    <td class="Name" style="width: 176px;">Jobber
                    </td>
                    <td style="width: 200px">
                        <div class="select-editable">
                            <select id="DDlJobber" style="width: 200px"></select>
                        </div>
                    </td>
                    <td class="Name" style="width: 162px">Alias Name</td>
                    <td style="width: 356px;">

                        <label id="lblAliasName" style="font-size: 11px;"></label>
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
                        <label id="lblEmbTypeTxt" style="display: none">Emb Type</label>
                    </td>
                    <td>
                        <label id="lblEmbType" style="font-family: Calibri; font-size: 13px; display: none"></label>
                    </td>
                    <td class="Name" style="width: 162px">Reject Type</td>
                    <td>
                        <select id="DDLRejectType" style="width: 118px; border: 1px solid #1F96B6; font-size: 10px;">
                            <option value="Complete Reject">Complete Reject</option>
                            <option value="Part Reject">Part Reject</option>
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
        <div id="PartRejectPopup" style="display: none">
            <table>
                <tr>
                    <td>
                        <input type="button" id="btnFinalSave" value="Save" class="btnCssPage" style="float: right;" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <table id="GridPartReject"></table>
                        s
                        <div id="paggingpart"></div>
                    </td>
                </tr>
            </table>
        </div>

    </form>
</body>
</html>
