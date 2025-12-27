<%@ Page Language="C#" AutoEventWireup="true" Inherits="ExportOrder_Report_ExportOrderReport_BOM_DetailReport" Codebehind="DetailReport.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
     <script src="/JS/CommnUserControl/jquery-1.7.2.js"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js">  </script>
    <script>

        var URL2 = "";
        function OnLoadMethod(ApiPort, Key, MatType) {
            URL2 = ApiPort;
            BindBugeting(Key, MatType);
        }

        function BindBugeting(KeyNumber, itemType) {

            //var KeyNumber = "17-0331,17-0295,17-0296,17-0247";
            //var itemType = "A";
            $("#dvBugeting").empty();
            $.ajax(
                {
                    type: "GET",
                    url: URL2 + "/Budgeting/Get_BudgetingDetail",
                    data: { Key_Number: KeyNumber, ItemType: itemType },
                    success: function (data) {
                        var tbl = ' <table style="width: 100%; font-size: 12px;text-align:left; " class="main" border="1" cellspacing="0" cellpadding="2" > ';
                        tbl += ' <tr style="background-color: #c0c0c0;font-weight:bold;" > ';
                        tbl += ' <td rowspan=2 >Item </td> ';
                        tbl += ' <td style="text-align:center;" colspan=2>Allocated</td> ';                        
                        tbl += ' </tr> ';

                        tbl += ' <tr style="background-color: #c0c0c0;font-weight:bold;" > ';                        
                        tbl += ' <td style="text-align:right;">Amt</td> ';
                        tbl += ' <td style="text-align:right;">%</td> ';
                        tbl += ' </tr> ';

                        
                        var TAllocateQty = 0, TAllocateper = 0;
                        $.each(data, function (key, item) {
                            tbl += ' <tr>';
                            tbl += ' <td >' + item.Item + '</td>';
                            tbl += ' <td style="text-align:right;">' + item.AllocateQty.toFixed(2) + '</td> ';
                            tbl += ' <td style="text-align:right;">' + item.Allocateper.toFixed(2) + '</td> ';
                            tbl += '  </tr> ';
                            TAllocateQty += item.AllocateQty;
                            TAllocateper += item.Allocateper;
                        });

                        tbl += ' <tr style="background-color: #c0c0c0;font-weight:bold;" >';
                        tbl += ' <td >Total</td>';
                        tbl += ' <td style="text-align:right;">' + TAllocateQty.toFixed(2) + '</td> ';
                        tbl += ' <td style="text-align:right;">' + TAllocateper.toFixed(2) + '</td> ';
                        tbl += '  </tr> ';

                        tbl += ' </table> ';
                        $("#dvBudgetingDetail").append(tbl.toString());
                    },
                    failure: function (errMsg) {
                        $('#errorMessage').text(errMsg);
                    }
                });
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
    <div id="dvBudgetingDetail">

    </div>
    </form>
</body>
</html>
