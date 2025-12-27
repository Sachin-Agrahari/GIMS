<%@ Page Language="C#" AutoEventWireup="true" Inherits="CAD" CodeBehind="CAD.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Src="~/ExportOrder/Global_Control/BuyerOrderHeader.ascx" TagName="BuyerOrderHeader" TagPrefix="uc1" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <%--<script type="text/javascript">

        function CheckAll(control, chk) {
            var rdTotalItem;
            if (chk == 1)
                rdTotalItem = document.getElementById("<%=cb_Location.ClientID%>");
            else if (chk == 2)
                rdTotalItem = document.getElementById("<%=cb_Category.ClientID%>");
            else if (chk == 3)
                rdTotalItem = document.getElementById("<%=cb_Department.ClientID%>");
            else if (chk == 4)
                rdTotalItem = document.getElementById("<%=cb_Designation.ClientID%>");

    var rditem = rdTotalItem.getElementsByTagName("input");
    for (var i = 0; i < rditem.length; i++) {
        if (control.checked == true)
            rditem[i].checked = true;
        else
            rditem[i].checked = false;
    }

}

function UnCheckHeader(chk) {
    var rdTotalItem;
    var control;
    if (chk == 1) {
        rdTotalItem = document.getElementById("<%=cb_Location.ClientID%>");
        control = document.getElementById("<%=cbAll_Loc.ClientID%>");
    }
    else if (chk == 2) {
        rdTotalItem = document.getElementById("<%=cb_Category.ClientID%>");
        control = document.getElementById("<%=cbAll_Category.ClientID%>");
    }
    else if (chk == 3) {
        rdTotalItem = document.getElementById("<%=cb_Department.ClientID%>");
        control = document.getElementById("<%=cbAll_Dept.ClientID%>");
    }
    else if (chk == 4) {
        rdTotalItem = document.getElementById("<%=cb_Designation.ClientID%>");
        control = document.getElementById("<%=cbAll_Designation.ClientID%>");
    }

    var rditem = rdTotalItem.getElementsByTagName("input");
    for (var i = 0; i < rditem.length; i++) {
        if (rditem[i].checked == false) {
            control.checked = false;
            break;
        }
        else {
            control.checked = true;
        }
    }

}
    </script>--%>
    <script lang="javascript/text">
        var digitsOnly = /[1234567890]/g;
        var integerOnly = /[0-9\.]/g;
        var alphaOnly = /[A-Za-z]/g;
        var usernameOnly = /[0-9A-Za-z\._-]/g;

        function restrictInput(myfield, e, restrictionType, checkdot) {
            if (!e) var e = window.event
            if (e.keyCode) code = e.keyCode;
            else if (e.which) code = e.which;
            var character = String.fromCharCode(code);
            var chDot = ".";

            if (myfield.value == "" && code == 46) { this.blur(); return false; }
            if (chDot.match(myfield)) { this.blur(); return false; }

            // if user pressed esc... remove focus from field...
            if (code == 27 || code == 36 || code == 37 || code == 38 || code == 40 || code == 45) { this.blur(); return false; }

            // ignore if the user presses other keys
            // strange because code: 39 is the down key AND ' key...
            // and DEL also equals .
            if (!e.ctrlKey && code != 9 && code != 8 && code != 36 && code != 37 && code != 38 && (code != 39 || (code == 39 && character == "'")) && code != 40) {
                if (character.match(restrictionType)) {
                    if (checkdot == "checkdot") {
                        return !isNaN(myfield.value.toString() + character);
                    } else {
                        return true;
                    }
                } else {
                    return false;
                }
            }
        }

        function CalTotal() {

            var TxtAvg = document.getElementById("TxtAvg");
            var TxtWastage = document.getElementById("TxtWastage");

            var TxtShrinkage = document.getElementById("TxtShrinkage");

            var TxtTotal = document.getElementById("TxtTotal");
            var DDLUOM = document.getElementById("DDLUOM");

            if (DDLUOM.value == "MTR") {
                if (parseFloat(TxtAvg.value) > 10) {
                    TxtAvg.value = "";
                    alert("Can not enter more than 10 MTR");
                }
            }

            if (DDLUOM.value == "KGS") {
                if (parseFloat(TxtAvg.value) > 2) {
                    TxtAvg.value = "";
                    alert("Can not enter more than 2 KGS");
                }
            }

            if (TxtAvg.value != "") {
                var AvgPer = (TxtAvg.value * TxtWastage.value) / 100;
                var Shrinkage = (TxtAvg.value * TxtShrinkage.value) / 100;

                TxtTotal.value = (parseFloat(TxtAvg.value) + parseFloat(AvgPer) + parseFloat(Shrinkage)).toFixed(2);
            }
            /// else
            // TxtTotal.value = 0;
        }



    </script>

    <style type="text/css">
        .ddCss {
            width: 155px;
            height: 23px;
            font-size: 13px;
            font-family: Calibri;
            text-align: left;
            padding-left: 1px;
            border-radius: 3px;
            box-shadow: 1px 1px 5px #CCC;
            border: 1px solid #CCC;
            padding-bottom: 4px;
        }

        .txtCss {
            width: 50px;
            font-size: 13px;
            font-family: Calibri;
            text-align: left;
            padding-left: 2px;
            height: 20px;
            border-radius: 4px;
            box-shadow: 1px 1px 5px #CCC;
            border: 1px solid #CCC;
        }

        .modalBackGround {
            background-color: gray;
            filter: alpha(opacity=100);
            opacity: 0.7;
        }

        .WaterMarkCss {
            width: 150px;
            font-size: 13px;
            font-family: Calibri;
            text-align: left;
            padding-left: 2px;
            height: 20px;
            border-radius: 4px;
            box-shadow: 1px 1px 5px #CCC;
            border: 1px solid #CCC;
            color: #908b8b;
            font-style: italic;
        }

        .PnlCss {
            border: 3px #becbcb solid;
            -webkit-border-radius: 10px;
            -moz-border-radius: 10px;
            border-radius: 10px;
            -moz-box-shadow: 0px -6px 11px 2px #888888;
            -webkit-box-shadow: 0px -6px 11px 2px #888888;
            box-shadow: 0px -4px 7px 1px #888888;
            display: normal;
        }

        .PnlCsspopup {
            border: 3px #becbcb solid;
            -webkit-border-radius: 10px;
            -moz-border-radius: 10px;
            border-radius: 10px;
            -moz-box-shadow: 0px -6px 11px 2px #888888;
            -webkit-box-shadow: 0px -6px 11px 2px #888888;
            box-shadow: 0px -4px 7px 1px #888888;
            display: normal;
            height: 100px;
            width: 400px;
            background-color: white;
        }



        .btnCss {
            font-family: Arial;
            font-weight: bold;
            color: #FFFFFF;
            text-align: center;
            width: 100px;
            height: 30px;
            cursor: pointer;
            background: url(../../../images/btn1.png) 0px 0px no-repeat;
        }

        .Button {
            font-family: Calibri;
            font-size: 12px;
            color: #FFFFFF;
            font-weight: bold;
            height: 30px;
            width: 70px;
            background-color: gray;
            border-radius: 6px;
            /*background: url(../../Images/btn1.png) 0px 0px no-repeat;*/
            background: url(../../../images/BackbtnImg.png) 0px 0px no-repeat;
        }

        .divWaiting {
            position: absolute;
            background-color: #bdb9b9;
            z-index: 2147483647 !important;
            opacity: 0.8;
            overflow: hidden;
            text-align: center;
            top: 0;
            left: 0;
            height: 100%;
            width: 100%;
            padding-top: 20%;
        }

        .none {
            display: none;
        }

        .DropDown {
            width: 80px;
            font-family: Calibri;
            font-size: 12px;
            border: none groove;
        }

        .TextBox {
            font-family: Calibri;
            font-size: 12px;
            text-align: right;
        }

        .TxtRemarks {
            font-family: Calibri;
            font-size: 12px;
            text-align: left;
            resize: none;
        }

        .Head {
            font-family: Calibri;
            font-size: 12px;
        }
    </style>

</head>
<body>
    <form id="form1" runat="server">
        <%--        <telerik:RadScriptManager ID="RadScriptManager1" runat="server">
        </telerik:RadScriptManager>--%>
        <asp:ToolkitScriptManager ID="toolkit1" runat="server"></asp:ToolkitScriptManager>
        <table>
            <tr>
                <td colspan="10">
                    <asp:HiddenField ID="HFileURL" runat="server" />
                    <asp:HiddenField ID="HKeyNumber" runat="server" />
                    <uc1:BuyerOrderHeader ID="BuyerOrderHeader1" runat="server" />
                </td>
            </tr>
            <tr>
                <td colspan="10">
                    <hr />
                </td>
            </tr>
            <tr class="Head">
                <td>Style&nbsp; :</td>
                <td>
                    <asp:DropDownList ID="DDLStyle" runat="server" CssClass="DropDown">
                    </asp:DropDownList>


                </td>
                <td>Main/Lining :</td>
                <td>
                    <asp:DropDownList ID="DDLMLining" runat="server" CssClass="DropDown" AutoPostBack="true" OnSelectedIndexChanged="DDLMLining_SelectedIndexChanged">
                        <asp:ListItem Text="Linning" Value="Linning"></asp:ListItem>
                        <asp:ListItem Text="Main" Value="Main" Selected="True"></asp:ListItem>
                        <asp:ListItem Text="Other Fabric" Value="Other Fabric"></asp:ListItem>
                    </asp:DropDownList>

                </td>
                <td>Fabric :</td>
                <td>
                    <asp:DropDownList ID="DDLFabric" runat="server" CssClass="DropDown" OnSelectedIndexChanged="DDLFabric_SelectedIndexChanged">
                    </asp:DropDownList>


                </td>
                <td>Print :</td>
                <td>
                    <asp:DropDownList ID="DDLPrint" runat="server" CssClass="DropDown">
                    </asp:DropDownList>


                </td>
                <td>Colour :</td>
                <td>
                    <asp:DropDownList ID="DDLColour" runat="server" CssClass="DropDown">
                    </asp:DropDownList>


                </td>
            </tr>
            <tr class="Head">
           
                <td>Type of Marker                  

                    :</td>
                <td>
                    <asp:DropDownList ID="DDLTypeMarker" runat="server" CssClass="DropDown">
                        <asp:ListItem Text="-Select-" Value="0">                                        
                        </asp:ListItem>

                        <asp:ListItem Text="Proto" Value="Proto">                                        
                        </asp:ListItem>
                                <asp:ListItem Text="Design sample" Value="Design sample">                                        
                        </asp:ListItem>
                        <asp:ListItem Text="1st Fit" Value="1st Fit">
                        </asp:ListItem>
                        <asp:ListItem Text="2nd Fit" Value="2nd Fit"></asp:ListItem>
                        <asp:ListItem Text="3rd Fit" Value="3rd Fit"></asp:ListItem>
                        <asp:ListItem Text="Final" Value="Final"></asp:ListItem>
                        <asp:ListItem Text="PP" Value="PP"></asp:ListItem>
                    </asp:DropDownList>


                </td>
                <td>Cuttable Width
                    :</td>
                <td>
                    <asp:TextBox ID="TxtCutWidth" runat="server" CssClass="TextBox" onkeypress="return restrictInput(this, event, integerOnly);" Width="50px"></asp:TextBox>


                </td>
                <td>Layer Length :
                </td>
                <td>
                    <%--   <asp:TextBox ID="TxtLayerLength" runat="server" CssClass="TextBox" onkeypress="return restrictInput(this, event, integerOnly);" Width="68px"></asp:TextBox>--%>

                    <telerik:RadNumericTextBox ID="TxtLayerLength" runat="server" CssClass="TextBox" Width="68px"></telerik:RadNumericTextBox>

                    <%--<telerik:RadMaskedTextBox ID="TxtLayerLength" runat="server" Mask="#####.##" CssClass="TextBox" Width="68px">
                    </telerik:RadMaskedTextBox>--%>
                    MTR
               
                </td>
                     <td>&nbsp;</td>
                <td>
                    &nbsp;</td>
                <td>&nbsp;</td>
                <td>
                    &nbsp;</td>
            </tr>
            <tr class="Head">
                <td>Avg. :&nbsp; </td>
                <td>
                    <telerik:RadNumericTextBox ID="TxtAvg" runat="server" CssClass="TextBox" Width="74px" Onkeyup="CalTotal();" OnBlur="CalTotal();"></telerik:RadNumericTextBox>
                    <%--<telerik:RadMaskedTextBox ID="TxtAvg" runat="server" Mask="#####.###" CssClass="TextBox" Width="74px" Onkeyup="CalTotal();">
                    </telerik:RadMaskedTextBox>--%>

                    <%-- <asp:TextBox ID="TxtAvg" runat="server" CssClass="TextBox" onkeypress="return restrictInput(this, event, integerOnly);" Onkeyup="CalTotal();" Width="74px"></asp:TextBox>--%>
                </td>
                <td>UOM :
                </td>
                <td>
                    <asp:DropDownList ID="DDLUOM" runat="server" CssClass="DropDown" onchange="CalTotal();">
                        <asp:ListItem Text="-Select-" Value="0"></asp:ListItem>
                        <asp:ListItem Text="MTR" Value="MTR"></asp:ListItem>
                        <asp:ListItem Text="KGS" Value="KGS"></asp:ListItem>
                    </asp:DropDownList>


                </td>
                <td>Wastage :</td>
                <td>
                    <%--     <telerik:RadMaskedTextBox ID="TxtWastage" runat="server" Mask="#####.##" CssClass="TextBox" Width="74px" Onkeyup="CalTotal();">
                    </telerik:RadMaskedTextBox>--%>
                    <telerik:RadNumericTextBox ID="TxtWastage" runat="server" CssClass="TextBox" Width="74px" Onkeyup="CalTotal();" OnBlur="CalTotal();"></telerik:RadNumericTextBox>
                    <%--<asp:TextBox ID="TxtWastage" runat="server" CssClass="TextBox" onkeypress="return restrictInput(this, event, integerOnly);" Onkeyup="CalTotal();" Width="74px"></asp:TextBox>--%>
                </td>
                <td>Shrinkage :</td>
                <td>
                    <telerik:RadNumericTextBox ID="TxtShrinkage" runat="server" CssClass="TextBox" Width="74px" Onkeyup="CalTotal();" OnBlur="CalTotal();"></telerik:RadNumericTextBox>
                </td>
                <td>Total :
                </td>
                <td>
                    <asp:TextBox ID="TxtTotal" runat="server" CssClass="TextBox" onkeypress="return restrictInput(this, event, integerOnly);" Text='<%#Eval("Total") %>' Width="50px"></asp:TextBox>
                </td>
            </tr>
            <tr class="Head">
                <td>Remarks :</td>
                <td colspan="8">
                    <asp:TextBox ID="TxtRemarks" runat="server" CssClass="TxtRemarks" TextMode="MultiLine" Height="21px" Width="565px"></asp:TextBox>
                    <asp:Button ID="BtnaddFile" runat="server" OnClick="BtnaddFile_Click" Text="Add File" />
                </td>
                <td>
                    <asp:Button ID="BtnSave" runat="server" OnClick="BtnSave_Click" Text=" Save " CssClass="btnCss" />
                </td>
            </tr>

            <tr>
                <td colspan="10">

                    <telerik:RadGrid ID="GV_CADFile" runat="server" Width="900px" GridLines="Horizontal" Skin="Office2007" AllowFilteringByColumn="True" AutoGenerateColumns="False" Height="500px" ClientSettings-Scrolling-AllowScroll="true" ClientSettings-Scrolling-UseStaticHeaders="true" ClientSettings-Scrolling-SaveScrollPosition="true" OnItemDataBound="GV_CADFile_ItemDataBound" OnNeedDataSource="GV_CADFile_NeedDataSource">
                        <GroupingSettings CaseSensitive="false" />
                        <MasterTableView>
                            <RowIndicatorColumn>
                                <HeaderStyle Width="20px"></HeaderStyle>
                            </RowIndicatorColumn>

                            <ExpandCollapseColumn>
                                <HeaderStyle Width="20px"></HeaderStyle>
                            </ExpandCollapseColumn>
                            <HeaderStyle Font-Bold="true" Font-Size="X-Small" />
                            <Columns>
                                <telerik:GridTemplateColumn HeaderStyle-Width="30px" AllowFiltering="false">
                                    <ItemTemplate>
                                        <asp:CheckBox ID="Chk" runat="server" />

                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridTemplateColumn UniqueName="filename" HeaderText="File Name" HeaderStyle-Width="550px" AutoPostBackOnFilter="true" DataField="FileName" CurrentFilterFunction="Contains"
                                    FilterControlWidth="80px">
                                    <ItemTemplate>
                                        <a href='<%# Eval("path") %>'><%# Eval("FileName") %> </a>
                                        <asp:HiddenField ID="HFilename" runat="server" Value='<%# Eval("FileName") %>' />
                                        <asp:HiddenField ID="HKey_Number" runat="server" Value='<%# Eval("Key_Number") %>' />
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridTemplateColumn UniqueName="Cut_Type" HeaderText="Cutting Type" HeaderStyle-Width="75px" AllowFiltering="false">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtCut_Type" runat="server" Text='<%# Eval("Cut_Type") %>' CssClass="txtCss" />
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridTemplateColumn UniqueName="Fab_Type" HeaderText="Fabric Type" HeaderStyle-Width="70px" AllowFiltering="false">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtFab_Type" runat="server" Text='<%# Eval("Fab_Type") %>' CssClass="txtCss" />
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>
                            </Columns>
                        </MasterTableView>

                        <FilterMenu EnableTheming="True">
                            <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                        </FilterMenu>

                        <HeaderContextMenu EnableTheming="True">
                            <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                        </HeaderContextMenu>
                    </telerik:RadGrid>

                </td>
            </tr>
        </table>
        <br />
        <asp:HiddenField ID="HStyle" runat="server" />
        <asp:HiddenField ID="HID" runat="server" />

        <asp:Button ID="TargetButton" runat="server" Style="display: none" />
        <asp:ModalPopupExtender ID="ShowUploadFile" runat="server" BackgroundCssClass="modalBackGround" PopupControlID="pnlmain" BehaviorID="ShowUploadFile" DropShadow="true" TargetControlID="TargetButton" RepositionMode="RepositionOnWindowResizeAndScroll" Y="25" CancelControlID="BtnCancel">
        </asp:ModalPopupExtender>

        <asp:Panel ID="pnlmain" runat="server" CssClass="PnlCsspopup">
            <table width="100%">
                <tr>
                    <td style="font-family: Calibri; font-size: large; font-weight: bold; text-align: center">Upload File</td>
                    <td align="right">
                        <asp:Button ID="BtnCancel" runat="server" Text="X" /></td>
                </tr>
                <tr>

                    <td colspan="2"></td>
                </tr>

                <tr>

                    <td colspan="2"></td>
                </tr>
                <tr>

                    <td colspan="2"></td>
                </tr>
                <tr>

                    <td colspan="2"></td>
                </tr>

                <tr>

                    <td colspan="2" align="Left">
                        <span style="font-weight: bold">Add File : </span>&nbsp; &nbsp;   
                        <asp:FileUpload ID="FileUploadControl" runat="server" />

                    </td>
                </tr>

                <tr>

                    <td colspan="2" align="right">

                        <asp:Button ID="BtnUpload" runat="server" Text="Upload" OnClick="BtnUpload_Click" Height="23px" />
                    </td>
                </tr>
            </table>
        </asp:Panel>

    </form>
</body>
</html>
