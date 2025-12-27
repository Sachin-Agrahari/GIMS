<%@ Page Language="C#" AutoEventWireup="true" Inherits="ActVsPlanedSL" CodeBehind="ActVsPlanedSL.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml" moznomarginboxes="" mozdisallowselectionprint="">
<head runat="server">
    <title></title>


    <script src="../../../JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>

    <script type="text/javascript">
        var URL = "ActVsPlanedSL.aspx";
        $(document).ready(function () {

            BindReport();
        });


        function OnLoadCallEditMethod(Key_Number, Line, Compcode, FDate, TDate, UniQueID) {
            $("#HCurrentKeyNo").val(Key_Number);
            $("#HLinenO").val(Line);
            $("#HCompCode").val(Compcode);
            $("#HFromDate").val(FDate);
            $("#HToDate").val(TDate);
            $("#HUniQueID").val(UniQueID);
        }
        function BindReport() {

            //  $("#TblActPlaned").find("tr:gt(0)").remove();
            $("#TblActPlaned").empty();
            $("#TblActPlanedSummary").empty();
            var StrTable = "";
            var StrSummary = "";
            var RowNo = 0;
            var CumulatveQty = 0;
            var CumulatveActualQty = 0;
            var KeyNo = $("#HCurrentKeyNo").val();
            var Line = $("#HLinenO").val();
            var Compcode = $("#HCompCode").val();
            var HUniQueID = $("#HUniQueID").val();
            var TotCumulatveQty = 0;
            var TotLPlannedHour = 0;
            var CumulatveHr = 0;
            var CumulatveHrOnly = 0;
            var TotActualHour = 0;
            var sam = 0;
            var FDate = $("#HFromDate").val();
            var TDate = $("#HToDate").val();

            var Last_PlanQty = 0;
            var Last_TotCumulatveQty = 0;
            var Last_TotLPlannedHour = 0;
            var Last_OP = 0;
            var Last_Hour = 0;
            var maxCnt = 1;

            var Ccount = 0;

            $.ajax(
            {
                type: "GET",
                url: URL + "/BindActvsPlaned",
                contentType: "application/json; charset=utf-8",
                data: { Key_Number: JSON.stringify(KeyNo), LineNo: JSON.stringify(Line), Compcode: JSON.stringify(Compcode), FromDate: JSON.stringify(FDate), TDate: JSON.stringify(TDate), HUniQueID: JSON.stringify(HUniQueID) },
                dataType: "json",
                async: false,
                success: function (response) {

                    var CheckStyle = "";
                    var CountStyle = 0;
                    $.each(response.d, function () {
                        if (CheckStyle == "" || CheckStyle != this.Style) {
                            CheckStyle = this.Style;
                            CountStyle += 1;
                        }

                    });

                    StrTable += '<tr>';
                    StrTable += '<td style="border:1px solid black;font-weight: bold;text-align:left;border-right:3px solid black ; width:100px" rowspan=2>Date</td>';
                    StrTable += '<td style="border:1px solid black;font-weight: bold;text-align:center;border-right:3px solid black ; width:60px" Colspan=5>Planned</td>';

                    StrTable += '<td style="border:1px solid black;font-weight: bold;text-align:center;border-right:3px solid black ; width:60px" Colspan=5>Produced</td>';

                    StrTable += '<td style="border:1px solid black;font-weight: bold;text-align:left; width:150px" Rowspan=2>Remarks</td>';


                    StrTable += '</tr>';


                    StrTable += '<tr>';
                    //StrTable += '<td style="border:1px solid black;font-weight: bold;text-align:left; width:100px">Date</td>';
                    StrTable += '<td style="border:1px solid black;font-weight: bold;text-align:right; width:60px">Qty</td>';
                    StrTable += '<td style="border:1px solid black; font-weight: bold;text-align:right; width:60px">Cum. </td>';
                    StrTable += '<td style="border:1px solid black;font-weight: bold;text-align:right; width:60px">Hour</td>';
                    StrTable += '<td style="border:1px solid black;font-weight: bold;text-align:right; width:60px">Operator</td>';
                    StrTable += '<td style="border:1px solid black;border-right:3px solid black ;font-weight: bold;text-align:right; width:60px">Cum. Hour</td>';


                    StrTable += '<td style="border:1px solid black;font-weight: bold;text-align:right; width:60px">Qty</td>';
                    StrTable += '<td style="border:1px solid black;font-weight: bold;text-align:right; width:80px">Cum. </td>';
                    StrTable += '<td style="border:1px solid black;font-weight: bold;text-align:right; width:60px">Hour</td>';
                    StrTable += '<td style="border:1px solid black;font-weight: bold;text-align:right; width:60px">Operator</td>';
                    StrTable += '<td style="border:1px solid black;font-weight: bold;text-align:right; width:60px;border-right:3px solid black">Cum. Hour</td>';
                    //  StrTable += '<td style="border:1px solid black;font-weight: bold;text-align:left; width:150px">Remarks</td>';


                    StrTable += '</tr>';
                    var UniqId = 0;
                    var LastFDate = "";
                    $.each(response.d, function () {
                        RowNo += 1;
                        if (RowNo == 1) {
                            StrSummary += '<tr>';
                            StrSummary += '<td style="Font-weight:Bold;width:120px">Unit </td>';
                            StrSummary += '<td style="Font-weight:Bold;width:20px"> :</td>';
                            StrSummary += '<td style="Font-weight:Bold;width:150px" colspan=2>' + this.Unit + '</td>';
                            StrSummary += '<td style="Font-weight:Bold ;width:120px;text-align: right; padding-right:30px">Line</td>';
                            StrSummary += '<td style="Font-weight:Bold;width:20px"> :</td>';
                            StrSummary += '<td style="Font-weight:Bold">' + this.Line + '</td>';

                            StrSummary += '</tr>';

                            StrSummary += '<tr>';
                            StrSummary += '<td style="Font-weight:Bold">Style</td>';
                            StrSummary += '<td style="Font-weight:Bold;width:20px"> :</td>';
                            StrSummary += '<td style="Font-weight:Bold" colspan=2>' + this.FR_Style + '</td>';
                            StrSummary += '<td style="Font-weight:Bold;text-align: right; padding-right:30px">SAM </td>';
                            StrSummary += '<td style="Font-weight:Bold;width:20px"> :</td>';
                            StrSummary += '<td style="Font-weight:Bold;text-align:right;padding-right:50px">' + this.SAM + '</td>';
                            sam = this.SAM;
                            StrSummary += '</tr>';

                            StrSummary += '<tr>';
                            StrSummary += '<td style="Font-weight:Bold">Buyer </td>';
                            StrSummary += '<td style="Font-weight:Bold;width:20px"> :</td>';
                            StrSummary += '<td style="Font-weight:Bold" colspan=2>' + this.Buyer + '</td>';
                            StrSummary += '<td style="Font-weight:Bold;text-align: right; padding-right:30px">M/c </td>';
                            StrSummary += '<td style="Font-weight:Bold;width:20px"> :</td>';
                            StrSummary += '<td style="Font-weight:Bold;text-align:right;padding-right:50px">' + this.Machine + '</td>';

                            StrSummary += '</tr>';


                        }

                        //TotActualHour += parseInt(this.ActualHours);


                        if (RowNo == 1 && this.ReportFrom == "" && this.ReportTo == "" && UniqId == 0) {

                            StrTable += '<tr>';
                            StrTable += '<td colspan=12 style="Font-Weight:Bold" align="Center">' + this.DDate + ' TO  FirstLastDate</td>';

                            StrTable += '</tr>';


                        }
                        else
                            if (UniqId != this.UniQueID && this.UniQueID != "") {

                                StrTable = StrTable.replace("FirstLastDate", LastFDate);
                                LastFDate = this.DDate;
                                UniqId = this.UniQueID;
                                StrTable += '<tr>';
                                StrTable += '<td colspan=12 style="Font-Weight:Bold" align="Center">' + this.ReportFrom + ' To ' + this.ReportTo + '</td>';

                                StrTable += '</tr>';
                                CumulatveQty = 0;
                                CumulatveActualQty = 0;

                            }

                            else if (this.UniQueID == "" && RowNo > 1 && UniqId != 0) {

                                UniqId = this.UniQueID;

                                StrTable += '<tr>';
                                StrTable += '<td colspan=12 style="Font-Weight:Bold" align="Center">' + this.DDate + '  TO LastLastDate</td>';

                                StrTable += '</tr>';
                                CumulatveQty = 0;
                                CumulatveActualQty = 0;
                            }


                        CumulatveQty += parseFloat(this.PlanQty);
                        CumulatveActualQty += parseFloat(this.Actual);
                        CumulatveHrOnly += parseInt(this.Hours)
                        CumulatveHr += parseInt(this.Hours) * parseInt(this.Machine);
                        TotLPlannedHour += parseInt(this.Hours) * parseInt(this.Machine);
                        TotCumulatveQty += parseFloat(this.PlanQty);

                        //if (this.Actual != 0 && this.PlanQty != 0 && this.Machine != 0 && this.Hours != 0 ) {

                        if (this.PlanQty != 0 && this.Machine != 0 && this.Hours != 0) {
                            if (this.TotalActual >= CumulatveQty) {
                                Last_PlanQty = this.PlanQty;
                                Last_TotCumulatveQty = TotCumulatveQty;
                                Last_TotLPlannedHour = TotLPlannedHour;
                                Last_OP = this.Machine;
                                Last_Hour = this.Hours;
                                maxCnt = 1;
                            }
                            else {
                                if (maxCnt == 1) {
                                    Last_PlanQty = this.PlanQty;
                                    Last_TotCumulatveQty = TotCumulatveQty;
                                    Last_TotLPlannedHour = TotLPlannedHour;
                                    Last_OP = this.Machine;
                                    Last_Hour = this.Hours;
                                    maxCnt = 2;
                                }
                            }
                        }

                        //TotActualHour += parseInt((this.Actual_hours == "" ? "0" : this.Actual_hours)) * parseInt((this.Actual_OP == "" ? "0" : this.Actual_OP));
                        TotActualHour += parseInt((this.Work_Hrs_Per == "" ? "0" : this.Work_Hrs_Per));
                        LastFDate = this.DDate;

                        StrTable += '<tr>';
                        StrTable += '<td style="width:100px;border-right:3px solid black ;">' + this.DDate + '</td>';
                        StrTable += '<td style="text-align:right">' + this.PlanQty + '</td>';
                        StrTable += '<td style="text-align:right">' + CumulatveQty + '</td>';

                        StrTable += '<td style="text-align:right">' + this.Hours + '</td>';
                        StrTable += '<td style="text-align:right">' + this.Machine + '</td>';
                        StrTable += '<td style="text-align:right;border-right:3px solid black">' + CumulatveHr + '</td>';

                        StrTable += '<td style="text-align:right">' + this.Actual + '</td>';
                        StrTable += '<td style="text-align:right">' + CumulatveActualQty + '</td>';
                        StrTable += '<td style="text-align:right">' + this.Actual_hours + '</td>';
                        StrTable += '<td style="text-align:right">' + this.Actual_OP + '</td>';
                        StrTable += '<td style="text-align:right;border-right:3px solid black ;">' + TotActualHour + '</td>';
                        if (CountStyle > 1)
                            StrTable += '<td>' + this.Remarks + this.Style + '</td>';
                        else
                            StrTable += '<td>' + this.Remarks + '</td>';
                        StrTable += '</tr>';


                    });

                    StrTable = StrTable.replace("FirstLastDate", LastFDate);
                    StrTable = StrTable.replace("LastLastDate", LastFDate);

                    var per_hr_plan = 0;
                    var new_hr = 0;
                    var Diff = Last_TotCumulatveQty - CumulatveActualQty;

                    if (Diff > 0) {
                        per_hr_plan = Math.abs(Diff) / (Last_PlanQty / Last_Hour);
                        //new_hr = Last_TotLPlannedHour - (Last_OP * (Last_Hour - per_hr_plan));
                        new_hr = Last_TotLPlannedHour - (Last_OP * (per_hr_plan));
                    } else {
                        per_hr_plan = Math.abs(Diff) / (Last_PlanQty / Last_Hour);
                        new_hr = Last_TotLPlannedHour + (Last_OP * per_hr_plan);
                    }

                    StrSummary += '<tr>';

                    StrSummary += '<td style="Font-weight:Bold">Planned Hours </td>';
                    StrSummary += '<td style="Font-weight:Bold">:</td>';
                    StrSummary += '<td style="Font-weight:Bold;text-align:right;">' + new_hr.toFixed(0) + '</td>';
                    StrSummary += '<td style="Font-weight:Bold;width:95px" rowspan="2"><table><tr><td><img id="ImgBrackets" src="../../../images/Brackets.png" style="height:30px;border-width:0px;"></img></td><td> ' + ((new_hr * 100) / TotActualHour).toFixed(2) + '% </td></tr></table></td>';
                    StrSummary += '<td style="Font-weight:Bold;text-align: right; padding-right:30px">Plan Eff</td>';
                    StrSummary += '<td style="Font-weight:Bold">:</td>';
                    StrSummary += '<td style="Font-weight:Bold;text-align:right;padding-right:50px">' + ((CumulatveQty * 100) / ((CumulatveHr * 60) / sam)).toFixed(0) + '%</td>';


                    //StrSummary += '<td style="Font-weight:Bold">Planned Hours </td>';
                    //StrSummary += '<td style="Font-weight:Bold">:</td>';
                    //StrSummary += '<td style="Font-weight:Bold;text-align:right;">' + ((TotLPlannedHour / TotCumulatveQty) * CumulatveActualQty).toFixed(0) + '</td>';
                    //StrSummary += '<td style="Font-weight:Bold;width:95px" rowspan="2"><table><tr><td><img id="ImgBrackets" src="../../../images/Brackets.png" style="height:30px;border-width:0px;"></img></td><td> ' + ((((TotLPlannedHour / TotCumulatveQty) * CumulatveActualQty) * 100) / TotActualHour).toFixed(2) + '% </td></tr></table></td>';
                    //StrSummary += '<td style="Font-weight:Bold;text-align: right; padding-right:30px">Plan Eff</td>';
                    //StrSummary += '<td style="Font-weight:Bold">:</td>';
                    //StrSummary += '<td style="Font-weight:Bold;text-align:right;padding-right:50px">' + ((CumulatveQty * 100) / ((CumulatveHr * 60) / sam)).toFixed(0) + '%</td>';

                    StrSummary += '</tr>';

                    StrSummary += '<tr>';
                    StrSummary += '<td style="Font-weight:Bold">Actual Hours </td>';
                    StrSummary += '<td style="Font-weight:Bold">:</td>';
                    StrSummary += '<td style="Font-weight:Bold;text-align:right;">' + TotActualHour + '</td>';
                    
                    StrSummary += '<td style="Font-weight:Bold;text-align: right; padding-right:30px">Plan Hrs</td>';
                    StrSummary += '<td style="Font-weight:Bold">:</td>';
                    StrSummary += '<td style="Font-weight:Bold;text-align:right;padding-right:50px">' + CumulatveHrOnly + '</td>';
                    StrSummary += '<td style="Font-weight:Bold"></td>';
                    StrSummary += '</tr>';


                    $("#TblActPlanedSummary").append(StrSummary);
                    $("#TblActPlaned").append(StrTable);
                },
                failure: function (errMsg) {

                    $('#errorMessage').text(errMsg);
                }
            });
        }


    </script>
    <style type="text/css">
        @media only screen and ( min-device-width : 768px ) and (max-device-width : 1024px) and (orientation : landscape) {
        }
    </style>
</head>

<body>
    <form id="form1" runat="server">

        <div style="width: 750px">
            <input type="hidden" id="HCurrentKeyNo" />
            <input type="hidden" id="HLinenO" />
            <input type="hidden" id="HCompCode" />
            <input type="hidden" id="HFromDate" />
            <input type="hidden" id="HToDate" />
            <input type="hidden" id="HUniQueID" />
            <div align="center">
                <h4>Actual V/s Plan (Style + Line )</h4>
            </div>

            <table id="TblActPlanedSummary" border='0' cellspacing="0" cellpadding="3" style="font: normal 12px Arial, Helvetica, sans-serif; border-collapse: collapse; width: 90%">
            </table>

            <br />
            <b>Plan Details:</b>
            <table id="TblActPlaned" border='1' cellspacing="0" cellpadding="3" style="font: normal 12px Arial, Helvetica, sans-serif; border-collapse: collapse;">
            </table>






        </div>
    </form>
</body>
</html>
