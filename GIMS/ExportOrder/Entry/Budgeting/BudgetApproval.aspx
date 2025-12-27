<%@ Page Language="C#" AutoEventWireup="true" Inherits="ExportOrder_Entry_Budgeting_BudgetApproval" Codebehind="BudgetApproval.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script src="../../../JS/CommnUserControl/jquery-1.7.2.js"></script>
    <script src="../../../JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="../../../JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <link href="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>
    <link href="../../../css/Budgeting_Css/Budgeting_css.css" rel="stylesheet" />

    <script>

        $(document).ready(function () {

            $("#btnUpdate").click(function () {
                var KeyNumber = $("#hdKeyNumber").val();
                var Grddata = GetGridSave();
                var Username = $("#hdUsername").val();
                var Compname = $("#hdCompname").val();

                $.ajax({
                    type: 'POST',
                    url: "BudgetApproval.aspx/SaveRecord",
                    data: "{Grddata:" + JSON.stringify(Grddata) + ",Key_number:" + JSON.stringify(KeyNumber) +
                         ",Username:" + JSON.stringify(Username) +
                         ",Compname:" + JSON.stringify(Compname) + "}",
                    contentType: 'application/json; charset=utf-8',
                    dataType: 'json',
                    success: function (response) {
                        alert('Record Saved successfully ! ');
                    }
                });
            });

            $("#btnApproved").click(function () {
                var KeyNumber = $("#hdKeyNumber").val();
                var Username = $("#hdUsername").val();
                var Compname = $("#hdCompname").val();

                $.ajax({
                    type: 'POST',
                    url: "BudgetApproval.aspx/SaveApproved",
                    data: "{Key_number:" + JSON.stringify(KeyNumber) +
                         ",Username:" + JSON.stringify(Username) +
                         ",Compname:" + JSON.stringify(Compname) + "}",
                    contentType: 'application/json; charset=utf-8',
                    dataType: 'json',
                    success: function (response) {
                        alert('Record Saved successfully ! ');
                    }
                });
            });

        })

        function GetGridSave() {
            var GridJdata = new Array();
            var ArrCount = 0;
            $('table > tbody  > tr').each(function (index, tr) {
                var id = index + 1;
                var Rate = parseFloat($("#txtRate-" + id).val());

                var SrNo = $("#hdSrNo-" + id).val();
                var MatID = $("#hdMatID-" + id).val();
                var Process = $("#hdProcess-" + id).val();

                if (SrNo == '1' || SrNo == '2') {
                    GridJdata[ArrCount] = {
                        "MatType": SrNo
                        , "MatID": MatID
                        , "Process": Process
                        , "Rate": Rate
                    }
                    ArrCount += 1;
                }

            });

            return GridJdata;
        }


        function OnLoadCallMethod(Username, Compname, KeyNumber) {
            $("#hdUsername").val(Username);
            $("#hdCompname").val(Compname);
            $("#hdKeyNumber").val(KeyNumber);
        }

        function CalculateRate(id) {
            var QUANTITY = parseFloat($("#hdQUANTITY-" + id).val());
            var TOTALQUANTITY = parseFloat($("#hdTOTALQUANTITY-" + id).val());
            var Rate = parseFloat($("#txtRate-" + id).val());

            var NewRate = Rate;
            if (parseFloat(QUANTITY) > 0)
                NewRate = Math.round(Rate * QUANTITY / TOTALQUANTITY, 2);

            $("#lblrate-" + id).text(NewRate.toFixed(2));
        }


    </script>
</head>
<body>
    <input id="hdUsername" type="hidden" />
    <input id="hdCompname" type="hidden" />
    <input id="hdKeyNumber" type="hidden" />

    <form id="form1" runat="server">
        <div style="width: 640px;">
            <asp:Literal ID="ltrReport" runat="server" />
        </div>
    </form>
</body>
</html>
