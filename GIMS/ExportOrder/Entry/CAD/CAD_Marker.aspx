<%@ Page Language="C#" AutoEventWireup="true" Inherits="ExportOrder_Entry_CAD_CAD_Marker" CodeFile="CAD_Marker.aspx.cs" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<!DOCTYPE html>
<script src="../../Search/windowfiles/dhtmlwindow.js"></script>

<link href="../../Search/windowfiles/dhtmlwindow.css" rel="stylesheet" />

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>CAD MARKER</title>
    <style type="text/css">
        .TextBox {
            width: 95%;
            font-family: Calibri;
            font-size: 12px;
            border: none groove;
            text-align: right;
            height: 15px;
            /*  border-radius: 2px;
           box-shadow: 1px 1px 5px #CCC;
            border: 1px solid #CCC;*/
        }

        .TxtRemarks {
            width: 95%;
            font-family: Calibri;
            font-size: 12px;
            border: none groove;
            text-align: left;
            resize: none;
            height: 40px;
            /*  border-radius: 2px;
          box-shadow: 1px 1px 5px #CCC;
            border: 1px solid #CCC;*/
        }


        .DropDown {
            width: 100%;
            font-family: Calibri;
            font-size: 12px;
            border: none groove;
            /*  border-radius: 1px;
          box-shadow: 1px 1px 5px #CCC;
          border: 1px solid #CCC;*/
        }

        .btn {
            font: bold 11px Arial, Helvetica, sans-serif;
            color: #FFFFFF;
            text-align: center;
            width: 120px;
            height: 30px;
            cursor: pointer;
            background: url(../../images/btn1.png) 0px 0px no-repeat;
        }

        .btnCss {
            font-family: Arial;
            font-weight: bold;
            color: #FFFFFF;
            text-align: center;
            width: 120px;
            height: 30px;
            cursor: pointer;
            background: url(../../images/btn1.png) 0px 0px no-repeat;
        }

        .link_button {
            -webkit-border-radius: 4px;
            -moz-border-radius: 4px;
            border-radius: 4px;
            border: solid 1px #20538D;
            text-shadow: 0 -1px 0 rgba(0, 0, 0, 0.4);
            -webkit-box-shadow: inset 0 1px 0 rgba(255, 255, 255, 0.4), 0 1px 1px rgba(0, 0, 0, 0.2);
            /*-moz-box-shadow: inset 0 1px 0 rgba(255, 255, 255, 0.4), 0 1px 1px rgba(0, 0, 0, 0.2);      
            box-shadow: inset 0 1px 0 rgb(255, 106, 0), 0 1px 1px rgba(0, 50, 3, 0.20);*/
            background: #71cade;
            /*background: #4479BA;*/
            padding: 8px 12px;
            text-decoration: none;
        }

        .numAlign
        {
            text-align:right;
        }
    </style>


</head>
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

    function CheckCheckBox(sender, args) {
        var masterTable = $find("<%=RdGridCADMarker.ClientID%>").get_masterTableView();
        masterTable.get_dataItems()[sender].findElement("ChkSelect").checked = true;



    }

    function CalTotal(sender, args) {
        var masterTable = $find("<%=RdGridCADMarker.ClientID%>").get_masterTableView();
        var TxtAvg = masterTable.get_dataItems()[sender].findElement("TxtAvg");
        var TxtWastage = masterTable.get_dataItems()[sender].findElement("TxtWastage");
        var TxtTotal = masterTable.get_dataItems()[sender].findElement("TxtTotal");

        var DDLUOM = masterTable.get_dataItems()[sender].findElement("DDLUOM");

        if (DDLUOM.value == 1) {
            if (parseFloat(TxtAvg.value) > 10) {
                TxtAvg.value = "";
                alert("Can not enter more than 10 MTR");
            }
        }

        if (DDLUOM.value == 2) {
            if (parseFloat(TxtAvg.value) > 2) {
                TxtAvg.value = "";
                alert("Can not enter more than 2 KGS");
            }
        }

        if (TxtAvg.value != "") {
            var AvgPer = (TxtAvg.value * TxtWastage.value) / 100;

            TxtTotal.value = (parseFloat(TxtAvg.value) + parseFloat(AvgPer)).toFixed(2);
        }
        else
            TxtTotal.value = 0;
    }


    //window.onbeforeunload = bunload;
    //function bunload() {
    //    dontleave = "Are you sure you want to leave?";
    //    return dontleave;
    //}
</script>

<body>
    <form id="form1" runat="server">
        <div>
            <center>
             <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
            <asp:HiddenField ID="HKey_Number" runat="server" />

            <table style="width:850px">
                <tr>
                    <td style="text-align: left"><strong>CAD MARKER</strong></td>
                    <td align="right">
                        <asp:Button ID="Btnsave" runat="server" Text="Save" CssClass="btnCss" OnClick="Btnsave_Click" Visible="false" />
                        <asp:ImageButton ID="ImgAdd" runat="server" ImageUrl="~/images/AddImange.jpg" Width="35px" Height="35px" OnClick="ImgAdd_Click" ToolTip="Add new CAD" />
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <telerik:RadGrid ID="RdGridCADMarker" runat="server" Skin="Office2007" AutoGenerateColumns="false" Width="100%" OnItemCreated="RdGridCADMarker_ItemCreated" OnItemDataBound="RdGridCADMarker_ItemDataBound">
                            <MasterTableView>
                                <Columns>

                                    <telerik:GridTemplateColumn  ItemStyle-Width="1%" Display="false">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="ChkSelect" runat="server" />
                                            <asp:HiddenField ID="HStylerefId" runat="server" Value='<%#Eval("Style_Ref_id") %>' />
                                            <asp:HiddenField ID="HID" runat="server" Value='<%#Eval("Srno") %>' />
                                            <asp:HiddenField ID="HFabricId" runat="server" Value='<%#Eval("FABRICID") %>' />
                                            <asp:HiddenField ID="HtypeOFmarker" runat="server" Value='<%#Eval("TypeOFMarker") %>' />
                                            <asp:HiddenField ID="HUOM" runat="server" Value='<%#Eval("UOM") %>' />
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>

                                         <telerik:GridTemplateColumn HeaderText="Style" ItemStyle-Width="10%">
                                        <ItemTemplate>
                                            <asp:Label ID="LblSTYLENO" runat="server" Text='<%#Eval("STYLENO") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Left" />
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn HeaderText="Main/Linning" ItemStyle-Width="10%">
                                        <ItemTemplate>
                                            <asp:Label ID="LblLinning" runat="server" Text='<%#Eval("fabric_type") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Left" />
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderText="Fabric/Accessory" ItemStyle-Width="20%">
                                        <ItemTemplate>
                                            <asp:Label ID="LblFabric" runat="server" Text='<%#Eval("FABRIC") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Left" />
                                    </telerik:GridTemplateColumn>
                                         <telerik:GridTemplateColumn HeaderText="Print" ItemStyle-Width="20%">
                                        <ItemTemplate>
                                            <asp:Label ID="LblPrint" runat="server" Text='<%#Eval("Print") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Left" />
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderText="Colour" ItemStyle-Width="20%">
                                        <ItemTemplate>
                                            <asp:Label ID="LblColour" runat="server" Text='<%#Eval("Colour") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Left" />
                                    </telerik:GridTemplateColumn>
                                    
                                    <telerik:GridTemplateColumn HeaderText="Descr" ItemStyle-Width="20%">
                                        <ItemTemplate>
                                            <asp:Label ID="LblDescr" runat="server" Text='<%#Eval("Descr") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Left" />
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn HeaderText="Type Of Marker" ItemStyle-Width="8%">
                                        <ItemTemplate>                                   
                                                   <asp:Label ID="LblOFmarker" runat="server" CssClass="numAlign" Text='<%# Eval("TypeOFMarker") %>' />
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Left" />
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderText="Cuttable Width" ItemStyle-Width="4%">
                                        <ItemTemplate>
                                            <asp:Label ID="TxtCutWidth" runat="server" CssClass="TextBox numAlign"  onkeypress="return restrictInput(this, event, integerOnly);" Text='<%#Eval("Cut_Width") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle CssClass="numAlign" />
                                        <HeaderStyle HorizontalAlign="Center" />
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderText="Layer Length" ItemStyle-Width="4%">
                                        <ItemTemplate>
                                            <asp:Label ID="TxtLayerLength" runat="server" CssClass="TextBox numAlign" onkeypress="return restrictInput(this, event, integerOnly);" Text='<%#Eval("Layer_Lengh") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle CssClass="numAlign" />
                                        <HeaderStyle HorizontalAlign="Center" />
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderText="Avg." ItemStyle-Width="4%">
                                        <ItemTemplate>
                                            <asp:Label ID="TxtAvg" runat="server" CssClass="TextBox numAlign" onkeypress="return restrictInput(this, event, integerOnly);" Text='<%#Eval("Avg") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle CssClass="numAlign" />
                                        <HeaderStyle HorizontalAlign="right" />
                                    </telerik:GridTemplateColumn>

                                         <telerik:GridTemplateColumn HeaderText="UOM" ItemStyle-Width="4%" >
                                        <ItemTemplate>
                                         <%--  <asp:DropDownList ID="DDLUOM" runat="server" CssClass="DropDown">
                                               <asp:ListItem Text="-Select-" Value="0"></asp:ListItem>
                                               <asp:ListItem Text="MTR" Value="1"></asp:ListItem>
                                               <asp:ListItem Text="KGS" Value="2"></asp:ListItem>
                                           </asp:DropDownList>--%>
                                              <asp:Label ID="LBLUOM" runat="server" Text='<%#Eval("UOM") %>' />
                                        </ItemTemplate>
                                          <HeaderStyle HorizontalAlign="Left" />   
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn HeaderText="Wastage" ItemStyle-Width="3%">
                                        <ItemTemplate>
                                            <asp:Label ID="TxtWastage" runat="server" CssClass="TextBox numAlign" onkeypress="return restrictInput(this, event, integerOnly);" Text='<%#Eval("Wastage") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle CssClass="numAlign" />
                                        <HeaderStyle HorizontalAlign="Right" />
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderText="Total" ItemStyle-Width="4%">
                                        <ItemTemplate>
                                            <asp:Label ID="TxtTotal" runat="server" CssClass="TextBox numAlign" onkeypress="return restrictInput(this, event, integerOnly);" Text='<%#Eval("Total") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle CssClass="numAlign" />
                                        <HeaderStyle HorizontalAlign="right" />
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn HeaderText="Remarks" ItemStyle-Width="15%">
                                        <ItemTemplate>
                                            <asp:Label ID="TxtRemarks" runat="server" CssClass="TxtRemarks" TextMode="MultiLine" Text='<%#Eval("Remarks") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Left" />
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn HeaderText="Booking Avg." ItemStyle-Width="15%">
                                        <ItemTemplate>
                                            <asp:Label ID="Txt_Booking_Avg" runat="server" CssClass="TxtRemarks" TextMode="MultiLine" Text='<%#Eval("Booking_Avg") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Left" />
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn HeaderText="File Attach" ItemStyle-Width="3%" >
                                        <ItemTemplate> 
                                            <asp:LinkButton ID="LnkSave" runat="server" Text="View" OnClick="LnkSave_Click"></asp:LinkButton>
                                            <%--  <a href="#" class="hrefbtnCss"  style="width: 200px; text-decoration: none;" onfocus="return CheckInput();" onclick="ajaxwin=dhtmlwindow.open('ajaxbox1<%#Eval("Srno") %>', 'iframe', 'CAD.aspx?Key_Number=<%#Eval("KEY_NUMBER") %>&StylerefId=<%#Eval("Style_Ref_id") %>&fabric_type=<%#Eval("fabric_type") %>&FABRIC=<%#Eval("FABRICID") %>&CutWidth=<%#Eval("Cut_Width") %>', 'CAD', 'width=890px,height=580px,left=220px,top=100px,resize=0,scrolling=1'); return false" title="Extra Cutting %"><font color="gray">CAD</font> </a>                                        --%>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" />
                                    </telerik:GridTemplateColumn>
                                </Columns>
                            </MasterTableView>
                        </telerik:RadGrid>
                    </td>
                </tr>
            </table>
               </center>
        </div>

    </form>
</body>
</html>
