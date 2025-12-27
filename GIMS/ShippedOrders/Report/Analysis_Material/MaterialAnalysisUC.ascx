<%@ Control Language="C#" AutoEventWireup="True" Inherits="ShippedOrders_Report_AnalysisMaterial_MaterialAnalysisUC" Codebehind="MaterialAnalysisUC.ascx.cs" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<script src="../../../JS/jquery-1.11.2.js"></script>

<style type="text/css">
    .TextBox {
        font-family: Calibri;
        font-size: 12px;
        width: 75px;
    }

    .DropDown {
        font-family: Calibri;
        font-size: 12px;
        width: 80px;
    }

    .btn {
        font: bold 11px Arial, Helvetica, sans-serif;
        color: #FFFFFF;
        text-align: center;
        width:80px;
        height: 30px;
        cursor: pointer;
        background: url(../../../images/btn1.png) 0px 0px no-repeat;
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
<style type="text/css">
    #menu-bar {
        line-height: 100%;
        width: 40px;
        position: relative;
    }

        #menu-bar li {
            margin: 0px 0px 0px 0px;
            padding: 0px 6px 0px 6px;
            /*float: left;*/
            position: relative;
            list-style: none;
        }

        #menu-bar a {
            font-weight: bold;
            font-family: arial;
            font-style: normal;
            font-size: 15px;
            text-decoration: none;
            display: block;
            padding: 0px 0px 0px 0px;
            margin: 0;
            margin-bottom: 2px;
            color: #373535;
        }

        #menu-bar ul li:hover a, #menu-bar li:hover li a {
            background: none;
            border: none;
            color: #666;
            -box-shadow: none;
        }

        #menu-bar ul a:hover {
            /*border-radius: 0;
                -webkit-border-radius: 0;
                -moz-border-radius: 0;
                text-shadow: 2px 2px 3px #FFFFFF;*/
        }

        #menu-bar li:hover > ul {
            display: block;
        }

        #menu-bar ul {
            display: none;
            margin: 0;
            padding: 0;
            position: absolute;
            top: 0px;
            right: 20px;
            border: solid 1px #B4B4B4;
            border-radius: 0px;
        }

            #menu-bar ul li {
                float: none;
                margin: 0;
                padding: 0;
            }

            #menu-bar ul a {
                padding: 10px 10px 10px 15px;
                font-size: 12px;
                font-style: normal;
                font-family: arial;
                font-weight: normal;
            }



        #menu-bar:after {
            content: ".";
            display: block;
            clear: both;
            visibility: hidden;
            line-height: 0;
            height: 0;
        }

    * html #menu-bar {
        height: 0%;
    }
</style>

<div>

     <table>
                <tr>
                    <td align="center" style="font-size: x-large" colspan="2"><strong>Material Analysis
                    </strong></td>

                </tr>

                <tr>
                    <td style="font-size: x-large; width: 100px; text-align: left;" class="auto-style3">
                        <asp:Label ID="LblType" runat="server" Style="font-size: large; font-weight: 700"></asp:Label>
                    </td>
                    <td style="font-size: x-large; text-align: right;">
                        <asp:Label ID="LblFDate" runat="server" Style="font-size: large"></asp:Label>
                        <span class="auto-style2">&nbsp;To </span>
                        <asp:Label ID="LblTodate" runat="server" Style="font-size: large"></asp:Label>&nbsp;</td>
                </tr>
                <tr>
                    <td colspan="2">

                     <asp:Literal ID="LtrMaterialAnalysis" runat="server"></asp:Literal>
     <asp:HiddenField ID="HFDate" runat="server" />
                <asp:HiddenField ID="HTdate" runat="server" />
                <asp:HiddenField ID="HKeys" runat="server" />
                    </td>

                </tr>


            </table>



</div>
