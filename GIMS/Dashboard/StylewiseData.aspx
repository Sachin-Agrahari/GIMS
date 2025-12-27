<%@ Page Language="C#" AutoEventWireup="true" Inherits="Dashboard_StylewiseData" CodeFile="StylewiseData.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <meta charset="UTF-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <link rel="stylesheet" href="assets/css/bootstrap.css" />

    <script src="/JS/CommnUserControl/jquery-1.12.4.js"></script>
    <script src="/JS/CommnUserControl/jquery-1.7.2.js"></script>
    <%--    <script src="assets/js/jquery-2.2.4.min.js"></script>--%>
    <script src="/JS/BuyerPerformance/BuyerPerformance_new-1.3.js"></script>
    <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <%--    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />--%>
    <link href="assets/css/JqGrid.css" rel="stylesheet" />
    <link href="/css/BuyerPerformance/Buyer_Performance-1.1.css" rel="stylesheet" />

    <style>
        .MainDdl {
            width: 183px;
            height: 200px;
            /*overflow: auto;*/
            border-radius: 0px;
            border: 1px solid #6bbad7;
            font-size: 13px;
            font-family: Verdana;
            box-shadow: 0px 0px 0px #6bbad7;
            background-color: white;
            position: absolute;
            margin-top: -3px;
            /*z-index:1;*/
        }

        .ui-jqgrid tr.jqgrow td {
            white-space: normal !important;
        }

        .ui-jqgrid .ui-jqgrid-htable th div {
            overflow: hidden;
            position: relative;
            height: 40px;
            padding-top: 5px;
        }

        label.custom-select {
            position: relative;
            display: inline-block;
        }

        .custom-select select {
            border-style: solid;
            height: 22px;
            font-size: 13px;
            padding-top: 0px;
            border: 1px solid #a79f9f;
            transition: all 0.2s ease-in-out;
        }

        .custom-select .txtUnit {
            border-style: solid;
            height: 22px;
            font-size: 13px;
            padding-top: 0px;
            border: 1px solid #a79f9f;
            transition: all 0.2s ease-in-out;
        }

        .custom-select:after {
            content: "?";
            position: absolute;
            top: 0;
            right: 0;
            bottom: 0;
            font-size: 55%;
            line-height: 23px;
            padding: 0 5.5px;
            background: #3498db;
            color: white;
            pointer-events: none;
            -webkit-border-radius: 0 6px 6px 0;
            -moz-border-radius: 0 6px 6px 0;
            border-radius: 0 0px 0px 0;
        }

        .select-editable {
            position: relative;
            background-color: white;
            border: 1px solid #a79f9f;
            width: 120px;
            height: 27px;
        }

            .select-editable input {
                position: absolute;
                top: 0px;
                left: 0px;
                width: 103px;
                padding: 0px;
                font-size: 12px;
                border: none;
                height: 19px;
            }

                .select-editable select:focus, .select-editable input:focus {
                    outline: none;
                }

            .select-editable select {
                position: absolute;
                top: 0px;
                left: 0px;
                font-size: 12px;
                border: none;
                width: 120px;
                font-family: Calibri;
                margin: 0;
                height: 25px;
            }

        table {
            border-spacing: 0;
            border-collapse: collapse;
        }


        .lblHead {
            float: right;
        }

        .lblBudSumm {
            float: right;
        }

        .lblFooterBug {
            color: red;
        }

        .ui-widget-content {
            /*background-color:gray !important;*/
        }

            .ui-widget-content footrow footrow-ltr {
                background-color: gray !important;
            }

        .ui-jqgrid tr.jqgrow {
            height: 30px !important;
        }

        .ui-corner-all, .ui-corner-top, .ui-corner-right, .ui-corner-tr {
            border-top-right-radius: 0px !important;
        }

        .ui-corner-all, .ui-corner-top, .ui-corner-left, .ui-corner-tl {
            border-top-left-radius: 0px !important;
        }
    </style>
     <style>
     

        .rounded1 {
            display: inline;
            margin: 0 auto;
            height: 100%;
            width: 100%;
        }

        .image-cropper1 {
            width: 180px;
            height: 140px;
            position: relative;
            overflow: hidden;
            -webkit-border-radius: 30%;
            border: 1px solid #ccc;
        }


      

        .header {
            -webkit-border-top-left-radius: 4px;
            -webkit-border-top-right-radius: 4px;
            -webkit-border-bottom-right-radius: 0;
            -webkit-border-bottom-left-radius: 0;
            -moz-border-radius-topleft: 4px;
            -moz-border-radius-topright: 4px;
            -moz-border-radius-bottomright: 0;
            -moz-border-radius-bottomleft: 0;
            border-top-left-radius: 4px;
            border-top-right-radius: 4px;
            border-bottom-right-radius: 0;
            border-bottom-left-radius: 0;
            box-shadow: inset 0px -3px 0px rgba(0, 0, 0, 0.2);
            padding: 20px 10px;
            text-align: center;
            font-size: 26px;
            font-weight: 300;
            color: #fff;
        }

    </style>
</head>
<body>
    <form id="form1" runat="server">
        <label id="HUserGroupPremises" style="display: none"></label>
        <label id="HProductionActive" style="display: none"></label>
        <label id="HOCPrint" style="display: none"></label>
        <label id="HExecute" style="display: none"></label>
        <label id="HCompanyUnit" style="display: none"></label>
        <label id="HCompCode" style="display: none"></label>
        <label id="HUserProfile" style="display: none"></label>
        <label id="HPrimisesID" style="display: none"></label>
        <label id="HKeyNumber" style="display: none"></label>
        <label id="HGetKeynoBudSum" style="display: none"></label>
        <label id="HUserID" style="display: none"></label>
        <label id="HStyle" style="display: none"></label>
        <input type="text" id="textbxGrupBy" value='' style="display: none" />
        <label id="HStyleKyeNum" style="display: none"></label>
        <input type="hidden" id="HMulKeyNos" />
        <div>
            <section class="section">
                <div class="row mb-2">
                    <div class="col-12 col-md-6">
                        <div class="card-header">

                            <div class="col-md-12">
                                <div class="col-md-12 col-12">
                                    <h4 id="ReportHeader">Style wise Sale</h4>
                                </div>
                            </div>

                        </div>
                    </div>
                    <div class="col-12 col-md-6">
                        <div class="col-md-12">

                            <div class="col-md-12 col-12">
                                <select id="ddlGraphType" class="form-select" style="width: 150px; float: right; margin-top: 20px;">
                                    <option value="0">BOTH </option>
                                    <option value="1">POSITIVE </option>
                                    <option value="2">NEGATIVE </option>
                                </select>
                            </div>
                        </div>

                    </div>
                    <div class="col-12 col-md-12">
                        <div class="col-md-12">
                            <div class="col-md-12 col-12">
                                <div class="table-responsive" style="max-height: 600px; overflow: hidden">
                                    <div style="background-color: #DFEFFC; height: 36px; margin-bottom: 0px; border-top-left-radius: 4px; border-top-right-radius: 4px; border: 1px solid #a6c9e2;">
                                        <table style="width: 100%; left: 0px; margin-left: -54px;">
                                            <tr>
                                                <td style="width: 0%">
                                                    <table style="margin-top: 7px; width: 568px;">
                                                        <tr style="display: none;">
                                                            <td style="width: 90px">
                                                                <label id="lblGropBy" class="label label-success" style="margin-left: 3px;">Group by</label>
                                                                <input type="checkbox" id="chkPremises" value="Premises" class="chkbx" name="Premises" title="Premises" />
                                                            </td>
                                                            <td style="width: 90px" align="center"></td>
                                                            <td style="width: 90px" align="center">
                                                                <input type="checkbox" id="chkBuyrName" value="BuyerName" class="chkbx" name="BuyerName" title="Buyer Name" /></td>
                                                            <td style="width: 90px" align="center">
                                                                <input type="checkbox" id="chkBrand" value="Brand" class="chkbx" name="Brand" title="Brand" /></td>
                                                            <td style="width: 90px" align="center">
                                                                <input type="checkbox" id="chkStyel" value="StyleNo" class="chkbx" name="StyleNo" title="StyleNo" />
                                                            </td>
                                                            <td style="width: 90px" align="center"></td>
                                                            <td align="center">
                                                                <input type="checkbox" id="chkMerchant" value="Merchant" class="chkbx" name="Merchant" title="Merchant" /></td>
                                                        </tr>
                                                    </table>
                                                </td>
                                                <td style="width: 48%">
                                                    <div id="gg" style="width: 100%;">
                                                        <ul id="menu" style="margin-top: 7px;">
                                                        </ul>
                                                    </div>
                                                </td>
                                                <td style="width: 10%">
                                                    <img id="Mainprint" src="../images/Print.png" style="width: 29px; height: 29px;" onclick="MainPrint()" />
                                                    <img id="MainExcel" src="../images/Excel.png" style="width: 29px; height: 29px;" />
                                                </td>
                                            </tr>
                                        </table>
                                    </div>


                                    <div id="BudSummary">
                                        <table id="JqGridBudSummery">
                                        </table>
                                        <div id="JqGriPagging"></div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </section>
        </div>
        <div id="ImageHandle" style="display: none; position: absolute; max-width: 180px; height: 140px"  onmouseout="MouseOut()" ></div>
    </form>
</body>
</html>
