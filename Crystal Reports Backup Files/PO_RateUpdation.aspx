<%@ Page Language="C#" AutoEventWireup="true" Inherits="Purchase_Update_FabricFlow_And_DeliveryUpdation_PO_RateUpdation" Codebehind="PO_RateUpdation.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script src="/JS/CommnUserControl/jquery-1.7.2.js"></script>
    <script src="/JS/PO_Rate_Updation_JS/PO_Rate_Updation_js.js"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js"></script>
    <script src="/JS/CommnUserControl/grid.locale-en.js"></script>
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />
    <style type="text/css">
        .ui-jqgrid .ui-jqgrid-htable th div {
            height: auto;
        }
        .ui-th-column, .ui-jqgrid .ui-jqgrid-htable th.ui-th-column{
            text-align:left;
        }
        #jqgh_GrdPorateUpdation_Rate ,#jqgh_GrdPorateUpdation_ordered_qty{
            text-align:right;
        }
    </style>

</head>
<body>
    <form id="form1" runat="server">
        <div>
            <input type="hidden" id="HDP_Date" />
            <input type="hidden" id="HCompcode" />
            <input type="hidden" id="HUID" />
            <input type="hidden" id="HBuyer" />
            <input type="hidden" id="HStyle" />
            <input type="hidden" id="HProcess" />
            <input type="hidden" id="HKey_No" />
            <input type="hidden" id="HMatType" />
            <table style="width:10%">
                <tr>
                    <td style="text-align:left;font-family:Calibri;font-size:20px;font-weight:bold">
                    <label id="LblHeader">
                          Fabric Rate & Delivery Details</label>
                    </td>
                </tr>

                <tr>
                    <td>
                        <table id="GrdPorateUpdation"></table>
                    </td>
                </tr>
            </table>




        </div>

        <div id="DialogRemark" style="border:1px solid #7f9db9;border-top:none;display:none">
            <label id="LblRemark" style="font-family: cursive; font-size: 11px;"></label>
        </div>
    </form>
</body>
</html>
