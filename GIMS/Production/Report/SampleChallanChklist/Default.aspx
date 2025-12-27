<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="Production_Report_SampleChallanCheckList_Default" Codebehind="Default.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <link href="../../../../JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="../../../../JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="../../../../JS/CommnUserControl/igCombo/modernizr-2.8.3.js"></script>
    <script src="../../../../JS/CommnUserControl/igCombo/infragistics.core.js"></script>
    <script src="../../../../JS/CommnUserControl/igCombo/infragistics.lob.js"></script>

    <link rel="stylesheet" href="/JS/jqwidgets/styles/jqx.base.css" type="text/css" />

    <script type="text/javascript" src="/JS/jqwidgets/jqxcore.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxdata.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxbuttons.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxscrollbar.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxlistbox.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxcombobox.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxmenu.js"></script>

    <link href="/css/jquery.dataTables.min.css" rel="stylesheet" />

    <script src="/JS/CommnUserControl/jquery.dataTables.min.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.dataTables.rowGrouping.js" type="text/javascript"></script>


    <%--<script src="../../../JS/CommnUserControl/Graph/example.js"></script>
    <link href="../../../JS/CommnUserControl/Graph/examples.css" rel="stylesheet" />--%>


    <script>
        var URL = "Default.aspx";


        $(document).ready(function () {

            //  $("#DDLReportType").igCombo({ width: 150 });

            $("#DDLPremises").igCombo({ width: 150, dropDownWidth: '250px' });
            $("#DDLPremises").igCombo("value", 0);

            var jsonChallanType = [
                { DataID: "OutSideNR", DataValue: "Out Side NR" }
               , { DataID: "OutSideSR", DataValue: "Out Side SR" }
               , { DataID: "InHouse", DataValue: "In House" }
               , { DataID: "Both", DataValue: "Both" }]

            $("#dv_Inhouse").igCombo({
                width: 100, height: 28, enableClearButton: false, mode: "dropdown", dataSource: jsonChallanType,
                textKey: "DataValue",
                valueKey: "DataID",
            });



            //  $(".Option").jqxMenu({ rtl: true, width: '70', height: '25px', autoOpen: false });

            // $("#DDLineNo").igCombo({ width: 100 });

            $('#txtFdate').datepicker({
                changeMonth: true,
                changeYear: true,
                dateFormat: 'dd-M-yy',
            }).datepicker("setDate", "0");

            $('#txtTdate').datepicker({
                changeMonth: true,
                changeYear: true,
                dateFormat: 'dd-M-yy',
            }).datepicker("setDate", "0");

            $("#DDLBuyer").igCombo({
                dataSource: null,
                width: 150,
                height: 28,
            });

            $("#DDLStyle").igCombo({
                dataSource: null,
                width: 170,
                height: 28,
            });

            $("#DDLParty").igCombo({
                dataSource: null,
                width: 150,
                height: 28,
            });

            $("#DDLKeyNumber").igCombo({
                dataSource: null,
                width: 150,
                height: 28,
            });

            $("#BtnShow").click(function () {
                BindReport(1);
            });

            $("#BtnExport").click(function () {
                BindReport(2);
            });

            BindPremises(1);

            BindBuyer();

            BindParty();

            $(document).delegate("#DDLReportType", "igcomboselectionchanged", function (evt, ui) {
                var ReportType = $("#DDLReportType").igCombo("value");
                $('.HideClass').show();
                $('#liRemark').show();
                $('#liReport').show();


                $('#txtTdate').show();
                if (ReportType == 1)
                    $('#txtTdate').hide();
                else if (ReportType == 2 || ReportType == 3)
                    $('#txtTdate').show();
                else if (ReportType == 6) {
                    $('.HideClass').hide();
                    $('#txtTdate').hide();

                    $('#liRemark').hide();
                    $('#liReport').hide();
                }
                $(".Option").jqxMenu({ rtl: true, width: '70', height: '25px', autoOpen: false });

            })

            $(document).delegate("#DDLPremises", "igcomboselectionchanged", function (evt, ui) {

                $('#DDLineNo').find('option').remove();
                var Unit = $("#DDLPremises").igCombo("value");

                $.ajax({
                    type: "GET",
                    url: URL + "/BindLine",
                    contentType: "application/json; charset=utf-8",
                    async: false,
                    data: { Compcode: JSON.stringify(Unit) },
                    dataType: "json",
                    success: function (response) {

                        // $('#DDLineNo').append($("<option></option>").attr("value", "0").text("-Select-"));
                        $.each(response.d, function () {
                            $('#DDLineNo').append($("<option></option>").attr("value", this.DataID).text(this.DataName));
                        });

                        $("#DDLineNo").igCombo("destroy");

                        $("#DDLineNo").igCombo({ width: 100 });
                        $("#DDLineNo").igCombo("value", 0);
                    },
                    failure: function (errMsg) {
                        $('#errorMessage').text(errMsg);
                    }
                });

            });

            $(document).delegate("#DDLBuyer", "igcomboselectionchanged", function (evt, ui) {

                var Buyer = $("#DDLBuyer").igCombo("value");
                if (Buyer == "") {
                    Buyer = 0;
                }
                BindStyle(0, Buyer);
                var Item = $(this).igCombo("value");
                if (Item != '')
                    $('#BtnShow').removeClass('btnNew').addClass('btnNewHighlighted');
                else
                    $('#BtnShow').removeClass('btnNewHighlighted').addClass('btnNew');

            });

            $(document).delegate("#DDLStyle", "igcomboselectionchanged", function (evt, ui) {

                var Style = $("#DDLStyle").igCombo("value");
                var Buyer = $("#DDLBuyer").igCombo("value");
                if (Style == "") {
                    Style = 0;
                }
                if (Buyer == "") {
                    Buyer = 0;
                }

                BindKeyNumber(Buyer, Style, "");
                var Item = $(this).igCombo("value");
                if (Item != '')
                    $('#BtnShow').removeClass('btnNew').addClass('btnNewHighlighted');
                else
                    $('#BtnShow').removeClass('btnNewHighlighted').addClass('btnNew');

            });

            $(document).delegate("#DDLKeyNumber", "igcomboselectionchanged", function (evt, ui) {
                var Item = $(this).igCombo("value");
                if (Item != '')
                    $('#BtnShow').removeClass('btnNew').addClass('btnNewHighlighted');
                else
                    $('#BtnShow').removeClass('btnNewHighlighted').addClass('btnNew');
            });

        })


        function BindPremises(MultiPremises) {

            $.ajax(
            {
                type: "GET",
                url: URL + "/BindPremises",
                contentType: "application/json; charset=utf-8",
                data: {

                },
                dataType: "json",
                async: false,
                success: function (response) {
                    var sou = response.d;
                    var Ctrl = 'DDLPremises';

                    $("#" + Ctrl).igCombo({
                        dataSource: sou,
                        width: 150,
                        height: 28,
                        dropDownWidth: 250,
                        dropDownHeight: 300,
                        textKey: "DataValue",
                        valueKey: "DataID",
                        filteringType: "local",
                        filteringCondition: "contains",
                        highlightMatchesMode: "contains",
                        placeHolder: "Please select a Item",
                        dropDownOrientation: "bottom",
                        headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;display:" + (MultiPremises == 1 ? 'block' : 'none') + " '><input type='checkbox' id='ChkDDlCheckAll' onchange='CheckedAllItems(this,\"" + Ctrl + "\");' /> Select All</label></div>",
                        footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                        multiSelection: {
                            enabled: (MultiPremises == 1 ? true : false),
                            showCheckboxes: (MultiPremises == 1 ? true : false),
                        },
                    });
                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });
        }

        function BindParty() {

            $.ajax(
            {
                type: "GET",
                url: URL + "/BindParty",
                contentType: "application/json; charset=utf-8",
                data: {

                },
                dataType: "json",
                async: false,
                success: function (response) {
                    var sou = response.d;
                    var Ctrl = 'DDLParty';

                    $("#" + Ctrl).igCombo({
                        dataSource: sou,
                        width: 150,
                        height: 28,
                        dropDownWidth: 250,
                        dropDownHeight: 300,
                        textKey: "DataValue",
                        valueKey: "DataID",
                        filteringType: "local",
                        filteringCondition: "contains",
                        highlightMatchesMode: "contains",
                        placeHolder: "Please select a Item",
                        dropDownOrientation: "bottom",
                        //headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;display:" + (MultiPremises == 1 ? 'block' : 'none') + " '><input type='checkbox' id='ChkDDlCheckAll' onchange='CheckedAllItems(this,\"" + Ctrl + "\");' /> Select All</label></div>",
                        footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                        //multiSelection: {
                        //    enabled: (MultiPremises == 1 ? true : false),
                        //    showCheckboxes: (MultiPremises == 1 ? true : false),
                        //},
                    });
                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });
        }


        function BindBuyer() {
            // BindPartyApi("DvBuyer", 1, { dropDownWidth: 200, dropDownHeight: 200, width: 150, height: 25, placeHolder: 'Buyer ...', searchMode: 'containsignorecase', autoComplete: true });

            //  var ReportType = $('#HReportType').val();
            var chk = true;
            //  if (ReportType == 16) {
            chk = false;
            //  }

            var URL = "";
            $.get('/URL.txt', function (data) {
                URL = data.trim();
                URL += "/api/Buyer/1";
                $.get(URL, function (data) {
                    var sou = data;

                    var Ctrl = 'DDLBuyer';
                    $("#" + Ctrl).igCombo({
                        dataSource: sou,
                        width: 150,
                        height: 28,
                        dropDownWidth: 250,
                        dropDownHeight: 300,
                        textKey: "DataValue",
                        valueKey: "DataID",
                        filteringType: "local",
                        filteringCondition: "contains",
                        highlightMatchesMode: "contains",
                        placeHolder: "Please select a Item",
                        dropDownOrientation: "bottom",
                        // headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;'><input type='checkbox' id='ChkDDlCheckAll' onchange='CheckedAllItems(this,\"" + Ctrl + "\");' /> Select All</label></div>",
                        footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                        multiSelection: {
                            enabled: chk,
                            showCheckboxes: chk,
                        },

                    });

                });
            }, 'text');
        }

        function BindStyle(StyleID, BuyerId) {

            // var ReportType = $('#HReportType').val();
            var chk = true;
            //  if (ReportType == 16) {
            chk = false;
            //  }

            var URL = "";
            $.get('/URL.txt', function (data) {
                URL = data.trim();
                URL += "/api/style/";
                URL += "?BuyerID=" + BuyerId + "&StatusCheck=0&Status=3&activeChk=N&StyleID=" + StyleID;

                $.get(URL, function (data) {
                    var sou = data;

                    var Ctrl = 'DDLStyle';
                    $("#" + Ctrl).igCombo({
                        dataSource: sou,
                        width: 170,
                        height: 28,
                        dropDownWidth: 250,
                        dropDownHeight: 300,
                        textKey: "DataValue",
                        valueKey: "DataID",
                        filteringType: "local",
                        filteringCondition: "contains",
                        highlightMatchesMode: "contains",
                        placeHolder: "Please select a Item",
                        dropDownOrientation: "bottom",
                        itemTemplate: "{{if ${DataValue} == '' }}&nbsp;{{else}}${DataValue}{{/if}}",
                        // headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;'><input type='checkbox' id='ChkDDlCheckAll' onchange='CheckedAllItems(this,\"" + Ctrl + "\");' /> Select All</label></div>",
                        footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                        multiSelection: {
                            enabled: chk,
                            showCheckboxes: chk,
                        },

                    });
                });

            }, 'text');

        }

        function BindKeyNumber(Buyer, Style, KeyNo) {

            //   var ReportType = $('#HReportType').val();
            var chk = true;
            //   if (ReportType == 16) {
            chk = false;
            //   }

            var URL = "";
            $.get('/URL.txt', function (data) {
                URL = data.trim();
                URL += "/api/ExportOrderDetail/";
                URL += "?Style=" + Style + "&StatusCheck=0&Status=0&OrderType=1";

                $.get(URL, function (data) {
                    var sou = data;
                    var Ctrl = 'DDLKeyNumber';

                    $("#" + Ctrl).igCombo({
                        dataSource: sou,
                        width: 150,
                        height: 28,
                        dropDownHeight: 300,
                        textKey: "DataValue",
                        valueKey: "DataID",
                        filteringType: "local",
                        filteringCondition: "contains",
                        highlightMatchesMode: "contains",
                        placeHolder: "Please select a Item",
                        dropDownOrientation: "bottom",
                        itemTemplate: "{{if ${DataValue} == '' }}&nbsp;{{else}}${DataValue}{{/if}}",
                        footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                        multiSelection: {
                            enabled: chk,
                            showCheckboxes: chk,
                        },

                    });
                });

            }, 'text');

        }

        function BindReport(ReportType) {

            var compcode = GetSelectedItemTextfromDropDown("DDLPremises");// ($("#DDLPremises").igCombo("value") == "" ? "0" : $("#DDLPremises").igCombo("value"));
            if ((compcode == "0" || compcode == "")) {
                alert("Select Premises");
                return;
            }

            //  var compcode = GetSelectedItemTextfromDropDown("DDLPremises");// $("#DDLPremises").igCombo("value");
            var FDate = $('#txtFdate').val();
            var TDate = $('#txtTdate').val();

            var party = GetSelectedItemfromDropDown("DDLParty");
            var Buyer = GetSelectedItemfromDropDown("DDLBuyer");
            var Style = GetSelectedItemfromDropDown("DDLStyle");
            var KeyNumber = GetSelectedItemfromDropDown("DDLKeyNumber");

            //var party = GetSelectedItemfromDropDown("DDLParty");
            //var Buyer = GetSelectedItemfromDropDown("DDLBuyer");
            //var Style = GetSelectedItemfromDropDown("DDLStyle");
            //var KeyNumber = GetSelectedItemfromDropDown("DDLKeyNumber");           

            var ChallanType = $('input[name=ChallanType]:checked').val();

            var Inhouse = GetSelectedItemfromDropDown("dv_Inhouse");

            if (ReportType == "1") {
                var AURL = "";
                AURL = "/Reports/ReportGetData.aspx?ReportName=SampleChallanCheckList&KeyNo=" + KeyNumber + "&StyleNo=" + Style + "&Inhouse=" + Inhouse + "";
                AURL += "&compcode=" + compcode + "&FDate=" + FDate + "&TDate=" + TDate + "&party=" + party + "&Buyer=" + Buyer + "&ChallanType=" + ChallanType;
                $('#iframe').attr('src', AURL);
            }

            if (ReportType == "2") {

                $.ajax({
                    type: "GET",
                    url: URL + "/BindReport",
                    contentType: "application/json; charset=utf-8",
                    data: {
                        compcode: JSON.stringify(compcode), FDate: JSON.stringify(FDate), TDate: JSON.stringify(TDate)
                        , Buyer: JSON.stringify(Buyer), StyleNo: JSON.stringify(Style), KeyNo: JSON.stringify(KeyNumber)
                        , party: JSON.stringify(party), ChallanType: JSON.stringify(ChallanType), Inhouse: JSON.stringify(Inhouse)
                    },
                    dataType: "json",
                    async: false,
                    success: function (response) {
                        var sou = response.d;
                        // $('#dv_Report').html('');
                        // $('#Printarea').html('');
                        // $('#dv_Report').append(response.d);

                        window.open('data:application/vnd.ms-excel,' + escape(sou));

                    },
                    failure: function (errMsg) {
                        $('#errorMessage').text(errMsg);
                    }
                });
            }

        };

        function GetSelectedItemTextfromDropDown(Dropdown) {
            var items = $("#" + Dropdown).igCombo('selectedItems');

            var checkedItems = "";
            var checkedText = "";
            if (items != null) {
                $.each(items, function (index) {
                    checkedItems += items[index].data.DataID + ",";
                    checkedText = items[index].data.DataValue.trim();
                });
                $("#" + Dropdown).attr('title', checkedText);
            }
            return checkedItems;
        }


        function format(d, show) {
            // `d` is the original data object for the row

            if (show == 0) {
                $("." + d[16]).hide();
            }
            else {
                $("." + d[16]).show();
            }
            //var str = "";
            //$('#Tblmain > tbody > tr.' + d[16]).each(function () {
            //    str += "<tr>";
            //    str += $(this)[0].innerHTML;
            //    str += "</tr>";
            //});

            //return str;

            //alert(d[16]);

            //return '<table cellpadding="5" cellspacing="0" border="0" style="padding-left:50px;">' +
            //    '<tr>' +
            //        '<td>Full name:</td>' +
            //        '<td>' + d.name + '</td>' +
            //    '</tr>' +
            //    '<tr>' +
            //        '<td>Extension number:</td>' +
            //        '<td>' + d.extn + '</td>' +
            //    '</tr>' +
            //    '<tr>' +
            //        '<td>Extra info:</td>' +
            //        '<td>And any further details here (images etc)...</td>' +
            //    '</tr>' +
            //'</table>';
        }

        function GetSelectedItemfromDropDown(Dropdown) {

            var items = $("#" + Dropdown).igCombo('selectedItems');

            var checkedItems = "";
            var checkedText = "";
            if (items != null) {
                $.each(items, function (index) {
                    checkedItems += items[index].data.DataID;//+ ",";
                    checkedText += items[index].data.DataValue.trim();// + ",";
                });
                $("#" + Dropdown).attr('title', checkedText);
            }
            return checkedItems;

        }

        function Export(dv) {
            //alert(dv);
            var ReportType = '<table>' + $('#' + dv).html() + '</table>';
            var html = " <style> .ChkChallan{ display:none;}  </style>" + ReportType;
            window.open('data:application/vnd.ms-excel,' + escape(html));
        }


    </script>

    <style>
        .Heading {
            font-weight: bold;
        }

        .jqx-menu-item-top {
            border: 1px solid transparent;
            text-indent: 0;
            list-style: none;
            padding: 2px 8px 2px 8px;
            left: 100%;
            overflow: hidden;
            color: inherit;
            right: 0;
            margin: 0px 1px 0px 1px;
            cursor: pointer;
        }

        .jqx-widget-header {
            background: #00a2e8;
        }


        .jqx-widget {
            color: #fbfbfb;
            font: bold 11px Arial, Helvetica, sans-serif;
        }

        .txtDate {
            font-family: Calibri;
            font-size: 14px;
            border: 1px solid #dfeffc;
            width: 136px;
            height: 23px;
            text-align: center;
            border-radius: 2px;
        }

        th.vertical-text {
            /* Something you can count on */
            height: 140px;
            white-space: nowrap;
        }

            th.vertical-text > div {
                transform:
                /* Magic Numbers */
                translate(10px, 60px)
                /* 45 is really 360 - 45 */
                rotate(270deg);
                width: 15px;
            }

                th.vertical-text > div > span {
                    border-bottom: 1px solid #ccc;
                    padding: 5px 5px;
                }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <table style="min-width: 900px;">
        <tr>

            <td class="Heading HideClass" style="width: 60px;">Premises</td>
            <td class="HideClass" style="width: 150px;">
                <select id="DDLPremises">
                    <option value="GG208">GI208</option>
                    <option value="GG236">GI236</option>
                </select>
            </td>

            <td class="Heading HideClass" style="width: 40px;">Date</td>
            <td>
                <input type="text" id="txtFdate" style="width: 80px;" class="txtDate" />
                <input type="text" id="txtTdate" style="width: 80px;" class="txtDate" />
            </td>
            <td class="Heading ProdPremises">Party
            </td>
            <td class="ProdPremises">
                <select id="DDLParty"></select>
            </td>
            <td class="HideClass" style="width: 150px;">
                <div id="dv_Inhouse">
                </div>
            </td>
            <td>

                <input type="button" id="BtnExport" class="btnNew" value="Export" style="float: right; height: 27px;" />

                <input type="button" id="BtnShow" class="btnNew" value="Show" style="float: right; height: 27px;" />

            </td>
        </tr>
        <tr>
            <td class="Heading">Buyer</td>
            <td>
                <select id="DDLBuyer"></select>
            </td>
            <td class="Heading">Style</td>
            <td>
                <select id="DDLStyle"></select>
            </td>
            <td class="Heading" style="width: 80px;">Key Number</td>
            <td>
                <select id="DDLKeyNumber"></select>
            </td>
            <td class="Heading ProdPremises" colspan="2">
                <input type="radio" name="ChallanType" value="1" checked="checked" />
                All
                                        <input type="radio" name="ChallanType" value="2" />
                Returnable
                                        <input type="radio" name="ChallanType" value="3" />
                Non Returnable
            </td>
        </tr>

        <tr>
            <td colspan="8">
                <iframe id="iframe" style="height: 600px; min-width: 850px; max-width: 1200px; width: 100%;"></iframe>
                <div id="dv_Report" style="display: none;">
                </div>
            </td>
        </tr>
    </table>


</asp:Content>

