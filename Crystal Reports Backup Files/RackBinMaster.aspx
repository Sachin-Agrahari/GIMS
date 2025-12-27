<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="Master_RackBinMaster" Codebehind="RackBinMaster.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <script src="../../../JS/CommnUserControl/jquery-1.7.2.js"></script>
    <script src="../../JS/Master/RackBin/MasterRackBin.js"></script>
    <link href="../../css/Master/RackBin/MasterRackBin.css" rel="stylesheet" />

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <input type="hidden" id="HRackID" />
    <div style="width: 598px; box-shadow: 1px 1px 5px #CCC; border-radius: 2px; border: 1px solid #CCC; min-height: 400px;">
        <center>
       <div style="width:599px;margin-top: 29px;">
       <label algin="center" style="font-size:18px; text-decoration:underline;" >Rack/Bin Master</label>
        <table style="width: 586px;">
            <tr>
                 <td>  <label class="lblHeadername">Premises</label> </td>
                  <td> <label class="lblHeadername">Rack No</label>   </td>
                 <td>  <label class="lblHeadername">Bin No</label>    </td>
                 <td>  <label class="lblHeadername">Capacity</label>    </td>
                <td></td>
            </tr>
            <tr>           
                <td><select id="DDLCompCode" class="MDropDown">
                                    </select></td>             
                <td>
                                        <div class="select-editable" style="width: 118px;border-radius: 3px;">
                                            <select id="DDLRackNO" name="D2" style="width: 120px;border-radius: 3px;">                            
                                            </select>
                                            <input id="txtRackNO" type="text" style="border-radius: 3px;" />
                                        </div>                  
                               </td>                          
                <td>
                    <input type="text" id="txtBinno" class="txt" />
                </td>
                <td>
                    <input type="text" id="txtCapacity" class="txt" style="width:55px; text-align:right" />
                </td>
                <td>
                    <input type="button" value="Save" class="BtnSave" id="btnRack" style="display:none"/>
                    <input type="button" value="Save" class="BtnSave"/ id="brnBin" style="display:none">
                    <input type="button" value="Save" class="BtnSave" id="btnSave" />
                   
                </td>
            </tr>
            <tr>
                <td colspan="5">
                    <hr />
                </td>
            </tr>
        </table>
       </div>
       <div style="width:586px">
           <div class="CSSTableGenerator">
           <table style="width: 586px;" id="MasterStock">
               <tr>
                <td>  <label class="lblHeadername">Premises</label> </td>
                  <td> <label class="lblHeadername">Rack No</label> </td>
                 <td>  <label class="lblHeadername">Bin No</label></td>    
                   <td style="text-align:right">  <label class="lblHeadername">Capacity</label></td>               
               </tr>

           </table>
               </div>
       </div>
   </center>
    </div>
    <br />
</asp:Content>

