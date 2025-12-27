<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="Production_New_View_Palla_PallaStyleBalanceLineWise" Codebehind="PallaStyleBalanceLineWise.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <link href="/css/CommonProduction/PallaBalance.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-1.7.2.js"></script>
    <script src="/JS/CommonProduEntry/Palla_JS/ProductionPallaBalanceLinewise-1.0.js"></script>
    <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <input type="hidden" id="HDepID" />
    <input type="hidden" id="HInOutHouse" />
    <input type="hidden" id="HCompCode" />
    <input type="hidden" id="HiAdddays" />
    <input type="hidden" id="Holiday" />
    <input type="hidden" id="HLoginName" />
    <input type="hidden" id="HProcessType" />
    <input type="hidden" id="HActProType" />
    <input type="hidden" id="HCompanyID" />

    <div style="width: 100%;" align="center" id="MainDiv">
        <table id="tbleprint">
            <tr>
                <td colspan="12">
                    <table class="tbl">
                        <tr>
                            <td colspan="12" align="center">
                                <label style="width: 395px; font-weight: bold; font-size: 16px;" id="lbldepartment"></label>
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 61px">
                                <label id="lblPremises" class="lblheader">Premises:</label>
                            </td>
                            <td style="width: 100px">
                                <div class="select-editable" style="width: 87px; float: left">
                                    <select id="DDLPremiss" style="width: 87px;"></select>
                                </div>
                            </td>
                            <td style="width: 52px">
                                <label id="lblDate" class="lblheader">Date:</label>
                            </td>
                            <td style="width: 89px">
                                <select id="DDLDate" style="width: 125px; border: 1px solid Grey"></select>
                            </td>
                            <td style="width: 66px">
                                <label id="lbltype" class="lblheader" style="display: none">Emb Type:</label>
                            </td>
                            <td style="width: 130px;">
                                <div class="select-editable" id="DivEmbType" style="width: 125px; float: left; display: none">
                                    <select id="DDLType" style="width: 125px"></select>
                                </div>
                            </td>
                            <td style="width: 52px"></td>
                            <td></td>
                            <td class="tdJobber">
                                <label id="lblJobber" class="lblheader">Jobber:</label>
                            </td>
                            <td class="tdJobber" style="width: 180px">
                                <div class="select-editable" style="width: 135px; float: left">
                                    <select id="DDLJobber" style="width: 135px;">
                                    </select>
                                </div>
                            </td>
                            <td style="width: 160px" align="right">
                                <input id="btnview" type="button" value="View" class="iputbtn" style="width: 75px; border: 2px solid groove !important" />
                                <input id="btnEdit" type="button" value="Edit" class="iputbtn" style="width: 75px; border: 2px solid groove !important; display: none" />
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td onclose="10">
                    <table style="float: right; margin-left: 182px" class="hideshowtble" id="HideShow">
                        <tr>
                            <td class="tdhide" style="width: 58px;">
                                <label id="lblStyleEdit" class="lblheader">Style:</label>
                            </td>
                            <td class="tdhide" style="width: 126px">
                                <div class="select-editable" style="width: 125px">
                                    <select id="DDLStyleEdit" style="width: 125px"></select>
                                </div>
                            </td>
                            <td class="tdhide" style="width: 55px;">
                                <label id="lblJobberEdit" class="lblheader">Jobber:</label>
                            </td>
                            <td class="tdhide" style="width: 126px;">
                                <div class="select-editable" style="width: 135px;">
                                    <select id="DDLJobberEdit" style="width: 135px;">
                                    </select>
                                </div>
                            </td>
                            <td class="tdhide" style="width: 105px;">
                                <label id="lblChallanNumber" class="lblheader">Challan Number:</label>
                            </td>
                            <td class="tdhide" style="width: 126px;">
                                <div class="select-editable" style="width: 135px;">
                                    <select id="DDLChallanNumberEdit" style="width: 135px;">
                                    </select>
                                </div>
                            </td>
                            <td>
                                <img src="/images/Delete.png" style="width: 20px; height: 20px; position: absolute; margin-top: -25px;" id="imageClose" />
                            </td>
                            <td></td>
                            <td></td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td colspan="12" style="padding-left: 10px;">
                   <%-- <table id="MainGrid" style="max-width: 1250px">
                        <tr>
                            <td>
                                <table id="CommProductionGrid"></table>
                                <div id="Pagging"></div>
                            </td>
                        </tr>
                    </table>--%>
                    <textarea id="printing-css" style="display: none;">html,body,div,span,applet,object,iframe,h1,h2,h3,h4,h5,h6,p,blockquote,pre,a,abbr,acronym,address,big,cite,code,del,dfn,em,img,ins,kbd,q,s,samp,small,strike,strong,sub,sup,tt,var,b,u,i,center,dl,dt,dd,ol,ul,li,fieldset,form,label,legend,table,caption,tbody,tfoot,thead,tr,th,td,article,aside,canvas,details,embed,figure,figcaption,footer,header,hgroup,menu,nav,output,ruby,section,summary,time,mark,audio,video{margin:0;padding:0;border:0;font-size:100%;font:inherit;vertical-align:baseline}article,aside,details,figcaption,figure,footer,header,hgroup,menu,nav,section{display:block}body{line-height:1}ol,ul{list-style:none}blockquote,q{quotes:none}blockquote:before,blockquote:after,q:before,q:after{content:'';content:none}table{border-collapse:collapse;border-spacing:0}body{font:normal normal .8125em/1.4 Arial,Sans-Serif;background-color:white;color:#333}strong,b{font-weight:bold}cite,em,i{font-style:italic}a{text-decoration:none}a:hover{text-decoration:underline}a img{border:none}abbr,acronym{border-bottom:1px dotted;cursor:help}sup,sub{vertical-align:baseline;position:relative;top:-.4em;font-size:86%}sub{top:.4em}small{font-size:86%}kbd{font-size:80%;border:1px solid #999;padding:2px 5px;border-bottom-width:2px;border-radius:3px}mark{background-color:#ffce00;color:black}p,blockquote,pre,table,figure,hr,form,ol,ul,dl{margin:1.5em 0}hr{height:1px;border:none;background-color:#666}h1,h2,h3,h4,h5,h6{font-weight:bold;line-height:normal;margin:1.5em 0 0}h1{font-size:200%}h2{font-size:180%}h3{font-size:160%}h4{font-size:140%}h5{font-size:120%}h6{font-size:100%}ol,ul,dl{margin-left:3em}ol{list-style:decimal outside}ul{list-style:disc outside}li{margin:.5em 0}dt{font-weight:bold}dd{margin:0 0 .5em 2em}input,button,select,textarea{font:inherit;font-size:100%;line-height:normal;vertical-align:baseline}textarea{display:block;-webkit-box-sizing:border-box;-moz-box-sizing:border-box;box-sizing:border-box}pre,code{font-family:"Courier New",Courier,Monospace;color:inherit}pre{white-space:pre;word-wrap:normal;overflow:auto}blockquote{margin-left:2em;margin-right:2em;border-left:4px solid #ccc;padding-left:1em;font-style:italic}table[border="1"] th,table[border="1"] td,table[border="1"] caption{border:1px solid;padding:.5em 1em;text-align:left;vertical-align:top}th{font-weight:bold}table[border="1"] caption{border:none;font-style:italic}.no-print{display:none}</textarea>
                    <iframe id="printing-frame" name="print_frame" src="about:blank" title="" moznomarginboxes="" mozdisallowselectionprint="" style="display: none;"></iframe>
                    <div id="print-area-2" style="width: 1200px; height: 400px; overflow-y: scroll"></div>
                </td>
            </tr>
        </table>
    </div>


</asp:Content>

