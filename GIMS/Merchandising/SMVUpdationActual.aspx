<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.Master" AutoEventWireup="true" Inherits="Merchandising_SMVUpdationActual" CodeFile="SMVUpdationActual.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">


<%--    <script src="../Backup%204/Bootstrap%20Modal/js/boot/JQuery.js"></script>
    <link href="../Backup%204/Bootstrap%20Modal/css/Boot/bootstrap.min.css" rel="stylesheet" />
    <script src="../Backup%204/Bootstrap%20Modal/js/boot/bootstrap.min.js"></script>--%>

    <script type="text/javascript">
        jq162 = jQuery.noConflict(true);
        // Code that uses other library's $ can follow here.
    </script>

    <script src="../JS/CommnUserControl/jquery-1.7.2.js"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />

    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>

    <script src="/JS/Budgeting_js/SMVActual-1.4.js" type="text/javascript"></script>



    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>




    <style type="text/css">
        .GrdTextN {
            width: 60%;
            border: 1px solid gray;
            text-align: right;
        }

        ._MainHead {
            font-family: Calibri;
            font-weight: bold;
            font-size: 16px;
        }

        .CHistory {
            height: 21px;
            width: 15px;
            vertical-align: middle;
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <input type="hidden" id="HCompCode" value="" />
    <input type="hidden" id="HUsername" value="" />
    <input type="hidden" id="HCompname" value="" />

    <div>
        <center>
            <table>
                <tr>
                    <td style="width: 649px;">
                        <span class="_MainHead">PRODUCTION COST ANALYSIS</span>
                    </td>
                    <td style="width: 240px;">
                        <div id="dvShipped">
                            <label>Ship. Date</label>
                            <input id="txtFrom" type="text" style="width: 80px;" />
                            <input id="txtTo" type="text" style="width: 80px;" />
                        </div>
                    </td>
                    <td align="right" style="font-weight: bold; width: 80px;">
                        <select id="ddlStatus" style="display: none;">
                            <option value="0">Unshipped</option>
                            <option value="1" selected="selected">Shipped</option>
                        </select>
                    </td>

                    <td align="right" style="width: 50px;" id="TDButton">
                        <input type="button" id="BtnView" value="View" class="btnNew" />
                        <input type="button" id="BtnLock" value="Lock" class="btnNew" style="display: none;" />
                        <%--<input type="button" id="export" value="export" class="btnNew" />--%>
                        <input type="button" id="Btnupdate" value="Update" class="btnNew" style="display: none;" />
                    </td>
                </tr>
                <tr>
                    <td colspan="4">
                        <br />
                    </td>
                </tr>
                <tr>
                    <td colspan="4">
                        <table id="GrdBudTable"></table>
                        <div id="GrdGrdTablepaging"></div>
                    </td>
                </tr>
            </table>
        </center>
    </div>

    <div id="dvHistoryPopup" style="display: none">
        <div id="dvHistoryReport">
        </div>
    </div>

    <div id="dvEmbPopup" style="display: none">
        <center>

            <table style="border: 1px solid gray">

                <tr>
                    <td colspan="2" align="right">
                        <input type="button" id="BtnUpdateEmb" value="Add" class="btnNew" />
                    </td>

                </tr>

                <tr style="background-color: #87ceeb;">
                    <td style="font-family: Calibri; font-size: 14px; font-weight: bold;">Accessory
                    </td>
                    <td style="font-family: Calibri; font-size: 14px; font-weight: bold; text-align: right; padding-right: 5px;">Rate

                    </td>
                </tr>

                <tr>
                    <td style="font-family: Calibri; font-size: 12px; font-weight: bold;">EMBROIDERY (MACHINE)
                    </td>
                    <td>
                        <input type="text" id="TxtEMBROIDERYMachine" class="GrdTextN" />
                    </td>
                </tr>
                <tr>
                    <td style="font-family: Calibri; font-size: 12px; font-weight: bold;">EMBROIDERY (HAND)
                    </td>
                    <td>
                        <input type="text" id="TxtEMBROIDERYHAND" class="GrdTextN" />
                    </td>
                </tr>
                <tr>
                    <td style="font-family: Calibri; font-size: 12px; font-weight: bold;">EMBROIDERY (COMPUTER)
                    </td>
                    <td>
                        <input type="text" id="TxtEMBROIDERYCOMPUTER" class="GrdTextN" />
                    </td>
                </tr>
            </table>
        </center>
    </div>

    <div id="DvConfirm" style="display: none">
        <label id="Lblmsg">Are you sure to update ? </label>
    </div>



</asp:Content>

