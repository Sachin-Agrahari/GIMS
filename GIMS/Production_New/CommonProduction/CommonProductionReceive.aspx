<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="Production_New_CommonProduction_CommonProductionReceive" Codebehind="CommonProductionReceive.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <link href="../../css/CommonProduction/ComProdutionEntry.css" rel="stylesheet" />
    <link href="../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="../../JS/CommnUserControl/jquery-1.7.2.js"></script>
     <script src="../../JS/CommonProduEntry/CommonproductionReceive.js"></script>
    <script src="../../JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="../../JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <script src="../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <link href="../../css/CommonProduction/jqgrid.css" rel="stylesheet" />

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <input type="hidden" id="HDepID" />
    <input type="hidden" id="HInOutHouse" />
    <input type="hidden" id="HCompCode" />
    <input type="hidden" id="HPrint" />

       <input type="hidden" id="Hlblprocesscode" />
       <input type="hidden" id="HlblOrdercode" />
       <input type="hidden" id="Hlbl_RecCode" />

    <input type="hidden" id="Holiday" />
     <input  type="hidden" id="HiAdddays"/>


    <div style="width: 100%" align="center" id="MainDiv">   
        <table id="tbleprint" style="width:1057px;">
            <tr>
                <td colspan="6">
                    <table class="tbll" style="width:95%">

                        <tr>
                            <td colspan="6">
                                <label style="width: 477px; float: right" id="lbldepartment"></label>
                                <input type="text" id="Holidaydate" style="display: none" />
                                <label style="width: 359px; float: right; display: none" id="lblCompName"></label>
                                <label style="width: 359px; float: right; display: none" id="lblAddress"></label>
                            </td>
                        </tr>

                        <tr>
                            <td style="width: 61px">
                                <label id="lblPremises" class="lblheader">Premises:</label>
                            </td>
                            <td style="width: 100px">
                                <div class="select-editable" style="width: 87px; float: left">
                                    <select id="DDLPremiss" style="width: 87px;"></select>
                                </div>
                            </td>
                            <td style="width: 52px">
                                <label id="lblDate" class="lblheader">Date:</label>
                            </td>
                            <td style="width: 89px">
                                <input type="text" id="txtDate" class="Inputtext" style="width: 80px; float: left" />
                            </td>
                            
                            <td style="width: 52px">
                                <label id="lblStyle" class="lblheader">Style:</label>
                            </td>

                            <td>
                                <div class="select-editable" style="width: 125px; float: left">
                                    <select id="DDLStyle" style="width: 125px"></select>
                                    <input type="text" id="txtStyle" />
                                </div>
                            </td>

                            <td class="tdJobber">
                                <label id="lblJobber" class="lblheader">Jobber:</label>
                            </td>

                            <td class="tdJobber">
                                <div class="select-editable" style="width: 135px; float: left">
                                    <select id="DDLJobber" style="width: 135px;">
                                    </select>
                                </div>
                            </td>

                            <td style="width: 134px">
                                <input id="btnview" type="button" value="View" class="iputbtn" />
                                <input id="btnEdit" type="button" value="Edit" class="iputbtn" />
                                 <input id="Mainprint" type="button" value="Print" class="iputbtn" onclick="PrintPanel()" />
                            </td>  
                        </tr>


                    </table>
                </td>
            </tr>
            <tr>
                <td onclose="10">
                    <table style="" class="hideshowtble" id="HideShow">
                        <tr>
                            <td class="tdhide" style="width: 58px;">
                                <label id="lblStyleEdit" class="lblheader">Style:</label>
                            </td>
                            <td class="tdhide" style="width: 126px">
                                <div class="select-editable" style="width: 125px">
                                    <select id="DDLStyleEdit" style="width: 125px"></select>                                
                                </div>
                            </td>
                            <td class="tdhide" style="width: 55px;">
                                <label id="lblJobberEdit" class="lblheader">Jobber:</label>
                            </td>
                            <td class="tdhide" style="width: 126px;">
                                <div class="select-editable" style="width: 135px;">
                                    <select id="DDLJobberEdit" style="width: 135px;">
                                    </select>
                                </div>
                            </td>
                            <td class="tdhide" style="width: 105px;">
                                <label id="lblChallanNumber" class="lblheader">Challan Number:</label>
                            </td>
                            <td class="tdhide" style="width: 126px;">

                                <div class="select-editable" style="width: 135px;">
                                    <select id="DDLChallanNumberEdit" style="width: 135px;">
                                    </select>
                                </div>
                            </td>
                            <td><img src="../../images/Delete.png" style="width:20px;height:20px;position: absolute;margin-top: -25px;" id="imageClose" /></td>
                            <td></td>
                            <td></td>
                        </tr>
                    </table>
                </td>

            </tr>

            <tr>
                <td colspan="6" style="padding-left: 10px;">
                    <table id="MainGrid">
                        <tr>
                            <td>
                                <table id="CommProductionGrid"></table>
                                <div id="Pagging"></div>
                            </td>
                        </tr>
                    </table>

                </td>
            </tr>
        </table>

    </div>
</asp:Content>

