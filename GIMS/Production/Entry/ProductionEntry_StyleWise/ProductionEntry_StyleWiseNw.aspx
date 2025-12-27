<%@ Page Language="C#" AutoEventWireup="true" Inherits="Production_Entry_ProductionEntry_StyleWise_ProductionEntry_StyleWiseNw" Codebehind="ProductionEntry_StyleWiseNw.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script src="../../../JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>
    <script src="../../../JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="../../../JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <script src="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <script src="../../../JS/Production/LineWiseEntry/ProdLineWiseEntry-4.5.js"></script>

    <link href="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <link href="../../../JS/Production/Order/jqgrid.css" rel="stylesheet" />
    

    <style>

        .lblhead {
            font-size: 14px;
        }

        .Button {
                font: bold 11px Arial, Helvetica, sans-serif;
                color: #FFFFFF;
                text-align: center;
 
                height: 27px;
                cursor: pointer;
                background: url(../../../images/btn1.png) 0px 0px no-repeat;
                border: 1px solid grey;
        }
        .txtsearch {
            display: block;
            width: 100%;
            height: 34px;
            padding: 6px 12px;
            font-size: 14px;
            line-height: 1.42857;
            color: #555;
            background-color: #FFF;
            background-image: none;
            border: 1px solid #CCC;
            border-radius: 4px;
            box-shadow: 0px 1px 1px rgba(0, 0, 0, 0.075) inset;
            transition: border-color 0.15s ease-in-out 0s, box-shadow 0.15s ease-in-out 0s;
        }

        .selected {
            color: white;
            background: green;
        }

        .ui-dialog .ui-dialog-titlebar {
            position: relative;
            display: none !important;
        } 
        #jqgh_grd_FabricIssue_Edp_Qty,#jqgh_grd_FabricIssue_Prod_Qty,#jqgh_grd_FabricIssue_Final_Avg,#jqgh_grd_FabricIssue_Qty_To_Be_Issue,#jqgh_grd_FabricIssue_Issue_Qty,
        #jqgh_grd_FabricIssue_AbsoluteBal,#jqgh_grd_FabricIssue_Bal_to_Issue,#jqgh_grd_FabricationAVG_AVG,#jqgh_grd_FabricationAVG_consumption_on{
            text-align:right !important;
        }
    </style>

</head>
<body>
    
    <form id="form1" runat="server">
        <div>
            <div align="center" style="background-color: white; color: black; width: 83%;">
                <label id="lblCompany" class="page-header" style="font-weight: bold"></label>
                <br />
                <label id="lbladdress" class="page-header"></label>
                <br />
                <label id="lblPoductionEntry" style="font-weight: bold" class="page-header">PRODUCTION ENTRY </label>
                <label id="lbltype" style="display: none"></label>
                <label id="lblStyleId" style="display: none"></label>
                <label id="lblDepartment" style="display: none"></label>
                <label id="lblStyelID" style="display: none"></label>
                <label id="lblStylesPrintColor" style="display: none"></label>
                <label id="lblColor" style="display: none"></label>
                <label id="lblPrint" style="display: none"></label>
                <label id="lblpono" style="display: none"></label>
                <label id="lblCompareStyle" style="display: none"></label>

                <label id="HPrintId" style="display: none"></label>
                <label id="HColorId" style="display: none"></label>
                <label id="HBalQty" style="display: none"></label>
                <label id="HCurrQty" style="display: none"></label>
                <label id="HStyleId" style="display: none"></label>
                <label id="HPoNo" style="display: none"></label>
                <label id="HParty" style="display: none"></label>
                <label id="HDesc" style="display: none"></label>                
                <label id="HKey_Number" style="display: none"></label>

                <label id="HLike" style="display: none"></label>
                <label id="HUlike" style="display: none"></label>
                <label id="HFabricationUniqueID" style="display: none"></label>
                <input id="HChekPlanValid" type="text" style="display: none" />
                <input id="HdeptId" type="hidden" />
                <input id="HEmbType" type="hidden" />
                <input id="HCountryID" type="hidden" />

            </div>
            <div class="box box-default">
                <div class="box-header with-border">
                    <table>
                        <tr>
                            <td>
                                <label class="header">Permises:</label></td>
                            <td style="width: 19%">
                                <label id="lblPermises" class="lblhead"></label>
                            </td>
                            <td>
                                <label class="header">Line No: </label>
                            </td>
                            <td style="width: 10%">
                                <label id="lblLineNo" class="lblhead"></label>
                            </td>
                            <td>
                                <label class="header">Hour No: </label>
                            </td>
                            <td style="width: 10%">
                                <label id="lblHourNo" class="lblhead"></label>
                            </td>
                            <td>
                                <label class="header">Date :</label></td>
                            <td style="width: 19%">
                                <label id="lblDate" class="lblhead"></label>
                            </td>
                            <td></td>
                            <td></td>
                        </tr>
                    </table>
                </div>
                <div class="box-body" style="margin-top: -12px;">
                    <table>
                        <tr>
                            <td>
                                <input id="TxtStyleWiseSearch" name="TxtStyleWiseSearch" style="margin-left: 74px; width: 97px; height: 14px; display: none" class="txtsearch" placeholder="Search Style" type="text" />
                            </td>
                            <td style="width: 100%;"></td>
                            <td>
                                <input type="button" value="Detail View" class="Button" style="color: white; width: 95px;" id="btnView" />
                            </td>
                            <td>
                                <input type="button" value="Save" class="Button" id="btnSave" style="color: white; width: 95px;" /></td>
                        </tr>
                    </table>
                </div>
            </div>
            <div style="width: 83%;">
                <div class="box-header with-border">
                    <table>
                        <tr>
                            <td colspan="10">
                                <table id="JQGridProductionEntry"></table>
                                <div id="Pagging"></div>
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
        </div>
        <div id="FabricIssue" style="display: none">
            <table>
                <tr><td style="width:895px;font-family:Calibri; font-size:25px;">     <span>Pending Items To Be Issue  </span></td><td> <input type="button" id="BtnClosePndingIss" value="Close" style="width:95px"   class="Button" /></td></tr>
            </table>
           
     
            <table id="grd_FabricIssue"></table>
            <div id="grd_FabricIssuePagging"></div>
        </div>
        <div id="POEntry" style="display: none">
            NO..........................Way
        </div>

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

    </form>
</body>
</html>
