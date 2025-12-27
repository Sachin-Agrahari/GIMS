<%@ Page Language="C#" AutoEventWireup="true" Inherits="Production_Entry_TechnicalSheet_DefaultPOP" Codebehind="DefaultPOP.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script src="/JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript">  </script>
    <%--<script src="../../../JS/Defect_And_Solution_js/Defect_And_Solution-0.9.js"></script>--%>
    <script src="../../../JS/Technical_Sheet_js/Technical_Sheet-0.1.js"></script>
    <style type="text/css">
        .InHead {
            padding-left: 3px;
        }

        .InHeadright {
            text-align: right;
            padding-right: 3px;
        }

        @media screen {
            .myButtons {
                visibility: visible;
            }
        }

        @media print {
            .myButtons {
                visibility: hidden;
            }
        }


        table {
            text-align: left;
            position: relative;
            border-collapse: collapse;
        }

        th, td {
            padding: 0.25rem;
        }

        tr.red th {
        }

        tr.green th {
        }

        tr.purple th {
            background: purple;
            color: white;
        }

        thead {
            background:#c0c0c0;
            position: sticky;
            top: 0;
            box-shadow: 0 2px 2px -1px rgba(0, 0, 0, 0.4);
        }

          th {
            background:#c0c0c0;
            box-shadow: 0 2px 2px -1px rgba(0, 0, 0, 0.4);
        }

        .TblClass td {
            padding-left: 5px;
            padding-right: 5px;
        }
    </style>

</head>
<body>
    <form id="form1" runat="server">
        <div>
            <input type="hidden" id="HSelRow" value="0" />
            <input type="hidden" id="HUserName" value="" />
            <input type="hidden" id="Hid" value="" />


            <table style="width: 1250px;">
                <tr>
                    <td style="width: 100px; font-weight: bold;" colspan="3">
                        <h2>TECHNICAL SHEET</h2>
                    </td>
                    <td>&nbsp;</td>

                    <td align="right">&nbsp;</td>
                </tr>
                <tr>
                    <td style="width: 100px; font-weight: bold;">Date
                    </td>
                    <td>
                        <input id="txtDDate" type="text" style="width: 85px; width: 144px;" class="textDate" />
                    </td>

                    <td style="width: 100px; font-weight: bold;">Premises                
                    </td>
                    <td>
                        <select id="ddlPremises" title="select unit" style="width: 150px;" class="DropDown">
                        </select>
                    </td>

                    <td align="right">
                        <input id="btnView" type="button" class="btnNew" value="Preview" />
                        <%--  <input id="btnSave" type="button" class="btnNew" value="Save"  />--%>
                    </td>
                </tr>
                <tr>
                    <td style="width: 100px; font-weight: bold;">&nbsp;</td>
                    <td>&nbsp;</td>
                    <td style="width: 100px; font-weight: bold;">&nbsp;</td>
                    <td>&nbsp;</td>
                    <td>&nbsp;</td>
                </tr>

                <tr>
                    <td colspan="5">
                        <div style="max-height: 600px; overflow-y: scroll;">
                            <table id="tblDefect_and_Solution" class="TblClass" style="width: 100%; font-size: 14px; border-collapse: collapse" cellspacing="5" cellpadding="5" border="1">
                                <thead>

                                    <tr style="background-color: #c0c0c0; border-bottom: solid 1px #000000; height: 25px; font-weight: bold;" class="red">
                                        <th class="InHead" style="width: 40px;">SL.NO</th>
                                        <th class="InHead" style="width: 120px;">PREMISES</th>
                                        <th class="InHead" style="width: 220px;">FABRIC/<br />CRITICAL OPERATION</th>
                                        <th class="InHead" style="width: 150px;">PROBLEM</th>
                                        <th class="InHead" style="width: 150px;">ORDINARY METHORD</th>

                                        <th class="InHead" style="width: 150px;">IMPROVED METHORD</th>
                                        <th class="InHead" colspan="2">SKETCH</th>
                                        <th style="width: 100px;"></th>
                                    </tr>

                                    <tr style="border-bottom: solid 3px #000000; height: 25px; font-weight: bold;" class="red">
                                        <th></th>
                                        <th style="vertical-align: top;">
                                            <select id="ddlType" title="select Line" style="width: 110px !important;" class="DropDownNoBorder">
                                                <option value="SEWING">SEWING</option>
                                                <option value="EMB./PRINTING">EMB./PRINTING</option>
                                                <option value="WASHING">WASHING</option>
                                                <option value="FINISHING">FINISHING</option>
                                                <option value="PACKING">PACKING</option>
                                            </select>
                                        </th>
                                        <th style="vertical-align: top;">
                                            <input type="text" id="TxtFabric" style="width: 90% !important; text-align: left; text-transform: uppercase" class="textNormal" placeholder="Fabric" />
                                        </th>
                                        <th rowspan="2" style="vertical-align: top;">
                                            <textarea id="TxtProblem" name="message" rows="3" cols="22"> </textarea>
                                        </th>
                                           <th rowspan="2" style="vertical-align: top;" >
                                            <textarea id="TxtOrSolution" name="message" rows="3" cols="22"> </textarea>
                                            <%--<input type="text" id="TxtSolution" style="width: 95% !important; text-transform: uppercase;height:50px;" class="textNormal" />--%>
                                        </th>
                                         <th rowspan="2" style="vertical-align: top;" >
                                            <textarea id="TxtSolution" name="message" rows="3" cols="22"> </textarea>
                                            <%--<input type="text" id="TxtSolution" style="width: 95% !important; text-transform: uppercase;height:50px;" class="textNormal" />--%>
                                        </th>
                                        <th rowspan="2" style="vertical-align: top;">
                                            <img id="img1" src="#" alt=""  style='max-height: 150px; max-width: 150px;' />
                                            <input type="file" id="txtfileupload1" class="txt" style="width: 80px" accept=".png, .jpg, .jpeg,.pdf" />
                                        </th>
                                        <th rowspan="2" style="vertical-align: top;">
                                            <img id="img2" src="#" alt="" style='max-height: 150px; max-width: 150px;'/>
                                            <input type="file" id="txtfileupload2" class="txt" style="width: 80px" accept=".png, .jpg, .jpeg,.pdf" />
                                        </th>
                                        <th rowspan="2" style="vertical-align: top;display:none;" > 
                                            <img id="img3" src="#" alt="" style='max-height: 150px; max-width: 150px;' />
                                            <input type="file" id="txtfileupload3" class="txt" style="width: 80px" accept=".png, .jpg, .jpeg,.pdf" />
                                        </th>
                                     
                                        <%--     <td style="display:none;" rowspan="2"  >
                                        <input type="file" id="txtfileupload4" class="txt" style="width: 80px" accept=".png, .jpg, .jpeg,.pdf" />
                                    </td>--%>
                                        <th style="width: 151px;vertical-align: top;" rowspan="2">
                                            <input id="btnAdd" type="button" class="btnNew" value="Add" style="width: 75px" />
                                            <input id="btnCancel" type="button" class="btnNew" value="Cancel" style="width: 50px; display: none" />
                                        </th>
                                    </tr>
                                    <tr class="red">
                                        <th></th>
                                        <th style="vertical-align: top;">
                                            <input type="text" id="TxtStyle" style="width: 90% !important; text-align: left; text-transform: uppercase" class="textNormal" placeholder="Style" />
                                        </th>
                                        <th style="vertical-align: top;">
                                            <input type="text" id="TxtC_Operation" style="width: 90% !important; text-align: left; text-transform: uppercase" class="textNormal" placeholder="CRITICAL OPERATION" />
                                        </th>

                                    </tr>
                                </thead>
                            </table>
                        </div>
                        <div id="DvBuyerSelPopup" style="display: none">
                            <table>
                                <tr>
                                    <td>Buyer:
                                    </td>
                                    <td>
                                        <select id="DDLBuyers" class="DropDown">
                                            <option value="0">-Select-</option>
                                        </select>
                                    </td>
                                    <td>
                                        <input type="button" id="BtnDone" class="btnNew" value="Show" />

                                    </td>
                                    <td>

                                        <input type="button" id="BtnExcel" class="btnNew myButtons" value="Export" />
                                    </td>
                                </tr>
                            </table>
                        </div>

                        <div id="dvPrint_Table" style="display: none">
                            <div style="width: 100%" align="right">
                                <input type="button" id="BtnPrint" class="btnNew myButtons" value="Print" />

                            </div>
                            <div id="DvExcel">
                                <table id="tblPrintInspectData" class="TblClass" style="width: 1000px; font-size: 14px; border-collapse: collapse" cellspacing="5" cellpadding="5" border="1">
                                    <thead>
                                        <tr style="background-color: #c0c0c0; border-bottom: solid 1px #000000; height: 25px; font-weight: bold;">

                                            <td class="InHead" style="width: 40px;">SL.NO</td>
                                            <td class="InHead" style="width: 120px;">PREMISES</td>
                                            <td class="InHead" style="width: 350px;">PROBLEM</td>

                                            <td class="InHead" style="width: 400px;" colspan="3">SKETCH</td>
                                            <td class="InHead" style="width: 350px;">SOLUTION</td>
                                        </tr>
                                    </thead>

                                </table>
                            </div>
                        </div>


                        <div id="DvConfirm" style="display: none">
                            <label id="Lblmsg">Are sure to Delete ?</label>
                        </div>

                    </td>
                </tr>
            </table>

        </div>
    </form>
</body>
</html>
