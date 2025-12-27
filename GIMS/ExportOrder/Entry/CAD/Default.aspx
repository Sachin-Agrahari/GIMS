<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="ExportOrder_Entry_Cad_Default" Codebehind="Default.aspx.cs" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

    <asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
        <link href="../../../windowfiles/dhtmlwindow.css" rel="stylesheet" />
    <script src="../../../windowfiles/dhtmlwindow.js" type="text/javascript"></script>   
    <script src="../../../JS/jquery-1.4.2.min.js" type="text/javascript"></script>

            <script src="../../../JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="../../../JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <link href="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>

<%--    <link href="../../../css/Budgeting_Css/Budgeting_css.css" rel="stylesheet" />--%>

    <link href="../../../JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />


    <style type="text/css">
        .btnCss {
            font-family: Arial;
            font-weight: bold;
            color: #FFFFFF;
            text-align: center;
            width: 120px;
            height: 30px;
            cursor: pointer;
            background: url(../../../images/btn1.png) 0px 0px no-repeat;
        }
        .btn {
            font: bold 11px Arial, Helvetica, sans-serif;
            color: #FFFFFF;
            text-align: center;
            width: 90px;
            height: 30px;
            cursor: pointer;
            background: url(../../../images/btn1.png);
        }
         .btnNew {
            font: bold 11px Arial, Helvetica, sans-serif;
            color: #FFFFFF;
            text-align: center;
            width: 90px;
            height: 30px;
            cursor: pointer;
            background: url(../../../images/btn1.png);
            margin-left: -96px;
        }
        .labelstyle {
            font-size: 15px;
            font-weight: bold;
            font-family: Calibri;
            padding-left: 5px;
        }
        .selectB {
            width: 200px;
            height: 29px;
            border-radius: 3px;
            border: 1px solid #CCC;
            font-weight: 200;
            font-size: 13px;
            font-family: Verdana;
            box-shadow: 1px 1px 5px #CCC;
        }
        .selectY {
            width: 100px;
            height: 29px;
            border-radius: 3px;
            border: 1px solid #CCC;
            font-weight: 200;
            font-size: 13px;
            font-family: Verdana;
            box-shadow: 1px 1px 5px #CCC;
        }
        /*.selectS {
            width: 150px;
            height: 29px;
            border-radius: 3px;
            border: 1px solid #CCC;
            font-weight: 200;
            font-size: 13px;
            font-family: Verdana;
            box-shadow: 1px 1px 5px #CCC;
        }*/
        .qty {
            text-align: right;
            padding-right: 15px;
        }
        .header {
            font-weight: bold;
        }
        .TblGrid {         
            margin-top: -55px;
        }
        #dataGrid {
        }
        #pagingGrid {
        }
        .select-editable {
            position: relative;
            border-radius: 3px;
            background-color: white;
            border: solid grey 1px;
            width: 120px;
            height: 25px;
            font-weight: 200;
            box-shadow: 1px 1px 5px #CCC;
        }
            .select-editable select { position:absolute; top:0px; left:0px; font-size:14px;   border: 1px solid #CCC; width:120px; margin:0; }
            .select-editable input {
                position: absolute;
                top: 0px;
                left: 0px;
                width: 100px;
                padding: 1px;
                font-size: 12px;
                border: none;
                visibility: visible;
            }
                .select-editable select:focus, .select-editable input:focus { outline: none;
                }
                 .selectS{
            position: relative;
            border-radius: 3px;
            background-color: white;
            border: solid grey 1px;
            width: 120px;
            height: 25px;
            font-weight: 200;
            box-shadow: 1px 1px 5px #CCC;
        }
            .selectS select { position:absolute; top:0px; left:0px; font-size:14px;   border: 1px solid #CCC; width:120px; margin:0; }
            .selectS input {
                position:absolute;
                top: 0px;
                left: 0px;
                width: 100px;
                padding: 1px;
                font-size: 12px;
                border: none;
            }
                .selectS select:focus, .select-editable input:focus { outline: none;
                }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script src="../../JS/jquery-1.4.2.min.js" type="text/javascript"></script>
    <script type="text/javascript">
        function BindYear() {
            var currentyear = new Date().getFullYear();
            for (year = currentyear; year >= 2011; year--) {
                $('#ddl_Year')
                     .append($("<option></option>")
                     .attr("value", (year - 2000))
                     .text(year));
            }
        }
        function PremiseTable(valueSelected) {
            $('#ddl_BuyerSearch').find('option').remove();
            $.ajax(
            {
                type: "GET",
                url: "Default.aspx/BindDatatable",
                contentType: "application/json; charset=utf-8",
                data: { Year: valueSelected },
                dataType: "json",
                success: function (response) {
                    var dtData = [];
                    $.each(response.d, function () {
                        $('#ddl_BuyerSearch')
                             .append($("<option></option>")
                             .attr("value", this.Id)
                             .text(this.Buyer_Name));
                    });
                    var YearSelected = $('#ddl_Year').find("option:selected");
                    var BuyerSelected = $('#ddl_BuyerSearch').find("option:selected");
                    StyleTable(YearSelected.val(), BuyerSelected.val());
                    BindGrid(YearSelected.val(), BuyerSelected.text(), "", "");
                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg); //errorMessage is id of the div
                }
            }
          );
        }
        $(document).ready(function () {
            BindYear();
            var currentyear = (new Date().getFullYear()) - 2000;
            PremiseTable(currentyear);
            $('#ddl_Year').change(function () {
                var optionSelected = $(this).find("option:selected");
                var valueSelected = optionSelected.val();
                PremiseTable(valueSelected);
                $('#ddl_Keynumber').find('option').remove();
                $('#txtKey').val("");
            });
            $('#ddl_BuyerSearch').change(function () {
                var optionSelected = $(this).find("option:selected");
                var valueSelected = optionSelected.val();
                var YearSelected = $('#ddl_Year').find("option:selected");
                StyleTable(YearSelected.val(), valueSelected);
                $('#ddl_Keynumber').find('option').remove();
                $('#txtstyle').val("");
                $('#txtKey').val("");
            });
            $('#ddl_Style').change(function () {
                var optionSelected = $(this).find("option:selected");
                var valueSelected = optionSelected.val();
                var YearSelected = $('#ddl_Year').find("option:selected");
                var BuyerSelected = $('#ddl_BuyerSearch').find("option:selected");
                Keytable(YearSelected.val(), BuyerSelected.val(), valueSelected);
               // $('#txtstyle').val()= valueSelected.text;
                // $('#txtstyle').attr('selectedIndex', 1) = valueSelected;
                $('#txtstyle').val(optionSelected.text());
                $('#txtKey').val("");
            });
         
            $('#btnNew').click(function () {
                var YearSelect = $('#ddl_Year').find("option:selected");
                var BuyerSeelct = $('#ddl_BuyerSearch').find("option:selected");
               // var StyleSelect = $('#ddl_Style').find("option:selected");               
                var txtkeynum = $('#txtKey').val();
                BindGrid(YearSelect.val(), BuyerSeelct.text(),$('#txtstyle').val().trim(), txtkeynum.trim())
            });

            $("#txtstyle").keyup(function (e) {
                if (e.keyCode == 13) {
                    var YearSelect = $('#ddl_Year').find("option:selected");
                    var BuyerSeelct = $('#ddl_BuyerSearch').find("option:selected");          
                    var txtkeynum = $('#txtKey').val();
                    BindGrid(YearSelect.val(), BuyerSeelct.text(), $('#txtstyle').val().trim(), txtkeynum.trim())
                }
            });

            $("#txtKey").keyup(function (e) {
                if (e.keyCode == 13) {
                    var YearSelect = $('#ddl_Year').find("option:selected");
                    var BuyerSeelct = $('#ddl_BuyerSearch').find("option:selected");
                    var txtkeynum = $('#txtKey').val();
                    BindGrid(YearSelect.val(), BuyerSeelct.text(), $('#txtstyle').val().trim(), txtkeynum.trim())
                }
            });
        });
        function StyleTable(YearSelected, valueSelected) {
            $('#ddl_Style').find('option').remove();
            $.ajax(
            {
                type: "GET",
                url: "Default.aspx/BindDataStyle",
                contentType: "application/json; charset=utf-8",
                data: { Year: YearSelected, Buyer: valueSelected },
                dataType: "json",
                success: function (response) {
                    var dtData = [];
                    $.each(response.d, function () {
                        $('#ddl_Style')
                             .append($("<option></option>").attr("value", this.Id).text(this.Style));
                    });
                    //$('#ddl_Style').attr('selectedIndex', 1);
                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg); //errorMessage is id of the div
                }
            }
          );
        }
        function Keytable(YearSelected, BuyerSelected, valueSelected) {
            $('#ddl_Keynumber').find('option').remove();
            $.ajax(
            {
                type: "GET",
                url: "Default.aspx/bindKeynum",
                contentType: "application/json; charset=utf-8",
                data: { Year: YearSelected, Buyer: BuyerSelected, Style: valueSelected },
                dataType: "json",
                success: function (response) {
                    var dtData = [];
                    $.each(response.d, function () {
                        $('#ddl_Keynumber').append($("<option></option>").attr("value", this.Keynumber).text(this.Keynumber));
                    });                  
                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg); //errorMessage is id of the div
                }
            }
          );
        }


        function BindGrid(YearSelect, BuyerSeelct, StyleSelect, KeynumberSelect) {
            $('#dataGrid').jqGrid('GridUnload')
            $("#dataGrid").jqGrid({
                url: 'Default.aspx/GetJgird',
                mtype: 'POST',
                datatype: 'json',
                loadonce: true,
                serializeGridData: function (getData) {
                    return JSON.stringify(getData);
                },
                ajaxGridOptions: { contentType: "application/json" },
                postData: { Year: YearSelect, Buyer: BuyerSeelct, Style: StyleSelect, Keynumber: KeynumberSelect },
                colNames: ['Buyer', 'Style', 'Brand', 'Key Number','Order Date', 'Order Qty', 'Cut Qty', 'UnShipped Qty', 'Shipped Qty', '', ],
                colModel: [
                                { name: 'BuyerName', index: 'Buyer', width: 80, align: 'left', },
                                { name: 'STYLENO', index: 'STYLENO', width: 80, align: 'left' },
                                { name: 'brand', index: 'brand', width: 80, align: 'left' },                                
                                { name: 'KEY_NUMBER', index: 'KEY_NUMBER', width: 80, align: 'center' },
                                { name: 'ORDER_DATE', index: 'ORDER_DATE', width: 80, align: 'center' },
                                { name: 'ORderQty', index: 'ORderQty', width: 80, align: 'right' },
                                { name: 'CutQty', index: 'CutQty', width: 80, align: 'right' },
                                { name: 'UnShippedQty', index: 'UnShippedQty', width: 80, align: 'right' },
                                { name: 'ShippedQty', index: 'ShippedQty', width: 80, align: 'right' },
                                //{
                                //    name: 'CAD',text:"CAD", index: 'CAD', width: 80, formatter: linkFormatter, sortable: false, align: 'center'                                   
                                   
                                //},

         
                                {
                                        name: 'CAD', index: 'CAD', width: 80, align: "center", cellattr: function (rowId,  rowData) {
                                        return 'title="' + rowData.KEY_NUMBER + '"';
                                    }, sortable: false,
                                    formatter: function (cellValue, rowId, rowData) {
                                        return ' <a  onclick=window.open("CAD_Marker.aspx?Key_Number=' + rowData.KEY_NUMBER + '","popUpWindow","height=650,width=1000,left=200,top=150,scrollbars=yes,menubar=no"); return false;" > <u>CAD</u> </a>';
                                    }
                                }
                ],
                pager: '#pagingGrid',
                rowNum:100,
                sortname: 'BuyerName',
                height: 350,
                width: 1000,
                rowList: [100,200, 500, 1000,2000,10000],
                sortorder: 'desc',
                viewrecords: true,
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
            //function linkFormatter(cellValue, options, rowdata, action) {

            //    var url = "CAD_Marker.aspx?Key_Number=" + rowdata.KEY_NUMBER + "";
                
            // //   var s = "window.open('" + url + "', 'POPopup', 'width=860,height=500,left=200,top=150,resizable=no,dialog=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";
            //    alert(url);

            //  //  <a href="#" onClick="window.open('http://www.yahoo.com', '_blank')">test</a>

            //    return "<a href='#' onClick='window.open('"+ url +"', '_blank''>CAD</a>";
            //   // return "<input onclick='func('we')' type='button'/>";
            //   // return "<a href='" + s + "'>CAD</a>";
               
            //}
        }

       

        function func(key) {
            alert(key);
            //window.open(url, POPopup, width = 860, height = 500, left = 200, top = 150, resizable = no, dialog = yes, status = no, toolbar = no, menubar = no, location = no, scrollbars = 1);
        }

        function stopRKey(evt) {
            var evt = (evt) ? evt : ((event) ? event : null);
            var node = (evt.target) ? evt.target : ((evt.srcElement) ? evt.srcElement : null);
            if ((evt.keyCode == 13) && (node.type == "text")) { return false; }
        }

        document.onkeypress = stopRKey;

    </script>
    <div style="width: 100%; height: 100%">
      
        <table>
            <tr>
                 <td align="left" style="height: 30px; font-family: Calibri; font-size: 20px; font-weight: bold" colspan="12">CAD Marker</td>   
                <td> &nbsp;</td>
            </tr>
            <tr>
                <td colspan="12">
                     <hr />
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="lbl_Year" runat="server" Text="Year" CssClass="labelstyle"></asp:Label></td>
                <td>:</td>
                <td>
                    <select class="selectY" id="ddl_Year"></select>
                </td>
                <td>
                    <asp:Label ID="Label1" runat="server" Text="Buyer" CssClass="labelstyle"></asp:Label>
                </td>
                <td>:</td>
                <td>
                    <select class="selectB" id="ddl_BuyerSearch"></select>
                </td>
                <td>
                    <asp:Label ID="Label2" runat="server" Text="Style" CssClass="labelstyle"></asp:Label></td>
                <td>:</td>
                <td >
                    <div class="selectS">
                    <select class="selectS" id="ddl_Style" ></select>
                    <input type="text" id="txtstyle" style="height:25px" autocomplete="off" />
                        </div>
                </td>
                <td>
                    <asp:Label ID="lbl_KeyNumber" runat="server" Text="Key Number" CssClass="labelstyle"></asp:Label><asp:Label ID="lblmainkeyno" runat="server" Visible="false"></asp:Label>
                </td>

                <td>
                    <div class="select-editable">
                        <select class="select-editable" id="ddl_Keynumber" onchange="this.nextElementSibling.value=this.value">
                        <%--    <option value="">--select--</option>--%>
                        </select>
                        <input type="text" id="txtKey"  value="" style="height:25px" autocomplete="off"   />
                    </div>
                </td>
                <td align="right">
                    <input type="button" id="btnNew" class="btn" value="Execute" />&nbsp;</td>
            </tr>
                  <tr>
                <td colspan="12">
                     <hr />
                </td>
            </tr>
                  <tr>
                <td colspan="12" class="TblGrid">

                      <table id="dataGrid"></table>
                    <div id="pagingGrid"></div>
                </td>
            </tr>
        </table>
       
    </div>
    <%--    <link type="text/css" href="css/CssGrid/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <link type="text/css" href="css/CssGrid/ui.jqgrid.css" rel="stylesheet" />--%>
   <%-- <link type="text/css" href="http://jqueryrock.googlecode.com/svn/trunk/css/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <link type="text/css" href="http://jqueryrock.googlecode.com/svn/trunk/jqgrid/css/ui.jqgrid.css" rel="stylesheet" />
    <script src="http://jqueryrock.googlecode.com/svn/trunk/jqgrid/js/grid.locale-en.js" type="text/javascript"></script>
    <script src="http://jqueryrock.googlecode.com/svn/trunk/jqgrid/js/jquery.jqGrid.min.js" type="text/javascript"></script>--%>

    
</asp:Content>

