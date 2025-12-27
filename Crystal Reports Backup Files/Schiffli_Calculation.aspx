<%@ Page Language="C#" AutoEventWireup="true" Inherits="ExportOrder_Entry_Schiffli_Calculation_Schiffli_Calculation" Codebehind="Schiffli_Calculation.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml" moznomarginboxes="" mozdisallowselectionprint="">
<head runat="server">
    <title></title>
    <link href="../../../css/SchiffliCalculation/SchiffliCalculation.css" rel="stylesheet" />
    <script src="../../../JS/CommnUserControl/jquery-1.7.2.js"></script>
    <script src="../../../JS/SchiffliCalculation/SchiffliCalculation-2.3.js"></script>
</head>
<body>
    <form id="form1" runat="server">
        <input type="hidden" id="HType" />
        <input type="hidden" id="HKeyNumber" />
        <input type="hidden" id="HStyle" />
        <div id="Shiffile" class="">
            <table style="width: auto">
                <tr>
                    <td>
                        <input type="button" id="BtnSave" value="Save" class="btnSave" />
                        <input type="button" id="BtnPrint" value="Print" class="btnSave" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <table class="bordered" id="SchiffliCalculation" style="border-spacing: 0; width: auto; justify-content: center">
                            <thead>
                                <tr>
                                    <th>STYLE #</th>
                                    <th>FABRIC</th>
                                    <th>PRINT/COLOR</th>
                                    <th style="text-align: right;">Than<br />
                                        Recvd <span style="display: none; color: red" id="Alret">*</span> </th>
                                    <th style="text-align: right;">Bo
                                    <br />
                                        Qty</th>
                                    <th style="text-align: right;">Avg</th>
                                    <th style="text-align: right;">Than<br />
                                        /Avg</th>
                                    <th style="text-align: right;">Round
                                    <br />
                                        Off <span style="display: none; color: red" id="AlretR">*</span></th>

                                    <th style="text-align: right;">Bo.Qty<br />
                                        /Rf</th>
                                    <th style="text-align: right;">Required
                                        <br />
                                        Than
                                    </th>




                                    <th style="text-align: right; width: 41px;">Added
                                        <br />
                                        Wastage <span style="display: none; color: red" id="AlretW">*</span>
                                    </th>
                                    <th style="text-align: right;"></th>
                                    <th style="text-align: right; width: 100px"></th>
                                    <th id="th1" style="text-align: right; width: 100px"></th>
                                    <th id="th2" style="text-align: right; width: 100px"></th>
                                    <th id="th3" style="text-align: right; width: 100px"></th>
                                    <th id="th4" style="text-align: right; width: 100px"></th>
                                </tr>
                            </thead>

                        </table>
                    </td>
                </tr>
            </table>
            <div id="Header" style="width: 100%; display: none">
                <label style="font-weight: bold">Style:</label>&nbsp;&nbsp;&nbsp;&nbsp;<label id="lblStyle"></label>
                <label style="font-weight: bold">Buyer:</label>&nbsp;&nbsp;&nbsp;&nbsp;<label id="lblBuyer"></label>
            </div>
            <table class="bordered" id="SchiffliCalculationPrint" style="border-spacing: 0; width: auto; display: none; justify-content: center">
                <thead>
                    <tr>
                        <th style="width: 130px">FABRIC</th>
                        <th style="width: 130px">COLOR</th>
                        <th style="text-align: right; width: 35px; max-width: 35px; padding-right: 4px">Than<br />
                            Recvd</th>
                        <th style="text-align: right; width: 40px; max-width: 40px; padding-right: 4px">Bo
                        <br />
                            Qty</th>
                        <th style="text-align: right; width: 32px; max-width: 32px; padding-right: 4px">Avg</th>
                        <th style="text-align: right; width: 37px; max-width: 37px; padding-right: 4px">Than<br />
                            /Avg</th>
                        <th style="text-align: right; midth: 35px; max-width: 35px; padding-right: 4px">Round
                                    <br />
                            Off</th>
                        <th style="text-align: right; width: 45px; max-width: 45px; padding-right: 4px">Required
                            <br />
                            Than
                        </th>
                        <th style="text-align: right; width: 40px; max-width: 40px; padding-right: 4px">Bo.Qty<br />
                            /Rf
                        </th>
                        <th style="text-align: right; width: 60px;">Added
                        <br />
                            Wastage
                        </th>
                        <th style="text-align: right;">Main Process</th>
                        <th style="text-align: right; width: 60px"></th>
                        <th id="Pth1" style="text-align: right; width: 60px; display: none"></th>
                        <th id="Pth2" style="text-align: right; width: 60px; display: none"></th>
                        <th id="Pth3" style="text-align: right; width: 60px; display: none"></th>
                        <th id="Pth4" style="text-align: right; width: 60px; display: none"></th>
                    </tr>
                </thead>

            </table>
        </div>
    </form>
</body>
</html>
