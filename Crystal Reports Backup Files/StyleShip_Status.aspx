<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.Master" AutoEventWireup="true" Inherits="ExportOrder_report_StyleShip_Report_StyleShip_Status" Codebehind="StyleShip_Status.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    
    <link rel="stylesheet" href="/JS/jqwidgets/styles/jqx.base.css" type="text/css" />
    <script type="text/javascript" src="/JS/jqwidgets/jqxcore.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxdata.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxbuttons.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxscrollbar.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxlistbox.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxcombobox.js"></script>
    <script src="../../../JS/StyleShip_statusReport/StyleShip_statusReport.js" type="text/javascript"></script>    
    <script src="../../../JS/API/Party_Js.js" type="text/javascript"></script>
    <script src="../../../JS/API/Style_Js.js" type="text/javascript"></script>
    <script src="../../../JS/API/Brand_Js.js" type="text/javascript"></script>
    <script src="../../../JS/API/ExportOrder.js" type="text/javascript"></script>
    <script src="../../../JS/API/Fabric_Js.js" type="text/javascript"></script>
    <script src="../../../JS/API/Print_Js.js" type="text/javascript"></script>
    <script src="../../../JS/API/Colour_Js.js" type="text/javascript"></script>
    <script src="../../../JS/API/Quality_Js.js" type="text/javascript"></script>    
    <script src="../../../JS/API/Process_Js.js" type="text/javascript"></script>
    <script src="../../../JS/API/Accessory_Js.js" type="text/javascript"></script>
    <script src="../../../JS/API/AccSize_Js.js" type="text/javascript"></script>
    <script src="../../../JS/API/AccType_Js.js" type="text/javascript"></script>
    <script src="../../../JS/API/User_Js.js" type="text/javascript"></script>

    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.src.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />

    <link href="/css/jquery.dataTables.min.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery.dataTables.min.js"  type="text/javascript"></script>

    <style type="text/css">
        .HeadTd {
            font-family: Calibri;
            font-weight: bold;
            font-size: 12px;
        }

        .TxtDate {
            width: 69px;
            font-family: Calibri;
            font-size: 12px;
            border: 1px solid #e0d4d4;
            height: 23px;
        }

        #wait {
            text-align: center;
            display: none;
            width: 200px;
            height: 89px;
            border: 0px solid black;
            position: absolute;
            top: 50%;
            left: 50%;
            padding: 2px;
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <input type="hidden" id="HCompcode" />
    <input type="hidden" id="HCompName" />
    <input type="hidden" id="HUserName" />
    <input type="hidden" id="HFactory" />
    <input type="hidden" id="HCompany" />
    <input type="hidden" id="HSoftUser" />
    <input type="hidden" id="HUserId" />
    <input type="hidden" id="HCompanyName" />
    <input type="hidden" id="HCompanyUnit" />
    <input type="hidden" id="HUserGroupPremises" />
    <input type="hidden" id="HUserProfile" />
    <input type="hidden" id="HStyles" />
    <input type="hidden" id="HKeyNumbers" />
    <input type="hidden" id="HMatType" />
    <table>
        <tr>
            <td class="HeadTd">Premises
            </td>
         
            <td class="HeadTd">Date
            </td>

            <td class="HeadTd">Buyer
            </td>
            <td class="HeadTd">Brand
            </td>
            <td class="HeadTd">Style
            </td>

            <td class="HeadTd">Key Number
            </td>

            <td class="HeadTd"><%--Vendor--%>
            </td>

            <td class="HeadTd">
             
            </td>

        </tr>
        <tr>
            <td>
                <div id="dvPremises" style="float: left;"></div>
            </td>
     

            <td id="TDdated" style="width: 150px">
                <input type="text" id="txtFromDate" class="TxtDate" />
                <input type="text" id="txtToDate" class="TxtDate" />
            </td>

            <td>
                <div id="dvBuyer" style="float: left;"></div>
            </td>

            <td>
                <div id="dvBrand" style="float: left;"></div>
            </td>

            <td>
                <div id="dvStyle" style="float: left;"></div>
            </td>

            <td>
                <div id="dvKeyNumber" style="float: left;"></div>
            </td>

            <td>
                <%--<div id="dvVendor" style="float: left;"></div>--%>
            </td>
            <td class="HeadTd">
                <input type="button" id="BtnExecute" value="Execute" class="btnNew" />
                
            </td>

        </tr>
        <tr>
            <td colspan="7">
                <hr style="display: block; height: 1px; border: 0; border-top: 1px solid #ccc; margin: 0em 0; padding: 0; width: 115%" />

            </td>
            <td align="right">
                <img src="../../../images/excel_icon.jpg" onclick="javascript:ExportReport();" alt="Export" style="width: 20px; height: 20px;" title="Export to Excel.." />
                <img src="../../../images/printerImage.jpg" onclick="javascript:PrintReport();" alt="Print" style="width: 20px; height: 20px;" title="Print Report.." />

            </td>

        </tr>
        <tr id="TrAdvanceFilter" style="display: none">
        

            <td colspan="8">
            </td>
        </tr>
        <tr>
            <td colspan="8">
                <div id="MainDiv" style="width: 1200px;">
                </div>

               <div id="Printarea" style="display:none">
                </div>

            </td>
        </tr>

    </table>

    <div id="wait">
        <div>
            <br />
            <br />

            <img src='/images/updateProgress.gif' alt="Wait" />
            <br />
            Please Wait While Loading Data ...
        </div>
    </div>
</asp:Content>

