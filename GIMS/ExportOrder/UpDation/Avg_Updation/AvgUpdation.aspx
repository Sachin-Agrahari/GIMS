<%@ Page Language="C#" AutoEventWireup="true" Inherits="ExportOrder_UpDation_Avg_Updation_AvgUpdation" Codebehind="AvgUpdation.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script src="/JS/CommnUserControl/jquery-1.7.2.js"></script>
    <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <style>
        .lblAvgupdation {
            font-family: Calibri;
            font-size: 12px;
            font-weight: bold;
            padding-left: 8px;
            text-align: left;
        }

        .txtOp {
            border: 1px solid Grey;
            text-align: right;
            width: 104px;
        }

        .ButtonNormal {
            background: #3498db;
            border-radius: 3px;
            font-family: Arial;
            color: #ffffff;
            font-size: 12px;
            padding: 2px 5px 2px 9px;
            text-decoration: none;
            width: 61px;
            height: 31px;
        }
    </style>
    <script>
        var URL = "AvgUpdation.aspx"
        $(document).ready(function () {
            $("#btnSave").click(function () {
                SaveAvgUpdation()
            })
        });
        function OnloadJsAvgUpdateion(KeyNo, Accessory,SizeID,AccType,Colour,P_Unit,Process) {            
            AvgUpdation(KeyNo, Accessory, SizeID, AccType, Colour, P_Unit, Process);
        }
        function SaveAvgUpdation() {
            var AvgClass = GetGridData()
            $.ajax({
                type: 'POST',
                url: URL + "/SaveAvgUpdation",
                data: "{AvgClass:" + JSON.stringify(AvgClass) + "}",
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (r) {
                    var ret = r.d
                    if (ret != "0") {
                        if (ret == "88") {
                            alert("Session Expired.... !")
                            return;
                        } else {
                            alert("Save Success Fullly!")
                            window.location.reload();
                        }

                    } else {
                        alert("Error...")
                    }
                }
            });
        }
        function GetGridData() {

            var GridJdata = new Array();
            var idDetails = jQuery("#AvgUpdation").getDataIDs();
            var Arrindex = 0;
            for (var j = 0; j < idDetails.length; j++) {
                var CurrRow = j + 1;
                GridJdata[Arrindex] = {
                    "Key_Number": $('#AvgUpdation').jqGrid('getCell', CurrRow, 'Key_Number')
                    , "Style_fab_Id": $('#AvgUpdation').jqGrid('getCell', CurrRow, 'Style_fab_Id')
                    , "ACCESSORY": $('#AvgUpdation').jqGrid('getCell', CurrRow, 'ACCESSORY')
                    , "AccType": $('#AvgUpdation').jqGrid('getCell', CurrRow, 'AccType')
                    , "SizeID": $('#AvgUpdation').jqGrid('getCell', CurrRow, 'SizeID')
                    , "Colour": $('#AvgUpdation').jqGrid('getCell', CurrRow, 'Colour')
                    , "P_Unit": $('#AvgUpdation').jqGrid('getCell', CurrRow, 'P_Unit')
                    , "Process": $('#AvgUpdation').jqGrid('getCell', CurrRow, 'Process')
                    , "AVG": ($("#UpdationAvg-" + CurrRow).val() == "" ? "0" : $("#UpdationAvg-" + CurrRow).val())
                    , "LoginName": ""
                    , "ComputerName": ""
                    , "IPAddress": ""
                    , "Depart": $('#AvgUpdation').jqGrid('getCell', CurrRow, 'Depart')
                    , "ChallanNo": $('#AvgUpdation').jqGrid('getCell', CurrRow, 'Ch_Ord_No')
                    , "STYLE": $('#AvgUpdation').jqGrid('getCell', CurrRow, 'STYLE')

                }
                Arrindex += 1;
            }
            return GridJdata;

        }
        function AvgUpdation(KeyNo, Accessory, SizeID, AccType, Colour, P_Unit, Process) {

            $('#AvgUpdation').jqGrid('GridUnload')
            $("#AvgUpdation").jqGrid({
                url: URL + "/AvgUpdation",
                mtype: 'POST',
                datatype: 'json',
                serializeGridData: function (getData) {
                    return JSON.stringify(getData);
                },
                ajaxGridOptions: { contentType: "application/json" },
                postData: { KeyNo: KeyNo, Accessory: Accessory, SizeID: SizeID, AccType: AccType, Colour: Colour, P_Unit: P_Unit, Process: Process },
                colNames: ['CHALLAN NO', ' CHALLAN DATE ', 'Challan Qty', 'AVG', '', '', '', '', '', '', '', '', '',''],
                colModel: [
                            { name: 'Ch_Ord_No', index: 'Ch_Ord_No', align: 'left', width: 130, },
                            { name: 'Ch_Ord_dt', index: 'Ch_Ord_dt', align: 'left', width: 115, },
                            { name: 'ChallanQty', index: 'ChallanQty', align: 'right', width: 100, },
                            { name: 'Avg', index: 'Avg', align: 'right', width: 50, formatter: AVG },
                            { name: 'Key_Number', index: 'Key_Number', align: 'center', width: 40, hidden: true },
                            { name: 'ACCESSORY', index: 'ACCESSORY', align: 'right', width: 0, hidden: true },
                            { name: 'AccType', index: 'AccType', align: 'right', width: 0, hidden: true },
                            { name: 'SizeID', index: 'SizeID', align: 'right', width: 0, hidden: true },
                            { name: 'Colour', index: 'Colour', align: 'right', width: 0, hidden: true },
                            { name: 'P_Unit', index: 'P_Unit', align: 'right', width: 0, hidden: true },
                            { name: 'Process', index: 'Process', align: 'right', width: 0, hidden: true },
                            { name: 'Style_fab_Id', index: 'Style_fab_Id', align: 'right', width: 0, hidden: true },
                            { name: 'Depart', index: 'Depart', align: 'right', width: 0, hidden: true },
                            { name: 'STYLE', index: 'STYLE', align: 'right', width: 0, hidden: true },
                ],
                height: 350,
                width: 450,
                rowNum: 400,
                pager: '#Pagging',
                viewrecords: true,
                gridview: true,
                emptyrecords: 'Record Not Found',
                shrinkToFit: false,
                cmTemplate: { sortable: false },
                loadComplete: function () {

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
            })

        }
        function AVG(cellvalue, options, rowObject) {
            return '<input type="text" onkeypress="return restrictInput(this, event);" style="width:40px" onkeyup="UpdationAvg(this,' + options.rowId + ')" class="txtOp"  value="'
                + cellvalue + '" id="UpdationAvg-' + options.rowId + '" />';
        }

    </script>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <div align="center">
                <table style="box-shadow: 1px 1px 5px #CCC; border-radius: 2px; border: 1px solid #CCC; width: 410px; height: 180px;">
                    <tr>
                        <td>
                            <label style="font-size: 16px" class="lblAvgupdation"></label>
                        </td>
                    </tr>
                    <tr>

                        <td colspan="3" style="float: right">
                            <input type="button" id="btnSave" class="ButtonNormal" value="Save" /></td>
                    </tr>
                    <tr>
                        <td colspan="3">
                            <table id="AvgUpdation">
                            </table>
                            <div id="Pagging"></div>
                        </td>
                    </tr>
                </table>
            </div>
        </div>
    </form>
</body>
</html>
