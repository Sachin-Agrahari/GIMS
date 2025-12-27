<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.Master" AutoEventWireup="true" Inherits="Production_Report_PackingReport_PackingReport" Codebehind="PackingReport.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src="../../../JS/CommnUserControl/jquery-1.7.2.js"></script>
    <script src="../../../JS/Production/PackingReport_JS/PackingReport.js"></script>
    <script src="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>
    <link href="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <style>
        .table {
            font: normal 11px Arial, Helvetica, sans-serif;
            border-collapse: collapse;
        }

        .RowHead {
            background-color: #c0c0c0;
            border-bottom: solid 2px #000000;
        }

        .FirsttHead {
            font-weight: bold;
            font-size: 13px;
            text-align: center;
            font-family: Tahoma;
        }

        .SectHead {
            font-weight: bold;
            font-size: 13px;
            text-align: center;
            font-family: Tahoma;
        }

        .CitemLeft {
            text-align: Left;
            font-size: 12px;
            vertical-align: top;
            font-weight: normal;
            font-family: Tahoma;
        }

        .CitemRight {
            text-align: right;
            font-size: 12px;
            vertical-align: top;
            font-weight: normal;
            font-family: Tahoma;
        }

        .ReportHeading {
            font-family: Tahoma;
            font-size: 15px;
            font-weight: bold;
        }

        .CompanyName {
            font-family: Tahoma;
            font-size: 20px;
            font-weight: bold;
        }

        .BDropDown {
            width: 120px;
            height: 23px;
            font-size: 12px;
            font-family: Calibri;
            text-align: left;
            padding-left: 1px;
            border-radius: 3px;
            box-shadow: 1px 1px 5px #CCC;
            border: 1px solid #CCC;
            padding-bottom: 4px;
        }

        .Button {
            font: bold 11px Arial, Helvetica, sans-serif;
            color: #FFFFFF;
            text-align: center;
            width: 80px;
            height: 25px;
            cursor: pointer;
            background: url(../../../images/btn1.png) 0px 0px no-repeat;
            border: 1px solid grey;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div>

        <table>

            <tr>
                <td align="left" colspan="3">
                    <input type="hidden" id="HCompcode" />
                    <table>

                        <tr>
                            <td class="st2" align="left"><span class="Heading">Permises : </span>

                                <select id="DDLPremises" class="BDropDown">
                                    <option value="0">- Select -</option>
                                </select>

                                <span class="Heading">Date : </span>
                                <input type="datetime" id="txtdate" style="font-family: Calibri; font-size: 12px; width: 80px" />

                            </td>
                            <td>
                                <input type="radio" name="RdDatatype" id="RdDatatype1" class="Heading" value="0" checked="checked" />
                                Today
                              <input type="radio" name="RdDatatype" id="RdDatatype2" class="Heading" value="1" />
                                Details
                             
                            </td>
                            <td>
                                <input type="button" class="Button" value="Show" id="Btnshow" />
                                <input type="button" class="Button" value="Print" id="BtnPrint" />
                        </tr>
                    </table>
                </td>

            </tr>
            <tr>
                <td>
                  <%--  <textarea id="printing-css" style="display: none;"> @media print   {  thead { display:table-header-group }     tbody { display:table-row-group }     tfoot { display:table-footer-group }    }</textarea>
                    <iframe id="printing-frame" name="print_frame" src=" " title=" " moznomarginboxes="" mozdisallowselectionprint="" style="display: none;" align="center"></iframe>--%>


                    <table id="PrintTable">
                        <thead>
                            <tr>
                                <th>
                                    <table>
                                    <tr>
                                        <td style="width: 25%; text-align: left; font-weight: bold; font-size: 13px; text-align: center; font-family: Tahoma;"></td>
                                        <td style="width: 40%; text-align: center; font-family: Tahoma; font-size: 15px; font-weight: bold;">
                                            <label id="LblCompanyName" style="font-family: Tahoma; font-size: 20px; font-weight: bold;"></label>
                                        </td>
                                        <td style="width: 35%; text-align: right;" class="SectHead"></td>


                                    </tr>
                                    <tr>
                                        <td style="width: 25%; text-align: left;font-weight: bold;font-size: 13px;text-align: center;font-family: Tahoma;">Date:<label id="LblDate"></label>
                                        </td>
                                        <td style="width: 40%; text-align: center; font-family: Tahoma; font-size: 15px; font-weight: bold;">
                                            <label id="LblReportName">Daily Packing Report</label></td>
                                        <td style="width: 35%; text-align: right; font-weight: bold; font-size: 13px; text-align: center; font-family: Tahoma;">Group By  <span style="color: #4242b4; padding-left: 5px;">Style/Item/Colour/Print</span></td>
                                    </tr>
                                    <tr>
                                        <td colspan="3">
                                            <table id="TblPacking" border="1" cellspacing="0" cellpadding="3" bordercolor="#7e7e7e" style="font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;">

                                                <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000;'>
                                                    <td colspan="5" style="font-weight: bold; font-size: 13px; text-align: center; font-family: Tahoma;">Style Details</td>
                                                    <td colspan="4" style="font-weight: bold; font-size: 13px; text-align: center; font-family: Tahoma;">Packing</td>
                                                    <td rowspan="2" style="font-weight: bold; font-size: 13px; text-align: center; font-family: Tahoma; width: 100px">Remark</td>
                                                </tr>
                                                <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000;'>
                                                    <td style="width: 130px; font-weight: bold; font-size: 13px; text-align: center; font-family: Tahoma;">Buyer Name</td>
                                                    <td style="width: 130px; font-weight: bold; font-size: 13px; text-align: center; font-family: Tahoma;">Style No</td>
                                                    <td style="width: 140px; font-weight: bold; font-size: 13px; text-align: center; font-family: Tahoma;">Colour</td>
                                                    <td style="width: 130px; font-weight: bold; font-size: 13px; text-align: center; font-family: Tahoma;">Item</td>
                                                    <td style="width: 60px; font-weight: bold; font-size: 13px; text-align: center; font-family: Tahoma;">Order Qty</td>
                                                    <td style="width: 60px; font-weight: bold; font-size: 13px; text-align: center; font-family: Tahoma;">Previous</td>
                                                    <td style="width: 60px; font-weight: bold; font-size: 13px; text-align: center; font-family: Tahoma;">Today</td>
                                                    <td style="width: 60px; font-weight: bold; font-size: 13px; text-align: center; font-family: Tahoma;">Total</td>
                                                    <td style="width: 60px; font-weight: bold; font-size: 13px; text-align: center; font-family: Tahoma;">Balance</td>
                                                </tr>

                                            </table>
                                        </td>
                                    </tr>
                                   </table>
                                </th>
                            </tr>
                        </thead>
                    </table>
            </tr>

        </table>


    </div>
</asp:Content>

