<%@ Page Language="C#" AutoEventWireup="true" Inherits="GIMS_Review" Codebehind="Review.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <meta charset="UTF-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />

    <link rel="stylesheet" href="/Dashboard/assets/css/bootstrap.css" />
    <script src="/JS/CommnUserControl/jquery-1.7.2.js"></script>
    <script src="/JS/CommnUserControl/jquery-1.12.4.js"></script>
    <link href="JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <link href="/Dashboard/assets/css/app.css" rel="stylesheet" />
    <script src="/Dashboard/Multiselect/jquery-editable-select.js"></script>
    <link href="/Dashboard/Multiselect/jquery-editable-select.css" rel="stylesheet" />
    <style>
        .WFX {
            border-width: 1px;
            border-color: #9f9fa4;
            border-style: solid;
        }
    </style>
    <script>
        var URL = "Review.aspx";

        $(document).ready(function () {

            $(".GIMS").show();
            //$(".PADS").hide();
            //$(".VFM").hide();
            //$(".WFX").hide();

            // $("#HTitle").html("FEEDBACK GIMS, PADS, VFM PROBLEMS / SUGGESTIONS");

            $('#txtemail_id').editableSelect({
                effects: 'default', onSelect: function (element) {
                    $("#hdSelectMail").val($(this).val());
                }
            });

            $("#btnPrint").click(function () {
                var Email = $("#txtemail_id").val();
                var ReviewType = $("#ddlReviewType").find("option:selected").val();

                window.open("/Reports/ReportGetData.aspx?Email=" + Email + "&ReviewType=" + ReviewType + "&ReportName=WFXReview&CheckSession=0", "_PopupReview", 'width=1200,height=800,left=100,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1')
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

            $("#btnPreSubmit").click(function () {
                var txtEmail = $("#txtemail_id").val();
                if (!validateEmail(txtEmail)) {
                    alert("Enter Valid Mail ID");
                    return;
                }
                //$("#btnPreSubmit").hide();
                SaveRecord(1);
            });

            $("#btnSubmit").click(function () {
                var txtEmail = $("#txtemail_id").val();
                if (!validateEmail(txtEmail)) {
                    alert("Enter Valid Mail ID");
                    return;
                }
                $("#btnSubmit").hide();
                SaveRecord(2);
            });

            $("#txtemail_id").change(function () {
                var email_id = $("#txtemail_id").val();
                GetData(email_id)
            });

            $("#txtemail_id").blur(function () {
                var email_id = $("#txtemail_id").val();

                //$(".GIMS").hide();
                //$(".PADS").hide();
                //$(".VFM").hide();
                //$(".WFX").hide();
                $("#ddlReviewType").empty();

                $.ajax(
              {
                  type: "GET",
                  url: URL + "/EnableMail",
                  contentType: "application/json; charset=utf-8",
                  data: { Email: JSON.stringify(email_id) },
                  dataType: "json",
                  async: true,
                  success: function (response) {

                      //var cnt = 0;
                      //var Head = "GIMS";
                      $.each(response.d, function () {


                          if (this.Fabric_W == "1")
                              $("#ddlReviewType").append('<option value="Fabric-Knits">Fabric-Knits</option>');

                          if (this.Fabric_k == "1")
                              $("#ddlReviewType").append('<option value="Fabric-Woven">Fabric-Woven</option>');
                          if (this.Inventory == "1")
                              $("#ddlReviewType").append('<option value="Inventory Fabric- Trims">Inventory Fabric- Trims</option>');
                          if (this.M_Sample == "1")
                              $("#ddlReviewType").append('<option value="Merchandising -Sampling Order">Merchandising -Sampling Order</option>');
                          if (this.M_Bulk == "1")
                              $("#ddlReviewType").append('<option value="Merchandising- Bulk Order">Merchandising- Bulk Order</option>');

                          if (this.Production == "1") {
                              $("#ddlReviewType").append('<option value="QA/QC">QA/QC</option>');
                              $("#ddlReviewType").append('<option value="Production">Production</option>');
                          }

                          if (this.Shpping == "1") {
                              $("#ddlReviewType").append('<option value="Shipping">Shipping</option>');
                              $("#ddlReviewType").append('<option value="Shipping_New">Shipping_New</option>');
                              $("#ddlReviewType").append('<option value="Banking/Accounts">Banking/Accounts</option>');
                              //$("#ddlReviewType").append('<option value="Accounts">Accounts</option>');
                              $("#ddlReviewType").append('<option value="Imports">Imports</option>');
                          }

                          if (this.Finance == "1")
                              $("#ddlReviewType").append('<option value="Finance">Finance</option>');

                          //if (this.Flag_Su == "1") {
                          //    //  $("#HTitle").html("FEEDBACK WFX / (GIMS, PADS, VFM) PROBLEMS / SUGGESTIONS");

                          //    Head = "WFX / (";
                          //    $("#hdFeedbackType").val(1);
                          //    $(".GIMS").show();
                          //    $(".WFX").show();
                          //    cnt = 1;
                          //}

                          //if (this.GIMS_Flag == "1") {
                          //    Head += "GIMS";
                          //    //  $("#HTitle").html("FEEDBACK GIMS, PADS, VFM PROBLEMS / SUGGESTIONS");
                          //    $("#hdFeedbackType").val(2);
                          //    $(".GIMS").show();
                          //    cnt = 1;
                          //}
                          //if (this.PADS_Flag == "1") {
                          //    if (Head == "")
                          //        Head = "PADS";
                          //    else
                          //        Head += ", PADS";
                          //    //  $("#HTitle").html("FEEDBACK GIMS, PADS, VFM PROBLEMS / SUGGESTIONS");
                          //    $("#hdFeedbackType").val(2);
                          //    $(".PADS").show();
                          //    cnt = 1;
                          //}
                          //if (this.VFM_Flag == "1") {
                          //    if (Head == "")
                          //        Head = "VFM";
                          //    else
                          //        Head += ", VFM";
                          //    $("#HTitle").html("FEEDBACK GIMS, PADS, VFM PROBLEMS / SUGGESTIONS");
                          //    $("#hdFeedbackType").val(2);
                          //    $(".VFM").show();
                          //    cnt = 1;
                          //}

                          //$("#HTitle").html("FEEDBACK " + Head + " PROBLEMS / SUGGESTIONS");

                      });

                      GetData(email_id);

                      //if (cnt != 1) {
                      //    $(".GIMS").show();
                      //}

                  },
                  failure: function (errMsg) {
                      $('#errorMessage').text(errMsg);
                  }
              });

                //var Check = ValidMail(email_id);
                //var number = Check.toString().replace(/[^0-9]/g, '');
                //if (number == 2) {
                //    $("#HTitle").html("FEEDBACK GIMS, PADS, VFM PROBLEMS / SUGGESTIONS");
                //    $("#hdFeedbackType").val(2);
                //    $(".GIMS").show();
                //    $(".WFX").hide();
                //}
                //else if (number == 1) {
                //    $("#HTitle").html("FEEDBACK WFX / (GIMS, PADS, VFM) PROBLEMS / SUGGESTIONS");
                //    $("#hdFeedbackType").val(1);
                //    $(".GIMS").show();
                //    $(".WFX").show();
                //}


            });

            $("#ddlReviewType").change(function () {
                var email_id = $("#txtemail_id").val();
                GetData(email_id)
            });
            function SaveRecord(Mode) {
                var Email = $("#txtemail_id").val();
                var Check = ValidMail(Email);
                var number = Check.toString().replace(/[^0-9]/g, '')

                if (number == 0) {
                    alert("select valid Mail ID");
                    return;
                }

                var Name = $("#txtName").val();
                var email_id = $("#txtemail_id").val();

                var Review_Function = $('#txtFunction').val();
                var Review_Action = $('#txtAction').val();
                var WFX_Transcation = $('#txtWFXTransaction').val();
                var Review_Role = $('#txtRole').val();
                var Review_Frequency = $('#txtFrequencyMonth').val();
                var Review_Time_Taken_per_Tansaction = $('#txtTimeTakenToPerformoneTransaction').val();
                var Review_CurrentProcess = $("#txtCurrentProcess").val();
                var Review_Challenges_CurrentProcess = $("#txtChallengesInCurrentProcess").val();
                var Review_ToBeProcess = $("#txtToBeProcess").val();
                var Review_Advantages_ToBeProcess = $("#txtAdvantagesOfToBeProcess").val();
                var Review_Additional_Requirements = $("#txtAdditionalRequirements").val();
                var Review_Time_Estimated_WFX_Application = $("#txtTimeEstimatedInWFXApplication").val();
                var Review_Savings_In_Min = $("#txtSavingsInMin").val();
                var ReviewType = $("#ddlReviewType").find("option:selected").val();
                var SrNo = $("#HSrNo").val();


                $.ajax({
                    type: 'POST',
                    url: URL + "/SaveRecord",
                    data: "{Name:" + JSON.stringify(Name) + ",email_id:" + JSON.stringify(email_id) + ",ReviewType:" + JSON.stringify(ReviewType) + ",ReviewSrNo:" + JSON.stringify(SrNo) + ",Review_Function:" + JSON.stringify(Review_Function) +
                         ",Review_Action:" + JSON.stringify(Review_Action) + ",WFX_Transcation:" + JSON.stringify(WFX_Transcation) + ",Review_Role:" + JSON.stringify(Review_Role) +
                         ",Review_Frequency:" + JSON.stringify(Review_Frequency) + ",Review_Time_Taken_per_Tansaction:" + JSON.stringify(Review_Time_Taken_per_Tansaction)
                         + ",Review_CurrentProcess:" + JSON.stringify(Review_CurrentProcess) + ",Review_Challenges_CurrentProcess:" + JSON.stringify(Review_Challenges_CurrentProcess)
                         + ",Review_ToBeProcess:" + JSON.stringify(Review_ToBeProcess) + ",Review_Advantages_ToBeProcess:" + JSON.stringify(Review_Advantages_ToBeProcess)
                         + ",Review_Additional_Requirements:" + JSON.stringify(Review_Additional_Requirements) + ",Review_Time_Estimated_WFX_Application:" + JSON.stringify(Review_Time_Estimated_WFX_Application)
                         + ",Review_Savings_In_Min:" + JSON.stringify(Review_Savings_In_Min)
                         + "}",
                    contentType: 'application/json; charset=utf-8',
                    dataType: 'json',
                    success: function (response) {


                        // $("#HSrNo").val(response.d);

                        if (parseInt(response.d) == 0) {
                            alert('Record Saved successfully ! ');
                            // window.open("Thanks.aspx", "_self");
                        }
                        if (Mode == 1) {
                            if (parseFloat(SrNo) > 1)
                                SrNo = parseFloat(SrNo) - 1;
                        }
                        if (Mode == 2) {
                            SrNo = parseFloat(SrNo) + 1;
                        }
                        $("#HSrNo").val(SrNo);

                        GetData(email_id);

                    }
                });
                $("#btnSubmit").show();
            }

            function GetData(Email) {

                var ReviewType = $("#ddlReviewType").find("option:selected").val();
                var SrNo = $("#HSrNo").val();

                $('#txtFunction').val('');
                $('#txtAction').val('');
                $('#txtWFXTransaction').val('');
                $('#txtRole').val('');
                $('#txtFrequencyMonth').val('');
                $('#txtTimeTakenToPerformoneTransaction').val('');
                $("#txtCurrentProcess").val('');
                $("#txtChallengesInCurrentProcess").val('');
                $("#txtToBeProcess").val('');
                $("#txtAdvantagesOfToBeProcess").val('');
                $("#txtAdditionalRequirements").val('');
                $("#txtTimeEstimatedInWFXApplication").val('');
                $("#txtSavingsInMin").val('');

                //$("#btnSubmit").text("Submit");
                $.ajax(
                {
                    type: "GET",
                    url: URL + "/GetData",
                    contentType: "application/json; charset=utf-8",
                    data: { Email: JSON.stringify(Email), ReviewType: JSON.stringify(ReviewType), SrNo: JSON.stringify(SrNo) },
                    dataType: "json",
                    async: true,
                    success: function (response) {

                        $.each(response.d, function () {

                            $('#txtName').val(this.Name);


                            $('#txtFunction').val(this.Review_Function);
                            $('#txtAction').val(this.Review_Action);
                            $('#txtWFXTransaction').val(this.WFX_Transcation);
                            $('#txtRole').val(this.Review_Role);
                            $('#txtFrequencyMonth').val(this.Review_Frequency);
                            $('#txtTimeTakenToPerformoneTransaction').val(this.Review_Time_Taken_per_Tansaction);
                            $("#txtCurrentProcess").val(this.Review_CurrentProcess);
                            $("#txtChallengesInCurrentProcess").val(this.Review_Challenges_CurrentProcess);
                            $("#txtToBeProcess").val(this.Review_ToBeProcess);
                            $("#txtAdvantagesOfToBeProcess").val(this.Review_Advantages_ToBeProcess);
                            $("#txtAdditionalRequirements").val(this.Review_Additional_Requirements);
                            $("#txtTimeEstimatedInWFXApplication").val(this.Review_Time_Estimated_WFX_Application);
                            $("#txtSavingsInMin").val(this.Review_Savings_In_Min);


                            $('#txtFunction').attr("title", this.Review_Function);
                            $('#txtAction').attr("title", this.Review_Action);
                            $('#txtWFXTransaction').attr("title", this.WFX_Transcation);
                            $('#txtRole').attr("title", this.Review_Role);
                            $('#txtFrequencyMonth').attr("title", this.Review_Frequency);
                            $('#txtTimeTakenToPerformoneTransaction').attr("title", this.Review_Time_Taken_per_Tansaction);
                            $("#txtCurrentProcess").attr("title", this.Review_CurrentProcess);
                            $("#txtChallengesInCurrentProcess").attr("title", this.Review_Challenges_CurrentProcess);
                            $("#txtToBeProcess").attr("title", this.Review_ToBeProcess);
                            $("#txtAdvantagesOfToBeProcess").attr("title", this.Review_Advantages_ToBeProcess);
                            $("#txtAdditionalRequirements").attr("title", this.Review_Additional_Requirements);
                            $("#txtTimeEstimatedInWFXApplication").attr("title", this.Review_Time_Estimated_WFX_Application);
                            $("#txtSavingsInMin").attr("title", this.Review_Savings_In_Min);

                            // $("#btnSubmit").val("Update");
                        });

                        if (SrNo == "1")
                            $("#btnPreSubmit").hide();
                        else
                            $("#btnPreSubmit").show();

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
            <input id="hdFeedbackType" type="hidden" value="2" />
            <div class="main-content container-fluid" style="max-width: 1000px;">
                <section id="basic-horizontal-layouts" class="basic-choices">
                    <input id="hdSelectMail" type="hidden" />
                    <div class="row match-height">
                        <div class="col-md-12 col-12">
                            <div class="card">
                                <%--       <div class="card-header">
                                    <h4 class="card-title" id="HTitle">Review </h4>
                                 
                                </div>--%>
                                <div class="card-content">
                                    <div class="card-body">
                                        <form class="form form-horizontal">
                                            <div class="form-body">
                                                <div class="row">
                                                    <div class="col-md-3  col-sm-12 WFX">
                                                        <label>Email/Name</label>
                                                    </div>
                                                    <div class="col-md-5  col-sm-12 form-group WFX">
                                                        <%--  <input type="email" id="txtemail_id" class="form-control" name="email-id" required placeholder="Email" />--%>

                                                        <div class="form-group">
                                                            <select class="choices form-select" id="txtemail_id">
                                                                <option value="Accessory72@richagroup.com">Accessory72@richagroup.com</option>
                                                                <option value="ajay@richagroup.com">ajay@richagroup.com</option>
                                                                <option value="alok@richagroup.com">alok@richagroup.com</option>
                                                                <option value="amitabh.chakarvarty@richagroup.com">amitabh.chakarvarty@richagroup.com</option>
                                                                <option value="anjusachdeva@richagroup.com">anjusachdeva@richagroup.com</option>
                                                                <option value="asareen@richagroup.com">asareen@richagroup.com</option>
                                                                <option value="asoni@richagroup.com">asoni@richagroup.com</option>
                                                                <option value="bidhi@richagroup.com">bidhi@richagroup.com</option>
                                                                <option value="bijay@richagroup.com">bijay@richagroup.com</option>
                                                                <option value="brijesh@richagroup.com">brijesh@richagroup.com</option>
                                                                <option value="brijeshchopra@richagroup.com">brijeshchopra@richagroup.com</option>
                                                                <option value="cprakash@richagroup.com">cprakash@richagroup.com</option>
                                                                <option value="deepasharma@richagroup.com">deepasharma@richagroup.com</option>
                                                                <option value="dinesh@richagroup.com">dinesh@richagroup.com</option>
                                                                 <option value="dillip@richagroup.com">dillip@richagroup.com</option>
                                                                <option value="gagandeep.singh@richagroup.com">gagandeep.singh@richagroup.com</option>
                                                                <option value="gaurav.sharma@richagroup.com">gaurav.sharma@richagroup.com</option>
                                                                <option value="gurdeep@richagroup.com">gurdeep@richagroup.com</option>
                                                                <option value="harishs@richagroup.com">harishs@richagroup.com</option>
                                                                <option value="jasbirrathi@richagroup.com">jasbirrathi@richagroup.com</option>
                                                                <option value="kanishk@richagroup.com">kanishk@richagroup.com</option>
                                                                <option value="kgaba@richagroup.com">kgaba@richagroup.com</option>
                                                                <option value="kumarashish@richagroup.com">kumarashish@richagroup.com</option>
                                                                <option value="MAHIPAL@RICHAGROUP.COM">MAHIPAL@RICHAGROUP.COM</option>
                                                                <option value="manchanda@richagroup.com">manchanda@richagroup.com</option>
                                                                <option value="mkumar@richagroup.com">mkumar@richagroup.com</option>
                                                                <option value="mohansingh@richagroup.com">mohansingh@richagroup.com</option>
                                                                <option value="neerajr@richagroup.com">neerajr@richagroup.com</option>
                                                                <option value="neeti.vasudeva@richagroup.com">neeti.vasudeva@richagroup.com</option>
                                                                <option value="neil@richagroup.com">neil@richagroup.com</option>
                                                                <option value="patel.chetan@richagroup.com">patel.chetan@richagroup.com</option>
                                                                <option value="pawan.arya@richagroup.com">pawan.arya@richagroup.com</option>
                                                                <option value="poonam@richagroup.com">poonam@richagroup.com</option>
                                                                <option value="pramodjoshi@richagroup.com">pramodjoshi@richagroup.com</option>
                                                                <option value="rabinder@richagroup.com">rabinder@richagroup.com</option>
                                                                <option value="ramendra.raman@richagroup.com">ramendra.raman@richagroup.com</option>
                                                                <option value="ravindder.rathore@richagroup.com">ravindder.rathore@richagroup.com</option>
                                                                <option value="ravindermishra@richagroup.com">ravindermishra@richagroup.com</option>
                                                                <option value="rbisht@richagroup.com">rbisht@richagroup.com</option>
                                                                <option value="rekhaahuja@richagroup.com">rekhaahuja@richagroup.com</option>
                                                                <option value="renu@richagroup.com">renu@richagroup.com</option>
                                                                <option value="rmalhotra@richagroup.com">rmalhotra@richagroup.com</option>
                                                                <option value="rngautam@richagroup.com">rngautam@richagroup.com</option>
                                                                <option value="rohitsrivastava@richagroup.com">rohitsrivastava@richagroup.com</option>
                                                                <option value="ruchi.saxena@richagroup.com">ruchi.saxena@richagroup.com</option>
                                                                <option value="rusingha.behera@richagroup.com">rusingha.behera@richagroup.com</option>
                                                                <option value="sandhya@richagroup.com">sandhya@richagroup.com</option>
                                                                <option value="Satnam.singh@richagroup.com">Satnam.singh@richagroup.com</option>
                                                                <option value="shipra@richagroup.com">shipra@richagroup.com</option>
                                                                <option value="shivrana@richagroup.com">shivrana@richagroup.com</option>
                                                                <option value="smukherjee@richagroup.com">smukherjee@richagroup.com</option>
                                                                <option value="suneer.dua@richagroup.com">suneer.dua@richagroup.com</option>
                                                                <option value="sunilkumar@richagroup.com">sunilkumar@richagroup.com</option>
                                                                <option value="suresh@richagroup.com">suresh@richagroup.com</option>
                                                                <option value="taimoor@richagroup.com">taimoor@richagroup.com</option>
                                                                <option value="tripathi@richagroup.com">tripathi@richagroup.com</option>
                                                                <option value="umashankar@richagroup.com">umashankar@richagroup.com</option>
                                                                <option value="urmila.bisht@richagroup.com">urmila.bisht@richagroup.com</option>
                                                                <option value="vikas.saxena@richagroup.com">vikas.saxena@richagroup.com</option>
                                                                <option value="navroop@richagroup.com">navroop@richagroup.com</option>
                                                                <option value="praveensharma@richagroup.com">praveensharma@richagroup.com</option>
                                                                <option value="sahil.modi@richagroup.com">sahil.modi@richagroup.com</option>

                                                                <%--  <option value='ajay@richagroup.com'>ajay@richagroup.com</option>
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
                                                                <option value='rohitsrivasatava@richaroup.com'>rohitsrivasatava@richaroup.com</option>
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
                                                                <option value='vikas.saxena@richagroup.com'>vikas.saxena@richagroup.com</option>--%>
                                                            </select>
                                                        </div>
                                                    </div>

                                                    <div class="col-md-4  col-sm-12 form-group WFX">
                                                        <input type="text" id="txtName" class="form-control" name="email-id" placeholder="Name" />
                                                    </div>
                                                    <fieldset>
                                                        <%--    <legend>WFX</legend>--%>
                                                        <div class="row">

                                                            <div class="col-md-3  col-sm-12 WFX">
                                                                <label></label>
                                                            </div>
                                                            <div class="col-md-9  col-sm-12 form-group WFX">
                                                                <select id="ddlReviewType" class="choices form-select"  style="width: 85%;float: left;" >
                                                                    <%--           <option value="Sampling">Sampling</option>
                                                                    <option value="Bulk Order">Bulk Order</option>--%>
                                                                    <%--          <option value="Fabric-Knits">Fabric-Knits</option>
                                                                    <option value="Fabric-Woven">Fabric-Woven</option>
                                                                    <option value="Inventory Fabric- Trims">Inventory Fabric- Trims</option>
                                                                    <option value="Merchandising -Sampling Order">Merchandising -Sampling Order</option>
                                                                    <option value="Merchandising- Bulk Order">Merchandising- Bulk Order</option>
                                                                    <option value="Shipping">Shipping</option>--%>
                                                                </select>
                                                                <input id="btnPrint" type="button" value="Print" class="btnNew"  style="float: left;" />
                                                            </div>

                                                            <div class="col-md-3  col-sm-12 WFX">
                                                                <label>Function / Action</label>
                                                            </div>
                                                            <div class="col-md-5  col-sm-6 form-group WFX">
                                                                <div>
                                                                    <input id="txtFunction" class="form-control" type="text" disabled="disabled" value="Product Development" />
                                                                </div>
                                                            </div>

                                                            <div class="col-md-4  col-sm-6 form-group WFX">
                                                                <div>
                                                                    <input id="txtAction" class="form-control" type="text" disabled="disabled" value="Introduction" />
                                                                </div>
                                                            </div>

                                                            <div class="col-md-3  col-sm-12 WFX">
                                                                <label>WFX Transaction / Role</label>
                                                            </div>
                                                            <div class="col-md-5  col-sm-6 form-group WFX">
                                                                <div>
                                                                    <input id="txtWFXTransaction" class="form-control" disabled="disabled" type="text" value="" />
                                                                </div>
                                                            </div>
                                                            <div class="col-md-4  col-sm-6 form-group WFX">
                                                                <div>
                                                                    <input id="txtRole" class="form-control" type="text" disabled="disabled" value="" />
                                                                </div>
                                                            </div>

                                                            <div class="col-md-3  col-sm-12 WFX">
                                                                <label>Frequency Month/Time Taken Per Transaction</label>
                                                            </div>
                                                            <div class="col-md-5  col-sm-6 col-6  WFX">

                                                                <input id="txtFrequencyMonth" style="border: 1px solid #42709d; background-color: #f7e7ea;" class="form-control" type="text" value="" />

                                                            </div>
                                                            <div class="col-md-4  col-sm-6  col-6 WFX">

                                                                <input id="txtTimeTakenToPerformoneTransaction" style="border: 1px solid #42709d; background-color: #f7e7ea;" class="form-control" type="text" value="" />

                                                            </div>

                                                            <div class="col-md-3  col-sm-12 WFX">
                                                                <label>Current Process</label>
                                                            </div>
                                                            <div class="col-md-9  col-sm-12 form-group WFX">

                                                                <textarea rows="3" id="txtCurrentProcess" disabled="disabled" class="form-control" placeholder=""></textarea>

                                                            </div>

                                                            <div class="col-md-3  col-sm-12 WFX">
                                                                <label>Challenges In Current Process</label>
                                                            </div>
                                                            <div class="col-md-9 col-sm-12 form-group WFX">
                                                                <div>
                                                                    <textarea rows="3" id="txtChallengesInCurrentProcess" disabled="disabled" class="form-control" placeholder=""></textarea>
                                                                </div>
                                                            </div>


                                                            <div class="col-md-3 col-sm-12 WFX">
                                                                <label>To Be Process</label>
                                                            </div>
                                                            <div class="col-md-9  col-sm-12 form-group WFX">
                                                                <div>
                                                                    <textarea rows="3" id="txtToBeProcess" disabled="disabled" class="form-control" placeholder=""></textarea>
                                                                </div>
                                                            </div>


                                                            <div class="col-md-3  col-sm-12 WFX">
                                                                <label>Advantages Of To Be Process</label>
                                                            </div>
                                                            <div class="col-md-9  col-sm-12 form-group WFX">
                                                                <div>
                                                                    <textarea rows="3" id="txtAdvantagesOfToBeProcess" disabled="disabled" class="form-control" placeholder=""></textarea>
                                                                </div>
                                                            </div>

                                                            <div class="col-md-3  col-sm-12 WFX">
                                                                <label>Additional Requirements</label>
                                                            </div>
                                                            <div class="col-md-9  col-sm-12 form-group WFX">
                                                                <div>
                                                                    <textarea rows="3" id="txtAdditionalRequirements" style="border: 1px solid #42709d; background-color: #f7e7ea;" class="form-control" placeholder=""></textarea>
                                                                </div>
                                                            </div>


                                                            <div class="col-md-3  col-sm-12  WFX">
                                                                <label>Time Estimated In WFX Application/Savings In Min</label>
                                                            </div>

                                                            <div class="col-md-5  col-sm-6  col-6 form-group WFX">
                                                                <div>
                                                                    <input id="txtTimeEstimatedInWFXApplication" disabled="disabled" class="form-control" type="text" value="" />
                                                                </div>
                                                            </div>
                                                            <div class="col-md-4  col-sm-6  col-6 form-group WFX">
                                                                <div>
                                                                    <input id="txtSavingsInMin" class="form-control" disabled="disabled" type="text" value="" />
                                                                </div>
                                                            </div>

                                                        </div>
                                                    </fieldset>

                                                    <div class="col-sm-6 d-flex">
                                                        <input id="btnPreSubmit" type="button" class="btn btn-primary me-1 mb-1" style="display: none;" value="Previous" />
                                                    </div>
                                                    <div class="col-sm-6 d-flex justify-content-end">
                                                        <input id="HSrNo" type="hidden" value="1" />
                                                        <input id="btnSubmit" type="button" class="btn btn-primary me-1 mb-1" value="Next" />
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
