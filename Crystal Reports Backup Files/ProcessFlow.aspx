<%@ Page Language="C#" AutoEventWireup="true" Inherits="ExportOrder_UpDation_ProcessFlow_ProcessFlow" Codebehind="ProcessFlow.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="../../../css/ProcessFlow/Process-1.0.css" rel="stylesheet" />
    <script src="../../../JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>
    <script src="../../../JS/ProcessFlow/ProcessFlow-1.2.js" type="text/javascript"></script>
    <script src="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>
    <link href="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div style="width: 530px">
            <input type="hidden" id="HBuyer" />
            <input type="hidden" id="HStyle" />
            <input type="hidden" id="HBuyerName" />
            <input type="hidden" id="HStyleNO" />
            <div style="width: 100%; text-align: center; font-family: Calibri; font-weight: bold; font-size: 20px">
                Process Flow
                    
            </div>
            <table width="530px">
                <tr>
                    <td class="Headingtext">Buyer</td>
                    <td>:</td>
                    <td class="FormatValues">
                        <label id="Lblbuyer">Buyer</label></td>
                    <td></td>
                    <td></td>
                    <td></td>
                    <td></td>
                    <td>
                        <input type="button" id="btnSave" value="Save" class="Button" /></td>

                </tr>

                <tr>
                    <td class="Headingtext">Style</td>
                    <td>:</td>
                    <td class="FormatValues">
                        <label id="LblStyle">Style</label></td>
                    <td></td>
                    <td></td>
                    <td></td>
                    <td></td>
                    <td></td>


                </tr>
                <tr>
                    <td class="Headingtext">Key Number</td>
                    <td>:</td>
                    <td>
                        <select id="DDLKeyNo" class="MDropDown"></select></td>
                    <td></td>
                    <td></td>
                    <td></td>
                    <td></td>
                    <td></td>

                </tr>

                <tr>
                    <td class="Headingtext">Process</td>
                    <td>:</td>
                    <td>
                        <select id="DDLDepProcessBind" class="CDependDDL" style="display: none"></select>
                        <select id="DDLProcess" class="MDropDown"></select></td>
                    <td></td>
                    <td class="Headingtext">Target Cost</td>
                    <td>:</td>
                    <td class="FormatValues">
                        <input type="text" id="TxtTargetCost" class="textBox" style="text-align: right" value="0" /></td>
                    <td>
                        <input type="button" id="btnAdd" value="Add" class="Button" /></td>


                </tr>

                <%--   <tr>
                    <td class="Headingtext">Target Cost</td>
                    <td>:</td>
                    <td class="FormatValues">
                        <input type="text" id="TxtTargetCost" class="textBox" style="text-align: right" value="0" /></td>
                    <td></td>

                </tr>--%>

                <%-- <tr>
                    <td></td>
                    <td></td>
                    <td align="right" colspan="2" style="padding-right: 0px">
                        <input type="button" id="btnAdd" value="Add" class="Button" />         
                        <input type="button" id="btnRefresh" value="Refresh" class="Button" />
                        <input type="button" id="btnClose" value="Close" class="Button" />
                    </td>
                </tr>--%>
            </table>
            <table id="TblProcessFlow" class="gridtable" style="width: 530px">
                <tr>
                    <th>Sr. No</th>
                    <th>Process</th>
                    <th>Target Cost</th>
                    <th>Dependent Process</th>
                    <th></th>
                </tr>
            </table>

            <div id="Confirmdialog" title="" style="display: none">
                Are you sure to Delete?
            </div>
        </div>
    </form>
</body>
</html>
