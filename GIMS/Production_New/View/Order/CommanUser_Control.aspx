<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="Production_New_View_Order_CommanUser_Control" Codebehind="CommanUser_Control.aspx.cs" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <style type="text/css">
        @media print {
            .myButtons {
                visibility: hidden;
            }
        }
    </style>
    <style type="text/css">
        .Show_com {
            display: normal;
        }

        .Hide_com {
            display: none;
        }

        .tdcommon {
            font-family: Calibri;
            font-size: 12px;
            font-weight: bold;
        }

        .tdchhalan {
            font-family: Calibri;
            font-size: 12px;
            font-weight: bold;
            width: 130px;
        }

        .Button {
            font-family: Calibri;
            font-size: 11px;
        }

        .B_DropDown {
            height: 20px;
            font-size: 11px;
            font-family: Calibri;
            text-align: left;
            padding-left: 6px;
            border-radius: 3px;
            box-shadow: 1px 1px 5px #CCC;
            border: 1px solid #CCC;
            padding-bottom: 4px;
        }

        .Pnl {
            border: 3px #becbcb solid;
            -webkit-border-radius: 10px;
            -moz-border-radius: 10px;
            border-radius: 10px;
            -moz-box-shadow: 0px -6px 11px 2px #888888;
            -webkit-box-shadow: 0px -6px 11px 2px #888888;
            box-shadow: 0px -6px 11px 2px #888888;
            display: none;
        }

        .Pnl_Show {
            border: 3px #becbcb solid;
            -webkit-border-radius: 6px;
            -moz-border-radius: 6px;
            border-radius: 10px;
            -moz-box-shadow: 0px -6px 5px 2px #888888;
            -webkit-box-shadow: 0px -6px 5px 2px #888888;
            box-shadow: 0px -6px 2px 2px #888888;
            display: normal;
        }
    </style>
    <style type="text/css">
        .selectEditable {
            width: 200px;
            height: 31px;
            border-radius: 3px;
            border: 1px solid #CCC;
            font-weight: 200;
            font-size: 13px;
            font-family: Verdana;
            box-shadow: 1px 1px 5px #CCC;
        }

        .textboxEditable {
            width: 182px;
            height: 12px;
            border-radius: 3px;
            border: 1px solid #CCC;
            padding: 8px;
            font-weight: 200;
            font-size: 13px;
            font-family: Verdana;
            box-shadow: 1px 1px 5px #CCC;
        }

        .userGrid {
            width: 100%;
            height: auto;
            margin-left: 6%;
        }

        .ddL_Css {
            width: 80px;
            height: 22px;
            border-radius: 2px;
            border: 1px solid #6BBAD7;
            font-weight: 200;
            font-size: 10px;
            font-family: Verdana;
            box-shadow: 0px 0px 3px #6BBAD7;
        }

        .tdcommon {
            /*width:60px;*/
        }

        .txtcss {
            width: 90px;
            height: 18px;
            border-radius: 2px;
            border: 1px solid #6BBAD7;
            font-size: 13px;
            font-family: Verdana;
            box-shadow: 0px 0px 3px #6BBAD7;
        }


        .Caltxtcss {
            width: 80px;
            height: 18px;
            border-radius: 2px;
            border: 1px solid #6BBAD7;
            font-size: 10px;
            font-family: Verdana;
            box-shadow: 0px 0px 3px #6BBAD7;
        }

        .ddlcssDiv {
            width: 138px;
            height: 22px;
            border-radius: 2px;
            border: 1px solid #6BBAD7;
            font-weight: 200;
            font-size: 10px;
            font-family: Verdana;
            box-shadow: 0px 0px 3px #6BBAD7;
        }
        /*<img src="../../../images/btn1.png" />*/
        .btncss {
            font: bold 12px Tahoma, Geneva, sans-serif;
            color: #FFFFFF;
            text-align: center;
            width: 60px;
            height: 25px;
            cursor: pointer;
            background: url(../../../images/btn1.png);
        }

        .fixed {
            float: left;
            margin-left: 61px;
            /*width:350px;*/
        }

        .Rightdivhideshow {
            margin-right: 22px;
        }

        #header {
            background-color: white;
        }

        #section {
            width: 100%;
            float: left;
        }

        #footer {
            background-color: black;
            color: white;
            clear: both;
            text-align: center;
            padding: 5px;
        }

        .auto-style1 {
            text-decoration: underline;
        }

        #btnPrint hover {
            background-color: aliceblue;
        }
    </style>



    <link href="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />

    <%--    <script type="text/javascript" src="../../../JS/CommnUserControl/jquery-1.7.2.js"></script>
    <link href="../../../JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />
    <script type="text/javascript" src="../../../JS/CommnUserControl/jquery.jqGrid.min.js"></script>
    <script type="text/javascript" src="../../../JS/CommnUserControl/grid.locale-en.js"></script>
    <script type="text/javascript" src="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>--%>


    <link href="../../../JS/FabReqJs/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <link href="../../../JS/FabReqJs/jqgrid.css" rel="stylesheet" />

    <script src="../../../JS/FabReqJs/jquery-1.7.2.js" type="text/javascript"></script>
    <script src="../../../JS/FabReqJs/grid.locale-en.js" type="text/javascript"></script>
    <script src="../../../JS/FabReqJs/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <script src="../../../JS/FabReqJs/jquery.jqGrid.min.js" type="text/javascript"></script>


    <%--   //  "form input:text"
    input[type=text],select--%>
    <script type="text/javascript">
        var SelectPremises;
        $(document).ready(function () {



            $(".Rightdivhideshow").hide();
            $("#btn_open").click(function () {
                ChallanNumber('', 0);

                $(".Rightdivhideshow").toggle();
                BindStyle();
            });

            $("#txtDate").datepicker({
                dateFormat: "dd-M-yy",
                onSelect: function (dateText, inst) {
                    var date = $(this).val();
                }
            }).datepicker("setDate", "0");

            if ('<%=HttpContext.Current.Session["CookieConnection"].ToString() %>' == "GG411") {

                $("#txtDate").datepicker({
                    dateFormat: "dd-M-yy",
                    onSelect: function (dateText, inst) {
                        var date = $(this).val();
                    }
                }).datepicker("setDate", "0");

                $("#txtDate").val("30-Jun-2017");
                $("#txtDate").attr("disabled", true);
            }
            else if ('<%=HttpContext.Current.Session["CookieConnection"].ToString() %>' == "RC411") {

                $("#txtDate").datepicker({
                    dateFormat: "dd-M-yy",
                    minDate: new Date(2017, 7, 1),
                    onSelect: function (dateText, inst) {
                        var date = $(this).val();                                      
                    }
                }).datepicker("setDate", "0");
                $("#txtDate").attr("disabled", true);
                //$("#txtDate").val("01-Jul-2017");
            }
            else {
                $("#txtDate").datepicker({
                    dateFormat: "dd-M-yy",
                    onSelect: function (dateText, inst) {
                        var date = $(this).val();
                    }
                }).datepicker("setDate", "0");
            }
          


            $('#DDL_Style').change(function () {
                $('#DDL_Challano').find('option').remove();
                $('#DDL_Jobber').find('option').remove();
                var optionSelected = $(this).find("option:selected");
                var valueSelected = optionSelected.val();

                reBindJobber(valueSelected);
                //   ChallanNumber(valueSelected);
            });

            $('#DDL_Jobber').change(function () {
                var optionSelected = $("#DDL_Style").find("option:selected");
                var valueSelected = optionSelected.val();
                ChallanNumber(valueSelected, 1);
            });


            $('#DDL_Premises').change(function () {
                $('#DDL_Style').find('option').remove();
                $('#DDL_Challano').find('option').remove();
                $('#DDL_Jobber').find('option').remove();
                $(".Rightdivhideshow").toggle();
            });

            $("#btn_View").click(function () {
                var optionSelected = $("#DDL_Premises").find("option:selected");
                var SelectPremises = optionSelected.val();
                var optionSelected = $("#txtDate");
                var txtDate = optionSelected.val();
                BindCommonuserGrid(SelectPremises, txtDate)

            })

            //$("#btnPrint").click(function () {
            //    window.print();
            //})
            $("#DDL_Challano").change(function () {
                if ($(this).val() != "" && $(this).val() != 0) {
                    var optionSelected = $("#DDL_Jobber").find("option:selected");
                    var valueSelected = optionSelected.val();
                    var StyleSelected = $("#DDL_Style").find("option:selected");
                    var StylevalueSelected = StyleSelected.val();

                    window.open("../../Entry/Order/Production_Order_Style_Wise_Entry/ProductionOrderNew.aspx?edit=edit&Dept=" + getUrlVars()["dep_id"] + "&ProcessName=CUTTING ORDER&Jobber=" + valueSelected + "&challanNo=" + $(this).val() + "&Premises=" + $('#DDL_Premises').val() + "&StyleID=" + StylevalueSelected + "", "popUpWindow", "height=650,width=1300,left=50,top=10,,scrollbars=yes,menubar=no");
                }
            });

            BindJobber();
            BindPremises();

          

            //Find Control And Bind
        });



        function BindPremises() {
            $.ajax(
            {
                type: "GET",
                url: "CommanUser_Control.aspx/Premises",
                contentType: "application/json; charset=utf-8",
                data: {},
                dataType: "json",
                success: function (response) {
                    $.each(response.d, function () {

                        if ('<%=HttpContext.Current.Session["CookieConnection"].ToString() %>' == this.Id) {
                            SelectPremises = this.Id;
                            $("select[name='DDL_Premises']").append($("<option selected ='selected' ></option>").attr("value", this.Id).text(this.Premise));
                        }
                        else
                            $("select[name='DDL_Premises']").append($("<option></option>").attr("value", this.Id).text(this.Premise));
                    });


                    var optionSelected = $("#txtDate");
                    var txtDate = optionSelected.val();

                    BindCommonuserGrid(SelectPremises, txtDate);

                    $('#DDL_Style').find('option').remove();
                    $('#DDL_Challano').find('option').remove();
                    $('#DDL_Jobber').find('option').remove();

                    $(".Rightdivhideshow").hide();

                 <%--   '<%=HttpContext.Current.Session["userName"].ToString() %>';--%>
                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });

        }

        //BindStyle
        function BindStyle() {

            var optionSelected = $("#DDL_Premises").find("option:selected");
            var CompCode = optionSelected.val();
            CompCode = "'" + CompCode + "'";

            $.ajax(
            {
                type: "GET",
                url: "CommanUser_Control.aspx/Style",
                contentType: "application/json; charset=utf-8",
                data: { Premises: CompCode },
                dataType: "json",
                success: function (response) {
                    $.each(response.d, function () {
                        $("select[name='DDL_Style']").append($("<option></option>").attr("value", this.Id).text(this.style));
                    });
                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });

        }

        //BindJobber
        function BindJobber(valueSelected) {
            $.ajax(
            {
                type: "GET",
                url: "CommanUser_Control.aspx/Jobber",
                contentType: "application/json; charset=utf-8",
                data: { style: valueSelected },
                dataType: "json",
                success: function (response) {
                    $.each(response.d, function () {
                        $("#DDL_Jobber").append($("<option></option>").attr("value", this.Id).text(this.jobber));
                    });
                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });
        }

        //  RebindJobber
        function reBindJobber(valueSelected) {

            $('#DDL_Challano').find('option').remove();
            $('#DDL_Jobber').find('option').remove();


            var optionSelected = $("#DDL_Premises").find("option:selected");
            var CompCode = optionSelected.val();
            CompCode = "'" + CompCode + "'";

            $.ajax(
            {
                type: "GET",
                url: "CommanUser_Control.aspx/RebindJobber",
                contentType: "application/json; charset=utf-8",
                data: { style: valueSelected, Premises: CompCode },
                dataType: "json",
                success: function (response) {
                    $.each(response.d, function () {
                        $("#DDL_Jobber").append($("<option></option>").attr("value", this.Id).text(this.jobbername));
                    });
                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });
        }

        //BindChallanNumber
        function ChallanNumber(valueSelected, BindType) {

            var optionSelected = $("#DDL_Premises").find("option:selected");
            var CompCode = optionSelected.val();
            CompCode = "'" + CompCode + "'";

            $('#DDL_Challano').find('option').remove();
            $("#DDL_Challano").append($("<option></option>").attr("value", "0").text("-Select-"));

            $.ajax(
            {
                type: "GET",
                url: "CommanUser_Control.aspx/ChallanNumber",
                contentType: "application/json; charset=utf-8",
                data: { style: valueSelected, Premises: CompCode, BindType: BindType },
                dataType: "json",
                success: function (response) {
                    $.each(response.d, function () {
                        $("#DDL_Challano").append($("<option></option>").attr("value", this.Challano).text(this.Challano));
                    });
                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });
        }

        function BindCommonuserGrid(SelectPremises, txtDate) {

            $('#Commanusercontrol').jqGrid('GridUnload')
            jQuery("#Commanusercontrol").jqGrid({
                url: 'CommanUser_Control.aspx/BindControl',
                mtype: 'POST',
                datatype: 'json',
                postData: { getpremises: SelectPremises, getdate: txtDate },
                loadonce: true,
                serializeGridData: function (getData) {
                    return JSON.stringify(getData);
                },
                ajaxGridOptions: { contentType: "application/json" },
                colNames: ['Buyer Name', '', '', 'Style', '', 'Key Number', 'Bo Order Qty With Extra', 'Cutting Order Qty', 'Current Qty', 'Bal Qty'],
                colModel: [
                            { name: 'BuyerName', index: 'BuyerName', width: 80, stype: 'text', search: false, align: "left" },
                            { name: 'BuyerId', index: 'BuyerId', width: 80, stype: 'text', hidden: true, search: false, align: "center" },
                            { name: 'size_type', index: 'size_type', width: 80, stype: 'text', hidden: true, search: false, align: "center" },
                            { name: 'StyleNo', index: 'StyleNo', width: 50, editable: false, search: true, align: "left", searchoptions: { sopt: ['cn', 'nc', 'bw', 'bn', 'ew', 'en'] } },
                            { name: 'StyleName', index: 'StyleName', width: 50, editable: false, hidden: true, search: true, align: "left", },
                            { name: 'KeyNo', index: 'KEY_NUMBER', width: 80, editable: false, search: false, align: "right" },
                            { name: 'OrderQty', index: 'OrderQty', width: 80, align: "center", sortable: true, editable: false, search: false, align: "right" },
                            { name: 'RecQty', index: 'CuttingOrderQty', align: "center", width: 80, editable: false, search: false, align: "right" },
                            { name: 'CurrentQty', index: 'CurrentQty', align: "center", width: 80, editable: false, search: false, align: "left" },
                            {
                                name: 'BalQty', index: 'BalQty', align: "center", width: 80, editable: false, search: false, align: "right", formatter: function (cellValue, rowId, rowData) {
                                    return '<a style="text-decoration:underline"  onclick=window.open("../../Entry/Order/Production_Order_Style_Wise_Entry/ProductionOrderNew.aspx?edit=add&StyleID=' + rowData.StyleName + '&Date=' + txtDate + '&dep_id=' + getUrlVars()["dep_id"] + '&Dept=2&KeyNo=' + rowData.KeyNo + '&StyleName=' + rowData.StyleName + '&PrintId=0&PrintName=0&Buyer=' + rowData.BuyerId + '&Premises=' + SelectPremises + '&SizeType=' + rowData.size_type + '&colour=0&ColorId=0&ProcessName=CUTTING%20ORDER","popUpWindow","width=1310,height=800,left=30,top=15,scrollbars=yes,menubar=no"); return false;" >' + cellValue + '</a>';
                                    //return '<a style="text-decoration:underline"  onclick=window.open("../Entry/Main/BuyerOrder_consolidate.aspx?=' + rowData.BalQty + '","popUpWindow","height=650,width=1000,left=10,top=10,,scrollbars=yes,menubar=no"); return false;" >' + cellValue + '</a>';
                                },
                            },
                ],

                //Production_New/Entry/Order/Production_Order_Style_Wise_Entry/DefaultPopup.aspx?edit=add&StyleID=53714&Date=23-Dec-2015&dep_id=2&Dept=2&KeyNo=15-7277&StyleName=3M5286&PrintId=0&PrintName=0&Buyer=4572&Premises=GG225&SizeType=&colour=0&ColorId=0&ProcessName=CUTTING%20ORDER

                pager: "#CommonUserGridPagger",
                search: true,
                viewrecords: true,
                height: 500,
                width: 980,
                rowList: [10, 20, 40, 60, 80, 100],
                sortorder: 'desc',
                viewrecords: true,
                ignoreCase: true,
                multiSearch: true,
                gridview: true,
                editable: true,
                jsonReader: {
                    page: function (obj) { return 1; },
                    total: function (obj) { return 1; },
                    records: function (obj) { return obj.d.length; },
                    root: function (obj) { return obj.d; },
                    repeatitems: false,
                    id: "0",
                },         
            });

            jQuery("#Commanusercontrol").jqGrid('filterToolbar', { defaultSearch: 'cn', autosearch: true, reloadAfterSubmit: false, stringResult: true, searchOnEnter: false, });
            grid.jqGrid('navGrid', '#Commanusercontrol', {
                add: false,
                edit: false,
                del: false,
                search: true,
                refresh: true

            }, {}, {}, {}, { recreateFilter: true, overlay: true, multipleSearch: true, multipleGroup: true, searchoptions: { sopt: ['cn', 'nc', 'eq', 'ne', 'bw', 'bn', 'ew', 'en', 'nu', 'nn', 'in', 'ni'] } }
            );
        }
        function getUrlVars() {
            var vars = [], hash;
            var hashes = window.location.href.slice(window.location.href.indexOf('?') + 1).split('&');
            for (var i = 0; i < hashes.length; i++) {
                hash = hashes[i].split('=');
                vars.push(hash[0]);
                vars[hash[0]] = hash[1];
            }
            return vars;
        }

    </script>
    <script type="text/javascript">
        function printDiv1() {
            //var printContents = document.getElementById('section').innerHTML;
            //var originalContents = document.body.innerHTML;
            //document.body.innerHTML = printContents;
            //window.print();


            //document.body.innerHTML = originalContents;

        }

        function printDiv() {
            var printContent = document.getElementById("section");
            var windowUrl = 'about:blank';
            var num;
            var uniqueName = new Date();
            var windowName = 'Print' + uniqueName.getTime() + 'All';
            var printWindow = window.open(num, windowName, 'left=50,scroll=1, top=50,width=10000,height=500');

           

            printWindow.document.write(printContent.innerHTML);
            printWindow.document.close();
            printWindow.focus();
            printWindow.print();
            printWindow.close();
        }

    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <table>
        <tr>
            <td>
                <table>
                    <tr>
                        <td style="font-size: 14px; font-weight: bold">Premises :</td>
                        <td>
                            <select id="DDL_Premises" class="ddL_Css" name="DDL_Premises" disabled="disabled"></select>
                        </td>
                        <td style="font-size: 14px; font-weight: bold">Date :</td>
                        <td>
                            <input type="text" id="txtDate" class="Caltxtcss" />
                        </td>
                        <td>

                            <input type="button" id="btn_View" class="btncss" value="Detail" /></td>
                        <td>
                            <input type="button" id="btn_open" class="btncss" value="Edit" /></td>
                    </tr>
                </table>
            </td>
            <td>
                <div class="Rightdivhideshow">
                    <table id="hideshow">
                        <tr>
                            <td style="font-size: 14px; font-weight: bold">Style :</td>
                            <td>
                                <select id="DDL_Style" class="ddlcssDiv" name="DDL_Style">
                                    <option>--Select--</option>
                                </select>
                            </td>
                            <td style="font-size: 14px; font-weight: bold">Jobber :</td>
                            <td>
                                <select id="DDL_Jobber" class="ddlcssDiv">
                                </select></td>
                            <td style="font-size: 14px; font-weight: bold">Challan Number :</td>
                            <td>
                                <select id="DDL_Challano" class="ddlcssDiv">
                                    <option>-Select- </option>
                                </select>
                                <label id="lblholidays" class="lblcss"></label>

                            </td>
                            <td>

                                <img id="btnPrint" src="../../../images/printerImage.jpg" style="height: 25px; width: 25px;" class="myButtons" onclick="printDiv()" />
                            </td>
                        </tr>
                    </table>
                </div>
            </td>
        </tr>



        <tr>
            <td colspan="2">
                <div id="section" class="PrintArea">
                    <div id="prind" style="margin-top: 10px;" runat="server">
                        <table id="Commanusercontrol"></table>
                        <div id="CommonUserGridPagger"></div>
                    </div>
                    <div>
                    </div>
                </div>
            </td>
        </tr>
    </table>

</asp:Content>


