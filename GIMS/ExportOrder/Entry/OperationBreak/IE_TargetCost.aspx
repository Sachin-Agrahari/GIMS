<%@ Page Language="C#" AutoEventWireup="true" Inherits="ExportOrder_Entry_OperationBreak_IE_TargetCost" Codebehind="IE_TargetCost.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script src="/JS/CommnUserControl/jquery-1.7.2.js"></script>
    <style>
        .lblOprtionBreak {
            font-family: Calibri;
            font-size: 12px;
            font-weight: bold;
            padding-left: 8px;
            text-align: left;
        }

        .txtOp {
            border: 1px solid Grey;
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
        var URL = "IE_TargetCost.aspx"

        $(document).ready(function () {
            $("#txtTQty").val('')
            $("#txtfQty").val('')
            $("#txtCost").val('')
            $("#btnRefresh").click(function () {
                window.location.reload();
            })
            $("#btnSave").click(function () {

                var txtfQty = $("#txtfQty").val()
                if (txtfQty == "" || txtfQty == "0") {
                    alert("PLEASE ENTERT FROM QUANTITY  ")
                    return;
                }
                var txtTQty = $("#txtTQty").val()
                if (txtTQty == "" || txtTQty == "0") {
                    alert("PLEASE ENTERT TO QUANTITY  ")
                    return;
                }
                var txtCost = $("#txtCost").val()
                if (txtCost == "" || txtCost == "0") {
                    alert("PLEASE ENTER COST  ")
                    return;
                }

                SaveIECostSave()
            })
        });
        function SaveIECostSave() {


            var txtfQty = $("#txtfQty").val() == "" ? "0" : $("#txtfQty").val()
            var txtTQty = $("#txtTQty").val() == "" ? "0" : $("#txtTQty").val()
            var txtCost = $("#txtCost").val() == "" ? "0" : $("#txtCost").val()

            $.ajax({
                type: 'POST',
                url: URL + "/IECostSave",
                data: "{fQty:" + JSON.stringify(txtfQty) + ",TQty:" + JSON.stringify(txtTQty) + ",Cost:" + JSON.stringify(txtCost) + "}",
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (r) {
                    var ret = r.d
                    if (ret != "0") {
                        alert("Save Success Fullly!")
                        window.location.reload();
                    } else {

                        alert("Error...")
                    }
                }
            });
        }
        function GridPrintColor() {
            var BuyreID = $("#DDLBuyer").find('option:selected').val();
            var DDLStyle = $("#DDLStyle").find('option:selected').val();
            var DDLGarment = $("#DDLGarment").find('option:selected').text();
            $('#GridPrintColor').jqGrid('GridUnload')
            $("#GridPrintColor").jqGrid({
                url: URL + "/GridPrintColor",
                mtype: 'POST',
                datatype: 'json',
                serializeGridData: function (getData) {
                    return JSON.stringify(getData);
                },
                ajaxGridOptions: { contentType: "application/json" },
                postData: { BuyreID: BuyreID, DDLStyle: DDLStyle, DDLGarment: DDLGarment },
                colNames: ['FROM QUANTITY', ' TO QUANTITY ', 'COST',''],
                colModel: [
                            { name: 'FromQty', index: 'FromQty', align: 'right', width: 60, },
                            { name: 'ToQty', index: 'ToQty', align: 'right', width: 60, },
                            { name: 'Cost', index: 'Cost', align: 'right', width: 60, },
                            { name: 'Id', index: 'Id', align: 'right', width: 60,hidden:true },
                ],
                height: 100,
                width: '100%',
                rowNum: 400,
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
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <div align="center">
            <table style="box-shadow: 1px 1px 5px #CCC; border-radius: 2px; border: 1px solid #CCC; width: 425px; height: 180px;">
                <tr>
                    <td>
                        <label style="font-size: 16px" class="lblOprtionBreak">IE TARGET COST   </label>
                    </td>
                </tr>
                <tr>
                    <td>
                        <label class="lblOprtionBreak">FROM QUANTITY   </label>
                    </td>
                    <td>
                        <label class="lblOprtionBreak">TO QUANTITY   </label>
                    </td>
                    <td>
                        <label class="lblOprtionBreak">COST   </label>
                    </td>


                </tr>
                <tr>
                    <td>
                        <input type="text" class="txtOp" id="txtfQty" style="width: 90px; text-align: right" onkeypress="return restrictInput(this, event, integerOnly);" /></td>

                    <td>
                        <input type="text" class="txtOp" id="txtTQty" style="width: 90px; text-align: right" onkeypress="return restrictInput(this, event, integerOnly);" /></td>
                    <td>
                        <input type="text" class="txtOp" id="txtCost" style="width: 90px; text-align: right" onkeypress="return restrictInput(this, event, integerOnly);" /></td>

                </tr>
                <tr>
                    <td></td>
                    <td></td>
                    <td>
                        <input type="button" id="btnSave" class="ButtonNormal" value="Save" /><input type="button" id="btnRefresh" class="ButtonNormal" value="Refresh" /></td>

                </tr>
            </table>
        </div>
    </form>
</body>
</html>
