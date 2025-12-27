<%@ Page Language="C#" AutoEventWireup="true" Inherits="Production_Report_ProductionDetails_ProductionDetails_aj" Codebehind="ProductionDetails_aj.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script src="../../JS/CommnUserControl/Angular/Angular.js"></script>
    <script src="../../JS/CommnUserControl/Angular/dirPagination.js"></script>
    <script src="../../JS/CommnUserControl/Angular/angular-filter.js"></script>
    <script src="../../JS/CommnUserControl/Angular/JQuery.js"></script>
    <script src="../../JS/Report/OrderReport/OrderReport_js.js"></script>
    <script src="../../JS/CommnUserControl/Angular/Bootstrap.js"></script>
    <link type="text/css" href="../DrillDownReport/_assets/css/thickbox.css" rel="stylesheet" />

</head>
<body>
    <form id="form1" runat="server">
        <div>
            <table class="MasterTable_Vista" id="ProductionDetailsUC1_GV_BomDtlsProduction_ctl00" style="width: 100%; border-collapse: collapse; table-layout: auto; empty-cells: show;" cellspacing="0" border="0">        
                <thead>
                    <tr>
                        <th scope="col" class="GridHeader_Vista" style="border-color: Gray; border-width: 1px; border-style: Solid; font-weight: bold;">Production</th>
                        <th scope="col" class="GridHeader_Vista" style="border-color: Gray; border-width: 1px; border-style: Solid; font-weight: bold; text-align: right;">
                            <table style="text-align: center" width="150px">
                                <colgroup>
                                    <col>
                                    <col>
                                </colgroup>
                                <tbody>
                                    <tr>
                                        <td colspan="2">Allocated
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 75px; padding-right: 20px;" align="right">Value
                                        </td>
                                        <td style="width: 75px; padding-right: 20px;" align="right">%
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </th>
                        <th scope="col" class="GridHeader_Vista" style="border-color: Gray; border-width: 1px; border-style: Solid; font-weight: bold;">
                            <table style="text-align: center" width="150px">
                                <tbody>
                                    <tr>
                                        <td colspan="2">Actual
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 75px; padding-right: 20px;" align="right">Value
                                        </td>
                                        <td style="width: 75px; padding-right: 20px;" align="right">%
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </th>
                        <th scope="col" class="GridHeader_Vista" style="border-color: Gray; border-width: 1px; border-style: Solid; font-weight: bold;">
                            <table style="text-align: center" width="60px">
                                <tbody>
                                    <tr>
                                        <td colspan="2">WIP
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">As Per IE
                                        </td>

                                    </tr>
                                </tbody>
                            </table>
                        </th>
                    </tr>
                </thead>
                <tfoot>
                    <tr class="GridFooter_Vista" style="color: White; background-color: #666666;">
                        <td style="border-color: Gray; border-width: 1px; border-style: Solid; font-weight: bold;">
                            Total :
                        </td>
                        <td style="border-color: Gray; border-width: 1px; border-style: Solid; font-weight: bold;" align="right">
                            <div style="padding-left: 0px; text-align: right; width: 60px; float: left;">
                                175.00
                            </div>
                            <div style="padding-left: 5px; text-align: right; width: 70px; float: left;">
                                3.71
                            </div>
                        </td>
                        <td style="border-color: Gray; border-width: 1px; border-style: Solid;">
                            <div style="padding-left: 0px; text-align: right; width: 60px; float: left;">
                                131.88
                            </div>
                            <div style="padding-left: 5px; text-align: right; width: 70px; float: left;">
                                13.25
                            </div>
                        </td>
                        <td style="border-color: Gray; border-width: 1px; border-style: Solid;">&nbsp;</td>
                    </tr>
                </tfoot>
                <tbody>
                    <tr class="GridRow_Vista" id="ProductionDetailsUC1_GV_BomDtlsProduction_ctl00__0">
                        <td style="border-color: Gray; border-width: 1px; border-style: Solid; width: 250px;" align="left">
                            <span id="ProductionDetailsUC1_GV_BomDtlsProduction_ctl00_ctl04_lblProduction">CUTTING</span>
                        </td>
                        <td style="border-color: Gray; border-width: 1px; border-style: Solid;" align="right">
                            <div style="padding-left: 0px; text-align: right; width: 60px; float: left;">
                                <input type="hidden" name="ProductionDetailsUC1$GV_BomDtlsProduction$ctl00$ctl04$hdn_Rate" id="ProductionDetailsUC1_GV_BomDtlsProduction_ctl00_ctl04_hdn_Rate" value="5.00">
                                <span id="ProductionDetailsUC1_GV_BomDtlsProduction_ctl00_ctl04_lblRate">5.00</span>
                            </div>
                            <div style="padding-left: 5px; text-align: right; width: 70px; float: left;">
                                <span id="ProductionDetailsUC1_GV_BomDtlsProduction_ctl00_ctl04_lblCost">0.00</span>
                            </div>
                        </td>
                        <td style="border-color: Gray; border-width: 1px; border-style: Solid;">
                            <div style="padding-left: 0px; text-align: right; width: 60px; float: left;">
                                <a id="ProductionDetailsUC1_GV_BomDtlsProduction_ctl00_ctl04_lnkActual" href="javascript:__doPostBack('ProductionDetailsUC1$GV_BomDtlsProduction$ctl00$ctl04$lnkActual','')">9.85</a>
                            </div>
                            <div style="padding-left: 5px; text-align: right; width: 70px; float: left;">
                                <span id="ProductionDetailsUC1_GV_BomDtlsProduction_ctl00_ctl04_lbActualPr">0.99</span>
                            </div>
                        </td>
                        <td style="border-color: Gray; border-width: 1px; border-style: Solid;">
                            <div style="text-align: right; padding-right: 7px">
                                <a id="ProductionDetailsUC1_GV_BomDtlsProduction_ctl00_ctl04_lnkWIP" href="javascript:__doPostBack('ProductionDetailsUC1$GV_BomDtlsProduction$ctl00$ctl04$lnkWIP','')">757</a>
                            </div>
                            <input type="hidden" name="ProductionDetailsUC1$GV_BomDtlsProduction$ctl00$ctl04$HKey_Number" id="ProductionDetailsUC1_GV_BomDtlsProduction_ctl00_ctl04_HKey_Number" value="19-3085">
                        </td>
                    </tr>
                    <tr class="GridAltRow_Vista" id="ProductionDetailsUC1_GV_BomDtlsProduction_ctl00__1">
                        <td style="border-color: Gray; border-width: 1px; border-style: Solid; width: 250px;" align="left">
                            <span id="ProductionDetailsUC1_GV_BomDtlsProduction_ctl00_ctl06_lblProduction">SEWING</span>
                        </td>
                        <td style="border-color: Gray; border-width: 1px; border-style: Solid;" align="right">
                            <div style="padding-left: 0px; text-align: right; width: 60px; float: left;">
                                <input type="hidden" name="ProductionDetailsUC1$GV_BomDtlsProduction$ctl00$ctl06$hdn_Rate" id="ProductionDetailsUC1_GV_BomDtlsProduction_ctl00_ctl06_hdn_Rate" value="130.00">
                                <span id="ProductionDetailsUC1_GV_BomDtlsProduction_ctl00_ctl06_lblRate">130.00</span>
                            </div>
                            <div style="padding-left: 5px; text-align: right; width: 70px; float: left;">
                                <span id="ProductionDetailsUC1_GV_BomDtlsProduction_ctl00_ctl06_lblCost">0.00</span>
                            </div>
                        </td>
                        <td style="border-color: Gray; border-width: 1px; border-style: Solid;">
                            <div style="padding-left: 0px; text-align: right; width: 60px; float: left;">
                                <a id="ProductionDetailsUC1_GV_BomDtlsProduction_ctl00_ctl06_lnkActual" href="javascript:__doPostBack('ProductionDetailsUC1$GV_BomDtlsProduction$ctl00$ctl06$lnkActual','')">0.00</a>
                            </div>
                            <div style="padding-left: 5px; text-align: right; width: 70px; float: left;">
                                <span id="ProductionDetailsUC1_GV_BomDtlsProduction_ctl00_ctl06_lbActualPr">0.00</span>
                            </div>
                        </td>
                        <td style="border-color: Gray; border-width: 1px; border-style: Solid;">
                            <div style="text-align: right; padding-right: 7px">
                                <a id="ProductionDetailsUC1_GV_BomDtlsProduction_ctl00_ctl06_lnkWIP" href="javascript:__doPostBack('ProductionDetailsUC1$GV_BomDtlsProduction$ctl00$ctl06$lnkWIP','')">0</a>
                            </div>
                            <input type="hidden" name="ProductionDetailsUC1$GV_BomDtlsProduction$ctl00$ctl06$HKey_Number" id="ProductionDetailsUC1_GV_BomDtlsProduction_ctl00_ctl06_HKey_Number" value="19-3085">
                        </td>
                    </tr>
                    <tr class="GridRow_Vista" id="ProductionDetailsUC1_GV_BomDtlsProduction_ctl00__2">
                        <td style="border-color: Gray; border-width: 1px; border-style: Solid; width: 250px;" align="left">
                            <span id="ProductionDetailsUC1_GV_BomDtlsProduction_ctl00_ctl08_lblProduction">Fabrication (J)</span>
                        </td>
                        <td style="border-color: Gray; border-width: 1px; border-style: Solid;" align="right">
                            <div style="padding-left: 0px; text-align: right; width: 60px; float: left;">
                                <input type="hidden" name="ProductionDetailsUC1$GV_BomDtlsProduction$ctl00$ctl08$hdn_Rate" id="ProductionDetailsUC1_GV_BomDtlsProduction_ctl00_ctl08_hdn_Rate" value="0.00">
                                <span id="ProductionDetailsUC1_GV_BomDtlsProduction_ctl00_ctl08_lblRate">0.00</span>
                            </div>
                            <div style="padding-left: 5px; text-align: right; width: 70px; float: left;">
                                <span id="ProductionDetailsUC1_GV_BomDtlsProduction_ctl00_ctl08_lblCost">0.00</span>
                            </div>
                        </td>
                        <td style="border-color: Gray; border-width: 1px; border-style: Solid;">
                            <div style="padding-left: 0px; text-align: right; width: 60px; float: left;">
                                <a id="ProductionDetailsUC1_GV_BomDtlsProduction_ctl00_ctl08_lnkActual" href="javascript:__doPostBack('ProductionDetailsUC1$GV_BomDtlsProduction$ctl00$ctl08$lnkActual','')">76.80</a>
                            </div>
                            <div style="padding-left: 5px; text-align: right; width: 70px; float: left;">
                                <span id="ProductionDetailsUC1_GV_BomDtlsProduction_ctl00_ctl08_lbActualPr">7.72</span>
                            </div>
                        </td>
                        <td style="border-color: Gray; border-width: 1px; border-style: Solid;">
                            <div style="text-align: right; padding-right: 7px">
                                <a id="ProductionDetailsUC1_GV_BomDtlsProduction_ctl00_ctl08_lnkWIP" href="javascript:__doPostBack('ProductionDetailsUC1$GV_BomDtlsProduction$ctl00$ctl08$lnkWIP','')">757</a>
                            </div>
                            <input type="hidden" name="ProductionDetailsUC1$GV_BomDtlsProduction$ctl00$ctl08$HKey_Number" id="ProductionDetailsUC1_GV_BomDtlsProduction_ctl00_ctl08_HKey_Number" value="19-3085">
                        </td>
                    </tr>
                    <tr class="GridAltRow_Vista" id="ProductionDetailsUC1_GV_BomDtlsProduction_ctl00__3">
                        <td style="border-color: Gray; border-width: 1px; border-style: Solid; width: 250px;" align="left">
                            <span id="ProductionDetailsUC1_GV_BomDtlsProduction_ctl00_ctl10_lblProduction">WASHING</span>
                        </td>
                        <td style="border-color: Gray; border-width: 1px; border-style: Solid;" align="right">
                            <div style="padding-left: 0px; text-align: right; width: 60px; float: left;">
                                <input type="hidden" name="ProductionDetailsUC1$GV_BomDtlsProduction$ctl00$ctl10$hdn_Rate" id="ProductionDetailsUC1_GV_BomDtlsProduction_ctl00_ctl10_hdn_Rate" value="5.00">
                                <span id="ProductionDetailsUC1_GV_BomDtlsProduction_ctl00_ctl10_lblRate">5.00</span>
                            </div>
                            <div style="padding-left: 5px; text-align: right; width: 70px; float: left;">
                                <span id="ProductionDetailsUC1_GV_BomDtlsProduction_ctl00_ctl10_lblCost">0.00</span>
                            </div>
                        </td>
                        <td style="border-color: Gray; border-width: 1px; border-style: Solid;">
                            <div style="padding-left: 0px; text-align: right; width: 60px; float: left;">
                                <a id="ProductionDetailsUC1_GV_BomDtlsProduction_ctl00_ctl10_lnkActual" href="javascript:__doPostBack('ProductionDetailsUC1$GV_BomDtlsProduction$ctl00$ctl10$lnkActual','')">3.70</a>
                            </div>
                            <div style="padding-left: 5px; text-align: right; width: 70px; float: left;">
                                <span id="ProductionDetailsUC1_GV_BomDtlsProduction_ctl00_ctl10_lbActualPr">0.37</span>
                            </div>
                        </td>
                        <td style="border-color: Gray; border-width: 1px; border-style: Solid;">
                            <div style="text-align: right; padding-right: 7px">
                                <a id="ProductionDetailsUC1_GV_BomDtlsProduction_ctl00_ctl10_lnkWIP" href="javascript:__doPostBack('ProductionDetailsUC1$GV_BomDtlsProduction$ctl00$ctl10$lnkWIP','')">752</a>
                            </div>
                            <input type="hidden" name="ProductionDetailsUC1$GV_BomDtlsProduction$ctl00$ctl10$HKey_Number" id="ProductionDetailsUC1_GV_BomDtlsProduction_ctl00_ctl10_HKey_Number" value="19-3085">
                        </td>
                    </tr>
                    <tr class="GridRow_Vista" id="ProductionDetailsUC1_GV_BomDtlsProduction_ctl00__4">
                        <td style="border-color: Gray; border-width: 1px; border-style: Solid; width: 250px;" align="left">
                            <span id="ProductionDetailsUC1_GV_BomDtlsProduction_ctl00_ctl12_lblProduction">FINISHING</span>
                        </td>
                        <td style="border-color: Gray; border-width: 1px; border-style: Solid;" align="right">
                            <div style="padding-left: 0px; text-align: right; width: 60px; float: left;">
                                <input type="hidden" name="ProductionDetailsUC1$GV_BomDtlsProduction$ctl00$ctl12$hdn_Rate" id="ProductionDetailsUC1_GV_BomDtlsProduction_ctl00_ctl12_hdn_Rate" value="35.00">
                                <span id="ProductionDetailsUC1_GV_BomDtlsProduction_ctl00_ctl12_lblRate">35.00</span>
                            </div>
                            <div style="padding-left: 5px; text-align: right; width: 70px; float: left;">
                                <span id="ProductionDetailsUC1_GV_BomDtlsProduction_ctl00_ctl12_lblCost">3.71</span>
                            </div>
                        </td>
                        <td style="border-color: Gray; border-width: 1px; border-style: Solid;">
                            <div style="padding-left: 0px; text-align: right; width: 60px; float: left;">
                                <a id="ProductionDetailsUC1_GV_BomDtlsProduction_ctl00_ctl12_lnkActual" href="javascript:__doPostBack('ProductionDetailsUC1$GV_BomDtlsProduction$ctl00$ctl12$lnkActual','')">40.40</a>
                            </div>
                            <div style="padding-left: 5px; text-align: right; width: 70px; float: left;">
                                <span id="ProductionDetailsUC1_GV_BomDtlsProduction_ctl00_ctl12_lbActualPr">4.06</span>
                            </div>
                        </td>
                        <td style="border-color: Gray; border-width: 1px; border-style: Solid;">
                            <div style="text-align: right; padding-right: 7px">
                                <a id="ProductionDetailsUC1_GV_BomDtlsProduction_ctl00_ctl12_lnkWIP" href="javascript:__doPostBack('ProductionDetailsUC1$GV_BomDtlsProduction$ctl00$ctl12$lnkWIP','')">735</a>
                            </div>
                            <input type="hidden" name="ProductionDetailsUC1$GV_BomDtlsProduction$ctl00$ctl12$HKey_Number" id="ProductionDetailsUC1_GV_BomDtlsProduction_ctl00_ctl12_HKey_Number" value="19-3085">
                        </td>
                    </tr>
                    <tr class="GridAltRow_Vista" id="ProductionDetailsUC1_GV_BomDtlsProduction_ctl00__5">
                        <td style="border-color: Gray; border-width: 1px; border-style: Solid; width: 250px;" align="left">
                            <span id="ProductionDetailsUC1_GV_BomDtlsProduction_ctl00_ctl14_lblProduction">PACKING</span>
                        </td>
                        <td style="border-color: Gray; border-width: 1px; border-style: Solid;" align="right">
                            <div style="padding-left: 0px; text-align: right; width: 60px; float: left;">
                                <input type="hidden" name="ProductionDetailsUC1$GV_BomDtlsProduction$ctl00$ctl14$hdn_Rate" id="ProductionDetailsUC1_GV_BomDtlsProduction_ctl00_ctl14_hdn_Rate">
                                <span id="ProductionDetailsUC1_GV_BomDtlsProduction_ctl00_ctl14_lblRate"></span>
                            </div>
                            <div style="padding-left: 5px; text-align: right; width: 70px; float: left;">
                                <span id="ProductionDetailsUC1_GV_BomDtlsProduction_ctl00_ctl14_lblCost"></span>
                            </div>
                        </td>
                        <td style="border-color: Gray; border-width: 1px; border-style: Solid;">
                            <div style="padding-left: 0px; text-align: right; width: 60px; float: left;">
                                <a id="ProductionDetailsUC1_GV_BomDtlsProduction_ctl00_ctl14_lnkActual" href="javascript:__doPostBack('ProductionDetailsUC1$GV_BomDtlsProduction$ctl00$ctl14$lnkActual','')">1.13</a>
                            </div>
                            <div style="padding-left: 5px; text-align: right; width: 70px; float: left;">
                                <span id="ProductionDetailsUC1_GV_BomDtlsProduction_ctl00_ctl14_lbActualPr">0.11</span>
                            </div>
                        </td>
                        <td style="border-color: Gray; border-width: 1px; border-style: Solid;">
                            <div style="text-align: right; padding-right: 7px">
                                <a id="ProductionDetailsUC1_GV_BomDtlsProduction_ctl00_ctl14_lnkWIP" href="javascript:__doPostBack('ProductionDetailsUC1$GV_BomDtlsProduction$ctl00$ctl14$lnkWIP','')">731</a>
                            </div>
                            <input type="hidden" name="ProductionDetailsUC1$GV_BomDtlsProduction$ctl00$ctl14$HKey_Number" id="ProductionDetailsUC1_GV_BomDtlsProduction_ctl00_ctl14_HKey_Number" value="19-3085">
                        </td>
                    </tr>
                </tbody>
            </table>

        </div>
    </form>
</body>
</html>
