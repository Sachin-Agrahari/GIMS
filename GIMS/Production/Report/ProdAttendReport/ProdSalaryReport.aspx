<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="Production_Report_ProdSalaryReport" Codebehind="ProdSalaryReport.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <link rel="stylesheet" href="/JS/jqwidgets/styles/jqx.base.css" type="text/css" />
    <script type="text/javascript" src="/JS/scripts/jquery-1.11.1.min.js"></script>

    <script type="text/javascript" src="/JS/jqwidgets/jqxcore.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxdata.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxbuttons.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxscrollbar.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxlistbox.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxcombobox.js"></script>
       
    <script type="text/javascript" src="/JS/jqwidgets/jqxdatatable.js"></script>

    <script src="/JS/ProdAttendReport/ProdSalaryReport-2.8.js"></script>

    <link href="/css/Login/CssLogin/style.css" rel="stylesheet" />
    <%--<link href="/css/Login/CssLogin/demo.css" rel="stylesheet" />--%>

    <%--    <script src="/JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>--%>
    <%--<script src="/JS/OTReport/OTReport.js" type="text/javascript"></script>--%>
    <link href="/css/LeftOver/LeftOver.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />

    <link href="/css/jquery.dataTables.min.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery.dataTables.min.js"></script>
    <script src="/JS/CommnUserControl/dataTables.fixedColumns.min.js"></script>

    <script src="https://cdn.jsdelivr.net/alasql/0.3/alasql.min.js"></script>
<script src="https://cdnjs.cloudflare.com/ajax/libs/xlsx/0.7.12/xlsx.core.min.js"></script>

    <script type="text/javascript">
        function printDiv(elementId) {

            var dt = $('#MainTable').DataTable();
            if (elementId == 'print-area-2')
                dt.column(0).visible(true);

            var a = document.getElementById('printing-css').value;
            var b = document.getElementById(elementId).innerHTML;
            window.open('data:application/vnd.ms-excel,' + escape(b));
            if (elementId = 'print-area-2')
                dt.column(0).visible(false);

            //window.frames["print_frame"].document.write('<html moznomarginboxes mozdisallowselectionprint><head><style>@media print {div { page-break-inside: avoid;} @page{margin:0mm;} body{margin:0;}}</style></head><body><center>');
            //window.frames["print_frame"].document.write('</body></html>');
            //window.frames["print_frame"].document.body.innerHTML = '<br/>' + b;
            //window.frames["print_frame"].window.focus();
            //window.frames["print_frame"].window.print();
        }

        function PrintPanel(elementId) {

            var panel = document.getElementById(elementId);
            var printWindow = window.open('', '', 'height=650,width=1200,scrollbars=1');
            printWindow.document.write('<html moznomarginboxes="" mozdisallowselectionprint=""><head>');
            printWindow.document.write('  <style type="text/css">  .PageBreak {  page-break-inside:initial; } .PageBreakBefore {  page-break-before: always; } .PageBreakAfter {  page-break-after: always; }  .auto-style2 { width: 233px;  font-weight: bold;    }   .auto-style3 { width: 184px;   padding-left: 5px;   }  ');
            printWindow.document.write(' .auto-style5 {  width: 82px; text-align: right; font-size: small;  font-weight: bold; } ');
            printWindow.document.write('  .auto-style6 { font-size: small;  }  .auto-style7 { width: 184px;  font-size: small;  height: 30px;  padding-left: 5px; }  ');
            printWindow.document.write(' .auto-style8 { width: 280px;  font-size: small;   height: 30px; padding-left: 5px; }  ');
            printWindow.document.write(' .auto-style9 {  width: 233px;  font-size: small; font-weight: bold; padding-left: 5px;  } ');
            printWindow.document.write('.myArea { display: block; width: 100%;height: 100%;  } @page { size: auto;  margin: 15 !important; }     </style> ');
            printWindow.document.write('</head><body>');
            printWindow.document.write(panel.innerHTML);
            printWindow.document.write('</body></html>');
            printWindow.document.close();
            setTimeout(function () {
                printWindow.print();
            }, 500);
            setTimeout(function () {
                printWindow.close();
            }, 500);
            return false;
        }

    </script>
    <style type="text/css">
        .dataTables_scroll
        {
            table-layout:fixed;
        }
        .ui-widget-overlay {
            background: #080707 url(images/ui-bg_flat_0_aaaaaa_40x100.png) 50% 50% repeat-x;
            opacity: 0.7;
            filter: Alpha(Opacity=30);
        }

        .ui-dialog .ui-dialog-content {
            overflow: hidden;
        }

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

        #login {
            z-index: 0;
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
    </style>

     <style type="text/css">
        /*H2 {
            page-break-before: always;
        }*/
        .PageBreak {
            page-break-before: always;            
        }

        .PageBreakBefore {
            page-break-before: always;
            position: relative;
        }

        .PageBreakAfter {
            page-break-after:initial;
            position: relative;
            
        }

        .auto-style2 {
            width: 233px;
            font-weight: bold;
        }

        .auto-style3 {
            width: 184px;
            padding-left: 5px;
        }

        .auto-style5 {
            width: 82px;
            text-align: right;
            font-size: small;
            font-weight: bold;
        }

        .auto-style6 {
            font-size: small;
        }

        .auto-style7 {
            width: 184px;
            font-size: small;
            height: 30px;
            padding-left: 5px;
        }

        .auto-style8 {
            font-size: small;
            height: 30px;
            padding-left: 5px;
        }

        .auto-style9 {
            width: 233px;
            font-size: small;
            font-weight: bold;
            padding-left: 5px;
        }

        .auto-style10 {
            font-size: small;
            font-weight: bold;
        }

        .myArea {
            display: block;
            width: 100%;
            height: 100%;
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
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <input type="hidden" id="HLocation" />
    <input type="hidden" id="HCompcode" />
    <input type="hidden" id="HHeader" />

    

    <div id="H77" style="display:none;"> </div>
    <div id="H389RI" style="display:none;"> </div>
    

    <input type="hidden" id="HGroupCompcode" />
    <input type="hidden" id="HUserProfile" />
    <input type="hidden" id="HLoginName" />
    <input type="hidden" id="HPremisesId" />


    <input type="hidden" id="HCONFIRM" />
    <input type="hidden" id="HSPECIAL" />

    <input type="hidden" id="HReportType" value="2" />

    <label class="header"></label>
    <table style="width:900px">
        <tr>
            <td colspan="6" style="font-family: Calibri; font-size: 21px; font-weight: bold">Salary Summary</td>
        </tr>
        <tr>
              <td style="text-align: left; font-family: Calibri; font-weight: bold; font-size: 13px; width: 50px;">Company</td>
              <td style="text-align: left; font-family: Calibri; font-weight: bold; font-size: 13px; width: 50px;">Premises</td>
            <td style="text-align: left; font-family: Calibri; font-weight: bold; font-size: 13px; width: 50px;">MONTH</td>
            <td style="text-align: left; font-family: Calibri; font-weight: bold; font-size: 13px;width:105px;">YEAR</td>
            <td colspan="2"> <input type="checkbox" id="ChkCompare" /> Comparision</td>            
            <td>
                <input type="checkbox" id="ChkShipQty" /> Shipped Qty
            </td>
           
        </tr>
        <tr>
              <td>
                 <div id="DDLCompany" style="float: left;"></div>
            </td>
            <td>
                 <div id="DDLPremises" style="float: left;"></div>
            </td>
            <td style="text-align: left; font-family: Calibri;">
                <div id="DDLMonth" style="float: left;"></div>
            </td>
            <td style="text-align: left;">
                <div id="DDLYear" style="float: left;"></div>
            </td>
              <td style="text-align: left; font-family: Calibri;width:53px">
                <div id="DDLMonthCompare" style="float: left;display:none"></div>
            </td>
            <td style="text-align: left;">
                <div id="DDLYearCompare" style="float: left;display:none "></div>
            </td>

            <td style="text-align: right;">
                <span class="chkAll" style="display:none;">
                    <input id="txt_chkDept" type="checkbox"  checked="checked"/>
                    Department </span>
               <span class="chkOther" style="display:none;">
                    <input id="txt_chkOther" type="checkbox" disabled="disabled" />
                    Other </span>
          <%--      <input name="ReportType" value="1" type="radio" checked="checked" />
                Detail
                <input name="ReportType" value="2" type="radio" />window.open('data:application/vnd.ms-excel,' + escape(sou));
                Summary--%>

                <input type="button" value="Execute" id="BtnExecute" class="btn" />
                <%--<input type="button" value="Print" id="btnPrint" class="btn" onclick="printDiv('print-area-2')" />--%>
                <input type="button" value="Export" id="btnPrint" class="btn" onclick="printDiv('print-area-2')" />
                <input type="button" value="Preview" id="BtnPreview" class="btn" />

                 
            </td>
        </tr>
        <tr>
            <td style="width: 919px;" align="center" colspan="7">
                <textarea id="printing-css" style="display: none;">html,body,div,span,applet,object,iframe,h1,h2,h3,h4,h5,h6,p,blockquote,pre,a,abbr,acronym,address,big,cite,code,del,dfn,em,img,ins,kbd,q,s,samp,small,strike,strong,sub,sup,tt,var,b,u,i,center,dl,dt,dd,ol,ul,li,fieldset,form,label,legend,table,caption,tbody,tfoot,thead,tr,th,td,article,aside,canvas,details,embed,figure,figcaption,footer,header,hgroup,menu,nav,output,ruby,section,summary,time,mark,audio,video{margin:0;padding:0;border:0;font-size:100%;font:inherit;vertical-align:baseline}article,aside,details,figcaption,figure,footer,header,hgroup,menu,nav,section{display:block}body{line-height:1}ol,ul{list-style:none}blockquote,q{quotes:none}blockquote:before,blockquote:after,q:before,q:after{content:'';content:none}table{border-collapse:collapse;border-spacing:0}body{font:normal normal .8125em/1.4 Arial,Sans-Serif;background-color:white;color:#333}strong,b{font-weight:bold}cite,em,i{font-style:italic}a{text-decoration:none}a:hover{text-decoration:underline}a img{border:none}abbr,acronym{border-bottom:1px dotted;cursor:help}sup,sub{vertical-align:baseline;position:relative;top:-.4em;font-size:86%}sub{top:.4em}small{font-size:86%}kbd{font-size:80%;border:1px solid #999;padding:2px 5px;border-bottom-width:2px;border-radius:3px}mark{background-color:#ffce00;color:black}p,blockquote,pre,table,figure,hr,form,ol,ul,dl{margin:1.5em 0}hr{height:1px;border:none;background-color:#666}h1,h2,h3,h4,h5,h6{font-weight:bold;line-height:normal;margin:1.5em 0 0}h1{font-size:200%}h2{font-size:180%}h3{font-size:160%}h4{font-size:140%}h5{font-size:120%}h6{font-size:100%}ol,ul,dl{margin-left:3em}ol{list-style:decimal outside}ul{list-style:disc outside}li{margin:.5em 0}dt{font-weight:bold}dd{margin:0 0 .5em 2em}input,button,select,textarea{font:inherit;font-size:100%;line-height:normal;vertical-align:baseline}textarea{display:block;-webkit-box-sizing:border-box;-moz-box-sizing:border-box;box-sizing:border-box}pre,code{font-family:"Courier New",Courier,Monospace;color:inherit}pre{white-space:pre;word-wrap:normal;overflow:auto}blockquote{margin-left:2em;margin-right:2em;border-left:4px solid #ccc;padding-left:1em;font-style:italic}table[border="1"] th,table[border="1"] td,table[border="1"] caption{border:1px solid;padding:.5em 1em;text-align:left;vertical-align:top}th{font-weight:bold}table[border="1"] caption{border:none;font-style:italic}.no-print{display:none}</textarea>
                <iframe id="printing-frame" name="print_frame" src="about:blank" title="" moznomarginboxes="" mozdisallowselectionprint="" style="display: none;"></iframe>
                <div id="print-area-2" style="width: 919px; "></div>
            </td>
        </tr>
    </table>

    <div id="div_Popup" style="display:none;" >
         <input type="button" value="Export" id="btnPrt" class="btn" onclick="printDiv('div_Detail')" />
        <div id="div_Detail" style="overflow: auto;height: 400px;">
        </div>
    </div>

    <div id="div_Preview" style="display:none;" >
        <table style="width:100%">
            <tr>
                <td>
                    <input id="txt_chkSummary" type="checkbox"  />  Summary
                    <input id="txt_chkSalary" type="checkbox"  />  Salary 
                    <input id="txt_chkStaff" type="checkbox"  />  Staff Salary
                    <input id="txt_chkProdQty" type="checkbox"  /> Prod Qty 
                    <input id="txt_chkShipQty" type="checkbox"  /> Ship Qty 
                    <input type="button" value="Execute" id="btnPreviewExecute" class="btn" />
                   <input type="button" value="Print" id="btnPreviewPrint" class="btn" onclick="PrintPanel('div_PreviewDetail')" />
                  

                     <%--onclick="printDiv('div_PreviewDetail')" --%>
                </td>
            </tr>
            <tr>
                <td>                    
                    <div id="div_PreviewDetail" style="overflow: auto;height: 400px;">
                    </div>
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

