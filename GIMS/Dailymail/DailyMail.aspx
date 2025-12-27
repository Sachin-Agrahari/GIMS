<%@ Page Language="C#" AutoEventWireup="true" CodeFile="DailyMail.aspx.cs" Inherits="Dailymail_DailyMail" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <link rel="stylesheet" href="Dashboard/assets/css/bootstrap.css" />

    <script src="/JS/CommnUserControl/jquery-1.12.4.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>

    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <link href="css/custom.min.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/CommonClass.css" rel="stylesheet" />

    <style>
        .header {
            position: sticky;
            top: 0;
            background: white;
        }

        #loader {
            position: absolute;
            left: 50%;
            top: 30%;
            z-index: 1;
            width: 120px;
            height: 120px;
            margin: -76px 0 0 -76px;
            border: 16px solid #f3f3f3;
            border-radius: 50%;
            border-top: 16px solid #3498db;
            -webkit-animation: spin 2s linear infinite;
            animation: spin 2s linear infinite;
        }

        @-webkit-keyframes spin {
            0% {
                -webkit-transform: rotate(0deg);
            }

            100% {
                -webkit-transform: rotate(360deg);
            }
        }

        @keyframes spin {
            0% {
                transform: rotate(0deg);
            }

            100% {
                transform: rotate(360deg);
            }
        }

        /* Add animation to "page content" */
        .animate-bottom {
            position: relative;
            -webkit-animation-name: animatebottom;
            -webkit-animation-duration: 1s;
            animation-name: animatebottom;
            animation-duration: 1s;
        }

        @-webkit-keyframes animatebottom {
            from {
                bottom: -100px;
                opacity: 0;
            }

            to {
                bottom: 0px;
                opacity: 1;
            }
        }

        @keyframes animatebottom {
            from {
                bottom: -100px;
                opacity: 0;
            }

            to {
                bottom: 0;
                opacity: 1;
            }
        }
    </style>


    <script>
        var URL = "DailyMail.aspx";
        $(document).ready(function () {
            // Report();
        });

        function OnLoadCallMethod(ReportType) {
            $("#HdReportType").val(ReportType);
            Report();
        }

        function Report() {

            var ReportType = $("#HdReportType").val();

            $("#Dv_Report").empty()
            $.ajax(
            {
                type: "GET",
                url: URL + "/BindReport",
                contentType: "application/json; charset=utf-8",
                data: { ReportType: JSON.stringify(ReportType) },
                dataType: "json",
                async: false,
                beforeSend: function () {
                    // Show image container
                    $("#loader").show();
                },
                complete: function (data) {
                    // Hide image container
                    $("#loader").hide();
                },
                success: function (response) {
                    $("#Dv_Report").append(response.d);
                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });

        }

        function OpenPopup(Code, StartDate, EndDate) {

            var page = "/Forms/ManualPunch/ManualPunch.aspx?ChangeMasterPage=true&Code=" + Code + "&FromDate=" + StartDate + "&ToDate=" + EndDate + "&Hour84=1";

            var $dialog = $('<div></div>')
                           .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="100%"></iframe>')
                           .dialog({
                               autoOpen: false,
                               modal: true,
                               show: 'blind',
                               hide: 'blind',
                               height: 700,
                               width: "1300px",
                               title: ""
                           });
            $dialog.dialog('open');
        }

    </script>

</head>
<body>
    <form id="form1" runat="server">
        <input id="HdReportType" type="hidden" />

        <!-- Image loader -->
        <div id='loader' style='display: none;'>
            <%--<img src='\images\ajax-loader.gif' width='32px' height='32px'>--%>
        </div>
        <!-- Image loader -->

        <div>
            <div class="container">
                <div class="row">
                    <%--   <div class="col-sm-12 col-12">
                        <h2>Attendance 84 Hour </h2>
                    </div>--%>
                </div>
                <div class="row">
                    <div style="max-height: 500px;">
                        <div id="Dv_Report" style="max-height: 500px;" ></div>
                    </div>

                </div>
            </div>
        </div>
    </form>
</body>
</html>
