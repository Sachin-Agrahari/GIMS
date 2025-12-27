<%@ Page Language="C#" AutoEventWireup="true" Inherits="ExportOrder_UpDation_EwayBillAPI_Default2" CodeFile="Default.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script src="/JS/CommnUserControl/jquery-1.7.2.js"></script>
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />

    <link href="/JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/igCombo/modernizr-2.8.3.js"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.core.js"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.lob.js"></script>

<%--    <script src="/js/Package_Js/jquery-1.7.2.js"></script>
    <script src="/js/Package_Js/jquery-ui-1.9.2.custom.js"></script>
    <link href="/js/Package_Js/jquery-ui-1.9.2.custom.css" rel="stylesheet" />--%>

<%--    <link href="/js/Package_Js/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="/js/Package_Js/igCombo/infragistics.css" rel="stylesheet" />
    <script src="/js/Package_Js/igCombo/modernizr-2.8.3.js"></script>
    <script src="/js/Package_Js/igCombo/infragistics.core.js"></script>
    <script src="/js/Package_Js/igCombo/infragistics.lob.js"></script>--%>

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
        var URL = "Default.aspx";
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

                var TaskType = $("#hTaskType").val();
                if (TaskType == 0 || TaskType == 1) {
                    GenerateEwayBill();
                }
                    //else if (TaskType == 1) {

                    //    var page = "";

                    //    page = "http://192.168.41.4:84/Forms/GIMSEWAYBILL/DownloadEwayBill.aspx";
                    //    window.open(page, '_blank')
                    //}
                else if (TaskType == 2) {

                    CancelledEwayBill();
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


            $("#ddlSupplyType").change(function () {
                BindDocumentType(1, "");
            });

            $("#ddlSubType").change(function () {
                var SubType = $("#ddlSubType").find('option:selected').val();

                BindDocumentType(2, SubType);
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
        function OnLoadCallMethod(ChallanNo, Compcode, Matype, ChallanType, EwayBillNo, TaskType, LoginName, ApiPort, Invoice) {

            $("#txtTransporterName").autocomplete({

                source: function (request, response) {
                    var val = request.term;
                    $.ajax({
                        url: ApiPort + "/api/PTY_MT/Get?sLookUpString=" + val,
                        type: "GET",
                        success: function (data) {
                            response($.map(data, function (item) {
                                return { label: item.Alias, value: item.GST_No, City: item.City, State: item.State }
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
                  $('#txtTransporterfromplace').val(ui.item.City);
                  $('#txtTransporterfromstate').val(ui.item.State);

                  return false;
              }
              , focus: function (event, ui) {
                  event.preventDefault();
                  $("#txtTransporterName").val(ui.item.label);
              }
            });

            $("#hInvoice").val(Invoice);

            if (TaskType == 2) {
                $('#TblUpdate').hide();
                $('#TblCancel').show();
            }

            var SubType = $("#ddlSubType").find('option:selected').val();


            if (Matype == "P")
                $("#row_Prod").show();
            else
                $("#row_Prod").hide();

            $("#hdLoginName").val(LoginName);

            $("#hdChallanNo").val(ChallanNo);
            $("#hdCompcode").val(Compcode);
            $("#hdMatType").val(Matype);
            $("#hChallanType").val(ChallanType);
            $("#hEwayBillNo").val(EwayBillNo);
            $("#hTaskType").val(TaskType);
            $("#rdUpdate").prop('checked', true);

            if (ChallanType == 2) {
                $('#TrGenerateFields').show();
                $('.TrUpdateReasonRemark').show();

            }
            else if (TaskType == 1) {

                $('.TrUpdateReasonRemark').show();
            }
            else {
                $('#TrGenerateFields').hide();
                $('.TrUpdateReasonRemark').hide();
            }


            GetChallanDetail(ChallanNo, Compcode, Matype);


            $('#LblMsg').text('');

            //if (TaskType == 2) {
            //    CancelledEwayBill();
            //}
        }

        function BindDispatchFrom(CompanyID, Compcode) {

            $("#ddlDispatchFrom").empty();

            $.ajax({
                type: 'POST',
                url: URL + "/BindDispatchFrom",
                data: "{CompanyID:" + JSON.stringify(CompanyID) + "}",
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (response) {
                    $.each(response.d, function () {
                        if (this.Compcode == Compcode)
                            $("#ddlDispatchFrom").append("<option value='" + this.Compcode + "' selected='selceted' >" + this.PREMISES + "</option>");
                        else
                            $("#ddlDispatchFrom").append("<option value='" + this.Compcode + "'>" + this.PREMISES + "</option>");
                    });
                }
            });

        }

        function BindShipTo(ShipTo) {

            $("#ddlShipTo").empty();

            $.ajax({
                type: 'POST',
                url: URL + "/BindShipTo",
                data: "{PartyID:" + JSON.stringify(ShipTo) + "}",
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (response) {
                    //$.each(response.d, function () {

                    //    if (this.DataID == ShipTo)
                    //        $("#ddlShipTo").append("<option value='" + this.DataID + "' selected='selceted' >" + this.DataValue + "</option>");
                    //    else
                    //        $("#ddlShipTo").append("<option value='" + this.DataID + "'>" + this.DataValue + "</option>");
                    //});

                    $("#ddlShipTo").igCombo({
                        dataSource: response.d,
                        width: 250,
                        height: 28,
                        dropDownWidth: 250,
                        dropDownHeight: 300,
                        textKey: "DataValue",
                        valueKey: "DataID",
                        filteringType: "local",
                        filteringCondition: "contains",
                        //highlightMatchesMode: "contains",
                        placeHolder: "Please select a Item",
                        dropDownOrientation: "bottom",
                        headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;display:none'><input type='checkbox' id='ChkDDlProdCheckAll' onchange='CheckedAllItems(this,\"ddlLocation\");' /> Select All</label></div>",
                        footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                        //multiSelection: {
                        //    enabled: (MultiPremises == 1 ? true : false),
                        //    showCheckboxes: (MultiPremises == 1 ? true : false),
                        //},
                    });

                    $("#ddlShipTo").igCombo('value', ShipTo);
                }
            });

        }

        function GetSelectedItemValuefromDropDown(Dropdown) {
            var items = $("#" + Dropdown).igCombo('selectedItems');

            var checkedItems = "";
            var checkedText = "";
            if (items != null) {
                $.each(items, function (index) {
                    checkedItems = items[index].data.DataID
                });
                $("#" + Dropdown).attr('title', checkedText);
            }
            return checkedItems;
        }

        function BindDocumentType(Type, SubType) {

            var SupplyType = $("#ddlSupplyType").find('option:selected').val();
            var Matype = $("#hdMatType").val();

            if (Type == "1")
                $("#ddlSubType").empty();

            if (Type == "2")
                $("#ddlDocumentType").empty();

            $.ajax({
                type: 'POST',
                url: URL + "/BindDocumentType",
                data: "{Transaction_Type:" + JSON.stringify(SupplyType) + ",Transaction_Sub_Type:" + JSON.stringify(SubType)
                    + ",Matype:" + JSON.stringify(Matype) + " }",
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (response) {
                    $.each(response.d, function () {

                        if (Type == "1")
                            $("#ddlSubType").append("<option value='" + this.Transaction_Sub_Type + "'>" + this.Transaction_Sub_Type + "</option>");

                        if (Type == "2")
                            $("#ddlDocumentType").append("<option value='" + this.Document_Type + "'>" + this.Document_Type + "</option>");

                    });
                }
            });

        }

        function GetChallanDetail(ChallanNo, Compcode, Matype) {

            var Invoice = $("#hInvoice").val();

            $.ajax({
                type: 'POST',
                url: URL + "/GetChallanDetail",
                data: "{ChallanNo:" + JSON.stringify(ChallanNo) + ",Compcode:" + JSON.stringify(Compcode) + ",Matype:" + JSON.stringify(Matype) + ",Invoice:" + JSON.stringify(Invoice) + " }",
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (response) {
                    $.each(response.d, function () {

                        if (Invoice == 1) {
                            $("#lblChallanNo").text(this.InvNo);
                            $("#lblChallandate").text(this.Invdate);
                            $("#lblParty").text(this.receiver_name);
                        }
                        else {
                            $("#lblChallanNo").text(this.DocNo);
                            $("#lblChallandate").text(this.DocDate);
                            $("#lblParty").text(this.RecName);
                        }

                        $("#ddlTransMode").val(this.TransMode).find('option:selected');
                        $("#txtTransporterName").val(this.TransporterName);
                        $("#txtTransDocNo").val(this.TransDocNo);
                        $("#txtVehicleType").val(this.VehicleType).find('option:selected');
                        $("#txtTransporterId").val(this.TransporterId);
                        $("#txtTransDistance").val(this.TransDistance);
                        $("#txtTransDocDate").val(this.TransDocDate);
                        $("#txtSUBSUPPLYDESC").val(this.SUBSUPPLYDESC);

                        $("#txtVehicleNo").val(this.VehicleNo);

                        $("#txtRate").val(this.Cost);

                        $("#ddlGSTPer").val(this.GST_PER).find('option:selected');
                        $("#ddlSupplyType").val(this.SupplyType).find('option:selected');
                        $("#ddlSubType").val(this.SubType).find('option:selected');

                        BindDocumentType(2, this.SubType);

                        BindDispatchFrom(this.CompanyID, this.DisptachFrom);

                        BindShipTo(this.ShipTo);

                        if (Matype == 'T') {
                            $(".CshipTo").hide();
                            $(".ClassDispatchFrom").hide();
                        }
                        else
                            $(".CshipTo").show();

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
        function GenerateEwayBill() {


            var ChallanNo = $("#hdChallanNo").val();
            var Compcode = $("#hdCompcode").val();
            var Matype = $("#hdMatType").val();

            var TransMode = $("#ddlTransMode").find("option:selected").val();
            if (Matype == 'T')
                TransMode = $("#ddlTransMode").find("option:selected").text();

            var TransporterId = $("#txtTransporterId").val();
            var TransporterName = $("#txtTransporterName").val();
            var TransDistance = $("#txtTransDistance").val();
            var TransDocNo = $("#txtTransDocNo").val();
            var TransDocDate = $("#txtTransDocDate").val();
            var VehicleType = $("#txtVehicleType").find("option:selected").val();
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

            var PlaceOfChange = $("#txtPlaceOfChange").val();

            var Cost = $("#txtRate").val();
            var GST_PER = $("#ddlGSTPer").find('option:selected').val();

            var SupplyType = $("#ddlSupplyType").find('option:selected').val();
            var SubType = $("#ddlSubType").find('option:selected').val();
            var DocumentType = $("#ddlDocumentType").find('option:selected').val();

            var DispatchFrom = $("#ddlDispatchFrom").find('option:selected').val();
            var ShipTo = GetSelectedItemValuefromDropDown("ddlShipTo");// $("#ddlShipTo").find('option:selected').val();


            if (typeof DocumentType == "undefined") {
                alert("Select Document Type");
                return;
            }
            if ((Cost == "" || Cost == "0") && Matype == 'P') {
                alert("Enter Rate");
                return;
            }
            var Transpoter_from_place = $("#txtTransporterfromplace").val();
            var Transpoter_from_State = $("#txtTransporterfromstate").val();

            if (ShipTo == "0" && Matype != 'T') {
                alert("Select Ship To");
                return;
            }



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
                    + ",UpdateVehicleNo:" + JSON.stringify(UpdateVehicleNo) + ",EwayBillNo:" + JSON.stringify(EwayBillNo) + ",ChallanType:" + JSON.stringify(ChallanType)
                    + ",LoginName:" + JSON.stringify(LoginName) + ",Cost:" + JSON.stringify(Cost)
                    + ",GST_PER:" + JSON.stringify(GST_PER) + ",SupplyType:" + JSON.stringify(SupplyType)
                    + ",SubType:" + JSON.stringify(SubType) + ",DocumentType:" + JSON.stringify(DocumentType)
                    + ",DispatchFrom:" + JSON.stringify(DispatchFrom) + ",PlaceOfChange:" + JSON.stringify(PlaceOfChange)
                    + ",Transpoter_from_State:" + JSON.stringify(Transpoter_from_State) + ",Transpoter_from_place:" + JSON.stringify(Transpoter_from_place) + ",ShipTo:" + JSON.stringify(ShipTo) + " }",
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

                        $("#dlg_EwayBil").dialog({
                            title: "Option !",
                            width: 300,
                            height: 150,
                            resizable: false,
                            modal: true,
                            autoOpen: true,
                            buttons: {
                                "Ok": function () {
                                    $(this).dialog("close");

                                    var EwayTask = 1;//$("input[name='EwayTask']:checked").val();
                                    var PrintType = $("input[name='PrintType']:checked").val();

                                    var page = "";
                                    page = "http://192.168.41.4:84/Forms/GIMSEWAYBILL/DownloadEwayBill.aspx?ChallanNo=" + ChallanNo + "&CompCode=" + Compcode + "";
                                    page += "&MatType=" + Matype + "&PrintType=" + PrintType + "";
                                    window.open(page, '_blank');

                                },
                                "Cancel": function () {
                                    $(this).dialog("close");

                                }
                            }, position: ['center', 'center']

                        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");
                    }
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
            var VehicleType = $("#txtVehicleType").find("option:selected").val();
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
            var LoginName = $("#hdLoginName").val();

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
                    + ",UpdateVehicleNo:" + JSON.stringify(UpdateVehicleNo) + ",EwayBillNo:" + JSON.stringify(EwayBillNo) + ",ChallanType:" + JSON.stringify(ChallanType) +

                    ",LoginName:" + JSON.stringify(LoginName) + " }",
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (response) {
                    if (response.d == "2") {
                        $('#LblMsg').text("E-way Bill Cancelled");
                        $("#btnGenrate").hide();
                    }
                    else
                        $('#LblMsg').text(response.d);


                }
            });

        }
    </script>
</head>
<body>

    <input id="hdLoginName" type="hidden" />

    <input id="hdChallanNo" type="hidden" />
    <input id="hdCompcode" type="hidden" />
    <input id="hdMatType" type="hidden" />
    <input id="hChallanType" type="hidden" />
    <input id="hEwayBillNo" type="hidden" />
    <input id="hTaskType" type="hidden" value="1" />
    <input id="hInvoice" type="hidden" value="0" />

    <form id="form1" runat="server">
        <label id="LblMsg" style="font-family: Calibri; font-size: 20px; color: red"></label>
        <table id="TblMain" style="font-family: Calibri; font-size: 12px; font-weight: bold; width: 100%">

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
                    <table style="width: 100%; vertical-align: top">
                        <tr>
                            <td>
                                <table style="width: 100%">
                                    <tr>
                                        <td style="width: 20%">Challan#/Date
                                        </td>
                                        <td colspan="3">
                                            <label id="lblChallanNo"></label>
                                            /
                                <label id="lblChallandate"></label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 20%">Party
                                        </td>
                                        <td style="width: 30%">
                                            <label id="lblParty"></label>
                                        </td>
                                        <td style="width: 20%">Ship To
                                        </td>
                                        <td style="width: 30%">
                                            <div class="CshipTo">
                                                <select id="ddlShipTo" class="DropDown " style="width: 200px;">
                                                </select>
                                            </div>
                                        </td>
                                    </tr>
                                    <tr class="ClassDispatchFrom" >
                                        <td style="width: 20%">Dispatch From</td>
                                        <td style="width: 30%">
                                            <select id="ddlDispatchFrom" class="DropDown">
                                            </select>

                                        </td>
                                        <td style="width: 20%">&nbsp;</td>
                                        <td style="width: 30%">&nbsp;</td>
                                    </tr>
                                </table>

                            </td>
                        </tr>

                    </table>
                    <table id="TblUpdate" style="width: 100%; vertical-align: top">
                        <tr>
                            <td>
                                <table style="width: 100%">
                                    <tr>
                                        <td style="width: 20%">Supply Type </td>
                                        <td style="width: 30%">
                                            <select id="ddlSupplyType" class="DropDown">
                                                <option value="OUTWARD">OUTWARD</option>
                                                <option value="INWARD">INWARD</option>
                                            </select>
                                        </td>
                                        <td style="width: 20%">Sub Type</td>
                                        <td style="width: 30%">
                                            <select id="ddlSubType" class="DropDown">
                                                <option value="Supply">Supply</option>
                                                <option value="Export">Export</option>
                                                <option value="Job Work" selected="selected">Job Work</option>
                                                <option value="SKD/CKD/Lots">SKD/CKD/Lots</option>
                                                <option value="Recipient Not Known">Recipient Not Known</option>
                                                <option value="For Own Use">For Own Use</option>
                                                <option value="Exhibition or Fairs">Exhibition or Fairs</option>
                                                <option value="Line Sales">Line Sales</option>
                                                <option value="Others">Others</option>
                                            </select>
                                        </td>
                                    </tr>
                                    <tr>

                                        <td>Sub Supply desc
                                        </td>
                                        <td>
                                            <input id="txtSUBSUPPLYDESC" type="text" class="TxtNormal" /></td>
                                        <td>Document Type </td>
                                        <td>
                                            <select id="ddlDocumentType" class="DropDown">
                                            </select>
                                        </td>
                                    </tr>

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
                                        <td>Distance
                                        </td>
                                        <td>
                                            <input id="txtTransDistance" type="text" class="TxtNumeric" onkeypress="return restrictInput(this, event,  integerOnly,3);" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>Transporter Name
                                        </td>
                                        <td>
                                            <input id="txtTransporterName" type="text" class="TxtNormal" /></td>
                                        <td>Transporter Id
                                        </td>
                                        <td>
                                            <input id="txtTransporterId" type="text" class="TxtNormal" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>Transporter from place</td>
                                        <td>
                                            <input id="txtTransporterfromplace" type="text" class="TxtNormal" />
                                        </td>
                                        <td>Transporter from state</td>
                                        <td>
                                            <input id="txtTransporterfromstate" type="text" class="TxtNormal" /></td>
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
                                        <td colspan="4" style="text-align: center; font-weight: bold; font-family: Calibri; font-size: 15px; color: red;">OR
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>Vehicle Type
                                        </td>
                                        <td>

                                            <select id="txtVehicleType" class="DropDown">
                                                <option value="R">Regular</option>
                                                <option value="O">ODC</option>
                                            </select>

                                        </td>
                                        <td>Vehicle No.
                                        </td>
                                        <td>
                                            <input id="txtVehicleNo" type="text" class="TxtNormal" />
                                        </td>



                                    </tr>

                                    <tr id="row_Prod">
                                        <td style="font-family: Calibri; font-size: 12px; font-weight: bold">Rate                   
                                        </td>
                                        <td>
                                            <input id="txtRate" type="text" style="text-align: right" class="TxtNormal" onkeypress="return restrictInput(this, event, integerOnly);" /></td>
                                        <td style="font-family: Calibri; font-size: 12px; font-weight: bold">GST%                   
                                        </td>

                                        <td>
                                            <select id="ddlGSTPer" style="width: 143px;">
                                                <option value="0">0</option>
                                                <option value="5">5</option>
                                                <option value="12">12</option>
                                                <option value="18">18</option>
                                                <option value="28">28</option>
                                            </select>

                                        </td>
                                    </tr>


                                    <tr class="TrUpdateReasonRemark" style="display: none">
                                        <td>Update Reason
                                        </td>
                                        <td>
                                            <select id="DDLUpdateReason" class="DropDown">
                                                <option value="FIRST_TIME">FIRST_TIME</option>
                                                <option value="BREAKDOWN">BREAKDOWN</option>
                                                <option value="TRANSHIPMENT">TRANSHIPMENT</option>
                                                <option value="OTHERS">OTHERS </option>
                                            </select>
                                        </td>
                                        <td>Place of Change</td>
                                        <td>
                                            <input id="txtPlaceOfChange" type="text" class="TxtNormal" /></td>

                                    </tr>
                                    <tr class="TrUpdateReasonRemark" style="display: none">
                                        <td>Update Remark
                                        </td>
                                        <td colspan="3">
                                            <textarea id="TxtUpdateRemark" cols="30" style="width: 93%; resize: none" rows="2"></textarea>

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
                                                <option value="DUPLICATE">Duplicate</option>
                                                <option value="ORDER_CANCELLED">Order Cancelled</option>
                                                <option value="DATA_ENTRY_MISTAKE">Data Entry mistake</option>
                                                <option value="OTHERS">Others</option>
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
