<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.Master" AutoEventWireup="true" Inherits="TNA_TNA_MerchantStatus" Codebehind="TNA_MerchantStatus.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <link rel="stylesheet" href="/JS/jqwidgets/styles/jqx.base.css" type="text/css" />
    <script type="text/javascript" src="/JS/jqwidgets/jqxcore.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxdata.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxbuttons.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxscrollbar.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxlistbox.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxcombobox.js"></script>

    <script src="../JS/TNA_MerchantStatus/TNA_MerchantStatus-0.1.js"></script>
    
    <script src="../JS/CommnUserControl/jspdf.debug.js"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <link href="../../../../JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="../../../../JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="../../../../JS/CommnUserControl/igCombo/modernizr-2.8.3.js"></script>
    <script src="../../../../JS/CommnUserControl/igCombo/infragistics.core.js"></script>
    <script src="../../../../JS/CommnUserControl/igCombo/infragistics.lob.js"></script>

    <link href="/css/jquery.dataTables.min.css" rel="stylesheet" />

    <script src="/JS/CommnUserControl/jquery.dataTables.min.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.dataTables.rowGrouping.js" type="text/javascript"></script>

    <style>
        table.dataTable tbody td {
            word-break: break-word;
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

        .ui-igcombo-list {
            max-height: 300px !important;
        }

        .Heading {
            font-family: Calibri;
            font-size: 12px;
            font-weight: bold;
            padding-left: 5px;
        }

        .txtDate {
            font-family: Calibri;
            font-size: 14px;
            border: 1px solid #dfeffc;
            width: 136px;
            height: 23px;
            text-align: center;
            border-radius: 2px;
        }
    </style>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    
    <input type="hidden" id="HCompcode" value="0" />
    <table style="width: 1150px;">
        <tr>
            <td>
                <table style="width: 100%;">
                    <tr>
                        <td>
                            <table style="width: 100%;">
                                <tr>
                                    <td>
                                        <input id="ddl_Status" type="text" />
                                    </td>
                                    <td>
                                       <input id="ddl_Type" type="text" />
                                    </td>
                                    <td>Ex-Factory Date
                                        <input id="ChkData" type="checkbox" />
                                    </td>
                                    <td>
                                        <input type="text" id="txtFromDate"/>
                                    </td>
                                    <td>TO</td>
                                    <td>
                                        <input type="text" id="txtToDate"/>
                                    </td>
                                    <td></td>
                                    <td>
                                        
                                    </td>
                                </tr>
                                <tr>                                   
                                    <td>Buyer</td>
                                    <td>
                                        <input type="text" id="ddl_Buyer"/>
                                    </td>
                                    <td>Brand</td>
                                    <td>
                                        <input type="text" id="ddl_Brand"/>
                                    </td>
                                    <td>Style</td>
                                    <td>
                                        <input type="text" id="ddl_Style"/>
                                    </td>
                                    <td>Prod. Premises</td>
                                    <td>
                                        <input type="text" id="ddl_ProdPremises"/>
                                    </td>
                                </tr>                              
                            </table>
                        </td>
                        <td id="Td4" colspan="4">
                            <input type="button" id="BtnAdvancefilter" value="Advance Filter" class="btnNew" style="width: 90px; float: right;" />
                            <input type="button" id="BtnExport" class="btnNew" value="Export" style="float: right;" />
                            <input type="button" id="BtnPrint" class="btnNew" value="Print" style="float: right;" />
                            <input type="button" id="BtnShow" class="btnNew" value="Show" style="float: right;" />
                        </td>
                    </tr>
                </table>
            
              
            </td>
        </tr>
        <tr>
            <td>
                <iframe id="iframe" style="height: 600px; min-width: 850px; max-width: 1200px; width: 100%;"></iframe>

                <div style="height: 500px; min-width: 850px; max-width: 1200px; width: 100%; overflow-x: scroll;">
                    <div id="dv_Report">
                    </div>
                    <div id="dv_ReportPrint" style="display: none;">
                    </div>
                </div>
            </td>
        </tr>
    </table>


    <div id="wait">
        <div>
            <br />
            <br />

            <img src='/images/updateProgress.gif' alt="Wait" />
            <br />
            Please Wait While Loading Data ...
        </div>
    </div>
</asp:Content>

