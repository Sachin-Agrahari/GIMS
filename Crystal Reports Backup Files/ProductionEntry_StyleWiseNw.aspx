<%@ Page Language="C#" AutoEventWireup="true" Inherits="Production_New_View_Palla_LineWise_ProductionEntry_StyleWiseNw" Codebehind="ProductionEntry_StyleWiseNw.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script src="../../../../JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>
    <script src="../../../../JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="../../../../JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <script src="../../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>    
    <script src="../../../../JS/CommonProduEntry/Palla_JS/ProdLineWiseEntry-1.9.js"></script>
    <link href="../../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <link href="../../../../JS/Production/Order/jqgrid.css" rel="stylesheet" />
    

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
    background: url(../../../../images/btn1.png) 0px 0px no-repeat;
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
                <input id="HQKey_Number" type="hidden" />



            </div>
            <div class="box box-default">
                <div class="box-header with-border">
                    <table style="width:1120px">
                        <tr>
                            <td style="width: 3%;">
                                <label class="header">Premises:</label></td>
                            <td style="width: 5%;text-align:left">
                                <label id="lblPermises" class="lblhead"></label>
                            </td>
                            <td style="width: 3%;">
                                <label class="header">Line No: </label>
                            </td>
                            <td style="width:5%;text-align:left">
                                <label id="lblLineNo" class="lblhead"></label>
                            </td>
                            <td style="width: 3%;">
                                <label class="header">Hour No: </label>
                            </td>
                            <td style="width: 5%;text-align:left">
                                <label id="lblHourNo" class="lblhead"></label>
                            </td>
                            <td style="width: 3%;">
                                <label class="header">Date :</label></td>
                            <td style="width: 5%;text-align:left">
                                <label id="lblDate" class="lblhead"></label>
                            </td>
                            <td style="width: 1%">  
                                 <input type="button" value="Detail View" class="Button" style="color: white; width: 95px; display:none" id="btnView" />
                                  <input type="button" value="Save" class="Button" id="btnSave" style="color: white; width: 95px;" />
                            </td>
                        </tr>
                    </table>
                </div>
                <div class="box-body" style="margin-top: -8px;">
                    <table>
                        <tr>
                            <td>
                                <input id="TxtStyleWiseSearch" name="TxtStyleWiseSearch" style="margin-left: 74px; width: 97px; height: 14px; display: none" class="txtsearch" placeholder="Search Style" type="text" />
                            </td>
                            <td style="width: 100%;"></td>
                            <td>
                             
                            </td>
                            <td>
                              </td>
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
