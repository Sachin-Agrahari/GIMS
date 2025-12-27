<%@ Page Language="C#" AutoEventWireup="true" Inherits="ExportOrder_Report_POSummary_PO_Revision" Codebehind="PO_Revision.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>PO Revision...</title>
    <script src="/JS/CommnUserControl/jquery-1.7.2.js"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <link href="../../../JS/CommnUserControl/CommonClass.css" rel="stylesheet" />
    <script type="text/javascript">
        var URL = 'PO_Revision.aspx';
        $(document).ready(function () {
            $('#BtnSave').click(function () {
                SaveUpdateRecord();
            });
        });

        function LoadEvent(Key_Number, LoginName, Compcode) {
            $('#HKey_Number').val(Key_Number);
            $('#HLoginName').val(LoginName);
            $('#HCompcode').val(Compcode);

            BindData();
        }
        function RevisedStatusChange1(RownO) {
            $('#ChkSel1-' + RownO).prop('checked', true);
        }
        function RevisedStatusChange2(RownO) {
            $('#ChkSel2-' + RownO).prop('checked', true);
        }
        function SaveUpdateRecord() {
            var Key_Number = $('#HKey_Number').val();
            var LoginName = $('#HLoginName').val();
            var Compcode = $('#HCompcode').val();
            var Tabledata1 = GetSelectedData1('TblPORevision1');
            var Tabledata2 = GetSelectedData2('TblPORevision2');

            $.ajax({
                type: 'POST',
                url: URL + "/SaveRecord",
                data: '{Tabledata1:' + JSON.stringify(Tabledata1) +
                    ',Tabledata2:' + JSON.stringify(Tabledata2) +
                    ',Key_Number:' + JSON.stringify(Key_Number) +
                    ',LoginName:' + JSON.stringify(LoginName) +
                    ',Compcode:' + JSON.stringify(Compcode) +
                    ' }',
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (response) {
                    var MainRet = response.d;
                    if (MainRet > 0) {
                        alert('Record Updated successfully');
                        BindData();
                        return;
                    }



                },
                error: function (textStatus, errorThrown) {
                    alertWithoutNotice('Something going wrong  !');
                }
            });
        }
        function GetSelectedData1(TblPORevision) {
            var TableData = new Array();
            var Arrindex = 0;

            var rowCount = $('#' + TblPORevision + ' tr').length;
            for (var i = 1; i < rowCount; i++) {

                var TblId = $('#HMainId1-' + i).val();
                var RevisedStatus = $('#DDLRevisedStatus1-' + i).find('option:selected').val();

                if ($('#ChkSel1-' + i).prop('checked')) {

                    TableData[Arrindex] = {
                        "TblId": TblId
                       , "RevisedStatus": RevisedStatus
                    }

                    Arrindex += 1;
                }
            }

            return TableData;


        }
        function GetSelectedData2(TblPORevision) {
            var TableData = new Array();
            var Arrindex = 0;

            var rowCount = $('#' + TblPORevision + ' tr').length;
            for (var i = 1; i < rowCount; i++) {

                var TblId = $('#HMainId2-' + i).val();
                var RevisedStatus = $('#DDLRevisedStatus2-' + i).find('option:selected').val();

                if ($('#ChkSel2-' + i).prop('checked')) {

                    TableData[Arrindex] = {
                        "TblId": TblId
                       , "RevisedStatus": RevisedStatus
                    }

                    Arrindex += 1;
                }
            }

            return TableData;


        }
        function BindData() {
            var Key_Number = $('#HKey_Number').val();

            $.ajax({
                type: 'GET',
                url: URL + "/GetReportData",
                data: { Key_Number: JSON.stringify(Key_Number) },
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (response) {
                    var Data = response.d;
                    $('#TDReport').html('');
                    $('#TDReport').append(Data);
                },
                error: function (textStatus, errorThrown) {
                    alertWithoutNotice('Something going wrong  !');
                }
            });


            //$.ajax({
            //    type: 'POST',
            //    url: URL + "/GetReportData",
            //    data: '{Key_Number:' + JSON.stringify(Key_Number) + ' }',
            //    contentType: 'application/json; charset=utf-8',
            //    dataType: 'json',
            //    success: function (response) {
            //        var Data = response.d;
            //        $('#TDReport').html('');
            //        $('#TDReport').append(Data);
            //    },
            //    error: function (textStatus, errorThrown) {
            //        alertWithoutNotice('Something going wrong  !');
            //    }
            //});
        }
    </script>

</head>
<body>
    <form id="form1" runat="server">
        <input type="hidden" id="HKey_Number" value="" />
        <input type="hidden" id="HLoginName" value="" />
        <input type="hidden" id="HCompcode" value="" />
        <table style="width: 100%">
            <tr>
                <td><span style="font-family:Calibri;font-weight:bold;font-size:20px;">PO Revision Data </span> </td>
                <td style="float: right">
                    <input type="button" id="BtnSave" value="Update" class="btnNew" />
                </td>
            </tr>
            <tr>
                <td colspan="2" id="TDReport">
                    <%--<asp:Literal ID="LtrReport" runat="server"></asp:Literal>--%>
                </td>
            </tr>
        </table>

    </form>
</body>
</html>
