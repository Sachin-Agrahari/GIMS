<%@ Page Language="C#" AutoEventWireup="true" Inherits="Forms_GIMS_eCreditNote_Default" Codebehind="Default.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>


    <script src="/js/Package_Js/jquery-1.7.2.js"></script>
    <script src="/js/Package_Js/jquery-ui-1.9.2.custom.js"></script>
    <link href="/js/Package_Js/jquery-ui-1.9.2.custom.css" rel="stylesheet" />

    <style>
        .ui-menu-item {
            font-family: Verdana,Arial,sans-serif;
            font-size: 12px !important;
        }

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
        var URL = "Default.aspx";
        var digitsOnly = /[1234567890]/g;
        var integerOnly = /[0-9\.]/g;
        var alphaOnly = /[A-Za-z]/g;
        var usernameOnly = /[0-9A-Za-z\._-]/g;

        $(document).ready(function () {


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

                var TaskType = $("#hTaskType").val();
                if (TaskType == 0) {
                    $('#btnGenrate').hide();
                    GenerateEinvoiceBill();
                }
                else if (TaskType == 1) {
                    var page = "";
                    page = "http://localhost:63202/Forms/GIMSEWAYBILL/DownloadEwayBill.aspx";
                    window.open(page, '_blank')
                }
                else if (TaskType == 2 || TaskType == 5) {

                    CancelledEwayBill();
                }
                else if (TaskType == 3) {
                    $('#btnGenrate').hide();
                    GenerateEwayBill();
                }
                else if (TaskType == 4) {
                    $('#btnGenrate').hide();
                    UpdateEwayBill();
                }

            });

            function saveByteArray(reportName, byte) {
                var blob = new Blob([byte], { type: "application/pdf" });
                var link = document.createElement('a');
                link.href = window.URL.createObjectURL(blob);
                var fileName = reportName;
                link.download = fileName;
                link.click();
            };

            $("input[name='rdUpdateType']").change(function () {

                var selValue = $('input[name=rdUpdateType]:checked').val();

                if (selValue == 1) {
                    $("#tr_transID").hide();
                    $("#tr_Transit").hide();
                    $("#tr_Add").hide();
                    $("#tr_Consignment").hide();

                    $("#tr_transMode").show();
                    $("#tr_transDocNo").show();
                    $("#tr_Or").hide();
                    $("#tr_Vehicle").show();
                    $("#TrUpdateReasonRemark").show();

                }
                else if (selValue == 2) {
                    $("#tr_transID").hide();
                    $("#tr_Transit").show();
                    $("#tr_Consignment").show();
                    $("#tr_Add").show();

                    $("#tr_transMode").show();
                    $("#tr_transDocNo").show();
                    $("#tr_Or").hide();
                    $("#tr_Vehicle").show();
                    $("#TrUpdateReasonRemark").show();

                }
                else if (selValue == 3) {
                    $("#tr_transID").show();
                    $("#tr_Transit").hide();
                    $("#tr_Add").hide();
                    $("#tr_Consignment").hide();

                    $("#tr_transMode").hide();
                    $("#tr_transDocNo").hide();
                    $("#tr_Or").hide();
                    $("#tr_Vehicle").hide();
                    $("#TrUpdateReasonRemark").hide();

                }
                else if (selValue == 4) {
                    $('#TblReject').show();
                    $('#TblUpdate').hide();
                    $('#TblCancel').hide();
                    $('#TblExtgendValidity').hide();
                }
            });

        });

        function OnLoadCallMethod(ChallanNo, Compcode, Matype, ChallanType, EwayBillNo, TaskType, LoginName, ApiPort, CreditNote_No) {

            $("#hdCreditNote_No").val(CreditNote_No);

            BindFromState();

            $('#txtTransDocDate').datepicker({
                changeMonth: true,
                changeYear: true,
                dateFormat: 'dd-M-yy',
            }).datepicker("setDate", "0");

            if (TaskType == 2) {
                $('#TblUpdate').hide();
                $('#TblCancel').show();
            }
            else
                $('#TblUpdate').hide();

            $("#lblHead").text("");
            if (ChallanType == "2")
                $("#lblHead").text("Cancel E-Credit Note");

            if (ChallanType == "5")
                $("#lblHead").text("Cancel E-Way Bill");

            //var dataSrc = ["australia", "austria", "antartica", "argentina", "algeria"];

            //$("#txtTransporterId").autocomplete({
            //    source: dataSrc
            //});

            $("#txtTransporterName").autocomplete({
                source: function (request, response) {
                    var val = request.term;
                    $.ajax({
                        url: ApiPort + "/api/PTY_MT/Get?sLookUpString=" + val,
                        type: "GET",
                        success: function (data) {
                            response($.map(data, function (item) {
                                return { label: item.Alias, value: item.GST_No }
                            }))
                        },
                        error: function (XMLHttpRequest, textStatus, errorThrown) {
                            alert(textStatus);
                        }
                    });
                },
                minLength: 1   // MINIMUM 1 CHARACTER TO START WITH.
                , select: function (event, ui) {
                    //  alert('you have selected ' + ui.item.label + ' ID: ' + ui.item.value);
                    $('#txtTransporterId').val(ui.item.value);
                    $('#txtTransporterName').val(ui.item.label);
                    return false;
                }
                , focus: function (event, ui) {
                    event.preventDefault();
                    $("#txtTransporterName").val(ui.item.label);
                }
            });



            $("#hdLoginName").val(LoginName);
            $("#hdChallanNo").val(ChallanNo);
            $("#hdCompcode").val(Compcode);
            $("#hdMatType").val(Matype);
            $("#hChallanType").val(ChallanType);
            $("#hEwayBillNo").val(EwayBillNo);
            $("#hTaskType").val(TaskType);
            $("#rdUpdate").prop('checked', true);

            if (ChallanType == 2 || TaskType == 4) {
                if (TaskType == 4)
                    $('#TrGenerateFields').show();
                else
                    $("#ddlcancellationReason").append(' <option value="4">Others</option>');

                $('#TrUpdateReasonRemark').show();
                $("#tr_transID").hide();
                $("#tr_Transit").hide();
                $("#tr_Add").hide();
                $("#tr_Consignment").hide();
                if (TaskType == 4)
                    $("#lblHead").text("E-Way Bill Update");
            }
            else {
                $('#TrGenerateFields').hide();
                $('#TrUpdateReasonRemark').hide();
                $("#tr_transID").show();
                $("#tr_Transit").show();
                $("#tr_Consignment").show();
                $("#tr_Add").show();
            }



            GetChallanDetail(ChallanNo, Compcode, Matype, TaskType);
            $('#LblMsg').text('');

            if (ChallanType != 4)
                $("#txtTransDocDate").val("");

            //if (TaskType == 2) {
            //    CancelledEwayBill();
            //}
        }

        function GetChallanDetail(ChallanNo, Compcode, Matype, TaskType) {

            if (Matype == "T")
                $("#lblPartyHead").text("Buyer");
            else
                $("#lblPartyHead").text("Party");

            var CreditNote_No = $("#hdCreditNote_No").val();

            $.ajax({
                type: 'POST',
                url: URL + "/GetChallanDetail",
                data: "{ChallanNo:" + JSON.stringify(ChallanNo) + ",Compcode:" + JSON.stringify(Compcode)
                    + ",Matype:" + JSON.stringify(Matype) + ",CreditNote_No:" + JSON.stringify(CreditNote_No) + " }",
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (response) {
                    $.each(response.d, function () {
                        $("#lblChallanNo").text(this.InvNo);
                        $("#lblChallandate").text(this.Invdate);
                        $("#lblParty").text(this.receiver_name);

                        $("#ddlTransMode").val(this.transport_mode).find('option:selected');
                        $("#txtTransporterName").val(this.TransporterName);
                        $("#txtTransDocNo").val(this.TransDocNo);

                        $("#txtVehicleNo").val(this.vehicle_number);
                        $("#txtVehicleType").val(this.VehicleType).find('option:selected');
                        $("#ddlSupplyType").val(this.type).find('option:selected');
                        $("#ddlSubType").val(this.SubType).find('option:selected');
                        $("#txtTransporterId").val(this.TransporterId);
                        $("#txtTransDistance").val(this.distance);
                        // $("#txtTransDocDate").val(this.TransDocDate);
                        $("#txtSUBSUPPLYDESC").val(this.SUBSUPPLYDESC);

                        $("#lblShipTo").text(this.ShipName);

                        $("#txtFromPlace").val(this.ExpShipDtls_Loc);
                        $("#DDLFromState").val(this.ExpShipDtls_Stcd).find('option:selected');
                        $("#txtFromPincode").val(this.ExpShipDtls_Pin);
                        $("#txtAdd1").val(this.ExpShipDtls_Addr1);
                        $("#txtAdd2").val(this.ExpShipDtls_Addr2);

                        if ((TaskType == 2 || this.CreditNote_No != "") && Matype != "T") {
                            $('#txtCreditNoteDt').val(this.CreditNote_dt);
                            $('#txtCreditNoteDt').attr("disabled", true);
                        }
                        else {
                            $('#txtCreditNoteDt').datepicker({
                                dateFormat: 'dd-M-yy',
                                minDate: new Date(this.MaxCreditNote_dt),
                            }).datepicker("setDate", "0");
                        }
                        $("#lblCreditNoteNo").text(this.CreditNote_No);

                        if (parseFloat(this.TotItemVal) > 0)
                            $("#lblItemValue").text("Invoice Value  :- " + parseFloat(this.TotItemVal).toFixed(2));
                    })
                    //$("#TxtPONo").val(response.d);
                    //$("#TxtPONo").prop('title', response.d);
                }
            });

            // InvoicePreview();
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

        function InvoicePreview() {

            var ChallanNo = $("#hdChallanNo").val();
            var Compcode = $("#hdCompcode").val();
            var Matype = $("#hdMatType").val();
            $("#dv_Report").empty();
            $.ajax({
                type: 'POST',
                url: URL + "/InvoicePreview",
                data: "{ChallanNo:" + JSON.stringify(ChallanNo) + ",Compcode:" + JSON.stringify(Compcode) + ",Matype:" + JSON.stringify(Matype)
                    + " }",
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (response) {
                    $("#dv_Report").append(response.d);
                }
            });

        }

        function GenerateEinvoiceBill() {


            var ChallanNo = $("#hdChallanNo").val();
            var Compcode = $("#hdCompcode").val();
            var Matype = $("#hdMatType").val();

            var TransMode = $("#ddlTransMode").find("option:selected").val();
            var TransporterId = $("#txtTransporterId").val();
            var TransporterName = $("#txtTransporterName").val();
            var TransDistance = $("#txtTransDistance").val();
            var TransDocNo = $("#txtTransDocNo").val();
            var TransDocDate = $("#txtTransDocDate").val();
            var VehicleType = $("#txtVehicleType").find("option:selected").val();  //$("#txtVehicleType").val();
            var SUBSUPPLYDESC = $("#txtSUBSUPPLYDESC").val();
            var UpdateReason = $("#DDLUpdateReason").find("option:selected").val();
            var UpdateRemark = $("#TxtUpdateRemark").val();
            var UpdateVehicleNo = $("#txtVehicleNo").val();
            var UpdateType = "1";// $('input[name=rdUpdateType]:checked').val();

            var cancellationReason = $("#ddlcancellationReason").find("option:selected").val();
            var CancelledRemark = $("#TxtCancelledRemark").val();

            var ExtendValidReason = $("#ddlExtendValidReason").find("option:selected").val();
            var RemDistance = $("#TxtRemDistance").val();
            var ExtendValidRemark = $("#TxtExtendValidRemark").val();

            var Reject = $("#ChkReject").attr("checked") ? 1 : 0;
            var EwayBillNo = $("#hEwayBillNo").val();
            var ChallanType = $("#hChallanType").val();

            var LoginName = $("#hdLoginName").val();

            var SupplyType = $("#ddlSupplyType").find('option:selected').val();
            var SubType = $("#ddlSubType").find('option:selected').val();

            var CreditNoteNo = $("#lblCreditNoteNo").text();
            var CreditNoteDt = $("#txtCreditNoteDt").val();

            $.ajax({
                type: 'POST',
                url: URL + "/GenerateEinvoiceBill",
                data: "{ChallanNo:" + JSON.stringify(ChallanNo) + ",Compcode:" + JSON.stringify(Compcode) + ",Matype:" + JSON.stringify(Matype)
                    + ",TransMode:" + JSON.stringify(TransMode) + ",TransporterId:" + JSON.stringify(TransporterId) + ",TransporterName:" + JSON.stringify(TransporterName)
                    + ",TransDistance:" + JSON.stringify(TransDistance) + ",TransDocNo:" + JSON.stringify(TransDocNo)
                    + ",TransDocDate:" + JSON.stringify(TransDocDate) + ",VehicleType:" + JSON.stringify(VehicleType) + ",SUBSUPPLYDESC:" + JSON.stringify(SUBSUPPLYDESC)
                    + ",UpdateReason:" + JSON.stringify(UpdateReason) + ",UpdateRemark:" + JSON.stringify(UpdateRemark)
                    + ",UpdateType:" + JSON.stringify(UpdateType) + ",cancellationReason:" + JSON.stringify(cancellationReason)
                    + ",CancelledRemark:" + JSON.stringify(CancelledRemark) + ",ExtendValidReason:" + JSON.stringify(ExtendValidReason)
                    + ",RemDistance:" + JSON.stringify(RemDistance) + ",ExtendValidRemark:" + JSON.stringify(ExtendValidRemark) + ",Reject:" + JSON.stringify(Reject)
                    + ",UpdateVehicleNo:" + JSON.stringify(UpdateVehicleNo) + ",EwayBillNo:" + JSON.stringify(EwayBillNo)
                    + ",ChallanType:" + JSON.stringify(ChallanType) + ",LoginName:" + JSON.stringify(LoginName) + ",SupplyType:" + JSON.stringify(SupplyType)
                    + ",SubType:" + JSON.stringify(SubType) + ",CreditNoteDt:" + JSON.stringify(CreditNoteDt) + ",CreditNoteNo:" + JSON.stringify(CreditNoteNo) + " }",
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (response) {
                    var Arrmsg = (response.d).split('@');
                    if (parseInt(Arrmsg[0]) == 0) {
                        alert(Arrmsg[1]);
                        return;
                    }
                    else {
                        alert(Arrmsg[1]);

                        //$("#dlg_EwayBil").dialog({
                        //    title: "Option !",
                        //    width: 300,
                        //    height: 150,
                        //    resizable: false,
                        //    modal: true,
                        //    autoOpen: true,
                        //    buttons: {
                        //        "Ok": function () {
                        //            $(this).dialog("close");

                        //            var EwayTask = 1;//$("input[name='EwayTask']:checked").val();
                        //            var PrintType = $("input[name='PrintType']:checked").val();

                        //            var page = "";
                        //            page = "http://localhost:63202/Forms/GIMSEWAYBILL/DownloadEwayBill.aspx?ChallanNo=" + ChallanNo + "&CompCode=" + Compcode + "";
                        //            page += "&MatType=" + Matype + "&PrintType=" + PrintType + "";
                        //            window.open(page, '_blank');

                        //        },
                        //        "Cancel": function () {
                        //            $(this).dialog("close");

                        //        }
                        //    }, position: ['center', 'center']

                        //}).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");
                    }

                    $('#btnGenrate').show();
                }
            });

        }

        function CancelledEwayBill() {
            
            var ChallanNo = $("#hdChallanNo").val();
            var Compcode = $("#hdCompcode").val();
            var Matype = $("#hdMatType").val();

            var TransMode = $("#ddlTransMode").find("option:selected").val();
            var TransporterId = $("#txtTransporterId").val();
            var TransporterName = $("#txtTransporterName").val();
            var TransDistance = $("#txtTransDistance").val();
            var TransDocNo = $("#txtTransDocNo").val();
            var TransDocDate = $("#txtTransDocDate").val();
            var VehicleType = $("#txtVehicleType").find("option:selected").val(); //$("#txtVehicleType").val();
            var SUBSUPPLYDESC = $("#txtSUBSUPPLYDESC").val();
            var UpdateReason = $("#DDLUpdateReason").find("option:selected").val();
            var UpdateRemark = $("#TxtUpdateRemark").val();
            var UpdateVehicleNo = $("#txtVehicleNo").val();
            var UpdateType = $('input[name=rdUpdateType]:checked').val();

            var ChallanType = $("#hChallanType").val();

            var cancellationReason = (ChallanType == "5" ? $("#ddlcancellationReason").find("option:selected").text() : $("#ddlcancellationReason").find("option:selected").val());
            var CancelledRemark = $("#TxtCancelledRemark").val();

            var ExtendValidReason = $("#ddlExtendValidReason").find("option:selected").val();
            var RemDistance = $("#TxtRemDistance").val();
            var ExtendValidRemark = $("#TxtExtendValidRemark").val();

            var Reject = $("#ChkReject").attr("checked") ? 1 : 0;
            var EwayBillNo = $("#hEwayBillNo").val();
            var LoginName = $("#hdLoginName").val();

            var CreditNoteNo = $("#lblCreditNoteNo").text();

            $.ajax({
                type: 'POST',
                url: URL + "/CancelEwayBill",
                data: "{ChallanNo:" + JSON.stringify(ChallanNo) + ",Compcode:" + JSON.stringify(Compcode) + ",Matype:" + JSON.stringify(Matype)
                    + ",TransMode:" + JSON.stringify(TransMode) + ",TransporterId:" + JSON.stringify(TransporterId) + ",TransporterName:" + JSON.stringify(TransporterName)
                    + ",TransDistance:" + JSON.stringify(TransDistance) + ",TransDocNo:" + JSON.stringify(TransDocNo)
                    + ",TransDocDate:" + JSON.stringify(TransDocDate) + ",VehicleType:" + JSON.stringify(VehicleType) + ",SUBSUPPLYDESC:" + JSON.stringify(SUBSUPPLYDESC)
                    + ",UpdateReason:" + JSON.stringify(UpdateReason) + ",UpdateRemark:" + JSON.stringify(UpdateRemark)
                    + ",UpdateType:" + JSON.stringify(UpdateType) + ",cancellationReason:" + JSON.stringify(cancellationReason)
                    + ",CancelledRemark:" + JSON.stringify(CancelledRemark) + ",ExtendValidReason:" + JSON.stringify(ExtendValidReason)
                    + ",RemDistance:" + JSON.stringify(RemDistance) + ",ExtendValidRemark:" + JSON.stringify(ExtendValidRemark) + ",Reject:" + JSON.stringify(Reject)
                    + ",UpdateVehicleNo:" + JSON.stringify(UpdateVehicleNo) + ",EwayBillNo:" + JSON.stringify(EwayBillNo)
                    + ",ChallanType:" + JSON.stringify(ChallanType) + ",LoginName:" + JSON.stringify(LoginName) + ",CreditNoteNo:" + JSON.stringify(CreditNoteNo) + " }",
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (response) {
                    $('#LblMsg').text(response.d);


                }
            });

        }


        function BindFromState() {

            $("#DDLFromState").empty();

            $.ajax({
                type: 'POST',
                url: URL + "/BindFromState",
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (response) {
                    $("#DDLFromState").append("<option value=''> </option>");
                    $.each(response.d, function () {
                        $("#DDLFromState").append("<option value='" + this.State_Code + "'>" + this.State + "</option>");
                    });
                }
            });

        }

    </script>
</head>
<body>

    <input id="hdLoginName" type="hidden" />
 <input id="hdCreditNote_No" type="hidden" />
    <input id="hdChallanNo" type="hidden" />
    <input id="hdCompcode" type="hidden" />
    <input id="hdMatType" type="hidden" />
    <input id="hChallanType" type="hidden" />
    <input id="hEwayBillNo" type="hidden" />
    <input id="hTaskType" type="hidden" value="1" />

    <form id="form1" runat="server">
        <label id="LblMsg" style="font-family: Calibri; font-size: 20px; color: red"></label>
        <table id="TblMain" style="font-family: Calibri; font-size: 12px; font-weight: bold; width: 100%">
            <tr>
                <td>
                    <table style="width: 100%">
                        <tr>
                            <td class="CHead" style="width: 20%">
                                <label id="lblHead" style="color: red; font-weight: bold; font-size: 16px;"></label>
                            </td>
                            <td style="width: 30%">&nbsp;</td>
                            <td style="width: 20%">&nbsp;</td>

                            <td style="width: 30%">&nbsp;</td>
                        </tr>
                        <tr>
                            <td class="CHead" style="width: 20%">Invoice#/Date
                            </td>
                            <td style="width: 30%">
                                <label id="lblChallanNo"></label>

                            </td>
                            <td style="width: 20%">
                                <label id="lblChallandate"></label>
                            </td>

                            <td style="width: 30%">
                                <label id="lblItemValue" style="font-weight: bold; color: red"></label>
                            </td>
                        </tr>
                        <tr>
                            <td class="CHead">
                                <label id="lblPartyHead"></label>
                            </td>
                            <td>
                                <label id="lblParty"></label>
                            </td>
                            <td class="CHead">Ship To
                            </td>
                            <td>
                                <label id="lblShipTo"></label>
                            </td>
                        </tr>
                        <tr>
                            <td class="CHead">Credit Note No.</td>
                            <td>
                                <label id="lblCreditNoteNo"></label>
                            </td>
                            <td class="CHead">Credit Note Dt.</td>
                            <td>
                                <input id="txtCreditNoteDt" type="text" readonly />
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
                        Part B
                                         <input type="radio" id="rdUpdate" name="rdUpdateType" value="1" checked="checked" />
                        <span class="checkmark"></span>
                    </label>

                    <label class="containerRadio">
                        Extend Validity
                                         <input type="radio" id="rdExtendValidity" name="rdUpdateType" value="2" />

                        <span class="checkmark"></span>
                    </label>

                    <label class="containerRadio">
                        Update Transporter
                                         <input type="radio" id="rdUPDATETRANSPORTER" name="rdUpdateType" value="3" />
                        <span class="checkmark"></span>

                    </label>

                    <%-- <label class="containerRadio">
                        Reject
                                         <input type="radio" id="rdReject" name="rdUpdateType" value="4" />
                        <span class="checkmark"></span>

                    </label>--%>
                    <hr style="border: none; height: 1px; background-color: gray" />
                </td>
            </tr>
            <tr>
                <td>
                    <table id="TblUpdate" style="width: 100%; vertical-align: top">
                        <tr>
                            <td>
                                <table style="width: 100%">
                                    <tr style="display: none;">
                                        <td style="width: 15%">Supply Type </td>
                                        <td style="width: 35%">
                                            <select id="ddlSupplyType" class="DropDown">
                                                <option value="OUTWARD">OUTWARD</option>
                                                <option value="INWARD">INWARD</option>
                                            </select>
                                        </td>
                                        <td style="width: 15%">Sub Type</td>
                                        <td style="width: 35%">
                                            <select id="ddlSubType" class="DropDown">
                                                <option value="Supply">Supply</option>
                                                <option value="Export">Export</option>
                                                <option value="Job Work" selected="selected">Job Work</option>
                                                <option value="SKD/CKD/Lots">SKD/CKD/Lots</option>
                                                <option value="Recipient Not Known">Recipient Not Known</option>
                                                <option value="For Ouen Use">For Ouen Use</option>
                                                <option value="Exhibition or Fairs">Exhibition or Fairs</option>
                                                <option value="Line Sales">Line Sales</option>
                                                <option value="Other">Other</option>
                                            </select></td>
                                    </tr>
                                    <tr style="display: none;">
                                        <td>Sub Supply desc
                                        </td>
                                        <td>
                                            <input id="txtSUBSUPPLYDESC" type="text" class="TxtNormal" /></td>
                                        <td></td>
                                        <td></td>
                                    </tr>
                                    <tr id="tr_transMode">
                                        <td style="width: 15%">Transport Mode
                                        </td>
                                        <td style="width: 35%">
                                            <select id="ddlTransMode" class="DropDown">
                                                <option value=""></option>
                                                <option value="1">Road</option>
                                                <option value="2">Rail</option>
                                                <option value="3">Air</option>
                                                <option value="4">Ship</option>
                                            </select>
                                        </td>
                                        <td style="width: 15%">Trans Distance
                                        </td>
                                        <td style="width: 35%">
                                            <input id="txtTransDistance" type="text" class="TxtNumeric" onkeypress="return restrictInput(this, event,  integerOnly,3);" /></td>

                                    </tr>
                                    <tr id="tr_transID">
                                        <td>Transporter Name
                                        </td>
                                        <td>
                                            <input id="txtTransporterName" type="text" class="TxtNormal" /></td>

                                        <td style="width: 15%">Transporter Id
                                        </td>
                                        <td style="width: 35%">
                                            <input id="txtTransporterId" type="text" class="TxtNormal" /></td>
                                    </tr>
                                    <tr id="tr_transDocNo">
                                        <td>Trans. Doc. No.
                                        </td>
                                        <td>
                                            <input id="txtTransDocNo" type="text" class="TxtNormal" /></td>
                                        <td>Trans. Doc. Date.
                                        </td>
                                        <td>
                                            <input id="txtTransDocDate" type="text" class="TxtDate" /></td>
                                    </tr>
                                    <tr id="tr_Or">
                                        <td colspan="4" style="text-align: center; font-weight: bold; font-family: Calibri; font-size: 15px; color: red;">OR
                                        </td>
                                    </tr>
                                    <tr id="tr_Vehicle">
                                        <td>Vehicle Type
                                        </td>
                                        <td>
                                            <select id="txtVehicleType" class="DropDown">
                                                <option value=""></option>
                                                <option value="R">Regular</option>
                                                <option value="O">ODC</option>
                                            </select>

                                            <%--<input id="txtVehicleType" type="text" class="TxtNormal" />--%>

                                        </td>

                                        <td>Vehicle No.
                                        </td>
                                        <td>
                                            <input id="txtVehicleNo" type="text" class="TxtNormal" />
                                        </td>



                                    </tr>

                                    <tr id="TrUpdateReasonRemark" style="display: none">
                                        <td colspan="4">
                                            <table style="width: 100%;">
                                                <tr>
                                                    <td style="width: 15%;">From Place
                                                    </td>
                                                    <td style="width: 35%;">
                                                        <input id="txtFromPlace" type="text" class="TxtNormal" />

                                                    </td>

                                                    <td style="width: 15%;">From State
                                                    </td>
                                                    <td style="width: 35%;">
                                                        <select id="DDLFromState" class="DropDown" name="D1">
                                                        </select>
                                                    </td>
                                                </tr>

                                                <tr id="tr_Consignment">
                                                    <td>From Pincode
                                                    </td>
                                                    <td>
                                                        <input id="txtFromPincode" type="text" class="TxtNormal" />

                                                    </td>

                                                    <td>Consignment Status
                                                    </td>
                                                    <td>
                                                        <select id="DDLConsignmentStatus" class="DropDown">
                                                            <option value="MOVEMENT">MOVEMENT</option>
                                                            <option value="TRANSIT">TRANSIT</option>
                                                        </select>
                                                    </td>
                                                </tr>


                                                <tr id="tr_Transit">
                                                    <td>Transit Type
                                                    </td>
                                                    <td>
                                                        <select id="DDLTransitType" class="DropDown">
                                                            <option value="ROAD">ROAD</option>
                                                            <option value="WAREHOUSE">WAREHOUSE</option>
                                                            <option value="OTHERS">OTHERS</option>
                                                            <option value="NONE">NONE</option>
                                                        </select>
                                                    </td>

                                                    <td>Add 1
                                                    </td>
                                                    <td>
                                                        <input id="txtAdd1" type="text" class="TxtNormal" />
                                                    </td>
                                                </tr>
                                                <tr id="tr_Add">
                                                    <td>Add 2
                                                    </td>
                                                    <td>
                                                        <input id="txtAdd2" type="text" class="TxtNormal" />
                                                    </td>
                                                    <td></td>
                                                    <td>
                                                        <input id="txtAdd3" type="text" style="display: none;" class="TxtNormal" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>Reason
                                                    </td>
                                                    <td>
                                                        <select id="DDLUpdateReason" class="DropDown">
                                                            <option value="BREAKDOWN">BREAKDOWN</option>
                                                            <option value="TRANSSHIPMENT">TRANSSHIPMENT</option>
                                                            <option value="OTHERS">OTHERS</option>
                                                            <option value="FIRST_TIME">FIRST_TIME</option>
                                                            <option value="NATURAL_CALAMITY">NATURAL_CALAMITY</option>
                                                            <option value="LAW_ORDER_SITUATION">LAW_ORDER_SITUATION</option>
                                                            <option value="ACCIDENT">ACCIDENT</option>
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
                                    </tr>
                                </table>
                            </td>
                        </tr>

                    </table>
                    <table id="TblCancel" style="display: none; width: 100%; vertical-align: top">
                        <tr>
                            <td>
                                <table style="width: 100%">
                                    <tr>
                                        <td>Reason
                                        </td>
                                        <td>
                                            <select id="ddlcancellationReason" class="DropDown" style="width: 250px;">
                                                <option value="1">Duplicate</option>
                                                <option value="3">DATA_ENTRY_MISTAKE</option>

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

        <div id="dv_Preview" style="display: none;">
            <div id="dv_Report"></div>
            <div>
                <input id="btnGen" value="Submit" type="button" class="Button" />
            </div>
        </div>

        <div id="dlg_EwayBil" style="display: none">
            <%-- <label id="lblPrintEwayBill">
                <input type="radio" id="RdPrintEwayBill" name="EwayTask" checked="checked" value="1" />
                Print Eway Bill
            </label>--%>
            <%--<label id="lblCancelEwayBill">
            <input type="radio" id="RdCancelEwayBill" name="EwayTask"  value="2"  /> Cancel Eway Bill
        </label>--%>

            <div id="DvPrintType">
                <label>
                    <input type="radio" id="RdPrintBasic" name="PrintType" checked="checked" value="BASIC" />
                    Basic
                </label>
                <label>
                    <input type="radio" id="RdPrintDetailed" name="PrintType" value="DETAILED" />
                    Detailed
                </label>
            </div>
        </div>
    </form>
</body>
</html>
