var URL = "AccessorySketchPoppup.aspx";
$(document).ready(function () {
    //  BindStock_tooltip(1);

});

function OnLoadCallEditMethod(Premises, Fdate, ToDate, HType, HShipped) {
    $("#HPremises").val(Premises);
    $("#HFromDate").val(Fdate);
    $("#HToDate").val(ToDate);
    $("#HType").val(HType);
    $("#HShipped").val(HShipped);
}

function BindStock_tooltip(Ctrl, FabId, PrintId, ColourId, QualityId, Process, id, e) {



    var MainID = id;
    $("#DivShowDetailToolTip").empty();
    var JProcess = Process;
    var KeyNo = "";
    var Buyer = "";
    var Style = "";
    var Premises = $("#HPremises").val();
    var Fabric = FabId;
    var Print = PrintId;
    var Color = ColourId;
    var Quality = QualityId;
    var JDateFrom = $("#HFromDate").val();
    var JDateTo = $("#HToDate").val();
    var Jtype = $("#HType").val();
    var JRadioBtn_Dates = "1";
    var JStatus = $("#HShipped").val();

    var StrTable = "";
    var SubTable = "";
    var RowNo = 0;

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindStock_tooltip1",
        contentType: "application/json; charset=utf-8",
       
        data: {
            Key_Number: JSON.stringify(KeyNo), Buyer: JSON.stringify(Buyer), Style: JSON.stringify(Style), Fabric: JSON.stringify(Fabric),
            Print: JSON.stringify(Print), Color: JSON.stringify(Color), Quality: JSON.stringify(Quality), Process: JSON.stringify(JProcess),
            Premises: JSON.stringify(Premises), Type: JSON.stringify(Jtype), ShippedStatus: JSON.stringify(JStatus), DateFrom: JSON.stringify(JDateFrom),
            DateTo: JSON.stringify(JDateTo), PType: JSON.stringify(JRadioBtn_Dates)
        },

        dataType: "json",
        async: false,

        success: function (response) {

            var id = 0;
            var img = "";
            var ii = 0;
            var src = "";
            var str = '<table style="width:750px">';
            str = '<tr class="CloseBtn"><td colspan="8"><img src="../../../Test/images/Row_Delete.png" alt="de" style="width:20px;height:20px;float:right;margin-top: -7px;margin-right: -13px;" onclick="CloseDiv()"></img></td></tr>';

            str += '<tr class="Trheader1"><td style="width:90px;height:30px"></td><td><table Style="margin-left: 27px;"><tbody><tr><td class="tddesignH" style="width:88px;">Style#</td><td class="tddesignH" style="width:114px">Key#</td><td class="tddesignH" style="width:100px">Premises </td><td class="tddesignH" style="width:80px">Rack/Bin#</td><td class="tddesignH" style="width:20px;text-align: right;">Width</td><td class="tddesignH" style="width:55px;text-align: right;">GSM</td><td class="tddesignH" style="width:65px;text-align: right;">Qty</td><td class="tddesignH" style="width:40px;text-align: right;"></td></tr></tbody></table></td></tr>';
            $.each(response.d, function () {
                id++;
                var Fillter = 1;
                var URL_Req = "javascript:window.open('../Fab_Sum_After_Shipped/Fab_SumAfterCutting.aspx?Key_Number=" + this.Key_Number + "";
                var URL_PODetail = "javascript:window.open('../../../TandAapproval/POStatusPopUp.aspx?Key_Number=" + this.Key_Number + "&Type=F";
                var URL_ShippData = "javascript:window.open('../../../../ShippedOrders/Report/Fab_FinalExcel/Default.aspx?Key_Number=" + this.Key_Number + "&Type=F&DataType=5&Fillter=" + Fillter;


                if (this.RackNo != "")
                    var hyphen = "-";
                else
                    var hyphen = "";

                var RowColor = "";
                if ($("#HScannedKeyNumber").val() == this.Key_Number) {
                    RowColor = "Style='color:red !important'";
                    //RowColor = "style=background-color:red";
                }
                if (img != this.ImgID) {
                    if (ii != 0) {
                        str += '</table></td></tr>';
                    }


                    ii++;
                    if (this.ImgID != 0) {
                        src = '<img class="MousOverImage" id="img1-' + id + '" src="../../../Test/ImageHander.ashx?ImgID=' + this.ImgID + '" style="width:90px;height:70px" onmouseover="Image(' + id + ')" onmouseout="OuteImage(' + id + ')"/>';
                    } else {
                        src = '<img class="MousOverImage" id="img1-' + id + '" src="images/No_Image_Available.png" style="width:90px;height:70px" />';
                    }
                    str += '<tr class="Trboder1" ' + RowColor + '> <td>';
                    str += '' + src + '';
                    str += '</td> <td style="vertical-align: middle;">';
                    str += '<table Style="margin-left: 27px;">';
                    str += '<tr><td>';

                    str += '<tr ' + RowColor + '><td Class="tddesign" style="width:100px;vertical-align: middle;">';
                    str += '<a href="javascript:void(0)" id="STYLE' + id + '"   onclick="OpenLinkSTYLE(' + id + ')" ' + RowColor + '>' + this.STYLE + '</a>';

                    str += '<input type="hidden" id="UOM' + id + '" value="' + this.UOM + '" />';
                    str += '<input type="hidden" id="UNITS' + id + '" value="' + this.UNITIS + '" />';
                    str += '<input type="hidden" id="Import' + id + '" value="' + this.Import + '" />';
                    str += '<input type="hidden" id="BuyerName' + id + '" value="' + this.BuyerName + '" />';
                    str += '<input type="hidden" id="BuyerID' + id + '" value="' + this.BuyerID + '" />';
                    str += '<input type="hidden" id="Styleid' + id + '" value="' + this.StyleId + '" /></td>';
                    str += '<input type="hidden" id="HFabric' + id + '" value="' + this.Fabric + '" />';
                    str += '<input type="hidden" id="HPrint' + id + '" value="' + this.Print + '" />';
                    str += '<input type="hidden" id="HColour' + id + '" value="' + this.Colour + '" />';
                    str += '<input type="hidden" id="HQuality' + id + '" value="' + this.Quality + '" />';
                    str += '<input type="hidden" id="HProcess' + id + '" value="' + this.Process + '" />';


                    str += '<td Class="tddesign" style="width:100px"><label class="lblKey" id="lblKey_Number1' + id + '">' + this.Key_Number + '</label></td>';
                    str += '<td Class="tddesign" style="width:100px"><label class="lblKey" id="lblRackNo' + id + '">' + this.Premises + '</label></td>';
                    str += '<td Class="tddesign" style="width:100px"><label class="lblKey" id="lblBinNo' + id + '">' + this.RackNo + hyphen + this.BinNo + '</label></td>';
                    str += '<td  Class="tddesign" style="width:20px;"><label class="lblKey" id="lblWidth' + id + '">' + this.Width + '</label>"</td>';
                    str += '<td  Class="tddesign" style="width:36px;text-align:right"><label class="lblGSM" id="lblGSM' + id + '"></label></td>'
                    //str += '<tr ' + RowColor + '><td Class="tddesign" style="width:100px;vertical-align: middle;"><a href="javascript:void(0)" id="STYLE' + id + '"   onclick="OpenLinkSTYLE(\'' + this.Key_Number + '\')" ' + RowColor + '>' + this.STYLE + '</a><input type="hidden" id="UOM' + id + '" value="' + this.UOM + '" /><input type="hidden" id="UNITIS' + id + '" value="' + this.UNITIS + '" />';







                    str += '<td  Class="tddesign" style="width:90px;text-align: right;vertical-align:top">';
                    if ($("#IPLogin").val() != '') {
                        str += " <ul id='menu-bar' > ";
                        str += " <li  Class='tddesign' style='width:36px;text-align: right;'> <a href='#'>" + this.Act_LeftOver + " </a> ";
                        str += " <ul style='Background:#f2ecec;position:absolute;color:#0c0808; width:100px;border-radius: 10px;' > ";
                        str += " <li style='text-align:left'><u><a   herf=\"javascript:void(0);\"   onclick='OpenBaleDetail(" + MainID + "," + id + ",event)','myPoDet +" + id + "','width=1250,height=400,Left=100 ,Top=200, scrollbars=yes,resizable=yes')\"> Bale Detail </a> </u></li> ";
                        str += " <li style='text-align:left'><u><a  herf=\"javascript:void(0);\"    onclick='OpenLink(" + id + ")','mywiFabDetail +" + id + "','width=1250,height=400,Left=100 ,Top=200, scrollbars=yes,resizable=yes')\"> Ledger Detail </a></u> </li> ";

                        str += " </ul>";
                        str += " </li>";
                        str += " </ul>";
                        str += ' </td><td  Class="tddesign" style="width:36px;text-align: right;">';
                        //str += ' <img src="../../images/1461420942_stock_folder-move.png" style="width:25px;height:25px" onclick="Intertra1(' + id + ')" />';
                        str += ' </td></tr>';
                    }
                    else {
                        str += " </td><td  Class='tddesign' style='width:36px;text-align: right;'><u><a   herf=\"javascript:void(0);\"   onclick='OpenBaleDetail(" + MainID + "," + id + ",event)','myPoDet +" + id + "','width=1250,height=400,Left=100 ,Top=200, scrollbars=yes,resizable=yes')\">" + this.Act_LeftOver + "</a> </u></td><td  Class='tddesign' style='width:36px;text-align: right;'></td></tr>";
                    }
                    str += '</td></tr>';
                }
                else {
                    str += "<tr><td>";
                    str += '<tr style="border-bottom: 1px solid rgb(198, 226, 230); " ' + RowColor + '><td Class="tddesign" style="width:93px;vertical-align: middle;">';
                    str += '<a href="javascript:void(0)" id="STYLE' + id + '" onclick="OpenLinkSTYLE(' + id + ')" ' + RowColor + '>' + this.STYLE + '</a>';

                    str += '<input type="hidden" id="UOM' + id + '" value="' + this.UOM + '" />';
                    str += '<input type="hidden" id="UNITS' + id + '" value="' + this.UNITIS + '" />';
                    str += '<input type="hidden" id="Import' + id + '" value="' + this.Import + '" />';
                    str += '<input type="hidden" id="BuyerName' + id + '" value="' + this.BuyerName + '" />';
                    str += '<input type="hidden" id="BuyerID' + id + '" value="' + this.BuyerID + '" />';
                    str += '<input type="hidden" id="Styleid' + id + '" value="' + this.StyleId + '" /></td>';
                    str += '<input type="hidden" id="HFabric' + id + '" value="' + this.Fabric + '" />';
                    str += '<input type="hidden" id="HPrint' + id + '" value="' + this.Print + '" />';
                    str += '<input type="hidden" id="HColour' + id + '" value="' + this.Colour + '" />';
                    str += '<input type="hidden" id="HQuality' + id + '" value="' + this.Quality + '" />';
                    str += '<input type="hidden" id="HProcess' + id + '" value="' + this.Process + '" /></td>';

                    str += '<td Class="tddesign" style="width:100px"><label class="lblKey" id="lblKey_Number1' + id + '">' + this.Key_Number + '</label></td>';
                    str += '<td Class="tddesign" style="width:100px"><label class="lblKey" id="lblRackNo' + id + '">' + this.Premises + '</label></td>';
                    str += '<td Class="tddesign" style="width:100px"><label class="lblKey" id="lblBinNo' + id + '">' + this.RackNo + hyphen + this.BinNo + '</label></td>';
                    str += '<td  Class="tddesign" style="width:20px;"><label class="lblKey" id="lblWidth' + id + '">' + this.Width + '</label>"</td>';
                    str += '<td  Class="tddesign" style="width:36px;text-align:right"><label class="lblGSM" id="lblGSM' + id + '"></label></td>'
                    str += '<td  Class="tddesign" style="width:90px;text-align: right;vertical-align:top">';
                    if ($("#IPLogin").val() != '') {
                        str += " <ul id='menu-bar' > ";
                        str += " <li  Class='tddesign' style='width:36px;text-align: right;'> <a href='#'>" + this.Act_LeftOver + " </a> ";
                        str += " <ul style='Background:#f2ecec;position:absolute;color:#0c0808; width:100px;border-radius: 10px;' > ";
                        str += " <li style='text-align:left'><u><a   herf=\"javascript:void(0);\"   onclick='OpenBaleDetail(" + MainID + "," + id + ",event)','myPoDet +" + id + "','width=1250,height=400,Left=100 ,Top=200, scrollbars=yes,resizable=yes')\"> Bale Detail </a> </u></li> ";
                        str += " <li style='text-align:left'><u><a  herf=\"javascript:void(0);\"    onclick='OpenLink(" + id + ")','mywiFabDetail +" + id + "','width=1250,height=400,Left=100 ,Top=200, scrollbars=yes,resizable=yes')\"> Ledger Detail </a></u> </li> ";

                        str += " </ul>";
                        str += " </li>";
                        str += " </ul>";
                        str += ' </td><td  Class="tddesign" style="width:36px;text-align: right;">';
                        //str += ' <img src="images/1461420942_stock_folder-move.png" style="width:25px;height:25px" onclick="Intertra1(' + id + ')" />';
                        str += ' </td></tr>';
                    }

                    else
                        str += " </td><td  Class='tddesign' style='width:36px;text-align: right;'><u><a   herf=\"javascript:void(0);\"   onclick='OpenBaleDetail(" + MainID + "," + id + ",event)','myPoDet +" + id + "','width=1250,height=400,Left=100 ,Top=200, scrollbars=yes,resizable=yes')\">" + this.Act_LeftOver + "</a> </u></td><td  Class='tddesign' style='width:36px;text-align: right;'></td></tr>";
                    str += '</td></tr>';

                }

                img = this.ImgID;
            });
            $("#DivShowDetailToolTip").append(str);

            var position = $(Ctrl).position();

            var o = {
                //left: e.pageX,
                //top: e.pageY
                left: (position.left > 400 ? position.left - 500 : position.left),
                top: position.top
            };
            $("#DivShowDetailToolTip").css('display', 'block').offset(o);
            $(".MainImage").css('border', '');
            $(Ctrl).css('border', '3px solid red');


        },
        failure: function (errMsg) {

            $('#errorMessage').text(errMsg);
        }


    });
    e.stopImmediatePropagation();
    e.preventDefault();

}

function CloseDiv() {
    $(".SpanNo").removeClass('blink_me');
    $("#DivShowDetailToolTip").css('display', 'none');
}

function OpenLinkSTYLE(id) {

    var Key_Number = $("#lblKey_Number1" + id).text();
    var url = "";

    url = "../../../TandAapproval/Popup/viewSketchpopup.aspx?KeyNumbers=" + Key_Number + ",&Check=ViewSketch";
    window.open(url, 'popupnew"', 'width=360,height=400,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
}

function OpenBaleDetail(MainId, id, e) {

    $("#TblBaleDetail").empty();

    var Key_Number = $("#lblKey_Number1" + id).text();
    var Style = 0;
    var Buyer = 0;
    var Process = $("#HProcess" + id).val();
    var Import = $("#Import" + id).val();
    var Units = 0;
    var JProcess = $("#lbl1" + id).text();
    var Premises = $("#HPremises").val();

    var Fabric = $("#HFabric" + id).val();
    var Print = $("#HPrint" + id).val();
    var Color = $("#HColour" + id).val();
    var Quality = $("#HQuality" + id).val();

    var JDateFrom = $("#HFromDate").val();
    var JDateTo = $("#HToDate").val();
    var Jtype = $("#HType").val();
    var JRadioBtn_Dates = "1";
    var JStatus = $("#HShipped").val();

    var StrTable = "";
    var SubTable = "";
    var RowNo = 0;
    var id = 1;
    var TableRowHeight = 20;
    var TotBaleQty = 0;
    var PageTop = 100;





    StrTable += '<tr>';
    StrTable += '<td colspan="4"> <img src="../../../test/images/Row_Delete.png" alt="de" style="width:20px;height:20px;float:right;margin-top: -11px;margin-right: -7px;" onclick="CloseBalePOpup()">';
    StrTable += '</td></tr>';

    StrTable += '<tr id="TR' + id + '" class="Trcl">';
    StrTable += '<td  style="width:35px; font-weight:bold;Font-size:12px">SrNo. </td>';
    StrTable += '<td  style="width:35px;font-weight:bold;Font-size:12px">GRN No</td>';
    StrTable += '<td  style="width:35px;font-weight:bold;Font-size:12px;text-align:right;">Bale No</td>';
    StrTable += '<td  style="width:35px;font-weight:bold;Font-size:12px;text-align:right;padding-right: 15px !important;">Bale Qty </td>';
    StrTable += '</tr>';

    StrTable += '<tr id="TR' + id + '" class="Trcl">';
    StrTable += '<td Colspan="4"><hr/> </td>';


    StrTable += '</tr>';
    var TotBaleQty = 0;
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindBaleDetail",
        contentType: "application/json; charset=utf-8",

        data: {
            Key_Number: JSON.stringify(Key_Number), Buyer: JSON.stringify(Buyer), Style: JSON.stringify(Style), Fabric: JSON.stringify(Fabric),
            Print: JSON.stringify(Print), Color: JSON.stringify(Color), Quality: JSON.stringify(Quality), Process: JSON.stringify(Process),
            Premises: JSON.stringify(Premises), Type: JSON.stringify(Jtype), ShippedStatus: JSON.stringify(JStatus), DateFrom: JSON.stringify(JDateFrom),
            DateTo: JSON.stringify(JDateTo), PType: JSON.stringify(JRadioBtn_Dates)
        },

        dataType: "json",
        async: false,
        success: function (response) {
            $.each(response.d, function () {
                StrTable += '<tr id="TR' + id + '" class="Trcl">';
                StrTable += '<td  style="width:35px"><label id="LblSRNo' + id + '">' + id + '</label> </td>';
                StrTable += '<td  style="width:35px"><label id="LblGRnNo' + id + '">' + this.GRN_No + '</label> </td>';
                StrTable += '<td  style="width:35px;text-align:right;"><label id="LblBaleNo' + id + '">' + this.Bale_No + '</label> </td>';
                StrTable += '<td  style="width:50px;text-align:right;"><label id="LblGRnNo' + id + '" style="padding-right: 15px;">' + this.Act_LeftOver + '</label> </td>';
                StrTable += '</tr>';
                id++;
                TableRowHeight += 20;
                TotBaleQty += parseFloat(this.Act_LeftOver);
            });
        }
    });

    StrTable += '<tr id="TR' + id + '" class="Trcl">';
    StrTable += '<td Colspan="4"><hr/> </td>';
    StrTable += '</tr>';
    StrTable += '<tr id="TR' + id + '" class="Trcl">';
    StrTable += '<td  style="width:35px"><label id="LblSRNoTot' + id + '"></label> </td>';
    StrTable += '<td  style="width:35px"><label id="LblGRnNoTot' + id + '"> Total </label> </td>';
    StrTable += '<td  style="width:35px"> </td>';
    StrTable += '<td  style="width:50px;text-align:right;"><label id="LblGRnNoTot' + id + '" style="padding-right: 15px;">' + TotBaleQty + '</label> </td>';
    StrTable += '</tr>';


    if (TableRowHeight >= 400)
        PageTop = 20;
    $("#TblBaleDetail").append(StrTable);
    var o = {
        left: 350,
        top: e.pageY,
    };

    $("#DvTableBale").height(TableRowHeight);
    if (TableRowHeight >= 400)
        TableRowHeight += 100;
    else
        TableRowHeight += 200;

    $("#DivBaleDetail").height(TableRowHeight).css('display', 'block').offset(o);
}
function CloseBalePOpup() {
    $("#DivBaleDetail").css('display', 'none');
}

function OpenLink(id) {
    var Key_Number = $("#lblKey_Number1" + id).text();
    var Style = $("#Styleid" + id).val();
    var Fabid = $("#HFabric" + id).val();
    var Print = $("#HPrint" + id).val();
    var Color = $("#HColour" + id).val();
    var Quality = $("#HQuality" + id).val();
    var Process = $("#HProcess" + id).val();
    var Import = $("#Import" + id).val();
    var Units = $("#UNITS" + id).val();
    //var AccType = $("#lblKey_Number1" + id).text();



    var url = "";
    url = "../../../TandAapproval/ProcessFabricLaser.aspx?Style=" + Style + "&Key_Number=" + Key_Number + "&Fab_ID=" + Fabid + "&PrintID=" + Print
        + "&ColorID=" + Color + "&QualityID=" + Quality + "&MType=F&Size=0&AccType=0&Filter=&Process=" + Process + "&Import=" + Import + "&Units=" + Units + "";
    window.open(url, 'popup_windowLedger', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
}


function UploadDocument(AccId,TypeID,SizeID,ColourId,Process) {

   // var Key_Number = $("#lblKey_Number1" + id).text();
    var url = "";
    
    url = "../../UploadDocument/UploadDocNew.aspx?MatType=A&MID=" + AccId + "&AccType=" + TypeID + "&Size=" + SizeID + "&ColorID=" + ColourId + "&Process=" + Process + "";
    window.open(url, 'popupnew"', 'width=650,height=400,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
}