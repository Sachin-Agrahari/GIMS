<%@ Control Language="C#" AutoEventWireup="true" Inherits="Production_Controls_LinePlan_New" Codebehind="LinePlan_New.ascx.cs" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%--<link href="../../ToolTip/2/tooltip.css" rel="stylesheet" />
<script src="../../ToolTip/2/tooltip.js"></script>--%>
<%--<script src="../../ToolTip/Free/js/jquery.js"></script>
<link href="../../ToolTip/Free/css/global.css" rel="stylesheet" />--%>
<%--<link href="../../css/component.css" rel="stylesheet" />--%>
<%--<script src="../../ToolTip/Free/js/jtip.js"></script>--%>


<link href="css/defaultTheme.css" rel="stylesheet" media="screen" />
<link href="css/myTheme.css" rel="stylesheet" media="screen" />
<script src="https://ajax.googleapis.com/ajax/libs/jquery/1.5.2/jquery.min.js"></script>

<script src="js/jquery.fixedheadertable.js"></script>
<%--<script src="demo.js"></script>--%>

  <script src="/ExportOrder/bootstrap/js/bootstrap.min.js"></script>


<style>
    .Ttable {
        border-style: solid;
        border-width: 1px;
        /*width: 100%;*/
    }

    .Ttd {
        border: solid black;
        border-width: 3px 1px 3px 3px;
        border-color: black;
        width: 40px;
    }

    .TtdLast {
        border: solid black;
        border-width: 3px 3px 3px 1px;
        border-color: black;
        padding-left: 10px;
        width: 40px;
    }

    .TtdTop {
        border: solid black;
        border-width: 3px 3px 1px 1px;
        border-color: black;
        width: 40px;
    }

    .TtdBottom {
        border: solid black;
        border-width: 1px 3px 3px 1px;
        border-color: black;
        padding-left: 10px;
        width: 40px;
    }

    .TtdlastColumn {
        border: solid black;
        border-width: 1px 3px 1px 1px;
        border-color: black;
        padding-left: 10px;
        width: 40px;
    }


    SpanCSS {
        -ms-transform: rotate(270deg); /* IE 9 */
        -moz-transform: rotate(270deg); /* Firefox */
        -webkit-transform: rotate(270deg); /* Safari and Chrome */
        -o-transform: rotate(270deg); /* Opera */
    }

    .styleCL {
        font-family: Raavi;
        font-size: small;
        padding-left: 10px;
    }

    .style1_width {
        width: 100px;
    }

    .style2_width {
        width: 80px;
    }


    Cplan {
        width: 1000px;
        height: 400px;
        overflow: auto;
    }

    .displaty {
        display: none;
    }


    div.tableContainer {
        height: 600px;
        overflow: auto;
    }

    /* Reset overflow value to hidden for all non-IE browsers. 
div.tableContainer {
	overflow: hidden;	
    width: 1250px; 
            overflow-x:scroll; 
              margin-left:5em; 
            overflow-y:visible;
            padding-bottom:1px;
}

 define width of table. IE browsers only                 
div.tableContainer table {
	
}

 define width of table. Add 16px to width for scrollbar.           
 All other non-IE browsers.                                        
div.tableContainer table {
	
}


thead.fixedHeader tr {
	position: relative
}

thead.fixedHeader tr {
	display: block
}


thead.fixedHeader th {
	background: #C96;
	border-left: 1px solid #EB8;
	border-right: 1px solid #B74;
	border-top: 1px solid #EB8;
	font-weight: normal;
	padding: 4px 3px;
	text-align: left
}


thead.fixedHeader a, thead.fixedHeader a:link, thead.fixedHeader a:visited,tbody.th {
	color: #FFF;
	display: block;
	text-decoration: none;
	
}


thead.fixedHeader a:hover {
	color: #FFF;
	display: block;
	text-decoration: underline;
	
}


html>body tbody.scrollContent {
	display: block;
	height: 580px;
	overflow: auto;
	 overflow-y:auto;
     max-height:580px;
}

tbody.scrollContent td, tbody.scrollContent tr.normalRow td {
	background: #FFF;
	border-bottom: none;
	border-left: none;
	border-right: 1px solid #CCC;
	border-top: 1px solid #DDD;
	padding: 2px 3px 3px 4px
}

tbody.scrollContent tr.alternateRow td {
	background: #EEE;
	border-bottom: none;
	border-left: none;
	border-right: 1px solid #CCC;
	border-top: 1px solid #DDD;
	padding: 2px 3px 3px 4px
}


 .headcol {
            position:absolute;         
            left:150px;
           
            top:auto;          
           overflow-y:auto;
        }*/
</style>
<%--	<script src="http://ajax.googleapis.com/ajax/libs/jquery/1/jquery.min.js"></script>
	<script src="http://cdnjs.cloudflare.com/ajax/libs/jquery-throttle-debounce/1.1/jquery.ba-throttle-debounce.min.js"></script>		
<script src="../../JS/jquery.stickyheader.js"></script>--%>
<script type="text/javascript">
    $(document).ready(function () {
        $("#TxtglobalSearch").show();


    });

</script>
<%--<script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.4.2/jquery.min.js"></script>
<script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jqueryui/1.8.1/jquery-ui.min.js"></script>

<script type="text/javascript">
    $(document).ready(function () {
        SearchText();
    });
    function SearchText() {
        $(".autosuggest").autocomplete({
            source: function (request, response) {
                $.ajax({
                    type: "POST",
                    contentType: "application/json; charset=utf-8",
                    url: "../../GGWebService.asmx/GetAutoCompleteData",
                    data: "{'StyleNo':'" + document.getElementById('txtStyle').value + "'}",
                    dataType: "json",
                    success: function (data) {
                        response(data.d);
                    },
                    error: function (result) {
                        alert("Error");
                    }
                });
            }
        });
    }
</script>--%>


<div style="font: normal 13px Arial, Helvetica, sans-serif; padding-bottom: 5px;">
    <asp:Panel ID="pnl" runat="server" DefaultButton="ImgStyle">
        <strong>&nbsp;Style&nbsp; </strong>&nbsp;<asp:TextBox ID="txtStyle" runat="server" class="autosuggest"></asp:TextBox>

        <asp:ImageButton ID="ImgStyle" runat="server" Height="21px" ImageUrl="~/images/filter.png" OnClick="ImgStyle_Click" Width="26px" CssClass="displaty" />
    </asp:Panel>
</div>

<asp:Literal ID="Literal1" runat="server"></asp:Literal>

