<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="Production_Report_IE_Target_Comparison_IE_Target_Comparison" Codebehind="IE_Target_Comparison.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
       <table style="min-width: 900px;">
        <tr>
            <td colspan="9">
                <label id="lblDept" style="font-weight: bold;"></label>
                <label style="font-weight: bold;">IE target Comparison</label>
            </td>
        </tr>
        <tr>
            <td></td>
            <td style="width: 150px;">
                <select id="DDLReportType">
                    <option value="1">Date Wise</option>
                    <option value="2">Summary</option>
                    <option value="3">Efficiency Board</option>
                    <option value="4">Style Running</option>
                    <option value="5">Style Close</option>
                    <option value="6">Daily Unitwise Efficiency Report</option>
                </select>
            </td>
            <td class="Heading HideClass" style="width: 60px;">Premises</td>
            <td class="HideClass" style="width: 150px;">
                <div id="DDLPremises">
                </div>      
            </td>
            <td class="Heading HideClass" style="width: 60px;">Line No</td>
            <td class="HideClass" style="width: 150px;">
                <select id="DDLineNo">
                </select>
            </td>
            <td class="Heading HideClass" style="width: 40px;">Date</td>
            <td>
                <input type="text" id="txtFdate" style="width: 80px;" class="txtDate" />
                <input type="text" id="txtTdate" style="width: 80px;" class="txtDate" />
            </td>

            <td>
                <input type="button" id="BtnPrint" class="btnNew" value="Print" style="float: right; height: 27px;" />

                <div class='Option' style='float: right;'>
                    <ul>
                        <li id='Option'>Export 
                             <ul style='width: 150px;'>
                                 <li>
                                     <a href='javascript:void(0);' onclick='Export("Tblmain")'>Detail
                                     </a>
                                 </li>
                                 <li id="liRemark" style="display:none;" >
                                     <a href='javascript:void(0);' onclick='Export("TblRemark")'>Remark Summary
                                     </a>
                                 </li>
                                 <li id="liReport" style="display:none;" >
                                     <a href='javascript:void(0);' onclick='Export("dv_Report")'>Complete
                                     </a>
                                 </li>
                             </ul>
                        </li>
                    </ul>
                </div>

                <input type="button" id="BtnShow" class="btnNew" value="Show" style="float: right; height: 27px;" />

            </td>
        </tr>
        <tr>
            <td colspan="9">
                <div id="dv_Report">
                </div>
            </td>
        </tr>
    </table>

</asp:Content>

