<%@ Page Language="C#" AutoEventWireup="true" Inherits="Dashboard_Feedback_Forms" Codebehind="Feedback_Forms.aspx.cs" %>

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

    <script>
        var URL = "Feedback_Forms.aspx";

        $(document).ready(function () {

            $('#txtemail_id').editableSelect({
                effects: 'default', onSelect: function (element) {
                    $("#hdSelectMail").val($(this).val());
                }
            });

            //var currentdate = new Date();
            //var datetime = currentdate.getDate() + "/"
            //            + (currentdate.getMonth() + 1) + "/"
            //            + currentdate.getFullYear() + " "
            //            + currentdate.getHours() + ":"
            //            + (currentdate.getMinutes() < 10 ? "0" + currentdate.getMinutes() : currentdate.getMinutes());

            //$("#txtDate").val(datetime);

            $('input[name="RdAllRelatedtopics"]').change(function () {
                var RdAllRelatedtopics = $('input[name="RdAllRelatedtopics"]:checked').val();
                if (RdAllRelatedtopics == "No") {
                    $("#txtRelatedTopics").removeAttr("disabled")
                }
                else {
                    $("#txtRelatedTopics").attr("disabled", "disabled")
                }
            });

            $('input[name="RdDoYouWantMoreSession"]').change(function () {
                var RdDoYouWantMoreSession = $('input[name="RdDoYouWantMoreSession"]:checked').val();
                if (RdDoYouWantMoreSession == "Yes") {
                    $("#txtDoYouWantMoreSession").removeAttr("disabled");
                }
                else
                    $("#txtDoYouWantMoreSession").attr("disabled", "disabled");
            });

            $("#btnSubmit").click(function () {
                var txtEmail = $("#txtemail_id").val();
                if (!validateEmail(txtEmail)) {
                    alert("Enter Valid Mail ID");
                    return;
                }
                $("#btnSubmit").hide();
                SaveRecord();
            });

            $("#txtemail_id").change(function () {
                var email_id = $("#txtemail_id").val();
                GetData(email_id)
            });
            $("#txtemail_id").blur(function () {
                var email_id = $("#txtemail_id").val();

                GetData(email_id)
            });

            function SaveRecord() {
                var Email = $("#txtemail_id").val();
                var Check = ValidMail(Email);
                var number = Check.toString().replace(/[^0-9]/g, '')

                if (number == 0) {
                    alert("select valid Mail ID");
                    return;
                }

                var Name = $("#txtName").val();
                var email_id = $("#txtemail_id").val();

                var DDate = "";// $("#txtDate").val();
                var RdAllRelatedtopics = $('input[name="RdAllRelatedtopics"]:checked').val();
                var RelatedTopics = $("#txtRelatedTopics").val();

                var RdDoYouWantMoreSession = $('input[name="RdDoYouWantMoreSession"]:checked').val();
                var DoYouWantMoreSession = $("#txtDoYouWantMoreSession").val();

                var weshouldshifttoWFX = $("#txtweshouldshifttoWFX").val();
                var howfriendlyyoufoundwfx = $("#txthowfriendlyyoufoundwfx").val();
                var WFXfeaturesyoulikedmost = $("#txtWFXfeaturesyoulikedmost").val();
                var Addlfeaturesrequiredingims = $("#txtAddlfeaturesrequiredingims").val();
                var Suggestions = $("#txtSuggestions").val();

                $.ajax({
                    type: 'POST',
                    url: URL + "/SaveRecord",
                    data: "{Name:" + JSON.stringify(Name) + ",Email:" + JSON.stringify(email_id) + ",Ddate:" + JSON.stringify(DDate) +
                         ",AllRelatedTopicsYN:" + JSON.stringify(RdAllRelatedtopics) + ",AllRelatedTopics:" + JSON.stringify(RelatedTopics) + ",MoreSessionYN:" + JSON.stringify(RdDoYouWantMoreSession) +
                         ",MoreSession:" + JSON.stringify(DoYouWantMoreSession) + ",WeShouldShiftToWFX:" + JSON.stringify(weshouldshifttoWFX)
                         + ",FriendlyFoundWFX:" + JSON.stringify(howfriendlyyoufoundwfx) + ",WFX_FeaturesLike:" + JSON.stringify(WFXfeaturesyoulikedmost)
                         + ",AddFeaturesInGIMS:" + JSON.stringify(Addlfeaturesrequiredingims) + ",Suggestions:" + JSON.stringify(Suggestions) + "}",
                    contentType: 'application/json; charset=utf-8',
                    dataType: 'json',
                    success: function (response) {
                        
                        if (parseInt(response.d) > 0) {
                            //  alert('Record Saved successfully ! ');
                            window.open("Thanks.aspx", "_self");
                        }

                    }
                });
                $("#btnSubmit").show();
            }

            function GetData(Email) {
                $("#btnSubmit").text("Submit");
                $.ajax(
                {
                    type: "GET",
                    url: URL + "/GetData",
                    contentType: "application/json; charset=utf-8",
                    data: { Email: JSON.stringify(Email) },
                    dataType: "json",
                    async: true,
                    success: function (response) {

                        $.each(response.d, function () {

                            $('#txtName').val(this.Name);

                            $('input:radio[name=RdAllRelatedtopics][value=' + this.AllRelatedTopicsYN + ']').attr('checked', true);

                            if (this.AllRelatedTopicsYN == "No")
                                $("#txtRelatedTopics").removeAttr("disabled");
                            else
                                $("#txtRelatedTopics").attr("disabled", "disabled");
                            $('#txtRelatedTopics').val(this.AllRelatedTopics);


                            $('input:radio[name=RdDoYouWantMoreSession][value=' + this.MoreSessionYN + ']').attr('checked', true);

                            if (this.MoreSessionYN == "Yes")
                                $("#txtDoYouWantMoreSession").removeAttr("disabled");
                            else
                                $("#txtDoYouWantMoreSession").attr("disabled", "disabled");
                            $('#txtDoYouWantMoreSession').val(this.MoreSession);

                            $('#txtweshouldshifttoWFX').val(this.WeShouldShiftToWFX);
                            $('#txthowfriendlyyoufoundwfx').val(this.FriendlyFoundWFX);
                            $('#txtWFXfeaturesyoulikedmost').val(this.WFX_FeaturesLike);
                            $('#txtAddlfeaturesrequiredingims').val(this.AddFeaturesInGIMS);
                            $('#txtSuggestions').val(this.Suggestions);

                            $("#btnSubmit").val("Update");
                        });
                    },
                    failure: function (errMsg) {
                        $('#errorMessage').text(errMsg);
                    }
                });
            }


            function ValidMail(Email) {

                return $.ajax(
                  {
                      type: "POST",
                      url: URL + "/CheckMail",
                      contentType: "application/json; charset=utf-8",
                      data: "{Email:" + JSON.stringify(Email) + "}",
                      dataType: "json",
                      async: false,
                      success: function (response) {
                      },
                      failure: function (errMsg) {
                          $('#errorMessage').text(errMsg);
                      }
                  }).responseText;

            }

            function validateEmail($email) {
                var emailReg = /^([\w-\.]+@([\w-]+\.)+[\w-]{2,4})?$/;
                return emailReg.test($email);
            }

        });
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <div id="app">
            <div class="main-content container-fluid" style="max-width: 1000px;">
                <section id="basic-horizontal-layouts" class="basic-choices">
                    <input id="hdSelectMail" type="hidden" />
                    <div class="row match-height">
                        <div class="col-md-12 col-12">
                            <div class="card">
                                <div class="card-header">
                                    <h4 class="card-title">FEEDBACK ON WFX DEMO / SUGGESTIONS </h4>
                                </div>
                                <div class="card-content">
                                    <div class="card-body">
                                        <form class="form form-horizontal">
                                            <div class="form-body">
                                                <div class="row">
                                                    <div class="col-md-4  col-sm-12">
                                                        <label>Email</label>
                                                    </div>
                                                    <div class="col-md-8  col-sm-12 form-group">
                                                        <%--  <input type="email" id="txtemail_id" class="form-control" name="email-id" required placeholder="Email" />--%>

                                                        <div class="form-group">
                                                            <select class="choices form-select" id="txtemail_id">
                                                                <option value='ajay@richagroup.com'>ajay@richagroup.com</option>
                                                                <option value='aloknath@richagroup.com'>aloknath@richagroup.com</option>
                                                                <option value='anjusachdeva@richagroup.com'>anjusachdeva@richagroup.com</option>
                                                                <option value='asareen@richagroup.com'>asareen@richagroup.com</option>
                                                                <option value='asham.thapar@richagroup.com'>asham.thapar@richagroup.com</option>
                                                                <option value='asoni@richagroup.com'>asoni@richagroup.com</option>
                                                                <option value='balraj@richagroup.com'>balraj@richagroup.com</option>
                                                                <option value='brijeshchopra@richagroup.com'>brijeshchopra@richagroup.com</option>
                                                                <option value='bschadha@richagroup.com'>bschadha@richagroup.com</option>
                                                                <option value='deepasharma@richagroup.com'>deepasharma@richagroup.com</option>
                                                                <option value='gauravdixit@richagroup.com'>gauravdixit@richagroup.com</option>
                                                                <option value='gauravu@richagroup.com'>gauravu@richagroup.com</option>
                                                                <option value='gulshanahuja@richagroup.com'>gulshanahuja@richagroup.com</option>
                                                                <option value='gurdeep@richagroup.com'>gurdeep@richagroup.com</option>
                                                                <option value='harishs@richagroup.com'>harishs@richagroup.com</option>
                                                                <option value='harisingh@richagroup.com'>harisingh@richagroup.com</option>
                                                                <option value='hemantk@richagroup.com'>hemantk@richagroup.com</option>
                                                                <option value='jitenderk@richagroup.com'>jitenderk@richagroup.com</option>
                                                                <option value='kanishk@richagroup.com'>kanishk@richagroup.com</option>
                                                                <option value='karanuppal@richagroup.com'>karanuppal@richagroup.com</option>
                                                                <option value='kgaba@richagroup.com'>kgaba@richagroup.com</option>
                                                                <option value='kumarashish@richagroup.com'>kumarashish@richagroup.com</option>
                                                                <option value='MAHIPAL@RICHAGROUP.COM'>MAHIPAL@RICHAGROUP.COM</option>
                                                                <option value='manoj@richagroup.com'>manoj@richagroup.com</option>
                                                                <option value='mgarg@richagroup.com'>mgarg@richagroup.com</option>
                                                                <option value='msobti@richagroup.com'>msobti@richagroup.com</option>
                                                                <option value='neerajr@richagroup.com'>neerajr@richagroup.com</option>
                                                                <option value='paramjeet@richagroup.com'>paramjeet@richagroup.com</option>
                                                                <option value='pawanahuja@richagroup.com'>pawanahuja@richagroup.com</option>
                                                                <option value='poonam@richagroup.com'>poonam@richagroup.com</option>
                                                                <option value='prem.narayan@richagroup.com'>prem.narayan@richagroup.com</option>
                                                                <option value='puneetk@richagroup.com'>puneetk@richagroup.com</option>
                                                                <option value='raghav@richagroup.com'>raghav@richagroup.com</option>
                                                                <option value='rahulchawla@richagroup.com'>rahulchawla@richagroup.com</option>
                                                                <option value='rajiv@richagroup.com'>rajiv@richagroup.com</option>
                                                                <option value='ramendra.raman@richagroup.com'>ramendra.raman@richagroup.com</option>
                                                                <option value='ravindder.rathore@richagroup.com'>ravindder.rathore@richagroup.com</option>
                                                                <option value='rekhaahuja@richagroup.com'>rekhaahuja@richagroup.com</option>
                                                                <option value='renu@richagroup.com'>renu@richagroup.com</option>
                                                                <option value='rmalhotra@richagroup.com'>rmalhotra@richagroup.com</option>
                                                                <option value='rohitsetia@richagroup.com'>rohitsetia@richagroup.com</option>
                                                                <option value='rohitsrivastava@richagroup.com'>rohitsrivastava@richagroup.com</option>
                                                                <option value='ruchi.saxena@richagroup.com'>ruchi.saxena@richagroup.com</option>
                                                                <option value='satishsachdeva@richagroup.com'>satishsachdeva@richagroup.com</option>
                                                                <option value='shipra@richagroup.com'>shipra@richagroup.com</option>
                                                                <option value='shivrana@richagroup.com'>shivrana@richagroup.com</option>
                                                                <option value='shwetank.paliwal@richagroup.com'>shwetank.paliwal@richagroup.com</option>
                                                                <option value='suneer.dua@richagroup.com'>suneer.dua@richagroup.com</option>
                                                                <option value='sunil.asani@richagroup.com'>sunil.asani@richagroup.com</option>
                                                                <option value='sunil@richagroup.com'>sunil@richagroup.com</option>
                                                                <option value='sunilkumar@richagroup.com'>sunilkumar@richagroup.com</option>
                                                                <option value='suresh@richagroup.com'>suresh@richagroup.com</option>
                                                                <option value='taimoor@richagroup.com'>taimoor@richagroup.com</option>
                                                                <option value='urmila.bisht@richagroup.com'>urmila.bisht@richagroup.com</option>
                                                                <option value='vikas.saxena@richagroup.com'>vikas.saxena@richagroup.com</option>
                                                            </select>
                                                        </div>
                                                    </div>

                                                    <div class="col-md-4  col-sm-12">
                                                        <label>Name</label>
                                                    </div>
                                                    <div class="col-md-8  col-sm-12 form-group">
                                                        <input type="text" id="txtName" class="form-control" name="email-id" placeholder="Name" />
                                                    </div>

                                                    <%--     <div class="col-md-4  col-sm-12">
                                                        <label>Date</label>
                                                    </div>
                                                    <div class="col-md-8 col-sm-12 form-group">
                                                        <input type="text" id="txtDate" disabled="disabled" class="form-control" name="email-id" placeholder="Date" />
                                                    </div>--%>

                                                    <div class="col-md-4  col-sm-12">
                                                        <label>Demo covered all related topics</label>
                                                    </div>
                                                    <div class="col-md-2  col-sm-6 form-group">
                                                        <div class="form-check">
                                                            <input class="form-check-input" type="radio" name="RdAllRelatedtopics" value="Yes" checked="checked" />
                                                            <label class="form-check-label" for="flexRadioDefault1">
                                                                Yes                                       
                                                            </label>
                                                        </div>
                                                    </div>
                                                    <div class="col-md-6  col-sm-6 form-group">
                                                        <div class="form-check">
                                                            <input class="form-check-input" type="radio" name="RdAllRelatedtopics" value="No" />
                                                            <label class="form-check-label" for="flexRadioDefault2">
                                                                No                                 
                                                            </label>
                                                        </div>
                                                    </div>

                                                    <div class="col-md-4  col-sm-12">
                                                        <label>if no what was not covered </label>
                                                    </div>
                                                    <div class="col-md-8  col-sm-12 form-group">
                                                        <textarea rows="3" id="txtRelatedTopics" disabled class="form-control" placeholder=""></textarea>
                                                    </div>


                                                    <div class="col-md-4  col-sm-12">
                                                        <label>Do you want one more session </label>
                                                    </div>
                                                    <div class="col-md-2 col-sm-6 form-group">
                                                        <div class="form-check">
                                                            <input class="form-check-input" type="radio" name="RdDoYouWantMoreSession" value="Yes" />
                                                            <label class="form-check-label" for="flexRadioDefault1">
                                                                Yes                                       
                                                            </label>
                                                        </div>
                                                    </div>
                                                    <div class="col-md-6 col-sm-6 form-group">
                                                        <div class="form-check">
                                                            <input class="form-check-input" type="radio" name="RdDoYouWantMoreSession" value="No" checked="checked" />
                                                            <label class="form-check-label" for="flexRadioDefault2">
                                                                No                                 
                                                            </label>
                                                        </div>
                                                    </div>
                                                    <div class="col-md-4 col-sm-12">
                                                        <label>which topic you want to see </label>
                                                    </div>
                                                    <div class="col-md-8 col-sm-12 form-group">
                                                        <textarea rows="3" id="txtDoYouWantMoreSession" disabled class="form-control" placeholder=""></textarea>
                                                    </div>



                                                    <div class="col-md-4 col-sm-12 ">
                                                        <label>How soon you think we should shift to WFX  </label>
                                                    </div>
                                                    <div class="col-md-8 col-sm-12 form-group">
                                                        <textarea rows="3" id="txtweshouldshifttoWFX" class="form-control" placeholder=""></textarea>
                                                    </div>

                                                    <div class="col-md-4 col-sm-12">
                                                        <label>how friendly you found wfx for you & your team to work on it  </label>
                                                    </div>
                                                    <div class="col-md-8 col-sm-12 form-group">
                                                        <textarea rows="3" id="txthowfriendlyyoufoundwfx" class="form-control" placeholder=""></textarea>
                                                    </div>

                                                    <div class="col-md-4 col-sm-12 ">
                                                        <label>WFX features you liked most </label>
                                                    </div>
                                                    <div class="col-md-8 col-sm-12 form-group">
                                                        <textarea rows="3" id="txtWFXfeaturesyoulikedmost" class="form-control" placeholder=""></textarea>
                                                    </div>

                                                    <div class="col-md-4 col-sm-12">
                                                        <label>Additional features required  </label>
                                                    </div>
                                                    <div class="col-md-8 col-sm-12 form-group">
                                                        <textarea rows="3" id="txtAddlfeaturesrequiredingims" class="form-control" placeholder=""></textarea>
                                                    </div>

                                                    <div class="col-md-4 col-sm-12">
                                                        <label>Suggestions  </label>
                                                    </div>
                                                    <div class="col-md-8 col-sm-12 form-group">
                                                        <textarea rows="3" id="txtSuggestions" class="form-control" placeholder=""></textarea>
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
