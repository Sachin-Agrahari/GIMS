<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.Master" AutoEventWireup="true" Inherits="Master_AliasMaster_AliasMaster" Codebehind="AliasMaster.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="/css/IssueChallan/ChallanJobber.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-1.7.2.js"></script>
    
    <script src="/JS/AliasMaster_js/AliasMaster-1.0.js"></script>

    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js"></script>
    <script src="/JS/CommnUserControl/grid.locale-en.js"></script>
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />

    <style type="text/css">
               .Gselect-editable {
            position: relative;
            background-color: white;
            border: 1px solid #CCC;
            width: 120px;
            height: 18px;
            height: 24px;
        }

            .Gselect-editable select {
                position: absolute;
                top: 0px;
                left: 0px;
                font-size: 13px;
                border: none;
                width: 120px;
                margin: 0;
                height: 24px;
            }

            .Gselect-editable input {
                border-style: none;
                border-color: inherit;
                border-width: medium;
                position: absolute;
                top: 0px;
                left: 0px;
                width: 101px;
                padding: 1px;
                font-size: 12px;
                height: 22px;
            }

            .Gselect-editable select:focus, .select-editable input:focus {
                outline: none;
            }


        .CProcess {
            width: 90px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <input type="hidden" id="HAliasID" />
 
    <table style="margin-bottom: 0px" class="tableshadow">
        <tr style="box-shadow: 1px 1px 5px #CCC; border-radius: 2px; border: 1px solid #CCC;">
            <td colspan="2">
                <table style="width: 100%;">
                    <tr>
                        <td style="width: 745px;">
                            <span>
                                <label class="lblTnaGen" style="font-size: 17px">Alias Master </label>
                            </span>
                            <span style="padding-left: 20px; font-weight: bold;">Premises : 
                                 <select id="DDLPremises" style="width: 132px;">
                                </select> 
                            </span>
                        </td>
                        <td>
                            <table>
                                <tr>
                                    <td style="width: 292px; text-align: right" colspan="2">                                        
                                        <input type="button" id="btnSave" class="ButtonNormal" value="Save" />
                                        <input type="button" id="btnUpdate" class="ButtonNormal" value="Update" />
                                        <input type="button" id="btnCancel" class="ButtonNormal" value="Cancel"  />

                                    </td>

                                </tr>
                            </table>

                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td style="vertical-align: top">
                <table style="height: 100%; width: 100%; border-right: 2px solid #b8c6b8">

                 
                    <tr>
                        <td>

                            <div>
                                <input type="hidden" id="HAllSelBuyerId" />
                                <div class="Gselect-editable" style="width: 350px; border-radius: 3px;">
                                    <select id="_DDLBuyer" name="D2" style="width: 350px; border-radius: 3px;">
                                        <option style="display: none"></option>
                                    </select>
                                    <input id="_txtBuyer" type="text" value="" placeholder="Buyer" onclick="this.select();" style="width: 330px;" />
                                </div>
                            </div>

                        </td>
                        <td>

                            <div>
                                <input type="hidden" id="HAllSelStyleId" />
                                <div class="Gselect-editable" style="width: 350px; border-radius: 3px;">
                                    <select id="_DDLStyle" name="D2" style="width: 350px; border-radius: 3px;">
                                        <option style="display: none"></option>
                                    </select>
                                    <input id="_txtStyle" type="text" value="" placeholder="Style" onclick="this.select();" style="width: 330px;" />
                                </div>
                            </div>

                           
                        </td>
                        <td>
                            <div>
                                <input type="hidden" id="HAllSelPartyId" />
                                <div class="Gselect-editable" style="width: 350px; border-radius: 3px;">
                                    <select id="_DDLParty" name="D2" style="width: 350px; border-radius: 3px;">
                                        <option style="display: none"></option>
                                    </select>
                                    <input id="_txtParty" type="text" value="" placeholder="Party" onclick="this.select();" style="width: 330px;" />
                                </div>
                            </div>
                        </td>                    

                    </tr>

                 

                </table>
            </td>

        </tr>

        <tr>
            <td style="vertical-align: top">
                <table style="height: 100%; width: 100%; border-right: 2px solid #b8c6b8">

                 
                  <tr>
                        <td>

                            <div>
                                <input type="hidden" id="HAllSelBuyerToId" />
                                <div class="Gselect-editable" style="width: 350px; border-radius: 3px;">
                                    <select id="_DDLBuyerTo" name="D2" style="width: 350px; border-radius: 3px;">
                                        <option style="display: none"></option>
                                    </select>
                                    <input id="_txtBuyerTo" type="text" value="" placeholder="Buyer" onclick="this.select();" style="width: 330px;" />
                                </div>
                            </div>

                        </td>
                        <td>

                            <div>
                                <input type="hidden" id="HAllSelStyleToId" />
                                <div class="Gselect-editable" style="width: 350px; border-radius: 3px;">
                                    <select id="_DDLStyleTo" name="D2" style="width: 350px; border-radius: 3px;">
                                        <option style="display: none"></option>
                                    </select>
                                    <input id="_txtStyleTo" type="text" value="" placeholder="Style" onclick="this.select();" style="width: 330px;" />
                                </div>
                            </div>

                           
                        </td>
                        <td>
                            <div>
                                <input type="hidden" id="HAllSelPartyToId" />
                                <div class="Gselect-editable" style="width: 350px; border-radius: 3px;">
                                    <select id="_DDLPartyTo" name="D2" style="width: 350px; border-radius: 3px;">
                                        <option style="display: none"></option>
                                    </select>
                                    <input id="_txtPartyTo" type="text" value="" placeholder="Party" onclick="this.select();" style="width: 330px;" />
                                </div>
                            </div>
                        </td>
                        <td>

                    </tr>
                 

                </table>
            </td>

        </tr>

        <tr>
            <td colspan="2">
                <div style="width: 100%; box-shadow: 1px 1px 5px #CCC; border-radius: 2px; border: 1px solid #CCC; height: 350px">
                    <table id="GrdAliasMaster"></table>
                    <div id="GrdAliasMasterpaging"></div>

                    <div style="display: none">
                        <table id="GrdAliasMasterDetail"></table>
                        <div id="GrdAliasMasterDetailpaging"></div>
                    </div>

                </div>
            </td>
        </tr>
    </table>
    <div id="wait">
        <div style="height: 100px">
            <br />
            <br />
            <img src="../../../../images/updateProgress.gif" />

            <br />
            Please Wait While Loading Data ...
        </div>
    </div>


    </div>
 
    <div id="DvConfirm" style="overflow: hidden; display: none">
        <h5>Are you sure?</h5>
    </div>


</asp:Content>

