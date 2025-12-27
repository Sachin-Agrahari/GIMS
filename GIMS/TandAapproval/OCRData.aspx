<%@ Page Language="C#" AutoEventWireup="true" Inherits="TandAapproval_OCRData" Codebehind="OCRData.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <script src="/JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>
    <title></title>
<%--    <script>

        function OnLoadCallMethod(FrmData, ToData) {
            DOWNLOADCOSTINGSUMMARY(FrmData, ToData);
        }

        function DOWNLOADCOSTINGSUMMARY(FrmData, ToData) {
            $.ajax({
                type: "GET",
                url: "buyerwise-performance.aspx/OCRDATA",
                contentType: "application/json; charset=utf-8",
                data: { Fdate: JSON.stringify(FrmData), TDate: JSON.stringify(ToData) },
                dataType: "json",
                async: false,
                success: function (r) {
                    $("#dv_Costing").append(r.d);
                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });

        }

    </script>--%>
</head>
<body>
    <form id="form1" runat="server">
        <%--<div id="dv_Costing">
        </div>--%>
        <asp:Literal ID="ltr_Costing" runat="server" />
    </form>
</body>
</html>
