<%@ Page Language="C#" AutoEventWireup="true" Inherits="TNA_UpdateResposibleTNA" Codebehind="UpdateResposibleTNA.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script src="/JS/CommnUserControl/jquery-1.7.2.js"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/igCombo/modernizr-2.8.3.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.core.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.lob.js" type="text/javascript"></script>

    <script>
        var URL = "UpdateResposibleTNA.aspx";

        $(document).ready(function () {

        });

        function OnLoadCallMethod(CompCode, Activity, UserID, Responsible, OrderWiseID) {

            $("#lblOldResponsible").text(Responsible);

            $("#hdOrderWise").val(OrderWiseID);
            $("#hdActID").val(Activity);
            $("#hdCompCode").val(CompCode);

            $("#hdUserID").val(UserID);

            BindActResposible(UserID, Activity);

            $("#btnUpdate").click(function () {

                var OrderWiseID = $("#hdOrderWise").val();
                var Responsible = GetSelectedItemValuefromDropDown("DvNewResponsible");
                if (Responsible == "") {
                    alert("Select Responsible");
                    return;
                }
                var Activity = $("#hdActID").val();

                var ResponsibleName = GetSelectedItemTextfromDropDown("DvNewResponsible");
                $("#hdUserID").val(Responsible);
                $("#hdUserName").val(ResponsibleName);

                if (OrderWiseID != 1) {
                    $.ajax({
                        type: 'POST',
                        url: URL + "/Updaterecord",
                        data: "{OrderWiseID:" + JSON.stringify(OrderWiseID) + ",UserID:" + JSON.stringify(Responsible) + ",ActivityID:" + JSON.stringify(Activity) + "}",
                        contentType: 'application/json; charset=utf-8',
                        dataType: 'json',
                        success: function (response) {
                            alert('Record Saved successfully ! ');
                            BindReport()
                        }
                    });

                } else {
                    $("#hdUserID").val(Responsible);
                    $("#hdUserName").val(ResponsibleName);
                }


            });

        }

        function GetSelectedItemValuefromDropDown(Dropdown) {
            var items = $("#" + Dropdown).igCombo('selectedItems');

            var checkedItems = "";
            var checkedText = "";
            if (items != null) {
                $.each(items, function (index) {
                    checkedItems = items[index].data.DataID
                });
                $("#" + Dropdown).attr('title', checkedText);
            }
            return checkedItems;
        }

        function GetSelectedItemTextfromDropDown(Dropdown) {
            var items = $("#" + Dropdown).igCombo('selectedItems');

            var checkedItems = "";
            var checkedText = "";
            if (items != null) {
                $.each(items, function (index) {
                    checkedItems = items[index].data.DataValue
                });
                $("#" + Dropdown).attr('title', checkedText);
            }
            return checkedItems;
        }


        function BindActResposible(UserID, ActivityID) {

            $.ajax(
            {
                type: "GET",
                url: URL + "/BindActResposible",
                contentType: "application/json; charset=utf-8",
                data: { UserID: JSON.stringify(UserID), ActivityID: JSON.stringify(ActivityID) },
                dataType: "json",
                success: function (response) {
                    var DataSource = response.d;

                    $("#DvNewResponsible").igCombo({
                        dataSource: DataSource,
                        width: 200,
                        height: 28,
                        dropDownWidth: 250,
                        dropDownHeight: 300,
                        textKey: "DataValue",
                        valueKey: "DataID",
                        filteringType: "local",
                        filteringCondition: "contains",
                        highlightMatchesMode: "contains",
                        locale: {
                            placeHolder: "Responsible",
                        },
                        dropDownOrientation: "bottom",
                        enableClearButton: false,
                        // headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;'><input type='checkbox' id='ChkDDlCheckAll' onchange='CheckedAllItems(this,\"" + Ctrl + "\");' /> Select All</label></div>",
                        footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                        itemTemplate: "{{if ${DataValue} == '' }}&nbsp;{{else}}${DataValue}{{/if}}",
                        multiSelection: {
                            enabled: false,
                            showCheckboxes: false,
                        },

                    });

                    $("#DvNewResponsible").igCombo("value", UserID);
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
        <div>
            <input id="hdOrderWise" type="hidden" />
            <input id="hdCompCode" type="hidden" />
            <input id="hdActID" type="hidden" />
            <input id="hdUserID" type="hidden" />
            <input id="hdUserName" type="hidden" />

            <table style="width: 400px; font-family: Arial; font-size: 12px; font-weight: bold;">
                <tr>
                    <td>Old Responsible</td>
                    <td>
                        <label id="lblOldResponsible"></label>
                    </td>
                </tr>
                <tr>
                    <td>New Responsible</td>
                    <td>
                        <div id="DvNewResponsible"></div>
                    </td>
                </tr>
                <tr>
                    <td></td>
                    <td>
                        <input id="btnUpdate" type="button" value="Update" class="btnNew" />
                    </td>
                </tr>
            </table>
        </div>
    </form>
</body>
</html>
