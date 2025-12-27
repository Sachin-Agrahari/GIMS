<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.Master" AutoEventWireup="true" Inherits="ExportOrder_Entry_TestingReport_Lab_Testing" Codebehind="Lab_Testing.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <link rel="stylesheet" href="/JS/jqwidgets/styles/jqx.base.css" type="text/css" />
    <script type="text/javascript" src="/JS/jqwidgets/jqxcore.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxdata.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxbuttons.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxscrollbar.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxlistbox.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxcombobox.js"></script>

    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <link href="../../../../JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="../../../../JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="../../../../JS/CommnUserControl/igCombo/modernizr-2.8.3.js"></script>
    <script src="../../../../JS/CommnUserControl/igCombo/infragistics.core.js"></script>
    <script src="../../../../JS/CommnUserControl/igCombo/infragistics.lob.js"></script>

    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.src.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />

    <style type="text/css">
        .ui-widget-overlay {
            opacity: .7;
        }

        .jqx-fill-state-normal {
            -moz-box-sizing: content-box;
            box-sizing: content-box;
            -ms-touch-action: none;
            font-family: Verdana,Arial,sans-serif;
            font-style: normal;
            font-size: 13px;
            border-color: #aaa;
            background: #dfeffc !important;
        }

        .CHeading {
            font-weight: bold;
            font-size: 12px;
        }

        #LblMainHead {
            font-weight: bold;
            font-size: 15px;
        }

        .CtextboxTop {
            font-family: Calibri;
            font-size: 12px;
            border: 1px solid gray;
            border-radius: 5px;
            height: 25px;
            width: 100px;
        }

        .Ctextbox {
            font-family: Calibri;
            font-size: 12px;
            border: 1px solid gray;
            border-radius: 5px;
            height: 25px;
            width: 188px;
        }

        .Ctextboxpart {
            font-family: Calibri;
            font-size: 12px;
            border: 1px solid gray;
            border-radius: 5px;
            height: 25px;
            width: 190px;
        }

        .CtextboxLong {
            font-family: Calibri;
            font-size: 12px;
            border: 1px solid gray;
            border-radius: 5px;
            height: 25px;
            width: 720px;
        }
    </style>
    <script type="text/javascript">
        var URL = "Lab_Testing.aspx";
        var digitsOnly = /[1234567890]/g;
        var integerOnly = /[0-9\.]/g;
        var alphaOnly = /[A-Za-z]/g;
        var usernameOnly = /[0-9A-Za-z\._-]/g;

        $(document).ready(function () {
            $('#TxtEmail').keyup(function (e) {
                var EmailId = $('#TxtEmail').val();
                var NoOfmail = (EmailId.match(/@/g) || []).length;

                if (NoOfmail > 1) {
                    alert('Only One Email Id allowed ,Please enter other box !');
                    var Email1 = EmailId.slice(0, -1);
                    $('#TxtEmail').val(Email1);
                }

                if (e.which == 50) {
                    $('#TxtEmail').val(EmailId + 'richagroup.com');
                }


                var emailReg = /^([\w-\.]+@([\w-]+\.)+[\w-]{2,4})?$/;
                EmailId = $('#TxtEmail').val();

                if (!emailReg.test(EmailId)) {
                    $('#TxtEmail').css("color", 'red');
                }
                else {
                    $('#TxtEmail').css('color', '');
                }


            });
            $('#TxtEmail1').keyup(function (e) {
                var Email = $(this).val();

                if (e.which == 50) {
                    $('#TxtEmail1').val(Email + 'richagroup.com');
                }

                Email = $(this).val();
                var emailReg = /^([\w-\.]+@([\w-]+\.)+[\w-]{2,4})?$/;

                if (!emailReg.test(Email)) {
                    $('#TxtEmail1').css("color", 'red');
                }
                else {
                    $('#TxtEmail1').css('color', '');
                }

            });
            $(document).delegate("#Dv_Buyer", "igcomboselectionchanged", function (evt, ui) {
                var Buyer = "0";
                Buyer = GetSelectedValue("Dv_Buyer");
                BindStyle(Buyer);
            });
            $(document).delegate("#Dv_Style", "igcomboselectionchanged", function (evt, ui) {
                var Style = GetSelectedValue("Dv_Style");
                BindMultiKeyNoApi('Dv_KeyNo', Style, 0, 0, { checkboxes: false, OrderType: 1, width: 193, height: 28, dropDownHeight: 500, placeHolder: "Select KeyNumber" });

                setTimeout(function () {
                    var KeyNo = GetSelectedValue("Dv_KeyNo");
                    BindOrderDetail(KeyNo);
                }, 500);
            });
            $(document).delegate("#Dv_KeyNo", "igcomboselectionchanged", function (evt, ui) {
                var KeyNo = GetSelectedValue("Dv_KeyNo");
                BindOrderDetail(KeyNo);
            });
            $("#Btnsave").click(function () {
                var Email = $('#TxtEmail').val().split('@');
                var Email1 = $('#TxtEmail1').val().split('@');

                if (Email.length > 1) {
                    var EmailDot = Email[1].match(/\./g).length;
                    if (EmailDot > 1) {
                        alert('First Email Id  invalid ! Please check and correct it')
                        return;
                    }
                    if (Email[1].toUpperCase() != "RICHAGROUP.COM") {
                        alert('First Email Id  Domain invalid ! Please check and correct it')
                        return;
                    }
                }
                if (Email1.length > 1) {
                    var Email1Dot = Email1[1].match(/\./g).length;
                    if (Email1Dot > 1) {
                        alert('Second Email Id  invalid ! Please check and correct it')
                        return;
                    }
                    if (Email1[1].toUpperCase() != "RICHAGROUP.COM") {
                        alert('Second Email Id  Domain invalid ! Please check and correct it')
                        return;
                    }
                }

                var Dv_Buyer = GetSelectedValue("Dv_Buyer");
                var Dv_Style = GetSelectedValue("Dv_Style");
                var Dv_KeyNo = GetSelectedValue("Dv_KeyNo");

                var Report_Type = GetSelectedValue("dvReportType");

                if (Dv_Buyer == "" || Dv_Buyer == "0") {
                    alert("Select Buyer");
                    return;
                }

                var StyleText = $("#Dv_Style").igCombo("text");

                if (StyleText.trim() == "") {
                    alert("Select Style");
                    return;
                }

                $("#Btnsave").hide();


                var testing_Class = GetAllData();


                var CompCode = $("#HCompCode").val();
                var LoginName = $("#HLoginName").val();

                var Mode = "0";
                if ($("#Btnsave").val() != "Save")
                    Mode = "1";

                $.ajax({
                    type: "POST",
                    url: URL + "/Save",
                    contentType: "application/json; charset=utf-8",
                    data: "{ testing_Class:" + JSON.stringify(testing_Class) + ",CompCode:" + JSON.stringify(CompCode)
                        + ",LoginName:" + JSON.stringify(LoginName) + ",Mode:" + JSON.stringify(Mode) + "}",

                    dataType: "json",
                    success: function (response) {
                        var RetData = response.d;
                        var splitData = RetData.split("$");
                        var Ret1 = parseInt(splitData[0]);
                        var Ret2 = splitData[1];
                        if (Ret1 > 0) {
                            alert('Record saved successfully ! New Request# is ( ' + Ret2 + ' )');
                            printDiv('DVPrintRequest');
                            location.reload();
                        }
                        else {
                            alert('Error Occured,Please check your data !');
                            $("#Btnsave").show();
                        }
                    },
                    failure: function (errMsg) {
                        $('#errorMessage').text(errMsg);
                    }
                });

            });
            $('#BtnOpen').click(function () {
                OpenEditDialog();
            });
            $('#BtnSearch').click(function () {
                BindOpenGrid();
            });
            $("#BtnShow").click(function () {
                $("#DVOpenDialog").dialog('close');
                $("#Btnsave").show();
                var idDetails = jQuery("#TblTReqOpen").getDataIDs();

                var Request_No = "";

                for (var j = 0; j < idDetails.length; j++) {
                    var ids = idDetails[j];
                    var Checked = $("#ChkSelect-" + ids).is(':checked');

                    if (Checked) {
                        Request_No = $('#TblTReqOpen').jqGrid('getCell', ids, 'RequestNo');
                    }
                }

                $.ajax({
                    type: "GET",
                    url: URL + "/BindDetail",
                    contentType: "application/json; charset=utf-8",
                    data: { Request_No: JSON.stringify(Request_No) },
                    dataType: "json",
                    success: function (response) {

                        $.each(response.d, function () {
                            var ArrStyle = this.Style.split(',');
                            //var ArrStyle = "123219,116341".split(',');

                            var Buyer = this.Buyer;
                            BindStyle(Buyer);

                            $("#TxtRequestNo").val(this.Requestno);
                            $("#TxtLoginDate").val(this.LoginDate);
                            $("#TxtEmail").val(this.EmailId);
                            $("#TxtEmail1").val(this.EmailId1);
                            $("#TxtContactNo").val(this.ContactNo);

                            $("#Dv_Buyer").igCombo("value", Buyer);

                            $('#TxtSampleType').val(this.SampleType);
                            $('#TxtSampleDesc').val(this.SampleDesc);
                            $('#TxtTypeofTesting').val(this.TypeofTesting);
                            $('#TxtStyleDetails').val(this.StyleDetails);
                            $("#DVFabric").jqxComboBox('val', this.Fabric);
                            $("#DVColour").jqxComboBox('val', this.Colour);
                            $("#DVPrint").jqxComboBox('val', this.Print);
                            $('#TxtNoOfSamples').val(this.NoOfSamples);
                            $('#TxtSAPCode').val(this.SAPCode);
                            $('#TxtSeason').val(this.Season);

                            $('#TxtEndProduct').val(this.EndProduct);
                            $('#TxtLabelledfibrecontent').val(this.Labelledfibrecontent);
                            $('#TxtWashCare').val(this.WashCare);
                            $('#TxtWashorDryclean').val(this.WashorDryclean);
                            $('#TxtTestPackageDetails').val(this.TestPackageDetails);
                            $('#TxtFullorpartialpackage').val(this.Fullorpartialpackage);
                            $('#TxtRemarks').val(this.Remarks);
                            $('#TxtSubmittedBy').val(this.SubmittedBy);
                            $('#TxtPrevReport').val(this.PrevReport);

                            $("#Btnsave").val("Update");

                            setTimeout(function () {
                                $("#Dv_Style").igCombo('value', ArrStyle);

                            }, 1400);
                            //setTimeout(function () {

                            //    for (var i = 0; i < ArrStyle.length; i++) {
                            //        $("#Dv_Style").igCombo('value', ArrStyle[i]);
                            //    }
                            //}, 1800);

                            var jsonKeyNo = [{ DataValue: this.KeyNo, DataID: this.KeyNo }]
                            $("#Dv_KeyNo").igCombo({
                                width: 193, height: 28, dataSource: jsonKeyNo,
                                textKey: "DataValue",
                                valueKey: "DataID"
                            });


                            $("#Dv_KeyNo").igCombo("value", this.KeyNo);
                            $("#DVVendor").igCombo("value", this.Vendor);
                            $("#TxtBrand").val(this.Brand);

                            $('#TxtSpecificCode').val(this.SpecificCode);


                            var Washing = this.Washing;
                            $.each($("input[name='ChkWashing']"), function () {
                                var SVale = $(this).val();
                                if (Washing.toString().indexOf(SVale) != -1)
                                    $(this).prop('checked', true);
                            });

                            $('#TxtWashingOther').val(this.Washing_Other);

                            var TestMethod = this.TestMethod;
                            $.each($("input[name='ChkTestmethod']"), function () {
                                var SVale = $(this).val();
                                if (TestMethod.toString().indexOf(SVale) != -1)
                                    $(this).prop('checked', true);
                            });

                            $('#TxtTestMethodOther').val(this.TestMethod_Other);

                            if (this.ConformityRequired == 'Y')
                                $("#RDConformityRequiredY").prop('checked', true);

                            if (this.DecisionRoleApplied == 'Y')
                                $("#RDDecisionRoleAppliedY").prop('checked', true);

                            var TestMethod1 = this.TestMethod1;
                            $.each($("input[name='ChkTestMethod1']"), function () {
                                var SVale = $(this).val();
                                if (TestMethod1.toString().indexOf(SVale) != -1)
                                    $(this).prop('checked', true);
                            });

                            var TestMethod2 = this.TestMethod2;
                            $.each($("input[name='ChkTestMethod2']"), function () {
                                var SVale = $(this).val();
                                if (TestMethod2.toString().indexOf(SVale) != -1)
                                    $(this).prop('checked', true);
                            });


                            var TestMethod3 = this.TestMethod3;
                            $.each($("input[name='ChkTestMethod3']"), function () {
                                var SVale = $(this).val();
                                if (TestMethod3.toString().indexOf(SVale) != -1)
                                    $(this).prop('checked', true);
                            });
                            var TestMethod4 = this.TestMethod4;
                            $.each($("input[name='ChkTestMethod4']"), function () {
                                var SVale = $(this).val();
                                if (TestMethod4.toString().indexOf(SVale) != -1)
                                    $(this).prop('checked', true);
                            });


                        });
                    },
                    failure: function (errMsg) {
                        $('#errorMessage').text(errMsg);
                    }
                });
            });
            $('#BtnNew').click(function () {
                location.reload();
            });
            $("#BtnPrint").click(function () {
                var Request_No = "";
                Request_No = $('#TxtRequestNo').val();
                $('#DVPrintRequest').html('');
                $.ajax({
                    type: "GET",
                    url: URL + "/BindDetail",
                    contentType: "application/json; charset=utf-8",
                    data: { Request_No: JSON.stringify(Request_No) },
                    dataType: "json",
                    success: function (response) {
                        var Strtable = '';
                        $.each(response.d, function () {
                            Strtable = '<br/><br/>';
                            Strtable += '<table style="width: 100%;">';
                            Strtable += '<tr>';
                            Strtable += '<td colspan="4">';

                            Strtable += '<table style="width: 100%">';
                            Strtable += '<tr>';
                            Strtable += '<td colspan="4" style="text-align:center;font-size:25px;">';
                            Strtable += '<label id="LblMainHead" style="text-align:center;font-size:25px;">LAB Testing Form </label>';
                            Strtable += '</td>';
                            Strtable += '</tr>';

                            Strtable += '<tr>';
                            Strtable += '<td colspan="4" style="text-align:center;font-size:20px;">';
                            Strtable += '<br/>';
                            Strtable += '</td>';
                            Strtable += '</tr>';

                            Strtable += '<tr>';
                            Strtable += '<td class="CHeading">Request No.';
                            Strtable += '    ' + this.Requestno + '';
                            Strtable += '</td>';
                            Strtable += '<td class="CHeading">';
                            Strtable += '          Login Date';
                            Strtable += '        ' + this.LoginDate + '';
                            Strtable += '</td>';
                            Strtable += '<td colspan="2">';
                            Strtable += '</td>';

                            Strtable += '</tr>';
                            Strtable += '</table>';
                            Strtable += '</td>';
                            Strtable += '</tr>';

                            Strtable += '<tr>';
                            Strtable += '<td colspan="4">';
                            Strtable += '<hr style="border: none; height: 1px; background-color: gray" />';
                            Strtable += '</td>';
                            Strtable += '</tr>';
                            Strtable += '<tr>';
                            Strtable += '<td class="CHeading">Submitted by</td>';
                            Strtable += '<td>';
                            Strtable += '' + this.SubmittedBy + '';
                            Strtable += '</td>';
                            Strtable += '<td class="CHeading">Prev. Report No.(if any) </td>';
                            Strtable += '<td>';
                            Strtable += '' + this.PrevReport + '';
                            Strtable += '</td>';
                            Strtable += '</tr>';
                            Strtable += '<tr>';
                            Strtable += '<td class="CHeading">Buyer</td>';
                            Strtable += '<td>';
                            Strtable += '' + this.BuyerName + '';
                            Strtable += '</td>';
                            Strtable += '<td class="CHeading">Style</td>';
                            Strtable += '<td>';
                            Strtable += '' + this.StyleNo + '';
                            Strtable += '</td>';

                            Strtable += '</tr>';
                            Strtable += '<tr>';
                            Strtable += '<td class="CHeading">Key#</td>';
                            Strtable += '<td>';
                            Strtable += '' + this.KeyNo + '';
                            Strtable += '</td>';
                            Strtable += '<td class="CHeading">Brand Name</td>';
                            Strtable += '<td>';
                            Strtable += '' + this.Brand + '';
                            Strtable += '</td>';
                            Strtable += '</tr>';
                            Strtable += '<tr>';
                            Strtable += '<td class="CHeading">Specific Code (if any)</td>';
                            Strtable += '<td colspan="3">';
                            Strtable += '' + this.SpecificCode + '';
                            Strtable += '</td>';
                            Strtable += '</tr>';
                            Strtable += '<tr>';
                            Strtable += '<td class="CHeading">Vendor</td>';
                            Strtable += '<td colspan="3">';
                            Strtable += '' + this.VendorName + '';
                            Strtable += '</td>';
                            Strtable += '</tr>';
                            Strtable += '<tr>';
                            Strtable += '<td class="CHeading">Sample Type</td>';
                            Strtable += '<td colspan="3">';
                            Strtable += '' + this.SampleType + '';
                            Strtable += '</td>';
                            Strtable += '</tr>';
                            Strtable += '<tr>';
                            Strtable += '<td class="CHeading">Sample Description</td>';
                            Strtable += '<td colspan="3">';
                            Strtable += '' + this.SampleDesc + '';
                            Strtable += '</td>';
                            Strtable += '</tr>';
                            Strtable += '<tr>';
                            Strtable += '<td class="CHeading">Type of Testing</td>';
                            Strtable += '<td colspan="3">';
                            Strtable += '' + this.TypeofTesting + '';
                            Strtable += '</td>';
                            Strtable += '</tr>';
                            Strtable += '<tr>';
                            Strtable += '<td class="CHeading">Style Details</td>';
                            Strtable += '<td colspan="3">';
                            Strtable += '' + this.StyleDetails + '';
                            Strtable += '</td>';
                            Strtable += '</tr>';
                            Strtable += '<tr>';
                            Strtable += '<td class="CHeading">Colour</td>';
                            Strtable += '<td>';
                            Strtable += '' + this.ColourName + '';
                            Strtable += '</td>';
                            Strtable += '<td class="CHeading">Print</td>';
                            Strtable += '<td>';
                            Strtable += '' + this.PrintName + '';
                            Strtable += '</td>';

                            Strtable += '</tr>';
                            Strtable += '<tr>';
                            Strtable += '<td class="CHeading">No. Of Samples</td>';
                            Strtable += '<td colspan="3">';
                            Strtable += '' + this.NoOfSamples + '';
                            Strtable += '</td>';
                            Strtable += '</tr>';
                            Strtable += '<tr>';
                            Strtable += '<td class="CHeading">Sap Code</td>';
                            Strtable += '<td colspan="3">';
                            Strtable += '' + this.SAPCode + '';
                            Strtable += '</td>';
                            Strtable += '</tr>';
                            Strtable += '<tr>';
                            Strtable += '<td class="CHeading">Season</td>';
                            Strtable += '<td colspan="3">';
                            Strtable += '' + this.Season + '';
                            Strtable += '</td>';
                            Strtable += '</tr>';
                            Strtable += '<tr>';
                            Strtable += '<td class="CHeading">End Product</td>';
                            Strtable += '<td colspan="3">';
                            Strtable += '' + this.EndProduct + '';
                            Strtable += '</td>';
                            Strtable += '</tr>';
                            Strtable += '<tr>';
                            Strtable += '<td class="CHeading">Labelled fibre content</td>';
                            Strtable += '<td colspan="3">';
                            Strtable += '' + this.Labelledfibrecontent + '';
                            Strtable += '</td>';
                            Strtable += '</tr>';
                            Strtable += '<tr>';
                            Strtable += '<td></td>';
                            Strtable += '<td></td>';
                            Strtable += '<td></td>';
                            Strtable += '<td></td>';
                            Strtable += '</tr>';
                            Strtable += '<tr>';
                            Strtable += '<td class="CHeading">Wash Care</td>';
                            Strtable += '<td>';
                            Strtable += '' + this.WashCare + '';
                            Strtable += '</td>';
                            Strtable += '<td class="CHeading">Wash or Dryclean</td>';
                            Strtable += '<td>';
                            Strtable += '' + this.WashorDryclean + '';
                            Strtable += '</td>';
                            Strtable += '</tr>';
                            Strtable += '<tr>';
                            Strtable += '<td></td>';
                            Strtable += '<td></td>';
                            Strtable += '<td></td>';
                            Strtable += '<td></td>';
                            Strtable += '</tr>';
                            Strtable += '<tr>';
                            Strtable += '<td class="CHeading">Test Package Details</td>';
                            Strtable += '<td>';
                            Strtable += '' + this.TestPackageDetails + '';
                            Strtable += '</td>';
                            Strtable += '<td class="CHeading">Full or partial package</td>';
                            Strtable += '<td>';
                            Strtable += '' + this.Fullorpartialpackage + '';
                            Strtable += '</td>';
                            Strtable += '</tr>';
                            Strtable += '<tr>';
                            Strtable += '<td></td>';
                            Strtable += '<td></td>';
                            Strtable += '<td></td>';
                            Strtable += '<td></td>';
                            Strtable += '</tr>';
                            Strtable += '<tr>';
                            Strtable += '<td class="CHeading">Remarks (if any) </td>';
                            Strtable += '<td colspan="3">';
                            Strtable += '' + this.Remarks + '';
                            Strtable += '</td>';
                            Strtable += '</tr>';
                            Strtable += '</table>';



                            $('#DVPrintRequest').append(Strtable);

                            printDiv('DVPrintRequest');
                        });
                    },
                    failure: function (errMsg) {
                        $('#errorMessage').text(errMsg);
                    }
                });
            });
            $(document).delegate("#DVVendorList", "igcomboselectionchanged", function (evt, ui) {
                var Vendor = $("#DVVendorList").igCombo('value');
                if (Vendor == 80) {
                    $("#DVVendor").igCombo('value', Vendor);
                    $('#DvVendorList').dialog("close");
                }
                else if (Vendor == "Class_A_and_F") {
                    window.location.replace("../TestingReport/Default2.aspx");
                }
                else if (Vendor == "Class_Belk_Trim") {
                    window.location.replace("../TestingReport/Default3.aspx");
                }
                else if (Vendor == "Class_Belk_Apparel") {
                    window.location.replace("../TestingReport/Default4.aspx");
                }
                else if (Vendor == "Class_Chico") {
                    window.location.replace("../TestingReport/Default.aspx?ReportClass=Class_Chico");
                }
                else if (Vendor == "Class_JILL") {
                    window.location.replace("../TestingReport/Default.aspx?ReportClass=Class_JILL");
                }
                else if (Vendor == "Class_JCREW") {
                    window.location.replace("../TestingReport/Default.aspx?ReportClass=Class_JCREW");
                }
                else if (Vendor == "Class_Nordstrom") {
                    window.location.replace("../TestingReport/Default5.aspx");
                }
            });
        });

        function OnLoadCallMethod(CompCode, LoginName, ReportClass) {

            $("#HCompCode").val(CompCode);
            $("#HLoginName").val(LoginName);
            $("#TxtSubmittedBy").val(LoginName);

            $('#TxtLoginDate').datepicker({
                dateFormat: 'dd-M-yy',
                autoOpen: false,
            }).datepicker("setDate", "0");
            GenerateRequestNo();
            BindVendor();
            BindFabric();
            BindColour();
            BindPrint();

            BindBuyer(ReportClass);
            $("#Dv_Style").igCombo({
                dataSource: null,
                textKey: "DataValue",
                valueKey: "DataID",
                width: 193,
                height: 28,
                allowCustomValue: true,
                locale: { placeHolder: "Select Style" }
            });
            $("#Dv_KeyNo").igCombo({ width: 193, height: 28, dataSource: null });


            $("#DvVendorList").dialog({
                autoOpen: true,
                modal: true,
                draggable: false,
                resizable: false,
                width: 500,
                height: 95,
                position: ['center', 'center'],
                title: 'Please Select one Party !',
            }).prev(".ui-dialog-titlebar").css("display", "none");


        }
        function GenerateRequestNo() {

            var CompCode = $("#HCompCode").val();
            var Requestdate = $("#TxtLoginDate").val();

            $.ajax({
                type: 'POST',
                url: URL + "/GenerateRequestNo",
                data: "{ CompCode:" + JSON.stringify(CompCode) + ",Date:" + JSON.stringify(Requestdate) + "}",
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (response) {
                    $("#TxtRequestNo").val(response.d);
                }
            });
        }
        function BindBuyer(ReportType) {

            $.ajax(
            {
                type: "GET",
                url: URL + "/BindBuyer",
                contentType: "application/json; charset=utf-8",
                data: {
                    BindType: JSON.stringify(ReportType)
                },
                dataType: "json",
                async: true, // Back Space problem load error page when false it
                success: function (response) {

                    var sou = response.d;

                    var options = {
                        dataSource: sou,
                        width: 193,
                        height: 28,
                        dropDownWidth: 250,
                        dropDownHeight: 400,
                        textKey: "DataValue",
                        valueKey: "DataID",
                        filteringType: "local",
                        visibleItemsCount: 15,
                        filteringCondition: "startsWith",
                        autoSelectFirstMatch: false,
                        footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                        multiSelection: {
                            enabled: false,
                            showCheckboxes: false,
                        },
                        locale: { placeHolder: "Select Buyer" }
                    };

                    $("#Dv_Buyer").igCombo(options);



                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });
        }
        function BindOrderDetail(KeyNo) {

            $.ajax({
                type: "GET",
                url: URL + "/BindOrderDetail",
                contentType: "application/json; charset=utf-8",
                data: { KeyNo: JSON.stringify(KeyNo) },
                dataType: "json",
                success: function (response) {
                    $.each(response.d, function () {
                        $("#TxtBrand").val(this.Brand);
                        $("#TxtSeason").val(this.Season);
                    });
                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });

        }
        function GetSelectedValue(Dropdown) {

            var SelectedValue = '0';
            var items = $("#" + Dropdown).igCombo('selectedItems');

            if (items != null) {
                $.each(items, function (index) {
                    if (Dropdown == "Dv_Party")
                        SelectedValue = items[index].data.DataId;
                    else
                        SelectedValue = items[index].data.DataID;
                });
            }
            return SelectedValue;
        }
        function GetSelectedMultiValue(Dropdown) {

            var SelectedValue = '';
            var items = $("#" + Dropdown).igCombo('selectedItems');

            if (items != null) {
                $.each(items, function (index) {
                    SelectedValue += items[index].data.DataID + ",";
                });
            }
            return SelectedValue;
        }
        function GetAllData() {

            var GridJdata = new Array();
            var ArrCount = 0;

            var Fabric = "", FabricId = 0;
            if ($("#DVFabric").jqxComboBox('getSelectedItem') != null) {
                Fabric = $("#DVFabric").jqxComboBox('getSelectedItem').label;
                FabricId = $("#DVFabric").jqxComboBox('val');
            }
            var Colour = "", ColourId = 0;
            if ($("#DVColour").jqxComboBox('getSelectedItem') != null) {
                Colour = $("#DVColour").jqxComboBox('getSelectedItem').label;
                ColourId = $("#DVColour").jqxComboBox('val');
            }

            var Print = "", PrintId = 0;
            if ($("#DVPrint").jqxComboBox('getSelectedItem') != null) {
                Print = $("#DVPrint").jqxComboBox('getSelectedItem').label;
                PrintId = $("#DVPrint").jqxComboBox('val');
            }

            var AllWashing = '';
            $.each($("input[name='ChkWashing']:checked"), function () {
                AllWashing += $(this).val() + ',';
            });

            var AllTestmethod = '';
            $.each($("input[name='ChkTestmethod']:checked"), function () {
                AllTestmethod += $(this).val() + ',';
            });

            var AllTestmethod1 = '';
            $.each($("input[name='ChkTestMethod1']:checked"), function () {
                AllTestmethod1 += $(this).val() + ',';
            });
            var AllTestmethod2 = '';
            $.each($("input[name='ChkTestMethod2']:checked"), function () {
                AllTestmethod2 += $(this).val() + ',';
            });

            var AllTestmethod3 = '';
            $.each($("input[name='ChkTestMethod3']:checked"), function () {
                AllTestmethod3 += $(this).val() + ',';
            });

            var AllTestmethod4 = '';
            $.each($("input[name='ChkTestMethod4']:checked"), function () {
                AllTestmethod4 += $(this).val() + ',';
            });

            var StyleText = $("#Dv_Style").igCombo("text");

            GridJdata[ArrCount] = {
                "Requestno": $('#TxtRequestNo').val()
                , "LoginDate": $('#TxtLoginDate').val()
                , "SubmittedBy": $('#TxtSubmittedBy').val()
                , "EmailId": $('#TxtEmail').val()
                , "EmailId1": $('#TxtEmail1').val()
                , "ContactNo": $('#TxtContactNo').val()
                , "PrevReport": $('#TxtPrevReport').val()
                , "Buyer": GetSelectedValue("Dv_Buyer")
                , "Style": GetSelectedValue("Dv_Style")
                , "StyleText": StyleText
                , "KeyNo": GetSelectedValue("Dv_KeyNo")
                , "Brand": $('#TxtBrand').val()
                , "SpecificCode": $('#TxtSpecificCode').val()
                 , "Vendor": GetSelectedValue("DVVendor") //$('#TxtVendor').val()
                 , "SampleType": $('#TxtSampleType').val()
                , "SampleDesc": $('#TxtSampleDesc').val()
                , "TypeofTesting": $('#TxtTypeofTesting').val()
                , "StyleDetails": $('#TxtStyleDetails').val()
                , "Fabric": FabricId
                , "Colour": ColourId
                , "Print": PrintId
                , "NoOfSamples": $('#TxtNoOfSamples').val()
                , "SAPCode": $('#TxtSAPCode').val()
                , "Season": $('#TxtSeason').val()
                , "Season": $('#TxtSeason').val()
                , "EndProduct": $('#TxtEndProduct').val()
                , "Labelledfibrecontent": $('#TxtLabelledfibrecontent').val()
                , "WashCare": $('#TxtWashCare').val()
                , "WashorDryclean": $('#TxtWashorDryclean').val()
                , "TestPackageDetails": $('#TxtTestPackageDetails').val()
                , "Fullorpartialpackage": $('#TxtFullorpartialpackage').val()
                , "Remarks": $('#TxtRemarks').val()
                , "Washing": AllWashing
                , "Washing_Other": $('#TxtWashingOther').val()
                , "TestMethod": AllTestmethod
                , "TestMethod_Other": $('#TxtTestMethodOther').val()
                , "TestMethod1": AllTestmethod1
                , "TestMethod2": AllTestmethod2
                , "TestMethod3": AllTestmethod3
                , "TestMethod4": AllTestmethod4
                , "ConformityRequired": $('input[type=radio][name="RD_NConformityRequired"]:checked').val()
                , "DecisionRoleApplied": $('input[type=radio][name="RD_NDecisionRoleApplied"]:checked').val()
            }
            alert($('input[type=radio][name="RD_NConformityRequired"]:checked').val());

            ArrCount += 1;
            return GridJdata;
        }
        function OpenEditDialog() {
            BindOpenGrid();

            $("#DVOpenDialog").dialog({
                autoOpen: true,
                modal: true,
                draggable: false,
                resizable: false,
                width: 780,
                height: 370,
                position: ['center', 'center'],
                title: 'Open Request',
            }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
        }
        function BindOpenGrid() {

            var Compcode = $("#HCompCode").val();
            var ReqestNo = $("#TxtSearchReqEdit").val().trim();
            var StyleNo = $("#TxtSearchReqStyle").val().trim();

            var ReportType = "";

            $('#TblTReqOpen').jqGrid('GridUnload');
            $("#TblTReqOpen").jqGrid({
                url: URL + "/BindSearch",
                mtype: 'POST',
                datatype: 'json',
                loadonce: false,
                serializeGridData: function (getData) {

                    return JSON.stringify(getData);
                },
                ajaxGridOptions: { contentType: "application/json" },
                postData: {
                    Compcode: Compcode, ReqestNo: ReqestNo, StyleNo: StyleNo, ReportType: ReportType
                },
                colNames: ['', 'Request No#', 'Request Date', 'Buyer', 'Style', 'Key Number', 'Expected Date'],
                colModel: [
                            { name: 'Select', index: 'Select', align: 'center', width: 15, formatter: ChkSelect },
                            { name: 'RequestNo', index: 'RequestNo', align: 'left', width: 100 },
                            { name: 'Request_dt', index: 'Request_dt', align: 'center', width: 100 },
                            { name: 'Buyer', index: 'Buyer', align: 'left', width: 100 },
                            { name: 'STYLENO', index: 'STYLENO', align: 'left', width: 100 },
                            { name: 'Key_Number', index: 'Key_Number', align: 'left', width: 100 },
                            { name: 'ExpectedDate', index: 'ExpectedDate', align: 'center', width: 100 },
                ],
                rowNum: 50,
                height: 230,
                width: 730,
                sortorder: 'desc',
                viewrecords: true,
                gridview: true,
                sortable: false,
                cmTemplate: { sortable: false },
                onSelectRow: function (ids, e) {
                    $('#ChkSelect-' + ids).prop('checked', true);

                },
                ondblClickRow: function (rowId) {
                    $("#BtnShow").trigger('click');
                },
                jsonReader: {
                    page: function (obj) { return 1; },
                    total: function (obj) { return 1; },
                    records: function (obj) { return obj.d.length; },
                    root: function (obj) { return obj.d; },
                    repeatitems: false,
                },
                afterEditCell: function (id, name, val, IRow, ICol) {
                    saverow = IRow;
                    savecol = ICol;
                },
            });
            function ChkSelect(cellvalue, options, rowObject) {
                return '<input type="radio" class="CChildBox" id="ChkSelect-' + options.rowId + '" name="CheckSelect" >';
            }

        }
        function printDiv(divName) {

            var ReportURL = "/Reports/ReportGetData.aspx?RequestNo=" + $("#TxtRequestNo").val() + "&Compcode=" + $("#HCompCode").val() + "&ReportName=LABTesting_Request";
            window.open(ReportURL, 'ModalPopUp', 'width=900,height=1000,left=200,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');


            //var panel = document.getElementById(divName).innerHTML;
            //var title = "Lab_Report";

            //var printWindow = window.open('', '', 'height=650,width=1020,scrollbars=1');
            //printWindow.document.write('<html xmlns="http://www.w3.org/1999/xhtml" moznomarginboxes="" mozdisallowselectionprint=""><head>');
            //printWindow.document.write(' <style>  @page    {   size:  auto;      margin: 0mm;  }  @media print {a:after {display: none !important;}}');
            //printWindow.document.write('a { text-decoration: none ;color:black   }    a:hover    {        color:white;        text-decoration:none;        cursor:pointer;    }');
            //printWindow.document.write('.CHeading {');
            //printWindow.document.write('font-weight: bold;');
            //printWindow.document.write('font-size: 14px;');
            //printWindow.document.write('}');
            //printWindow.document.write('#LblMainHead {');
            //printWindow.document.write('font-weight: bold;');
            //printWindow.document.write('font-size: 15px;');
            //printWindow.document.write('}');
            //printWindow.document.write('.CtextboxTop {');
            //printWindow.document.write('font-family: Calibri;');
            //printWindow.document.write('font-size: 13px;');
            //printWindow.document.write('border: 1px solid gray;');
            //printWindow.document.write('border-radius: 5px;');
            //printWindow.document.write('height: 25px;');
            //printWindow.document.write('width: 100px;');
            //printWindow.document.write('}');
            //printWindow.document.write('.Ctextbox {');
            //printWindow.document.write('font-family: Calibri;');
            //printWindow.document.write('font-size: 13px;');
            //printWindow.document.write('border: 1px solid gray;');
            //printWindow.document.write('border-radius: 5px;');
            //printWindow.document.write('height: 25px;');
            //printWindow.document.write('width: 188px;');
            //printWindow.document.write('}');
            //printWindow.document.write('.Ctextboxpart {');
            //printWindow.document.write('font-family: Calibri;');
            //printWindow.document.write('font-size: 13px;');
            //printWindow.document.write('border: 1px solid gray;');
            //printWindow.document.write('border-radius: 5px;');
            //printWindow.document.write('height: 25px;');
            //printWindow.document.write('width: 190px;');
            //printWindow.document.write('}');
            //printWindow.document.write('.CtextboxLong {');
            //printWindow.document.write('font-family: Calibri;');
            //printWindow.document.write('font-size: 12px;');
            //printWindow.document.write('border: 1px solid gray;');
            //printWindow.document.write('border-radius: 5px;');
            //printWindow.document.write('height: 25px;');
            //printWindow.document.write('width: 720px;');
            //printWindow.document.write('}');
            //printWindow.document.write('</style>');
            //printWindow.document.write('<title>' + title + '</title>');
            //printWindow.document.write('</head><body>');
            //printWindow.document.write(panel);
            //printWindow.document.write('</body></html>');

            //setTimeout(function () {
            //    printWindow.print();
            //}, 500);
            //setTimeout(function () {
            //    printWindow.close();
            //}, 500);

            //return false;


        }

        function BindVendor() {

            $.ajax(
          {
              type: "GET",
              url: URL + "/BindVendor",
              contentType: "application/json; charset=utf-8",
              data: {

              },
              dataType: "json",
              async: true, // Back Space problem load error page when false it
              success: function (response) {

                  var sou = response.d;

                  var options = {
                      dataSource: sou,
                      width: 727,
                      height: 28,
                      dropDownWidth: 727,
                      dropDownHeight: 200,
                      textKey: "DataValue",
                      valueKey: "DataID",
                      filteringType: "local",
                      visibleItemsCount: 15,
                      filteringCondition: "startsWith",
                      autoSelectFirstMatch: false,
                      footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                      multiSelection: {
                          enabled: false,
                          showCheckboxes: false,
                      },
                      locale: { placeHolder: "Select Vendor" }
                  };

                  var options1 = {
                      dataSource: sou,
                      width: 450,
                      height: 28,
                      dropDownWidth: 727,
                      dropDownHeight: 200,
                      textKey: "DataValue",
                      valueKey: "DataID",
                      filteringType: "local",
                      visibleItemsCount: 15,
                      filteringCondition: "startsWith",
                      autoSelectFirstMatch: false,
                      footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                      multiSelection: {
                          enabled: false,
                          showCheckboxes: false,
                      },
                      locale: { placeHolder: "Select Vendor" }
                  };


                  $("#DVVendor").igCombo(options);

                  $("#DVVendor").igCombo({ disabled: true });
                  $("#DVVendorList").igCombo(options1);


                  //   $("#DVVendor").igCombo('value', 80);



              },
              failure: function (errMsg) {
                  $('#errorMessage').text(errMsg);
              }
          });
            //BindMultiPartyApi("DVVendor", 2, { dropDownWidth: 727, dropDownHeight: 200, width: 727, height: 28, placeHolder: 'Vendor ...', autoComplete: true });
        }
        function BindColour() {
            BindColourApi("DVColour", { dropDownWidth: 727, dropDownHeight: 200, width: 727, height: 28, placeHolder: 'Colour ...', autoComplete: true, searchMode: 'containsignorecase' });
        }
        function BindPrint() {
            BindPrintApi("DVPrint", { dropDownWidth: 727, dropDownHeight: 200, width: 727, height: 28, placeHolder: 'Print ...', autoComplete: true, searchMode: 'containsignorecase' });
        }
        function Exporttoexcel(fullTemplate) {
            var contentType = "application/vnd.ms-excel";
            var byteCharacters = e.format(fullTemplate, e.ctx);
            var byteNumbers = new Array(byteCharacters.length);
            for (var i = 0; i < byteCharacters.length; i++) {
                byteNumbers[i] = byteCharacters.charCodeAt(i);
            }
            var byteArray = new Uint8Array(byteNumbers);
            var blob = new Blob([byteArray], { type: contentType });
            var blobUrl = URL.createObjectURL(blob);
            //FILEDOWNLOADFIX END
            a = document.createElement("a");
            a.download = getFileName(e.settings);
            a.href = blobUrl;
            document.body.appendChild(a);
            a.click();
            document.body.removeChild(a);
        }
        function BindFabric() {

            BindFabricApi("DVFabric", {
                dropDownWidth: 727, dropDownHeight: 200, width: 727, height: 28
             , placeHolder: 'Fabric...', searchMode: 'containsignorecase', autoComplete: true
            });
        }
        function BindStyle(Buyer) {

            $.ajax(
          {
              type: "GET",
              url: URL + "/BindStyle",
              contentType: "application/json; charset=utf-8",
              data: {
                  Buyer: JSON.stringify(Buyer)
              },
              dataType: "json",
              async: true, // Back Space problem load error page when false it
              success: function (response) {

                  var sou = response.d;

                  var options = {
                      dataSource: sou,
                      textKey: "DataValue",
                      valueKey: "DataID",
                      width: 193,
                      height: 28,
                      allowCustomValue: true,
                      locale: { placeHolder: "Select Style" }
                  }

                  //var options = {
                  //    dataSource: sou,
                  //    width: 193,
                  //    height: 28,
                  //    dropDownWidth: 250,
                  //    dropDownHeight: 400,
                  //    textKey: "DataValue",
                  //    valueKey: "DataID",
                  //    filteringType: "local",
                  //    visibleItemsCount: 15,
                  //    filteringCondition: "startsWith",
                  //    autoSelectFirstMatch: false,

                  //    footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                  //    multiSelection: {
                  //        enabled: false,
                  //        showCheckboxes: false,
                  //    },
                  //    locale: { placeHolder: "Select Style" }
                  //};

                  $("#Dv_Style").igCombo(options);



              },
              failure: function (errMsg) {
                  $('#errorMessage').text(errMsg);
              }
          });

            //  BindApiMultiStyle("Dv_Style", '', Buyer,0, 3, { checkboxes: false, autoComplete: true, width: 193, height: 28, dropDownHeight: 500, placeHolder: "Select Style", selectionMode: "dropDownList" });
        }
        function restrictInput(myfield, e, restrictionType, checkdot) {
            if (!e) var e = window.event
            if (e.keyCode) code = e.keyCode;
            else if (e.which) code = e.which;
            var character = String.fromCharCode(code);

            // if user pressed esc... remove focus from field...
            if (code == 27) { this.blur(); return false; }

            // ignore if the user presses other keys
            // strange because code: 39 is the down key AND ' key...
            // and DEL also equals .
            if (!e.ctrlKey && code != 9 && code != 8 && code != 36 && code != 37 && code != 38 && (code != 39 || (code == 39 && character == "'")) && code != 40) {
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

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <input id="HCompCode" type="hidden" value="" />
    <input id="HLoginName" type="hidden" value="" />

    <table style="width: 893px;">
        <tr>
            <td colspan="5">
                <table style="width: 870px;">
                    <tr>
                        <td>
                            <label id="LblMainHead">LAB Testing Form </label>
                        </td>

                        <td class="CHeading">Request No.
                            <input type="text" id="TxtRequestNo" class="CtextboxTop" disabled="disabled" />
                            Login Date
                            <input type="text" id="TxtLoginDate" class="CtextboxTop" disabled="disabled" />
                        </td>
                        <td align="right">
                            <input type="button" id="BtnNew" value="New" class="btnNew" />
                            <input type="button" id="Btnsave" value="Save" class="btnNew" />
                            <input type="button" id="BtnOpen" class="btnNew" value="Open" />
                            <input type="button" id="BtnPrint" class="btnNew" value="Print" />
                        </td>

                    </tr>
                    <tr>
                        <td colspan="3">
                            <hr style="border: none; height: 1px; background-color: gray" />
                        </td>

                    </tr>
                </table>
            </td>

        </tr>

        <tr>
            <td class="CHeading">Submitted by</td>
            <td colspan="2">
                <input type="text" id="TxtSubmittedBy" class="Ctextbox" disabled="disabled" />
            </td>
            <td class="CHeading">Prev. Report No.(if any)</td>
            <td>
                <input type="text" id="TxtPrevReport" class="Ctextbox" /></td>
        </tr>
        <tr>
            <td class="CHeading">E-Mail</td>
            <td colspan="2">
                <input type="text" id="TxtEmail" class="Ctextbox" style="width: 152px;" placeholder="Email1" />&nbsp<b>,</b>&nbsp
                 <input type="text" id="TxtEmail1" class="Ctextbox" style="width: 152px;" placeholder="Email2" /></td>
            <td class="CHeading">Contact No</td>
            <td>
                <input type="text" id="TxtContactNo" class="Ctextbox" maxlength="10" onkeypress="return restrictInput(this, event, integerOnly);" /></td>
        </tr>
        <tr>
            <td class="CHeading">Buyer</td>
            <td colspan="2">
                <div id="Dv_Buyer"></div>
            </td>
            <td class="CHeading">Style</td>
            <td>
                <div id="Dv_Style">
                </div>
            </td>
        </tr>
        <tr>

            <td class="CHeading">Key#</td>
            <td colspan="2">
                <div id="Dv_KeyNo"></div>
            </td>
            <td class="CHeading">Brand Name</td>
            <td>
                <input type="text" id="TxtBrand" class="Ctextbox" /></td>
        </tr>
        <tr>
            <td class="CHeading">Specific Code (if any)</td>
            <td colspan="4">
                <input type="text" id="TxtSpecificCode" class="CtextboxLong" />

            </td>

        </tr>
        <tr>
            <td class="CHeading">Vendor</td>
            <td colspan="4">
                <input type="text" id="TxtVendor" class="CtextboxLong" style="display: none" />
                <div id="DVVendor"></div>
            </td>

        </tr>
        <tr>
            <td class="CHeading">Sample Type</td>
            <td colspan="4">
                <input type="text" id="TxtSampleType" class="CtextboxLong" /></td>

        </tr>
        <tr>
            <td class="CHeading">Sample Description</td>
            <td colspan="4">
                <input type="text" id="TxtSampleDesc" class="CtextboxLong" /></td>

        </tr>
        <tr>
            <td class="CHeading">Type of Testing</td>
            <td colspan="4">
                <input type="text" id="TxtTypeofTesting" class="CtextboxLong" /></td>

        </tr>
        <tr>
            <td class="CHeading">Style Details</td>
            <td colspan="4">
                <input type="text" id="TxtStyleDetails" class="CtextboxLong" /></td>

        </tr>
        <tr>
            <td class="CHeading">Fabric Code</td>
            <td colspan="4">
                <div id="DVFabric"></div>
            </td>

        </tr>

        <tr>
            <td class="CHeading">Colour</td>
            <td colspan="4">
                <div id="DVColour"></div>
            </td>

        </tr>
        <tr>
            <td class="CHeading">Print</td>
            <td colspan="4">
                <div id="DVPrint"></div>
            </td>

        </tr>
        <tr>
            <td class="CHeading">No. Of Samples</td>
            <td colspan="4">
                <input type="text" id="TxtNoOfSamples" class="CtextboxLong" /></td>

        </tr>
        <tr>
            <td class="CHeading">Sap Code</td>
            <td colspan="4">
                <input type="text" id="TxtSAPCode" class="CtextboxLong" /></td>

        </tr>
        <tr>
            <td class="CHeading">Season</td>
            <td colspan="4">
                <input type="text" id="TxtSeason" class="CtextboxLong" /></td>

        </tr>
        <tr>
            <td class="CHeading">End Product</td>
            <td colspan="4">
                <input type="text" id="TxtEndProduct" class="CtextboxLong" /></td>

        </tr>
        <tr>
            <td class="CHeading">Labelled fibre content</td>
            <td colspan="4">
                <input type="text" id="TxtLabelledfibrecontent" class="CtextboxLong" /></td>

        </tr>
        <tr>
            <td></td>
            <td></td>
            <td></td>
            <td colspan="2"></td>
        </tr>
        <tr>
            <td class="CHeading">Wash Care</td>
            <td colspan="4">
                <input type="text" id="TxtWashCare" class="CtextboxLong" /></td>
        </tr>

        <tr>
            <td class="CHeading">Washing</td>
            <td colspan="4"><b>1<span style="vertical-align: super;">st</span>  wash </b>
                <input type="checkbox" id="ChkFirstWash" name="ChkWashing" value="1st wash" />
                <b>2<span style="vertical-align: super;">nd</span>  wash </b>
                <input type="checkbox" id="ChkSecondWash" name="ChkWashing" value="2nd wash" />
                <b>3<span style="vertical-align: super;">rd</span>  wash </b>
                <input type="checkbox" id="ChkThirdWash" name="ChkWashing" value="3rd wash" />

                <b>Other</b>
                <input type="text" id="TxtWashingOther" class="Ctextboxpart" style="width: 449px;" />
            </td>

        </tr>

        <tr>

            <td class="CHeading">Wash or Dryclean</td>
            <td colspan="4">
                <input type="text" id="TxtWashorDryclean" class="CtextboxLong" /></td>


        </tr>
        <tr>
            <td></td>
            <td></td>
            <td></td>
            <td colspan="2"></td>
        </tr>
        <tr>
            <td class="CHeading">Test Package Details</td>
            <td>
                <input type="text" id="TxtTestPackageDetails" class="Ctextboxpart" /></td>
            <td class="CHeading">Full or partial package</td>
            <td colspan="2">
                <input type="text" id="TxtFullorpartialpackage" class="Ctextboxpart" /></td>
        </tr>
        <tr>
            <td class="CHeading" colspan="2">Statement of Conformity Required  </td>
            <td colspan="3">
               
                <input type="radio" id="RDConformityRequiredY" name="RD_NConformityRequired" value="Y" />
                 <b>Yes</b>
               
                <input type="radio" id="RDConformityRequiredN" name="RD_NConformityRequired" value="N" checked="checked" />
                 <b>No</b>
            </td>
        </tr>
        <tr>
            <td class="CHeading" colspan="2">Decision Rule Applied  </td>
            <td colspan="3">
                
                <input id="RDDecisionRoleAppliedY" name="RD_NDecisionRoleApplied" type="radio" value="Y" />
                <b>Yes</b>

                <input id="RDDecisionRoleAppliedN" name="RD_NDecisionRoleApplied" type="radio" value="N" checked="checked"  />
                <b>No</b>
                
            </td>
        </tr>
        <tr>
            <td></td>
            <td></td>
            <td></td>
            <td colspan="2"></td>
        </tr>
        <tr>
            <td class="CHeading">Remarks (if any) </td>
            <td colspan="4">
                <input type="text" id="TxtRemarks" class="CtextboxLong" /></td>

        </tr>

        <tr>
            <td colspan="5" class="CHeading">Please select the appropriate test methods </td>
        </tr>

        <tr>
            <td colspan="5">
                <table border="1" style="border: 1px solid gray; width: 874px; border-spacing: 0px">
                    <tr>
                        <td class="CHeading">Test Parameters</td>
                        <td class="CHeading">Test Required( Tick applicable)</td>
                        <td class="CHeading">Test Parameters</td>
                        <td class="CHeading">Test Required( Tick applicable)</td>
                    </tr>

                    <tr>
                        <td class="CHeading">Test Methods</td>
                        <td class="CHeading" colspan="3" style="text-align: center">AATCC
                            <input type="checkbox" name="ChkTestmethod" value="AATCC" />
                            ASTM D<input type="checkbox" name="ChkTestmethod" value="ASTM D" />
                            ISO
                            <input type="checkbox" name="ChkTestmethod" value="ISO" />
                            OTHERS(Please specify) 
                            <input type="text" id="TxtTestMethodOther" class="Ctextboxpart" style="width: 250px;" />

                        </td>
                    </tr>
                    <tr>
                        <td class="CHeading">Dimensional Stability to Washing-Fabrics</td>
                        <td class="CHeading">
                            <input type="checkbox" name="ChkTestMethod1" value="Dimensional Stability to Washing-Fabrics" />
                        </td>
                        <td class="CHeading">Pilling Resistance-Martindale</td>
                        <td class="CHeading">
                            <input type="checkbox" name="ChkTestMethod3" value="Pilling Resistance-Martindale" />
                        </td>

                    </tr>
                    <tr>
                        <td class="CHeading">Dimensional Stability to Washing-Garments</td>
                        <td class="CHeading">
                            <input type="checkbox" name="ChkTestMethod1" value="Dimensional Stability to Washing-Garments" />
                        </td>
                        <td class="CHeading">Abrasion Resistance</td>
                        <td class="CHeading">
                            <input type="checkbox" name="ChkTestMethod3" value="Abrasion Resistance" />
                        </td>

                    </tr>
                    <tr>
                        <td class="CHeading">Appearance to Washing-Fabrics</td>
                        <td class="CHeading">
                            <input type="checkbox" name="ChkTestMethod1" value="Appearance to Washing-Fabrics" />
                        </td>
                        <td class="CHeading">Bursting Strength [For Knit Fabric Only]</td>
                        <td class="CHeading">
                            <input type="checkbox" name="ChkTestMethod3" value="Bursting Strength [For Knit Fabric Only]" />
                        </td>

                    </tr>

                    <tr>
                        <td class="CHeading">Appearance to Washing-Garments</td>
                        <td class="CHeading">
                            <input type="checkbox" name="ChkTestMethod1" value="Appearance to Washing-Garments" />
                        </td>
                        <td class="CHeading">ColourFastness to Laundering</td>
                        <td class="CHeading">
                            <input type="checkbox" name="ChkTestMethod3" value="ColourFastness to Laundering" />
                        </td>

                    </tr>

                    <tr>
                        <td class="CHeading">Torque/Spirality</td>
                        <td class="CHeading">
                            <input type="checkbox" name="ChkTestMethod1" value="Torque/Spirality" />
                        </td>
                        <td class="CHeading">ColourFastness to Water</td>
                        <td class="CHeading">
                            <input type="checkbox" name="ChkTestMethod3" value="ColourFastness to Water" />
                        </td>

                    </tr>
                    <tr>
                        <td class="CHeading">Tensile Strength</td>
                        <td class="CHeading">
                            <input type="checkbox" name="ChkTestMethod1" value="Tensile Strength" />
                        </td>
                        <td class="CHeading">ColourFastness to Perspiration</td>
                        <td class="CHeading">
                            <input type="checkbox" name="ChkTestMethod3" value="ColourFastness to Perspiration" />
                        </td>

                    </tr>
                    <tr>
                        <td class="CHeading">Tear Strength</td>
                        <td class="CHeading">
                            <input type="checkbox" name="ChkTestMethod1" value="Tear Strength" />
                        </td>
                        <td class="CHeading">ColourFastness to Rubbing/Crocking</td>
                        <td class="CHeading">
                            <input type="checkbox" name="ChkTestMethod3" value="ColourFastness to Rubbing/Crocking" />
                        </td>
                    </tr>

                    <tr>
                        <td class="CHeading">Seam Slippage/Strength-Fabrics</td>
                        <td class="CHeading">
                            <input type="checkbox" name="ChkTestMethod1" value="Seam Slippage/Strength-Fabrics" />
                        </td>
                        <td class="CHeading">ColourFastness to Chlorine Bleach</td>
                        <td class="CHeading">
                            <input type="checkbox" name="ChkTestMethod4" value="ColourFastness to Chlorine Bleach" />
                        </td>
                    </tr>
                    <tr>
                        <td class="CHeading">Seam Slippage/Strength-Garments</td>
                        <td class="CHeading">
                            <input type="checkbox" name="ChkTestMethod1" value="Seam Slippage/Strength-Garments" />
                        </td>
                        <td class="CHeading">ColourFastness to Non-Chlorine Bleach</td>
                        <td class="CHeading">
                            <input type="checkbox" name="ChkTestMethod4" value="ColourFastness to Non-Chlorine Bleach" />
                        </td>
                    </tr>

                    <tr>
                        <td class="CHeading">Fabric Weight</td>
                        <td class="CHeading">
                            <input type="checkbox" name="ChkTestMethod2" value="Fabric Weight" />
                        </td>
                        <td class="CHeading">ColourFastness to bleaching:Peroxide</td>
                        <td class="CHeading">
                            <input type="checkbox" name="ChkTestMethod4" value="ColourFastness to bleaching:Peroxide" />
                        </td>
                    </tr>
                    <tr>
                        <td class="CHeading">Fabric Construction-Woven</td>
                        <td class="CHeading">
                            <input type="checkbox" name="ChkTestMethod2" value="Fabric Construction-Woven" />
                        </td>
                        <td class="CHeading">pH</td>
                        <td class="CHeading">
                            <input type="checkbox" name="ChkTestMethod4" value="pH" />
                        </td>
                    </tr>
                    <tr>
                        <td class="CHeading">Fabric Construction-Knit</td>
                        <td class="CHeading">
                            <input type="checkbox" name="ChkTestMethod2" value="Fabric Construction-Knit" />
                        </td>
                        <td class="CHeading">Fiber Identification /Content</td>
                        <td class="CHeading">
                            <input type="checkbox" name="ChkTestMethod4" value="Fiber Identification /Content" />
                        </td>
                    </tr>
                    <tr>
                        <td class="CHeading">Yarn Count</td>
                        <td class="CHeading">
                            <input type="checkbox" name="ChkTestMethod2" value="Yarn Count" />
                        </td>
                        <td class="CHeading">Formaldehyde Spot test</td>
                        <td class="CHeading">
                            <input type="checkbox" name="ChkTestMethod4" value="Formaldehyde Spot test" />
                        </td>
                    </tr>
                    <tr>
                        <td class="CHeading">Pocket Reinforcement</td>
                        <td class="CHeading">
                            <input type="checkbox" name="ChkTestMethod2" value="Pocket Reinforcement" />
                        </td>
                        <td class="CHeading"></td>
                        <td class="CHeading"></td>
                    </tr>
                    <tr>
                        <td class="CHeading">Belt Loop Attachment Strength</td>
                        <td class="CHeading">
                            <input type="checkbox" name="ChkTestMethod2" value="Belt Loop Attachment Strength" />
                        </td>
                        <td class="CHeading"></td>
                        <td class="CHeading"></td>
                    </tr>
                    <tr>
                        <td class="CHeading">Button/small parts attachment strength</td>
                        <td class="CHeading">
                            <input type="checkbox" name="ChkTestMethod2" value="Button/small parts attachment strength" />
                        </td>
                        <td class="CHeading"></td>
                        <td class="CHeading"></td>
                    </tr>
                    <tr>
                        <td class="CHeading">Stretch & Recovery</td>
                        <td class="CHeading">
                            <input type="checkbox" name="ChkTestMethod2" value="Stretch & Recovery" />
                        </td>
                        <td class="CHeading"></td>
                        <td class="CHeading"></td>
                    </tr>
                    <tr>
                        <td class="CHeading">Pilling Resistance-RTP</td>
                        <td class="CHeading">
                            <input type="checkbox" name="ChkTestMethod2" value="Pilling Resistance-RTP" />
                        </td>
                        <td class="CHeading"></td>
                        <td class="CHeading"></td>
                    </tr>


                </table>
            </td>

        </tr>



    </table>
    <div id="DVOpenDialog" style="width: auto; min-height: 0px; height: 328px; display: none;" class="ui-dialog-content ui-widget-content" scrolltop="0" scrollleft="0">
        <table width="100%">
            <tbody>
                <tr>
                    <td>
                        <span class="HeadStyle">Search Request#</span> &nbsp;
                        <input type="text" id="TxtSearchReqEdit" placeholder="Search Req# here" class="textNormal" />
                        or
                        <span class="HeadStyle">Search Style#</span> &nbsp;
                        <input type="text" id="TxtSearchReqStyle" placeholder="Search Style# here" class="textNormal" />
                        <input type="button" id="BtnSearch" value="Search" class="btnNew" />
                    </td>
                    <td align="right">
                        <input type="button" id="BtnShow" value="Show" class="btnNew">
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <hr style="border: none; height: 1px; background-color: gray">
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <table id="TblTReqOpen"></table>
                    </td>
                </tr>
            </tbody>
        </table>
    </div>
    <div id="DVPrintRequest" style="display: none" align="center">
    </div>

    <div id="DvVendorList">

        <b>TESTING PARTY :</b>
        <div id="DVVendorList"></div>

    </div>

</asp:Content>

