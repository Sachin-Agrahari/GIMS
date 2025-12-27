<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="True" Inherits="PendingDashboard" CodeBehind="PendingDashboard.aspx.cs" EnableSessionState="True" %>

<%@ Import Namespace="System.Web.Optimization" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <meta charset="UTF-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <link rel="stylesheet" href="Dashboard/assets/css/bootstrap.css" />


    <link href="css/custom.min.css" rel="stylesheet" />

    <%: Scripts.Render("~/bundles/bootstrap") %>
    <%--    <%: Scripts.Render("~/bundles/jquery") %>--%>
    <%: Styles.Render("~/bundles/theme") %>
    <script src="/JS/CommnUserControl/jquery-1.12.4.js" type="text/javascript"></script>
    <%--    <script src="/JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>--%>

    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <style type="text/css">
        /*.progress-description, .info-box-text {
            display: block;
            font-size: 14px;
            white-space: normal;
            overflow: hidden;
            text-overflow: ellipsis;
        }*/

        .ui-dialog-titlebar {
            font-size: 16px;
            font-weight: bold;
            padding-left: 25px;
        }

        #dialogMain {
            /*max-width: 1600px;*/
        }

        .small-box > .inner {
            padding-left: 10px;
            padding-top: 5px;
            height: 80px;
        }

        .media {
            margin-top: 10px;
            color: #727e8c;
        }

        .event .media-body a.title {
            font-weight: bold;
            color: #727e8c !important;
        }

        .DvFont {
            font-family: "Helvetica Neue",Helvetica,Arial,sans-serif !important;
            font-size: 14px !important;
            line-height: 1.42857143 !important;
        }
    </style>


    <script type="text/javascript">
        var downloadComplete = true;
        var intervalListener = window.setInterval(function () {
            if (downloadComplete)
                CallCheckDownload();
        }, 1000);
       <%-- var _lblMsg = '<%=lblMsg.ClientID%>';--%>
        function CallCheckDownload() {



            $.ajax({
                type: "POST",
                url: "PendingDashboard.aspx/CheckDownload",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (r) {
                    updateStatus('completed', r.d);
                    if (r.d.indexOf('000ABORT_CHECK000') > -1) {
                        downloadComplete = true;
                        // Write further code per your requirement
                    };
                },
                error: function (r) {
                    console.log('Check error : ' + r.responseText);
                },
                failure: function (r) {
                    console.log('Check failure : ' + r.responseText);
                }
            });
            if (!downloadComplete)
                window.clearInterval(intervalListener);
        };
        function updateStatus(status, msg) {
            //  document.getElementById(_lblMsg).innerHTML = msg;
            if (msg != '') {
                if (msg.split('*')[1] == "1") {
                    downloadComplete = false;
                }

                $("#dvDashboard").empty();
                $("#dvDashboard").append(msg.split('*')[0]);

            }

        };

        function OpenValidPopup(view) {
            alert("Please login with " + view);
        }

        $(document).ready(function () {
            BindUser();

            $("#ddlChangeView").change(function () {
                downloadComplete = true;
                var ChangeView = $("#ddlChangeView").find("option:selected").text()
                $.ajax({
                    type: "POST",
                    url: "PendingDashboard.aspx/ChangeUser",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    data: "{User:" + JSON.stringify(ChangeView) + "}",
                    success: function (r) {
                        $("#dvDashboard").empty();
                    },
                    error: function (r) {
                        console.log('Check error : ' + r.responseText);
                    },
                    failure: function (r) {
                        console.log('Check failure : ' + r.responseText);
                    }
                });

            });

            $("#btnExecute", window.parent.document).click(function () {

                var PDMerchant = "";
                $("#ddlMasterPDMerchant option:selected", window.parent.document).each(function () {
                    var $this = $(this);
                    if ($this.length) {
                        var selText = $this.text();
                        PDMerchant = selText;
                    }
                });

                window.open("PendingDashboard.aspx?ChangeMasterPage=true&MerchantName=" + PDMerchant, 'iframe');
            });
        });

        function OpenPendingPopup(URL, width, height, title, popup) {


            if (popup == 1) {
                window.open(URL, 'popup_windko', 'width=1200,height=800,left=100,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1')
            }
            else {
                var $dialog = $('<div id="dialogMain"></div>')
                    .html('<iframe style="border: 0px;" src="' + URL + '" width="100%" height="100%"></iframe>')
                    .dialog({
                        autoOpen: false,
                        modal: true,
                       // width: '100%',
                        //show: 'blind',
                        //hide: 'blind',                     
                        height: (height == 0 ? 700 : height),
                         width: (width == "" ? "1350px" : width),
                        title: title,
                        responsive: true
                    });
                $dialog.dialog('open');
            }

        }

        function BindUser() {

            $.ajax({
                type: "POST",
                url: "PendingDashboard.aspx/BindUser",
                contentType: "application/json; charset=utf-8",
                dataType: "json",

                success: function (response) {
                    var sou = response.d;
                    $("#ddlChangeView").find('option').remove();
                    //  $("#ddlChangeView").append($("<option></option>").val('0').html('-Select-'));
                    $.each(sou, function (data, value) {
                        $("#ddlChangeView").append($("<option></option>").val(value.DataId).html(value.DataValue));
                    });

                },
                error: function (r) {
                    console.log('Check error : ' + r.responseText);
                },
                failure: function (r) {
                    console.log('Check failure : ' + r.responseText);
                }
            });

        }

    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="container DvFont" style="max-width: 1200px; width: 100%; text-align: left; margin-top: 10px;">
        <div class="clearfix"></div>
        <div class="row">
            <div class="col-md-9">
                <div class="x_content">
                    <div class="row">
                        <asp:Literal ID="ltrReport" runat="server"></asp:Literal>
                        <div id="dvDashboard">
                            <center>
                                <img src="images/Process.gif" />
                            </center>
                        </div>
                    </div>
                </div>
            </div>
            <div class="col-md-3">
                <div class="x_panel">
                    <select class="form-control" id="ddlChangeView">
                        <option value="0">-Select-</option>
                        <option value="2">-Select2-</option>
                    </select>

                    <%--   <asp:DropDownList ID="DropDownList1" runat="server">

                    </asp:DropDownList>--%>
                    <%--<div class="x_title">
                        <h2>Notification</h2>

                        <div class="clearfix"></div>
                    </div>
                    <div class="x_content" style="font-size: 11px;">

                        <asp:Literal ID="ltrNotificationLink" runat="server"></asp:Literal>

                    </div>--%>
                </div>

                <div class="x_panel">
                    <div class="x_title">
                        <h2>Recent Link</h2>

                        <div class="clearfix"></div>
                    </div>
                    <div class="x_content" style="font-size: 11px;">

                        <asp:Literal ID="ltrRecentLink" runat="server"></asp:Literal>

                    </div>
                </div>
            </div>
        </div>
</asp:Content>

