<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="True" Inherits="ShippedOrders_Graph_SalesGraph_Dashboard" Codebehind="1Dashboard.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script type="text/javascript" src="/JS/CommnUserControl/jquery-1.7.2.js"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>

    <style>
        .DashDiv {
            box-shadow: 5px 5px 5px #888888;
            border-radius: 2px 5px 0px 0px;
        }

        .TopHeader {
            position: absolute;
            margin-top: -25px;
            font-family: Verdana,sans-serif;
            font-size: 10px;
        }

        .BottomHeader {
            font-family: Verdana,sans-serif;
            font-size: 10px;
            text-align:left;
            /*margin-top: -15px;
            position: absolute;
            -webkit-transform: rotate(-17deg);
            -moz-transform: rotate(-17deg);
            -o-transform: rotate(-17deg);*/
        }

        .ZoomR {
            /*z-index: 2;
            -webkit-transition: all 200ms ease-in;
            -webkit-transform: scale(0.75);
            -ms-transition: all 200ms ease-in;
            -ms-transform: scale(0.75);
            -moz-transition: all 200ms ease-in;
            -moz-transform: scale(0.75);
            transition: all 200ms ease-in;
            transform: scale(0.75);
             font-size: 20px;*/
        }

        .rotate {
            -webkit-transform: rotate(-60deg);
            -moz-transform: rotate(-60deg);
            -o-transform: rotate(-60deg);
        }

        #btn1 {
            height: 400px;
            width: 450px;
            /*left:1200px;*/
            /*	background:#06F;*/
            /*margin-left:10px;    font-size:14px;	line-height:15px;	padding-left:10px;        */
        }

        #btn2 {
            /*background:#C30;cursor:pointer;font-family:"Lucida Sans Unicode", "Lucida Grande", sans-serif;text-align:left;*/
            height: 300px;
            width: 400px;
            /*left:1200px;*/
            /*margin-left:10px;	font-size:25px;color:#FFF;	line-height:300px;	padding-left:10px;        */
        }

        #btn3 {
            /*background:#F60;border-color:#F60;position:relative;cursor:pointer;font-family:"Lucida Sans Unicode", "Lucida Grande", sans-serif;text-align:left;*/
            height: 300px;
            width: 400px;
            /*left:1200px;*/
            /*margin-left:10px;color:#FFF;	font-size:25px;	line-height:300px;	padding-left:10px;        */
        }

        #btn4 {
            /*background:#C3C;border-color:#F60;position:relative;cursor:pointer;font-family:"Lucida Sans Unicode", "Lucida Grande", sans-serif;text-align:left;*/
            height: 300px;
            width: 300px;
            margin-top: 30px;
            /*left:1200px;*/
            /*color:#FFF;	margin-left:10px;	font-size:25px;	line-height:300px;	padding-left:10px;        */
        }

        #btn5 {
            /*background:#F36; border-color:#F60;position:relative;cursor:pointer;font-family:"Lucida Sans Unicode", "Lucida Grande", sans-serif;text-align:left;*/
            height: 300px;
            width: 300px;
            margin-top: 30px;
            /*left:1200px;*/
            /*color:#FFF;	margin-left:10px;	font-size:25px;	line-height:300px;	padding-left:10px;        */
        }

        #btn6 {
            /*background:#6C0;position:relative;cursor:pointer;font-family:"Lucida Sans Unicode", "Lucida Grande", sans-serif;text-align:left;*/
            height: 300px;
            width: 300px;
            margin-top: 30px;
            /*left:1200px;*/
            /*color:#FFF;	margin-left:10px;	font-size:25px;	line-height:300px;	padding-left:10px;        */
        }
     
    </style>

    <script>
        var URL = "Dashboard.aspx";
        function OnLoadCallEditMethod() {

        }

        $(document).ready(function () {

            $('#txtFDate').val('23-Feb-2017');
            $('#txtTDate').val('24-Mar-2017');
            
            $('#txtFDate').datepicker({
                dateFormat: 'dd-M-yy',
            }).datepicker();

            $('#txtTDate').datepicker({
                dateFormat: 'dd-M-yy',
            }).datepicker();
            
            $('input[type=radio][name=Type]').change(function () {
                SetGraph('','',0);
            })

            $('#ddl_RepType').change(function () {
                SetGraph('','',0);
            })

            SetGraph('','',0);

            //SetGraph(FDate, TDate, State, Type, Bar1, Bar2, ColumnName);
        })
        function FirstGraphClick(CompCode, Buyer)
        {
            $("#div_GarphDialog").dialog({
                autoOpen: true,
                modal: true,
                draggable: false,
                resizable: false,
                position: ['center', 'center'],
                closeOnEscape: false,
                width: 900,
                height: 400,
                //  beforeClose: function (event, ui) { return false; },
                dialogClass: "noclose"            
            });
            div_Graph

            SetGraph(CompCode, Buyer,1)
          
        }

      
        //function SetGraph(FDate, TDate, State, Type, Bar1, Bar2, ColumnName) {
        function SetGraph(CompCode, Buyer,SubNo) {           
            debugger;
            $("#div_Graph").empty();
            var FDate = $('#txtFDate').val();// "16-Feb-2017";
            var TDate = $('#txtTDate').val();//"18-Mar-2017";
            var State = "1";
            var Neg = $('input[type=radio][name=Type]:checked').val();
            var Bar1 = "Cost";
            var Bar2 = "Net";            
            var project = $("#ddl_RepType").find("option:selected").val();

            if (project == "1") {
                $('#dv_PNB').show();
            }
            else {
                $('#dv_PNB').hide();
            }

            $.ajax({
                type: 'POST',
                url: URL + "/BindSalesGraph",
                contentType: 'application/json; charset=utf-8',
                data: "{FDate:" + JSON.stringify(FDate) + ",TDate:" + JSON.stringify(TDate) + ",Neg:" + JSON.stringify(Neg) + ",project:" + JSON.stringify(project) +
                 ",Bar1:" + JSON.stringify(Bar1) + ",Bar2:" + JSON.stringify(Bar2) + ",CompCode:" + JSON.stringify(CompCode) + ",Buyer:" + JSON.stringify(Buyer)
                 + "}",
                dataType: 'json',
                async: false,
                success: function (response) {
                    if (SubNo == 0) {
                        $("#div1").empty();
                        $("#div1").append(response.d);
                    }
                    if (SubNo == 1) {
                   
                        $("#div_Graph").append(response.d);
                    }
                }
            });
        }
    </script>


</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">


    <div style="width: 1200px; height: 700px; overflow: visible; margin: 0 auto; position: relative; margin-top: 35px;">

         <table><tr><td>
                From Date
                <input type="text" id="txtFDate"  />
                To Date
                <input type="text" id="txtTDate"  />
            </td></tr></table>
        <div id="btn1" style="float: left; background: #FFF; position: relative; cursor: pointer; font-family: Lucida Sans Unicode, Lucida Grande, sans-serif; text-align: left;">
            <%-- <p> About Us </p>--%>
           
            <div  style='border:1px solid;'> <center><b> Premises Wise Sales Graph </b></center></div>
            <div style='border:1px solid;'>
                <select id="ddl_RepType">
                    <option value="1" selected="selected">Actual Sale </option>
                    <option value="0">Projected Sale </option>
                    <option value="2">Both </option>
                </select>
                <Span id="dv_PNB" style="float:right;">
                    <input type="radio" name="Type" value="2" checked="checked" />Positive
                <input type="radio" name="Type" value="1" />Negative
                <input type="radio" name="Type" value="3" />Both
                </Span>
            </div>
            <div id="div1" class='ZoomR'  >
            </div>
        </div>



        <div id="btn2" style="float: left; background: #FFF; position: relative; cursor: pointer; font-family: Lucida Sans Unicode, Lucida Grande, sans-serif; text-align: left;">
            <%--<p> Our Products </p>--%>
            <asp:Literal ID="Literal2" runat="server"></asp:Literal>
        </div>



        <div id="btn3" style="float: left; background: #FFF; position: relative; cursor: pointer; font-family: Lucida Sans Unicode, Lucida Grande, sans-serif; text-align: left;">
            <%-- <p> Who We Are? </p>--%>
            <asp:Literal ID="Literal3" runat="server"></asp:Literal>
        </div>



        <div id="btn4" style="float: left; background: #FFF; position: relative; cursor: pointer; font-family: Lucida Sans Unicode, Lucida Grande, sans-serif; text-align: left;">
            <%-- <p> We on Map </p>--%>
        </div>



        <div id="btn5" style="float: left; background: #FFF; position: relative; cursor: pointer; font-family: Lucida Sans Unicode, Lucida Grande, sans-serif; text-align: left;">
            <%-- <p> Contact Us </p> --%>
        </div>



        <div id="btn6" style="float: left; background: #FFF; position: relative; cursor: pointer; font-family: Lucida Sans Unicode, Lucida Grande, sans-serif; text-align: left;">
            <%-- <p> Feedback </p> --%>
        </div>

    </div>

    <div id="div_GarphDialog"  style="display:none;text-align:left;width:700px;height:300px" >
        <div id="div_Graph">

        </div>
    </div>

</asp:Content>

