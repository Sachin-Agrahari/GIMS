<%@ Page Language="C#" AutoEventWireup="true" Inherits="ExportOrder_Entry_Order_Breakup_Order_ClosingEntry" Codebehind="Order_ClosingEntry.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script src="../../../JS/CommnUserControl/jquery-1.7.2.js"></script>
    <script src="../../../JS/OrderBreakup_js/Order_Closing-1.8.js"></script>
    <script src="../../../JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="../../../JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <link href="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>
    <link href="../../../css/Orderbreakup/OrderBreakupNormal.css" rel="stylesheet" />
    <link href="../../../JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />
    <script src="../../../JS/CommnUserControl/Date.js"></script>
    <style>
        #jqgh_GrdMainOrderClosing_Qty, #jqgh_GrdMainOrderClosing_Shipped_Quantity, #jqgh_GrdMainOrderClosing_QC_Quantity, #jqgh_GrdMainOrderClosing_Curr_Rate, #jqgh_GrdMainOrderClosing_Ship_Rate {
            text-align: right !important;
        }
    </style>

</head>
<body>
    <form id="form1" runat="server">     
        <input type="hidden" id="HShortShip" />
        <input type="hidden" id="HStatusUpdation" />
        <input type="hidden" id="HCompcode" />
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

        <div style="padding-left: 12px; width: 950px">

            <table style="width: 950px;">
                <tr>
                    <td style="font-size: smaller; text-align: Left; width: 175px"><b>Key Number:-</b>
                        <label id="LblKey_number"></label>
                    </td>
                    <td style="font-size: smaller; text-align: Left; width: 175px"><b>Buyer:- </b>
                        <label id="LblBuyerName"></label>
                    </td>
                    <td style="font-size: smaller; text-align: Left; width: 250px"><b>Style:- </b>
                        <label id="LblStyle"></label>
                    </td>
                    <td style="font-size: smaller; text-align: Left; width: 100px"><b>Currency:-</b>
                        <label id="LblCurrencyType"></label>
                    </td>
                    <td style="font-size: smaller; text-align: Left; width: 200px"><b>Order Qty:-</b>
                        <label id="LblOrderQty"></label>
                        <label id="LblOrderType"></label>
                    </td>
                    <td style="font-size: smaller; text-align: right; width: 200px;">
                        <input type="button" id="BtnFinalSave" class="Button btnNew" value="Update" title="Update " />
                    </td>
                    <td></td>
                    <td></td>
                </tr>
                <tr>
                    <td colspan="6">
                        <table id="GrdMainOrderClosing"></table>
                    </td>
                </tr>

            </table>
            <div id="DVConfirm">
                <label id="Lblmsg" style="font-family: Calibri; font-size: 12px;"></label>

            </div>
        </div>

    </form>
</body>
</html>
