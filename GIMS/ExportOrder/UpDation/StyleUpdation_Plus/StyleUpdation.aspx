<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="ExportOrder_UpDation_StyleUpdationPlus_StyleUpdation" Codebehind="StyleUpdation.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src="../../../JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>
    <script src="../../../JS/BillPassing/BillPassing-9.9.js" type="text/javascript"></script>
    <script src="../../../JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="../../../JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <link href="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <link href="../../../css/BillPass/BillPassing.css" rel="stylesheet" />
    <link href="../../../JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />

    <style type="text/css">
        .auto-style1 {
            width: 114px;
        }

        .noclose .ui-dialog-titlebar-close {
            display: none;
        }

        #wait {
            text-align: center;
            display: none;
            width: 200px;
            height: 89px;
            border: 0px solid black;
            position: absolute;
            top: 50%;
            left: 50%;
            padding: 2px;
        }


        .ui-jqgrid .ui-jqgrid-htable th div {
            overflow: hidden;
            position: relative;
            height: 35px !important;
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div>
        <label id="HlblMatType" style="display: none"></label>
        <label id="HlblCompCode" style="display: none"></label>
        <label id="HlblCompanyName" style="display: none"></label>
        <label id="HlblLoginName" style="display: none"></label>
        <label id="HsoftUserName" style="display: none"></label>

        <div style="height: 10px;">
            <strong>
                <label id="LblMainHeading"></label>
            </strong>
        </div>

        <table style="width: 940px; margin-top: 10px;">
            <tr>
                <td class="auto-style1">
                    <label class="lblbilpass">Type</label>
                </td>
                <td>
                    <div id="dv_Type">
                    </div>
                </td>
                <td class="auto-style1">
                    <label class="lblbilpass">Requisition No</label>
                </td>
                <td>
                    <div id="dv_Requisition">
                    </div>
                </td>
                <td colspan="2" style="text-align: right">
                    <input type="button" id="btnsearch" class="btnbillpass" value="Search" />
                    <input type="button" id="btnnew" class="btnbillpass" value="New" />
                    <input type="button" id="BttnSave" class="btnbillpass" value="Save" />
                    <input type="button" id="btntagGrn" class="btnbillpass" value="TAG GRN" />
                </td>
            </tr>
        </table>
        <table style="width: 1000px; height: 300px; box-shadow: 1px 1px 5px #CCC; border-radius: 2px; border: 1px solid #CCC;">
            <tr>
                <td>
                    <table id="Grid1BillPassing"></table>
                    <div id="Grid1BillPassingPagging"></div>
                </td>
            </tr>
        </table>

    </div>

    <div id="SearchGrid" style="display: none">

        <table>
            <tr>
                <td>
                    <table id="tbl1">
                        <tr>

                            <td style="text-align: left; font-family: Calibri; font-size: 13px">
                                <input type="radio" id="RBSearchCriteria1" name="RBSearchCriteria" value="1" checked="checked" />Invoice No
                    <input type="radio" id="RBSearchCriteria2" name="RBSearchCriteria" value="2" />GRN No
                    <input type="radio" id="RBSearchCriteria3" name="RBSearchCriteria" value="3" />Challan No                     

                            </td>
                            <td style="text-align: left; padding-left: 8px;">
                                <input type="text" id="TxtSearchvalue" style="border: 1px solid #2E6E9E; font-family: Calibri; font-size: 12px" />
                            </td>

                            <td style="text-align: left; width: 0px">
                                <input type="button" id="BtnSearchCriteria" value="Search" class="btncssadd" />

                            </td>

                            <td>
                                <input id="btnadd" name="BtnView" type="button" value="View" class="btncssadd" style="margin-top: 0px" /></td>

                        </tr>


                    </table>
                </td>

            </tr>
            <tr>
                <td>
                    <table id="tbl2">

                        <tr>
                            <td style="text-align: left; font-family: Calibri; font-size: 13px">
                                <input type="radio" id="GridSearchCriteria1" name="GridSearchCriteria" value="1" checked="checked" />Invoice No
                                <input type="radio" id="GridSearchCriteria2" name="GridSearchCriteria" value="2" />GRN No
                                <input type="radio" id="GridSearchCriteria3" name="GridSearchCriteria" value="3" />Challan No                     

                            </td>
                            <td style="text-align: left; padding-left: 8px;">
                                <input type="text" id="TxtGridSearchvalue" style="border: 1px solid #2E6E9E; font-family: Calibri; font-size: 12px" />
                            </td>

                            <td style="text-align: left; width: 0px;">
                                <input type="button" id="BtnGridSearchCriteria" value="Search" class="btncssadd" />
                            </td>

                            <td>
                                <input id="BtnsearchGrid" name="BtnView" type="button" value="View" class="btncssadd" style="margin-top: 0px" /></td>
                        </tr>

                    </table>
                </td>


            </tr>
        </table>

        <table width="100%">
            <tr>
                <td colspan="4" align="right" width="100%"></td>
            </tr>
        </table>
        <table style="width: 900px;">
            <tr>
                <td>
                    <table id="Grid1SearchBlPass"></table>
                    <div id="Grid1Pagging"></div>
                </td>
            </tr>
        </table>
    </div>
    <div id="dialog" title="" style="display: none">
        Are you sure to Delete?
    </div>


    <div id="wait">
        <div style="height: 500px">
            <br />
            <br />
            <img src="/images/updateProgress.gif" />
            <br />
            Please Wait While Loading Data ...
        </div>
    </div>

</asp:Content>

