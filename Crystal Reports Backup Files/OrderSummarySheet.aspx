<%@ Page Language="C#" AutoEventWireup="true" Inherits="ExportOrder_Report_OrderSummarySheet" Codebehind="OrderSummarySheet.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server" moznomarginboxes="" mozdisallowselectionprint="">
    <title></title>
    <script src="/JS/CommnUserControl/jquery-1.7.2.js"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>
    <script src="/JS/CommnUserControl/CommonControl.js"></script>
    <link href="/JS/CommnUserControl/CommonClass.css" rel="stylesheet" />
    <script type="text/javascript">
        function printDiv(elementId) {
            //var a = document.getElementById('printing-css').value;
            //var b = document.getElementById(elementId).innerHTML;
            //window.frames["print_frame"].document.write('<html moznomarginboxes mozdisallowselectionprint><head><style>@media print {div { page-break-inside: avoid;} @page{margin-top:13mm;margin-left:10mm;margin-right:10mm;margin-bottom:12mm;} body{margin:0;}}</style></head><body><center>');
            //window.frames["print_frame"].document.write('</body></html>');
            //window.frames["print_frame"].document.body.innerHTML = '<br/>' + b;
            //window.frames["print_frame"].window.focus();
            //window.frames["print_frame"].window.print();

            var a = document.getElementById('printing-css').value;
            var b = document.getElementById(elementId).innerHTML;
            window.frames["print_frame"].document.write('<html moznomarginboxes mozdisallowselectionprint><head><style>@media print {  thead { display: table-header-group; } tfoot { display: table-footer-group; } div {page-break-inside: avoid;} @page{margin-top:0mm;margin-left:10mm;margin-right:10mm;margin-bottom:12mm;} body{margin:0;} } @media screen {thead { display: block; }        tfoot { display: block; }     }</style></head><body><center>');
            window.frames["print_frame"].document.write('</body></html>');
            window.frames["print_frame"].document.body.innerHTML = '<br/>' + b;
            window.frames["print_frame"].window.focus();
            window.frames["print_frame"].window.print();

        }
    </script>

    <style type="text/css">
        thead {
            display: table-header-group;
        }

        tfoot {
            display: table-footer-group;
        }

        .ts_Class {
            font-size: 12px;
            font-weight: bold;
            font-family: Arial;
            /*width: 9%;*/
        }

        .ts_Class2 {
            padding-left: 5px;
            font-size: 12px;
            font-family: Arial;
            max-width: 130px;
        }
    </style>
    <script>
        function ty() {
            window.ObjectURLOptions()
        }
    </script>
    <style type="text/css">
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
</head>
<body>
    <form id="form1" runat="server">
        <table>
            <tr>
                <td>Order by 
                    <asp:RadioButton ID="rdPO" runat="server" Text="PO Number" GroupName="Orderby" Checked="true" AutoPostBack="True" OnCheckedChanged="rdPO_CheckedChanged" />
                    <asp:RadioButton ID="rdExFactory" runat="server" Text="Ex-Factory"  GroupName="Orderby" AutoPostBack="True" OnCheckedChanged="rdPO_CheckedChanged"  />
                </td>
            </tr>
        </table>
        <div>
            <%-- <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/images/printerImage.jpg" ImageAlign="Right"
                Height="25px" Width="25px" ToolTip="Print" OnClientClick="javascript:window.print();" CssClass="myButtons" />--%>

            <img id="ImageButton1" src="/images/printerImage.jpg" style="float: right; width: 25px; height: 25px;"
                title="Print" onclick="printDiv('DvPrintArea');" />


            <div id="DvPrintArea">
                <asp:Literal ID="Literal1" runat="server"></asp:Literal>
            </div>
            <textarea id="printing-css" style="display: none;">html,body,div,span,applet,object,iframe,h1,h2,h3,h4,h5,h6,p,blockquote,pre,a,abbr,acronym,address,big,cite,code,del,dfn,em,img,ins,kbd,q,s,samp,small,strike,strong,sub,sup,tt,var,b,u,i,center,dl,dt,dd,ol,ul,li,fieldset,form,label,legend,table,caption,tbody,tfoot,thead,tr,th,td,article,aside,canvas,details,embed,figure,figcaption,footer,header,hgroup,menu,nav,output,ruby,section,summary,time,mark,audio,video{margin:0;padding:0;border:0;font-size:100%;font:inherit;vertical-align:baseline}article,aside,details,figcaption,figure,footer,header,hgroup,menu,nav,section{display:block}body{line-height:1}ol,ul{list-style:none}blockquote,q{quotes:none}blockquote:before,blockquote:after,q:before,q:after{content:'';content:none}table{border-collapse:collapse;border-spacing:0}body{font:normal normal .8125em/1.4 Arial,Sans-Serif;background-color:white;color:#333}strong,b{font-weight:bold}cite,em,i{font-style:italic}a{text-decoration:none}a:hover{text-decoration:underline}a img{border:none}abbr,acronym{border-bottom:1px dotted;cursor:help}sup,sub{vertical-align:baseline;position:relative;top:-.4em;font-size:86%}sub{top:.4em}small{font-size:86%}kbd{font-size:80%;border:1px solid #999;padding:2px 5px;border-bottom-width:2px;border-radius:3px}mark{background-color:#ffce00;color:black}p,blockquote,pre,table,figure,hr,form,ol,ul,dl{margin:1.5em 0}hr{height:1px;border:none;background-color:#666}h1,h2,h3,h4,h5,h6{font-weight:bold;line-height:normal;margin:1.5em 0 0}h1{font-size:200%}h2{font-size:180%}h3{font-size:160%}h4{font-size:140%}h5{font-size:120%}h6{font-size:100%}ol,ul,dl{margin-left:3em}ol{list-style:decimal outside}ul{list-style:disc outside}li{margin:.5em 0}dt{font-weight:bold}dd{margin:0 0 .5em 2em}input,button,select,textarea{font:inherit;font-size:100%;line-height:normal;vertical-align:baseline}textarea{display:block;-webkit-box-sizing:border-box;-moz-box-sizing:border-box;box-sizing:border-box}pre,code{font-family:"Courier New",Courier,Monospace;color:inherit}pre{white-space:pre;word-wrap:normal;overflow:auto}blockquote{margin-left:2em;margin-right:2em;border-left:4px solid #ccc;padding-left:1em;font-style:italic}table[border="1"] th,table[border="1"] td,table[border="1"] caption{border:1px solid;padding:.5em 1em;text-align:left;vertical-align:top}th{font-weight:bold}table[border="1"] caption{border:none;font-style:italic}.no-print{display:none}</textarea>
            <iframe id="printing-frame" name="print_frame" src="about:blank" title="" moznomarginboxes="" mozdisallowselectionprint="" style="display: none;"></iframe>
            <div id="print-area-2" style="width: 1200px; height: 400px; overflow-y: scroll"></div>
        </div>
    </form>
</body>
</html>
