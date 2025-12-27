<%@ Page Language="C#" AutoEventWireup="True" Inherits="ShippedOrders_Graph_SalesGraph_Default2" Codebehind="Dashboard.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script src="/JS/CommnUserControl/jquery-1.7.2.js"></script>

</head>
<body>
    <form id="form1" runat="server">

        <asp:Label ID="lblPage" runat="server" />

        <div style="width: 915px; height: 600px; margin: 0 auto; position: relative;" class="BottomHeader">

            <table style="border: 1px solid; width: 100%;">
                <tr>
                    <td>From Date
                <input type="text" id="txtFDate" style="width: 80px; font-size: 11px;" />
                        To Date
                <input type="text" id="txtTDate" style="width: 80px; font-size: 11px;" />
                        <input type="button" id="btnView" value="View" />&nbsp;
                        &nbsp;
                        &nbsp;
                        Search Style 
                <input type="text" id="txtStyle" style="width: 80px; font-size: 11px;" /></td>
                </tr>
            </table>

            <div id="btn1" style="float: left; background: #FFF; position: relative; cursor: pointer; font-family: Lucida Sans Unicode, Lucida Grande, sans-serif; text-align: left;">

                <div style='border: 1px solid; width: 100%; text-align: center; height: 20px;'>
                    <b>Graph Value (INR) In Cr. </b>
                </div>

                <div id="div1" class='ZoomR div1'>
                </div>
                <input type="hidden" id="HDDiv1_Export" />
            </div>

            <div id="btn2" style="float: left; background: #FFF; position: relative; cursor: pointer; font-family: Lucida Sans Unicode, Lucida Grande, sans-serif; text-align: left;">


                <div style='border: 1px solid; width: 100%; text-align: center; height: 20px;'>
                    <b>Graph (QTY)  </b>
                    <span style="float: right; display: none;">
                        <img id="btnExport2" style="width: 15px; height: 15px; padding-right: 0px;" src="../../../images/excel_icon.jpg" />
                    </span>
                </div>
                <div style='border: 1px solid; width: 100%; display: none;'>
                    <select id="ddl_RepTypeQty" onchange="SetGraphQty('', '', '', 0,'','')">
                        <option value="1" selected="selected">Actual Sale </option>
                        <option value="0">Projected Sale </option>
                    </select>
                    <select id="ddl_RepGroupQty" onchange="SetGraphQty('', '', '', 0,'','')">
                        <option value="Premises" selected="selected">Premises </option>
                        <option value="Buyer">Buyer</option>
                        <option value="PD Merchant">PD Merchant </option>
                    </select>
                    <span id="dv_PNBQty" style="float: right; display: none;">
                        <input type="radio" name="TypeQty" value="2" checked="checked" />Positive
                <input type="radio" name="TypeQty" value="1" />Negative
                <input type="radio" name="TypeQty" value="3" checked="checked" />Both
                    </span>
                </div>
                <div id="divQty" class='ZoomR'>
                </div>
                <input type="hidden" id="HDDiv2_Export" />
            </div>

            <div id="btn3" style="float: left; background: #FFF; position: relative; cursor: pointer; border-left: 1px solid; font-family: Lucida Sans Unicode, Lucida Grande, sans-serif; text-align: left;">

                <div style='border: 1px solid; width: 100%; text-align: center; height: 25px;' onclick="PopupComparisonDialog()">
                    <div style="width: 10px; height: 10px; background: #FF9933; float: left; position: relative; border: 1px solid; margin-top: 5px;"></div>
                    <div style="font-weight: bold; float: left; padding-left: 5px;">
                        <label id="lblFromValue1">
                            <input type="text" id="txtFValDate1" style="width: 80px; font-size: 11px;" class="clsYear" />
                        </label>
                        To
                        <label id="lblToValue1">
                            <%--  31-Mar-<select id="ddlToValYear1" style="font-size: 11px;width: 50px;height: 20px;" class="clsYear"  ><option value="2019">2019</option></select>--%>
                            <input type="text" id="txtTValDate1" style="width: 80px; font-size: 11px;" class="clsYear" />
                        </label>
                    </div>
                    <div style="font-weight: bold; float: right; padding-left: 5px; padding-right: 5px;">
                        <label id="lblFromValue2">
                            <%--01-Apr-<select id="ddlFrmValYear2" style="font-size: 11px;width: 50px;height: 20px;" class="clsYear"  ><option value="2019">2019</option></select>--%>
                            <input type="text" id="txtFValDate2" style="width: 80px; font-size: 11px;" class="clsYear" />
                        </label>
                        To
                        <label id="lblToValue2">
                            <%--31-Mar-<select id="ddlToValYear2" style="font-size: 11px;width: 50px;height: 20px;"  class="clsYear" ><option value="2019">2019</option></select>--%>
                            <input type="text" id="txtTValDate2" style="width: 80px; font-size: 11px;" class="clsYear" />
                        </label>
                    </div>
                    <div style="width: 10px; height: 10px; background: Green; float: right; position: relative; border: 1px solid; margin-top: 5px;"></div>
                </div>

                <div style="position: relative; width: 100%; text-align: center; height: 20px; border: 1px solid;">
                    <div style="width: 50%; text-align: left; float: left;"><b>Comparison Value (INR) In Cr.  </b></div>
                    <div style="width: 50%; text-align: left; float: left;">
                        <input id="chkValProjected" type="checkbox" />
                        Include Projected

                        <label id="lblShowvalPro" style="display:none;" ><input id="chkShowValProjected" type="checkbox"  />
                        Show Projected</label>
                    </div>
                </div>

                <div id="divCompaireValue" class='ZoomR' style="overflow-y: auto; position: relative;">
                </div>


            </div>

            <div id="btn4" style="float: left; background: #FFF; position: relative; cursor: pointer; border-right: 1px solid; font-family: Lucida Sans Unicode, Lucida Grande, sans-serif; text-align: left;">

                <div style='border: 1px solid; width: 100%; text-align: center; height: 25px;' onclick="PopupComparisonDialog()">

                    <div style="width: 10px; height: 10px; background: #FF9933; float: left; position: relative; border: 1px solid; margin-top: 5px;"></div>
                    <div style="font-weight: bold; float: left; padding-left: 5px;">
                        <label id="lblFrom1">
                            <%--01-Apr-<select id="ddlFrmQtyYear1" style="font-size: 11px;width: 50px;height: 20px;" class="clsYear" ><option value="2019">2019</option></select>--%>
                            <input type="text" id="txtFQtyDate1" style="width: 80px; font-size: 11px;" class="clsYear" />
                        </label>
                        To
                        <label id="lblTo1">
                            <%--31-Mar-<select id="ddlToQtyYear1" style="font-size: 11px;width: 50px;height: 20px;" class="clsYear"  ><option value="2019">2019</option></select>--%>
                            <input type="text" id="txtTQtyDate1" style="width: 80px; font-size: 11px;" class="clsYear" />
                        </label>
                    </div>
                    <div style="font-weight: bold; float: right; padding-left: 5px; padding-right: 5px;">
                        <label id="lblFrom2">
                            <%--01-Apr-<select id="ddlFrmQtyYear2" style="font-size: 11px;width: 50px;height: 20px;" class="clsYear"  ><option value="2019">2019</option></select>--%>
                            <input type="text" id="txtFQtyDate2" style="width: 80px; font-size: 11px;" class="clsYear" />
                        </label>
                        To
                        <label id="lblTo2">
                            <%--31-Mar-<select id="ddlToQtyYear2" style="font-size: 11px;width: 50px;height: 20px;" class="clsYear"  ><option value="2019">2019</option></select>--%>
                            <input type="text" id="txtTQtyDate2" style="width: 80px; font-size: 11px;" class="clsYear" />
                        </label>
                    </div>
                    <div style="width: 10px; height: 10px; background: Green; float: right; position: relative; border: 1px solid; margin-top: 5px;"></div>

                </div>

                <div style="position: relative; width: 100%; text-align: center; height: 20px; border: 1px solid;">
                    <div style="width: 50%; text-align: left; float: left;"><b>Comparison Qty (In Lac.)  </b></div>
                    <div style="width: 50%; text-align: left; float: left;">
                        <input id="chkQtyProjected" type="checkbox" />
                        Include Projected
                        <label id="lblShowQtyPro" style="display:none;" > <input id="chkShowQtyProjected" type="checkbox" />
                        Show Projected </label>
                    </div>

                </div>


                <div id="divComp" class='ZoomR' style="overflow-y: auto; position: relative;">
                </div>


            </div>

        </div>




        <%--        <div id="Div_ComparisonDialog" style="display: none;">
            <table style="font-family: Lucida Sans Unicode, Lucida Grande, sans-serif; font-size:11px" >
                <tr>
                    <td colspan="3" style="text-align:center;" > <b>Comparison</b> </td>                    
                </tr>
                <tr>
                    <td colspan="3" >  </td>                    
                </tr>
                <tr>
                    <td style="width:15px;height:15px;background:#FF9933;float:left;position: relative;border:1px solid" > </td>
                    <td>From : <input type="text" id="txtFrom1" style="width:80px;font-size:11px;" /> </td>
                    <td>To : <input type="text" id="txtTo1" style="width:80px;font-size:11px;" /> </td>                    
                </tr>
                <tr>
                    <td  style="width:15px;height:15px;background:Green;float:left;position: relative;border:1px solid">  </td>
                    <td>From : <input type="text" id="txtFrom2"  style="width:80px;font-size:11px;" /> </td>
                    <td>To : <input type="text" id="txtTo2" style="width:80px;font-size:11px;" /> </td>                    
                </tr>
            </table>
        </div>--%>
    </form>
</body>
</html>
