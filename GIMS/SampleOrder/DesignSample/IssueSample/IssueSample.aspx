<%@ Page Language="C#" AutoEventWireup="true" Inherits="SampleOrder_DesignSample_IssueSample_IssueSample" Codebehind="IssueSample.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title id="Title">Design Issue Challan </title>

    <link href="../../../css/SampleBuyerOrder/SampleBuyerOrder.css" rel="stylesheet" />
    <script src="../../../JS/CommnUserControl/jquery-1.7.2.js"></script>
    <script src="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>
    <link href="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="../../../JS/SampleOrder_Js/DesignSample/IssueSample/IssueSample-1.3.js"></script>    
    <script src="../../../JS/CommnUserControl/jquery.jqGrid.min.js"></script>
    <script src="../../../JS/CommnUserControl/grid.locale-en.js"></script>
    <link href="../../../JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />

</head>
<body>
    <form id="form1" runat="server">
        <div style="width: 510px">
            <input type="hidden" id="HLogin" />
            <input type="hidden" id="HCompcode" />
            <input type="hidden" id="HChallanNo" />
          <input type="hidden" id="HSampleType" />
              <input type="hidden" id="HBuyerID" />
            
            <table>
                <tr>
                    <td class="Heading" style="width: 80px">Buyer
                   :
                    </td>
                    <td class="Heading" style="width:150px"> 
                                <label id="LblBuyer"></label>
                    </td>

                    <td class="Heading" style="width: 120px">                    
                        Style
                    </td>

                    <td class="Heading" style="width: 100px">                       
                          <label id="LblStyle"></label>
                    </td>


                </tr>

                   <tr>
                    <td class="Heading" style="width: 80px">
                        <label id="LblRefNo" style="display:none" ></label>
                        Challan No 
                    </td>
                    <td class="Heading" style="width: 10px">
                   <label id="LblGenChallanNo"></label>
                    </td>

                    <td class="Heading" style="width: 120px">                   

                    </td>

                    <td class="Heading" style="width: 80px">
                      

                    </td>



                </tr>
            </table>
            <table>

                <tr>
                    <td colspan="4" align="right">
                        <span style="padding-right:150px; font-family:Calibri;font-size:15px;font-weight:bold">ISSUE CHALLAN</span>
                                 <input type="button" id="BtnSave" value="Save" class="Button" />
               
                        <hr />
                    </td>
                </tr>
                <tr>
                    <td class="Heading">Party </td>
                    <td>
                        <select id="DDLParty" class="BDropDown" style="width: 215px">
                        </select>
                    </td>

                    <td></td>
                    <td></td>

                </tr>

                <tr>
                    <td class="Heading">Issue Date</td>
                    <td>
                        <input type="text" id="TxtIssueDate" class="Datetext" disabled="disabled" />
                    </td>
                    <td></td>
                    <td></td>
                </tr>

                <tr>
                    <td class="Heading">Ref. By</td>
                    <td>
                        <select id="DDLRefBy" class="BDropDown" style="width: 215px"></select>
                    </td>
                    <td>&nbsp;</td>
                    <td></td>
                </tr>

                <tr>
                    <td class="Heading"></td>
                    <td colspan="3">
                        <input type="text" id="TxtEmailId" class="Normaltext" style="width: 210px" value="" placeholder="Email Id" /></td>

                </tr>


                <tr>
                    <td class="Heading">Returnable</td>
                    <td colspan="3">
                        <input type="checkbox" id="ChkReturnable" />

                        <input type="text" id="TxtRetDate" class="Datetext" style="width: 118px;" placeholder="Return Date" disabled="disabled" />
                    </td>


                </tr>


                <tr>
                    <td colspan="4">
                        <textarea id="TxtRemarks" cols="60" rows="3" style="resize: none" placeholder="Remarks"></textarea>
                    </td>

                </tr>

                <tr>
                    <td colspan="4" align="center">
               
                        <hr />
                    </td>

                </tr>

                <tr>
                    <td colspan="4" align="center">
                        <div id="DivMainGrd">
                            <table id="GrdSampleIssue"></table>
                            <div id="GrdSampleIssuepaging"></div>
                        </div>

                </tr>
            </table>

            <div id="DivaddSampleEditIssue" style="display: none">
                <table>
                    <tr>
                        <td class="Heading">Party</td>
                        <td class="Heading">
                            <label id="LblParty"></label>
                            <input type="hidden" id="HRecId" />
                        </td>
                    </tr>
                    <tr>
                        <td class="Heading">Challan No</td>
                        <td class="Heading">
                            <label id="LblChallanNo"></label>
                        </td>
                    </tr>
                    <tr>
                        <td class="Heading">Rec. Date</td>
                        <td class="Heading">
                            <input type="text" id="txtRecDate" class="Datetext" />
                        </td>
                    </tr>

                    <tr>
                        <td colspan="2" class="Heading">
                            <textarea cols="30" rows="4" id="TxtRecRemarks" style="resize: none" placeholder="Receiving Remarks"></textarea>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2" class="Heading" align="center">
                            <input type="button" id="BtnSaveReceiving" value="Save" class="Button" />
                        </td>
                    </tr>

                </table>
            </div>
        </div>
    </form>
</body>
</html>
