<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="Production_Report_OrderClosingReport" CodeBehind="OrderClosingReport.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <link rel="stylesheet" href="/JS/jqwidgets/styles/jqx.base.css" type="text/css" />
    <script type="text/javascript" src="/JS/scripts/jquery-1.11.1.min.js"></script>

    <script type="text/javascript" src="/JS/jqwidgets/jqxcore.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxdata.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxbuttons.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxscrollbar.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxlistbox.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxcombobox.js"></script>

    <%--    <script src="/JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>--%>
    <script src="/JS/OrderClosingReport_js/OrderClosingReport-2.4.js" type="text/javascript"></script>
    <link href="/css/LeftOver/LeftOver.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />

    <script type="text/javascript">
        function printDiv(elementId) {
            var a = document.getElementById('printing-css').value;
            var b = document.getElementById(elementId).innerHTML;
            window.frames["print_frame"].document.write('<html moznomarginboxes mozdisallowselectionprint><head><style>@media print {div { page-break-inside: avoid;} @page{margin:0mm;} body{margin:3mm;}}</style></head><body><center>');
            window.frames["print_frame"].document.write('</body></html>');
            window.frames["print_frame"].document.body.innerHTML = '<br/>' + b;
            window.frames["print_frame"].window.focus();
            window.frames["print_frame"].window.print();
        }
    </script>

    <style type="text/css">
        .txtgrid {
            border: 1px solid #808080;
            width: 50px;
            text-align: center;
        }

        .headerGrid {
            float: left;
            font-size: 10px;
        }

        .headerGridtxt {
            font-size: 10px;
        }

        #wait {
            text-align: center;
            display: none;
            width: 200px;
            height: 89px;
            border: 0px solid black;
            position: absolute;
            top: 50%;
            left: 45%;
            padding: 2px;
            z-index: 1005;
        }

        #MainTable {
            text-align: left;
            position: relative;
            border-collapse: collapse;
        }

            #MainTable > td {
                padding: 0.25rem;
            }

            #MainTable tr.red th {
            }

            #MainTable tr.green th {
            }

            #MainTable tr.purple th {
                background: purple;
                color: white;
            }

            #MainTable thead {
                background: #c0c0c0;
                position: sticky;
                top: 0;
                box-shadow: 0 1px 1px 1px rgba(0, 0, 0, 0.4);
                z-index: 1;
            }

            #MainTable th {
                background: #c0c0c0;
                box-shadow: 0 1px 1px 1px rgba(0, 0, 0, 0.4);
            }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <input type="hidden" id="HAudit" />
    <input type="hidden" id="HCompcode" />
    <input type="hidden" id="HGroupCompcode" />
    <input type="hidden" id="HUserProfile" />
    <input type="hidden" id="HLoginName" />
    <input type="hidden" id="HPremisesId" />
    <label class="header"></label>

    <table style="">
        <tr>
            <td colspan="11" style="font-family: Calibri; font-size: 21px; font-weight: bold">Order Closing Report</td>
        </tr>
        <tr>

            <td style="text-align: left; font-family: Calibri; font-weight: bold; font-size: 13px;">Premises</td>
            <td style="text-align: left; font-family: Calibri; font-weight: bold; font-size: 13px; display: none">Status</td>
            <td style="text-align: center; font-family: Calibri; font-weight: bold; font-size: 13px; text-align: left">

                <input type="radio" id="RdDelDate" name="DelExfactory" value="0" checked="checked" />
                <label id="LblDelDate">Del Date </label>
                <input type="radio" id="RdEx-factDate" name="DelExfactory" style="display: none;" value="1" />
                <label id="LblExDate" style="display: none;">Ex-Factory Date  </label>

            </td>
            <td style="text-align: center; font-family: Calibri; font-weight: bold; font-size: 13px; text-align: left"></td>
            <td style="text-align: center; font-family: Calibri; font-weight: bold; font-size: 13px;">
                <input type="radio" id="RdBuyer" name="BuyerMerchat" checked="checked" value="0" />
                Buyer
            <input type="radio" id="RdMerchant" name="BuyerMerchat" value="1" />
                <label id="LblMerchant">Merchant</label>
            </td>
            <td style="text-align: left; font-family: Calibri; font-weight: bold; font-size: 13px;">Brand</td>
            <td style="text-align: left; font-family: Calibri; font-weight: bold; font-size: 13px;">Style 
            </td>
            <td style="text-align: left; font-family: Calibri; font-weight: bold; font-size: 13px;">Key Number
            </td>
            <td style="text-align: left; font-family: Calibri; font-weight: bold; font-size: 13px;">Segment
            </td>
            <td style="text-align: left; font-family: Calibri; font-weight: bold; font-size: 13px;">
               Ship Qty</td>
            <td style="text-align: left; font-family: Calibri; font-weight: bold; font-size: 13px;">
                <label>
                    <input type="radio" value="1" id="RdSummery" name="OrderReport" checked="checked" onclick="CheckOrderReport(this)" />
                    Summary</label>
                <label>
                    <input type="radio" value="2" id="RdDetails" name="OrderReport" onclick="CheckOrderReport(this)" />
                    Details</label>



            </td>
            <td style="text-align: left; font-family: Calibri; font-weight: bold; font-size: 13px;"></td>
        </tr>
        <tr>
            <td style="text-align: left; font-family: Calibri;">
                <div id="DDLPremises" style="float: left;"></div>
            </td>
            <td align="left" style="display: none">
                <select id="DDLShippedStatus" class="DropDown" style="width: 80px; height: 22px;" disabled="disabled">
                    <option value="0">UnShipped</option>
                    <option value="1" selected="selected">Shipped </option>
                </select>
            </td>
            <td style="text-align: left;">
                <input type="text" id="Txt_DateFrom" class="DateTextBox" style="width: 65px; height: 23px; border: 1px solid #c7c7c7; border-radius: 3px;" />
            </td>
            <td style="text-align: left;">
                <input type="text" id="Txt_DateTo" class="DateTextBox" style="width: 65px; height: 23px; border: 1px solid #c7c7c7; border-radius: 3px;" />
            </td>
            <td style="text-align: left;">
                <div id="DDLBuyer" style="float: left;"></div>
            </td>
            <td style="text-align: left;">
                <div id="DDLBrand" style="float: left;"></div>
            </td>
            <td style="text-align: left;">
                <div id="DDLStyle" style="float: left;"></div>
            </td>
            <td style="text-align: left;">
                <div id="DDLKey_Number" style="float: left;"></div>
            </td>
            <td style="text-align: left;">
                <div id="DDLSegment" style="float: left;"></div>
            </td>
            <td style="text-align: left; font-family: Calibri; font-weight: bold; font-size: 13px;">
                
                <select id="ddlvalueType"><option></option><option value=">=" >>=</option><option value="<=" ><=</option></select>
                <input id="txtSurPlus" type="text" style="width:40px;" />
             </td>
            <td style="text-align: left; font-family: Calibri; font-weight: bold; font-size: 13px;">

                <label>
                    <input type="radio" value="3" id="RdPremisesWiseSummery" name="OrderReport" onclick="CheckOrderReport(this)" />
                    Premises wise</label>
            </td>
            <td>
                <input type="button" value="Execute" id="BtnExecute" class="btn" />
                <input type="button" value="Print" id="btnPrint" class="btn" onclick="printDiv('print-area-2')" style="width: 46px" />
                <input type="button" value="Edit" id="BtnEdit" class="btn" style="display: none; width: 38px" />
            </td>
        </tr>
        <tr>

            <td style="width: 1300px;" align="center" colspan="12">
                <textarea id="printing-css" style="display: none;">html,body,div,span,applet,object,iframe,h1,h2,h3,h4,h5,h6,p,blockquote,pre,a,abbr,acronym,address,big,cite,code,del,dfn,em,img,ins,kbd,q,s,samp,small,strike,strong,sub,sup,tt,var,b,u,i,center,dl,dt,dd,ol,ul,li,fieldset,form,label,legend,table,caption,tbody,tfoot,thead,tr,th,td,article,aside,canvas,details,embed,figure,figcaption,footer,header,hgroup,menu,nav,output,ruby,section,summary,time,mark,audio,video{margin:0;padding:0;border:0;font-size:100%;font:inherit;vertical-align:baseline}article,aside,details,figcaption,figure,footer,header,hgroup,menu,nav,section{display:block}body{line-height:1}ol,ul{list-style:none}blockquote,q{quotes:none}blockquote:before,blockquote:after,q:before,q:after{content:'';content:none}table{border-collapse:collapse;border-spacing:0}body{font:normal normal .8125em/1.4 Arial,Sans-Serif;background-color:white;color:#333}strong,b{font-weight:bold}cite,em,i{font-style:italic}a{text-decoration:none}a:hover{text-decoration:underline}a img{border:none}abbr,acronym{border-bottom:1px dotted;cursor:help}sup,sub{vertical-align:baseline;position:relative;top:-.4em;font-size:86%}sub{top:.4em}small{font-size:86%}kbd{font-size:80%;border:1px solid #999;padding:2px 5px;border-bottom-width:2px;border-radius:3px}mark{background-color:#ffce00;color:black}p,blockquote,pre,table,figure,hr,form,ol,ul,dl{margin:1.5em 0}hr{height:1px;border:none;background-color:#666}h1,h2,h3,h4,h5,h6{font-weight:bold;line-height:normal;margin:1.5em 0 0}h1{font-size:200%}h2{font-size:180%}h3{font-size:160%}h4{font-size:140%}h5{font-size:120%}h6{font-size:100%}ol,ul,dl{margin-left:3em}ol{list-style:decimal outside}ul{list-style:disc outside}li{margin:.5em 0}dt{font-weight:bold}dd{margin:0 0 .5em 2em}input,button,select,textarea{font:inherit;font-size:100%;line-height:normal;vertical-align:baseline}textarea{display:block;-webkit-box-sizing:border-box;-moz-box-sizing:border-box;box-sizing:border-box}pre,code{font-family:"Courier New",Courier,Monospace;color:inherit}pre{white-space:pre;word-wrap:normal;overflow:auto}blockquote{margin-left:2em;margin-right:2em;border-left:4px solid #ccc;padding-left:1em;font-style:italic}table[border="1"] th,table[border="1"] td,table[border="1"] caption{border:1px solid;padding:.5em 1em;text-align:left;vertical-align:top}th{font-weight:bold}table[border="1"] caption{border:none;font-style:italic}.no-print{display:none}</textarea>
                <iframe id="printing-frame" name="print_frame" src="about:blank" title="" moznomarginboxes="" mozdisallowselectionprint="" style="display: none;"></iframe>
                <div id="print-area-2" style="width: 1300px; height: 600px; overflow-y: scroll"></div>
            </td>

        </tr>
    </table>
    <div id="DivEditOrderReport" style="display: none; max-width: 1250px;">
        <div style="height: 33px">
            <input type="button" value="Save" id="BtnSave" class="btn" style="float: right" />
        </div>
        <table id="OrderReportSummery"></table>
        <div id="Pagging"></div>
    </div>
    <div id="DvStyleWisepopup" style="display: none">
        <table style="width: 100%">
            <tr>
                <td><span style="font-family: Calibri; font-size: 14px; font-weight: bold">Style: </span>
                    <label id="LblStyle" style="font-family: Calibri; font-size: 12px;"></label>
                </td>
            </tr>
            <tr>
                <td>
                    <hr style="border: none; height: 1px; background-color: black" />

                </td>
            </tr>
            <tr>
                <td>
                    <a href="javascript:void(0);" style="font-family: Calibri; font-size: 13px; color: blue; font-weight: bold;" onclick="ExportExcel('F',0);">Fabric </a>
                </td>
            </tr>
            <tr>
                <td>
                    <a href="javascript:void(0);" style="font-family: Calibri; font-size: 13px; color: blue; font-weight: bold;" onclick="ExportExcel('A',0);">Accessory </a>
                </td>
            </tr>
            <tr>
                <td>
                    <a href="javascript:void(0);" style="font-family: Calibri; font-size: 13px; color: blue; font-weight: bold;" onclick="ExportExcel('P',0);">Production </a>
                </td>
            </tr>
            <tr>
                <td>
                    <a href="javascript:void(0);" style="font-family: Calibri; font-size: 13px; color: blue; font-weight: bold;" onclick="ExportExcel('P',1);">Production Summary </a>
                </td>
            </tr>
        </table>



    </div>
    <div id="wait">
        <div>
            <br />
            <br />

            <img src='/images/updateProgress.gif' alt="Loading.." />
            <br />
            Please Wait While Loading Data ...
        </div>

    </div>


</asp:Content>

