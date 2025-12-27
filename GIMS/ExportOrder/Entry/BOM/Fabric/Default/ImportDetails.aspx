<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="ExportOrder_UpDation_Rate_Master_ImportDetails" CodeFile="ImportDetails.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">


    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>

    <%--  <script src="jquery-1.10.2.min.js" type="text/javascript"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/xlsx/0.7.7/xlsx.core.min.js"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/xls/0.7.4-a/xls.core.min.js"></script>--%>

    <script src="/JS/CommnUserControl/xlsx.core.min.js"></script>
    <script src="/JS/CommnUserControl/xls.core.min.js"></script>

    <link href="../../../../JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="../../../../JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="../../../../JS/CommnUserControl/igCombo/modernizr-2.8.3.js"></script>
    <script src="../../../../JS/CommnUserControl/igCombo/infragistics.core.js"></script>
    <script src="../../../../JS/CommnUserControl/igCombo/infragistics.lob.js"></script>

    <script type="text/javascript">
        var URL = "ImportDetails.aspx";
        var digitsOnly = /[1234567890]/g;
        var integerOnly = /[0-9\.]/g;
        var alphaOnly = /[A-Za-z]/g;
        var usernameOnly = /[0-9A-Za-z\._-]/g;
        var NumberWithMinus = /[0-9\._-]/g;
        var RgxDateptrn = new RegExp(/^(?:(?:31(\/|-|\.)(?:0?[13578]|1[02]|(?:Jan|Mar|May|Jul|Aug|Oct|Dec)))\1|(?:(?:29|30)(\/|-|\.)(?:0?[1,3-9]|1[0-2]|(?:Jan|Mar|Apr|May|Jun|Jul|Aug|Sep|Oct|Nov|Dec))\2))(?:(?:1[6-9]|[2-9]\d)?\d{2})$|^(?:29(\/|-|\.)(?:0?2|(?:Feb))\3(?:(?:(?:1[6-9]|[2-9]\d)?(?:0[48]|[2468][048]|[13579][26])|(?:(?:16|[2468][048]|[3579][26])00))))$|^(?:0?[1-9]|1\d|2[0-8])(\/|-|\.)(?:(?:0?[1-9]|(?:Jan|Feb|Mar|Apr|May|Jun|Jul|Aug|Sep))|(?:1[0-2]|(?:Oct|Nov|Dec)))\4(?:(?:1[6-9]|[2-9]\d)?\d{2})$/);

        $(document).ready(function () {
            $(document).ajaxStart(function () {
                $("#wait").css("display", "block");
            });
            $(document).ajaxComplete(function () {
                $("#wait").css("display", "none");
            });

            $('#BtnSave').click(function () {
                saveHandler();
            });
            
        });


        function OnLoadCallMethod(Key_Number, CompCode) {
            $("#HKey_Number").val(Key_Number);
            $("#HCompCode").val(CompCode);

            BindFabricBom(Key_Number, CompCode);
        }

        function BindFabricBom(Key_Number, CompCode) {

                $('#GridFabric').jqGrid('GridUnload');
                $("#GridFabric").jqGrid({
                url: URL + "/BindGRidBOM",
                mtype: 'POST',
                datatype: 'json',
                serializeGridData: function (getData) {
                    return JSON.stringify(getData);
                },
                ajaxGridOptions: { contentType: "application/json" },
                postData: {
                    Key_Number: Key_Number, CompCode: CompCode
                },
                colNames: ['Style_Fab_Acc_ID','Fabric', 'Print', 'Colour', 'Quality', 'Fabric Type', 'Process', 'GSM From', 'GSM To'
                            , 'Sample Avg.', 'Req. Qty', 'Wastage', 'Total Qty','KeyStatus','SamePremises'],
                colModel: [

                            { name: 'Style_Fab_Acc_ID', index: 'Style_Fab_Acc_ID', hidden: true },
                            { name: 'fabric', index: 'fabric', align: 'Left', width: 70 },
                            { name: 'print', index: 'print', align: 'Left', width: 70 },
                            { name: 'Colour', index: 'Colour', align: 'Left', width: 70 },
                            { name: 'quality', index: 'quality', align: 'Left', width: 60 },
                            { name: 'fabric_type', index: 'fabric_type', align: 'Left', width: 60 },
                            { name: 'process', index: 'process', align: 'Left', width: 60 },
                            { name: 'gsm', index: 'gsm', align: 'right', width: 45, formatter: TextGSM },
                            { name: 'gsm_to', index: 'gsm_to', align: 'right', width: 45, formatter: TextGSM_to},
                            { name: 'cutting_avg', index: 'cutting_avg', align: 'right', width: 45 },
                            { name: 'B_ReqQty', index: 'B_ReqQty', align: 'right', width: 45, formatter: TextB_ReqQty},
                            { name: 'cutting_wastage', index: 'cutting_wastage', align: 'right', width: 45, formatter: Textcutting_wastage},
                            { name: 'B_TotalQty', index: 'B_TotalQty', align: 'right', width: 45, formatter: TextB_TotalQty},
                            { name: 'KeyStatus', index: 'KeyStatus', align: 'right', width: 60, hidden: true },
                            { name: 'SamePremises', index: 'SamePremises', align: 'right', width: 60, hidden: true },

                ],
               //pager: '#GrdIssueChallanpaging',
                height: 280,
                width: 1050,
                rowNum: 1000,
                //rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
                sortorder: 'desc',
                emptyrecords: 'Record Not Found',
                viewrecords: true,
                gridview: true,
                cmTemplate: { sortable: false },
                loadComplete: function () {

                    },
                ondblClickRow: function (ids, e) {

                    },
                gridComplete: function () {
                    var rows = $("#GridFabric").getDataIDs();
                    if (rows.length >= 1) {
                        var KeyStatus = $('#GridFabric').jqGrid('getCell', 1, 'KeyStatus');
                        var SamePremises = $('#GridFabric').jqGrid('getCell', 1, 'SamePremises');

                        if (KeyStatus == 1 || SamePremises == 0) {
                            $("#BtnSave").hide();
                        }
                    }

                },
                jsonReader: {
                    page: function (obj) { return 1; },
                    total: function (obj) { return 1; },
                    records: function (obj) { return obj.d.length; },
                    root: function (obj) { return obj.d; },
                    repeatitems: false,
                },
                afterEditCell: function (id, name, val, IRow, ICol) {
                    saverow = IRow;
                    savecol = ICol;

                }
            });
        }

        function restrictInput(myfield, e, restrictionType, checkdot) {
            if (!e) var e = window.event
            if (e.keyCode) code = e.keyCode;
            else if (e.which) code = e.which;
            var character = String.fromCharCode(code);

            // if (character == '.')
            //  return false;

            // if user pressed esc... remove focus from field...
            if (code == 27) { this.blur(); return false; }

            //var count = (myfield.value.toString().match(/./g) || []).length;
            //if (count > 1 && character == '.')
            //    return false;

            // ignore if the user presses other keys
            // strange because code: 39 is the down key AND ' key...
            // and DEL also equals .
            if (!e.ctrlKey && code != 9 && code != 8 && code != 36 && code != 37 && code != 38 && (code != 39 || (code == 39 && character == "'")) && code != 40) {
                if (character.match(restrictionType)) {
                    if (checkdot == "checkdot") {
                        return !isNaN(myfield.value.toString() + character);
                    } else {
                        return true;
                    }
                } else {
                    return false;
                }
            }
        }
        function TextGSM(cellvalue, options, rowObject) {
            var strRet = '';
            strRet = '<input type="text" id="TextGSM-' + options.rowId + '" value=' + rowObject.gsm + '';
            strRet += ' style="text-align:right;width:90%;border: 1px solid #a5c8e4;" onkeypress="return restrictInput(this, event,  integerOnly,3);">';
            return strRet;
        }
        function TextGSM_to(cellvalue, options, rowObject) {
            var strRet = '';
            strRet = '<input type="text" id="TextGSM_to-' + options.rowId + '" value=' + rowObject.gsm_to + '';
            strRet += ' style="text-align:right;width:90%;border: 1px solid #a5c8e4;" onkeypress="return restrictInput(this, event,  integerOnly,3);">';
            return strRet;
        }
        function TextB_ReqQty(cellvalue, options, rowObject) {
            var strRet = '';
            strRet = '<input type="text" id="TextB_ReqQty-' + options.rowId + '" value=' + rowObject.B_ReqQty + '';
            strRet += ' style="text-align:right;width:90%;border: 1px solid #a5c8e4;" onkeypress="return restrictInput(this, event,  integerOnly,3);">';
            return strRet;
        }
        function Textcutting_wastage(cellvalue, options, rowObject) {
            var strRet = '';
            strRet = '<input type="text" id="Textcutting_wastage-' + options.rowId + '" value=' + rowObject.cutting_wastage + '';
            strRet += ' style="text-align:right;width:90%;border: 1px solid #a5c8e4;" onkeypress="return restrictInput(this, event,  integerOnly,3);">';
            return strRet;
        }
        function TextB_TotalQty(cellvalue, options, rowObject) {
            var strRet = '';
            strRet = '<input type="text" id="TextB_TotalQty-' + options.rowId + '" value=' + rowObject.B_TotalQty + '';
            strRet += ' style="text-align:right;width:90%;border: 1px solid #a5c8e4;" onkeypress="return restrictInput(this, event,  integerOnly,3);">';
            return strRet;
        }
        function saveHandler() {
            var GridJsonData = GetMainGridJsonData();
            if (GridJsonData.length == 0) {
                alert('No Record to Save !');
                return;
            }
            if (GridJsonData == "" || GridJsonData == 0) {
                return;
            }

            $("#DvConfirm").dialog({
                autoOpen: true,
                modal: true,
                draggable: false,
                resizable: false,
                position: ['center', 'center'],
                show: 'blind',
                hide: 'blind',
                buttons: {
                    "Confirm": function () {
                        FinalSave();
                        $(this).dialog("close");
                    },
                    "Close": function () {
                        $(this).dialog("close");
                    }
                }
            }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");


        }
        function FinalSave() {
            var GridJsonData = GetMainGridJsonData();


            $.ajax({
                type: 'POST',
                url: URL + "/SaveRecord",
                data: "{GridJsonData:" + JSON.stringify(GridJsonData) + "}",
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (response) {
                    var MainRet = response.d;
                    if (MainRet > 0) {
                        alert('Saved successfully !');
                        return;
                    }
                    else {
                        alert('Something went wrong !');
                        return;
                    }
                },
                error: function (textStatus, errorThrown) {
                    alert('Something went wrong !');
                }

            });
        }
        function GetMainGridJsonData() {
            var idDetails = jQuery("#GridFabric").getDataIDs();
            var GridJdata = new Array();

            if (idDetails.length > 0) {
                var Countarr = 0;
                for (var j = 0; j < idDetails.length; j++) {
                    var CurrRow = idDetails[j];

                    var gsm = ($('#TextGSM-' + CurrRow).val().trim() == '' ? '0' : $('#TextGSM-' + CurrRow).val());
                    var gsm_to = ($('#TextGSM_to-' + CurrRow).val().trim() == '' ? '0' : $('#TextGSM_to-' + CurrRow).val());
                    var B_ReqQty = ($('#TextB_ReqQty-' + CurrRow).val().trim() == '' ? '0' : $('#TextB_ReqQty-' + CurrRow).val());
                    var cutting_wastage = ($('#Textcutting_wastage-' + CurrRow).val().trim() == '' ? '0' : $('#Textcutting_wastage-' + CurrRow).val());
                    var B_TotalQty = ($('#TextB_TotalQty-' + CurrRow).val().trim() == '' ? '0' : $('#TextB_TotalQty-' + CurrRow).val());

                    GridJdata[Countarr] = {
                        "Style_Fab_Acc_ID": $('#GridFabric').jqGrid('getCell', CurrRow, 'Style_Fab_Acc_ID')
                        , "gsm": gsm
                        , "gsm_to": gsm_to
                        , "B_ReqQty": B_ReqQty
                        , "cutting_wastage": cutting_wastage
                        , "B_TotalQty": B_TotalQty

                    }
                    Countarr += 1;
                }
            }
            return GridJdata;
        }

    </script>
    <style type="text/css">
        #wait {
            text-align: center;
            display: none;
            width: 200px;
            height: 89px;
            border: 0px solid black;
            position: absolute;
            top: 50%;
            left: 50%;
            padding: 2px;
            z-index: 1005;
        }

        .ui-jqgrid .ui-jqgrid-htable th {
            height: 50px;
            padding: 0 2px 0 2px;
        }

        .Button {
            font: bold 11px Arial, Helvetica, sans-serif;
            color: #FFFFFF;
            text-align: center;
            width: 75px;
            height: 25px;
            cursor: pointer;
            background: url(../../../images/btn1.png);
        }

        .Classlabel {
            background-color: #00A2E8;
            border-radius: 5px;
            padding: 3px;
            padding-left: 25px;
            color: white;
        }

        .XpandCheck {
            display: none;
        }

        .Classlabel:hover {
            cursor: pointer;
        }

        input[type=checkbox] + .Classlabel:before {
            transform-origin: 25% 50%;
            border: 8px solid transparent;
            border-width: 8px 12px;
            border-left-color: white;
            margin-left: -20px;
            width: 0;
            height: 0;
            display: inline-block;
            text-align: center;
            content: '';
            color: #AAAFAB;
            -webkit-transition: all .5s ease;
            -moz-transition: all .5s ease;
            -o-transition: all .5s ease;
            transition: all .5s ease;
            position: relative;
            margin-top: 1px;
        }

        #LblmainHeading {
            font-family: Calibri;
            font-size: 17px;
            font-weight: bold;
        }

        input[type=checkbox]:checked + .Classlabel:before {
            transform: rotate(90deg) !important;
        }

        .HeadTDSmall {
            font-family: Calibri;
            font-weight: bold;
            font-size: 13px;
        }

        .upload-btn-wrapper {
            position: relative;
            /*overflow: hidden;*/
            display: inline-block;
        }

        .btn {
            border: 2px solid #00a2e8;
            color: #00a2e8;
            background-color: white;
            padding: 5px 7px;
            border-radius: 8px;
            font-size: 10px;
            font-weight: bold;
        }

        .upload-btn-wrapper input[type=file] {
            position: absolute;
            left: 0;
            top: 0;
            opacity: 0;
            width: 80px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div style="min-width: 1000px; max-width: 1200px;" id="Maindiv">

        <input type="hidden" id="HKey_Number" />

        <table style="width: 100%">
            <tr>
                <td colspan="5" class="MainHeading">
                    <label id="LblmainHeading">Import Details</label></td>
                <td colspan="5" align="right" style="padding-right: 25px;">
                    <input type="button" id="BtnSave" class="btnNew" value="Save" />
                </td>
            </tr>
            <tr>
                <td colspan="10" align="center">
                    <div id="GridArea">
                        <table id="GridFabric"></table>
                    </div>
                </td>
            </tr>
        </table>

    </div>
    <div id="wait" class="modal">
        <div>
            <br />
            <br />

            <img src='/images/updateProgress.gif' alt="Wait" />
            <br />
            Please wait a moment..          
        </div>
    </div>

    <div id="DVExport" style="display: none">
        <table id="TblHTML1" border="1" cellpadding="3" style='font: normal 12px Arial, Helvetica, sans-serif; border-collapse: collapse;'></table>
    </div>
    <div id="DVPrint" style="display: none">
        <table id="TblHTML" border="1" cellpadding="3" style='font: normal 12px Arial, Helvetica, sans-serif; border-collapse: collapse;'></table>
    </div>
    <div id="DvConfirm" style="display: none">
        <label id="Lblmsg">Are you sure to save ?</label>
    </div>
</asp:Content>

