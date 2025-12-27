<%@ Page Language="C#" AutoEventWireup="true" Inherits="ExportOrder_Entry_IssueChallan_IntertransferChallan" Codefile="IntertransferChallan.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title id="Title"></title>
    <script src="../../../JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>
    <script src="../../../JS/IssueChallanUpdation/InterTransferChallan-1.8.js?v=<%=DateTime.Now%>"></script>
    <link href="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <script src="../../../JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="../../../JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <link href="../../../JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />

    <style type="text/css">
        .TblDesign {
            background-color: white;
            border-radius: 6px;
        }

        .select-editable {
            position: relative;
            background-color: white;
            border: 1px solid #CCC;
            width: 120px;
            height: 18px;
            height: 24px;
        }

            .select-editable select {
                position: absolute;
                top: 0px;
                left: 0px;
                font-size: 14px;
                border: none;
                width: 181px;
                margin: 0;
                height: 24px;
            }

            .select-editable input {
                position: absolute;
                top: 0px;
                left: 0px;
                width: 151px;
                padding: 1px;
                font-size: 15px;
                border: none;
                height: 22px;
            }

                .select-editable select:focus, .select-editable input:focus {
                    outline: none;
                }

        .DropDown {
            width: 309px;
            height: 25px;
            border-radius: 0px;
            border: 1px solid lightgray;
            font-size: 12px;
            font-family: Verdana;
            background-color: white;
        }

        .textbox {
            width: 100px;
            height: 22px;
            border-radius: 0px;
            border: 1px solid lightgray;
            font-size: 13px;
            font-family: Verdana;
            background-color: white;
            text-align: right;
        }

        .Button {
            background: #3498DB linear-gradient(to bottom, #3498DB, #2980B9) repeat scroll 0% 0%;
            border-radius: 6px;
            font-family: Arial;
            color: #FFF;
            font-size: 15px;
            padding: 5px 5px 4px 9px;
            text-decoration: none;
            vertical-align: middle;
        }

        .Stylemultiselect {
            width: 183px;
            height: 200px;
            /*overflow: auto;*/
            border-radius: 0px;
            border: 1px solid #6bbad7;
            font-size: 13px;
            font-family: Verdana;
            box-shadow: 0px 0px 0px #6bbad7;
            background-color: white;
            position: absolute;
            margin-top: -3px;
            /*z-index:1;*/
        }

        .ngg-album-compact h4 {
            display: none;
        }

        .ngg-album-desc {
            display: none;
        }

        .SmalltextBox {
            width: 60px;
            height: 15px;
            border-radius: 0px;
            border: 1px solid lightgray;
            font-size: 13px;
            font-family: Verdana;
            background-color: white;
            text-align: right;
        }

        .auto-style1 {
            height: 23px;
        }

        .lblInter {
            font-family: Calibri;
            font-size: 13px;
        }
    </style>

</head>
<body>
    <form id="form1" runat="server">
        <div style="width: 600px">
            <input type="hidden" id="HFabric" />
            <input type="hidden" id="HPrint" />
            <input type="hidden" id="HColour" />
            <input type="hidden" id="HQuality" />
            <input type="hidden" id="HStyle" />
            <input type="hidden" id="HKeyNumber" />
            <input type="hidden" id="HRack" />
            <input type="hidden" id="HBin" />
            <input type="hidden" id="HWidth" />
            <input type="hidden" id="HQty" />

            <input type="hidden" id="HComp1" />
            <input type="hidden" id="HLog" />
            <input type="hidden" id="HComname" />
            <input type="hidden" id="HComp" />
            <input type="hidden" id="HProcess" />
            <input type="hidden" id="HUOM" />
            <input type="hidden" id="HImport" />
            <input type="hidden" id="HQtyCal" />

            <input type="hidden" id="HReqNO" />
            <input type="hidden" id="HExtraQty" />
            <input type="hidden" id="HPremises" />

            <center>
                <%--   <table class="TblDesign" width="100%">
                    <tr>
                        <td colspan="8" style="text-align: right"></td>
                    </tr>
                    <tr id="trHide">
                        <td class="trHide" colspan="4" style="font-family: Calibri; font-size: 15px"><b>Buyer:  </b>
                            <label id="LblBuyer"></label>
                        </td>
                        <td style="text-align: left; font-family: Calibri; font-size: 15px" colspan="1" class="trHide"></td>
                        <td style="text-align: left; font-family: Calibri; font-size: 15px" class="trHide"><b>Style:</b>
                            <label id="LblStyle"></label>
                        </td>
                        <td style="text-align: left; font-family: Calibri; font-size: 15px" colspan="3" class="trHide"><b>Key_Number:</b>
                            <label id="LblKey_Number"></label>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="6" style="font-family: Calibri; font-size: 15px; text-align: left; padding-left: 2px"><b>Item:</b>
                            <label id="LblItem"></label>
                        </td>
                        <td colspan="2" style="font-family: Calibri; font-size: 15px; text-align: left; padding-left: 2px"><b>Stock Qty:</b>
                            <label id="LblChallanQty"></label>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="8" style="text-align: right">
                            <hr />
                        </td>
                    </tr>
                    
                    <tr>                       
                        <td style="text-align: left; font-family: Calibri; font-size: 15px; font-weight: bold; padding-left: 10px" colspan="3">Request Premises :</td>
                        
                        <td colspan="5">
                            <select id="DDLParty" class="DropDown"></select>
                        </td>       
                                   
                    </tr>
                    <tr>
                        
                        <td style="text-align: left; font-family: Calibri; font-size: 15px; font-weight: bold; padding-left: 10px" colspan="3">Qty :</td>
                        
                        <td>
                            <input type="text" id="TxtChallanQty" class="textbox" onkeypress="return restrictInput(this, event, integerOnly);" onblur="Validation(this)" /></td>
                        <td style="text-align: left; font-family: Calibri; font-size: 15px; font-weight: bold;">Pick Up :</td>
                        <td>
                            <select id="DDLCour" class="DropDown" style="width:100px">
                            <option>Self Pick Up</option>
                             <option>Courier</option>
                            </select>
                        </td>

                    </tr>
                      <tr>
                       
                        <td style="text-align: left; font-family: Calibri; font-size: 15px; font-weight: bold; padding-left: 10px" colspan="3">Type :</td>                                      
                        <td colspan="2" style="font-family: Calibri; font-size: 12px; font-weight: bold;">
                            <select id="DllType" class="DropDown" style="width:100px">
                                <option value="0">Sampling</option>
                                <option value="1" selected="selected">Ag.BO</option>
                            </select></td>
                          <td>
                            <input type="button" id="BtnTransfer" value="Transfer" class="Button" />
                        </td>  
                    </tr>
                    <tr>                       
                        <td id="Hname" style="text-align: left; font-family: Calibri; font-size: 15px; font-weight: bold; padding-left: 10px;vertical-align: top;" colspan="3">Reference No :</td>
                                             
                        <td id="HideGrid" colspan="6">
                             <table id="tblReqNO"></table>
                            <div id="pagging"></div>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="8" align="center" class="auto-style1">
                            <br />
                        </td>
                    </tr>
                    <tr>
                        <td></td>
                        <td></td>
                        <td></td>
                        <td style="text-align: left; font-family: Calibri; font-size: 15px; font-weight: bold" colspan="2"></td>
                        <td colspan="2" align="center">
                            
                        </td>
                        <td></td>

                    </tr>
                </table>--%>

                <table style="width: 600px">
                    <tr class="trHide">
                        <td style="font-family: Calibri; font-size: 14px; font-weight: bold">Buyer:</td>
                        <td>
                            <label id="LblBuyer" class="lblInter"></label>
                        </td>
                        <td style="font-family: Calibri; font-size: 14px; font-weight: bold">Style:</td>
                        <td>
                            <label id="LblStyle" class="lblInter"></label>
                        </td>
                        <td style="font-family: Calibri; font-size: 14px; font-weight: bold">Key_Number:</td>
                        <td>
                            <label id="LblKey_Number" class="lblInter"></label>
                        </td>
                    </tr>
                    <tr>
                        <td style="font-family: Calibri; font-size: 14px; font-weight: bold; vertical-align: top;">Item:</td>
                        <td colspan="3">
                            <label id="LblItem" class="lblInter"></label>
                        </td>
                        <td style="font-family: Calibri; font-size: 14px; font-weight: bold; vertical-align: top;">Stock Qty:</td>
                        <td style="vertical-align: top;">
                            <label id="LblChallanQty" class="lblInter"></label>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="6">
                            <hr />
                        </td>
                    </tr>
                    <tr>
                        <td style="font-family: Calibri; font-size: 14px; font-weight: bold; width: 91px;">Premises :  <span style="font-weight: bold; color: red">*</span></td>
                        <td colspan="5">
                            <select id="DDLParty" class="DropDown"></select></td>
                    </tr>
                    <tr>
                        <td style="font-family: Calibri; font-size: 14px; font-weight: bold">Qty :  <span style="font-weight: bold; color: red">*</span></td>
                        <td>
                            <input type="text" id="TxtChallanQty" class="textbox" onkeypress="return restrictInput(this, event, integerOnly);" onblur="Validation(this)" /></td>

                    </tr>
                    <tr>
                        <td style="font-family: Calibri; font-size: 14px; font-weight: bold">Pick Up :</td>
                        <td>
                            <select id="DDLCour" class="DropDown" style="width: 105px">
                                <option>Self Pick Up</option>
                                <option>By Courier</option>
                            </select></td>
                    </tr>
                    <tr>
                        <td style="font-family: Calibri; font-size: 14px; font-weight: bold">Request Type:</td>
                        <td>
                            <select id="DllType" class="DropDown" style="width: 105px">
                                <option value="0" selected="selected">Sampling</option>
                                <option value="1">AG. Buyer Order</option>
                            </select></td>
                        <td></td>
                    </tr>
                    <tr>
                        <td id="HideGrid" colspan="6">
                            <table id="tblReqNO"></table>
                            <div id="pagging"></div>
                        </td>
                    </tr>
                    <tr>
                        <td style="font-family: Calibri; font-size: 14px; font-weight: bold; vertical-align: top">Purpose: <span style="font-weight: bold; color: red">*</span></td>
                        <td colspan="3">
                            <textarea id="TxtARemark" rows="2" style="width: 213px; border-radius: 0px; border: 1px solid lightgray; resize: none"></textarea>
                            <input type="button" id="BtnTransfer" value="Add" class="Button" style="width: 80px; margin-top: -42px;" />
                        </td>

                    </tr>


                </table>
            </center>

            <div id="dgAddmoreChallan" title="" style="display: none">
               Add more item in  this challan?
            </div>

        </div>
    </form>
</body>
</html>
