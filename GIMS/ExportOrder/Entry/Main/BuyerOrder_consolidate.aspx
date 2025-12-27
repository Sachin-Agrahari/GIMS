<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" EnableEventValidation="false" Inherits="ExportOrder_BuyerOrder_consolidate_Change" Codebehind="BuyerOrder_consolidate.aspx.cs" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <script src="../../../JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>
    <%--<script src="../../../JS/jquery-1.4.2.min.js"></script>--%>
    <link href="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <script src="../../../JS/BuyerOrder/BuyerOrder.js" type="text/javascript"></script>
    <link rel="stylesheet" type="text/css" href="../../../css/Css_New - 2.css" />
    <link rel="stylesheet" type="text/css" href="../../../css/BuyerOrder1280.css" media="only screen and (max-width: 1280px)" />
    <link rel="stylesheet" type="text/css" href="../../../css/BuyerOrder1024.css" media="only screen and (max-width: 1024px)" />
    <link href="../../../windowfiles/dhtmlwindow.css" rel="stylesheet" />
    <script src="../../../windowfiles/dhtmlwindow.js" type="text/javascript"></script>

    <script language="javascript" type="text/javascript">

        function ShowProdCost(id) {
            var PnlGvProdCost = document.getElementById("<%=Panel_gvProdCost.ClientID%>");
            var Panel_gvOtherCost = document.getElementById("<%=Panel_gvOtherCost.ClientID%>");
            var PnlGroupAccBudgeting = document.getElementById("<%=PnlGroupAccBudgeting.ClientID%>");
            //  var PnlGroupFabBudgeting = document.getElementById("=PnlGroupFabBudgeting.ClientID%>");

            if (id == 1) {
                //PnlGroupFabBudgeting.className = "Show";
                PnlGroupAccBudgeting.className = "Hide";
                PnlGvProdCost.className = "Hide";
                Panel_gvOtherCost.className = "Hide";

            }

            else if (id == 2) {
                //PnlGroupFabBudgeting.className = "Hide";
                PnlGroupAccBudgeting.className = "Show";
                PnlGvProdCost.className = "Hide";
                Panel_gvOtherCost.className = "Hide";

            }


            else if (id == 3) {
                //PnlGroupFabBudgeting.className = "Hide";
                PnlGroupAccBudgeting.className = "Hide";
                PnlGvProdCost.className = "Show";
                Panel_gvOtherCost.className = "Hide";

            }

            else if (id == 4) {
                //PnlGroupFabBudgeting.className = "Hide";
                PnlGroupAccBudgeting.className = "Hide";
                PnlGvProdCost.className = "Hide";
                Panel_gvOtherCost.className = "Show";

            }
        }

        function OpenBudgetingAccessory(index) {


            window.open('../Budgeting/Budgeting.aspx?Type=A&KeyNo=' + $("#lblkeyNumber").text(), 'popup_windowBudgeting', 'width=1220,height=680,left=150,top=100,resizable=0,fullscreen=yes,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');

        }
        function OpenBudgetingFabric(index) {


            window.open('../Budgeting/Budgeting.aspx?Type=F&KeyNo=' + $("#lblkeyNumber").text(), 'popup_windowBudgeting', 'width=1220,height=680,left=150,top=100,resizable=0,fullscreen=yes,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');

        }
        function OpenBudgetingOther(index) {


            window.open('../Budgeting/Budgeting.aspx?Type=O&KeyNo=' + $("#lblkeyNumber").text(), 'popup_windowBudgeting', 'width=1220,height=680,left=150,top=100,resizable=0,fullscreen=yes,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');

        }

        function OpenBudgetingProd(index) {


            window.open('../Budgeting/Budgeting.aspx?Type=P&KeyNo=' + $("#lblkeyNumber").text(), 'popup_windowBudgeting', 'width=1220,height=680,left=150,top=100,resizable=0,fullscreen=yes,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');

        }



    </script>

    <style type="text/css">
        .auto-style4 {
            font-family: Calibri;
            font-size: 11px;
            color: grey;
            width: 90px;
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <table>
        <tr>
            <td></td>
        </tr>
        <tr>
            <td>
                <%--Page Heading & Button Area--%>
                <asp:HiddenField ID="HFabricValue" runat="server" Value="0" />
                <asp:HiddenField ID="HAccessory" runat="server" Value="0" />
                <asp:HiddenField ID="Hproduction" runat="server" Value="0" />
                <asp:HiddenField ID="Hother" runat="server" Value="0" />
                <asp:HiddenField ID="HCurrentIndex" runat="server" Value="0" />
                <input type="hidden" id="persistAvatar" value="1" runat="server" />

                <table class="pageSetup">
                    <tr>
                        <td colspan="18">
                            <table width="100%" rowspan="0" colspan="0">
                                <tr>

                                    <td style="text-align: left; font-family: Calibri; font-weight: bold; font-size: 18px">Buyer Order
                                     
                                    </td>
                                    <td style="text-align: right; font-family: Calibri; padding-right: 20px" align="right">

                                        <input type="button" id="btn_Preview" value="Preview" class="btnCssPage" />

                                        <input type="button" id="btn_Manage" value="Search" class="btnCssPage" />

                                        <input type="button" id="btn_Save" value="Save" class="btnCssPage" postbackurl="/ExportOrder/Entry/Main/BuyerOrder_consolidate.aspx" />
                                        <input type="button" id="BTn_Update" value="Update" class="btnCssPage" postbackurl="/ExportOrder/Entry/Main/BuyerOrder_consolidate.aspx" />


                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>


                    <tr>

                        <td style="width: 100%" align="left" colspan="18">
                            <input type="button" id="btn_Step1" class="btnCss" value="Order & Buyer" onclick="MoveTab(1, 0);" style="width: 14%" />
                            <input type="button" id="btn_Step2" class="btn_Disable" value="Style & Fabric" onclick="MoveTab(2, 0);" style="width: 14%" />
                            <input type="button" id="btn_Step3" class="btn_Disable" value="Cutting Avg." onclick="MoveTab(3, 0);" style="width: 13%" />
                            <input type="button" id="btn_Step4" class="btn_Disable" value="Budgeted Cost" onclick="MoveTab(4, 0);" style="width: 13%" />
                            <input type="button" id="btn_Step5" class="btn_Disable" value="Delivery & TNA" onclick="MoveTab(5, 0);" style="width: 14%" />

                            <%--      <input type="button" id="btn_Step5" class="btn_Disable" value="Delivery Plan" onclick="MoveTab(5, 0);" style="width: 14%" />
                                    <input type="button" id="btn_Step6" class="btn_Disable" value="TNA & FR Detail" onclick="MoveTab(6, 0);" style="width: 14%" />--%>
                            <input type="button" id="btn_Step6" class="btn_Disable" value="FOB & Payment Detail" onclick="MoveTab(6, 0);" style="width: 14%" />


                        </td>
                    </tr>
                    <tr>
                        <td class="KeyNoHead">Key Number :   </td>
                        <td>
                            <label id="lblkeyNumber" style="font-family: Calibri; font-size: 13px; font: bold"></label>
                        </td>

                        <td class="LinkText">Shipped Qty:</td>
                        <td class="LinkText">
                            <label id="LblShippedQty"></label>
                        </td>
                        <td class="LinkText">Unshipped Qty:
                        </td>
                        <td class="LinkText">
                            <label id="lblUnShippedQty"></label>
                        </td>
                        <td class="LinkText">Cancel Qty: </td>
                        <td class="LinkText">
                            <label id="lblCancelQty"></label>
                        </td>
                        <td class="LinkText">Status:  
                        </td>
                        <td class="LinkText">
                            <label id="lblstatus"></label>
                        </td>
                        <td style="width: 2px"></td>
                        <td class="LinkText">
                            <a id="AOrderBreakup" style="cursor: pointer;">order Breakup</a>

                        </td>
                        <td class="LinkText">
                            <a id="ASizeBreakup" style="cursor: pointer;">|&nbsp;&nbsp;  Size/Price Break Up</a>


                        </td>
                        <td class="LinkText">
                            <a id="ABudgeting" style="cursor: pointer;">|&nbsp;&nbsp;  Budgeting</a>



                        </td>
                        <td class="LinkText">
                            <a id="ABOM" style="cursor: pointer;">|&nbsp;&nbsp;  BOM</a>
                        </td>
                        <td></td>
                        <td></td>
                        <td></td>
                    </tr>
                </table>
            </td>
        </tr>

        <tr>
            <td style="text-align: right; font-family: Calibri; padding-right: 5px">
                <asp:Label ID="lbl_TotalQty" runat="server" Text="0" CssClass="None"></asp:Label>

                <div id="div_Step1" style="text-align: left">
                    <center>

                                <table class="internalTable">
                                 <tr>
                                     <td>
                                          <table>
                                               
                                                   <tr>
                                                    <td class="auto-style1">Order Type <span style="color: red">*</span></td>
                                                    <td class=" auto-style2">:</td>
                                                    <td class=" auto-style2">
                                            
                                                            <input type="radio" id="rdProjected" name="rdOrderType" value="0" checked="checked" /> Projected
                                                            <input type="radio" id="rdConfirmed" name="rdOrderType" value="1" /> Confirmed
                                                
                                                           &nbsp;</td>
                                                </tr>

                                                <tr>
                                                    <td></td>
                                                    <td></td>
                                                    <td></td>
                                                </tr>

                                              
                                                  <tr>
                                                    <td class=" auto-style1"> Order Date <span style="color: red">*</span> </td>
                                                    <td class=" auto-style2">:</td>
                                                    <td class=" auto-style2">
                                                   <input type="text" id="txtOrderDate" class="inputDate"  />
                                                     </td>
                                                </tr>
                                                  <tr>
                                                    <td></td>
                                                         <td></td>
                                                    <td></td>
                                                </tr>
                                                   <tr>
                                                       <td class=" auto-style1">Buyer <span style="color: red">*</span></td>
                                                      <td class="auto-style2">:</td>
                                                       <td  class=" auto-style2">
                                                           <select id="ddlBuyer" class="selectInner" name="D1" tabindex="1" title="Select Buyer">
                                                           </select></td>
                                                   </tr>
                                                                                                   <tr>
                                                    <td></td>
                                                         <td></td>
                                                    <td></td>
                                                </tr>

                                                   <tr>
                                                       <td class=" auto-style1"> Brand<span style="color: red">*</span></td>
                                                       <td class="auto-style2">:</td>
                                                       <td class=" auto-style2"><select id="ddlBrand" title ="Select Brand" class="selectInner" tabindex="2">
                                                              
                                                            </select></td>
                                                   </tr>
                                                                                                   <tr>
                                                    <td></td>
                                                         <td></td>
                                                    <td></td>
                                                </tr>

                                                  <tr>
                                                    <td class=" auto-style1">Division <span id="SpnDivision" style="color: red">*</span></td>
                                                    <td class=" auto-style2">:</td>
                                                    <td class=" auto-style2">
                                                     <select id="ddlDivision" title ="Select Division" class="selectInner" tabindex="3">
                                                              
                                                        </select>
                                                          &nbsp;</td>
                                                </tr>

                                                  <tr>
                                                    <td></td>
                                                         <td></td>
                                                    <td></td>
                                                </tr>
                                                   <tr>
                                                       <td class=" auto-style1">Season <span style="color: red">*</span></td>
                                                     <td class="auto-style2">:</td>
                                                       <td><select id="ddlSeason" title ="Select Season" class="selectInner" tabindex="4">
                                                              
                                                        </select></td>
                                                   </tr>
                                                  <%-- <tr>
                                                       <td>&nbsp;</td>
                                                       <td>&nbsp;</td>
                                                       <td>&nbsp;</td>
                                                   </tr>--%>
                                                  <tr>
                                                    <td class=" auto-style1">Garment Des./Stand. SMV <span style="color: red">*</span></td>
                                                    <td class=" auto-style2">:</td>
                                                    <td class=" auto-style2">
                                                    <select id="ddlGarmentDes" title ="Select Garment Des." class="selectInnersmall" tabindex="5" >
                                                               
                                                        </select>
                                                        <input id="txtStantSMV" type="text"  class="input_Numeric" onkeypress="return restrictInput(this, event, integerOnly);" tabindex="6"/>
                                                          &nbsp;</td>
                                                </tr>

                                                    
                                      
                                                  <tr>
                                                    <td></td>
                                                         <td></td>
                                                    <td></td>
                                                </tr>
                                                
                                                  <tr>
                                                    <td class="auto-style1"> Booking Premises</td>
                                                       <td class="auto-style2">:</td>
                                                    <td class=" auto-style2">
                                               <select id="ddlBOMPremises" title ="Select BOM Premises" class="selectInner" tabindex="7">
                                                             
                                                        </select>
                                                        </td>
                                                       
                                                </tr>

                                                   <tr>
                                                       <td class="auto-style1"></td>
                                                       <td class="auto-style2">&nbsp;</td>
                                                       <td class=" auto-style2">
                                                           &nbsp;</td>
                                                   </tr>

                                     </table> 
                                                        
                                  </td>
                                    <td style="width: 20px;"></td>
                                         <td style="vertical-align:top;padding-top:10px" >
     <table  id="addedRows">
     <tr> 
           
            <td style="font-weight: bold; text-align: left;width: 130px;color: Gray;Font-Size:small;">Main Style/Style</td> 
            <td style="font-weight: bold; text-align: center;width: 60px;color: Gray;Font-Size:small;">Style Type</td>         
           
             <td style="font-weight: bold; text-align: center;width:65px;color: Gray;Font-Size:small;">Qty</td>
            <td style="font-weight: bold; text-align: center;width: 65px;color: Gray;Font-Size:small;"></td>
            <td style="font-weight: bold; text-align: center;width: 65px;color: Gray;Font-Size:small;"></td>
           <td  style="font-weight: bold; text-align: center;width: 65px;color: Gray;Font-Size:small;"></td>
           
     </tr> 
   <tr id="rowCount1">
       <td align="left">
             <input type="radio" id="RbtnMainstyle1" name="RbtnMainstyle" />
       
                 <input type="text" id="txtStyle1" class="textboxStyleEditable" style="position: absolute;" onblur="ChecknewStyle(this)"/>
               <select id="DDLstyle1"  class="selectstyle" onchange="StyleDisplayText(this,1)" name="DDLstyle" ></select>

    <%--         <Select id="DDLstyle1" class="selectstyle" name="DDLstyle"  />--%>


       </td>
       <td align="center"><select id="DDLstyleType1"  class="selectGroup"> 
           <option value="- Select -">- Select -</option>
           <option value="MISSY">MISSY</option>
            <option value="MAMA">MAMA</option>
           <option value="PETITE">PETITE</option>
           <option value="TALL">TALL</option></select>

       </td>
  
       <td align="center"><input type="text" id="TxtQty1" class="input_NumericGroup" value="0" onkeypress="return restrictInput(this, event, integerOnly);"/></td>
        <td align="center"><select id="DDLSetType1" class="selectGroup" onchange='SetSetType(this.value,1);' >
                <option value="PCS">PCS</option>
             <option value="Set">Set</option>
             </select>
         </td>
       <td align="right"><input type="text" id="TxtSetQty1" class="input_NumericGroup" value="0" onkeypress="return restrictInput(this, event, integerOnly);"/></td>
       <td align="center"> <img src="../../../images/Add.jpg" width="20" height="20" id="ImgStyledet1" style="cursor: pointer" /></td>
   </tr> 
 
    </table>
                                            
                                            
                                <table>
   <tr>
        <td  align="left" style="padding-left:16px">
             <span style="font:normal 12px agency, arial; color:blue; text-decoration:underline; cursor:pointer;" onclick="addMoreRows(this.form);"> Add More </span> 
        </td>
        <td width="60%"></td>
    </tr>
                        
                                    </table>
                                         </td>
                                  

                                 </tr>
                                            </table>
                                   
                                                     </center>
                </div>
                <div id="div_Step2" style="text-align: left;">
                    <center>
                                <table class="internalTable">
                                    <tr>
                                        <td>
                                            <table>
                                                <tr>
                                                    <td class="auto-style1" style="color: black">Style Detail</td>
                                                </tr>
                                      

                                                   <tr>
                                                    <td class="auto-style1">Age Group<span style="color: red">*</span></td>
                                                    <td class=" auto-style2">:</td>
                                                    <td class=" auto-style2">
                                               
                                                           <select id="ddlAgeGroup" Class="selectInner"></select>
                                                     

                                                    </td>
                                                </tr>

                                                <tr>
                                                    <td></td>
                                                </tr>

                                              
                                                  <tr>
                                                    <td class=" auto-style1">Type Of Garments</td>
                                                    <td class=" auto-style2">:</td>
                                                    <td class=" auto-style2">
                                               
                                                        <select id="ddlTypeOfGaremnts" Class="selectInner"></select>

                                                    </td>
                                                </tr>
                                                  <tr>
                                                    <td></td>
                                                </tr>
                                                  <tr>
                                                    <td class=" auto-style1">Cat. for PCD Calculation<span style="color: red">*</span></td>
                                                    <td class=" auto-style2">:</td>
                                                    <td class=" auto-style2">
                                                     
                                                          <select id="ddlCatForPCDCal" Class="selectInner"></select>


                                                    </td>
                                                </tr>
                                              
                                            </table>
                                        </td>
                                        <td style="width: 40px"></td>
                                        <td>
                                            <table>
                                                <tr>
                                                    <td class="auto-style1" style="color: black"></td>
                                                </tr>
                                                  <tr>
                                                    <td class="auto-style1">Segments<span style="color: red">*</span></td>
                                                    <td class="auto-style2">:</td>
                                                    <td class="auto-style2">

                                                            <select id="ddlSegments" Class="selectInner">
                                                                <option value="0">- Select - </option>
                                                                <option value="Woven">Woven </option>
                                                                <option value="Knitted">Knitted </option>
                                                                <option value="Sweater">Sweater </option>
                                                                <option value="Sweater">Sweater </option>
                                                                <option value="Leather">Leather </option>
                                                                <option value="Accessories">Accessories </option>
                                                                <option value="Garments">Garments </option>
                                                            </select>

                                                     

                                                </tr>
                                             
                                                <tr>
                                                    <td></td>
                                                </tr>
                                              
                                                  <tr>
                                                    <td class="auto-style1"></td>
                                                    <td class=" auto-style2" colspan="2">
                                                <%--          <fieldset data-role="controlgroup" data-type="horizontal">--%>
                                                        <input type="radio" value="1" name="rblLadiesGirlsKidsMens"/>Ladies
                                                        <input type="radio" value="2" name="rblLadiesGirlsKidsMens"/>Girls
                                                        <input type="radio" value="3" name="rblLadiesGirlsKidsMens"/>Kids
                                                        <input type="radio" value="4" name="rblLadiesGirlsKidsMens"/>Mens
                                                            <%--  </fieldset>--%>
                                                        </td>
                                                       
                                                </tr>

                                                <tr>
                                                    <td class=" auto-style1"></td>
                                                    <td class=" auto-style2"></td>
                                                    <td class=" auto-style2">
                                                     
                                                         


                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                             
                                    <tr>
                                        <td>
                                            <table>
                                                <tr>
                                                    <td class="auto-style1" style="color: black">Fabric Detail</td>
                                                </tr>

                                                <tr>
                                                    <td class="auto-style1">
                                                        <asp:Label ID="lbl_Fabric" runat="server" Text="Fabric" ForeColor="Gray" ></asp:Label><span style="color: red">*</span></td>
                                                    <td class="auto-style2">:</td>
                                                    <td class="auto-style2">
                                                  
                                                          <select id="ddlFabric" Class="selectInner"></select>

                                                 
                                                    </td>
                                                </tr>

                                                <tr>
                                                    <td></td>
                                                </tr>
                                                <tr>
                                                    <td class=" auto-style1">Print</td>
                                                    <td class=" auto-style2">:</td>
                                                    <td class=" auto-style2">
                                               
                                                        <select id="ddlPrint" Class="selectInner"></select>

                                                    </td>
                                                </tr>

                                                <tr>
                                                    <td></td>
                                                </tr>
                                                <tr>
                                                    <td class=" auto-style1">Colour</td>
                                                    <td class=" auto-style2">:</td>
                                                    <td class=" auto-style2">


                                                           <select id="ddlColour" Class="selectInner"></select>
                                                    </td>
                                                </tr>



                                            </table>
                                        </td>
                                        <td style="width: 40px"></td>
                                        <td valign="top">
                                            <table>
                                                <tr>
                                                    <td align="left" class="auto-stylemain"></td>
                                                </tr>

                                                <tr>
                                                    <td class=" auto-style1">Quality<span style="color: red;" id="span_quality" runat="server" >*</span></td>
                                                    <td class=" auto-style2">:</td>
                                                    <td class=" auto-style2">
                                                     
                                                            <select id="ddlQuality" class="selectInner"></select>

                                                        
                                                </tr>
                                                <tr>
                                                    <td></td>
                                                </tr>

                                                <tr>
                                                    <td class=" auto-style1">Colour Type</td>
                                                    <td class=" auto-style2">:</td>
                                                    <td class=" auto-style2">
                                                 

                                                          <select id="ddlColourType" Class="selectInner"></select>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td></td>
                                                </tr>
                                                <tr>
                                                    <td></td>
                                                </tr>

                                            </table>
                                        </td>
                                    </tr>
                                </table>
                            </center>
                </div>
                <div id="div_Step3" style="text-align: left;">
                    <center>
                                <table class="internalTable">
                                    <tr>
                                        <td>
                                            <div id="fabric_Confirmed" runat="server">
                                                <table>
                                                    <tr>
                                                        <td class="auto-style1" style="color: black">Fabric Confirmed</td>
                                                    </tr>
                                                    <tr>
                                                        <td class="auto-style1">
                                                            <asp:Label ID="lblWidth" runat="server" Text="Width" ForeColor="Gray" ></asp:Label><span style="color: red">*</span>
                                                        </td>
                                                        <td class="auto-style2">:</td>
                                                        <td class="auto-style2">
                                                            <input type="text" id="TxtWidth" class="textboxEditable" Style="position: absolute; text-align: right;" onkeypress="return restrictInput(this, event, integerOnly);" />
                                                                <select id="ddlWidth" Class="selectEditable" onchange="DisplayText3(this)"></select>

                                                         
                                                        </td>
                                                    </tr>

                                                    <tr>
                                                        <td class="auto-style1">Cutting Avg<span style="color: red">*</span></td>
                                                        <td class="auto-style2">:</td>
                                                        <td class="auto-style2">

                                                              <input type="text" id="txt_CuttingAvg"  Class="inputInner_Numeric" onkeypress="return restrictInput(this, event, integerOnly);"/>

                                                            
                                                        </td>

                                                    </tr>
                                                    <tr>
                                                        <td class="auto-style1">Purchase Type<span style="color: red">*</span></td>
                                                        <td class="auto-style2">:</td>
                                                        <td class="auto-style2">
                                                            <select id="ddlPurchaseType" Class="selectInner">
                                                                <option value="0">-Select-</option>
                                                                <option value="1">Imported</option>
                                                                <option value="2">Local</option>
                                                            </select>
                                                        
                                                        </td>

                                                    </tr>
                                                </table>
                                            </div>
                                        </td>
                                        <td style="width: 40px"></td>
                                        <td>
                                            <div id="fabric_Confirmed2" runat="server">
                                                <table>
                                                    <tr>
                                                        <td class="auto-style1" style="color: black"></td>
                                                    </tr>

                                                    <tr>
                                                        <td class="auto-style1">Consumption UOM<span style="color: red">*</span></td>
                                                        <td class=" auto-style2">:</td>
                                                        <td class=" auto-style2">
                                                        
                                                             <select id="ddlConsumptionUOM" Class="selectInner"></select>

                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td class=" auto-style1">Purchase UOM <span style="color: red">*</span></td>
                                                        <td class=" auto-style2">:</td>
                                                        <td class=" auto-style2">

                                                                <select id="ddlPurchaseUOM" Class="selectInner"></select>

                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td></td>
                                                    </tr>
                                                    <tr>
                                                        <td class=" auto-style1"><span style="color: red"></span></td>
                                                        <td class=" auto-style2"></td>
                                                        <td class=" auto-style2"></td>
                                                    </tr>
                                                </table>
                                            </div>
                                        </td>
                                    </tr>

                                    <tr>
                                        <td>
                                            <table id="pnl_Imported" runat="server" >

                                                <tr>
                                                    <td class="auto-style1">Garment Description</td>
                                                    <td class="auto-style2">:</td>
                                                    <td class="auto-style2">
                                                           <input type="text" id="txtGarmentDesc"  Class="inputInner" />
                                                        
                                                    </td>
                                                </tr>

                                                <tr>
                                                    <td class=" auto-style1">Process</td>
                                                    <td class=" auto-style2">:</td>
                                                    <td class=" auto-style2">
                                                     
                                                            <select id="ddlProcess" Class="selectInner"></select>

                                                    </td>
                                                </tr>

                                                <tr>
                                                    <td class=" auto-style1">GSM</td>
                                                    <td class=" auto-style2">:</td>
                                                    <td class=" auto-style2">
                                                            <input type="text" id="txt_GSM"  Class="inputInner_Numeric"  MaxLength="10" onkeypress="return restrictInput(this, event, integerOnly);"/>
                                                        </td>
                                                </tr>
                                                <tr>
                                                    <td class=" auto-style1">Req. Quantity </td>
                                                    <td class=" auto-style2">:</td>
                                                    <td class=" auto-style2">
                                                     <input type="text" id="txtReqQty"  Class="inputInner_Numeric"  onkeypress="return restrictInput(this, event, integerOnly);"/>


                                                        </td>
                                                </tr>
                                               <%-- <tr style="display: none">
                                                    <td class=" auto-style1">Wastage Claimed</td>
                                                    <td class=" auto-style2">:</td>
                                                    <td class=" auto-style2">
                                                            <input type="text" id="txtWastageClaimed"  Class="inputInner_Numeric" onkeypress="return restrictInput(this, event, integerOnly);"/>
                                            </td>
                                                </tr>--%>
                                                <tr>
                                                    <td class=" auto-style1">Marker Wastage</td>
                                                    <td class=" auto-style2">:</td>
                                                    <td class=" auto-style2">
                                                               <input type="text" id="txtMarkerWastage"  Class="inputInner_Numeric"  onkeypress="return restrictInput(this, event, integerOnly);"/>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class=" auto-style1">Total Qty</td>
                                                    <td class=" auto-style2">:</td>
                                                    <td class=" auto-style2">
                                                        <input type="text" id="txtTotalQty"  Class="inputInner_Numeric" onkeypress="return restrictInput(this, event, integerOnly);"/>
                                                        </td>
                                                </tr>




                                            </table>
                                        </td>
                                        <td style="width: 40px"></td>
                                        <td>
                                            <table id="pnl_Imported2" runat="server">
                                                <tr>
                                                    <td class=" auto-style1">Dlv Terms</td>
                                                    <td class=" auto-style2">:</td>
                                                    <td class=" auto-style2" align="left">
                                                        <select id="ddDlvTerms" Class="selectInner">
                                                               <option value="- Select -">- Select -</option>
                                                               <option value="C&F">C&F</option>
                                                               <option value="CIF">CIF</option>
                                                               <option value="FOB">FOB</option>
                                                               <option value="FCA">FCA</option>
                                                            </select>
                                                 
                                                 

                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class=" auto-style1">Payment Terms</td>
                                                    <td class=" auto-style2">:</td>
                                                    <td class=" auto-style2">

                                                               <select id="ddlPaymentTerms" Class="selectInner">
                                                                   
                                                               <option value="- Select -">- Select -</option>
                                                               <option value="D/D">D/D</option>
                                                               <option value="D/P">D/P</option>
                                                               <option value="L/C">L/C</option>
                                                               <option value="TT">TT</option>
                                                                   <option value="CREDIT CARD">CREDIT CARD</option>
                                                                   <option value="FOC">FOC</option>
                                                            </select>


                                                    </td>
                                                </tr>

                                                <tr>
                                                    <td class=" auto-style1">Mode</td>
                                                    <td class=" auto-style2">:</td>
                                                    <td class=" auto-style2">
                                                            

                                                                 <select id="ddlShippedMode" Class="selectInner">
                                                                    <option value="- Select -">- Select -</option>
                                                               <option value="Air">Air</option>
                                                               <option value="C&F Air">C&F Air</option>
                                                               <option value="Sea">Sea</option>
                                                               <option value="Air-Sea">Air-Sea</option>
                                                                   <option value="Sea-Air">Sea-Air</option>
                                                                   <option value="By Road">By Road</option>
                                                                 <option value="DMM">DMM</option>  
                                                                 </select>
                                                  
                                                                 </td>
                                                </tr>

                                                <tr>
                                                    <td class=" auto-style1">In House Date</td>
                                                    <td id="Td1" runat="server" class="auto-style2">:</td>
                                                    <td class="auto-style2">
                                                            <input type="text" id="txtHouseDate"  Class="inputDate" />
                                                        

                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class=" auto-style1">Preferred Supplier</td>
                                                    <td id="Td2" runat="server" class="auto-style2">:</td>
                                                    <td class="auto-style2">
                                                     
                                                        <select id="ddlPreferredSupplier" Class="selectInner"></select>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class=" auto-style1">Fabric Remarks</td>
                                                    <td id="Td3" runat="server" class="auto-style2">:</td>
                                                    <td class="auto-style2">
                                                         <textarea placeholder="Enter Remarks" cols="30" rows="8" name="TxtRemarks" id="txtFabricRemarks" style="resize:none" class="textarea" ></textarea>

                                                       </td>
                                                </tr>


                                            </table>
                                        </td>
                                    </tr>
                                </table>

                            </center>
                </div>
                <div id="div_Step4" style="text-align: left;">
                    <center>
                              


                                <table class="internalTable">

                                    <tr>
                                        <td>
                                            <table>
                                                <tr>
                                                    <td valign="top">
                                                        <table>
                                                            <tr>
                                                                <td colspan="3" class="auto-style1" style="color: black">Budgeting</td>

                                                            </tr>
                                                            <tr>
                                                                <td colspan="3"></td>
                                                            </tr>

                                                            <tr>
                                                                <td class="auto-style1" colspan="3">
                                                                    <input type="radio" id="BudgtingType1" name="BudgtingType" checked="checked" />Actual
                                                                        <input type="radio" id="BudgtingType2" name="BudgtingType" />Approx
                                                                                                                   



                                                                    &nbsp;</td>
                                                            </tr>

                                                            <tr>
                                                                <td class="auto-style1">
                                             
                                                                    <a onclick="return  OpenBudgetingFabric();" class="LnkLabel">Fabric</a>
                                                        
                                                                    <span style="color: red">*</span></td>
                                                                <td class="auto-style2">:</td>
                                                                <td class="auto-style2">
                                                                    <input type="text" id="txt_Fabric" Class="input_Numeric" OnChange="Sum_BudgetCosts(0);" onkeypress="return restrictInput(this, event, integerOnly);" onclick="return ShowProdCost(1);" MaxLength="10" TabIndex="1" onfocus="this.select();" value="0"/>                                                                   


                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td></td>
                                                                <td></td>
                                                                <td></td>
                                                            </tr>
                                                            <tr>
                                                                <td class="auto-style1">
                                                                    <a onclick="return  ShowProdCost(2);" class="LnkLabel">Accessory</a>
                                                                 
                                                                    <span style="color: red">*</span></td>
                                                                <td class="auto-style2">:</td>
                                                                <td class="auto-style2">
                                                                    <input type="text" id="txt_Accessory" Class="input_Numeric" OnChange="Sum_BudgetCosts(0);" onkeypress="return restrictInput(this, event, integerOnly);"  onclick="return ShowProdCost(2);" MaxLength="10" TabIndex="1" onfocus="this.select();" value="0"/ >                                                                  


                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td></td>
                                                                <td></td>
                                                                <td></td>
                                                            </tr>
                                                            <tr>
                                                                <td class="auto-style1">
                                                                    <a onclick="return  ShowProdCost(3);" class="LnkLabel">Production</a>

                                                                    <span style="color: red">*</span></td>
                                                                <td class="auto-style2">:</td>
                                                                <td class="auto-style2">
                                                                    <input type="text" id="txt_Production" Class="input_Numeric" OnChange="Sum_BudgetCosts(0);" onkeypress="return restrictInput(this, event, integerOnly);"  onclick="return ShowProdCost(3);" MaxLength="10" TabIndex="1" onfocus="this.select();" value="0"/>
                                                                    

                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td></td>
                                                                <td></td>
                                                                <td></td>
                                                            </tr>
                                                            <tr>
                                                                <td class="auto-style1">
                                                                    <a onclick="return  ShowProdCost(4);" class="LnkLabel">Others</a>
                                                                    


                                                                    <span style="color: red">*</span></td>
                                                                <td class="auto-style2">:</td>
                                                                <td class="auto-style2">
                                                                    <input type="text" id="txt_Others" Class="input_Numeric" OnChange="Sum_BudgetCosts(0);" onkeypress="return restrictInput(this, event, integerOnly);"  onclick="return ShowProdCost(4);" MaxLength="10" TabIndex="1" onfocus="this.select();" value="0"/>
                                                                    

                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td></td>
                                                                <td></td>
                                                                <td></td>
                                                            </tr>
                                                            <tr>
                                                                <td class="auto-style1">

                                                                    <asp:Label ID="lnkbtn_Total" runat="server" Font-Underline="false" Text="Total"></asp:Label>
                                                                </td>
                                                                <td class="auto-style2">:</td>
                                                                <td class="auto-style2">
                                                                    <input type="text" id="txt_Total" Class="input_Numeric" MaxLength="10" disabled="disabled" />
                                                                    
                                                                </td>
                                                            </tr>
                                                        </table>



                                                    </td>
                                                    <td style="width: 40px"></td>
                                                    <td style="vertical-align: top; padding-top: 50px">
                                                        <asp:Panel ID="Panel_gvProdCost" runat="server" HorizontalAlign="Left" Width="320px" Height="310px" ScrollBars="None" CssClass="Hide">
                                                            <span class="tdStyle" style="font-family: Calibri; color: black">Production</span>

                                                           <%-- <telerik:RadGrid ID="gv_ProdCost" runat="server" Width="300px" AutoGenerateColumns="False"
                                                                Skin="Office2007" AllowSorting="true" MasterTableView-AllowSorting="true"
                                                                PageSize="12" AllowPaging="false" >
                                                                <PagerStyle Mode="NextPrevAndNumeric" />
                                                                <HeaderStyle Font-Bold="true" />
                                                                <GroupingSettings CaseSensitive="false" />
                                                                <ClientSettings Scrolling-AllowScroll="true" Scrolling-ScrollHeight="280px" Scrolling-UseStaticHeaders="true"></ClientSettings>

                                                                <MasterTableView>
                                                                    <Columns>
                                                                        <telerik:GridTemplateColumn ItemStyle-Width="30px" HeaderStyle-Width="30px" HeaderText="S.No.">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lbl_SNo" runat="server" Text="<%#Container.DataSetIndex + 1 %>"></asp:Label>
                                                                            </ItemTemplate>
                                                                        </telerik:GridTemplateColumn>
                                                                        <telerik:GridTemplateColumn ItemStyle-Width="200px" HeaderStyle-Width="150px" HeaderText="Type">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lbl_ID" runat="server" Text='<%#Eval("ID") %>' Visible="false"></asp:Label>
                                                                                &nbsp;&nbsp;
                                                                  <u><font color="blue">
                                                                      <asp:LinkButton ID="lbl_Type" runat="server" Text='<%#Eval("Accessory") %>'></asp:LinkButton></font></u>
                                                                            </ItemTemplate>
                                                                        </telerik:GridTemplateColumn>
                                                                        <telerik:GridTemplateColumn ItemStyle-Width="60px" HeaderStyle-Width="90px" HeaderText="Value">
                                                                            <ItemTemplate>

                                                                                <asp:TextBox ID="txt_Cost" runat="server" Style="text-align: right" onkeypress="return restrictInput(this, event, integerOnly);" Width="65px" Height="12px" MaxLength="10" Text='<%#Eval("Rate") %>'></asp:TextBox>
                                                                            </ItemTemplate>
                                                                        </telerik:GridTemplateColumn>

                                                                    </Columns>
                                                                </MasterTableView>
                                                            </telerik:RadGrid>--%>

                                                        </asp:Panel>
                                                        <asp:Panel ID="Panel_gvOtherCost" runat="server" HorizontalAlign="Left" Width="300px" CssClass="Hide">
                                                            <span class="tdStyle" style="font-family: Calibri; color: black">Other</span>
                                                            <br />
                                                            <br />
                                                        <%--    <telerik:RadGrid ID="gv_OtherCost" runat="server" Width="300px" AutoGenerateColumns="False"
                                                                Skin="Office2007" AllowSorting="true" MasterTableView-AllowSorting="true"
                                                                PageSize="12" AllowPaging="false" >
                                                                <PagerStyle Mode="NextPrevAndNumeric" />
                                                                <HeaderStyle Font-Bold="true" />
                                                                <GroupingSettings CaseSensitive="false" />

                                                                <MasterTableView>
                                                                    <Columns>
                                                                        <telerik:GridTemplateColumn ItemStyle-Width="20px" HeaderText="S.No.">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lbl_SNo" runat="server" Text="<%#Container.DataSetIndex + 1 %>"></asp:Label>
                                                                            </ItemTemplate>
                                                                        </telerik:GridTemplateColumn>
                                                                        <telerik:GridTemplateColumn ItemStyle-Width="200px" HeaderText="Type">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lbl_ID" runat="server" Text='<%#Eval("ID") %>' Visible="false"></asp:Label>
                                                                                &nbsp;&nbsp;
                                                                        <u><font color="blue">

                                                          <asp:LinkButton ID="lbl_Type" runat="server" Text='<%#Eval("Accessory") %>'></asp:LinkButton></font></u>
                                                                            </ItemTemplate>
                                                                        </telerik:GridTemplateColumn>
                                                                        <telerik:GridTemplateColumn ItemStyle-Width="80px" HeaderText="Value">
                                                                            <ItemTemplate>
                                                                                <asp:TextBox ID="txt_Cost" runat="server" Style="text-align: right" OnChange="Sum_OtherCost();" onkeypress="return restrictInput(this, event, integerOnly);" Width="65px" Height="12px" MaxLength="10" Text='<%#Eval("Rate") %>'></asp:TextBox>
                                                                            </ItemTemplate>
                                                                        </telerik:GridTemplateColumn>

                                                                    </Columns>
                                                                </MasterTableView>
                                                            </telerik:RadGrid>--%>


                                                        </asp:Panel>
                                                        <asp:Panel ID="PnlGroupAccBudgeting" runat="server" HorizontalAlign="Left" Width="300px" CssClass="Hide">
                                                            <span class="tdStyle" style="font-family: Calibri; color: black">Accessory</span>
                                                            <br />
                                                            <br />

                                             <%--               <telerik:RadGrid ID="gv_GropAccBudgeting" runat="server" Width="300px" AutoGenerateColumns="False"
                                                                Skin="Office2007" AllowSorting="true" MasterTableView-AllowSorting="true"
                                                                PageSize="12" AllowPaging="false" >
                                                                <PagerStyle Mode="NextPrevAndNumeric" />
                                                                <HeaderStyle Font-Bold="true" />
                                                                <GroupingSettings CaseSensitive="false" />
                                                                <ClientSettings ClientEvents-OnRowClick="OpenBudgetingAccessory"></ClientSettings>
                                                                <MasterTableView>
                                                                    <Columns>
                                                                        <telerik:GridTemplateColumn ItemStyle-Width="20px" HeaderText="S.No.">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lbl_SNo" runat="server" Text="<%#Container.DataSetIndex + 1 %>"></asp:Label>
                                                                            </ItemTemplate>
                                                                        </telerik:GridTemplateColumn>
                                                                        <telerik:GridTemplateColumn ItemStyle-Width="200px" HeaderText="Type">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lbl_ID" runat="server" Text='<%#Eval("ID") %>' Visible="false"></asp:Label>
                                                                                &nbsp;&nbsp;
                                                                                       <u><font color="blue">
                                                                                           <asp:LinkButton ID="lbl_Type" runat="server" Text='<%#Eval("Accessory") %>'></asp:LinkButton></font></u>
                                                                            </ItemTemplate>
                                                                        </telerik:GridTemplateColumn>
                                                                        <telerik:GridTemplateColumn ItemStyle-Width="80px" HeaderText="Value">
                                                                            <ItemTemplate>
                                                                                <asp:TextBox ID="txt_Cost" runat="server" Style="text-align: right" OnChange="Sum_OtherCost();" onkeypress="return restrictInput(this, event, integerOnly);" Width="65px" MaxLength="10" Text='<%#Eval("Rate") %>'></asp:TextBox>
                                                                            </ItemTemplate>
                                                                        </telerik:GridTemplateColumn>

                                                                    </Columns>
                                                                </MasterTableView>
                                                            </telerik:RadGrid>--%>


                                                        </asp:Panel>

                                                    </td>


                                                </tr>
                                            </table>

                                        </td>
                                    </tr>
                                </table>


                            </center>
                </div>
                <div id="div_Step5">
                    <center>

                                   <table class="internalTable">
                                <tr>
                                    <td >
                                        <table>
                                            <tr>
                                                <td class="auto-style1" style="color: black">TNA Detail</td>
                                            </tr>
                                            <tr>
                                                <td class="auto-style1">PD Merchant<span style="color: red">*</span></td>
                                                <td class="auto-style2">:</td>
                                                <td class="auto-style2">
                                                    <select id="ddlSamplingMerchandiser" Class="selectInner" ></select>
                                                   
                                                </td>
                                            </tr>
                                            <tr>
                                                <td></td>
                                                <td></td>
                                                <td></td>
                                            </tr>
                                            <tr>
                                                <td class=" auto-style1">Prod Merchant<span style="color: red">*</span></td>
                                                <td class="auto-style2">:</td>
                                                <td class="auto-style2">
                                                  <select id="ddlProductionMerchandiser" Class="selectInner"></select>
                                                    
                                                </td>
                                            </tr>
                                            <tr>
                                                <td></td>
                                                <td></td>
                                                <td></td>
                                            </tr>
                                            <tr>
                                                <td class="auto-style1">Manufacturing Unit</td>
                                                <td class="auto-style2">:</td>
                                                <td class="auto-style2">
                                                         <select id="ddlManufacturingUnit" Class="selectInner"></select>
                                                 
                                                </td>

                                            </tr>
                                        </table>
                                    </td>
                                    <td style="width: 40px"></td>
                                    <td style="vertical-align:top">
                                        <table>

                                            <tr>
                                                <td class="auto-style1">&nbsp;</td>
                                                <td class="auto-style2">&nbsp;</td>
                                                <td class="auto-style2">
                                                    &nbsp;</td>
                                            </tr>
                                            <tr>
                                                <td class="auto-style1">Fabric Coordinator for T&amp;A<span style="color: red">*</span></td>
                                                <td class="auto-style2">:</td>
                                                <td class="auto-style2">
                                                         <select id="ddlFabricCoordinatorForTA" Class="selectInner"></select>

                                                 
                                                </td>
                                            </tr>
                                            <tr>
                                                <td></td>
                                                <td></td>
                                                <td></td>
                                            </tr>
                                            <tr>
                                                <td class="auto-style1">Acc. Coordinator for T&A<span style="color: red">*</span></td>
                                                <td class="auto-style2">:</td>
                                                <td class="auto-style2">
                                                    <select id="ddlAccessoryCoordinatorForTA" Class="selectInner"></select>
                                                   
                                                </td>
                                            </tr>
                                            <tr>
                                                <td></td>
                                                <td></td>
                                                <td></td>
                                            </tr>
                                            <tr>
                                                <td class="auto-style1">PD for T&amp;A<span style="color: red">*</span></td>
                                                <td class="auto-style2">:</td>
                                                <td class="auto-style2">
                                                        <select id="ddlPDForTA" Class="selectInner"></select>                                                   
                                                </td>

                                            </tr>


                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td>

                                

                                    </td>
                                    <td style="width: 40px"></td>
                                    <td>
                                  
                                    </td>
                                </tr>
                            </table>

                                <table class="internalTable">
                                <tr>
                                    <td >
                                        <table>
                                             <tr>
                                        <td colspan="3" class="auto-style1" style="color: black">Delivery Plan</td>
                                    </tr>
                                    <tr>
                                        <td></td>
                                    </tr>
                                    <tr>
                                        <td class="auto-style1">Country<span style="color: red">*</span></td>
                                        <td class="auto-style2">:</td>
                                        <td class="auto-style2">
                                                 <select id="ddlCountry" Class="selectInner"></select>
                                            
                                        </td>
                                    </tr>
                                    <tr>
                                        <td></td>
                                        <td></td>
                                        <td></td>
                                    </tr>
                                    <tr>
                                        <td class="auto-style1">Quantity<span style="color: red">*</span></td>
                                        <td class="auto-style2">:</td>
                                        <td class="auto-style2">
                                            <input type="text" id="txtQuantity_DeliveryPlan" Class="inputInner_Numeric" MaxLength="6" onkeypress="return restrictInput(this, event, integerOnly);"/>
                                          

                                        </td>
                                    </tr>
                                    <tr>
                                        <td></td>
                                        <td></td>
                                        <td></td>
                                    </tr>
                                    <tr>
                                        <td class="auto-style1">Mode<span style="color: red">*</span></td>
                                        <td class="auto-style2">:</td>
                                        <td class="auto-style2">

                                            <select Class="selectInner" id="ddlMode" >
                                                <option value="0">- Select -</option>
                                                <option value="Air">Air</option>
                                                <option value="C&F Air">C&F Air</option>
                                                <option value="Sea">Sea</option>
                                                <option value="Air-Sea">Air-Sea</option>
                                                <option value="Sea-Air">Sea-Air</option>
                                                <option value="By Road">By Road</option>
                                                <option value="DMM">DMM</option>
                                            </select>
                                           
                                        </td>
                                    </tr>
                                        </table>
                                    </td>
                                    <td style="width: 40px"></td>
                                    <td style="vertical-align:top">
                                        <table>
                                               <tr>
                                        <td colspan="3" class="auto-style1" style="color: black"></td>
                                    </tr>
                                    
        <tr>
                                        <td class="auto-style1">Production Premises<span style="color: red">*</span></td>
                                        <td class="auto-style2">:</td>
                                        <td class="auto-style2">
                                              <select id="ddlPremises" Class="selectInner"></select>

                                    
                                        </td>
                                    </tr>
                                    <tr>
                                        <td></td>
                                        <td></td>
                                        <td></td>
                                    
                                    </tr>
                                    <tr>
                                        <td class="auto-style1">Delivery Date<span style="color: red">*</span></td>
                                        <td class="auto-style2">:</td>
                                        <td class="auto-style2">
                                            <input type="text" Class="inputDate" id="txtDeliveryDate"/>
                                      
                                        </td>
                                    </tr>
                                    <tr>
                                        <td></td>
                                        <td></td>
                                        <td></td>
                                    </tr>

                                    <tr>
                                        <td class="auto-style1">PCD/END PCD</td>
                                        <td class="auto-style2">:</td>
                                        <td class="auto-style2">
                                                 <input type="text" Class="inputDate" id="txtPCd"/>
                                         
                                            <input type="text" Class="inputDate" id="TxtEndPCD"/>

                                         
                                        </td>
                                    </tr>


                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td>

                                

                                    </td>
                                    <td style="width: 40px"></td>
                                    <td>
                                  
                                    </td>
                                </tr>
                            </table>
                            
                                 
                            </center>
                </div>
                <div id="div_Step6">
                    <center>
                         
                                   </center>
                </div>
                <div id="div_Step7">
                    <center>
                            <table class="internalTable">
                                <tr>
                                    <td>
                                        <table>
                                            <tr>
                                                <td class="auto-style1" style="color: black" colspan="3">FOB Detail</td>
                                            </tr>
                                            <tr>
                                                <td class="auto-style1">Order Price<span style="color: red">*</span></td>
                                                <td class="auto-style2">:</td>
                                                <td class="auto-style2" align="left">
                                                    <input type="text" id="txtOrderProce" maxlength="10" class="inputInner_Numeric" onkeypress="return restrictInput(this, event, integerOnly);"/>

                                                </td>
                                            </tr>
                                            <tr>
                                                <td></td>
                                                <td></td>
                                                <td>
                                                    <input type="radio" id="rblOrerPrice1" name="rblOrerPrice" value="0" />
                                                    Actual
                                                        <input type="radio" id="rblOrerPrice2" name="rblOrerPrice" value="1" />
                                                    Approx
                                                       

                                                </td>
                                            </tr>

                                            <tr>
                                                <td class="auto-style1">Currency<span style="color: red">*</span></td>
                                                <td class="auto-style2">:</td>
                                                <td class="auto-style2" align="left">
                                                    <select id="ddlCurrency" class="selectInner"></select>                                                    
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td style="width: 40px"></td>
                                    <td>
                                        <table>
                                            <tr>
                                                <td class="auto-style1" style="color: black" colspan="3"></td>
                                            </tr>

                                            <tr>
                                                <td class="auto-style1">Currency Conv. Rate<span style="color: red">*</span></td>
                                                <td class="auto-style2">:</td>
                                                <td class="auto-style2" align="left">
                                                    <input type="text" class="inputInner_Numeric" id="txtCurrencyConvRate" onkeypress="return restrictInput(this, event, integerOnly);"/>
                                                    
                                                </td>
                                            </tr>
                                         
                                            <tr>
                                                <td class="auto-style1">Costing Conv. Rate<span style="color: red">*</span></td>
                                                <td class="auto-style2">:</td>
                                                <td class="auto-style2" align="left">
                                                    <input type="text" class="inputInner_Numeric" id="txtCostingConvRate" onkeypress="return restrictInput(this, event, integerOnly);"/>

                                                </td>
                                            </tr>
                                         
                                            <tr>
                                                <td class="auto-style1">Dlv Terms<span style="color: red">*</span></td>
                                                <td class="auto-style2">:</td>
                                                <td class="auto-style2" align="left">
                                                    <select id="ddlDlvTermsPriceDetail" class="selectInner">
                                                        <option value="0">- Select -</option>
                                                        <option value="C&F">C&F</option>
                                                        <option value="CIF">CIF</option>
                                                        <option value="FOB">FOB</option>
                                                        <option value="FCA">FCA</option>

                                                    </select>
                                                    
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <table>
                                            <tr>
                                                <td class="auto-style1" style="color: black" colspan="3">Payment Detail</td>
                                            </tr>
                                            <tr>
                                                <td class="auto-style1">Payment Coordinator</td>
                                                <td class="auto-style2">:</td>
                                                <td class="auto-style2" align="left">
                                                    <input type="text" class="inputInner" id="txtPaymentCordinato" />
                                                    
                                                </td>
                                            </tr>
                                            <tr>
                                                <td></td>
                                                <td></td>
                                                <td></td>
                                            </tr>
                                            <tr>
                                                <td class="auto-style1">Phone Number</td>
                                                <td class="auto-style2">:</td>
                                                <td class="auto-style2" align="left">
                                                    <input type="text" class="inputInner_Numeric" id="txtPhone_Payment"  onkeypress="return restrictInput(this, event, integerOnly);"/>
                                                    
                                                </td>
                                            </tr>
                                            <tr>
                                                <td></td>
                                                <td></td>
                                                <td></td>
                                            </tr>
                                            <tr>
                                                <td class="auto-style1">Email</td>
                                                <td class="auto-style2">:</td>
                                                <td class="auto-style2" align="left">
                                                    <input type="text" class="inputInner" id="txtEmail_Payment" name="Email"/>

                                                </td>

                                            </tr>

                                        </table>
                                    </td>
                                    <td style="width: 40px"></td>
                                    <td>
                                        <table>
                                            <tr>
                                                <td class="auto-style1" style="color: black" colspan="3"></td>
                                            </tr>
                                            <tr>
                                                <td class="auto-style1">Merchant Coordinator</td>
                                                <td class="auto-style2">:</td>
                                                <td class="auto-style2" align="left">
                                                    <input type="text" class="inputInner" id="txtMerchantCoordinator" name="Email" />

                                                </td>
                                            </tr>
                                            <tr>
                                                <td></td>
                                                <td></td>
                                                <td></td>
                                            </tr>
                                            <tr>
                                                <td class="auto-style1">Phone Number</td>
                                                <td class="auto-style2">:</td>
                                                <td class="auto-style2" align="left">
                                                    <input type="text" class="inputInner_Numeric" id="txtPhone_Merchant" onkeypress="return restrictInput(this, event, integerOnly);"/>

                                                </td>
                                            </tr>
                                            <tr>
                                                <td></td>
                                                <td></td>
                                                <td></td>
                                            </tr>
                                            <tr>
                                                <td class="auto-style1">Email</td>
                                                <td class="auto-style2">:</td>
                                                <td class="auto-style2" align="left">                                                     
                                                    
                                                    <input type="text" class="inputInner" id="txtEmail_Merchant" name="email"/>

                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                             </center>
                </div>
            </td>
        </tr>
        <tr>
            <td></td>
        </tr>
        <tr>
            <td class="auto-style2"></td>
        </tr>
        <caption>

            <tr>
                <td></td>
            </tr>
            <tr>
                <td></td>
            </tr>
            <tr>
                <td>
                    <table width="100%">
                        <tr>
                            <td style="text-align: right; padding-right: 40px"><span id="spanButtons" runat="server">
                                <img id="btn_Back1" title="btn_Back1" src="../../../images/btn_Back.png" alt="btn_Back" onclick="MoveTab(1,0);" width="80" style="cursor: pointer" height="25" class="hidediv" />
                                <img id="btn_Back2" title="btn_Back2" src="../../../images/btn_Back.png" alt="btn_Back" onclick="MoveTab(2,0);" width="80" style="cursor: pointer" height="25" class="hidediv" />
                                <img id="btn_Back3" title="btn_Back3" src="../../../images/btn_Back.png" alt="btn_Back" onclick="MoveTab(3,0);" width="80" style="cursor: pointer" height="25" class="hidediv" />
                                <img id="btn_Back4" title="btn_Back4" src="../../../images/btn_Back.png" alt="btn_Back" onclick="MoveTab(4,0);" width="80" style="cursor: pointer" height="25" class="hidediv" />
                                <img id="btn_Back5" title="btn_Back5" src="../../../images/btn_Back.png" alt="btn_Back" onclick="MoveTab(5,0);" width="80" style="cursor: pointer" height="25" class="hidediv" />
                                <img id="btn_Back6" title="btn_Back6" src="../../../images/btn_Back.png" alt="btn_Back" onclick="MoveTab(6,0);" width="80" style="cursor: pointer" height="25" class="hidediv" />
                                <img id="btn_Back7" title="btn_Back7" src="../../../images/btn_Back.png" alt="btn_Back" onclick="MoveTab(7,0);" width="80" style="cursor: pointer" height="25" class="hidediv" />



                                <img id="btn_Next1" title="Next" src="../../../images/btn_Next.png" alt="Next" onclick="MoveTab(1,0);" width="80" height="25" style="cursor: pointer" class="hidediv" />
                                <img id="btn_Next2" title="Next" src="../../../images/btn_Next.png" alt="Next" onclick="MoveTab(2,0);" width="80" height="25" style="cursor: pointer" class="Show" />
                                <img id="btn_Next3" title="Next" src="../../../images/btn_Next.png" alt="Next" onclick="MoveTab(3,0);" width="80" height="25" style="cursor: pointer" class="hidediv" />
                                <img id="btn_Next4" title="Next" src="../../../images/btn_Next.png" alt="Next" onclick="MoveTab(4,0);" width="80" height="25" style="cursor: pointer" class="hidediv" />
                                <img id="btn_Next5" title="Next" src="../../../images/btn_Next.png" alt="Next" onclick="MoveTab(5,0);" width="80" height="25" style="cursor: pointer" class="hidediv" />
                                <img id="btn_Next6" title="Next" src="../../../images/btn_Next.png" alt="Next" onclick="MoveTab(6,0);" width="80" height="25" style="cursor: pointer" class="hidediv" />
                                <img id="btn_Next7" title="Next" src="../../../images/btn_Next.png" alt="Next" onclick="MoveTab(7,0);" width="80" height="25" style="cursor: pointer" class="hidediv" />
                                <%-- <img id="btn_Next8" title="Next" src="../../../images/btn_Next.png" alt="Next" onclick="MoveTab(8,0);" width="80" height="25"  style="cursor: pointer" class="hidediv" />--%>
                            </span>
                                <asp:ValidationSummary ID="ValidationSummary1" runat="server" DisplayMode="BulletList" ShowMessageBox="true" ShowSummary="false" ValidationGroup="NextBtn" />
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </caption>
    </table>



    <div id="dialog" title="Confirmation Required">
        Are you sure to add new style?
    </div>
</asp:Content>


