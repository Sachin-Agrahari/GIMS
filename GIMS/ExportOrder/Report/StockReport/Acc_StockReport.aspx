<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="ExportOrder_Report_StockReport_StockAccReport_Master" Codebehind="Acc_StockReport.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <link href="../../../css/StockReport_css/bootstrap.min.css" rel="stylesheet" />
    <link href="../../../css/StockReport_css/Acc_StockReport-1.0.css" rel="stylesheet" />
    <script src="../../../JS/CommnUserControl/jquery-1.7.2.js"></script>
    <script src="../../../JS/StockReport/Acc_StockReport-1.2.js"></script>
    <link href="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" type="text/css" />
    <script src="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div>
        <center>
                    <input type="hidden" id="HAllSelType" value="1" />
                <input type="hidden" id="IPLogin" />
                <input type="hidden" id="HSortBy" />
                <input type="hidden" id="HSortType" />
                <input type="hidden" id="HOldId" />
                <input type="hidden" id="HLogin" />
             <div id="DvPendingcart" class="CpendingChallan" style="display: none;">
                    <table width="100%" border="1" cellpadding="0" cellspacing="0">
                        <tr>
                            <td style="float: right; border: none;" colspan="3">
                                <input type="button" id="BtnPendingCart" style="width: 55px; height: 25px; background-color: #6395E0; color: white" value="Save" />

                                <input type="button" id="BtnCancelCart" style="width: 55px; height: 25px; background-color: #6395E0; color: white" value="Discart" />

                            </td>

                        </tr>

                    </table>
                    <div style="height: 200px; width: 100%; overflow-y: auto">
                        <table id="TblPendingCart" border="1" cellpadding="0" cellspacing="0" width="100%">
                        </table>
                    </div>
                </div>

                <table style="max-width: 1000px; min-width: 750px" width="100%" class="table">
                    <%-- <tr>
                    <td colspan="8">
                        <hr />

                    </td>
                </tr>--%>
                    <tr>
                        <td colspan="8">
                            <table>
                                <tr>
                                    <td style="width: 148px">
                                        <input type="hidden" id="HScannedKeyNumber" />
                                        <input id="RDAssorted" type="radio" value="1" name="AssFav" checked="checked" />
                                        <label class="lblrd">Process</label>
                                        <input id="RDFabric" type="radio" value="0" name="AssFav" />
                                        <label class="lblrd">Grey</label>
                                    </td>
                                    <td class="HeadrStyle">

                                        <label id="lblStatus">Status</label></td>
                                    <td>

                                        <select id="DDLStatus" class="DropDown" name="D3">
                                            <option value="5" selected="selected"></option>
                                            <option value="0">UnShipped</option>
                                            <option value="1">Shipped</option>
                                        </select>

                                    </td>
                                    <td style="width: 73px" class="HeadrStyle">From Date</td>
                                    <td>

                                        <input type="text" id="TxtFromDate" style="width: 80px; font-size: 12px; margin-left: 4px; border: 1px solid #808080; height: 23px;" /></td>
                                    <td style="width: 55px" class="HeadrStyle">To Date</td>
                                    <td>

                                        <input type="text" id="TxtToDate" style="width: 80px; font-size: 12px; border: 1px solid #808080; height: 23px;" /></td>
                                    <td style="width: 70px" class="HeadrStyle">Bar Code:
                                    </td>
                                    <td style="width: 100px">

                                        <input id="TxtScanned" type="password" />
                                    </td>
                                    <td>
                                        <input id="BtnSketch" title="Catalogue" type="button" value="Catalogue" class="Normalbutton" />
                                        <input id="BtnExcel" type="button" value="Excel" title="Excel" class="Normalbutton" style="width: 50px; padding-left: 10px !important" />
                                    </td>
                                </tr>
                            </table>

                        </td>



                    </tr>

                    <tr>
                        <td class="HeadrStyle">Type
                        </td>
                        <td class="HeadrStyle"><span style="margin-left: 22px;">Process</span>
                        </td>
                        <td class="HeadrStyle">Premises
                        </td>                   
                        <td class="HeadrStyle">Buyer
                        </td>
                        <td class="HeadrStyle">Accessory
                        </td>
                         <td class="HeadrStyle">Search
                        </td>
                        <td class="HeadrStyle">&nbsp;</td>
                        <td class="HeadrStyle">&nbsp;</td>


                    </tr>
                    <tr>
                        <td>


                            <div id="HideShow">
                                <div class="select-editable" style="width: 118px; border-radius: 3px; border: 1px solid gray;">
                                    <select id="DDLMType" name="D2" style="width: 120px; border-radius: 3px; height: 25px; border-bottom: 1px solid gray; border-top: 1px solid gray; border-left: 1px solid gray">
                                         <option style="display: none"></option>
                                    </select>
                                    <input id="txtType" type="text" />
                                </div>
                                <div id="DDL_Type" class="Typemultiselect" style="width: 119px; height: 285px; margin-top: 0px; z-index: 9990; position: absolute; display: none">
                                    <div id="DDLType" style="width: 120px; height: 285px; overflow: auto; z-index: 9990; margin-left: 2px; text-align: left; position: relative; font-family: Calibri; font-size: 13px">
                                        <input id="TypeSelAll" onchange="CheckedAll();" type="checkbox" />
                                        Select All<br />
                                        <input id="TypeSample" type="checkbox" value="5" class='cType' checked="checked" onchange="ChangeTypeItem();" />
                                        Sample<br />                                   
                                        <input id="TypeAssorted" type="checkbox" value="1" class='cType' onchange="ChangeTypeItem();" />
                                        Assorted<br />               
                                        <input id="TypeLiability" type="checkbox" value="3" class='cType' onchange="ChangeTypeItem();" />
                                        Liability<br />
                                    </div>
                                </div>
                            </div>

                        </td>
                        <td>

                            <select id="DDLProcess" class="DropDown" style="width: 118px; float: right; top: 1px; left: 2px;">
                                <option value="">-Select-</option>
                            </select>

                        </td>
                        <td style="width: 115px">
                            <select id="DDLPremises" class="DropDown" style="width: 113px;">
                                <option value=""></option>
                                <option value="SS236MAN" selected="selected">STORE A</option>
                            </select>
                        </td>

                        <td>
                            <div id="DivStyle">
                                <div id="DDL_ALLKey1" class="input-group" style="width: 144px;">
                                    <select id="DDLBuyer" class="DropDown" name="D5">
                                        <option value="0"></option>
                                    </select>
                                    <div id="DDL_ALLKey" class="Stylemultiselect" style="background-color: whitesmoke; display: none; width: 144px; height: 164px; margin-left: 3px; border: 1px solid #DCDCDC; margin-top: 0px; z-index: 9999990; position: absolute;">
                                        <table style="margin-top: 6px;">
                                            <tr>
                                                <td style="height: 35px;">
                                                    <label class="lblSlide">
                                                        Style:</label>
                                                    <select id="DDLStyle" class="DropDownSlide" name="D6">
                                                        <option value="0"></option>
                                                    </select>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="height: 35px;">
                                                    <label class="lblSlide">
                                                        Key Number:</label>
                                                    <select id="DDLKeyNo" class="DropDownSlide" name="D7">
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
                                    <select id="DDLAccessory" class="DropDown" name="D8">
                                        <option value="0"></option>
                                    </select>
                                </div>
                                <div id="DDL_ALL" class="Stylemultiselect" style="background-color: whitesmoke; display: none; width: 144px; height: 164px; margin-left: 3px; border: 1px solid #DCDCDC; margin-top: 0px; z-index: 9990; position: absolute;">
                                    <table style="margin-top: 6px;">
                                        <tr>
                                            <td style="height: 35px;">
                                                <label class="lblSlide">
                                                    Type:</label>
                                                <select id="DDLAccType" class="DropDownSlide" name="D9">
                                                    <option value="0"></option>
                                                </select>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="height: 35px;">
                                                <label class="lblSlide">
                                                    Size:</label>
                                                <select id="DDLSize" class="DropDownSlide" name="D10">
                                                    <option value="0"></option>
                                                </select>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="height: 35px;">
                                                <label class="lblSlide">
                                                    Colour:</label>
                                                <select id="DDLColour" class="DropDownSlide" name="D11">
                                                    <option value="0"></option>
                                                </select>
                                            </td>
                                        </tr>
                                    </table>
                                </div>
                            </div>
                        </td>
                        <td>
                            <input type="text" id="TxtUniversalSearch" style="width:120px" />
                        </td>
                        <td>
                            <input type="button" id="BtnExecute" value="Execute" class="Normalbutton" />
                        </td>

                        <td></td>
                    </tr>
                 <%--   <tr>
                        <td colspan="8">
                            <hr style="height: 1px; border: none; color: #333; background-color: #333;" />
                        </td>

                    </tr>--%>
                </table>

                      <div style="width: 1000px">
                    <table width="100%" style="max-width: 1000px; min-width: 750px; margin-top: -15px;">
                        <thead  margin-top: -26px">
                            <tr>
                                      <td class="TD0"><b>#</b> </td>
                                <td id="Imgaetd"></td>
                                <td class="TD1" id="Imgaetd5"><b>Material                            
                                    <img src="/images/Down1.png" id="Sortmaterial" style="width: 16px; height: 14px; cursor: pointer" /></b></td>
                                <td class="TD2" id="Imgaetd1"><b>Process
                                    <img src="/images/Down1.png" id="SortProcess" style="width: 16px; height: 14px; cursor: pointer" /></b></td>
                                <td class="TD3" id="Imgaetd2"><b>Type/Size
                                    <img src="/images/Down1.png" id="SortPrintColour" style="width: 16px; height: 14px; cursor: pointer" /></b></td>
                                <td class="TD4" id="Imgaetd3"><b style="padding-left: 38px;">LastShipDt
                                    <img src="/images/Down1.png" id="LastShippDt" style="width: 16px; height: 14px; cursor: pointer" /></b></td>
                                
                               
                                <td id="TdOrderQty" class="TdOrderQty"><b>Order Qty
                                    <img src="/images/Down1.png" id="OrderQty" style="width: 16px; height: 14px; cursor: pointer" /></b></td>
                                <td id="TdShipPer" class="TdOrderQty"><b>Ship%
                                    <img src="../images/Down1.png" id="ShipPer" style="width: 16px; height: 14px; cursor: pointer" /></b></td>

                                <td class="TD5" id="Imgaetd4" style="text-align: right;"><b id="AQty">Qty
                                    <img src="/images/Down1.png" id="SortQty" style="width: 16px; height: 14px; cursor: pointer" /></b></td>
                                <td style="text-align: right; width: 22px;"></td>
                            </tr>

                        </thead>

                    </table>

                </div>

                <div style="overflow-y: auto; max-height: 400px; width: 990px; margin-top: 14px;">
                    <table id="TblStockReport" width="100%" style="max-width: 1000px; min-width: 750px; margin-top: -5px;" class="table">

                        <tr>
                            <td colspan="8"></td>
                        </tr>
                    </table>
                </div>
                  <hr style="height: 1px; border: none; color: #333; background-color: #333;width:1000px" />

                <span style="padding-left: 810px; color: #337AB7; vertical-align: top">Grand Total:
                        <label id="LblGrandTotal" style="color: #337AB7; text-decoration: none; font-size: 14px !important;">0</label>
                </span>

                  <div id="DivBaleDetail" style="display: none">
                    <table id="TblBaleDetail" style="width: 100%">
                    </table>
                </div>

            </center>

        <div id="Catalogdialog" class="window" style="display: none">
            <table border="1" cellpadding="0" cellspacing="0" style="width: 100%">
                <tr>
                    <td colspan="2" style="height: 30px; text-align: center;">
                        <label class="lblrd">VIEW CATALOGUE</label></td>

                </tr>
                <tr>
                    <td>
                        <label class="lblrd" style="margin-left: 15px;">Filter:</label></td>
                    <td>
                        <select id="DLLFilter" style="margin-left: 14px; border: 1px solid #D1C7AC;">
                            <option value="1">With Filter</option>
                            <option value="0">Without Filter</option>
                        </select></td>
                </tr>

                <tr>
                    <td>
                        <label class="lblrd" style="margin-left: 15px;">Index:</label></td>
                    <td>
                        <select id="DLLIndex" style="margin-left: 14px; border: 1px solid #D1C7AC;">
                            <option value="1">Qty</option>
                            <option value="2">Shipping Date</option>
                        </select></td>
                </tr>

                <tr>
                    <td class="lblrd"><%--<input id="ChkQty" type="checkbox" style="margin-left: 15px;" />--%>
                        <label class="lblrd" style="margin-left: 15px;">Qty:</label>
                    </td>
                    <td>
                        <select id="DDLQtyLessGreater" style="margin-left: 15px;">
                            <option value=">" selected="selected">></option>
                            <option value="<"><</option>
                        </select>
                        <input type="text" id="TxtGreaterQty" style="border: 1px solid #D1C7AC; width: 80px; text-align: right" value="0" />
                    </td>
                </tr>

                <tr>
                    <td class="lblrd"><%--<input id="ChkShipped" type="checkbox" style="margin-left: 15px;" />--%>
                        <label class="lblrd" style="margin-left: 15px;">Date:</label>
                    </td>
                    <td>
                        <select id="DDLDateLessGreater" style="margin-left: 15px;">
                            <option value=">">></option>
                            <option value="<" selected="selected"><</option>
                        </select>
                        <input type="text" id="TxtGreaterDate" style="border: 1px solid #D1C7AC; width: 80px; text-align: right; font-size: 13px" />
                    </td>
                </tr>
                <tr>
                    <td colspan="2">&nbsp;</td>
                </tr>
                <tr>
                    <td colspan="2" align="center">
                        <input type="button" value="View" id="BtnView" style="width: 68px; margin-bottom: 5px; background-color: rgb(230, 231, 236); border: none; color: black; text-align: center; text-decoration: none; font-size: 14px;" /></td>

                </tr>



            </table>
        </div>
    </div>
</asp:Content>

