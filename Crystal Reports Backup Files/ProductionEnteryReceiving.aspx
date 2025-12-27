<%@ Page Language="C#" AutoEventWireup="true" Inherits="Production_New_Entry_Received_ProductionEntry_SizeWise_ProductionEntery_WLineNew" Codebehind="ProductionEnteryReceiving.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">


    <title></title>
    <link href="../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
<%--    <link href="../../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />--%>
   
    <link href="../../JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />
    <%--<link href="../../../../css/Production/Receiving/jqgrid.css" rel="stylesheet" />--%>
    <script src="../../JS/CommnUserControl/jquery-1.7.2.js"></script>
    <script src="../../JS/CommonProduEntry/CommonProductionEntryRecived.js"></script>
   
     <script src="../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>
    <script src="../../JS/CommnUserControl/grid.locale-en.js"></script>
    <script src="../../JS/CommnUserControl/jquery.jqGrid.min.js"></script>

    <%-- <script src="../../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>
    <script src="../../../../JS/CommnUserControl/grid.locale-en.js"></script>
    <script src="../../../../JS/CommnUserControl/jquery.jqGrid.min.js"></script>--%>

    <style type="text/css">
        .auto-style1 {
            height: 22px;
        }

        .auto-style2 {
            height: 23px;
        }

        .select-editable {
            position: relative;
            background-color: white;
            border: solid #1F96B6 1px;
            width: 200px;
            height: 20px;
        }

            .select-editable select {
                position: absolute;
                top: 0px;
                left: 0px;
                font-size: 12px;
                border: none;
                width: 120px;
                margin: 0;
                height: 20px;
            }

        .Name {
            font-size: 12px;
            font-weight: bold;
        }

        .GridHeaderQtylbl {
            color: #09F;
        }

        .GridHeaderQtyTextBox {
            color: red;
        }

        .ui-jqgrid tr.jqgrow td {
            font-weight: normal !important;
            white-space: normal !important;
        }

        .txtgrid {
            border: 1px solid #808080;
            text-align:right;
        }

        .btnCssPage {
            font: bold 11px Arial, Helvetica, sans-serif;
            color: green;
            text-align: center;
            width: 63px;
            height: 27px;
            cursor: pointer;
            border: 1px solid grey;
        }

        .DDLChno {
            position: relative;
            background-color: white;
            border: solid #1F96B6 1px;
            width: 200px;
            height: 26px;
        }

            .DDLChno select {
                position: absolute;
                top: 0px;
                left: 0px;
                font-size: 14px;
                border: none;
                width: 120px;
                margin: 0;
                height: 26px;
            }

        .lblhead {
            font-family: Calibri;
            font-size: 13px;
        }
        .ui-state-highlight, .ui-widget-content .ui-state-highlight {
    /*CCCCFF  99CCFF*/
    border: 1px solid #99CCFF !important;
    background: repeat-x scroll 50% 50% #CCCCFF !important;
    color: #363636 !important;
}
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <input type="hidden" id="HtxtSCompCode" />
        <input type="hidden" id="HtxtRPremises" />
        <input type="hidden" id="HtxtRDate" />
        <input type="hidden" id="HtxtRdep_id" />
        <input type="hidden" id="HtxtRLineNO" />
        <input type="hidden" id="HtxtRHour" />
        <input type="hidden" id="HtxtSloginCompCode" />
        <input type="hidden" id="HtxtRProcess_code" />
        <input type="hidden" id="HtxtRpr_recieveall" />
        <input type="hidden" id="HtxtRpr_ordercode" />
        <input type="hidden" id="HtxtRStyles" />
        <input type="hidden" id="Htxtusername" />
        <input type="hidden" id="HtxtType" />
        <input type="hidden" id="HCHordno" />
        <input type="hidden" id="HExtraper" />


        <div>


            <table>
                <tr>
                    <td colspan="6" style="height: 16px; width: 1000px">
                        <table align="center" style="width: 100%;">
                            <tr>

                                <td>
                                    <label id="LblAddEdit" class="MainHeader">Add Mode</label>
                                </td>
                                <td></td>
                                <td>
                                    <label id="LblOrderName" class="MainHeader"></label>
                                </td>
                                <td></td>
                                <td></td>
                                <td>
                                    <input type="button" id="btnSave" value="Save" class="btnCssPage"  style="float: right;"/></td>
                            </tr>
                            <tr>
                                <td colspan="6">
                                      <hr />
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                </tr>

            </table>

        </div>
        <div id="DVProdDetail">
            <table style="width: 979px; padding-left: 9px;">
                <tr>
                </tr>
                <tr>
                    <td class="Name" style="vertical-align: top;"><label class="Name" id="lblJobber" style="display:none">Jobber</label><label class="Name" id="lblfromParty" style="display:none">From Party</label></td>
                    <td>
                        <div class="select-editable">
                            <select id="DDLFromParty" style="width: 200px"></select>
                        </div>
                        <br />
                        <div class="Jobordername" style="margin-top: -14px">
                            <div class="DDLChno">
                                <select id="DDLChno" style="width: 200px">
                                    <option value="0">--Select--</option>
                                </select>
                            </div>
                        </div>
                    </td>
                    <td class="Name" style="vertical-align: top;"><label class="Name" id="lblAliasNamen" style="display:none" >Alias Name</label><label class="Name" id="lblToParty" style="display:none">To Party</label></td>
                    <td style="width: 315px; vertical-align:top;">
                        <label id="lblAliasName" class="lblhead" style="display:none"></label>
                        <div class="select-editable" id="DivFromPart" style="display:none">
                            <select id="DDLFromPartYY" style="width: 200px;"></select>
                        </div>
                    </td>
                    <td class="auto-style3">
                        <label style="visibility: hidden">Form Party</label></td>
                    <td class="SecondTitle"></td>
                </tr>
                <tr>
                    <td class="Name">Date</td>
                    <td>
                        <input type="text" id="txtDate" style="border: 1px solid #1F96B6;width: 76px;" disabled="disabled" />
                    </td>
                    <td class="Name">Delivery Date</td>
                    <td>
                        <input type="text" id="txtDeliveryDate" style="border: 1px solid #1F96B6;width: 76px;" disabled="disabled" />
                    </td>
                    <td class="Name">Key Number</td>
                    <td>
                        <label id="lblKeynumber" class="lblhead"></label>
                    </td>
                </tr>

                <tr>
                    <td class="Name">Buyer</td>
                    <td>
                        <label id="lblBuyer" class="lblhead"></label>
                    </td>
                    <td class="Name">Style</td>
                    <td>
                        <label id="lblStyle" class="lblhead"></label>
                    </td>
                    <td class="Name"></td>
                    <td></td>

                </tr>

                <tr>
                    <td class="Name">Premises</td>
                    <td>
                        <label id="lblPremises" class="lblhead"></label>

                    </td>
                    <td class="Name"></td>

                    <td class="auto-style1"></td>
                    <td class="Name"></td>
                    <td class="auto-style1"></td>

                </tr>

                <tr id="hideChallanno">
                    <td class="Name">Challan Number</td>
                    <td>
                        <label id="lblGenchallaneno" class="lblhead" style="color:red"></label>
                    </td>
                    <td>&nbsp;</td>

                    <td>&nbsp;</td>

                </tr>

                <tr>
                    <td class="Name">Enter Remark&nbsp;</td>
                    <td class="auto-style2">
                        <textarea id="txtareaREmark" style="border: 1px solid #1F96B6; resize: none" rows="3"></textarea>
                    </td>
                    <td class="auto-style2"></td>

                    <td class="auto-style2"></td>

                </tr>

            </table>

            <table style="margin-top: 0px;">
                <tr>
                    <td colspan="6">

                        <table style=" margin-left: 0px">
                            <tr>
                                <td style="">
                                    <table id="FabricationRecieved"></table>
                                    <div id="FRPagging"></div>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </div>
        <div id="PopupAwingJobWorkCost" style="display: none">
            <table style="width: 296px; height: 105px">
                <tr>
                    <td>
                        <label style="font-size: 14px; font-weight: bold;">Work Type:</label></td>
                    <td>
                        <select id="DllJobwork" style="width: 150px; border: 1px solid #808080;">
                            <option value="Job Work">Job Work</option>
                        </select>
                    </td>
                </tr>
                <tr>
                    <td>
                        <label style="font-size: 14px; font-weight: bold;">Cost Type: </label>
                    </td>
                    <td>
                        <select id="Dllcosttype" style="width: 150px; border: 1px solid #808080;">
                            <option value="Approx">Approx</option>
                            <option value="Fixed">Fixed</option>
                            <option value="No Billing">No Billing</option>
                        </select>
                    </td>
                </tr>
                <tr>
                    <td>
                        <label style="font-size: 14px; font-weight: bold;">Job Work Cost </label>
                    </td>
                    <td>
                        <input type="text" id="txtCost" value="0" style="border: 1px solid #808080; width: 60px;" />
                        <input type="hidden" id="HtxtoldCost" />
                    </td>
                </tr>
                <tr>
                    <td></td>
                    <td>
                        <input type="button" id="btnSavepop" value="Save" />
                    </td>
                </tr>
            </table>

        </div>

    </form>
</body>
</html>
