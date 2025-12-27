<%@ Control Language="C#" AutoEventWireup="true" CodeFile="UC_StockReport.ascx.cs" Inherits="Test_UC_StockReport" %>

<link href="Styles/bootstrap.min.css" rel="stylesheet" />
<script src="JS/StockReport/bootstrap.min.js" type="text/javascript"></script>
<script src="JS/StockReport/jquery.min.js" type="text/javascript"></script>
<link href="Styles/StockReport.css" rel="stylesheet" />
<script src="JS/FabReqJs/jquery-1.7.2.js" type="text/javascript"></script>
<script src="JS/StockReport/StockReport.js" type="text/javascript"></script>
<link href="JS/FabReqJs/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
<script src="JS/FabReqJs/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>

<table style="max-width: 1000px; min-width: 750px" width="100%" class="table">
    <tr>
        <td colspan="6">
            <center>
                <input type="hidden" id="HScannedKeyNumber" />
                <input id="RDAssorted" type="radio" value="1" name="AssFav" checked="checked" />
                <label class="lblrd">Process</label>
                <input id="RDFabric" type="radio" value="0" name="AssFav" />
                <label class="lblrd">Grey</label>
            </center>
        </td>
        <td style="width: 100px; text-align: right">Bar Code:
        </td>
        <td>

            <input type="password" id="TxtScanned" />


        </td>

    </tr>
    <tr>
        <td class="HeadrStyle">Type
        </td>
        <td class="HeadrStyle"><span style="margin-left: 22px;">Process</span>
        </td>
        <td class="HeadrStyle">Premises
        </td>
        <td class="HeadrStatus">
            <label id="lblStatus">Status</label>
        </td>
        <td class="HeadrStyle">From Date
        </td>
        <td class="HeadrStyle">To Date
        </td>
        <td class="HeadrStyle">Buyer
        </td>
        <td class="HeadrStyle">Fabric
        </td>


    </tr>
    <tr>
        <td>
            <select id="DDLType" class="DropDown">
                <option value="0">Fresh</option>
                <option value="1" selected="selected">Reusable</option>
                <option value="2">Dead</option>
                <option value="3">Liability</option>
                <option value="4">Assorted</option>

            </select>
        </td>
        <td>

            <select id="DDLProcess" class="DropDown" style="width: 118px; float: right; top: 1px; left: 2px;" onchange="BindReport();">
                <option value="">-Select-</option>
            </select>

        </td>
        <td style="width: 115px">
            <select id="DDLPremises" class="DropDown" style="width: 113px;">
                <option value=""></option>
            </select>
        </td>
        <td>
            <select id="DDLStatus" class="DropDown">
                <option value="5"></option>
                <option value="0">UnShipped</option>
                <option value="1" selected="selected">Shipped</option>
            </select>
        </td>

        <td>
            <input type="text" id="TxtFromDate" style="width: 80px; font-size: 12px; margin-left: 4px; border: 1px solid #808080; height: 23px;" />
        </td>
        <td>
            <input type="text" id="TxtToDate" style="width: 80px; font-size: 12px; border: 1px solid #808080; height: 23px;" />
        </td>

        <td style="width: 154px">
            <div id="DivStyle">
                <div id="DDL_ALLKey1" class="input-group" style="width: 144px;">
                    <select id="DDLBuyer" class="DropDown">
                        <option value="0"></option>
                    </select>

                    <div id="DDL_ALLKey" class="Stylemultiselect" style="background-color: whitesmoke; display: none; width: 144px; height: 164px; margin-left: 3px; border: 1px solid #DCDCDC; margin-top: 0px; z-index: 9999990; position: absolute;">
                        <table style="margin-top: 6px;">
                            <tr>
                                <td style="height: 35px;">
                                    <label class="lblSlide">Style:</label>
                                    <select id="DDLStyle" class="DropDownSlide">
                                        <option value="0"></option>
                                    </select>

                                </td>
                            </tr>
                            <tr>
                                <td style="height: 35px;">
                                    <label class="lblSlide">Key Number:</label>
                                    <select id="DDLKeyNo" class="DropDownSlide">
                                        <option value=""></option>
                                    </select>
                                </td>
                            </tr>

                        </table>
                    </div>
                </div>
            </div>
        </td>

        <td>
            <div id="DivFabric">
                <div class="input-group" style="width: 144px;">
                    <select id="DDLFabric" class="DropDown">
                        <option value="0"></option>
                    </select>
                </div>
                <div id="DDL_ALL" class="Stylemultiselect" style="background-color: whitesmoke; display: none; width: 144px; height: 164px; margin-left: 3px; border: 1px solid #DCDCDC; margin-top: 0px; z-index: 9990; position: absolute;">
                    <table style="margin-top: 6px;">
                        <tr>
                            <td style="height: 35px;">
                                <label class="lblSlide">Print:</label>
                                <select id="DDLPrint" class="DropDownSlide">
                                    <option value="0"></option>
                                </select>
                            </td>
                        </tr>
                        <tr>
                            <td style="height: 35px;">
                                <label class="lblSlide">Color:</label>
                                <select id="DDLColor" class="DropDownSlide">
                                    <option value="0"></option>
                                </select>
                            </td>
                        </tr>
                        <tr>
                            <td style="height: 35px;">
                                <label class="lblSlide">Quality:</label>
                                <select id="DDLQuality" class="DropDownSlide">
                                    <option value="0"></option>
                                </select>
                            </td>
                        </tr>
                    </table>




                </div>
            </div>

        </td>


    </tr>

</table>

<table id="TblStockReport" width="100%" style="max-width: 1000px; min-width: 750px; margin-top: -5px;" class="table">
    <tr>
        <td><b>#</b> </td>
        <td id="Imgaetd"></td>
        <td style="width: 280px;"><b>Material </b></td>
        <td style="width: 150px;"><b>Process</b></td>
        <td style="width: 250px;"><b>Print/Color</b></td>
        <td style="width: 150px;"><b>Rack No/Bin No </b></td>
        <td style="text-align: right; width: 150px;"><b>Qty</b></td>
        <td style="text-align: right; width: 50px;"></td>
    </tr>
</table>
<div class="DivOpen" style="display: none">
    <img alt="ImgeOpen" src="images/No_Image_Available.png" style="width: 215px; height: 215px; border-radius: 0px;" id="Imge1Open" />
</div>
