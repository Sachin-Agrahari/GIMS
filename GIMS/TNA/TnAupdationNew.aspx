<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.Master" AutoEventWireup="true" Inherits="TNA_TNA" CodeBehind="TnAupdationNew.aspx.cs" %>

<%@ Import Namespace="System.Web.Optimization" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <%--  <link href="../css/Jq_CssTN/check-radio.css" rel="stylesheet" />--%>
    <script src="../JS/TNA_JS/TNA_Main-6.0.js" type="text/javascript"></script>
    <link href="../css/TNA_CSS/TNA_Css.css" rel="stylesheet" />
    <link rel="stylesheet" href="Dashboard/assets/css/bootstrap.css" />
    <link href="css/custom.min.css" rel="stylesheet" />

    <%--    <link href="../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />--%>
    <script src="../JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <script src="../JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <script src="../JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <link href="../JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />
    <link href="../JS/CommnUserControl/ui.jqgrid_New.css" rel="stylesheet" />


    <link href="/JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/igCombo/modernizr-2.8.3.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.core.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.lob.js" type="text/javascript"></script>


    <style type="text/css">
        /*.loading 
            {
                background:#fff url('../images/ajax-loader.gif') no-repeat 50% 50%;
                display: none;
                height: 16px;
                width: 16px;
            }*/

        #wait {
            background-color: white;
            text-align: center;
            display: none;
            width: 200px;
            height: 89px;
            border: 0px solid black;
            position: absolute;
            top: 50%;
            left: 40%;
            padding: 2px;
            z-index: 999;
        }
    </style>

    <style type="text/css">
        .tooltipCustom {
            position: relative;
            display: inline-block;
            border-bottom: 1px dotted black;
        }

            .tooltipCustom .tooltiptextCustom {
                visibility: hidden;
                width: 400px;
                height: 200px;
                background-color: lightyellow;
                color: Black;
                text-align: left;
                border-radius: 6px;
                padding: -25px 0;
                position: absolute;
                z-index: 999;
                margin-left: 150px;
                margin-top: -10px;
                font-size: 12px;
                padding-left: 20px;
                padding-left: 20px;
                padding-left: 20px;
            }

            .tooltipCustom:hover .tooltiptextCustom {
                visibility: visible;
            }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div id="btntblediv">
        <input type="hidden" id="HCompcode" />
        <input type="hidden" id="HLoginID" />
        <input type="hidden" id="HUserProfile" />
        <input type="hidden" id="HLoginUser" />
        <input type="hidden" id="HTargetDatePer" />
        <input type="hidden" id="HClosureDatePer" />
        <input type="hidden" id="HCompleteDatePer" />
        <input type="hidden" id="HFilterBuyer" />
        <input type="hidden" id="HFilterBrand" />
        <input type="hidden" id="HFilterStyle" />
        <input type="hidden" id="HFilterKeyNumber" />
        <input type="hidden" id="HFilterActivity" />
        <input type="hidden" id="HCurrentDate" />
        <input type="hidden" id="HReportType" />

        <table class="btndiv">
            <tr>
                <td style="font-family: Arial, Helvetica, sans-serif; font-size: 16px"><strong>Time Action Updation</strong></td>
                <td class="tdleft">
                    <select id="SelOrderType" style="height: 30px">
                        <option value="2">Buyer Order</option>
                        <option value="1">Sample Order</option>
                    </select>
                    <select id="SelType" style="height: 30px">
                        <option value="0">Un Shipped</option>
                        <option value="1">Shipped</option>
                        <option value="6">Shipped UP TO</option>
                    </select>
                    <input id="FDate" name="FDate" class="ShipDate" style="width: 80px; height: 29px; font-weight: bold;" type="text" />
                    <input id="TDate" name="TDate" class="ShipDate" style="width: 80px; height: 29px; font-weight: bold;" type="text" />
                </td>
            </tr>
            <tr>
                <td>
                    <input type="button" class="btn_primary7" id="btnSave" value="Save" />
                    <input type="button" class="btn_primary" id="btnCloseDt" value="Clear Ex.Closure Dt." />
                    <input type="button" class="btn_primary" id="btnclComp" value="Clear Completion Dt" />
                </td>
                <td class="tdleft" style="padding-top: 10px">
                    <div class="Form-section">

                        <label class="Form-label--tick">
                            <input type="radio" name="ActivityType" value="3" class="Form-label-radio" />
                            <span class="Form-label-text">All</span>
                        </label>
                        <label class="Form-label--tick">
                            <input type="radio" name="ActivityType" value="2" class="Form-label-radio" />
                            <span class="Form-label-text">Completed</span>
                        </label>
                        <label class="Form-label--tick">
                            <input type="radio" name="ActivityType" value="1" class="Form-label-radio" />
                            <span class="Form-label-text">Due</span>
                            <span id="calid">as on
                                <input type="text" id="calender" class="inpSize" /></span>
                        </label>

                        <label class="Form-label--tick">
                            <input type="radio" name="ActivityType" value="0" checked="checked" class="Form-label-radio" />
                            <span class="Form-label-text">Delayed</span>
                        </label>
                    </div>
                </td>
            </tr>
        </table>
        <table>
        </table>
    </div>
    <p></p>
    <div id="content">
        <table id="GrdTna"></table>
        <div id="GrdTnaPaging"></div>
    </div>
    <div id="popup">
    </div>

    <div class="loading"></div>
    <%--   <div id="spinIt">spin it</div>
    <div id="stopIt">stop it</div>--%>

  

    <div id="div_Remark" style="display: none;">
        <textarea id="txtRemark" placeholder="Enter Remark" style="width: 370px; height: 100px"></textarea>
        <table id="GrdLogDet" border='1' width='100%' cellspacing='3' cellpadding='3' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>
            <thead>
                <tr>
                    <th style="width: 100px">Previous Status</th>
                    <th style="width: 80px">Target Date</th>
                    <th style="width: 80px">Revised Date</th>
                    <th style="width: 80px">Complete Date</th>
                    <th style="width: 80px">Updated Date</th>
                    <th style="width: 80px">Remark</th>
                </tr>
            </thead>
        </table>
    </div>

    <div id="wait">
        <div>
            <br />
            <br />
            <img src='/images/updateProgress.gif' />
            <br />
            <label id="lblRow">Please Wait While Loading Data ...</label>
        </div>
    </div>

    <%--<script type="text/javascript">
    $('#spinIt').click(function () {
        $('.loading').css({ "display": "block" });
    });

    $('#stopIt').click(function () {
        $('.loading').css({ "display": "none" });
    });
</script>--%>
    <script type="text/javascript">

        //var counter = 0;
        //var myInterval = 0;




        //$(document).ajaxStart(function () {
        //    var counter = 0;
        //    myInterval =  setInterval(function () {
        //        //counter = counter + 100;
        //        counter = $("#GrdTna").getGridParam("reccount");
        //         $("#lblRow").text(" Please Wait While Loading Data " + counter + "...");
        //    }, 500);            
        //    $("#wait").css("display", "block");
        //});
        //$(document).ajaxComplete(function () {
        //    clearInterval(myInterval);
        //    $("#wait").css("display", "none");
        //});
    </script>
</asp:Content>

