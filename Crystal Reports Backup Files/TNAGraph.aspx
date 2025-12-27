<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="TNA_TNAGraph" Codebehind="TNAGraph.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src="/JS/CommnUserControl/jquery-1.7.2.js"></script>
    <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>
    <script src="/JS/TNA_JS/TNA_Graph-1.7.js"></script>
    <link href="../JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />

    <style>

        .tblHeader {
            padding-top: 3px;
            padding-bottom: 2px;
            background: url('WebResource.axd?d=9o5pmwzqm22_Bof9nwshjAE83eMSWY8lCpGOVoYvtTcgcRPWCH7BO8YwNISRdRLoZld7LC5mPaM407RHQbWAIdSU-SW18jUe4piRc08OfO7C_G0sEB6caKVDjekvmDIafmTtvNgcs-Iz_01ObaIapiNK7oQ1&t=635419005247459772') 0 -200px repeat-x #d3dbe9;
            text-align: center;
            font-size: 12px;
            font-weight: bold;
            padding-left: 4px;
            padding-right: 4px;
            font: 12px tahoma,verdana,arial,sans-serif;
            color: #27413e;
        }

        .MainDiv {
            background-color: white;
            border: 1px solid gray;
        }

        label.custom-select {
            position: relative;
            display: inline-block;
        }

        .custom-select select {
            border-style: solid;
            height: 22px;
            font-size: 13px;
            padding-top: 0px;
            border: 1px solid #a79f9f;
            transition: all 0.2s ease-in-out;
        }

        .custom-select .txtUnit {
            border-style: solid;
            height: 22px;
            font-size: 13px;
            padding-top: 0px;
            border: 1px solid #a79f9f;
            transition: all 0.2s ease-in-out;
        }

        .custom-select:after {
            content: "▼";
            position: absolute;
            top: 0;
            right: 0;
            bottom: 0;
            font-size: 55%;
            line-height: 23px;
            padding: 0 5.5px;
            background: #3498db;
            color: white;
            pointer-events: none;
            -webkit-border-radius: 0 6px 6px 0;
            -moz-border-radius: 0 6px 6px 0;
            border-radius: 0 0px 0px 0;
        }

        .select-editable {
            position: relative;
            background-color: white;
            border: 1px solid #a79f9f;
            width: 120px;
            height: 18px;
            height: 21px;
        }

            .select-editable input {
                position: absolute;
                top: 0px;
                left: 0px;
                width: 112px;
                padding: 0px;
                font-size: 12px;
                border: none;
                height: 21px;
            }

                .select-editable select:focus, .select-editable input:focus {
                    outline: none;
                }

            .select-editable select {
                position: absolute;
                top: 0px;
                left: 0px;
                font-size: 12px;
                border: none;
                width: 120px;
                font-family: Calibri;
                margin: 0;
                height: 20px;
            }

        .DashDiv {
            box-shadow: 5px 5px 5px #888888;
            /*border-radius: 2px 5px 0px 0px;*/
        }

  
            #wait {
            text-align: center;
            display: none;
            width: 200px;
            height: 89px;
            border: 0px solid black;
            position: absolute;
            top: 30%;
            left:40%;
            padding: 2px;
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div id="wait">
        <div >
            <br />
            <br />
            <img src='/images/updateProgress.gif' />
            <br />
            Please Wait While Loading Data ...
        </div>
    </div>

    <table style="width: 900px; margin-top: 25px">
        <tr style="font-weight: bold;">
            <td>Premises
            </td>
            <td>Status
            </td>
            <td>
                <select id="ddl_DateType" style="border: none;">
                    <option value="1" selected="selected">Ex. factory</option>
                    <option value="0">PCD</option>
                </select>
            </td>
            <td>

                <select id="ddl_GraphType" style="border: none;">
                    <option value="2" selected="selected">Buyer</option>
                    <option value="1">Merchant</option>
                </select>

            </td>
            <td>Brand
            </td>
            <td>Style
            </td>
            <td>Key Number 
            </td>
            <td></td>
            <td></td>
        </tr>
        <tr>
            <td>
                <input type="hidden" id="HPremisesId" />
                <label class="custom-select">
                    <div class="select-editable" style="width: 129px; border-radius: 3px;">
                        <select id="DDLPremises" name="D2" style="width: 130px; border-radius: 3px;">
                            <option style="display: none"></option>
                        </select>
                        <input id="txtPremises" type="text" value=" - Select -" onfocus="if(this.value.trim()==' - Select -') this.value='';" onblur="if(this.value.trim()=='') this.value=' - Select -';" onclick="this.select();" />
                    </div>

                    <div id="DDL_Premises" class="MainDdl" style="width: 175px; height: 285px; margin-top: 0px; z-index: 9990; position: absolute; display: none">
                        <div id="DVPremises" style="width: 175px;  height: 285px; overflow: auto; z-index: 9990; margin-left: 2px; text-align: left; position: relative; font-family: Calibri; font-size: 13px" class="MainDiv">
                            <input id="PremisesSelAll" onchange="CheckedAll('cPremises', 'PremisesSelAll', 'txtPremises', 'HPremisesId', ' - Select -');" type="checkbox" />Select All
                                        <br />
                        </div>
                    </div>
                </label>
            </td>
            <td>
                <select id="ddl_Status" disabled="disabled">
                    <option value="0" selected="selected">Un-Shipped</option>
                    <option value="1">Shipped</option>
                </select>
            </td>
            <td>
                <input type="datetime" id="txtFromDate" style="width: 80px;" />
                <input type="datetime" id="txtToDate" style="width: 80px;" hidden="hidden" />
            </td>
            <td>
                <input type="hidden" id="HBuyerMerchId" />
                <label class="custom-select">
                    <div class="select-editable" style="width: 129px; border-radius: 3px;">
                        <select id="DDLBuyerMerch" name="D2" style="width: 130px; border-radius: 3px;">
                            <option style="display: none"></option>
                        </select>
                        <input id="txtBuyerMerch" type="text" value=" - Select -" onfocus="if(this.value.trim()==' - Select -') this.value='';" onblur="if(this.value.trim()=='') this.value=' - Select -';" onclick="this.select();" />
                    </div>

                    <div id="DDL_BuyerMerch" class="MainDdl" style="width: 175px; height: 285px; margin-top: 0px; z-index: 9990; position: absolute; display: none">
                        <div id="DVBuyerMerch" style="width: 175px; height: 285px; overflow: auto; z-index: 9990; margin-left: 2px; text-align: left; position: relative; font-family: Calibri; font-size: 13px" class="MainDiv">
                            <input id="BuyerMerchSelAll" onchange="CheckedAll('cBuyerMerch', 'BuyerMerchSelAll', 'txtBuyerMerch', 'HBuyerMerchId', ' - Select -');" type="checkbox" />Select All
                                        <br />
                        </div>
                    </div>
                </label>
            </td>

            <td>
                <input type="hidden" id="HBrandId" />
                <label class="custom-select">
                    <div class="select-editable" style="width: 129px; border-radius: 3px;">
                        <select id="DDLBrand" name="D2" style="width: 130px; border-radius: 3px;">
                            <option style="display: none"></option>
                        </select>
                        <input id="txtBrand" type="text" value=" - Select -" onfocus="if(this.value.trim()==' - Select -') this.value='';" onblur="if(this.value.trim()=='') this.value=' - Select -';" onclick="this.select();" />
                    </div>

                    <div id="DDL_Brand" class="MainDdl" style="width: 175px; height: 285px; margin-top: 0px; z-index: 9990; position: absolute; display: none">
                        <div id="DVBrand" style="width: 175px; height: 285px; overflow: auto; z-index: 9990; margin-left: 2px; text-align: left; position: relative; font-family: Calibri; font-size: 13px" class="MainDiv">
                            <input id="BrandSelAll" onchange="CheckedAll('cBrand', 'BrandSelAll', 'txtBrand', 'HBrandId', ' - Select -');" type="checkbox" />Select All
                                        <br />
                        </div>
                    </div>
                </label>
            </td>

            <td>
                <input type="hidden" id="HStyleNoId" />
                <label class="custom-select">
                    <div class="select-editable" style="width: 129px; border-radius: 3px;">
                        <select id="DDLStyleNo" name="D2" style="width: 130px; border-radius: 3px;">
                            <option style="display: none"></option>
                        </select>
                        <input id="txtStyleNo" type="text" value=" - Select -" onfocus="if(this.value.trim()==' - Select -') this.value='';" onblur="if(this.value.trim()=='') this.value=' - Select -';" onclick="this.select();" />
                    </div>

                    <div id="DDL_StyleNo" class="MainDdl" style="width: 175px; height: 285px; margin-top: 0px; z-index: 9990; position: absolute; display: none">
                        <div id="DVStyleNo" style="width: 175px; height: 285px; overflow: auto; z-index: 9990; margin-left: 2px; text-align: left; position: relative; font-family: Calibri; font-size: 13px" class="MainDiv">
                            <input id="StyleNoSelAll" onchange="CheckedAll('cStyleNo', 'StyleNoSelAll', 'txtStyleNo', 'HStyleNoId', ' - Select -');" type="checkbox" />Select All
                                        <br />
                        </div>
                    </div>
                </label>
            </td>

            <td>
                <input type="hidden" id="HKeyNoId" />
                <label class="custom-select">
                    <div class="select-editable" style="width: 129px; border-radius: 3px;">
                        <select id="DDLKeyNo" name="D2" style="width: 130px; border-radius: 3px;">
                            <option style="display: none"></option>
                        </select>
                        <input id="txtKeyNo" type="text" value="" onfocus="if(this.value.trim()=='') this.value='';" onblur="if(this.value.trim()=='') this.value='';" onclick="this.select();" />
                    </div>

                    <div id="DDL_KeyNo" class="MainDdl" style="width: 175px; height: 285px; margin-top: 0px; z-index: 9990; position: absolute; display: none">
                        <div id="DVKeyNo" style="width: 175px; height: 285px; overflow: auto; z-index: 9990; margin-left: 2px; text-align: left; position: relative; font-family: Calibri; font-size: 13px" class="MainDiv">
                            <input id="KeyNoSelAll" onchange="CheckedAll('cKeyNo', 'KeyNoSelAll', 'txtKeyNo', 'HKeyNoId', '');" type="checkbox" />Select All
                                        <br />
                        </div>
                    </div>
                </label>
            </td>
            <td><select id="ddlExportType">
                    <option value="1">LABDIP Report</option>
                    <option value="2">WIP Report</option>
                    <option value="3">View Data</option>
                </select> </td>
            <td>
                <input id="btnExport" type="button" class="btnNew" value="Export" />
            </td>
        </tr>
    </table>
    <div style="width: 900px;display:none;">
        <table id="tblExcel" style="text-align: center;">
            <tr>
                <td>
                    <img id="lnkExportLABDIP" title="LABDIP Report Download"
                        src="/images/ExcelNew.png" onclick="ExportLapDIP()"
                        style="width: 100px" />
                    <br />
                    <u>LAB-DIP</u>
                </td>
                <td>
                    <img id="lnkWIPExport" src="/images/ExcelNew.png"
                        onclick="GetWIPReport()" title="Report Download" style="width: 100px" />
                    <br />
                    <u>WIP</u>
                </td>
                <%-- <td>
                    <input type="hidden" id="hd_TNAUPDATE" />
                    <input type="hidden" id="hd_TNAType" />
                    <img id="ImageButton1" src="/images/ExcelNew.png"
                        title="TNA UPDATE" style="width: 100px" onclick="RedirectPage()" />
                    <br />
                    <u>TNA UPDATE</u>
                </td>--%>
                <td>
                    <img id="lnkExport" runat="server" src="/images/ExcelNew.png"
                        title="Report Download" style="width: 100px" onclick="GetViewData()" />
                    <br />
                    <u>View Data</u>
                </td>
            </tr>

        </table>
    </div>
    <div id="DivGraph" style="background: #fff; color: #27413e; width: 900px;">
    </div>

    <div id="DivStyle" style="display: none; width: 900px;">
            <table style="margin-bottom: 3px;width: 100%;">
                <tr>          
                    <td style="text-align:right;width: 100%;" >
                        <input type="button" id="btnSearchStyle" value="View" class="btn btn-block btn-primary" style="width: 57px;" />
                    </td>
                </tr>
            </table>
            <table id="JqGridStyleWise"></table>
            <div id="JqGridStyleWisePagging"></div>
    </div>

</asp:Content>

