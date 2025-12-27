<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ChangeStyleInKeyNo.aspx.cs" Inherits="RequestForms_ChangeStyleInKeyNo" %>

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

    <script src="/JS/API/Style_Js.js"></script>


    <script>
        var URL = "ChangeStyleInKeyNo.aspx";

        $(document).ready(function () {

            $("#btnUpdate").click(function () {

                var UserName = $("#hdUserName").val();
                var KeyNumber = $("#hdKeyNumber").val();
                var BuyerId = $("#hdBuyerID").text();

                var OldStyle = GetSelectedItemValuefromDropDown("DvOldStyle");
                if (OldStyle == "") {
                    alert("Select From Old Style");
                    return;
                }

                var NewStyle = GetSelectedItemValuefromDropDown("DvNewStyle");
                if (NewStyle == "") {
                    alert("Select From New Style");
                    return;
                }

                $.ajax({
                    type: 'POST',
                    url: URL + "/SaveRequest",
                    data: "{KeyNumber:" + JSON.stringify(KeyNumber) + ",Buyer:" + JSON.stringify(BuyerId) + ",OldStyle:" + JSON.stringify(OldStyle)
                        + ",NewStyle:" + JSON.stringify(NewStyle) + ",UserName:" + JSON.stringify(UserName) + "}",
                    contentType: 'application/json; charset=utf-8',
                    dataType: 'json',
                    success: function (response) {
                        alert('Record Saved successfully ! ');
                        BindReport()
                    }
                });
            });

        });


        function OnLoadCallMethod(KeyNumber, UserName, BuyerId) {

            $("#hdKeyNumber").val(KeyNumber);
            $("#hdBuyerID").text(BuyerId);
            $("#hdUserName").val(UserName);
            //  $("#hdPDMerchant").val(PDMerchant);

            BindStyle(BuyerId);

            BindOldStyle(KeyNumber);
            //BindStyle(BuyerID, ToStyleID, ToStyleID);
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

        function BindOldStyle(KeyNumber) {

            $.ajax(
            {
                type: "GET",
                url: URL + "/BindActStyle",
                contentType: "application/json; charset=utf-8",
                data: { KeyNumber: JSON.stringify(KeyNumber) },
                dataType: "json",
                success: function (response) {
                    var DataSource = response.d;

                    $("#DvOldStyle").igCombo({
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
                            placeHolder: "From Style",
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

                    $(document).delegate("#DvOldStyle", "igcomboselectionchanged", function (evt, ui) {
                        var ctl = GetSelectedItemfromDropDownSingle('DvOldStyle');
                        // alert(ctl);
                        var KeyNumber = $("#hdKeyNumber").val();
                        GetDataStyle(KeyNumber, ctl);
                    });

                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });

        }

        function GetDataStyle(KeyNumber, styleid) {

            $.ajax(
            {
                type: "GET",
                url: URL + "/GetDataStyle",
                contentType: "application/json; charset=utf-8",
                data: { KeyNumber: JSON.stringify(KeyNumber), StyleID: JSON.stringify(styleid) },
                dataType: "json",
                success: function (response) {
                    var DataSource = response.d;
                    $.each(DataSource, function () {
                        //alert(this.STYLE);
                        $("#DvNewStyle").igCombo("value", this.STYLE);
                        $("#hdPDMerchant").igCombo("value", this.PDMerchant);
                    });

                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });

        }

        function BindStyle(BuyerId) {

            BindApiMultiStyle("DvNewStyle", '', BuyerId, 0, 0, {
                dropDownWidth: 250, width: 200, height: 28, StyleType: 1, placeHolder: 'New Style ...'
                , searchMode: 'containsignorecase', autoComplete: true
            });

            // $("#DvNewStyle").igCombo("value", SelValue); , SelectedValue: SelValue

        }


        function GetSelectedItemfromDropDownSingle(Dropdown) {
            var items = $("#" + Dropdown).igCombo('selectedItems');

            var checkedItems = "";
            var checkedText = "";
            if (items != null) {
                $.each(items, function (index) {
                    checkedItems += items[index].data.DataID;
                    checkedText += items[index].data.DataValue.trim();
                });
                $("#" + Dropdown).attr('title', checkedText);
            }
            return checkedItems;
        }


    </script>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <input id="hdUserName" type="hidden" />
            <input id="hdKeyNumber" type="hidden" />
            <input id="hdStyleID" type="hidden" />
            <input id="hdBuyerID" type="hidden" />
            <input id="hdTaskID" type="hidden" />
            <input id="hdPDMerchant" type="hidden" />

            <table style="width: 400px; font-family: Arial; font-size: 12px; font-weight: bold;">
                <tr>
                    <td>Old Style</td>
                    <td>
                        <div id="DvOldStyle"></div>
                    </td>
                </tr>
                <tr>
                    <td>New Responsible</td>
                    <td>
                        <div id="DvNewStyle"></div>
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
