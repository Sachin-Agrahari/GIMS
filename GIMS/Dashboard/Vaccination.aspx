<%@ Page Language="C#" AutoEventWireup="true" Inherits="Dashboard_Vaccination" Codebehind="Vaccination.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <meta charset="UTF-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />

    <link rel="stylesheet" href="assets/css/bootstrap.css" />
    <script src="/JS/CommnUserControl/jquery-1.7.2.js"></script>
    <script src="/JS/CommnUserControl/jquery-1.12.4.js"></script>
    <link href="assets/css/app.css" rel="stylesheet" />
    <script src="Multiselect/jquery-editable-select.js"></script>
    <link href="Multiselect/jquery-editable-select.css" rel="stylesheet" />
    <script src="../JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>
    <link href="../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />

    <style>
        .cust {
            padding-top: 5px;
            padding-bottom: 5px;
        }
    </style>
    <script>
        var URL = "Vaccination.aspx";


        $(document).ready(function () {


            $('#txtDateDose1').datepicker({
                changeMonth: true,
                changeYear: true,
                dateFormat: 'dd-M-yy',
            }).datepicker("setDate", "0");

            $('#txtDateDose2').datepicker({
                changeMonth: true,
                changeYear: true,
                dateFormat: 'dd-M-yy',
            }).datepicker("setDate", "0");

            $('input[name="Rd1Dose"]').change(function () {
                var RdAllRelatedtopics = $('input[name="Rd1Dose"]:checked').val();
                if (RdAllRelatedtopics == "No") {
                    $(".Dose1").attr("disabled", "disabled");
                }
                else {
                    $(".Dose1").removeAttr("disabled");
                }
            });

            $('input[name="Rd2Dose"]').click(function () {
                var RdAllRelatedtopics = $('input[name="Rd2Dose"]:checked').val();

                if (RdAllRelatedtopics == "No") {
                    $(".Dose2").attr("disabled", "disabled");
                }
                else {
                    var Rd1Dose = $('input[name="Rd1Dose"]:checked').val();
                    if (Rd1Dose != "Yes") {
                        alert("Enter 1st Dose Information");
                        $('input:radio[name=Rd2Dose][value="No"]').attr('checked', true);

                        return false;
                    }
                    var DoseType1 = $("#ddlDoseType1").find("option:selected").val();

                    $("#ddlDoseType2").val(DoseType1).find("option:selected").val();
                    $(".Dose2").removeAttr("disabled");
                }

            });

            $("#btnSubmit").click(function () {
                //var txtEmail = $("#txtemail_id").val();

                $("#btnSubmit").hide();
                SaveRecord();
            });
        });

        function SaveRecord() {

            var Code = $('#txtCode').val();
            var Name = $('#txtName').val();

            if (Code == "") {
                alert("Enter Code");
                $("#btnSubmit").show();
                return;
            }
            if (Name == "") {
                alert("Enter Name");
                $("#btnSubmit").show();
                return;
            }

            var Companyid = $('#hdCompanyID').val();

            var Rd1Dose = $('input[name="Rd1Dose"]:checked').val();
            var Dose1_date = $('#txtDateDose1').val();
            var Dose1_Type = $('#ddlDoseType1').find("option:selected").val();
            var Dose1_Center = $('#txtvaccinationCenter1').val();

            //if (Rd1Dose == "Yes") {

            //    if (Dose1_date == "") {
            //        alert("Enter 1st Dose Date");
            //        $("#btnSubmit").show();
            //        return;
            //    }

            //    if (Dose1_Type == "") {
            //        alert("Enter vaccination Type");
            //        $("#btnSubmit").show();
            //        return;
            //    }

            //}

            var Rd2Dose = $('input[name="Rd2Dose"]:checked').val();
            var Dose2_date = $('#txtDateDose2').val();
            var Dose2_Type = $('#ddlDoseType2').find("option:selected").val();
            var Dose2_Center = $('#txtvaccinationCenter2').val();


            //if (Rd2Dose == "Yes") {

            //    if (Rd1Dose != "Yes") {
            //        alert("Enter 1st Dose Information");
            //        $("#btnSubmit").show();
            //        return;
            //    }

            //    if (Dose2_date == "") {
            //        alert("Enter 2nd Dose Date");
            //        $("#btnSubmit").show();
            //        return;
            //    }

            //    if (Dose2_Type == "") {
            //        alert("Enter vaccination Type");
            //        $("#btnSubmit").show();
            //        return;
            //    }

            //}

            $.ajax({
                type: 'POST',
                url: URL + "/SaveRecord",
                data: "{Code:" + JSON.stringify(Code) + ",Name:" + JSON.stringify(Name) + ",Companyid:" + JSON.stringify(Companyid) +
                     ",Dose1:" + JSON.stringify(Rd1Dose) + ",Dose1_date:" + JSON.stringify(Dose1_date) + ",Dose1_Type:" + JSON.stringify(Dose1_Type) +
                     ",Dose1_Center:" + JSON.stringify(Dose1_Center) + ",Dose2:" + JSON.stringify(Rd2Dose)
                     + ",Dose2_Type:" + JSON.stringify(Dose2_Type) + ",Dose2_date:" + JSON.stringify(Dose2_date)
                     + ",Dose2_Center:" + JSON.stringify(Dose2_Center) + "}",
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (response) {

                    if (parseInt(response.d) > 0) {
                        alert('Record Saved successfully ! ');

                        // window.open("Thanks.aspx", "_self");
                    }
                    $("#btnSubmit").show();
                }
            });
            $("#btnSubmit").show();
        }

        function GetData(Code, CompanyID) {
            $("#btnSubmit").text("Submit");
            $.ajax(
            {
                type: "GET",
                url: URL + "/GetData",
                contentType: "application/json; charset=utf-8",
                data: { Code: JSON.stringify(Code), CompanyID: JSON.stringify(CompanyID) },
                dataType: "json",
                async: true,
                success: function (response) {

                    $.each(response.d, function () {

                        $('#txtCode').val(this.Code);
                        $('#txtName').val(this.Name);
                        $('#hdCompanyID').val(this.Companyid);

                        $('input:radio[name=Rd1Dose][value="' + this.Dose1 + '"]').attr('checked', true);

                        if (this.Dose1 == "No") {
                            $(".Dose1").attr("disabled", "disabled");
                        }
                        else {
                            $(".Dose1").removeAttr("disabled");
                        }


                        $('#txtDateDose1').val(this.Dose1_date);

                        $('#ddlDoseType1').val(this.Dose1_Type).find("option:selected");
                        $('#txtvaccinationCenter1').val(this.Dose1_Center);

                        $('input:radio[name=Rd2Dose][value="' + this.Dose2 + '"]').attr('checked', true);
                        if (this.Dose2 == "No") {
                            $(".Dose2").attr("disabled", "disabled");
                        }
                        else {
                            $(".Dose2").removeAttr("disabled");
                        }

                        $('#txtDateDose2').val(this.Dose2_date);

                        $('#ddlDoseType2').val(this.Dose2_Type).find("option:selected");
                        $('#txtvaccinationCenter2').val(this.Dose2_Center);
                    });

                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });
        }

        function Loadform(Paycode, CompanyID) {
            GetData(Paycode, CompanyID);
        }

    </script>
</head>
<body>
    <form id="form1" runat="server">
        <div id="app">
            <input id="hdFeedbackType" type="hidden" value="2" />
            <div class="main-content container-fluid" style="max-width: 1000px;">
                <section id="basic-horizontal-layouts" class="basic-choices">
                    <input id="hdSelectMail" type="hidden" />
                    <div class="row match-height">
                        <div class="col-md-12 col-12">
                            <div class="card">
                                <div class="card-header">
                                    <h4 class="card-title" id="HTitle">VACCINATION DETAIL </h4>
                                    <%--   FEEDBACK ON WFX DEMO / SUGGESTIONS --%>
                                </div>
                                <div class="card-content">
                                    <div class="card-body">
                                        <form class="form form-horizontal">
                                            <div class="form-body">
                                                <div class="row">

                                                    <div class="col-md-4  col-sm-12 cust">
                                                        <label>Code</label>
                                                    </div>
                                                    <div class="col-md-8  col-sm-12 form-group cust">
                                                        <input id="hdCompanyID" type="hidden" />
                                                        <input type="text" id="txtCode" class="form-control" disabled="disabled" name="email-id" placeholder="Pay Code" />
                                                    </div>


                                                    <div class="col-md-4  col-sm-12 cust">
                                                        <label>Name</label>
                                                    </div>
                                                    <div class="col-md-8  col-sm-12 form-group cust">
                                                        <input type="text" id="txtName" class="form-control" disabled="disabled" name="email-id" placeholder="Name" />
                                                    </div>


                                                    <div class="col-md-4  col-sm-12 cust">
                                                        <label>Taken 1st dose of vaccine</label>
                                                    </div>
                                                    <div class="col-md-2  col-sm-6 form-group cust">
                                                        <div class="form-check">
                                                            <input class="form-check-input" type="radio" name="Rd1Dose" value="Yes" />
                                                            <label class="form-check-label" for="flexRadioDefault1">
                                                                Yes                                       
                                                            </label>
                                                        </div>
                                                    </div>
                                                    <div class="col-md-6  col-sm-6 form-group cust">
                                                        <div class="form-check">
                                                            <input class="form-check-input" type="radio" name="Rd1Dose" value="No" checked="checked" />
                                                            <label class="form-check-label" for="flexRadioDefault2">
                                                                No                                 
                                                            </label>
                                                        </div>
                                                    </div>

                                                    <div class="col-md-4  col-sm-12 form-group cust">
                                                        <label>1st dose date & type </label>
                                                    </div>
                                                    <div class="col-md-2  col-sm-12 form-group cust">
                                                        <input type="text" id="txtDateDose1" class="form-control Dose1" disabled="disabled" name="email-id" />
                                                    </div>

                                                    <div class="col-md-6 col-sm-6 form-group cust">
                                                        <div class="form-check" style="padding-left: 0em;">
                                                            <select class="choices form-select Dose1" id="ddlDoseType1" disabled="disabled">
                                                                <option value=""></option>
                                                                <option value="COVISHIELD">COVISHIELD</option>
                                                                <option value="COVAXIN">COVAXIN</option>
                                                                <option value="COVAXIN">SPUTNIK V</option>
                                                            </select>
                                                        </div>
                                                    </div>

                                                    <div class="col-md-4  col-sm-12 form-group cust">
                                                        <label>1st dose Vaccination Center </label>
                                                    </div>
                                                    <div class="col-md-8  col-sm-12 form-group cust">
                                                        <input type="text" id="txtvaccinationCenter1" class="form-control Dose1" disabled="disabled" name="email-id" />
                                                    </div>


                                                    <div class="col-md-4  col-sm-12 form-group cust">
                                                        <label>Taken 2nd dose of vaccine</label>
                                                    </div>
                                                    <div class="col-md-2  col-sm-6 form-group cust">
                                                        <div class="form-check">
                                                            <input class="form-check-input" type="radio" name="Rd2Dose" value="Yes" />
                                                            <label class="form-check-label" for="flexRadioDefault1">
                                                                Yes                                       
                                                            </label>
                                                        </div>
                                                    </div>
                                                    <div class="col-md-6  col-sm-6 form-group cust">
                                                        <div class="form-check">
                                                            <input class="form-check-input" type="radio" name="Rd2Dose" value="No" checked="checked" />
                                                            <label class="form-check-label" for="flexRadioDefault2">
                                                                No                                 
                                                            </label>
                                                        </div>
                                                    </div>

                                                    <div class="col-md-4  col-sm-12 form-group cust">
                                                        <label>2nd dose date & type  </label>
                                                    </div>
                                                    <div class="col-md-2  col-sm-12 form-group cust">
                                                        <input type="text" id="txtDateDose2" class="form-control Dose2" disabled="disabled" name="email-id" />
                                                    </div>


                                                    <div class="col-md-6 col-sm-6 form-group cust">
                                                        <div class="form-check " style="padding-left: 0em;">
                                                            <select class="choices form-select " id="ddlDoseType2" disabled="disabled">
                                                                <option value=""></option>
                                                                <option value="COVISHIELD">COVISHIELD</option>
                                                                <option value="COVAXIN">COVAXIN</option>
                                                                <option value="COVAXIN">SPUTNIK V</option>
                                                            </select>
                                                        </div>
                                                    </div>

                                                    <div class="col-md-4  col-sm-12 form-group cust">
                                                        <label>2nd dose Vaccination Center </label>
                                                    </div>
                                                    <div class="col-md-8  col-sm-12 form-group cust">
                                                        <input type="text" id="txtvaccinationCenter2" class="form-control Dose2" disabled="disabled" name="email-id" />
                                                    </div>



                                                    <div class="col-sm-12 d-flex justify-content-end">
                                                        <input id="btnSubmit" type="button" class="btn btn-primary me-1 mb-1" value="Submit" />
                                                        <%--               <button type="reset" class="btn btn-light-secondary me-1 mb-1">Reset</button>--%>
                                                    </div>
                                                </div>
                                            </div>
                                        </form>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </section>


            </div>
        </div>
    </form>
</body>
</html>
