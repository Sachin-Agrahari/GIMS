<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="ExportOrder_Report_ExportOrderReport_SummaryReport" CodeBehind="SummaryReport.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src="/JS/CommnUserControl/jquery-1.7.2.js" type="text/jscript"></script>
    <%--   <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>--%>
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/jscript"></script>

    <script src="/JS/BudgetingReport_js/BudgetingReport-2.1.js" type="text/jscript"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/Validation.js" type="text/jscript"></script>

    <style type="text/css">
        .headerColor {
            background-color: #c0c0c0;
        }

        .table {
            font: normal 11px Arial, Helvetica, sans-serif;
            border-collapse: collapse;
            font-size: 12px;
            font-family: Calibri;
        }

            .table td {
                padding-left: 3px;
                padding-right: 3px;
            }

        .main {
            font: 10px/15px "HelveticaNeue","Helvetica Neue",Helvetica,Arial,sans-serif;
        }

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
            top: 40%;
            left: 40%;
            padding: 2px;
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <input type="hidden" id="HReportType" value="0" />
<input type="hidden" id="HBud_Dashboard" value="0" />
    <div id="wait">
        <div>
            <br />
            <br />
            <img src='/images/updateProgress.gif' />
            <br />
            Please Wait While Loading Data ...
        </div>
    </div>

    <table style="width: 1250px; margin-top: 25px">
        <tr style="font-weight: bold;" class="Bud_Dashboard" >
            <td>Premises
            </td>
            <td>Status
            </td>
            <td>
                <select id="ddl_DateType" style="border: none;">
                    <option value="1" selected="selected">Ex. factory</option>
                    <option value="0">PCD</option>
                    <option value="2">Order Date</option>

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
            <td>Rate Type
            </td>
            <td>   
                <select id="ddlFilterType" name="D3">                    
                    <option value="Budget">Budget %</option>
                    <option value="Actual">Actual %</option>
                </select>
            </td>
            <td>BO Qty
            </td>
            <td>&nbsp;</td>
        </tr>
        <tr  class="Bud_Dashboard"  >
            <td>
                <input type="hidden" id="HPremisesId" />
                <label class="custom-select">
                    <div class="select-editable" id="DvPremises" style="width: 129px; border-radius: 3px;">
                        <select id="DDLPremises" name="D2" style="width: 130px; border-radius: 3px;">
                            <option style="display: none"></option>
                        </select>
                        <input id="txtPremises" type="text" value=" - Select -" onfocus="if(this.value.trim()==' - Select -') this.value='';" onblur="if(this.value.trim()=='') this.value=' - Select -';" onclick="this.select();" />
                    </div>

                    <div id="DDL_Premises" class="MainDdl" style="width: 175px; height: 285px; margin-top: 0px; z-index: 9990; position: absolute; display: none">
                        <div id="DVPremises" style="width: 175px; height: 285px; overflow: auto; z-index: 9990; margin-left: 2px; text-align: left; position: relative; font-family: Calibri; font-size: 13px" class="MainDiv">
                            <input id="PremisesSelAll" onchange="CheckedAll('cPremises', 'PremisesSelAll', 'txtPremises', 'HPremisesId', ' - Select -');" type="checkbox" />Select All
                                        <br />
                        </div>
                    </div>
                </label>
            </td>
            <td>
                <label class="custom-select">
                    <select id="ddl_Status" disabled="disabled">
                        <option value="0" selected="selected">Un-Shipped</option>
                        <option value="1">Shipped</option>
                    </select>
                </label>
            </td>
            <td>
                <input type="datetime" id="txtFromDate" style="width: 80px;" />
                <input type="datetime" id="txtToDate" style="width: 80px;" hidden="hidden" />
            </td>
            <td>
                <input type="hidden" id="HBuyerMerchId" value="0" />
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
                <input type="hidden" id="HBrandId" value="0" />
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
                <input type="hidden" id="HStyleNoId" value="0" />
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
                <input type="hidden" id="HKeyNoId" value="0" />
                <label class="custom-select">
                    <div class="select-editable" style="width: 89px; border-radius: 3px;">
                        <select id="DDLKeyNo" name="D2" style="width: 90px; border-radius: 3px;">
                            <option style="display: none"></option>
                        </select>
                        <input id="txtKeyNo" type="text" value="" style="width: 90px" onfocus="if(this.value.trim()=='') this.value='';" onblur="if(this.value.trim()=='') this.value='';" onclick="this.select();" />
                    </div>

                    <div id="DDL_KeyNo" class="MainDdl" style="width: 175px; height: 285px; margin-top: 0px; z-index: 9990; position: absolute; display: none">
                        <div id="DVKeyNo" style="width: 175px; height: 285px; overflow: auto; z-index: 9990; margin-left: 2px; text-align: left; position: relative; font-family: Calibri; font-size: 13px" class="MainDiv">
                            <input id="KeyNoSelAll" onchange="CheckedAll('cKeyNo', 'KeyNoSelAll', 'txtKeyNo', 'HKeyNoId', '');" type="checkbox" />Select All
                                        <br />
                        </div>
                    </div>
                </label>
            </td>
            <td>
                <select id="ddlRateType">
                    <option value="">All</option>
                    <option value="1">Approx</option>
                    <option value="0">Confirm</option>
                </select>
            </td>
            <td>
           
                <select id="ddlBudgetPer">
                    <option value=""></option>
                    <option value="<"><</option>
                    <option value=">">></option>
                </select>
                <input type="text" id="txtBudPer" style="width:20px;" onkeypress="return restrictInput(this, event, integerOnly);"  />
            </td>
            <td>
                <select id="ddlQtyPer">
                    <option value=""></option>
                    <option value="<"><</option>
                    <option value=">">></option>
                </select>
                <input type="text" id="txtQtyPer" style="width:30px;" onkeypress="return restrictInput(this, event, integerOnly);"  />
            </td>

            <td style="width: 125px">
                <input id="btnView" type="button" value="View" class="btnNew" style="width: 60px;" />
                <input id="btnPrint" type="button" value="Print" onclick="printpage()" class="btnNew" style="width: 60px;" />
            </td>
        </tr>
        <tr>
            <td colspan="11">
                <div id="dvBugeting">
                </div>

            </td>
        </tr>
    </table>
    

</asp:Content>

