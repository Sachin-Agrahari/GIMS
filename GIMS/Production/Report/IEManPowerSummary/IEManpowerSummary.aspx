<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="Production_Report_IEManPowerSummary_IEManpowerSummary" Codebehind="IEManpowerSummary.aspx.cs" %>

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
    <link href="/JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/igCombo/modernizr-2.8.3.js"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.core.js"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.lob.js"></script>

    <link href="/css/jquery.dataTables.min.css" rel="stylesheet" />

    <script src="/JS/CommnUserControl/jquery.dataTables.min.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.dataTables.rowGrouping.js" type="text/javascript"></script>

    <style>
        .Heading {
            font-family: Calibri;
            font-size: 12px;
            font-weight: bold;
            padding-left: 5px;
        }
    </style>

    <script>

        function printDiv(elementId) {
          
            var b = document.getElementById(elementId).innerHTML;
            window.frames["print_frame"].document.write('<html moznomarginboxes mozdisallowselectionprint><head><style>@media print {div { page-break-inside: avoid;} @page{margin:0mm;} body{margin:5;}}</style></head><body><center>');
            window.frames["print_frame"].document.write('</body></html>');
            window.frames["print_frame"].document.body.innerHTML = '<br/>' + b;
            window.frames["print_frame"].window.focus();
            window.frames["print_frame"].window.print();
        }


        var URL = "IEManpowerSummary.aspx";
        $(document).ready(function () {

            $('#txtdate').datepicker({
                changeMonth: true,
                changeYear: true,
                dateFormat: 'dd-M-yy',
            }).datepicker("setDate", "0");

            $('#txtTodate').datepicker({
                changeMonth: true,
                changeYear: true,
                dateFormat: 'dd-M-yy',
            }).datepicker("setDate", "0");



            BindPremises(0);

            $('#BtnShow').click(function () {

                $('#dv_Report').html('');

                var Premises = ($("#DDLPremises").igCombo("value") == "" ? "0" : $("#DDLPremises").igCombo("value"));
                var FromDate = $('#txtdate').val();
                var Todate = $('#txtTodate').val();
                var DDLDesign = GetSelectedItemfromDropDown("DDLDesign");
                var Dept = $("#DDLDept").igCombo("value");
                var cbWithCost = 0;
                if ($('#cbWithCost').is(":checked")) {
                    cbWithCost = 1;
                }

                $.ajax({
                    type: "GET",
                    url: URL + "/BindReport",
                    contentType: "application/json; charset=utf-8",
                    data: {
                        Compcode: JSON.stringify(Premises), FDate: JSON.stringify(FromDate), TDate: JSON.stringify(Todate)
                        , Desg: JSON.stringify(DDLDesign), WithCost: JSON.stringify(cbWithCost), Dept: JSON.stringify(Dept)
                    },

                    dataType: "json",
                    async: false,
                    success: function (response) {
                        var sou = response.d;


                        $('#dv_Report').append(response.d);

                    },
                    failure: function (errMsg) {
                        $('#errorMessage').text(errMsg);
                    }
                });

            });

            $('#BtnExport').click(function () {
                var html = " <style> .ChkChallan{ display:none;}  </style>" + $("#dv_Report").html();
                window.open('data:application/vnd.ms-excel,' + escape(html));
            });
            $(document).delegate("#DDLPremises", "igcomboselectionchanged", function (evt, ui) {
                var Item = $(this).igCombo("value");
                BindDesignation(Item);
            });

            $(document).delegate("#DDLDept", "igcomboselectionchanged", function (evt, ui) {
                //  var Item = $(this).igCombo("value");
                BindDesignation();
            });

        })

        function GetSelectedItemfromDropDown(Dropdown) {
            var items = $("#" + Dropdown).igCombo('selectedItems');
            var checkedItems = "";
            var checkedText = "";
            if (items != null) {
                $.each(items, function (index) {
                    checkedItems += items[index].data.DataID + ",";
                    checkedText += items[index].data.DataValue.trim() + ",";
                });
                $("#" + Dropdown).attr('title', checkedText);
            }
            return checkedItems;
        }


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
                        width: 142,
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
                        headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;display:" + (MultiPremises == 1 ? 'block' : 'none')
                            + " '><input type='checkbox' id='ChkDDlCheckAll' onchange='CheckedAllItems(this,\"" + Ctrl + "\");' /> Select All</label></div>",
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

        function BindDesignation() {

            var Compcode = $("#DDLPremises").igCombo("value");
            var Dept = $("#DDLDept").igCombo("value");
            // var Compcode = $("#HCompCode").val();
            $.ajax(
            {
                type: "GET",
                url: URL + "/BindDesignation",
                contentType: "application/json; charset=utf-8",
                data: {
                    Compcode: JSON.stringify(Compcode), Dept: JSON.stringify(Dept)
                },
                dataType: "json",
                async: false,
                success: function (response) {
                    var sou = response.d;
                    var Ctrl = 'DDLDesign';

                    $("#" + Ctrl).igCombo({
                        dataSource: sou,
                        width: 300,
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
                        //   headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;display:block'><input type='checkbox' id='ChkDDlCheckAll' onchange='CheckedAllItems(this,\"" + Ctrl + "\");' /> Select All</label></div>",
                        footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                        multiSelection: {
                            enabled: true,
                            showCheckboxes: true,
                        },
                    });
                    setTimeout(function () {
                        $("#" + Ctrl).igCombo('value', 'ALTER OPERATOR');
                        //$("#" + Ctrl).igCombo('value', 'CHECKER (FINAL)');
                        //$("#" + Ctrl).igCombo('value', 'CHECKER (INITIAL)');
                        //$("#" + Ctrl).igCombo('value', 'CHECKER (MEASUREMENT)');
                        //$("#" + Ctrl).igCombo('value', 'MENDING MAN');
                        //$("#" + Ctrl).igCombo('value', 'Q.C.');
                        //$("#" + Ctrl).igCombo('value', 'SUPERVISOR');

                        // $("#" + Ctrl).igCombo('value', 'ALTER OPERATOR, CHECKER (FINAL), CHECKER (INITIAL), CHECKER (MEASUREMENT), MENDING MAN, Q.C., SUPERVISOR');
                    }, 1000);
                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });
        }

        function CommonLoad(CompCode) {
            $("#HCompCode").val(CompCode);

            $("#DDLDept").igCombo({
                width: 150,
                height: 28,
                dropDownWidth: 250,
                dropDownHeight: 150
            });
            $("#DDLDept").igCombo('value', 'FINISHING');


        }
    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <input type="hidden" id="HCompCode" value="0" />
    <table style="width: 100%; max-width: 1100px;">
        <tr id="TRDateFillter">
            <td style="width: 150px;">
                <select id="DDLPremises"></select>
            </td>
            <td>
                <input type="text" id="txtdate" style="width: 80px;" class="txtDate" />
            </td>
            <td id="Td1" class="Heading tr1">To </td>
            <td id="Td2">
                <input type="text" id="txtTodate" style="text-align: left; width: 80px;" class="txtDate" />
            </td>
            <td class="Heading">
                <select id="DDLDept">
                    <option value="CUTTING">CUTTING </option>
                    <option value="SEWING">SEWING </option>
                    <option value="FINISHING">FINISHING </option>
                    <option value="WASHING">WASHING </option>
                    <option value="PACKING">PACKING </option>
                </select>
            </td>
            <td class="Heading">
                <select id="DDLDesign"></select>
            </td>
            <td>
                <input type="checkbox" name="cbField" id="cbWithCost" value="WithCost" />With Cost
            </td>
            <td>
                <input type="button" id="BtnExport" class="btnNew" value="Export" style="float: right; display: none;" />
                <input type="button" value="Print" id="btnPrint" class="btnNew" style="float: right;" onclick="printDiv('dv_Report')">
                <input type="button" id="BtnShow" class="btnNew" value="Show" style="float: right;" />
            </td>
        </tr>
        <tr>
            <td colspan="9">
                <div id="dv_Report">
                </div>
            </td>
        </tr>
    </table>
    
    <iframe id="printing-frame" name="print_frame" src="about:blank" title="" moznomarginboxes="" mozdisallowselectionprint="" style="display: none;"></iframe>
    <div id="print-area-2" style="width: 1200px; height: 400px; overflow-y: scroll"></div>
</asp:Content>

