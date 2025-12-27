<%@ Page Language="C#" AutoEventWireup="true" Inherits="ExportOrder_UpDation_EwayBillAPI_Default" Codebehind="Default.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script src="/JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>

    <style>
        .Button {
            font: bold 11px Arial, Helvetica, sans-serif;
            color: #FFFFFF;
            text-align: center;
            width: 100px;
            height: 27px;
            cursor: pointer;
            background: url(/images/btn1.png) 0px 0px no-repeat;
            border: 1px solid grey;
        }

        .tab-links:after {
            display: block;
            /*clear: both;*/
            content: '';
        }

        .tab-links li {
            margin: 0px 0px;
            float: left;
            list-style: none;
            text-decoration: none;
        }

        .tab-links a {
            padding: 9px 15px;
            display: inline-block;
            border-radius: 10px 10px 0px 0px;
            background: #BAC7D1;
            font-size: 16px;
            font-weight: 600;
            color: #4c4c4c;
            transition: all linear 0.15s;
            text-decoration: none;
        }

            .tab-links a:hover {
                background: #a7cce5;
                text-decoration: none;
            }

        li.active a, li.active a:hover {
            padding: 9px 15px;
            display: inline-block;
            border-radius: 10px 10px 0px 0px;
            background: #7FB5DA;
            font-size: 16px;
            font-weight: 600;
            color: #4c4c4c;
            transition: all linear 0.15s;
            text-decoration: none;
        }
        /*----- Content of Tabs -----*/
        .tab-content {
            padding: 15px;
            border-radius: 3px;
            box-shadow: -1px 1px 1px rgba(0,0,0,0.15);
            background: #fff;
        }

        .tab {
            display: none;
        }

            .tab.active {
                display: block;
            }

        .CHead {
            width: 130px;
        }

        .TxtDate {
            font-family: Calibri;
            font-size: 16px;
            width: 138px;
            height: 22px;
            border: 1px solid #bcb3b3;
            border-radius: 5px;
            text-align: center;
            font-weight: bold;
        }

        .TxtNormal {
            font-family: Calibri;
            font-size: 12px;
            width: 138px;
            height: 22px;
            border: 1px solid #bcb3b3;
            border-radius: 5px;
            text-align: left;
        }

        .TxtNumeric {
            font-family: Calibri;
            font-size: 12px;
            width: 138px;
            height: 22px;
            border: 1px solid #bcb3b3;
            border-radius: 5px;
            text-align: right;
        }

        .DropDown {
            font-family: Calibri;
            font-size: 12px;
            width: 144px;
            height: 27px;
            border: 1px solid #bcb3b3;
            border-radius: 5px;
            font-weight: bold;
        }

        .containerRadio {
            /*display: block;*/
            position: relative;
            padding-left: 35px;
            margin-bottom: 12px;
            cursor: pointer;
            font-size: 15px;
            -webkit-user-select: none;
            -moz-user-select: none;
            -ms-user-select: none;
            user-select: none;
        }

            /* Hide the browser's default radio button */
            .containerRadio input[type="radio"] {
                /*position: absolute;*/
                opacity: 0;
                cursor: pointer;
            }

        /* Create a custom radio button */
        .checkmark {
            position: absolute;
            top: 0;
            left: 0;
            height: 20px;
            width: 20px;
            background-color: #eee;
            border-radius: 50%;
            border: 1px solid gray;
        }

        /* On mouse-over, add a grey background color */
        .containerRadio:hover input[type="radio"] ~ .checkmark {
            background-color: #ccc;
        }

        /* When the radio button is checked, add a blue background */
        .containerRadio input[type="radio"]:checked ~ .checkmark {
            background-color: #2196F3;
        }

        /* Create the indicator (the dot/circle - hidden when not checked) */
        .checkmark:after {
            content: "";
            position: absolute;
            display: none;
        }

        /* Show the indicator (dot/circle) when checked */
        .containerRadio input[type="radio"]:checked ~ .checkmark:after {
            display: block;
        }

        /* Style the indicator (dot/circle) */
        .containerRadio .checkmark:after {
            top: 6px;
            left: 7px;
            width: 8px;
            height: 8px;
            border-radius: 50%;
            background: white;
        }
    </style>
    <script>
       // var URL = "Default.aspx";
        var URL = "http://localhost:63202/Forms/GIMSEWAYBILL/CallApi.aspx";
        var digitsOnly = /[1234567890]/g;
        var integerOnly = /[0-9\.]/g;
        var alphaOnly = /[A-Za-z]/g;
        var usernameOnly = /[0-9A-Za-z\._-]/g;

        $(document).ready(function () {

            $('#txtTransDocDate').datepicker({
                changeMonth: true,
                changeYear: true,
                dateFormat: 'dd-M-yy',
            }).datepicker("setDate", "0");


            $('#LIFabricIssue').click(function () {
                $('#LIAccessoryIssue').removeClass('active');
                $(this).addClass('active');
                $('#TblFabric').show();
                $('#TblAccessory').hide();

            })
            $('#LIAccessoryIssue').click(function () {
                $('#LIFabricIssue').removeClass('active');
                $(this).addClass('active');
                $('#TblFabric').hide();
                $('#TblAccessory').show();
            });

            $('#btnGenrate').click(function () {
                //    $('#btnGenrate').hide();

                var ChallanNo = $("#hdChallanNo").val();
                var Compcode = $("#hdCompcode").val();
                var Matype = $("#hdMatType").val();

                var TransMode = $("#ddlTransMode").find("option:selected").val();
                var TransporterId = $("#txtTransporterId").val();
                var TransporterName = $("#txtTransporterName").val();
                var TransDistance = $("#txtTransDistance").val();
                var TransDocNo = $("#txtTransDocNo").val();
                var TransDocDate = $("#txtTransDocDate").val();
                var VehicleType = $("#txtVehicleType").val();
                var SUBSUPPLYDESC = $("#txtSUBSUPPLYDESC").val();
                var UpdateReason = $("#DDLUpdateReason").find("option:selected").val();
                var UpdateRemark = $("#TxtUpdateRemark").val();
                var UpdateVehicleNo = $("#txtVehicleNo").val();
                var UpdateType = $('input[name=rdUpdateType]:checked').val();

                var cancellationReason = $("#ddlcancellationReason").find("option:selected").val();
                var CancelledRemark = $("#TxtCancelledRemark").val();

                var ExtendValidReason = $("#ddlExtendValidReason").find("option:selected").val();
                var RemDistance = $("#TxtRemDistance").val();
                var ExtendValidRemark = $("#TxtExtendValidRemark").val();

                var Reject = $("#ChkReject").attr("checked") ? 1 : 0;
                var EwayBillNo = $("#hEwayBillNo").val();
                var ChallanType = $("#hChallanType").val();

                //var UR = "/ExportOrder/UpDation/EwayBillAPI/GenEwb_csv.ashx?ChallanNo=" + ChallanNo + "&UpdateType=0&EwayBillNo=" + EwayBillNo + "";
                //UR += "&Compcode=" + Compcode + "&Matype=" + Matype + "&FileName=Gen_EWB.csv";
                //window.open(UR);

                $.ajax({
                    type: 'POST',
                    url: URL + "/GenrateEwayBill",
                    data: "{ChallanNo:" + JSON.stringify(ChallanNo) + ",Compcode:" + JSON.stringify(Compcode) + ",Matype:" + JSON.stringify(Matype)
                        + ",TransMode:" + JSON.stringify(TransMode) + ",TransporterId:" + JSON.stringify(TransporterId) + ",TransporterName:" + JSON.stringify(TransporterName)
                        + ",TransDistance:" + JSON.stringify(TransDistance) + ",TransDocNo:" + JSON.stringify(TransDocNo)
                        + ",TransDocDate:" + JSON.stringify(TransDocDate) + ",VehicleType:" + JSON.stringify(VehicleType) + ",SUBSUPPLYDESC:" + JSON.stringify(SUBSUPPLYDESC)
                        + ",UpdateReason:" + JSON.stringify(UpdateReason) + ",UpdateRemark:" + JSON.stringify(UpdateRemark)
                        + ",UpdateType:" + JSON.stringify(UpdateType) + ",cancellationReason:" + JSON.stringify(cancellationReason)
                        + ",CancelledRemark:" + JSON.stringify(CancelledRemark) + ",ExtendValidReason:" + JSON.stringify(ExtendValidReason)
                        + ",RemDistance:" + JSON.stringify(RemDistance) + ",ExtendValidRemark:" + JSON.stringify(ExtendValidRemark) + ",Reject:" + JSON.stringify(Reject)
                        + ",UpdateVehicleNo:" + JSON.stringify(UpdateVehicleNo) + ",EwayBillNo:" + JSON.stringify(EwayBillNo) + ",ChallanType:" + JSON.stringify(ChallanType) +

                        " }",
                    contentType: 'application/json; charset=utf-8',
                    dataType: 'json',
                    success: function (response) {

                        alert(response.d);

                        //$.ajax({
                        //    type: 'POST',
                        //    url: "https://ewb.cleartax.in/api/v0.1/taxable_entities/933664d4-7fb0-4104-8fca-0acc3089785c/ewaybills_v2?activity_type=GENERATE_EWB/",
                        //    data: JSON.stringify(response.d),
                        //    contentType: 'application/json; charset=utf-8',
                        //    dataType: 'json',
                        //    success: function (response) {
                        //        alert(response.d)
                        //    },
                        //    error: function (error) {
                        //        alert(error)
                        //    }
                        //})
                        // alert(response.d);


                        //var rt = response.d.toString().replace("[","").replace("]","") ;  
                        //var obj1 = JSON.parse(rt);                 
                        //alert(obj1.ErrorMessage);


                        //var UR = "/ExportOrder/UpDation/EwayBillAPI/GenEwb_csv.ashx?ChallanNo=" + ChallanNo + "&UpdateType=0&EwayBillNo=" + EwayBillNo + "";
                        //UR += "&Compcode=" + Compcode + "&Matype=" + Matype + "&FileName=Gen_EWB";
                        //window.open(UR);

                    }
                });

            });
            $("input[name='rdUpdateType']").change(function () {

                var selValue = $('input[name=rdUpdateType]:checked').val();


                if (selValue == 1) {
                    $('#TblUpdate').show();
                    $('#TblCancel').hide();
                    $('#TblExtgendValidity').hide();
                    $('#TblReject').hide();
                }
                else if (selValue == 2) {
                    $('#TblCancel').show();
                    $('#TblUpdate').hide();
                    $('#TblExtgendValidity').hide();
                    $('#TblReject').hide();
                }
                else if (selValue == 3) {
                    $('#TblExtgendValidity').show();
                    $('#TblUpdate').hide();
                    $('#TblCancel').hide();
                    $('#TblReject').hide();
                }
                else if (selValue == 4) {
                    $('#TblReject').show();
                    $('#TblUpdate').hide();
                    $('#TblCancel').hide();
                    $('#TblExtgendValidity').hide();
                }
            });

        });

        function OnLoadCallMethod(ChallanNo, Compcode, Matype, ChallanType, EwayBillNo) {
            $("#hdChallanNo").val(ChallanNo);
            $("#hdCompcode").val(Compcode);
            $("#hdMatType").val(Matype);
            $("#hChallanType").val(ChallanType);
            $("#hEwayBillNo").val(EwayBillNo);
            $("#rdUpdate").prop('checked', true);

            //    $("input[name='rdUpdateType']").prop('checked', false);

            if (ChallanType == 2) {
                $('#TrGenerateFields').show();
                $('#TrUpdateReasonRemark').show();

            }

            else {
                $('#TrGenerateFields').hide();
                $('#TrUpdateReasonRemark').hide();
            }


            GetChallanDetail(ChallanNo, Compcode, Matype);
        }
        function GetChallanDetail(ChallanNo, Compcode, Matype) {

            $.ajax({
                type: 'POST',
                url: URL + "/GetChallanDetail",
                data: "{ChallanNo:" + JSON.stringify(ChallanNo) + ",Compcode:" + JSON.stringify(Compcode) + ",Matype:" + JSON.stringify(Matype) + " }",
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (response) {
                    $.each(response.d, function () {
                        $("#lblChallanNo").text(this.DocNo);
                        $("#lblChallandate").text(this.DocDate);
                        $("#lblParty").text(this.RecName);

                        $("#ddlTransMode").val(this.TransMode).find('option:selected');
                        $("#txtTransporterName").val(this.TransporterName);
                        $("#txtTransDocNo").val(this.TransDocNo);
                        $("#txtVehicleType").val(this.VehicleType);
                        $("#txtTransporterId").val(this.TransporterId);
                        $("#txtTransDistance").val(this.TransDistance);
                        $("#txtTransDocDate").val(this.TransDocDate);
                        $("#txtSUBSUPPLYDESC").val(this.SUBSUPPLYDESC);
                    })
                    //$("#TxtPONo").val(response.d);
                    //$("#TxtPONo").prop('title', response.d);
                }
            });

        }
        function restrictInput(myfield, e, restrictionType, checkdot) {

            if (!e) var e = window.event
            if (e.keyCode) code = e.keyCode;
            else if (e.which) code = e.which;
            var character = String.fromCharCode(code);

            if (e.keyCode == 37 || e.keyCode == 38 || e.keyCode == 39 || e.keyCode == 40 || e.keyCode == 46)
                return true;

            // if user pressed esc... remove focus from field...
            if (code == 27 || code == 36 || character == '%' || character == '&' || character == '(' || character == ')') { this.blur(); return false; }

            // ignore if the user presses other keys
            // strange because code: 39 is the down key AND ' key...
            // and DEL also equals .
            if (!e.ctrlKey && code != 9 && code != 8 && code != 36 && code != 37 && code != 38 && (code != 39 || (code == 39 && character == "'")) && code != 40) {

                if ($(myfield).val().indexOf('.') !== -1 && character == '.')
                    return false;

                //New check No of floating Values allowed
                if (typeof checkdot != 'undefined') {
                    if (checkdot == 0 && character == '.') {
                        return false;
                    }

                    //if (checkdot > 0) {
                    //    if ($(myfield).val().substring($(myfield).val().indexOf('.')).length > checkdot) {
                    //        return false;
                    //    }
                    //}
                }

                if (character.match(restrictionType)) {
                    if (checkdot == "checkdot") {
                        return !isNaN(myfield.value.toString() + character);
                    } else {
                        return true;
                    }
                } else {
                    return false;
                }
            }
        }
    </script>
</head>
<body>

    <input id="hdChallanNo" type="hidden" />
    <input id="hdCompcode" type="hidden" />
    <input id="hdMatType" type="hidden" />
    <input id="hChallanType" type="hidden" />
    <input id="hEwayBillNo" type="hidden" />
    <form id="form1" runat="server">
        <table style="font-family: Calibri; font-size: 12px; font-weight: bold; width: 100%">
            <tr>
                <td>
                    <table style="width: 100%">
                        <tr>
                            <td class="CHead">Challan#/Date
                            </td>
                            <td>
                                <label id="lblChallanNo"></label>
                                /
                                <label id="lblChallandate"></label>
                            </td>
                        </tr>
                        <tr>
                            <td class="CHead">Party
                            </td>
                            <td>
                                <label id="lblParty"></label>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr id="TrGenerateFields" style="display: none">
                <td>
                    <hr style="border: none; height: 1px; background-color: gray" />
                    <%-- <label class="containerRadio">
                        Normal
                                         <input type="radio" id="rdNormal" name="rdUpdateType" value="0" checked="checked" />
                        <span class="checkmark"></span>
                    </label>--%>
                    <label class="containerRadio">
                        Update
                                         <input type="radio" id="rdUpdate" name="rdUpdateType" value="1" checked="checked" />
                        <span class="checkmark"></span>
                    </label>

                    <label class="containerRadio">
                        Cancel
                                         <input type="radio" id="rdCancel" name="rdUpdateType" value="2" />
                        <span class="checkmark"></span>
                    </label>

                    <label class="containerRadio">
                        Extend Validity
                                         <input type="radio" id="rdExtendValidity" name="rdUpdateType" value="3" />
                        <span class="checkmark"></span>

                    </label>

                    <label class="containerRadio">
                        Reject
                                         <input type="radio" id="rdReject" name="rdUpdateType" value="4" />
                        <span class="checkmark"></span>

                    </label>
                    <hr style="border: none; height: 1px; background-color: gray" />
                </td>
            </tr>
            <tr>
                <td>
                    <table id="TblUpdate" style="width: 100%; vertical-align: top">
                        <tr>
                            <td>
                                <table style="width: 100%">
                                    <tr>
                                        <td>Transport Mode
                                        </td>
                                        <td>
                                            <select id="ddlTransMode" class="DropDown">
                                                <option value="1">Road</option>
                                                <option value="2">Rail</option>
                                                <option value="3">Air</option>
                                                <option value="4">Ship</option>
                                            </select>
                                        </td>
                                        <td>Transporter Id
                                        </td>
                                        <td>
                                            <input id="txtTransporterId" type="text" class="TxtNormal" /></td>
                                    </tr>
                                    <tr>
                                        <td>Transporter Name
                                        </td>
                                        <td>
                                            <input id="txtTransporterName" type="text" class="TxtNormal" /></td>
                                        <td>Trans Distance
                                        </td>
                                        <td>
                                            <input id="txtTransDistance" type="text" class="TxtNumeric" onkeypress="return restrictInput(this, event,  integerOnly,3);" /></td>
                                    </tr>
                                    <tr>
                                        <td>Trans. Doc. No.
                                        </td>
                                        <td>
                                            <input id="txtTransDocNo" type="text" class="TxtNormal" /></td>
                                        <td>Trans. Doc. Date.
                                        </td>
                                        <td>
                                            <input id="txtTransDocDate" type="text" class="TxtDate" /></td>
                                    </tr>
                                    <tr>
                                        <td>Vehicle Type
                                        </td>
                                        <td>
                                            <input id="txtVehicleType" type="text" class="TxtNormal" /></td>
                                        <td>Sub Supply desc
                                        </td>
                                        <td>
                                            <input id="txtSUBSUPPLYDESC" type="text" class="TxtNormal" /></td>
                                    </tr>

                                    <tr>
                                        <td colspan="4" style="text-align: center; font-weight: bold; font-family: Calibri; font-size: 15px; color: red;">OR
                                        </td>


                                    </tr>
                                    <tr>
                                        <td>Vehicle No.
                                        </td>
                                        <td>
                                            <input id="txtVehicleNo" type="text" class="TxtNormal" />
                                        </td>
                                        <td></td>
                                        <td></td>


                                    </tr>

                                    <tr id="TrUpdateReasonRemark" style="display: none">
                                        <td colspan="4">
                                            <table style="width: 100%;">
                                                <tr>
                                                    <td>Reason
                                                    </td>
                                                    <td>
                                                        <select id="DDLUpdateReason" class="DropDown">
                                                            <option value="1">Due to Break Down</option>
                                                            <option value="2">Due to Transshipment</option>
                                                            <option value="3">Others (Pls. Specify)</option>
                                                            <option value="4">First Time </option>
                                                        </select>
                                                    </td>
                                                    <td></td>
                                                    <td></td>

                                                </tr>
                                                <tr>
                                                    <td>Remark
                                                    </td>
                                                    <td colspan="3">
                                                        <textarea id="TxtUpdateRemark" cols="30" style="width: 93%; resize: none" rows="2"></textarea>

                                                    </td>
                                                </tr>
                                            </table>
                                        </td>


                                </table>
                            </td>
                        </tr>

                    </table>
                    <table id="TblCancel" style="display: none; width: 100%; vertical-align: top">
                        <tr>
                            <td>
                                <table style="width: 100%">
                                    <tr>
                                        <td>Transport Mode
                                        </td>
                                        <td>
                                            <select id="ddlcancellationReason" class="DropDown" style="width: 250px;">
                                                <option value="1">Duplicate</option>
                                                <option value="2">Order Cancelled</option>
                                                <option value="3">Data Entry mistake</option>
                                                <option value="4">Others</option>
                                            </select>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>Remark
                                        </td>
                                        <td>
                                            <textarea id="TxtCancelledRemark" cols="30" rows="5" style="width: 100%; resize: none"></textarea>

                                        </td>
                                    </tr>

                                </table>
                            </td>
                        </tr>

                    </table>
                    <table id="TblExtgendValidity" style="display: none; width: 100%; vertical-align: top">
                        <tr>
                            <td>
                                <table style="width: 100%">
                                    <tr>
                                        <td>Transport Mode
                                        </td>
                                        <td>
                                            <select id="ddlExtendValidReason" class="DropDown" style="width: 250px;">
                                                <option value="1">Natural Calamity</option>
                                                <option value="2">Law and Order Situation</option>
                                                <option value="4">Transshipment</option>
                                                <option value="5">Accident</option>
                                                <option value="99">Other</option>
                                            </select>
                                        </td>
                                        <td>Remaining Distance</td>
                                        <td>
                                            <input type="text" id="TxtRemDistance" class="textNumeric" />
                                        </td>
                                    </tr>


                                    <tr>
                                        <td>Remark
                                        </td>
                                        <td colspan="3">
                                            <textarea id="TxtExtendValidRemark" cols="30" rows="5" style="width: 100%; resize: none"></textarea>

                                        </td>
                                    </tr>

                                </table>
                            </td>
                        </tr>

                    </table>
                    <table id="TblReject" style="display: none; width: 100%; vertical-align: top">
                        <tr>
                            <td>
                                <label>
                                    <input type="checkbox" id="ChkReject" value="0" />
                                    Reject
                                </label>

                            </td>
                        </tr>

                    </table>

                </td>
            </tr>

            <tr>
                <td align="center">
                    <input id="btnGenrate" value="Submit" type="button" class="Button" />
                </td>

            </tr>

        </table>
    </form>
</body>
</html>
