<%@ Page Language="C#" AutoEventWireup="true" Inherits="LinePlanTransfer" Codebehind="LinePlanTransfer.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <%--<script src="Scripts/jquery-1.4.1.min.js" type="text/javascript"></script>--%>
    <script type="text/javascript" src="../../../JS/CommnUserControl/jquery-1.7.2.js"></script>
    <link href="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>
    


    <style type="text/css">
        body {
            font-size: .80em;
            font-family: "Helvetica Neue", "Lucida Grande", "Segoe UI", Arial, Helvetica, Verdana, sans-serif;
            margin: 0px;
            padding: 0px;
        }

        .HasTD {
            background-image: url('../../../images/hash.JPG');
            background-position-x: right;
        }
    </style>

    <script type="text/javascript">
        var URL = "LinePlanTransfer.aspx";

        function OnLoadCallEditMethod(Key) {
            $("#HKeyNo").val(Key);
        }

        $(document).ready(function () {
            BindData();



            $("#dialog").dialog({
                autoOpen: false,
                modal: true,
                draggable: false,
                resizable: false,
                position: ['center', 'center'],
                show: 'blind',
                hide: 'blind',
                //  width: 400,

                buttons: {
                    "Confirm": function () {
                        TrnsferIntoGims();
                        $(this).dialog("close");
                    },
                    "Cancel": function () {
                        $(this).dialog("close");
                        var CTRL = $("#dialog").data("CTRL");

                        $("#" + CTRL).show();

                        //  var CTrl = $("#ImgCTrl").val();


                    }
                }
            });


        });

        function BindData() {
            var keyNumber = $("#HKeyNo").val();
            // var keyNumber = "15-8791";
            $.ajax(
            {
                type: "GET",
                url: URL + "/BindData",
                contentType: "application/json; charset=utf-8",
                data: { KeyNO: JSON.stringify(keyNumber) },
                dataType: "json",
                async: false,
                success: function (response) {
                    $("#personDataTable").append(response.d);
                    showColumnCount();
                },
                failure: function (errMsg) {
                    $('#personDataTable').text(errMsg);
                }
            });
        }

        function showColumnCount() {
            var numCols = $("#personDataTable").find('tr')[2].cells.length;
            //alert('Total columns : ' + numCols);
            //for (var c = ((numCols - 1) * 2) ; c > 1; c = c - 2) {
            for (var c = numCols - 1 ; c > 1; c = c - 2) {
                MatchData(c);
                Merge(c);
            }
            Merge(1);
        }

        function Merge(Column_number_to_Merge) {

            $('#personDataTable').each(function () {

                // var Column_number_to_Merge = 1;

                // Previous_TD holds the first instance of same td. Initially first TD=null.
                var Previous_TD = null;
                var i = 1;
                $("tbody", this).find('tr').each(function () {
                    // find the correct td of the correct column
                    // we are considering the table column 1, You can apply on any table column
                    var Current_td = $(this).find('td:nth-child(' + Column_number_to_Merge + ')');



                    if (Previous_TD == null) {
                        // for first row
                        Previous_TD = Current_td;
                        i = 1;
                    }
                    else if (Current_td.text() == Previous_TD.text()) {
                        // the current td is identical to the previous row td
                        // remove the current td
                        Current_td.remove();
                        // increment the rowspan attribute of the first row td instance
                        Previous_TD.attr('rowspan', i + 1);
                        i = i + 1;
                    }
                    else {
                        // means new value found in current td. So initialize counter variable i
                        Previous_TD = Current_td;
                        i = 1;
                    }
                });


            });
        }


        function MatchData(Column_number_to_Merge) {

            $('#personDataTable').each(function () {

                // var Column_number_to_Merge = 1;
                debugger;
                // Previous_TD holds the first instance of same td. Initially first TD=null.
                var PreviousDate_TD = null;
                var PreviousQty_TD = null;
                var Previous_TD = null;
                var i = 1;
                $("tbody", this).find('tr').each(function () {
                    // find the correct td of the correct column
                    // we are considering the table column 1, You can apply on any table column
                    var CurrentDate_td = $(this).find('td:nth-child(1)');

                    var Current_td = $(this).find('td:nth-child(' + Column_number_to_Merge + ')');

                    var CurrentQty_td = $(this).find('td:nth-child(' + (Column_number_to_Merge + 1) + ')');

                    //alert(CurrentDate_td.text());

                    if (PreviousDate_TD == null) {
                        // for first row
                        Previous_TD = Current_td;
                        PreviousDate_TD = CurrentDate_td;
                        PreviousQty_TD = CurrentQty_td;
                        i = 1;
                    }
                    else if (CurrentDate_td.text() == PreviousDate_TD.text()) {

                        if (Current_td.text() == "") {

                            Current_td.text(Previous_TD.text());
                            CurrentQty_td.remove();
                            PreviousQty_TD.attr('rowspan', i + 1);
                            i = i + 1;
                        }

                        if (Current_td.text() != "" && Previous_TD.text() == "") {

                            var x = Current_td.clone().attr('style');
                            Previous_TD.attr('style', x)

                            x = CurrentQty_td.clone().attr('style');
                            PreviousQty_TD.attr('style', x)

                            Previous_TD.text(Current_td.text());
                            Previous_TD.removeAttr('class');

                            PreviousQty_TD.text(CurrentQty_td.text());
                            PreviousQty_TD.removeAttr('class');

                            CurrentQty_td.remove();
                            PreviousQty_TD.attr('rowspan', i + 1);
                            i = i + 1;
                        }

                    }
                    else {
                        // means new value found in current td. So initialize counter variable i
                        PreviousDate_TD = CurrentDate_td;
                        Previous_TD = Current_td;
                        PreviousQty_TD = CurrentQty_td;
                        i = 1;
                    }
                });


            });
        }
        // line, Compcode,KeyNumber
        function ImportGIMS(line, Compcode, KeyNumber, CTrl) {
            $("#HComcode").val(Compcode);
            $("#HLineNo").val(line);
            $("#HKEyNo").val(KeyNumber);

            $(CTrl).hide();

            Validate(CTrl);
        }

        function TrnsferIntoGims() {
            var Compcode = $("#HComcode").val();
            var line = $("#HLineNo").val();
            var KeyNumber = $("#HKEyNo").val();

            $.ajax({
                type: 'POST',
                url: URL + "/TransferToGIMS",
                data: "{LineNO:" + JSON.stringify(line) + ",Compcode:" + JSON.stringify(Compcode) + ",KeyNo:" + JSON.stringify(KeyNumber) + "}",
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (response) {
                    if (response.d != 0) {
                        alert("Record saved successfully !");
                    }
                }
            });
        }
        function Validate(CTrl) {
            var Compcode = $("#HComcode").val();
            var line = $("#HLineNo").val();
            var KeyNumber = $("#HKEyNo").val();

            $.ajax({
                type: 'POST',
                url: URL + "/Validate",
                data: "{LineNO:" + JSON.stringify(line) + ",Compcode:" + JSON.stringify(Compcode) + ",KeyNo:" + JSON.stringify(KeyNumber) + "}",
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (response) {
                    if (response.d == 0) {
                        alert("Data already exists !");
                    }
                    else {

                        $("#dialog").data("CTRL", CTrl.id);
                        $("#dialog").dialog("open");


                    }
                }
            });
        }

  
    </script>

</head>
<body>
    <form id="form1" runat="server">
        <input type="hidden" id="HComcode" />
        <input type="hidden" id="HLineNo" />
        <input type="hidden" id="HKEyNo" />
        <input type="hidden" id="HKeyNo" />


        <div id="dialog" title="" style="display: none">
            Are you sure transfer to GIMS ?
        </div>

        <div>
            <table id="personDataTable" border="1" cellpadding="2" cellspacing="2" style="border-collapse: collapse;">
            </table>
        </div>


    </form>
</body>
</html>
