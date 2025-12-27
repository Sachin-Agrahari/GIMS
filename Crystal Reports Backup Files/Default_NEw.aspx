<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" Inherits="ExportOrder_Report_BuyerOrder_Report_DefaultNew" Codebehind="Default_NEw.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <script src="/JS/CommnUserControl/jquery-1.7.2.js"></script>
    <script src="/JS/BuyerOrder_report/BuyerOrder_Report_JS-3.6.js"></script>

    <link href="/JS/jqwidgets/styles/jqx.base.css" rel="stylesheet" />
    <script type="text/javascript" src="/JS/jqwidgets/jqxcore.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxdata.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxbuttons.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxscrollbar.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxlistbox.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxcombobox.js"></script>
    <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/Merge.js"></script>

    <link href="/css/jquery.dataTables.min.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery.dataTables.min.js" type="text/javascript"></script>

    <link href="/JS/CommnUserControl/igCombo/infragistics.theme_New.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/igCombo/infragistics_New.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/igCombo/modernizr-2.8.3.js"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.core.js"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.lob.js"></script>


    <style type="text/css">
        .Date {
            width: 150px;
            height: 22px;
            font-family: Calibri;
            border: 1px solid #d5cccc;
            border-radius: 5px;
            padding-left: 2px;
        }

        .FLash {
            background-color: #77b5cf;
            width: 790px;
            border-radius: 5px;
            height: 200px;
            z-index: 105;
            position: absolute;
            left: 10%;
            right: 20%;
            top: 22%;
            border: 1px solid red;
            padding: 20px;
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
            z-index: 1005;
        }

        [tooltip]:before {
            /* needed - do not touch */
            content: attr(tooltip);
            position: absolute;
            opacity: 0;
            /* customizable */
            transition: all 0.15s ease;
            padding: 10px;
            color: #333;
            border-radius: 10px;
            box-shadow: 2px 2px 1px silver;
        }

        [tooltip]:hover:before {
            /* needed - do not touch */
            opacity: 1;
            /* customizable */
            background: #ff6a00;
            margin-top: -45px;
            margin-left: 20px;
        }

        [tooltip]:not([tooltip-persistent]):before {
            pointer-events: none;
        }
    </style>



</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <input type="hidden" id="HCompcode" value="" />

    <div class="row">
        <div class="col-md-2 left_col" style="min-height: 700px; max-height: 700px; overflow-y: auto;">
            <div class="x_panel">
                <div class="x_title">
                    <h2><i class="fa fa-bars"></i>Fillter</h2>
                    <ul class="nav navbar-right panel_toolbox">
                        <li><a class="collapse-link"><i class="fa fa-chevron-up"></i></a>
                        </li>
                        <li class="dropdown">
                            <a href="#" class="dropdown-toggle" data-toggle="dropdown" role="button" aria-expanded="false"><i class="fa fa-wrench"></i></a>
                            <div class="dropdown-menu" aria-labelledby="dropdownMenuButton">
                                <a class="dropdown-item" href="#">Settings 1</a>
                                <a class="dropdown-item" href="#">Settings 2</a>
                            </div>
                        </li>
                        <li><a class="close-link"><i class="fa fa-close"></i></a>
                        </li>
                        <span tooltip="Execute with new Filter...">
                            <input type="button" id="BtnExecute" class="btn btn-info btn-sm" value="Execute" />
                        </span>

                    </ul>
                    <div class="clearfix"></div>
                </div>
                <div class="x_content">
                    <div class="row field item form-group">
                        <div class="col-md-12">

                            <div id="DvReportType"></div>
                        </div>
                    </div>
                    <div class="row field item form-group">
                        <div class="col-md-12">
                            <div id="DvGroupDate"></div>
                        </div>
                    </div>
                    <div class="row field item form-group">
                        <div class="col-md-12">
                            <div id="DvReportGroup"></div>
                        </div>
                    </div>
                    <div class="row field item form-group">
                        <div class="col-md-12">
                            <div id="DvStatus"></div>
                        </div>
                    </div>
                    <div class="row field item form-group">
                        <div class="col-md-12">
                            <input type="text" id="TxtFromDate" class="Date" placeholder="From Date.." />
                        </div>
                    </div>
                    <div class="row field item form-group">
                        <div class="col-md-12">
                            <input type="text" id="TxtToDate" class="Date" placeholder="To Date.." />
                        </div>
                    </div>
                    <div class="row field item form-group">
                        <div class="col-md-12">
                            <div id="DvSegment"></div>
                        </div>
                    </div>
                    <div class="row field item form-group">
                        <div class="col-md-12">
                            <div id="DvDelDateType"></div>
                        </div>
                    </div>
                    <div class="row field item form-group" style="display: none;">
                        <div class="col-md-12">
                            <span tooltip="Show advance Filter..." id="SpnAdvan">
                                <input type="button" id="BtnAdvanceFilter" class="btnNew" value="Advance Filter" title="Required more Filter" style="width: 95px;" />
                            </span>
                        </div>
                    </div>

                    <div class="x_title">
                    </div>
                    <div class="row field item form-group">
                        <div class="col-md-12">
                            <div id="DvPremises"></div>
                        </div>
                    </div>

                    <div class="row field item form-group">
                        <div class="col-md-12">
                            <div id="DvBuyer"></div>
                        </div>
                    </div>

                    <div class="row field item form-group">
                        <div class="col-md-12">
                            <div id="DvBrand"></div>
                        </div>
                    </div>

                    <div class="row field item form-group">
                        <div class="col-md-12">
                            <div id="DvDivision"></div>
                        </div>
                    </div>

                    <div class="row field item form-group">
                        <div class="col-md-12">
                            <div id="DvSeason"></div>
                        </div>
                    </div>

                    <div class="row field item form-group">
                        <div class="col-md-12">
                            <div id="DvSMerchandiser"></div>
                        </div>
                    </div>

                    <div class="row field item form-group">
                        <div class="col-md-12">
                            <div id="DvProdMerchandiser"></div>
                        </div>
                    </div>


                    <div id="TrDetailGrouping" style="display: none">

                        <div class="x_title">
                            Grouped By
                        </div>

                        <label style="font-size: 11px;">
                            <input type="checkbox" id="ChkGroupBuyer" name="GroupName" value="Alias" />
                            Buyer</label>
                        <br />
                        <label style="font-size: 11px;">
                            <input type="checkbox" id="ChkGroupPoNo" name="GroupName" value="Ponumber" />
                            PO#</label>
                        <br />
                        <label style="font-size: 11px;">
                            <input type="checkbox" id="ChkGroupPrintColour" name="GroupName" value="PrintColour" />Print/Colour
                        </label>
                        <br />
                        <label style="font-size: 11px;">
                            <input type="checkbox" id="ChkGroupFabricType" name="GroupName" value="PurchaseType" />Fabric Type
                        </label>

                    </div>

                    <div id="TrWithData">

                        <div class="x_title">
                            Report With
                        </div>

                        <label style="float: left; font-size: 11px;">
                            <input type="radio" id="ChkWithValueRate" name="WithData" value="0" checked="checked" />
                            Without Value</label>
                        <label style="font-size: 11px;">
                            <input type="radio" id="ChkValue" name="WithData" value="1" />
                            With Value
                        </label>

                        <div style="display: none; font-size: 11px;" id="fld_value">
                            <label style="font-size: 11px;">
                                <input type="checkbox" id="ChkWithValue" checked name="WithDataVaue" value="1" />
                                USD</label>
                            <label style="font-size: 11px;">
                                <input type="checkbox" id="ChkWithINRValue" name="WithDataVaue" value="2" />
                                INR</label>
                        </div>

                        <label style="font-size: 11px;">
                            <input type="checkbox" id="ChkQC_Qty" name="QC_Qty" value="1" />
                            With QC Qty</label>

                        <br />
                        <label style="font-size: 11px;">
                            <input type="checkbox" id="ChkPremisesWiseReport" name="PremisesWiseReport" value="1" />
                            Premises Wise Report</label>
                        <br />
                        <label style="font-size: 11px;">
                            <input type="checkbox" id="ChkPremisesConsolidate" name="PremisesConsolidate" value="1" />
                            Premises Consolidate Report</label>

                    </div>


                    <div id="DvAdvanceFilter" class="FLash" style="display: none">

                        <img src="../../../images/Cancel.gif" style="float: right; margin-top: -27px; margin-left: 800px; position: absolute;" id="ImgClose" title="Close Advance ..." />
                        <label style="position: absolute; margin-top: -17px; margin-left: 760px; color: #4d4536; font-family: Calibri; font-weight: bold">
                            Hide<input type="checkbox" id="ChkHideonAdvFilter" checked="checked" />
                        </label>

                        <table>
                            <tr>
                                <td></td>
                                <td></td>
                                <td></td>
                                <td></td>
                                <td></td>
                                <td></td>
                            </tr>
                            <tr>
                                <td></td>
                                <td></td>
                                <td></td>
                                <td></td>
                                <td></td>
                                <td></td>
                            </tr>




                        </table>

                    </div>

                    <div class="clearfix"></div>
                </div>
            </div>
        </div>

        <div class="right_col col-md-10" role="main" style="min-height: 700px;">

            <div class="x_panel" style="min-height: 700px;">
                <div class="x_title">
                    <h2><i class="fa fa-bars"></i>Buyer Order Report</h2>


                   

                    <ul class="nav navbar-right panel_toolbox">
                        <li><a class="collapse-link"><i class="fa fa-chevron-up"></i></a>
                        </li>
                        <li class="dropdown">
                            <a href="#" class="dropdown-toggle" data-toggle="dropdown" role="button" aria-expanded="false"><i class="fa fa-wrench"></i></a>
                            <div class="dropdown-menu" aria-labelledby="dropdownMenuButton">
                                <a class="dropdown-item" href="#">Settings 1</a>
                                <a class="dropdown-item" href="#">Settings 2</a>
                            </div>
                        </li>
                        <li><a class="close-link"><i class="fa fa-close"></i></a>
                        </li>


                        <span tooltip="Export Report into Excel...">
                            <input type="button" id="BtnExport" class="btn btn-info btn-sm" value="Export" style="width: 60px;" />
                        </span>
                        <span tooltip="Print Report...">
                            <input type="button" id="BtnPrintCrystal" class="btn btn-info btn-sm" value="Print" style="width: 50px;" title="Print Report.." />
                        </span>
                        <span tooltip="Print Report..." style="display: none">
                            <input type="button" id="BtnPrint" class="btn btn-info btn-sm" value="Preview" title="Print Report.." style="width: 80px;" />
                        </span>
                    </ul>
                    <div class="clearfix"></div>
                </div>
                <div class="x_content">

                    <table style="width: 100%; max-width: 1200px;">
                        <tr>
                            <td style="width: 100px;"></td>
                            <td style="width: 100px;" id="TDShow1"></td>

                            <td style="width: 100px;" id="TDShow2"></td>

                            <td style="width: 105px;"></td>

                            <td style="width: 75px;"></td>
                            <td style="width: 75px;"></td>
                            <td style="width: 110px;"></td>
                            <td style="width: 105px;"></td>

                            <td style="width: 110px;"></td>
                            <td id="TDHide1" style="display: none; width: 100px"></td>
                            <td id="TDHide2" style="display: none; width: 100px"></td>
                            <td style="width: 350px; text-align: right; padding-right: 20px;">
                                <div>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="10">

                                <div id="DvReport"></div>
                                <div id="DvReportPrint" style="display: none"></div>
                            </td>
                        </tr>

                    </table>

                    <div class="clearfix"></div>

                </div>


            </div>


        </div>
    </div>


    <div id="dvHistoryPopup">
        <div id="dvHistoryReport">
        </div>
    </div>
    <div id="wait">
        <div>
            <br />
            <br />

            <img src='/images/updateProgress.gif' alt="Wait" />
            <br />
            Please wait a moment..     
        </div>
    </div>
    <div id="DvReportTypeSelecor" style="display: none">
        <table style="font-family: Calibri; font-size: 12px;">
            <tr>
                <td>
                    <fieldset>
                        <legend>Print Type</legend>

                        <label>
                            <input type="radio" id="ChkStyleWise" name="ReportTypeSelector" value="0" checked="checked" />
                            Style Wise
                        </label>
                        <label>
                            <input type="radio" id="ChkPOWise" name="ReportTypeSelector" value="1" />
                            Po Wise</label>
                        <label>
                            <input type="radio" id="ChkPrintColour" name="ReportTypeSelector" value="2" />
                            Print + Colour Wise</label>
                    </fieldset>

                </td>
            </tr>
        </table>

    </div>
</asp:Content>

