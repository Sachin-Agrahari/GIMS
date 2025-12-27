<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="Production_Report_ProdAttendReport" Codebehind="ProdAttendReport.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <link rel="stylesheet" href="/JS/jqwidgets/styles/jqx.base.css" type="text/css" />
    <script type="text/javascript" src="/JS/scripts/jquery-1.11.1.min.js"></script>

    <script type="text/javascript" src="/JS/jqwidgets/jqxcore.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxdata.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxbuttons.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxscrollbar.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxlistbox.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxcombobox.js"></script>

    <script src="/JS/ProdAttendReport/ProdAttendReport.js"></script>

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

    <script type="text/javascript">
        function printDiv(elementId) {
            var a = document.getElementById('printing-css').value;
            var b = document.getElementById(elementId).innerHTML;
            window.frames["print_frame"].document.write('<html moznomarginboxes mozdisallowselectionprint><head><style>@media print {div { page-break-inside: avoid;} @page{margin:0mm;} body{margin:0;}}</style></head><body><center>');
            window.frames["print_frame"].document.write('</body></html>');
            window.frames["print_frame"].document.body.innerHTML = '<br/>' + b;
            window.frames["print_frame"].window.focus();
            window.frames["print_frame"].window.print();
        }
    </script>
    <style type="text/css">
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

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <input type="hidden" id="HCompcode" />
    <input type="hidden" id="HGroupCompcode" />
    <input type="hidden" id="HUserProfile" />
    <input type="hidden" id="HLoginName" />
    <input type="hidden" id="HPremisesId" />

    <input type="hidden" id="HCONFIRM" />
    <input type="hidden" id="HSPECIAL" />

    <input type="hidden" id="HReportType" value="2" />

    <label class="header"></label>
    <table style="">
        <tr>
            <td colspan="5" style="font-family: Calibri; font-size: 21px; font-weight: bold">Production</td>
        </tr>
        <tr>
            <td style="text-align: left; font-family: Calibri; font-weight: bold; font-size: 13px;">Premises</td>
            <td style="text-align: left; font-family: Calibri; font-weight: bold; font-size: 13px;"></td>
            <td></td>
            <td></td>
            <td></td>
        </tr>
        <tr>
            <td style="text-align: left; font-family: Calibri;">
                <div id="DDLPremises" style="float: left;"></div>
                <input type="text" id="txt_FDate" class="DateTextBox" style="width: 65px; height: 23px; border: 1px solid #c7c7c7; border-radius: 3px;" />
                <input type="text" id="txt_TDate" class="DateTextBox" style="width: 65px; height: 23px; border: 1px solid #c7c7c7; border-radius: 3px;" />

                <input type="text" id="txt_EmployeeCode" placeholder="Employee Code" class="DateTextBox" style="width: 90px; height: 23px; border: 1px solid #c7c7c7; border-radius: 3px;" />
            </td>
            <td style="text-align: left;"></td>
            <td></td>
            <td></td>
            <td style="text-align: right;">
                <span class="chkAll">
                <input id="txt_chkAll" type="checkbox" />
                All </span>
                <input name="ReportType" value="1" type="radio" checked="checked" />
                Detail
                <input name="ReportType" value="2" type="radio" />
                Summary

                <input type="button" value="Confirm" id="BtnConfirm" class="btn" />
                <input type="button" value="Refresh Data" id="BtnRefresh" style="width: 100px;" class="btn" />

                <input type="button" value="Execute" id="BtnExecute" class="btn" />
                <input type="button" value="Print" id="btnPrint" class="btn" onclick="printDiv('print-area-2')" />
            </td>
        </tr>
        <tr>
            <td style="width: 1200px;" align="center" colspan="5">
                <textarea id="printing-css" style="display: none;">html,body,div,span,applet,object,iframe,h1,h2,h3,h4,h5,h6,p,blockquote,pre,a,abbr,acronym,address,big,cite,code,del,dfn,em,img,ins,kbd,q,s,samp,small,strike,strong,sub,sup,tt,var,b,u,i,center,dl,dt,dd,ol,ul,li,fieldset,form,label,legend,table,caption,tbody,tfoot,thead,tr,th,td,article,aside,canvas,details,embed,figure,figcaption,footer,header,hgroup,menu,nav,output,ruby,section,summary,time,mark,audio,video{margin:0;padding:0;border:0;font-size:100%;font:inherit;vertical-align:baseline}article,aside,details,figcaption,figure,footer,header,hgroup,menu,nav,section{display:block}body{line-height:1}ol,ul{list-style:none}blockquote,q{quotes:none}blockquote:before,blockquote:after,q:before,q:after{content:'';content:none}table{border-collapse:collapse;border-spacing:0}body{font:normal normal .8125em/1.4 Arial,Sans-Serif;background-color:white;color:#333}strong,b{font-weight:bold}cite,em,i{font-style:italic}a{text-decoration:none}a:hover{text-decoration:underline}a img{border:none}abbr,acronym{border-bottom:1px dotted;cursor:help}sup,sub{vertical-align:baseline;position:relative;top:-.4em;font-size:86%}sub{top:.4em}small{font-size:86%}kbd{font-size:80%;border:1px solid #999;padding:2px 5px;border-bottom-width:2px;border-radius:3px}mark{background-color:#ffce00;color:black}p,blockquote,pre,table,figure,hr,form,ol,ul,dl{margin:1.5em 0}hr{height:1px;border:none;background-color:#666}h1,h2,h3,h4,h5,h6{font-weight:bold;line-height:normal;margin:1.5em 0 0}h1{font-size:200%}h2{font-size:180%}h3{font-size:160%}h4{font-size:140%}h5{font-size:120%}h6{font-size:100%}ol,ul,dl{margin-left:3em}ol{list-style:decimal outside}ul{list-style:disc outside}li{margin:.5em 0}dt{font-weight:bold}dd{margin:0 0 .5em 2em}input,button,select,textarea{font:inherit;font-size:100%;line-height:normal;vertical-align:baseline}textarea{display:block;-webkit-box-sizing:border-box;-moz-box-sizing:border-box;box-sizing:border-box}pre,code{font-family:"Courier New",Courier,Monospace;color:inherit}pre{white-space:pre;word-wrap:normal;overflow:auto}blockquote{margin-left:2em;margin-right:2em;border-left:4px solid #ccc;padding-left:1em;font-style:italic}table[border="1"] th,table[border="1"] td,table[border="1"] caption{border:1px solid;padding:.5em 1em;text-align:left;vertical-align:top}th{font-weight:bold}table[border="1"] caption{border:none;font-style:italic}.no-print{display:none}</textarea>
                <iframe id="printing-frame" name="print_frame" src="about:blank" title="" moznomarginboxes="" mozdisallowselectionprint="" style="display: none;"></iframe>
                <div id="print-area-2" style="width: 1200px; height: 400px; overflow-y: scroll"></div>
            </td>
        </tr>
    </table>

    <div id="div_Detail">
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

    <div id="dv_Login">
        <div style="padding-top: 50px">

            <div id="container_demo" class="container_demo" algin="Center">
                <div id="wrapper">
                    <div id="login" class="animate form">
                        <p style="height: 73px" align="center">
                            <img style="width: 197px; height: 39px;" title="Richa Group" alt="DISQUS" src="/images/richa-group-logo.png" />
                            <br />

                            <label class="lblcname" id="lblCompanyname"> Session Expire Re-Login</label>
                        </p>
                        <p>
                            <label class="uname">User Name : </label>
                            <input id="txtusername" readonly="readonly" type="text" placeholder="UserName" />
                        </p>

                        <p>
                            <label class="youpasswd">Password :</label>
                            <input id="txtpassword" name="password" required="required" type="password" placeholder="eg. X8df!90EO" />
                        </p>
                        <p class="login button" style="height: 50px">
                            <input id="btnlogin" type="button" value="Login" />
                        </p>
                        <p class="change_link">
                        </p>
                    </div>
                </div>
            </div>

        </div>
    </div>

</asp:Content>

