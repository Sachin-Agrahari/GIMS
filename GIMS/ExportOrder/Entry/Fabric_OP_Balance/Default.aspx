<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.Master" AutoEventWireup="true" Inherits="ExportOrder_Entry_Fabric_OP_Balance_Default" Codebehind="Default.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="../../../css/FabricOPBal_Css/FabOpBal.css" rel="stylesheet" />
    <script src="../../../JS/CommnUserControl/jquery-1.7.2.js"></script>
    <script src="../../../JS/FabricOPBal_JS/FabricOPBal.js"></script>
    <script src="../../../JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>

    <link href="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>
    <link href="../../../JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />

    <link href="../../css/bwizard.min.css" rel="stylesheet" />


    <style>
        .pager {
            display: none;
        }

        input[type="radio"], input[type="checkbox"] {
            margin: 0 !important;
        }
        .auto-style1 {
            width: 20%;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <input type="hidden" id="HCompCode" />
    <input type="hidden" id="HCompany" />
    <input type="hidden" id="HFactory" />
    <input type="hidden" id="HUsername" />
    <input type="hidden" id="HCompname" />
    <input type="hidden" id="HPartyType" />
    <input type="hidden" id="HFabType" />
    <input type="hidden" id="HStockType" />

    <div class="container">
        <table>
            <tr>
                <td style="width: 800px; text-align: left; font-size: 20px">
                    <b>
                        <label id="LblMainHeader">FABRIC OPENING BALANCE</label>
                    </b>
                </td>

                <td>
                    <input type="button" id="btn_Search" value="Search" class="Btn" style="display: none" /></td>



                <td colspan="2" align="right" style="width: 200px">
                    <input type="button" id="btn_Reset" value="Reset" class="Btn" />
                    <input type="button" id="BtnSave" value="Save" class="Btn" />

                </td>

            </tr>
        </table>
        <div id="wizard" style="width: 100%">
            <div style="height: 450px">
                <center>
                <table style="width:100%">
                    <tr>
                        <td>
                               <fieldset style="height: 220px; width: 470px;">
                                <legend>Material Detail:</legend>
                                <table style="width:100%">
                                        <tr>
                                            
                                        <td style="width: 42%" id="TdVenodr1">Vendor <span id="SpnVendor" style="color:red;font-weight:bold">*</span> </td>
                                        <td style="width: 0%" id="TdVenodr2">:</td>
                                        <td style="width: 20%" id="TdVenodr3">
                                            <select id="DDLVendor" class="Dropdown">
                                                <option value="0">-Select-</option>
                                            </select>

                                        </td>
                                

                                        <td class="auto-style1">Process <span id="SpnProcess" style="color:red;font-weight:bold">*</span></td>
                                    <td style="width: 10%">:</td>
                                    <td style="width: 20%">
                                        <select id="DDLProcess" class="Dropdown">
                                            <option value="0">-Select-</option>
                                        </select>


                                    </td>

                                    </tr>
                                    <tr>

                                        <td><span id="SpnFabricHead">Fabric</span> <span id="SpnFabric" style="color:red;font-weight:bold">*</span> </td>
                                        <td>:</td>
                                        <td>
                                            <select id="DDLFabric" class="Dropdown">
                                                <option value="0">-Select-</option>
                                            </select>

                                        </td>
                                        <td class="auto-style1">Print</td>
                                    <td>:</td>
                                    <td>
                                        <select id="DDLPrint" class="Dropdown">
                                            <option value="0">-Select-</option>
                                        </select>

                                    </td>
                                    </tr>
                                     <tr style="height: 10px">
                                    <td>Colour</td>
                                    <td>:</td>
                                    <td>
                                        <select id="DDLColour" class="Dropdown">
                                            <option value="0">-Select-</option>
                                        </select>
                                    </td>
                                          <td class="auto-style1">Quality</td>
                                    <td>:</td>
                                    <td>
                                        <select id="DDLQuality" class="Dropdown">
                                            <option value="0">-Select-</option>
                                        </select>
                                    </td>
                                </tr>

                                       <tr>
                              
                                            <td>Width <span id="SpnWidth" style="color:red;font-weight:bold">*</span></td>
                                    <td>:</td>
                                    <td>
                                        <select id="DDLWidth" class="Dropdown">
                                            <option value="0">-Select-</option>
                                        </select>

                                    </td>                                            

                                           <td class="auto-style1">UOM <span id="SpnUOM" style="color:red;font-weight:bold">*</span></td>
                                    <td>:</td>
                                    <td>
                                        <select id="DDLUOM" class="Dropdown">
                                            <option value="0">-Select-</option>
                                        </select></td>
                             
                                </tr>
                                     <tr>
                                             <td >Pur. Type<span id="SpnpurType" style="color:red;font-weight:bold">*</span></td>
                                    <td>:</td>
                                    <td>
                                        <select id="DDLPurchaseType" class="Dropdown">
                                            <option value="2">Local</option>
                                            <option value="1">Import</option>
                                        </select>


                                    </td>
          
                                    </tr>
                                   
                                </table>
                        

                            </fieldset>
                        </td>
                        <td>
   <table style="width:100%"><tr><td>

                            <fieldset>
                                <legend>Style Detail:</legend>
                                <table>
                                    <tr>
                                        

                                        <td>Buyer <span id="SpnBuyer" style="color:red;font-weight:bold">*</span></td>
                                        <td>:</td>
                                        <td>
                                            <select id="DDLBuyer" class="Dropdown">
                                                <option value="0">-Select-</option>
                                            </select>

                                        </td>
                                         <td style="width:70px;">Style  <span id="SpnStyle" style="color:red;font-weight:bold">*</span></td>
                                    <td>:</td>
                                    <td>

                                        <select id="DDLStyle" class="Dropdown">
                                            <option value="0">-Select-</option>
                                        </select>

                                    </td>

                                    </tr>
                                        <tr>
                                   
                                            <td>Key Number  <span id="SpnKeyNo" style="color:red;font-weight:bold">*</span></td>
                                    <td>:</td>
                                    <td>
                                        <select id="DDLKeyNumber" class="Dropdown">
                                            <option value="0">-Select-</option>
                                        </select>

                                    </td>
                                </tr>

                                </table>
                            </fieldset>
                                </td></tr>
                                <tr>
                                    <td>
                                          <fieldset>
                                <legend>Opening Detail</legend>
                                <table>
                                             <tr>
                                    <td>Ytd Out Qty <span id="SpnytdOut" style="color:red;font-weight:bold">*</span></td>
                                    <td>:</td>
                                    <td>
                                        <input type="text" id="TxtYtdOutQty" class="NTextbox"  style="text-align: right" onkeypress="return restrictInput(this, event, integerOnly);" disabled="disabled" /></td>
                                         <td>Ytd in Qty <span id="SpnYtdin" style="color:red;font-weight:bold">*</span></td>
                                    <td>:</td>
                                    <td>
                                        <input type="text" id="TxtYtdinQty" class="NTextbox"  style="text-align: right" onkeypress="return restrictInput(this, event, integerOnly);" disabled="disabled" /></td>
                                </tr>

                                    <tr>
                                    <td>Cl. Date<span id="SpnClDate" style="color:red;font-weight:bold">*</span></td>
                                    <td>:</td>
                                    <td>
                                        <input type="text" id="txtCloseDate" class="NTextbox" disabled="disabled" /></td>
                                   <td>Cl. Bal.<span id="SpnClBal" style="color:red;font-weight:bold">*</span></td>
                                    <td>:</td>
                                    <td>
                                        <input type="text" id="txtCloseBal" class="NTextbox" style="text-align: right" onkeypress="return restrictInput(this, event, integerOnly);" disabled="disabled" value="0" />
                                    </td>
                                </tr>
                           

                                    <tr>
                                                <td>OP. Date <span id="SpnOpdate" style="color:red;font-weight:bold">*</span></td>
                                    <td>:</td>
                                    <td>
                                        <input type="text" id="txtOpDate" class="NTextbox" value="0" /></td>
                                    <td style="width:86px">OP. Bal. / Rate <span id="SpnrateBal" style="color:red;font-weight:bold">*</span></td>
                                    <td>:</td>
                                    <td>
                                        <input type="text" id="txtOpBal" class="STextbox" style="text-align: right" onkeypress="return restrictInput(this, event, integerOnly);" value="0" />
                                        <input type="text" id="txtRate" class="STextbox"  style="text-align: right" maxlength="4" onkeypress="return restrictInput(this, event, integerOnly);" value="0" />
                                    </td>
                                 
                                </tr>
                           

                             
                            
                                </table>
                            </fieldset>

                                    </td>

                                </tr>

                            </table>
                         



                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
  <fieldset style="height:225px;" >
                                <legend>Previous Detail</legend>
       <table id="GrdDetail" ></table>   
      </fieldset>
                        </td>

                    </tr>
                </table>
                </center>
            </div>
        </div>
    </div>
    <script src="../../../JS/js/bwizard-1.0.js" type="text/javascript"></script>
    <script type="text/javascript">
        $("#wizard").bwizard();
    </script>
</asp:Content>

