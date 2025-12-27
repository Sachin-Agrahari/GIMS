<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="ExportOrder_UpDation_IncentiveReport_StyleInsentive" Codebehind="StyleInsentive.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <link href="/JS/CommnUserControl/MultiheaderGrid1.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/MultiheaderGrid2.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>
    <script src="/JS/StyleInsentive/StyleInsentive-3.7.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/grid.locale-en.js"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.src.js"></script>
    <style type="text/css">

        .BDropDown {
            font-family: Calibri;
            font-size: 14px;
            resize: none;
            height: 28px;
            width: 80px;
        }

        .BBDropDown {
            font-family: Calibri;
            font-size: 14px;
            resize: none;
            height: 28px;
            width: 215px;
        }

        .SDropDown {
            font-family: Calibri;
            font-size: 13px;
            resize: none;
            height: 22px;
            width: 40px;
        }

        .TextBox {
            font-family: Calibri;
            font-size: 13px;
            resize: none;
            height: 22px;
            width: 80px;
        }

        .Hide {
            display: none;
        }

        .Show {
            display: normal;
        }

        .ButtonNormal {
            background: #3498db;
            background-image: -webkit-linear-gradient(top, #3498db, #2980b9);
            background-image: -moz-linear-gradient(top, #3498db, #2980b9);
            background-image: -ms-linear-gradient(top, #3498db, #2980b9);
            background-image: -o-linear-gradient(top, #3498db, #2980b9);
            background-image: linear-gradient(to bottom, #3498db, #2980b9);
            -webkit-border-radius: 5;
            -moz-border-radius: 5;
            border-radius: 3px;
            font-family: Arial;
            color: #ffffff;
            font-size: 12px;
            padding: 5px 5px 2px 9px;
            text-decoration: none;
            width: 95px;
            height: 35px;
        }

        .ButtonChange {
            background-color: red;
            width: 95px;
            height: 35px;
        }

        #menu, #menu ul {
            margin: 0;
            padding: 0;
            list-style: none;
        }

        #menu {
            width: 100%;
            /*border: 1px solid #222;*/
            background-color: #7AAFDA;
            -moz-border-radius: 4px;
            -webkit-border-radius: 4px;
            border-radius: 4px;
        }

            #menu:before,
            #menu:after {
                content: "";
                display: table;
            }

            #menu:after {
                clear: both;
            }

        #menu {
            zoom: 1;
        }

            #menu li {
                float: left;
                position: relative;
                height: 25px;
            }

            #menu a {
                float: left;
                padding: 6px 24px;
                color: white;
                text-transform: uppercase;
                font: bold 11px Arial,Helvetica;
                text-decoration: none;
                text-shadow: 0px 1px 0px #000;
            }

        }

        #menu li:hover > a {
            /*color: #fafafa;*/
        }

        #menu li a:hover { /* IE6 only */
            color: #fafafa;
        }

        #menu ul {
            margin: 20px 0 0 0;
            _margin: 0; /*IE6 only*/
            opacity: 0;
            visibility: hidden;
            position: absolute;
            top: 28px;
            left: 0;
            z-index: 1;
            background: #7AAFDA;
            background: -moz-linear-gradient(#7AAFDA, #7AAFDA);
            background-image: -webkit-gradient(linear, left top, left bottom, from(#7AAFDA), to(#7AAFDA));
            background: -webkit-linear-gradient(#7AAFDA, #7AAFDA);
            background: -o-linear-gradient(#7AAFDA, #7AAFDA);
            background: -ms-linear-gradient(#7AAFDA, #7AAFDA);
            background: linear-gradient(#7AAFDA, #7AAFDA);
            -moz-box-shadow: 0 -1px rgba(255,255,255,.3);
            -webkit-box-shadow: 0 -1px 0 rgba(255,255,255,.3);
            box-shadow: 0 -1px 0 rgba(255,255,255,.3);
            -moz-border-radius: 3px;
            -webkit-border-radius: 3px;
            border-radius: 3px;
            -webkit-transition: all .2s ease-in-out;
            -moz-transition: all .2s ease-in-out;
            -ms-transition: all .2s ease-in-out;
            -o-transition: all .2s ease-in-out;
            transition: all .2s ease-in-out;
        }

        #menu li:hover > ul {
            opacity: 1;
            visibility: visible;
            margin: 0;
        }

        #menu ul ul {
            top: 0;
            left: 183px;
            margin: 0 0 0 20px;
            _margin: 0; /*IE6 only*/
            -moz-box-shadow: -1px 0 0 rgba(255,255,255,.3);
            -webkit-box-shadow: -1px 0 0 rgba(255,255,255,.3);
            box-shadow: -1px 0 0 rgba(255,255,255,.3);
        }

        #menu ul li {
            float: none;
            display: block;
            border: 0;
            _line-height: 0; /*IE6 only*/
            -moz-box-shadow: 0 1px 0 #7AAFDA, 0 2px 0 #7AAFDA;
            -webkit-box-shadow: 0 1px 0 #7AAFDA, 0 2px 0 #7AAFDA;
            box-shadow: 0 1px 0 #7AAFDA, 0 2px 0 #7AAFDA;
            width: 180px;
        }

            #menu ul li:last-child {
                -moz-box-shadow: none;
                -webkit-box-shadow: none;
                box-shadow: none;
            }

        #menu ul a {
            padding: 6px;
            width: 178px;
            display: block;
            white-space: nowrap;
            float: none;
            text-transform: none;
            text-align: left;
        }

            #menu ul a:hover {
                background-color: #0186ba;
                background-image: -moz-linear-gradient(#04acec, #0186ba);
                background-image: -webkit-gradient(linear, left top, left bottom, from(#04acec), to(#0186ba));
                background-image: -webkit-linear-gradient(#04acec, #0186ba);
                background-image: -o-linear-gradient(#04acec, #0186ba);
                background-image: -ms-linear-gradient(#04acec, #0186ba);
                background-image: linear-gradient(#04acec, #0186ba);
            }

        #menu ul li:first-child > a {
            -moz-border-radius: 3px 3px 0 0;
            -webkit-border-radius: 3px 3px 0 0;
            border-radius: 3px 3px 0 0;
        }

            #menu ul li:first-child > a:after {
                content: '';
                position: absolute;
                left: 40px;
                top: -6px;
                border-left: 6px solid transparent;
                border-right: 6px solid transparent;
                border-bottom: 6px solid #444;
            }

        #menu ul ul li:first-child a:after {
            left: -6px;
            top: 50%;
            margin-top: -6px;
            border-left: 0;
            border-bottom: 6px solid transparent;
            border-top: 6px solid transparent;
            border-right: 6px solid #3b3b3b;
        }

        #menu ul li:first-child a:hover:after {
            border-bottom-color: #04acec;
        }

        #menu ul ul li:first-child a:hover:after {
            border-right-color: #0299d3;
            border-bottom-color: transparent;
        }

        #menu ul li:last-child > a {
            -moz-border-radius: 0 0 3px 3px;
            -webkit-border-radius: 0 0 3px 3px;
            border-radius: 0 0 3px 3px;
        }

        /* Mobile */
        #menu-trigger {
            display: none;
        }

        @media screen and (max-width: 600px) {

            /* nav-wrap */
            #menu-wrap {
                position: relative;
            }

                #menu-wrap * {
                    -moz-box-sizing: border-box;
                    -webkit-box-sizing: border-box;
                    box-sizing: border-box;
                }

            /* menu icon */
            #menu-trigger {
                display: block; /* show menu icon */
                height: 40px;
                line-height: 40px;
                cursor: pointer;
                padding: 0 0 0 35px;
                border: 1px solid #222;
                color: #fafafa;
                font-weight: bold;
                background-color: #111;
                -moz-border-radius: 6px;
                -webkit-border-radius: 6px;
                border-radius: 6px;
                -moz-box-shadow: 0 1px 1px #777, 0 1px 0 #666 inset;
                -webkit-box-shadow: 0 1px 1px #777, 0 1px 0 #666 inset;
                box-shadow: 0 1px 1px #777, 0 1px 0 #666 inset;
            }

            /* main nav */
            #menu {
                margin: 0;
                padding: 10px;
                position: absolute;
                top: 40px;
                width: 100%;
                z-index: 1;
                background-color: #444;
                display: none;
                -moz-box-shadow: none;
                -webkit-box-shadow: none;
                box-shadow: none;
            }

                #menu:after {
                    content: '';
                    position: absolute;
                    left: 25px;
                    top: -8px;
                    border-left: 8px solid transparent;
                    border-right: 8px solid transparent;
                    border-bottom: 8px solid #444;
                }

                #menu ul {
                    position: static;
                    visibility: visible;
                    opacity: 1;
                    margin: 0;
                    background: none;
                    -moz-box-shadow: none;
                    -webkit-box-shadow: none;
                    box-shadow: none;
                }

                    #menu ul ul {
                        margin: 0 0 0 0px !important;
                        -moz-box-shadow: none;
                        -webkit-box-shadow: none;
                        box-shadow: none;
                        left: 183px;
                    }

                #menu li {
                    position: static;
                    display: block;
                    float: none;
                    border: 0;
                    margin: 5px;
                    -moz-box-shadow: none;
                    -webkit-box-shadow: none;
                    box-shadow: none;
                }

                #menu ul li {
                    margin-left: 20px;
                    -moz-box-shadow: none;
                    -webkit-box-shadow: none;
                    box-shadow: none;
                }

                #menu a {
                    display: block;
                    float: none;
                    padding: 0;
                    color: #999;
                }

                    #menu a:hover {
                        color: #fafafa;
                    }

                #menu ul a {
                    padding: 0;
                    width: auto;
                }

                    #menu ul a:hover {
                        background: none;
                    }

                #menu ul li:first-child a:after,
                #menu ul ul li:first-child a:after {
                    border: 0;
                }
        }

        @media screen and (min-width: 600px) {
            #menu {
                display: block !important;
            }
        }

        /* iPad */
        .no-transition {
            -webkit-transition: none;
            -moz-transition: none;
            -ms-transition: none;
            -o-transition: none;
            transition: none;
            opacity: 1;
            visibility: visible;
            display: none;
        }

        #menu li:hover > .no-transition {
            display: block;
        }

        th.ui-th-column div {
            white-space: normal !important;
            height: auto !important;
            padding: 2px;
        }

        .imgClass {
            height: 10px;
            width: 10px;
        }

        .lblFloorInc {
            padding-left: 5px;
        }

        .tableHeader {
            padding-left: 5px;
            font-weight: bold;
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <table cellspacing="0" style="font-size: 16px; width: 100%">
        <tr>
            <td>
                <table align="center">
                    <tr>
                        <td></td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    <table style="width: 1170px; margin-left: 0px">
        <tr>
            <td style="width: 60px">
                <h5>Premises </h5>
            </td>
            <td style="width: 80px">
                <select id="DDLPremises" class="BDropDown"></select></td>
            <td id="TdFHead" style="width: 60px">
                <h5>From Date </h5>
            </td>
            <td id="TdGetMain" class="Hide">
                <select id="DDLFYData" class="BBDropDown"></select>
            </td>
            <td id="TdFMain" style="width: 80px">
                <input type="text" id="TxtFDate" class="TextBox" /></td>
            <td id="TdTHead" style="width: 60px">
                <h5>To Date </h5>
            </td>
            <td id="TdTMain" style="width: 80px">
                <input type="text" id="TxtTDate" class="TextBox" /></td>
            <td>&nbsp;</td>
            <td></td>
            <td></td>
            <td align="right">
                <input type="button" id="BtnView" value="Execute" class="ButtonNormal" />
                <input type="button" id="BtnOpen" value="Open" class="ButtonNormal" />
                <input type="button" id="BtnAddNew" value="Refresh" class="ButtonNormal" />
                <input type="button" id="BtnSave" value="Save" class="ButtonNormal" />
                <input type="button" id="BtnExport" value="Report" class="ButtonNormal Hide" style="font-size: 11px !important;" />
                <div id="DvShowList" style="z-index: 9999; position: absolute; width: 200px; height: 80px; border-radius: 10px; padding-left: 2px; margin-left: 400px; margin-top: -8px; display: none;">
                    <ul id="menu" style="margin-top: 7px;">
                        <li>
                            <a href="javascript:void(0);" id="ADetailExcel">Detail Report</a>
                        </li>
                        <li>
                            <a href="javascript:void(0);" id="AGroupExcel">Group Report</a>
                        </li>
                    </ul>
                </div>
                <input type="button" id="BtnConfirm" value="Confirm / Transfer"  class="ButtonNormal Hide" Style="width:150px" />
                <input type="button" id="BtnEdit" value="Edit" class="ButtonNormal" />
            </td>
        </tr>
        <tr>
            <td colspan="11">
                <table id="AllfuntionJqGrid"></table>
                <div id="Pagging"></div>
            </td>
        </tr>
    </table>
    
    <div id="dialog_box" style="display: none;">
        Do you want to delete?
    </div>

    <div id="dialog_Confirm" style="display: none;">
        Do you want to confirm incentive and transfer data in salary ?
    </div>   
    

    <div id="DV_MECHANIC" style="display: none; font-family: Calibri; font-size: 12px; font-weight: bold">
        <table>
            <tr>
                <td>Line No</td>
                <td>
                    <select id="DllLineNo" > </select>
                </td>
                <td>Employee Code</td>
                <td>
                    <select id="DllMCName" class="DllMCName" > </select>
                </td>
                <td>
                    <input type="button" id="BtnMCAdd" value="Add" class="ButtonNormal" />
                    <input type="button" id="BtnMCSave" value="Save" class="ButtonNormal" />
                </td>
            </tr>
            <tr>
                <td colspan="5">
                    <table id="JqGrid_Mechanic"></table>
                    <div id="Pagging_Mechanic"></div>
                </td>
            </tr>
        </table>
         
    </div>



    <div id="DVSuperWiseR" style="display: none">
        <table>
            <tr>
                <td style="font-family: Calibri; font-size: 12px; font-weight: bold">Premises</td>
                <td style="font-family: Calibri; font-size: 12px">: 
                    <label id="LblPremises"></label>
                </td>
            </tr>
            <tr>
                <td style="font-family: Calibri; font-size: 12px; font-weight: bold">Designation</td>
                <td style="font-family: Calibri; font-size: 12px">:
                    <label id="LblDesignation"></label>
                </td>
            </tr>
            <tr>
                <td style="font-family: Calibri; font-size: 12px; font-weight: bold">Employee Code</td>
                <td style="font-family: Calibri; font-size: 12px">:
                    <input type="text" id="TxtEmpCode" style="text-transform: uppercase" />
                    <img src="../../../images/AdFilter.png" alt="Search" style="width: 15px; height: 15px;" id="BtnSearch" />
                </td>
            </tr>
            <tr id="RowDetailId" style="display: none">
                <td style="font-family: Calibri; font-size: 12px; font-weight: bold; vertical-align: top" rowspan="2">Employee Name</td>
                <td style="font-family: Calibri; font-size: 12px">:
                    <label id="LblEmplName"></label>
                    <br />
                    (<label id="LblEmplDesg"></label>)

                </td>
            </tr>
            <tr id="RowSavelId" style="display: none">
                <td style="font-family: Calibri; font-size: 11px" colspan="2" align="right">
                    <input type="button" id="BtnEmplSave" value="Save" class="ButtonNormal" />
                </td>

            </tr>

        </table>
    </div>

    <div id="DivFloorEnSupervi" style="display: none">
        <div style="float: right; height: 34px;">
            <input type="button" id="BtnPrint" onclick="printDiv('DivAppend')" value="Print" class="ButtonNormal" style="font-family: Arial; width: 58px; height: 30px;" />
            <input type="button" id="btnSaveIncentive" value="Save" class="ButtonNormal Hide" style="width: 58px; height: 30px; font-family: Arial;" />
            <input type="button" id="btnTransferIncentive" value="Transfer" class="ButtonNormal" style="width: 75px; height: 30px; display: none; font-family: Arial;" />
        </div>
        <div id="DivAppend"></div>
        <textarea id="printing-css" style="display: none;">@media print {@page { margin: 0; }body { margin: 1.5cm; }}.lblPrint {padding-left: 5px;}</textarea>
        <iframe id="printing-frame" name="print_frame" src="about:blank" title="" style="display: none;"></iframe>
    </div>

</asp:Content>

