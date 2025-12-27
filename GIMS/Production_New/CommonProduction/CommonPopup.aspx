<%@ Page Language="C#" AutoEventWireup="true" Inherits="Production_New_CommonProduction_CommonPopup" Codebehind="CommonPopup.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="../../css/CommonProduction/CommonEntery.css" rel="stylesheet" />
    <link href="../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="../../JS/CommnUserControl/jquery-1.7.2.js"></script>
    <script src="../../JS/CommonProduEntry/CommonEntery.js"></script>
    <script src="../../JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="../../JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <script src="../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <link href="../../css/CommonProduction/jqgrid.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server" method="post">

        <input type="hidden" id="Hdep_id" />
        <input type="hidden" id="Hedit" />
        <input type="hidden" id="HDept" />
        <input type="hidden" id="HDate" />
        <input type="hidden" id="HStyleID" />
        <input type="hidden" id="HPremises" />
        <input type="hidden" id="HKeyNo" />
        <input type="hidden" id="HStyleName" />
        <input type="hidden" id="HProcessName" />
        <input type="hidden" id="HBuyer" />
        <input type="hidden" id="HJobber" />
        <input type="hidden" id="HchallanNo" />
        <input type="hidden" id="HCompcode" />
        <input type="hidden" id="HEdpNumber" />
        <input type="hidden" id="HtextRate" />
        <input type="hidden" id="HLoginname" />
          <input type="hidden" id="HPrint" />


        <div>

            <table>
                <tr>
                    <td colspan="6" style="height: 16px; width: 1205px">
                        <table align="center" style="width: 1236px;">
                            <tr>

                                <td colspan="2">
                                    <label id="LblOrderName" class="MainHeader"></label>
                                    <label id="LblAddEdit" class="MainHeader" style="padding-left: 9px;font-family: Verdana;font-weight: bold;color: #2E6E9E;"></label>
                                </td>
                                <td></td>
                                <td>
                                    <label id="lblProcessName" class="processname"></label>
                                </td>
                                <td></td>
                                 <td></td>
                                 <td></td>
                                 <td></td>
                                 <td></td>
                                 <td></td>
                                 <td></td>
                                 <td></td>
                                 <td></td>
                                 <td></td>
                                <td ><input type="button" id="btnSave" value="Save" class="btnCssPage" style="float:right;margin-right: 48px;" /></td>
                                <td></td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                </tr>

            </table>



        </div>
        <div id="DVProdDetail">
            <table style="width: 1184px; padding-left: 9px;">


                <tr>
                    <td colspan="7" style="height: 5px;">
                        <hr />
                    </td>
                </tr>

                <tr id="hideChallanno">
                    <td class="Name">Challan Number</td>
                    <td>
                        <label id="lblGenchallaneno" style="color: #09F"></label>
                    </td>
                </tr>
                <tr>
                    <td class="Name">Jobber/Alias Name
                    </td>
                    <td>
                        <div class="select-editable">
                            <select id="DDlJobber" style="width: 200px"></select>
                        </div>
                    </td>
                    <td style="width: 281px">
                        <label id="Jobbername"></label>
                    </td>
                </tr>
                <tr>
                    <td class="Name">
                        <div class="Jobordername">
                            <label>Job Order No</label>
                        </div>
                    </td>
                    <td>
                        <div class="Jobordername" style="">
                            <div class="DDLChno">
                                <select id="DDLChno" style="width: 200px">
                                    <option value="0">--Select--</option>
                                </select>
                            </div>
                        </div>
                    </td>
                </tr>
                <tr>
                    <td class="Name">Date</td>
                    <td>
                        <input type="text" id="txtDate" style="border: 1px solid #1F96B6; width: 76px; font-family: Calibri; font-size: 13px;" disabled="disabled" />
                    </td>
                    <td class="Name">Delivery Date</td>
                    <td>
                        <input type="text" id="txtDeliveryDate" style="border: 1px solid #1F96B6; width: 71px; font-family: Calibri; font-size: 13px;" disabled="disabled" />
                    </td>
                    <td class="Name"></td>
                    <td></td>
                </tr>

                <tr>
                    <td class="Name">Buyer</td>
                    <td>
                        <label id="lblBuyer" style="font-family: Calibri; font-size: 13px;"></label>
                    </td>
                    <td class="Name">Style</td>
                    <td>
                        <label id="lblStyle" style="font-family: Calibri; font-size: 13px;"></label>
                    </td>
                    <td class="Name">Key Number</td>
                    <td>
                        <label id="lblKeynumber" style="font-family: Calibri; font-size: 13px;"></label>
                    </td>

                </tr>

                <tr>
                    <td class="Name">Enter Remark&nbsp;</td>
                    <td class="auto-style2">
                        <textarea id="txtareaREmark" style="border: 1px solid #1F96B6; resize: none" rows="3"></textarea>
                    </td>

                </tr>

            </table>

            <table style="margin-top: 0px;">
                <tr>
                    <td colspan="6">

                        <table style="width: 1220px; margin-left: 0px">
                            <tr>
                                <td style="width: 1220px">
                                    <table id="CommonProdutionGRid"></table>
                                    <div id="Pagging"></div>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </div>
        <div id="PopupAwingJobWorkCost" style="display: none">
            <table style="width: 256px; height: 105px;margin-top: -6px;">
                <tr>
                    <td class="Jobcost" style="color: #09F" colspan="2">
                        Sewing Job Work Cost
                        <hr />
                    </td>
                </tr>
                <tr>
                    <td>
                        <label class="Jobcost">Work Type:</label></td>
                    <td>
                        <select id="DllJobwork" style="width: 118px; border: 1px solid #808080;">
                            <option value="Job Work">Job Work</option>
                        </select>
                    </td>
                </tr>
                <tr>
                    <td>
                        <label class="Jobcost">Cost Type: </label>
                    </td>
                    <td>
                        <select id="Dllcosttype" style="width: 118px; border: 1px solid #808080;">
                            <option value="Approx">Approx</option>
                            <option value="Fixed">Fixed</option>
                            <option value="No Billing">No Billing</option>
                        </select>
                    </td>
                </tr>
                <tr>
                    <td>
                        <label class="Jobcost">Job Work Cost </label>
                    </td>
                    <td>
                        <input type="text" id="txtCost" value="0" style="border: 1px solid #808080; width: 60px; text-align:right" onkeypress="return restrictInput(this, event, integerOnly);" />
                        <input type="hidden" id="HtxtoldCost" />
                    </td>
                </tr>
                <tr>
                    <td></td>
                    <td>
                        <input type="button" id="BtnSaveRate" value="Save" class="btnCssPage"/>
                    </td>
                </tr>
            </table>

        </div>
        <div id="grd_ProductionAvg" style="display:none">
            <div style="width:500px;padding-bottom: 5px;">
              <label>Production Avg. (After PP)</label>
                <input type="button"id="btnFinalSave" value="Save & Exit" onclick="return validatePP()" class="FinalSave" />
            </div>
            <table id="grdProductionAvg">
            </table>
            <div id="ProPagging"></div>
        </div>
       
    </form>
</body>
</html>
