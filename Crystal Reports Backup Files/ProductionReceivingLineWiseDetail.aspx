<%@ Page Language="C#" AutoEventWireup="true" Inherits="Production_New_View_Palla_ProductionReceivingLineWiseDetail" Codebehind="ProductionReceivingLineWiseDetail.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Size  Wise Production Entry</title>
    <script src="../../../../JS/CommnUserControl/jquery-1.7.2.js"></script>    
    <link href="../../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <link href="../../../../JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />
    <link href="../../../../css/CommonProduction/ProductionRecLinewiseDet.css" rel="stylesheet" />

    <script src="../../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>
    <script src="../../../../JS/CommnUserControl/grid.locale-en.js"></script>
    <script src="../../../../JS/CommnUserControl/jquery.jqGrid.min.js"></script>
    <script src="../../../../JS/CommonProduEntry/Palla_JS/ProductionEntryLineWiseDet.js"></script>
    
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <input type="hidden" id="HDeptId" />
            <input type="hidden" id="HKey_Number" />
            <input type="hidden" id="HPrint" />
            <input type="hidden" id="HColor" />
            <input type="hidden" id="HChallanNo" />
            <input type="hidden" id="HPremises" />
            <input type="hidden" id="HChallanDate" />
            <input type="hidden" id="HFabricationUniqueID" />

            <%-- For New validation --%>
          
          
            <input type="hidden" id="HBalQty" />
            <input type="hidden" id="HStyleId" />
            <input type="hidden" id="HCurrQty" />
            <input type="hidden" id="HPoNo" />
            <input type="hidden" id="HParty" />
            <input type="hidden" id="HDesc" />
                <input type="hidden" id="HChekPlanValid"  />

            <table style="width: 1016px">
                <tr>
                    <td colspan="7" class="MainHeading">Size  Wise Production Entry</td>
                </tr>

                <tr>
                    <td class="Heading" style="width: 600px">Line No :
                        <label id="lblLineNo"></label>
                        &nbsp;&nbsp; | &nbsp;&nbsp;Hour No :
                        <label id="lblHourNo"></label>
                    </td>
                    <td class="Heading"></td>
                    <td class="Heading"></td>
                    <td>&nbsp;</td>
                    <td></td>
                    <td></td>
                    <td style="width: 300px" align="right">
                        <input type="button" value="Save" class="Button" id="BtnSave" />
                        <input type="button" value="Delete" class="Button" id="BtnDelete" />
                    </td>
                </tr>

                <tr>
                    <td colspan="7">
                        <table id="ProductionGrid"></table>
                        <div id="ProductionGridPaging"></div>
                    </td>
                </tr>
            </table>


            <div id="FabricationAVG" style="display: none">
                <table>
                    <tr>
                        <td style="width: 800px; font-family: Calibri; font-size: 25px;"><span>Fabrication AVG</span></td>
                        <td>
                            <input type="button" id="BtnSaveFabAVG" value="Save" style="width: 95px" class="Button" /></td>

                        <td>
                            <input type="button" id="BtnCloseFabAVG" value="Close" style="width: 95px" class="Button" /></td>
                    </tr>
                </table>


                <table id="grd_FabricationAVG"></table>
                <div id="grd_FabricationAVGgpaging"></div>
            </div>

            <div id="FabricIssue" style="display: none">
                <table>
                    <tr>
                        <td style="width: 895px; font-family: Calibri; font-size: 25px;"><span>Pending Items To Be Issue  </span></td>
                        <td>
                            <input type="button" id="BtnClosePndingIss" value="Close" style="width: 95px" class="Button" /></td>
                    </tr>
                </table>


                <table id="grd_FabricIssue"></table>
                <div id="grd_FabricIssuePagging"></div>
            </div>
        </div>
    </form>
</body>
</html>
