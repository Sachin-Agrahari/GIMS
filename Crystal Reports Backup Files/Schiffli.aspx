<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="ExportOrder_Entry_Schiffli_Calculation_Schiffli" Codebehind="Schiffli.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="../../../css/SchiffliCalculation/Schiffli.css" rel="stylesheet" />
    <link href="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
     <link href="../../../JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />
    <script src="../../../JS/CommnUserControl/jquery-1.7.2.js"></script>
    <script src="../../../JS/SchiffliCalculation/Schiffli-1.0.js"></script>
    <script src="../../../JS/CommnUserControl/grid.locale-en.js"></script>
    <script src="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>
    <script src="../../../JS/CommnUserControl/jquery.jqGrid.min.js"></script>


</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <input type="hidden" id="HCompcode" />
    <input type="hidden" id="HGroupCompcode" />
    <input type="hidden" id="HUserProfile" />
    <input type="hidden" id="HLoginName" />
    <table style="width: 1014px;">
        <tr>
            <td colspan="4" style="font-family: Calibri; font-weight: bold;">Schiffli Calculation</td>
        </tr>
        <tr>
            <td style="font-family: Calibri; font-weight: bold; font-size: 13px;">Premises</td>
            <td style="font-family: Calibri; font-weight: bold; font-size: 13px;">Status</td>
            <td colspan="2" style="font-family: Calibri; font-weight: bold; font-size: 13px;">
                <input type="radio" id="RdDelDate" name="DelExfactory" value="0"  />Del DT </td>
            <td colspan="2" style="font-family: Calibri; font-weight: bold; font-size: 13px;">
                <input type="radio" id="RdEx-factDate" name="DelExfactory" value="1"  checked="checked"/>Ex-Factory DT</td>
            <td style="font-family: Calibri; font-weight: bold; font-size: 13px;">Buyer</td>
            <td style="font-family: Calibri; font-weight: bold; font-size: 13px;">Brand</td>
            <td style="font-family: Calibri; font-weight: bold; font-size: 13px;">Style</td>
            <td style="font-family: Calibri; font-weight: bold; font-size: 13px;">Key Number </td>
        </tr>
        <tr>
            <td>
                <div id="DivPremises" style="width: 140px">
                    <div class="input-group" style="width: 140px">
                        <input type="text" id="TxtPremises" style="height: 19px; width: 118px; border: 1px solid #D1C7AC;" readonly="readonly" />
                    </div>
                    <div id="DDL_Premise" class="Premisesmultiselect" style="width: 121px; height: 285px; margin-top: 0px; z-index: 9990; position: absolute; display: none;border: 1px solid #D1C7AC; ">
                        <div id="DDLPremises" style="width: 121px; height: 285px; overflow: auto; z-index: 9990; margin-left: 0px; position: relative; font-family: Calibri; font-size: 11px; background-color: white">
                            <input type="checkbox" id="PremisesSelAll" class="txtPremises" />
                            Select All<br />
                        </div>
                    </div>
                </div>
            </td>
            <td>
                <select id="DLLStaus" style="width: 84px;" class="DLL">
                    <option value="0" selected="selected" >UnShipped</option>
                    <option value="1" >Shipped </option>
                </select>

            </td>
            <td>From</td>
            <td>
                <input type="text" id="FDate" class="Commontxt" style="font-size: 10px; width: 70px; text-align: center" />
            </td>
            <td>To</td>
            <td>
                <input type="text" id="TDate" class="Commontxt" style="font-size: 10px; width: 70px; text-align: center" /></td>
            <td>
                <div id="DivBuyer" style="width: 140px">
                    <div class="input-group" style="width: 140px">
                        <input type="text" id="TxtBuyer" style="height: 19px; border: 1px solid #D1C7AC; width: 118px;" class="form-control" readonly="readonly" />
                    </div>
                    <div id="DDL_Buyer" class="Buyermultiselect" style="width: 151px; height: 285px; display: none; margin-top: 0px; z-index: 9990; position: absolute; border: 1px solid #D1C7AC; background-color: white">
                        <div id="DDLBuyer" style="width: 151px; height: 285px; overflow: auto; z-index: 9990; margin-left: 0px; position: relative; font-family: Calibri; font-size: 13px; background-color: white">
                            <input type="checkbox" id="BuyerSelAll" class="txtBuyer" />
                            Select All<br />
                        </div>
                    </div>
                </div>

            </td>
            <td>
                <select id="DLLBRand" style="width: 108px;" class="DLL">
                </select></td>
            <td>
                <div class="select-editable" style="width: 125px; float: left">
                    <select id="DLLStyle" style="width: 125px"></select>
                    <input type="text" id="txtStyle" />
                </div>
            </td>
            <td>
                <div class="select-editable" style="width: 125px; float: left">
                    <select id="DLLKeyNumber" style="width: 125px"></select>
                    <input type="text" id="TxtKeyNo" />
                </div>
            </td>
        </tr>
        <tr>
            <td colspan="10">
                <table id="Schiffli"></table>
                <div id="Pagging"></div>
            </td>
        </tr>
    </table>

</asp:Content>

