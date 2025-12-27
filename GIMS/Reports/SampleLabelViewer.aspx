<%@ Page Language="C#" AutoEventWireup="true" Inherits="Reports_SampleLabelViewer" Codebehind="SampleLabelViewer.aspx.cs" %>

<%--<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>--%>
<%--<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>--%>
<%@ Register assembly="CrystalDecisions.Web, Version=13.0.3500.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" namespace="CrystalDecisions.Web" tagprefix="CR" %>


<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <script src="../JS/CommnUserControl/jquery-1.7.2.js"></script>
    <title></title>
    <style>
        .Button {
            font: bold 11px Arial, Helvetica, sans-serif;
            color: #FFFFFF;
            text-align: center;
            width: 80px;
            height: 25px;
            cursor: pointer;
            background: url(../../../images/btn1.png) 0px 0px no-repeat;
            border: 1px solid grey;
        }

        .Heading {
            font-family: Calibri;
            font-size: 12px;
            font-weight: bold;
            padding-left: 10px;
        }

        .BDropDown {
            width: 120px;
            height: 23px;
            font-size: 12px;
            font-family: Calibri;
            text-align: left;
            padding-left: 1px;
            border-radius: 3px;
            box-shadow: 1px 1px 5px #CCC;
            border: 1px solid #CCC;
            padding-bottom: 4px;
        }
    </style>

    <script>

        function OnLoadCallEditMethod() {
            $("#HAllSelKey").val(window.opener.document.getElementById("TxtAllprintKey").value);         
            var Allkeys = window.opener.document.getElementById("TxtAllprintKey").value;
            $('#Btnsubmit').trigger('click');         

        }


    </script>

</head>
<body>
    <form id="form1" runat="server">
        <div>
                   
            
            <input type="text" id="HAllSelKey" name="HAllSelKey1"  style="display:none" />          
            
            <asp:Button runat="server" ID="Btnsubmit" OnClick="btnshow_Click"  style="display:none" />
            <table>


                <tr>
                    <td>
                        <CR:CrystalReportViewer ID="CrystalReportViewer2" runat="server"
                            Height="1039px" Width="901px" AutoDataBind="true" ToolPanelView="None" EnableDatabaseLogonPrompt="False" EnableParameterPrompt="False" HasCrystalLogo="False" HasDrilldownTabs="False" HasToggleGroupTreeButton="False" />

                        <CR:CrystalReportSource ID="CrystalReportSource2" runat="server">
                        </CR:CrystalReportSource>
                    </td>
                </tr>
            </table>


        </div>
    </form>
</body>
</html>
