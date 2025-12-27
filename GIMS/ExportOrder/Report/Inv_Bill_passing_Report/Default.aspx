<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.Master" AutoEventWireup="true" Inherits="ExportOrder_Report_Inv_Bill_passing_Report_Default" Codebehind="Default.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src="/JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>

    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <link href="../../../../JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="../../../../JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="../../../../JS/CommnUserControl/igCombo/modernizr-2.8.3.js" type="text/javascript">></script>
    <script src="../../../../JS/CommnUserControl/igCombo/infragistics.core.js" type="text/javascript">></script>
    <script src="../../../../JS/CommnUserControl/igCombo/infragistics.lob.js" type="text/javascript">></script>

    <style type="text/css">
        #wait {
            text-align: center;
            display: none;
            width: 200px;
            height: 89px;
            border: 0px solid black;
            position: absolute;
            top: 50%;
            left: 40%;
        }

        .ui-igcombo-list {
            max-height: 300px !important;
        }

        .Heading {
            font-family: Calibri;
            font-size: 12px;
            font-weight: bold;
            padding-left: 5px;
        }

        .txtDate {
            font-family: Calibri;
            font-size: 14px;
            border: 1px solid #dfeffc;
            width: 80px;
            height: 23px;
            text-align: center;
            border-radius: 5px;
        }

        #BtnShow:active {
            background-color: red;
        }
    </style>
    <script type="text/javascript">
        var URL = "Default.aspx";
        $(document).ready(function () {
            BindCommonFunction(0, 'ddl_Premises', true, 170, 250, "Premises");
            BindCommonFunction(1, 'DDLVendor', false, 250, 600, "Vendor");
            BindCommonFunction(2, 'DDLBuyer', false, 250, 600, "Buyer");

            var jsonType = [
                 { DataID: "0", DataValue: "Invoice Date" }
               , { DataID: "1", DataValue: "GRN Date" }
               , { DataID: "2", DataValue: "GE Date" }
            ]

            $("#ddl_DateType").igCombo({
                width: 100, height: 28, enableClearButton: false, mode: "dropdown", dataSource: jsonType,
                textKey: "DataValue",
                valueKey: "DataID",
            });

            $('#BtnShow').click(function () {
                //var Style = $('#ddl_Style').igCombo('value');
                //if (Style == "" || Style == "0") {
                //    alert('Please select style from list !');
                //    return;
                //}
                $("#wait").css("display", "block");
                var Count = 0, NNtext = '.';
                setInterval(function () {
                    if (Count <= 2) {
                        NNtext += '.';
                    }
                    else {
                        Count = 0;
                        NNtext = '.';
                    }
                    $('#Lblmsgwait').text('Please wait ! Fetching data from server ' + NNtext);
                    Count += 1;
                }, 200);
                BindCrystalReport();
                $('#BtnShow').removeClass('btnNewHighlighted').addClass('btnNew');

            });
            $('#FrmCrystalReport').attr('src', '');
            $("input[name='RdReportType']").change(function () {
                var ReportType = 0;
                $("#ddl_DateType").igCombo('value', 0);

                ReportType = $("input[name='RdReportType']:checked").val();
                if (ReportType == 2 || ReportType == 6) {
                    $('#LblGrnDate').hide();
                    $('#SpnDateType').show();
                }
                else {
                    if (ReportType == 1)
                        $('#LblDateHead').text('Passed Date From');
                    else
                        $('#LblDateHead').text('GRN Date From');

                    $('#LblGrnDate').show();
                    $('#SpnDateType').hide();
                }
            });


        });
        function OnLoadCallMethod(Compcode, Mattype) {

            $("#HCompcode").val(Compcode);
            $("#HMattype").val(Mattype);
            if (Mattype == "F") {
                $('#LblHeading').text('Fabric Invoice Bill Passing Report')
            }
            else {
                $('#LblHeading').text('Accessory Invoice Bill Passing Report')
            }

            $("#txtFromDate").datepicker({
                dateFormat: 'dd-M-yy',
                changeMonth: true,
                changeYear: true,
                onSelect: function (selected) {
                    $("#txtToDate").datepicker("option", "minDate", selected);
                    $('#BtnShow').removeClass('btnNewHighlighted').addClass('btnNew');
                }
            }).datepicker("setDate", "0");

            $("#txtToDate").datepicker({
                dateFormat: 'dd-M-yy',
                changeMonth: true,
                changeYear: true,
                onSelect: function (selected) {
                    $("#txtFromDate").datepicker("option", "maxDate", selected);

                    $('#BtnShow').removeClass('btnNewHighlighted').addClass('btnNew');
                }
            }).datepicker("setDate", "0");
        }
        function BindCommonFunction(BindType, Ctrl, checkbox, Width, dropDownWidth, PlaceHolder) {
            var InitCompcode = $("#HCompcode").val();
            Compcode = InitCompcode;
            if (BindType != 0) {
                Compcode = GetSelectedItemfromDropDown('ddl_Premises');// $('#ddl_Premises').igCombo('value');
            }

            var Mattype = $("#HMattype").val();

            $.ajax(
            {
                type: "GET",
                url: URL + "/BindDropDownCommon",
                contentType: "application/json; charset=utf-8",
                data: {
                    BindType: JSON.stringify(BindType), Compcode: JSON.stringify(Compcode), Mattype: JSON.stringify(Mattype)
                },
                dataType: "json",
                async: false,
                success: function (response) {
                    var sou = response.d;

                    $('#' + Ctrl).igCombo({
                        dataSource: sou,
                        width: Width,
                        height: 28,
                        dropDownWidth: dropDownWidth,
                        dropDownHeight: 300,
                        textKey: "DataValue",
                        valueKey: "DataID",
                        filteringType: "local",
                        filteringCondition: "contains",
                        highlightMatchesMode: "contains",
                        locale: { placeHolder: PlaceHolder },
                        dropDownOrientation: "bottom",
                        headerTemplate: "<label style='font-weight: bold;display:" + (checkbox == true ? 'block' : 'none') + " '><input type='checkbox' id='ChkDDlCheckAll' onclick ='CheckedAllItems(this,\"" + Ctrl + "\",event);' /> Select All</label>",
                        footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                        itemTemplate: "{{if ${DataValue} == '' }}&nbsp;{{else}}${DataValue}{{/if}}",
                        autoComplete: true,
                        multiSelection: {
                            enabled: checkbox,
                            showCheckboxes: checkbox,
                        },
                        initialSelectedItems:
                        [
                            { value: InitCompcode },

                        ],
                        selectionChanged: function (evt, ui) {
                            //var items = $("#" + Ctrl).igCombo('selectedItems');
                            //var Allitems = $("#" + Ctrl).igCombo('items');
                            //alert(items)
                            //alert(Allitems)
                        },
                    });

                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });
        }

        function GetSelectedItemfromDropDown(Dropdown) {
            var items = $("#" + Dropdown).igCombo('selectedItems');

            var checkedItems = "";
            var checkedText = "";
            if (items != null) {
                $.each(items, function (index) {
                    checkedItems += items[index].data.DataID + ",";
                });
            }
            return checkedItems;
        }
        function CheckedAllItems(Ctrl, CtrlDDL) {
            if ($(Ctrl).prop('checked')) {
                $("#" + CtrlDDL).igCombo("selectAll");
            }
            else {
                $("#" + CtrlDDL).igCombo("deselectAll");
            }
        }
        function BindCrystalReport() {
            var Compcode = "";

            Compcode = GetSelectedItemfromDropDown('ddl_Premises');

         //   if (Compcode == "")
              //  Compcode = $("#HCompcode").val();

            var DateFrom = $('#txtFromDate').val();
            var DateTo = $('#txtToDate').val();

            var ProcessType = 0;
            ProcessType = $("input[name='RdProcessType']:checked").val();
            var ReportType = 0;
            ReportType = $("input[name='RdReportType']:checked").val();

            var Vendor = $('#DDLVendor').igCombo('value');
            var Buyer = $('#DDLBuyer').igCombo('value');

            var DateType = "";
            if (!$('#SpnDateType').is(":hidden"))
                DateType = $('#ddl_DateType').igCombo('value');
            var Mattype = 'F';
            Mattype = $("#HMattype").val();


            var Param = "Compcode=" + Compcode + "&Vendor=" + Vendor + "&";
            Param += "DateFrom=" + DateFrom + "&DateTo=" + DateTo + "&";
            Param += "ProcessType=" + ProcessType + "&ReportType=" + ReportType + "&";
            Param += "ReportNo=2&DateType=" + DateType + "&Mattype=" + Mattype + "&Buyer=" + Buyer + "";

            var URL = "";
            URL = "/Reports/Inventory_Report.aspx?" + Param + "";
            $('#FrmCrystalReport').show();
            $('#FrmCrystalReport').attr('src', URL);
        }

        function onMyFrameLoad(ctrl) {
            $("#wait").css("display", "none");
            Count = 0;
            NNtext = '.';
        }
        function CheckedAllItems(ChkCtrl, Ctrl, e) {
            e = e || event;
            e.stopPropagation ? e.stopPropagation() : e.cancelBubble = false;

            if ($(ChkCtrl).prop('checked')) {
                $('#ChkDDlCheckAll').prop('checked', true);
                $("#" + Ctrl).igCombo("selectAll");
            }
            else {
                $('#ChkDDlCheckAll').prop('checked', false);
                $("#" + Ctrl).igCombo("deselectAll");
            }
        }


    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <input type="hidden" id="HCompcode" value="" />
    <input type="hidden" id="HMattype" value="F" />
    <table style="width: 100%;">
        <tr>
            <td>
                <table style="width: 100%;">
                    <tr>
                        <td class="Heading">
                            <label id="LblHeading" style="font-weight: bold; font-size: 20px;">Fabric Invoice Bill Passing Report</label>
                        </td>
                        <td class="Heading">
                            <input type="text" id="ddl_Premises" />
                        </td>
                        <td id="LblGrnDate" class="Heading">
                            <label id="LblDateHead">GRN Date From</label>

                        </td>
                        <td id="SpnDateType" class="Heading" style="display: none">
                            <input type="text" id="ddl_DateType" />
                        </td>
                        <td>
                            <input type="text" id="txtFromDate" class="txtDate" />
                            <span style="padding-left: 5px; padding-right: 5px; font-weight: bold">To </span>
                            <input type="text" id="txtToDate" class="txtDate" />
                        </td>
                        <td class="Heading">
                            <label>
                                <input type="radio" name="RdProcessType" value="Both" checked="checked" />Both</label>
                            <label>
                                <input type="radio" name="RdProcessType" value="Grey" />Grey</label>
                            <label>
                                <input type="radio" name="RdProcessType" value="Process" />Process</label>
                        </td>
                        <td id="Td4">
                            <input type="button" id="BtnShow" class="btnNew" value="Show" style="float: right;" />
                        </td>
                    </tr>

                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table style="width: 100%;">
                    <tr>


                        <td class="Heading" style="width: 50%">
                            <label>
                                <input type="radio" name="RdReportType" value="0" checked="checked" />Complete</label>
                            <label>
                                <input type="radio" name="RdReportType" value="1" />Passed (Store)</label>
                            <label>
                                <input type="radio" name="RdReportType" value="2" />Pending (Store)</label>
                            <label>
                                <input type="radio" name="RdReportType" value="3" />Bills Pending to Receive</label>
                            <label style="display: none">
                                <input type="radio" name="RdReportType" value="4" />Passed (Purchase)</label>
                            <label style="display: none">
                                <input type="radio" name="RdReportType" value="5" />Pending (Purchase)</label>
                            <label>
                                <input type="radio" name="RdReportType" value="6" />Pending (Accounts)</label>
                        </td>

                        <td class="Heading" style="width: 25%">
                            <input type="text" id="DDLBuyer" />

                        </td>
                        <td class="Heading" style="width: 25%">
                            <input type="text" id="DDLVendor" />

                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <iframe id="FrmCrystalReport" style="height: 600px; min-width: 850px; max-width: 100%; width: 100%;" onload="onMyFrameLoad(this)"></iframe>

            </td>
        </tr>
    </table>
    <div id="wait" style="display: none">
        <div>
            <%-- <img src='/images/Loading.gif' alt="Wait" style="height:90px;width:180px" />      --%>
            <img src="../../../images/updateProgress.gif" />

        </div>
        <label id="Lblmsgwait" style="font-family: Tahoma; font-size: 12px; color: firebrick; font-weight: bold">
            Please wait ! Fetching data from server...</label>
    </div>

</asp:Content>

