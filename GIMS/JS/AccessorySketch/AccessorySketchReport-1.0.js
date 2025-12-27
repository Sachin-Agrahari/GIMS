$(document).ready(function () {
    $("#SelectAll").click(function () {

        var rowCount = $("#ViewSaktch > tbody > tr > td").length
        var SelectAll = $(this).val();
        if (SelectAll.trim() == "Select All") {
            $("#SelectAll").val('Unselect All')
            for (var j = 1; j <= rowCount; j++) {
                var CurrRow = j + 0;
                $("#chk" + CurrRow).attr('checked', true);
            }
        } else {
            $("#SelectAll").val('Select All')
            for (var j = 1; j <= rowCount; j++) {
                var CurrRow = j + 0;
                $("#chk" + CurrRow).attr('checked', false);
            }
        }
        var checkbox = $('[name="checked"]:checked').length
        $("#CheckBox").val(checkbox);


    })
    $("#BtnView").click(function () {

        var checkbox = $('[name="checked"]:checked').length
        if (checkbox == 0) {
            alert("Please Select Any One")
            return
        }

        var JPremises = $("#HPremises").val()
        var JShippedStatus = $("#HShippedStatus").val()
        var JType = $("#HType").val()
        var JDateFrom = $("#HDateFrom").val()
        var JDateTo = $("#HDateTo").val()
        var JPType = $("#PType").val()
        var JIndex = $("#Index").val()
        var FilterRow = "";
        var rowCount = $("#ViewSaktch > tbody > tr > td").length
        for (var j = 1; j <= rowCount; j++) {
            var CurrRow = j + 0;
            var check = $("#chk" + CurrRow + "").prop('checked') == true;
            if (check == true) {
                var RowID = $("#HARowId" + CurrRow + "").val();
                FilterRow += RowID + ',';
                $("#FilterRowID").val('');
                $("#FilterRowID").val(FilterRow);

            }

        }
        var FilterRowrr = $("#FilterRowID").val();
     
            var url = "/TandAapproval/Popup/AccessorySketchPopUp_View.aspx?Buyer=0&Style=0&Key_Number=0&AccId=0&TypeId=0&SizeID=0&ColourId=0&Shipped=" + JShippedStatus + "&Type=" + JType + "&Premises=" + JPremises + "&DateFrom=" + JDateFrom + "&DateTo=" + JDateTo + "&PType=" + JPType + "&Process=''&Index=" + JIndex + "&FilterID=" + FilterRowrr + "&F_Qty=0&F_Date=0";
        window.open(url, 'popup_view', 'width=1000,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');


    })
})

function onloadJSmethod(Premises, DateFrom, DateTo, Type, ShippedStatus, Buyer, Style, Key_Number, AccId, TypeId, ColourId, SizeId, PType, Process, Index, FilterID, F_Qty, F_Date, LoginName) {
    $("#HLoginName").val(LoginName)
    $("#HPremises").val(Premises)
    $("#HShippedStatus").val(ShippedStatus)
    $("#HType").val(Type)
    $("#HDateFrom").val(DateFrom)
    $("#HDateTo").val(DateTo)
    $("#PType").val(PType)
    $("#Index").val(Index)

    AccSketchPopUpView(Buyer, Style, Key_Number, AccId, TypeId, SizeId, ColourId, ShippedStatus, Type, Premises, DateFrom, DateTo, PType, Process, Index, F_Qty, F_Date)
}
function AccSketchPopUpView(JBuyer, JStyle, JKey_Number, JAccId, JTypeId, JSizeId, JColourId, JShippedStatus, JType, JPremises, JDateFrom, JDateTo, JPType, JProcess, JIndex, JF_Qty, JF_Date) {
    var StrTablell = "";
    $.ajax(
    {
        type: "GET",
        url: "AccessorySketchPopup_New.aspx/BindMainTable",
        contentType: "application/json; charset=utf-8",
        data: {
            Buyer: JSON.stringify(JBuyer), Style: JSON.stringify(JStyle), Key_Number: JSON.stringify(JKey_Number), AccId: JSON.stringify(JAccId)
            , TypeId: JSON.stringify(JTypeId), SizeId: JSON.stringify(JSizeId), ColourId: JSON.stringify(JColourId), ShippedStatus: JSON.stringify(JShippedStatus)
            , Type: JSON.stringify(JType), Premises: JSON.stringify(JPremises), DateFrom: JSON.stringify(JDateFrom), DateTo: JSON.stringify(JDateTo)
            , PType: JSON.stringify(JPType), Process: JSON.stringify(JProcess), Index: JSON.stringify(JIndex), F_Qty: JSON.stringify(JF_Qty)
            , F_Date: JSON.stringify(JF_Date)
        },
        dataType: "json",
        async: false,
        success: function (response) {
            var id = 0;
            var code = "";
            var Astr = "";
            var tabletr = "";
            var tbleid = 4;
            var Image = "";
            var UploadIMG = "";
            $.each(response.d, function () {


                id++;


                var ImageID = this.ImgID;
                if (ImageID != 0) {
                    Image = '<img style="width:160px;height:140px;border: 0px;cursor:pointer;" onclick="ImgClick(this,event,' + id + ')" src="../../Test/ImageHander.ashx?ImgID=' + this.ImgID + '" />';
                } else {
                    Image = '<img id="IMGRight' + id + '" style="width:30px;height:30px;border: 0px;display:none" src="/images/Right.jpg" /><label id="lblupload' + id + '" class="custom-file-upload"><input onchange="Upload(' + id + ')" id="fileupload' + id + '" type="file"/><i class="fa fa-cloud-upload"></i> Image Upload</label>'
                }

                Astr += '<td><table style="width: 200px;height: 276px;border: 1px solid #0489B1;border-collapse: collapse;"><tr><td colspan="2" align="center">';
                Astr += '<input type="checkbox" onclick="checkBoxClick(' + id + ')" name="checked" id="chk' + id + '" style="float:left" />';
                Astr += '<label id="lblProcess' + id + '" style="font-family: Raavi; font-size: small;font-weight: bold;" >' + this.Process + '</label>';
                Astr += '<label id="lblFileIndex' + id + '" style="font-family: Raavi; font-size: small;font-weight: bold;float:right" >' + this.Fileidex + '</label>';
                Astr += '<input type="hidden" id="HAccess' + id + '" value=' + this.Accessory + ' />';
                Astr += '<input type="hidden" id="HTYpe' + id + '" value="' + this.Type + '" /><input type="hidden" id="HSize' + id + '" value="' + this.Size + '" />';
                Astr += '<input type="hidden" id="HAColour' + id + '" value="' + this.Colour + '" />';
                Astr += '<input type="hidden" id="HARowId' + id + '" value="' + this.RowId + '" /><input type="hidden" id="HAimport' + id + '" value="' + this.import + '" />';
                Astr += '</td></tr>';
                Astr += '<tr><td colspan="2" style="width:160px;height:141px;" align="center">' + Image + '</td></tr>';
                Astr += '<tr><td colspan="2" class="tdAcc"><div id="divItem" style="line-height: 12px;margin-left: 4px;" >' + this.Material + '</div></td></tr>';
                Astr += '<tr><td class="tdAcc"><label style="margin-left: 4px;"> Last shipped Date : </label></td><td>';
                Astr += '<label class="tdAcc" id="lblLastshippedDate' + id + '">' + this.LastShippedDt + '</label></td></tr>';
                Astr += '<tr><td class="tdAcc"><label style="margin-left: 4px;">Qty :</label></td><td>';
                Astr += '<label class="tdAcc" id="lblQty' + id + '">' + this.Act_LeftOver + '</label></td></tr></table></td>';

                if (id % tbleid == 0 && id != "0") {
                    tabletr += "<tr>" + Astr + "</tr>";
                    Astr = "";
                }

            });
            if (Astr != "") {
                tabletr += "<tr>" + Astr + "</tr>";
            }
            $("#ViewSaktch").append('<tbody>' + tabletr + '</tbody>');
        },

        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });

}
function Upload(id) {

    var fileUpload = $("#fileupload" + id).get(0);
    var files = fileUpload.files;
    var test = new FormData();
    test.append(files[0].name, files[0]);

    var Accessory = $("#HAccess" + id).val();
    var AccType = $("#HTYpe" + id).val();
    var AccSize = $("#HSize" + id).val();
    var AccColour = $("#HAColour" + id).val();
    var AccRowId = $("#HARowId" + id).val();
    var AccProcess = $("#lblProcess" + id).text();
    var Import = $("#HAimport" + id).val();
    var HLoginName = $("#HLoginName").text();

    $.ajax({
        url: "/ExportOrder/Report/StockReport/ImageSaveHandler.ashx?Accessory=" + Accessory + "&AccType=" + AccType + "&AccSize=" + AccSize + "&AccColour=" + AccColour + "&AccRowId=" + AccRowId + "&HLoginName=" + HLoginName + "&AccProcess=" + AccProcess + "&Import=" + Import + "",
        type: "POST",
        contentType: false,
        processData: false,
        data: test,
        success: function (result) {
            if (result == "1") {
                $("#lblupload" + id).hide();
                $("#IMGRight" + id).show();
            }
        },
        error: function (err) {
            alert(err.statusText);
        }
    });

}
function checkBoxClick(id) {


    var rowCount = $("#ViewSaktch > tbody > tr > td").length

    for (var j = 1; j <= rowCount; j++) {
        var CurrRow = j + 0;
        var check = $("#chk" + CurrRow + "").prop('checked') == true;
        if (check == false) {
            $("#SelectAll").val('Select All');
        }
    }
    var checkbox = $('[name="checked"]:checked').length
    var checkboxx = $("#CheckBox").val();
    if (checkboxx == checkbox) {
        $("#SelectAll").val('Unselect All');
    }


}
function ImgClick(Ctrl, e, id) {

    // var id = idd + 1;
    var MainID = id;
    $("#DivShowDetailToolTip").empty();
    var Accessory = $("#HAccess" + id).val();
    var AccType = $("#HTYpe" + id).val();
    var AccSize = $("#HSize" + id).val();
    var AccColour = $("#HAColour" + id).val();
    var AccRowId = $("#HARowId" + id).val();
    var AccProcess = $("#lblProcess" + id).text();
    var Import = $("#HAimport" + id).val();
    var JPremises = $("#HPremises").val()
    var JShippedStatus = $("#HShippedStatus").val()
    var JType = $("#HType").val()
    var JDateFrom = $("#HDateFrom").val()
    var JDateTo = $("#HDateTo").val()
    var JPType = $("#PType").val()
    var JIndex = $("#Index").val()
    var StrTable = "";
    var SubTable = "";
    var RowNo = 0;

    $.ajax(
    {
        type: "GET",
        url: "AccessorySketchPopup_New.aspx/BindStock_tooltip1",
        contentType: "application/json; charset=utf-8",
        data: {
            Buyer: JSON.stringify(0), Style: JSON.stringify(0), Key_Number: JSON.stringify(0), AccId: JSON.stringify(Accessory)
            , TypeId: JSON.stringify(AccType), SizeId: JSON.stringify(AccSize), ColourId: JSON.stringify(AccColour), ShippedStatus: JSON.stringify(JShippedStatus)
            , Type: JSON.stringify(JType), Premises: JSON.stringify(JPremises), DateFrom: JSON.stringify(JDateFrom), DateTo: JSON.stringify(JDateTo)
            , PType: JSON.stringify(JPType), Process: JSON.stringify(AccProcess)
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
            str += '<tr class="Trheader1"><td style="width:90px;height:30px"></td><td><table Style="margin-left: 27px;"><tbody><tr><td class="tddesignH" style="width:88px;">Style#</td><td class="tddesignH" style="width:114px">Key#</td><td class="tddesignH" style="width:100px">Premises </td><td class="tddesignH" style="width:80px">Rack/Bin#</td><td class="tddesignH" style="width:55px;text-align: right;">GSM</td><td class="tddesignH" style="width:65px;text-align: right;">Qty</td><td class="tddesignH" style="width:40px;text-align: right;"></td></tr></tbody></table></td></tr>';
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
                if (img != this.ImgID) {
                    if (ii != 0) {
                        str += '</table></td></tr>';
                    }

                    ii++;
                    if (this.ImgID != 0) {
                        src = '<img class="MousOverImage" id="img1-' + id + '" src="../../../Test/ImageHander.ashx?ImgID=' + this.ImgID + '" style="width:90px;height:70px" onmouseover="Image(' + id + ')" onmouseout="OuteImage(' + id + ')"/>';
                    } else {
                        src = '<img class="MousOverImage" id="img1-' + id + '" src="images/No_Image_Available.png" style="width:75px;height:58px" />';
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
                    str += '<td Class="tddesign" style="width:100px;text-align: center;"><label class="lblKey" id="lblBinNo' + id + '">' + this.RackNo + hyphen + this.BinNo + '</label></td>';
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
            var Int = 210;
            if (position.left > 400) {
                Int = 400;
            }
            var o = {
                left: (position.left > 100 ? position.left - Int : position.left),
                top: position.top
            };
            $("#DivShowDetailToolTip").css('display', 'block').offset(o);
        },
        failure: function (errMsg) {

            $('#errorMessage').text(errMsg);
        }


    });
    e.stopImmediatePropagation();
    e.preventDefault();
}
function CloseDiv() {
    $("#DivShowDetailToolTip").css('display', 'none');
}
function OpenLinkSTYLE(id) {

    var Key_Number = $("#lblKey_Number1" + id).text();
    var url = "";

    url = "../../../TandAapproval/Popup/viewSketchpopup.aspx?KeyNumbers=" + Key_Number + ",&Check=ViewSketch";
    window.open(url, 'popupnew"', 'width=360,height=400,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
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
    var url = "";
    url = "../../../TandAapproval/ProcessFabricLaser.aspx?Style=" + Style + "&Key_Number=" + Key_Number + "&Fab_ID=" + Fabid + "&PrintID="
        + Color + "&ColorID=0&QualityID=0&MType=A&Size=" + Quality + "&AccType=" + Print + "&Filter=&Process=" + Process + "&Import=" + Import + "&Units=" + Units + "";
    window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    $("#DivShowDetailToolTip").css('display', 'none');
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

    var JDateFrom = $("#HDateFrom").val()
    var JDateTo = $("#HDateTo").val()
    var Jtype = $("#HType").val()
    var JRadioBtn_Dates = "1";
    var JStatus = $("#HShippedStatus").val()

    var StrTable = "";
    var SubTable = "";
    var RowNo = 0;
    var id = 1;
    var TableRowHeight = 20;
    var TotBaleQty = 0;
    var PageTop = 100;



    StrTable += '<tr>';
    StrTable += '<td colspan="4"> <img src="../../../test/images/Row_Delete.png" alt="de" style="width:20px;height:20px;float:right;margin-top: -4px;margin-right: -14px;" onclick="CloseBalePOpup()">';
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
        url: "AccessorySketchPopup_New.aspx/BindBaleDetail",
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