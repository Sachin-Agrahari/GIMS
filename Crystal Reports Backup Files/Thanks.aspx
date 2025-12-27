<%@ Page Language="C#" AutoEventWireup="true" Inherits="Dashboard_Thanks" Codebehind="Thanks.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <meta charset="UTF-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <link rel="stylesheet" href="assets/css/bootstrap.css" />
    <script src="/JS/CommnUserControl/jquery-1.7.2.js"></script>
    <link href="assets/css/app.css" rel="stylesheet" />

    <script>
        var URL = "Feedback_Forms.aspx";

        $(document).ready(function () {

            //var currentdate = new Date();
            //var datetime = currentdate.getDate() + "/"
            //            + (currentdate.getMonth() + 1) + "/"
            //            + currentdate.getFullYear() + " "
            //            + currentdate.getHours() + ":"
            //            + (currentdate.getMinutes() < 10 ? "0" + currentdate.getMinutes() : currentdate.getMinutes());

            //$("#txtDate").val(datetime);

            $('input[name="RdAllRelatedtopics"]').change(function () {
                var RdAllRelatedtopics = $('input[name="RdAllRelatedtopics"]:checked').val();
                if (RdAllRelatedtopics == "Yes") {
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
                            alert('Record Saved successfully ! ');
                        }

                    }
                });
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

                            if ( this.AllRelatedTopicsYN  == "Yes") 
                                $("#txtRelatedTopics").removeAttr("disabled");                
                            else
                                $("#txtRelatedTopics").attr("disabled", "disabled");
                            $('#txtRelatedTopics').val(this.AllRelatedTopics);


                            $('input:radio[name=RdDoYouWantMoreSession][value=' + this.MoreSessionYN + ']').attr('checked', true);
                              
                            if ( this.MoreSessionYN  == "Yes") 
                                $("#txtDoYouWantMoreSession").removeAttr("disabled");                
                            else
                                $("#txtDoYouWantMoreSession").attr("disabled", "disabled");
                            $('#txtDoYouWantMoreSession').val(this.MoreSession);

                            $('#txtweshouldshifttoWFX').val(this.WeShouldShiftToWFX);
                            $('#txthowfriendlyyoufoundwfx').val(this.FriendlyFoundWFX);
                            $('#txtWFXfeaturesyoulikedmost').val(this.WFX_FeaturesLike);
                            $('#txtAddlfeaturesrequiredingims').val(this.AddFeaturesInGIMS);
                            $('#txtSuggestions').val(this.Suggestions);

                            $("#btnSubmit").text("Update");
                        });
                    },
                    failure: function (errMsg) {
                        $('#errorMessage').text(errMsg);
                    }
                });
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
        <div>
            <div class="main-content container-fluid" style="max-width: 1000px;">
                <section id="basic-horizontal-layouts">
                    <div class="row match-height">
                        <div class="col-md-12 col-12">
                            <div class="card">
                                <div class="card-header">
                                    <h4 class="card-title">Thanks for given Your valuable feedback </h4>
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
