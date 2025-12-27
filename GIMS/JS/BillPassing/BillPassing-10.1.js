var URL = "BillPassing.aspx";
var SetWidthtext = "45px"
var SetWidthddl = "55px"
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;
var checkExtraQty = 0;
var Other = "";
var AllTax = "";
var ExtraQtyLock = "";

$(document).ready(function () {

    BindFinacialDetail();

    var id = '#FYdialog';
    //$(document).ajaxStart(function () {
    //    $("#wait").css("display", "block");
    //});
    //$(document).ajaxComplete(function () {
    //    $("#wait").css("display", "none");
    //});
    $("#FYdialog").dialog({
        autoOpen: true,
        modal: true,
        draggable: false,
        resizable: false,
        position: ['center', 'center'],
        closeOnEscape: false,
        //  beforeClose: function (event, ui) { return false; },
        dialogClass: "noclose",
        open: function () {
            $("#BtnSubmit").focus();
        }
    });

    $("#AFinYear").click(function () {
        $("#FYdialog").dialog("open");
    });

    $("#BtnSubmit").click(function () {
        $("#LblFinYearHead").removeAttr('style');

        var DDLFinyear = $('#DDLFinyear').find("option:selected");
        var SelFyYear = DDLFinyear.text();
        $("#HFinYear").val(DDLFinyear.val());

        $("#LblFinYear").text(SelFyYear);

        $("#FYdialog").dialog("close");
    });

    $("#btnnew").click(function () {
        // window.location.href = URL + "?Mattype=" + $("#LblMatType").text();
        RefreshPage();
    });

    BindPermission();
    $("#ddlBillType").val($("#ddlBillType" + " option").filter(function () { return this.text.toUpperCase() == 'STORE' }).val());
    //  setTimeout(function () {

    //BindVendor();
    $('#btnSaveDebitNo').click(function () {
        var Valid = ValidDebitGridValue();
        if (Valid == "1")
            return;

        var DebitNoteGrid = GetDebitGridValue();
        $.ajax({
            type: 'POST',
            url: URL + "/UpdateDebitNoteNo",
            data: "{invoice_nos:" + JSON.stringify(DebitNoteGrid) + "}",

            contentType: 'application/json; charset=utf-8',
            dataType: 'json',
            success: function () {
                $("#DialogDebitNote").dialog("close");
            }
        });

    })

    $('#BttnSave').click(function () {

        var Check = CheckSession();
        var number = Check.replace(/[^0-9]/g, '')
        if (number == 0)
            return;

        var TotAmount = $("#TxtTotalAmount").val();
        var DiscAmount = $("#TxtDiscount").val();

        var FreeToentry = (TotAmount * 50) / 100;
        if (DiscAmount > FreeToentry) {
            alert('Discount can`t be more than 50% of invoice amount')
            return;
        }

        var idDetails = jQuery("#Grid1BillPassing").getDataIDs();

        var txtvalidationInvcNO = $("#txtInvoiceNo").val();
        var txtvalidationPassDate = $("#txtpassdate").val();
        var txtvalidationTotalAmount = $("#TxtTotalAmount").val();
        var txtInvoiceDate = $("#txtInvoicedate").val();

        var TxtCalInvamount = $("#TxtCalInvamount").val();

        var amt = 0;
        for (var i = 0; i < idDetails.length; i++) {
            var irow = i + 1;
            var txtvalidationTTxtPoRate = $("#TxtPoRate" + irow).val();
            if (txtvalidationTTxtPoRate == "" || parseFloat(txtvalidationTTxtPoRate) == "0") {
                alert("Rate can't be blank")
                return false;
            }
            var txtvalidationTTxtInvRate = $("#lblrate" + irow).text();
            if (txtvalidationTTxtInvRate == "" || parseFloat(txtvalidationTTxtInvRate) == "0") {
                alert("Rate can't be blank")
                return false;
            }

            var TxtGRNQty = $("#TxtGRNQty" + irow).val();
            var TxtEmbQty = $("#TxtEmbQty" + irow).val();
            var lblConvRate = $("#TxtPoRate" + irow).val();

            amt = amt + ((TxtEmbQty == 0 ? TxtGRNQty : TxtEmbQty) * lblConvRate);
        }
        $("#TxtImpUSValue").val(amt.toFixed(2));


        $("#TxtImpValue").val((parseFloat($("#TxtExchangeRate").val()) * amt).toFixed(2));

        var Import = $('#Grid1BillPassing').jqGrid('getCell', 1, 'Import');

        if (Import == 2) {
            if (txtvalidationInvcNO.indexOf("{") != -1 || txtvalidationInvcNO.indexOf("}") != -1 || txtvalidationInvcNO.indexOf("(") != -1 ||
                txtvalidationInvcNO.indexOf(")") != -1 || txtvalidationInvcNO.indexOf("[") != -1 || txtvalidationInvcNO.indexOf("]") != -1 ||
                txtvalidationInvcNO.indexOf(" ") != -1 || txtvalidationInvcNO.indexOf(".") != -1
                ) {
                alert("{ } ( ) [ ] . and Space not allow in Invoice No.")
                return false;
            }
            if (txtvalidationInvcNO.length > 16) {
                alert("Invoice No can't be greater then 16 Charactor")
                return false;
            }
        }

        if (txtvalidationInvcNO == "" && txtvalidationPassDate != "") {
            alert("Invoice No can't be blank")
            return false;
        }

        if (txtvalidationInvcNO == "" && txtvalidationPassDate != "") {
            alert("Invoice No can't be blank")
            return false;
        }

        if (TxtCalInvamount == "" || TxtCalInvamount == "0") {
            alert("Invoice Amount can't be 0")
            return false;
        }


        var ddlvendor = $('#ddlvendor').find("option:selected");
        var Selddlvendor = ddlvendor.val();

        if (Selddlvendor == '0') {
            alert("Please Select Vendor to save !");
            return false;
        }
        if (txtInvoiceDate == "") {

            alert("Please input Invoice Date to save !")
            return false;
        }


        var TotAmt = parseFloat($("#TxtTotalAmount").val() == "" ? "0" : $("#TxtTotalAmount").val())
                    + parseFloat($("#TxtSalTax").val() == "" ? "0" : $("#TxtSalTax").val())
                    + parseFloat($("#TxtExcise").val() == "" ? "0" : $("#TxtExcise").val())
                    + parseFloat($("#TxtFreight").val() == "" ? "0" : $("#TxtFreight").val())
                    + parseFloat($("#TxtOther").val() == "" ? "0" : $("#TxtOther").val());

        var DisAmt = parseFloat($("#TxtDiscount").val() == "" ? "0" : $("#TxtDiscount").val());

        var BalAmt = parseFloat(TotAmt) - parseFloat(DisAmt);

        if (parseInt(BalAmt) > parseInt(($("#TxtCalInvamount").val() == "" ? "0" : $("#TxtCalInvamount").val()))) {
            alert('Invoice Amount Not Match  !')
            return false;
        }

        var Others = $('#lblOther').text();
        var Allwtax = 35;// $('#lblStax').text();

        // debugger;
        var UnTaxesableAmount = parseFloat(($("#TxtOther").val() == "" ? "0" : $("#TxtOther").val())) + parseFloat($("#TxtFreight").val() == "" ? "0" : $("#TxtFreight").val()); +parseFloat((TxtDebit.Text == "" ? "0" : TxtDebit.Text));

        var TaxCalmt = parseFloat($("#TxtTotalAmount").val() == "" ? "0" : $("#TxtTotalAmount").val()) + ((parseFloat($("#TxtTotalAmount").val() == "" ? "0" : $("#TxtTotalAmount").val()) * parseFloat(Allwtax)) / 100);//+ parseFloat(Others);

        // if (TaxCalmt < (parseFloat($("#TxtCalInvamount").val() == "" ? "0" : $("#TxtCalInvamount").val()) - UnTaxesableAmount)) {

        if ((BalAmt - parseFloat(($("#TxtOther").val() == "" ? "0" : $("#TxtOther").val()))) > TaxCalmt) {
            alert("Tax Amount can not be greater than 35%  !'")
            return false;
        }

        var txttxtInvoiceNo = $("#txtInvoiceNo").val();
        if (txttxtInvoiceNo != '') {
            var CheckDuplicate = CheckduplicateInvoiceNo();
            var Getnumber = CheckDuplicate.replace(/[^0-9]/g, '')
            if (Getnumber > 0) {
                alert("Duplicate Invoice No.");
                return false;
            }
        }

        if (CheckPODate() == false)
            return;

        // var re = new RegExp(cu.replace(/[\[\]\\.*+?^${}()\/|]/g, "\\$&"), "g");
        //var GetPODate = ChkPODate.replace(/[^0-9]/g, '')
        ////var GetPODate = GetPODate.replace(/[\[\]\\.*+?^${}()\/|]/g, '')
        //if (GetPODate != '0') {
        //    alert("Invoice date can't be less than PO date." + GetPODate);
        //    return false;
        //}

        //if (txttxtInvoiceNo != '') {
        //    var CheckDuplicate = CheckDuplicateInvoiceNoinSameFinancialYear();
        //    var Getnumber = CheckDuplicate.replace(/[^0-9]/g, '')
        //    if (Getnumber == 0)
        //        return false;
        //}

        var idDetails = jQuery("#Grid1BillPassing").getDataIDs();

        for (var i = 0; i < idDetails.length; i++) {
            if ($('#Grid1BillPassing').jqGrid('getCell', idDetails[i], 'ExtraQtyLock') == 'Y')
                ExtraQtyLock = 'Y'
        }

        if (ExtraQtyLock == 'Y') {
            // $("#txtpassdate").val("");
            checkExtraQty = 1;

            if ($("#HPermission").val() == "1" && $("#TxtPendingDebitAmt").val() == "") {
                alert("Please Enter Pending Debit Amount");
                return;
            }
            if ($("#HPermission").val() == "1" && $("#TxtPendingDebitAmt").val() != "") {
                if (parseInt($("#TxtPendingDebitAmt").val() < 100)) {
                    alert("Please Enter Pending Debit Amount");
                    return;
                }
            }

        }


        var TotalAmt = $("#TxtTotalAmount").val();
        //   $("#TxtImpValue").val(TotalAmt);



        // var Invoicedt = toDate($('#txtInvoicedate').val());

        // var chkdt = toDate('01-Jul-2017');

        //var Invoicedt = new Date($('#txtInvoicedate').val());
        //var chkdt = new Date('Jul 01 2017');



        //InvoiceDate
        //AllIds  , MatType: JSON.stringify(MatType)


        var lblhideId = $("#lblhideId").text();
        var MatType = $("#HlblMatType").text();

        $.ajax(
          {
              type: "POST",
              url: URL + "/CheckDate",
              contentType: "application/json; charset=utf-8",
              //data: {
              //    invDate: JSON.stringify($('#txtInvoicedate').val())
              //      , AllIds: JSON.stringify(lblhideId)
              //   , MatType: JSON.stringify(MatType)
              //},
              data: "{invDate:" + JSON.stringify($('#txtInvoicedate').val()) + ",AllIds:" + JSON.stringify(lblhideId) + ",MatType:"
                        + JSON.stringify(MatType) + "}",
              dataType: "json",
              async: false,
              success: function (response) {

                  if (response.d != 0 && response.d != 1) {
                      alert("Invoice date can't be less than PO date." + response.d);
                  }
                  else {
                      if (response.d == 0 || Import == 2) {
                          SaveMaiData();
                      }
                      else {
                          $("#DvDialogGST").dialog({
                              autoOpen: true,
                              modal: true,
                              draggable: false,
                              resizable: false,
                              width: 470,
                              position: ['center', 'center'],
                              title: 'Import Details',
                              //beforeClose: function () {
                              //    var TotalImpAmount = $("#TxtImpTotalAmount").val();
                              //    if (TotalImpAmount <= 0 || TotalImpAmount == '') {
                              //        alert('Please Enter Import GST Detail !');
                              //        return false;
                              //    }

                              //},
                              buttons: {
                                  "Save": function () {
                                      //var TotalImpAmount = $("#TxtImpTotalAmount").val();
                                      //if (TotalImpAmount <= 0 || TotalImpAmount == '') {
                                      //    alert('Please Enter Import GST Detail !');
                                      //    return false;
                                      //}
                                      //else {
                                      SaveMaiData();
                                      SaveBillIGSTDetail();
                                      $(this).dialog("option", "hide", { effect: "explode", duration: 500 }).dialog("close");
                                      // }

                                  },
                                  "Cancel": function () {
                                      $(this).dialog("option", "hide", { effect: "explode", duration: 500 }).dialog("close");

                                  }
                              }
                          }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

                      }

                  }
              },
              failure: function (errMsg) {
                  $('#errorMessage').text(errMsg);
              }
          })


        //if (Import == 2 || Invoicedt >= chkdt) {
        //    SaveMaiData();
        //    return;
        //}





        //setTimeout(function () {
        //    window.location.href = URL + "?Mattype=" + $("#LblMatType").text();
        //}, 1000)
    });

    function toDate(selector) {
        var from;
        if (selector.indexOf('-') == -1)
            from = selector.split(" ");
        else
            from = selector.split("-");

        var mestexto = from[1];
        switch (mestexto) {
            case "Jan": mesnumero = "01";
                break;

            case "Feb": mesnumero = "02";
                break;

            case "Mar": mesnumero = "03";
                break;

            case "Apr": mesnumero = "04";
                break;

            case "May": mesnumero = "05";
                break;

            case "Jun": mesnumero = "06";
                break;

            case "Jul": mesnumero = "07";
                break;

            case "Aug": mesnumero = "08";
                break;

            case "Sep": mesnumero = "09";
                break;

            case "Oct": mesnumero = "10";
                break;

            case "Nov": mesnumero = "11";
                break;

            case "Dic": mesnumero = "12";
                break;

            default: break;

        }
        return new Date(from[2], mesnumero, from[0]);
    }

    //$('#txtpassdate').datepicker({
    //    dateFormat: 'dd-M-yy', maxDate: 0, minDate: 0
    //});

    $('#txtInvoicedate').datepicker({
        dateFormat: 'dd-M-yy',
        maxDate: 0,
    }).datepicker("setDate", "0");

    $('#btntagGrn').click(function () {
        $("#tbl1").hide();
        $("#tbl2").show();
        var Check = CheckSession();
        var number = Check.replace(/[^0-9]/g, '')
        if (number == 0)
            return;


        $("#TxtSearchvalue").val('');
        var ddlvendor = $('#ddlvendor').find("option:selected");
        var Selddlvendor = ddlvendor.val();

        if (Selddlvendor == '0') {
            alert("Please Select Vendor");
            return false;
        }


        OpenModelPopup();

        var MatType = $("#HlblMatType").text();
        var Compcode = $("#HlblCompCode").text();


        BindSearchBoxGrid(MatType, Compcode, '', '', '', Selddlvendor);

        setTimeout(function () {
            checkAllids();
        }, 1000);


        //$("#lblhideId").text('');

    })

    $('input[name="BtnView"]').click(function () {

        $("#lblhideId").text('');

        var CurrDate = $.datepicker.formatDate('dd-M-yy', new Date());
        var idDetails = jQuery("#Grid1SearchBlPass").getDataIDs();

        var AllSelectedid = '';
        var FirstInvNo = '';

        var AllGRNNOS = '';

        var SelRowId = 0;
        var Vendor = 0;
        // debugger;
        for (var i = 0; i <= idDetails.length; i++) {

            //var CurrRow = i + 1;
            var CurrRow = idDetails[i];

            var ch = $('#ckb' + CurrRow).prop('checked');
            if (ch == true) {
                SelRowId = i;

                var Allids = $('#Grid1SearchBlPass').jqGrid("getCell", idDetails[i], 'Allids');
                var GRNNO = $('#Grid1SearchBlPass').jqGrid("getCell", idDetails[i], 'Grn_no');

                AllGRNNOS += GRNNO + ",";
                if (FirstInvNo == '' && $('#Grid1SearchBlPass').jqGrid("getCell", idDetails[i], 'Invoice_no') != "") {
                    FirstInvNo = $('#Grid1SearchBlPass').jqGrid("getCell", idDetails[i], 'Invoice_no');

                }

                if (FirstInvNo != '' && FirstInvNo != $('#Grid1SearchBlPass').jqGrid("getCell", idDetails[i], 'Invoice_no') && $('#Grid1SearchBlPass').jqGrid("getCell", idDetails[i], 'Invoice_no') != '') {
                    alert("Multiple invoice no found please check and try again !");
                    return;
                }

                AllSelectedid = AllSelectedid + "," + Allids;
                $("#lblhideId").text(AllSelectedid)

                Vendor = $('#Grid1SearchBlPass').jqGrid("getCell", idDetails[i], 'Vendor');
            }
        }

        // BindDebitNote();

        $("#HGRNNos").val(AllGRNNOS);
        var CheckPO = CheckPOLOCKStatus();
        var number = CheckPO.replace(/[^0-9]/g, '')
        if ((number == 1 || number == 2) && $("#HPermission").val() == "0")
            return;



        //   alert(AllSelectedid);

        //if (FirstInvNo != '' && AllSelectedid.contains(FirstInvNo)) {
        //    alert("Multiple invoice no found please check and try again !");
        //    return;
        //}
        //var optionSelected = $("#ddlvendor").find("option:selected");
        //var ddlvendor = optionSelected.val();

        var lblhideId = $("#lblhideId").text();
        if (lblhideId != "") {
            //  setTimeout(function () {
            //var idDetails = jQuery("#Grid1SearchBlPass").getDataIDs();
            // var Vendor = $('#Grid1SearchBlPass').jqGrid("getCell", idDetails[1], 'Vendor');

            $("#ddlvendor").val(Vendor).attr("selected", "selected");

            BindGrid(Vendor);

            //  }, 500);
        }

        //   $('#SearchGrid').dialog("close");
        $('#SearchGrid').dialog("option", "hide", { effect: "explode", duration: 1000 }).dialog("close");

        setTimeout(function () {
            BindCurrency(CurrDate, "");
            var idDetails = jQuery("#Grid1BillPassing").getDataIDs();

            if (idDetails.length == 0 && lblhideId != "") {
                var idDetails = jQuery("#Grid1SearchBlPass").getDataIDs();
                var SearchVendor = $('#Grid1SearchBlPass').jqGrid("getCell", idDetails[0], 'Vendor');
                //var url = "/ExportOrder/UpDation/Invoice_Detail/BillPassingReport.aspx?&MatType=" + $("#LblMatType").text() + "&Filtreid=" + $("#lblhideId").text() + "&Vendor=" + $("#ddlvendor").val() + "";
                window.open('/ExportOrder/UpDation/Invoice_Detail/BillPassingReport.aspx?&MatType=' + $("#LblMatType").text() + '&Filtreid=' + $("#lblhideId").text() + '&Vendor=' + SearchVendor + '', 'mywindow', 'width=1200,height=600,scrollbars=1')
            }

            for (var i = 0; i < idDetails.length; i++) {

                var Invoice_no = $('#Grid1BillPassing').jqGrid('getCell', idDetails[i], 'Invoice_no');
                var invoice_dt = $('#Grid1BillPassing').jqGrid('getCell', idDetails[i], 'invoice_dt');
                //  var Vendor = $('#Grid1BillPassing').jqGrid('getCell', idDetails[i], 'Vendor');
                var Import = $('#Grid1BillPassing').jqGrid('getCell', idDetails[i], 'Import');

                $("#txtpassdate").val($('#Grid1BillPassing').jqGrid('getCell', idDetails[i], 'PassDt'))

                var rowNo = i + 1;
                var Currency = $('#LblCurrency' + rowNo).text();
                var lblUom = $('#lblUom' + rowNo).text();  //$('#Grid1BillPassing').jqGrid('getCell', idDetails[i], 'Currency');

                $('#DDLInvUOM' + rowNo).val(lblUom.trim().toUpperCase()).attr("selected", "selected");

                if (Invoice_no != "")
                    $("#txtInvoiceNo").val(Invoice_no);

                if (invoice_dt != "")
                    $('#txtInvoicedate').val(invoice_dt);


                var CheckDate = new Date(Date.parse("01 Jul 2017"));
                var InvoiceDt = new Date(Date.parse(invoice_dt));


                if (Import == 2) {
                    $('.CurrencyName').val('RS').attr("selected", "selected");
                    $('.CurrencyName').attr("disabled", "disabled");
                    $('#lblConvRate' + rowNo).text(1);

                }
                else {
                    $("#DDLCurrencyType" + (i + 1)).val(Currency).attr("selected", "selected");

                    // $("#DDLCurrencyType"+(i+1) + " option[value=" + Currency + "]").prop("selected", true);
                    //$(".CurrencyName option[value=" + Currency + "]").prop("selected", true);

                    // $('.CurrencyName').val(Currency).attr("selected", "selected");                    
                    //if (Currency != "RS") {
                    //    var ConvRate = BindCurrencyConversion(Grn_dt, Curency);
                    //    $("#lblConvRate" + rowNo).text(ConvRate);
                    //}
                    //else
                    //    $('#lblConvRate' + rowNo).text(1);

                }
            }



            var Others = $('#Grid1BillPassing').jqGrid('getCell', idDetails[0], 'Others');
            var Stax = $('#Grid1BillPassing').jqGrid('getCell', idDetails[0], 'Stax');
            Stax = (Stax < 17 ? 20 : Others);
            $('#lblOther').text(Others);
            $('#lblStax').text(Stax);
            //  BindGridRate(i);

            setTimeout(function () {
                RebindEditMode();
                RemoveConUOMValue();
            }, 2200)

        }, 3000);
        $("#ddlvendor").attr("disabled", "disabled");

    });
    $("#TxtSalTax").blur(function () {
        CalInvoiceAmount();
    });
    $("#TxtExcise").blur(function () {
        CalInvoiceAmount();
    });
    $("#TxtFreight").blur(function () {
        CalInvoiceAmount();
    });
    $("#TxtOther").blur(function () {
        CalInvoiceAmount();
    });
    $("#TxtDiscount").blur(function () {
        CalInvoiceAmount();
    });
    $("#TxtDebit").blur(function () {
        CalInvoiceAmount();
    });

    $("#TxtFreightOthers").blur(function () {
        CalInvoiceAmount();
    });

    $("#TxtOther_NT").blur(function () {
        CalInvoiceAmount();
    });
    $("#TxtRoundOff").blur(function () {

        var RoundOff = $("#TxtRoundOff").val() == "" ? "0" : $("#TxtRoundOff").val();

        if (parseFloat(RoundOff) > 1 || parseFloat(RoundOff) < -1) {
            alert("Round value not be less than -1 and greater than 1");
            $("#TxtRoundOff").val(0);
        }
        else
            CalInvoiceAmount();
    });

    $("#DDLTaxType").change(function () {
        CalInvoiceAmount();
    });

    $("#BtnSearchCriteria").click(function () {
        var MatType = $("#HlblMatType").text();
        var Compcode = $("#HlblCompCode").text();

        var Check = CheckSession();
        var number = Check.replace(/[^0-9]/g, '')
        if (number == 0)
            return;

        var RBSearchCriteria = $("input:radio[name ='RBSearchCriteria']:checked").val();

        var TxtInvoic = $("#TxtSearchvalue").val();

        if (RBSearchCriteria == 1) {

            BindSearchBoxGrid(MatType, Compcode, TxtInvoic, '', '', 0);
        }
        if (RBSearchCriteria == 2) {
            BindSearchBoxGrid(MatType, Compcode, '', TxtInvoic, '', 0);
        }
        if (RBSearchCriteria == 3) {
            BindSearchBoxGrid(MatType, Compcode, '', '', TxtInvoic, 0);
        }
        $("#lblhideId").text('');
    });

    $('#btnsearch').click(function () {

        $("input[name=RBSearchCriteria][value=" + 1 + "]").attr('checked', 'checked');

        $("#ddlvendor").val(0).attr("selected", "selected");

        $("#tbl2").hide();
        $("#tbl1").show();

        OpenModelPopup();
        var MatType = $("#HlblMatType").text();
        var Compcode = $("#HlblCompCode").text();


        BindSearchBoxGrid(MatType, Compcode, '', '', '', 0);
        //BindSearchBoxGrid();
        $("#TxtSearchvalue").val("")
        $("#lblhideId").text('');
    });

    $("#dialog").dialog({
        autoOpen: false,
        modal: true,
        draggable: false,
        resizable: false,
        position: ['center', 'center'],
        buttons: {
            "Confirm": function () {
                var currnetId = $("#dialog").data('CurrentId');
                $('#Grid1BillPassing').jqGrid('delRowData', currnetId);
                //  $(this).dialog('option', 'hide', 'explode');
                $(this).dialog("option", "hide", { effect: "explode", duration: 500 }).dialog("close");

                // $("#dialog").dialog("close");
            },
            "Cancel": function () {
                $(this).dialog("option", "hide", { effect: "explode", duration: 500 }).dialog("close");
                //  $("#dialog").dialog("close");

            }
        }
    });


    $("#BtnGridSearchCriteria").click(function () {

        var MatType = $("#HlblMatType").text();
        var Compcode = $("#HlblCompCode").text();

        var optionSelected = $("#ddlvendor").find("option:selected");
        var ddlvendor = optionSelected.val();

        var Check = CheckSession();
        var number = Check.replace(/[^0-9]/g, '')
        if (number == 0)
            return;

        var GridSearchCriteria = $("input:radio[name ='GridSearchCriteria']:checked").val();

        var TxtFiltedValue = $("#TxtGridSearchvalue").val();

        if (GridSearchCriteria == 1) {

            BindSearchBoxGrid(MatType, Compcode, TxtFiltedValue, '', '', ddlvendor);
        }
        if (GridSearchCriteria == 2) {
            BindSearchBoxGrid(MatType, Compcode, '', TxtFiltedValue, '', ddlvendor);
        }
        if (GridSearchCriteria == 3) {
            BindSearchBoxGrid(MatType, Compcode, '', '', TxtFiltedValue, ddlvendor);
        }
        $("#lblhideId").text('');
    });
    // Billabel();

    $("#TxtSearchvalue").keypress(function (e) {
        if (e.which == 13) {
            var MatType = $("#HlblMatType").text();
            var Compcode = $("#HlblCompCode").text();

            var Check = CheckSession();
            var number = Check.replace(/[^0-9]/g, '')
            if (number == 0)
                return;

            var RBSearchCriteria = $("input:radio[name ='RBSearchCriteria']:checked").val();

            var TxtInvoic = $("#TxtSearchvalue").val();

            if (RBSearchCriteria == 1) {

                BindSearchBoxGrid(MatType, Compcode, TxtInvoic, '', '', 0);
            }
            if (RBSearchCriteria == 2) {
                BindSearchBoxGrid(MatType, Compcode, '', TxtInvoic, '', 0);
            }
            if (RBSearchCriteria == 3) {
                BindSearchBoxGrid(MatType, Compcode, '', '', TxtInvoic, 0);
            }
            $("#lblhideId").text('');

        }

    });

    $("#TxtImpAssessable").change(function () {
        ImportCalculation();
    });
    $("#TxtImpFreight").change(function () {
        ImportCalculation();
    });

    $("#TxtImpInsurance").change(function () {
        ImportCalculation();
    });

    $("#TxtImpIGSTPer").change(function () {
        ImportCalculation();
    });

    $('#TxtTCSPer').keyup(function () {
        CalInvoiceAmount();
    });

});
function roundFloat(num, dec) {

    //var decimals = ((num - Math.floor(num)).toFixed(3) * 100).toFixed(1);

    //if (Math.round(decimals, 2) == 100)
    //    return parseInt(num) + 1;
    //else
    //    return parseInt(num) + '.' + (decimals < 10 ? '0' : '') + Math.round(decimals, 2);


    $.ajax(
      {
          type: "GET",
          url: URL + "/Round",
          contentType: "application/json; charset=utf-8",
          data: { Value: JSON.stringify(num), Round: JSON.stringify(dec) },
          dataType: "json",
          async: false,
          success: function (response) {
              num = response.d
          },
          failure: function (errMsg) {
              $('#errorMessage').text(errMsg);
          }
      })
    return num;
}
function OnLoadCallEditMethod(MatType, Compcode, LoginName, CompanyName, softUserName, CDate) {

    var enableDays = ["30-3-2019", "31-3-2019"];
    enableDays.push(CDate);

    function enableAllTheseDays(date) {
        var sdate = $.datepicker.formatDate('d-m-yy', date)
        if ($.inArray(sdate, enableDays) != -1) {
            return [true];
        }
        return [false];
    }

    $('#txtpassdate').datepicker({ dateFormat: 'dd-M-yy', beforeShowDay: enableAllTheseDays });

    $("#HlblMatType").text(MatType);
    $("#HlblCompCode").text(Compcode);

    $("#HlblCompanyName").text(CompanyName);
    $("#HlblLoginName").text(LoginName);
    $("#HsoftUserName").text(softUserName);

    BindVendor(MatType, Compcode);
    BindGSTPer();

    var Check = CheckSession();
    var number = Check.replace(/[^0-9]/g, '')
    if (number == 0)
        return;

    $("#LblMatType").text(MatType);
    if (MatType == "F")
        $("#LblMainHeading").text("FABRIC BILL PASSING");
    else
        $("#LblMainHeading").text("ACCESSORY BILL PASSING");

}
function BindGSTPer() {

    $('.GstPer').find('option').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindGSTPer",
        contentType: "application/json; charset=utf-8",
        data: {},
        dataType: "json",
        async: false,
        success: function (r) {
            $('.GstPer').append(r.d)
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });


}
function BindVendor(MatType, Compcode) {

    MatType = "'" + MatType + "'";
    Compcode = "'" + Compcode + "'";

    $('#ddlvendor').find('option').remove();

    //$.ajax(
    //{
    //    type: "GET",
    //    url: URL + "/BindVendor",
    //    contentType: "application/json; charset=utf-8",
    //    data: {},
    //    dataType: "json",
    //    async: false,
    //    success: function (response) {
    //        $.each(response.d, function () {
    //            $('#ddlvendor').append($("<option></option>").attr("value", this.Id).text(this.Name));
    //        });
    //    },
    //    failure: function (errMsg) {
    //        $('#errorMessage').text(errMsg);
    //    }
    //});

    ///$('#ddlvendor').find('option').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindVendor",
        contentType: "application/json; charset=utf-8",
        data: { CompCode: Compcode, Mtype: MatType },
        dataType: "json",
        async: false,
        success: function (r) {

            $('#ddlvendor').append(r.d)
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });

}
function BindPermission() {
    $('#ddlBillType').find('option').remove();
    $("#tblPassGrn").hide();
    $("#HPermission").val("0");
    $.ajax(
    {
        type: "GET",
        url: URL + "/SetPermission",
        contentType: "application/json; charset=utf-8",
        data: {},
        dataType: "json",
        async: false,
        success: function (response) {
            $.each(response.d, function () {
                if (this.PermisssionName == 'GRN PASS') {
                    $("#tblPassGrn").show();
                    $("#HPermission").val("1");
                }
                else
                    $('#ddlBillType').append($("<option></option>").attr("value", this.PermisssionName).text(this.PermisssionName));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindGrid(ddlvendor) {
    var lblhideId = $("#lblhideId").text();

    $("#txtTaxable1").val(0);
    $("#txtTaxable2").val(0);
    $("#txtTaxable3").val(0);
    $("#txtTaxable4").val(0);
    $("#txtTaxable5").val(0);

    $("#lblAmt1").val(0);
    $("#lblAmt2").val(0);
    $("#lblAmt3").val(0);
    $("#lblAmt4").val(0);
    $("#lblAmt5").val(0);

    var BillTypeSelected = $("#ddlBillType").find("option:selected");
    var SelBillType = BillTypeSelected.val();

    var c_code = $("#HlblCompCode").text();
    var M_type = $("#HlblMatType").text();

    $('#Grid1BillPassing').jqGrid('GridUnload')
    $("#Grid1BillPassing").jqGrid({
        url: URL + "/BindmainGrid",
        mtype: 'POST',
        datatype: 'json',
        // loadonce: true,
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { vendor: ddlvendor, Filtreid: lblhideId, BillType: SelBillType, Compcode: c_code, Mattype: M_type },
        colNames: ['Grn #', 'Item', 'Master PO#', 'Grn Qty', 'Emb Qty', 'UOM', 'Rate <br/>' + '<input type="checkbox" id="ChkRateAll" onclick="checkBox(event)" />',
                    'Conv <br/>UOM' + '<input type="checkbox" id="ChkConvUom" onclick="checkBox(event)" />', 'Conv <br/> Rate', 'Conv <br/> Qty',
                  'Curency <br/>' + '<input type="checkbox" id="ChkCurrencyAll" onclick="checkBox(event)" />', 'Bill.', 'Conv.', 'Rate <br/>(INR)', '', 'Cut & Waste',
                  'Debit', 'FOC', 'Disc.', 'Amount', 'Delete', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '',
                  'HSN <br/>Code', 'SAC<br/> Code', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''],
        colModel: [
                        { name: 'Grn_no', index: 'Grn_no', align: 'left', width: 110 },
                        { name: 'Item', index: 'Item', align: 'left', width: 160 },
                        { name: 'Mst_PO_No', index: 'Mst_PO_No', align: 'left', width: 70 },
                        { name: 'Recvd_qty', index: 'Recvd_qty', align: 'left', width: 70, formatter: TextBoxGRNQty, },
                        { name: 'Emb_Qty', index: 'Emb_Qty', align: 'left', width: 75, formatter: TextBoxEmbQty, },
                        { name: 'UOM', index: 'UOM', align: 'center', width: 40 },
                        { name: 'PO_Rate', index: 'PO_Rate', align: 'left', formatter: TextBoxPORate, width: 70 },
                        { name: 'Inv_UOM', index: 'Inv_UOM', align: 'left', formatter: DDLInvUOM, width: 70 },
                        { name: 'Inv_Rate', index: 'Inv_Rate', align: 'center', formatter: TextBoxinvRate, width: 70 },
                        { name: 'Inv_Qty', index: 'Inv_Qty', align: 'center', formatter: TextBoxinvQty, width: 70 },
                        { name: 'Currency', index: 'Currency', align: 'center', formatter: DDLCurrencyType, width: 80 },
                        { name: 'billable', index: 'billable', align: 'center', formatter: BillableCheckbox, width: 30 },
                        { name: 'ConvRate', index: 'ConvRate', align: 'right', width: 30, formatter: lblConvRate },
                        { name: 'rate', index: 'rate', align: 'right', width: 40, formatter: lblrate },
                        { name: 'OldRate', jsonmap: "rate", index: 'OldRate', width: 40, align: 'right', editable: false, hidden: true },
                        { name: 'CutWaste', index: 'CutWaste', align: 'right', width: 90, hidden: true, formatter: lblCutWaste },
                        { name: 'D_Qty', index: 'D_Qty', align: 'right', width: 60, hidden: true, formatter: lblD_Qty },
                        { name: 'FOC_Qty', index: 'FOC_Qty', align: 'right', width: 50, hidden: true, formatter: lblFOC_Qty },
                        { name: 'ItemDiscount', index: 'ItemDiscount', align: 'right', width: 40 },
                        { name: 'Amount', index: 'Amount', align: 'right', formatter: lblamount, width: 80 },
                        { name: 'Delete', index: 'Delete', align: 'left', formatter: btndelete, width: 0, hidden: true },
                        { name: 'ExtraQtyLock', index: 'ExtraQtyLock', align: 'left', width: 0, hidden: true },
                        { name: 'Allids', index: 'Allids', align: 'left', width: 1, hidden: true },
                        { name: 'Grn_dt', index: 'Grn_dt', align: 'left', hidden: true, width: 0 },
                        { name: 'Invoice_no', index: 'Invoice_no', align: 'left', hidden: true, width: 0 },
                        { name: 'invoice_dt', index: 'invoice_dt', align: 'left', hidden: true, width: 0 },
                        { name: 'Vendor', index: 'Vendor', align: 'left', hidden: true, width: 0 },
                        { name: 'Others', index: 'Others', align: 'left', hidden: true, width: 0 },
                        { name: 'Stax', index: 'Stax', align: 'left', hidden: true, width: 0 },
                        { name: 'MaxRate', index: 'MaxRate', align: 'left', hidden: true, width: 0 },
                        { name: 'Import', index: 'Import', align: 'left', hidden: true, width: 0 },
                        { name: 'PassDt', index: 'PassDt', align: 'left', hidden: true, width: 0 },
                        { name: 'StoreAmount', index: 'StoreAmount', align: 'left', hidden: true, },
                        { name: 'GrnHeadId', index: 'GrnHeadId', align: 'left', hidden: true, },
                        { name: 'Dn_Amt', index: 'Dn_Amt', align: 'left', hidden: true, },
                        { name: 'inv_amt', index: 'inv_amt', align: 'left', hidden: true, },
                        { name: 'HSN_CODE', index: 'HSN_CODE', align: 'right', formatter: TextBoxHSN_CODE, width: 60 },
                        { name: 'SAC_CODE', index: 'SAC_CODE', align: 'right', formatter: TextBoxSAC_CODE, width: 60 },
                        { name: 'CGST_Per', index: 'CGST_Per', align: 'left', hidden: true, },
                        { name: 'CGST_VAlue', index: 'CGST_VAlue', align: 'left', hidden: true, },
                        { name: 'SGST_Per', index: 'SGST_Per', align: 'left', hidden: true, },
                        { name: 'SGST_VAlue', index: 'SGST_VAlue', align: 'left', hidden: true, },
                        { name: 'IGST_Per', index: 'IGST_Per', align: 'left', hidden: true, },
                        { name: 'IGST_VAlue', index: 'IGST_VAlue', align: 'left', hidden: true, },
                        { name: 'Other', index: 'Other', align: 'left', hidden: true, },
                        { name: 'Others_NT', index: 'Others_NT', align: 'left', hidden: true, },
                        { name: 'Round_Off', index: 'Round_Off', align: 'left', hidden: true, },


                        { name: 'IMP_Assessable_Value', index: 'IMP_Assessable_Value', align: 'left', hidden: true, },
                        { name: 'Imp_Freight', index: 'Imp_Freight', align: 'left', hidden: true, },
                        { name: 'IMP_Insurance', index: 'IMP_Insurance', align: 'left', hidden: true, },
                        { name: 'IMP_Others', index: 'IMP_Others', align: 'left', hidden: true, },
                        { name: 'IMP_IGST_per', index: 'IMP_IGST_per', align: 'left', hidden: true, },
                        { name: 'IMP_IGST_Value', index: 'IMP_IGST_Value', align: 'left', hidden: true, },
                        { name: 'IMP_Total_Amount', index: 'IMP_Total_Amount', align: 'left', hidden: true, },
                        { name: 'BackDt', index: 'BackDt', align: 'left', hidden: true, },
                        { name: 'Other_GST_Per', index: 'Other_GST_Per', align: 'left', hidden: true, },
                        { name: 'Compcode', index: 'Compcode', align: 'left', hidden: true, },
                        { name: 'TCS_Per', index: 'TCS_Per', align: 'left', hidden: true, },
                        { name: 'TCS_Value', index: 'TCS_Value', align: 'left', hidden: true, },

        ],
        pager: '#pagingGrid',
        viewrecords: true,
        height: 250,
        width: 1000,
        rowNum: 1000,
        cellEdit: true,
        cellsubmit: 'clientArray',
        editurl: 'clientArray',
        edittext: 'Edit',
        sortorder: 'desc',
        viewrecords: true,
        multiSearch: true,
        cmTemplate: { sortable: false },
        gridview: true,
        loadComplete: function () {
            var GrnHeadId = $('#Grid1BillPassing').jqGrid('getCell', 1, 'GrnHeadId');
            var Dn_Amt = $('#Grid1BillPassing').jqGrid('getCell', 1, 'Dn_Amt');
            var inv_amt = $('#Grid1BillPassing').jqGrid('getCell', 1, 'inv_amt');
            $("#TxtDebit").val(Dn_Amt);
            $("#TxtCalInvamount").val(inv_amt);

            if (GrnHeadId != "" && GrnHeadId != "0")
                GetTaxDetail(GrnHeadId);

            var idDetails = jQuery("#Grid1BillPassing").getDataIDs();

            var MaxCPer = 0;
            var MaxSPer = 0;
            var MaxIPer = 0;
            var Grn_nos = "";
            var TCS_Value = 0;
            for (var i = 0; i < idDetails.length; i++) {

                if (Grn_nos.indexOf($('#Grid1BillPassing').jqGrid('getCell', idDetails[i], 'Grn_no')) == -1)
                    Grn_nos = Grn_nos + "," + $('#Grid1BillPassing').jqGrid('getCell', idDetails[i], 'Grn_no');

                MaxIPer = $('#Grid1BillPassing').jqGrid('getCell', idDetails[i], 'Other_GST_Per');
                $('#DDLTaxType').val(MaxIPer).attr("selected", "selected");

                var CGST_Per = $('#Grid1BillPassing').jqGrid('getCell', idDetails[i], 'CGST_Per');
                var SGST_Per = $('#Grid1BillPassing').jqGrid('getCell', idDetails[i], 'SGST_Per');
                var IGST_Per = $('#Grid1BillPassing').jqGrid('getCell', idDetails[i], 'IGST_Per');

                var ExchangeRate = $('#lblConvRate' + (i + 1)).text();

                $("#TxtExchangeRate").val(ExchangeRate)

                //if (parseFloat(MaxCPer) < parseFloat(CGST_Per))
                //    MaxCPer = CGST_Per;

                //if (parseFloat(MaxSPer) < parseFloat(SGST_Per))
                //    MaxSPer = SGST_Per;

                //if (parseFloat(MaxIPer) < parseFloat(IGST_Per))
                //    MaxIPer = IGST_Per;

                var OtherFreight = ($('#Grid1BillPassing').jqGrid('getCell', idDetails[i], 'Others') == "" ? "0" : $('#Grid1BillPassing').jqGrid('getCell', idDetails[i], 'Others'));
                var Others_NTFreight = ($('#Grid1BillPassing').jqGrid('getCell', idDetails[i], 'Others_NT') == "" ? "0" : $('#Grid1BillPassing').jqGrid('getCell', idDetails[i], 'Others_NT'));

                $("#TxtFreightOthers").val(OtherFreight);

                //var CFreightvalue = (parseFloat(OtherFreight) * parseFloat(MaxCPer)) / 100;
                //$("#TxtFreightOthersCGST").val(CFreightvalue);
                //var SFreightvalue = (parseFloat(OtherFreight) * parseFloat(MaxSPer)) / 100;
                //$("#TxtFreightOthersSGST").val(SFreightvalue);
                //var IFreightvalue = (parseFloat(OtherFreight) * parseFloat(MaxIPer)) / 100;
                //$("#TxtFreightOthersIGST").val(IFreightvalue);

                $("#TxtOther_NT").val(Others_NTFreight);

                var Round_Off = ($('#Grid1BillPassing').jqGrid('getCell', idDetails[i], 'Round_Off') == "" ? "0" : $('#Grid1BillPassing').jqGrid('getCell', idDetails[i], 'Round_Off'));
                $("#TxtRoundOff").val(Round_Off);

                var IMP_Assessable_Value = ($('#Grid1BillPassing').jqGrid('getCell', idDetails[i], 'IMP_Assessable_Value') == "" ? "0" : $('#Grid1BillPassing').jqGrid('getCell', idDetails[i], 'IMP_Assessable_Value'));
                var Imp_Freight = ($('#Grid1BillPassing').jqGrid('getCell', idDetails[i], 'Imp_Freight') == "" ? "0" : $('#Grid1BillPassing').jqGrid('getCell', idDetails[i], 'Imp_Freight'));
                var IMP_Insurance = ($('#Grid1BillPassing').jqGrid('getCell', idDetails[i], 'IMP_Insurance') == "" ? "0" : $('#Grid1BillPassing').jqGrid('getCell', idDetails[i], 'IMP_Insurance'));
                var IMP_Others = ($('#Grid1BillPassing').jqGrid('getCell', idDetails[i], 'IMP_Others') == "" ? "0" : $('#Grid1BillPassing').jqGrid('getCell', idDetails[i], 'IMP_Others'));

                var IMP_IGST_per = ($('#Grid1BillPassing').jqGrid('getCell', idDetails[i], 'IMP_IGST_per') == "" ? "0" : $('#Grid1BillPassing').jqGrid('getCell', idDetails[i], 'IMP_IGST_per'));
                var IMP_IGST_Value = ($('#Grid1BillPassing').jqGrid('getCell', idDetails[i], 'IMP_IGST_Value') == "" ? "0" : $('#Grid1BillPassing').jqGrid('getCell', idDetails[i], 'IMP_IGST_Value'));

                var IMP_Total_Amount = ($('#Grid1BillPassing').jqGrid('getCell', idDetails[i], 'IMP_Total_Amount') == "" ? "0" : $('#Grid1BillPassing').jqGrid('getCell', idDetails[i], 'IMP_Total_Amount'));


                $("#TxtImpAssessable").val(IMP_Assessable_Value);
                $("#TxtImpFreight").val(Imp_Freight);
                $("#TxtImpInsurance").val(IMP_Insurance);
                $("#TxtImpOther").val(IMP_Others);

                var TCS_Per = ($('#Grid1BillPassing').jqGrid('getCell', idDetails[i], 'TCS_Per') == "" ? "0" : $('#Grid1BillPassing').jqGrid('getCell', idDetails[i], 'TCS_Per'));
                TCS_Value += parseFloat($('#Grid1BillPassing').jqGrid('getCell', idDetails[i], 'TCS_Value') == "" ? "0" : $('#Grid1BillPassing').jqGrid('getCell', idDetails[i], 'TCS_Value'));

                $("#TxtTCSPer").val(TCS_Per);


                //$("#TxtImpIGSTPer").val(IMP_IGST_per);
                //$("#TxtImpIGSTAmount").val(IMP_IGST_Value);
                //$("#TxtImpTotalAmount").val(IMP_Total_Amount);

            }
            $("#TxtTCSValue").val(TCS_Value.toFixed(2));

            $("#LblMaxCGSTPer").text(MaxCPer);
            $("#LblMaxSGSTPer").text(MaxSPer);
            $("#LblMaxIGSTPer").text(MaxIPer);

            var GRN_NO = $('#Grid1BillPassing').jqGrid('getCell', 1, 'Grn_no');
            var InvoiceNo = $("#txtInvoiceNo").val();
            GetGridTotalAmount();
            $.ajax({
                type: "GET",
                url: URL + "/GetGRN_IGSTDetail",
                contentType: "application/json; charset=utf-8",
                data: { GRN_NO: JSON.stringify(Grn_nos), Compcode: JSON.stringify(c_code), InvoiceNo: JSON.stringify(InvoiceNo), MatType: JSON.stringify(M_type) },
                dataType: "json",
                async: false,
                success: function (response) {

                    if (response.d.length > 0) {
                        var index = 1;
                        var All_Grnno;
                        $.each(response.d, function () {

                            var i = 0;
                            All_Grnno = this.All_Grnno.split(",");
                            $("#ddlGrnNo-" + index).find('option').remove();
                            while (i < All_Grnno.length) {
                                var GRN_Compcode = All_Grnno[i].split("*");
                                if (GRN_Compcode[0] == this.Grn_no)
                                    $("#ddlGrnNo-" + index).append($("<option selected='true'></option>").attr("value", GRN_Compcode[1]).text(GRN_Compcode[0]));
                                else
                                    $("#ddlGrnNo-" + index).append($("<option></option>").attr("value", GRN_Compcode[1]).text(GRN_Compcode[0]));
                                i++;
                            }



                            $("#txtTaxable" + index).val(this.TaxableValue);
                            $("#ddlGstper" + index + ' option[value="' + this.IGST_per + '"]').prop("selected", true);
                            $("#lblAmt" + index).val(this.IGST_Amount);
                            index++;
                        });

                        while (index <= 5) {
                            var i = 0;
                            $("#ddlGrnNo-" + index).find('option').remove();
                            while (i < All_Grnno.length) {
                                var GRN_Compcode = All_Grnno[i].split("*");
                                $("#ddlGrnNo-" + index).append($("<option></option>").attr("value", GRN_Compcode[1]).text(GRN_Compcode[0]));
                                i++;
                            }

                            index++;
                        }

                        TotalIGSTAmount();
                    }

                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });


            //var TotCGST_VAlue = 0;
            //var TotSGST_VAlue = 0;
            //var TotIGST_VAlue = 0;
            //var idDetails = jQuery("#Grid1BillPassing").getDataIDs();

            //for (var i = 0; i < idDetails.length; i++) {
            //    var CGST_Per = $('#Grid1BillPassing').jqGrid('getCell', idDetails[i], 'CGST_Per');
            //    var SGST_Per = $('#Grid1BillPassing').jqGrid('getCell', idDetails[i], 'SGST_Per');
            //    var IGST_Per = $('#Grid1BillPassing').jqGrid('getCell', idDetails[i], 'IGST_Per');
            //    var CGST_VAlue = $('#Grid1BillPassing').jqGrid('getCell', idDetails[i], 'CGST_VAlue');
            //    var SGST_VAlue = $('#Grid1BillPassing').jqGrid('getCell', idDetails[i], 'SGST_VAlue');
            //    var IGST_VAlue = $('#Grid1BillPassing').jqGrid('getCell', idDetails[i], 'IGST_VAlue');

            //    TotCGST_VAlue += parseFloat(CGST_VAlue);
            //    TotSGST_VAlue += parseFloat(SGST_VAlue);
            //    TotIGST_VAlue += parseFloat(IGST_VAlue);
            //}

            //$("#TXTCGSTvalue").val(TotCGST_VAlue.toFixed(0));
            //$("#TxtSGSTvalue").val(TotSGST_VAlue.toFixed(0));
            //$("#TXtIGSTValue").val(TotIGST_VAlue.toFixed(0));


            //var TotalGST = parseFloat(TotCGST_VAlue) + parseFloat(TotSGST_VAlue) + parseFloat(TotIGST_VAlue);

            //$("#TxtTotalGST").val(TotalGST.toFixed(0));

        },

        jsonReader: {
            page: function (obj) { return 1; },
            total: function (obj) { return 1; },
            records: function (obj) { return obj.d.length; },
            root: function (obj) { return obj.d; },
            repeatitems: false,
        },
        afterEditCell: function (id, name, val, IRow, ICol) {
            saverow = IRow;
            savecol = ICol;

        }
    });
}
function TextBoxHSN_CODE(cellvalue, options, rowObject) {
    return '<input type="text" id="TxtHSN_CODE' + options.rowId + '" value="' + cellvalue + '" onkeypress="return restrictInputWithnegative(this, event, integerOnly);" style="width:' + SetWidthtext
        + ';border-radius: 2px;border: 1px solid #CCC; font-weight: 200;font-size: 12px;  font-family: Calibri;box-shadow: 1px 1px 5px #CCC;text-align:left;" />';
}
function TextBoxSAC_CODE(cellvalue, options, rowObject) {
    return '<input type="text" id="TxtSAC_CODE' + options.rowId + '" value="' + cellvalue + '" onkeypress="return restrictInputWithnegative(this, event, integerOnly);" style="width:' + SetWidthtext
        + ';border-radius: 2px;border: 1px solid #CCC; font-weight: 200;font-size: 12px;  font-family: Calibri;box-shadow: 1px 1px 5px #CCC;text-align:left;" />';
}
function TextBoxGRNQty(cellvalue, options, rowObject) {
    cellvalue = (cellvalue).toFixed(3);
    return '<label id="lblGNRQty' + options.rowId + '" style="display:none">' + cellvalue + '</label>' + '<input type="text" id="TxtGRNQty' + options.rowId + '" value="' + cellvalue + '" onchange="GridCalculation(this,' + options.rowId + ')"  onkeypress="return restrictInput(this, event, integerOnly);" disabled="disabled"  style="width:' + SetWidthtext + ';border-radius: 2px;border: 1px solid #CCC; font-weight: 200;font-size: 12px;  font-family: Calibri;box-shadow: 1px 1px 5px #CCC;text-align:center;" />';
}
function TextBoxEmbQty(cellvalue, options, rowObject) {
    // cellvalue = (cellvalue).toFixed(2);
    return '<label id="lblEmbQty' + options.rowId + '" style="display:none">' + cellvalue + '</label>' + '<input type="text" id="TxtEmbQty' + options.rowId + '" value="' + cellvalue + '" onchange="GridCalculation(this,' + options.rowId + ')"  onkeypress="return restrictInput(this, event, integerOnly);" disabled="disabled"  style="width:' + SetWidthtext + ';border-radius: 2px;border: 1px solid #CCC; font-weight: 200;font-size: 12px;  font-family: Calibri;box-shadow: 1px 1px 5px #CCC;text-align:center;" />';
}
function TextBoxPORate(cellvalue, options, rowObject) {
    var Style = "";

    if (rowObject.Import == "2")
        Style = "disabled='disabled'";

    return '<label id="lblPORate' + options.rowId + '" style="display:none">' + cellvalue + '</label>' + '<input type="text" id="TxtPoRate' + options.rowId + '" value="' + cellvalue + '" ' + Style + ' onchange="GridRateChange(this,' + options.rowId + ');"  onkeypress="return restrictInput(this, event, integerOnly);" blur="MaxRate(this,' + options.rowId + ')"  style="width:' + SetWidthtext + ';border-radius: 2px;border: 1px solid #CCC; font-weight: 200;font-size: 12px;  font-family: Calibri;box-shadow: 1px 1px 5px #CCC;text-align:center;" />';
}
function DDLInvUOM(cellvalue, options, rowObject) {

    return '<label id="lblUom' + options.rowId + '" style="display:none" class="lblUom">' + cellvalue + '</label>' + '<select  id="DDLInvUOM' + options.rowId + '" class="dllConUom"  onchange="ConvertUOMQty(this,' + options.rowId + ')" style="width:' + SetWidthddl + '; font-weight: 200;font-size: 12px;72px;  font-family: Calibri;box-shadow: 1px 1px 5px #CCC;" > <option  value="-Select-">-Select-</option> <option  value="YRD">YRD</option> <option  value="MTR">MTR</option> <option  value="KGS">KGS</option><option  value="PCS">PCS</option></select>';
}
function TextBoxinvRate(cellvalue, options, rowObject) {

    return '<label id="lblinvRate' + options.rowId + '" style="display:none">' + cellvalue + '</label>' + '<input type="text" id="TxtInvRate' + options.rowId + '" onchange="ConvertUOMQty(this,' + options.rowId + ')"  onkeypress="return restrictInput(this, event, integerOnly);"  style="width:' + SetWidthtext + ';border-radius: 2px;border: 1px solid #CCC; font-weight: 200;font-size: 12px;  font-family: Calibri;box-shadow: 1px 1px 5px #CCC;text-align:center;" />';
}
function TextBoxinvQty(cellvalue, options, rowObject) {

    return '<label id="lblinvQty' + options.rowId + '" style="display:none">' + cellvalue + '</label>' + '<input type="text" id="TxtInvQty' + options.rowId + '" onchange="ConvertUOMQty(this,' + options.rowId + ')"  onkeypress="return restrictInput(this, event, integerOnly);"  style="width:' + SetWidthtext + ';border-radius: 2px;border: 1px solid #CCC; font-weight: 200;font-size: 12px;  font-family: Calibri;box-shadow: 1px 1px 5px #CCC;text-align:center;" />';
}
function DDLCurrencyType(cellvalue, options, rowObject) {
    //onchange="CurrenceChange(' + options.rowId + ')"LblCurrency
    //onchange = "CurrenceChange(' + options.rowId + ')"
    return '<label id="LblCurrency' + options.rowId + '" style="display:none">' + cellvalue + '</label>'
        + '<select  id="DDLCurrencyType' + options.rowId + '"  class="CurrencyName"  onchange = "CurrenceChange(' + options.rowId + ')" style="width:' + SetWidthddl
        + '; font-weight: 200;font-size: 12px;  font-family: Calibri;box-shadow: 1px 1px 5px #CCC;"></select>';

    //return '<label id="LblCurrency' + options.rowId + '" style="display:none">' + cellvalue + '</label>'
    //    + '<select  id="DDLCurrencyType' + options.rowId + '"  class="CurrencyName"  style="width:' + SetWidthddl
    //    + '; font-weight: 200;font-size: 12px;  font-family: Calibri;box-shadow: 1px 1px 5px #CCC;"><option value=' + rowObject.Currency + '>' + rowObject.Currency + '</option></select>';
}
function lblConvRate(cellvalue, options, rowObject) {
    return '<label id="lblConvRate' + options.rowId + '">' + cellvalue + '</label>';
}
function lblrate(cellvalue, options, rowObject) {
    return '<label id="lblrate' + options.rowId + '">' + cellvalue + '</label>';
}
function lblamount(cellvalue, options, rowObject) {
    var CGSTPer = rowObject.CGST_Per;
    var SGSTPer = rowObject.SGST_Per;
    var IGSTPer = rowObject.IGST_Per;

    var TitleName = 'CGST% : ' + CGSTPer + ' SGST % : ' + SGSTPer + ' IGST % : ' + IGSTPer;
    return '<label id="lblamount' + options.rowId + '" title="' + TitleName + '"></label>';
}
function btndelete(cellvalue, options, rowObject) {
    return '<div id="addbutton"><img src="../../../images/delete_png.png" id="imgEdit" style="width:20px;height:20px" onclick="Delete(' + options.rowId + ');" title="Click to edit"/></div>'
}
function Delete(id, rowId) {
    $("#dialog").data('CurrentId', id);
    $("#dialog").dialog("open");
}
function lblCutWaste(cellvalue, options, rowObject) {
    return '<label id="lblCutWaste' + options.rowId + '"></label>';
}
function lblD_Qty(cellvalue, options, rowObject) {
    return '<label id="lblD_Qty' + options.rowId + '"></label>';
}
function lblFOC_Qty(cellvalue, options, rowObject) {
    return '<label id="lblFOC_Qty' + options.rowId + '">' + cellvalue + '</label>';
}
function BindCurrency(Date, CurrencyType) {
    Date = "'" + Date + "'";
    $('.CurrencyName').find('option').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindCurrencyConversion",
        contentType: "application/json; charset=utf-8",
        data: { GRNDate: Date, CurrencyType: CurrencyType },
        dataType: "json",
        async: false,
        success: function (response) {
            $.each(response.d, function () {

                $('.CurrencyName').append($("<option></option>").attr("value", this.Currency).text(this.Currency));
            });

            $('.CurrencyName').append($("<option></option>").attr("value", 'RS').text('RS'));
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function restrictInput(myfield, e, restrictionType, checkdot) {
    if (!e) var e = window.event
    if (e.keyCode) code = e.keyCode;
    else if (e.which) code = e.which;
    var character = String.fromCharCode(code);

    // if user pressed esc... remove focus from field...
    if (code == 27) { this.blur(); return false; }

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
function restrictInvoiceNo(myfield, e, restrictionType, checkdot) {

    if (!e) var e = window.event
    if (e.keyCode) code = e.keyCode;
    else if (e.which) code = e.which;
    var character = String.fromCharCode(code);

    // if user pressed esc... remove focus from field...
    if (code == 27) { this.blur(); return false; }

    // ignore if the user presses other keys
    // strange because code: 39 is the down key AND ' key...
    // and DEL also equals .
    if (!e.ctrlKey && code != 32 && code != 39 && code != 40 && code != 41 && code != 91 && code != 93 && code != 123 && code != 125 && code != 46) {
        if (checkdot == "checkdot") {
            return !isNaN(myfield.value.toString() + character);
        } else {
            return true;
        }
    }
    else
        return false;
}
function OpenModelPopup() {
    $("#SearchGrid").dialog({
        //title: "Search GRN No",
        width: 950,
        height: 430,
        resizable: false,
        modal: true,
        autoOpen: false,
        position: ['center', 'center']
        //   show: 'blind',
        //  hide: 'blind',
    });
    $('#SearchGrid').dialog('open');
    //   $('#SearchGrid').parent().appendTo($("form:first"))
    // return false;

}
function BindSearchBoxGrid(MatType, Compcode, TxtInvoic, TxtGRn, TxtChallan, ddlvendor) {
    //  MatType = "" + MatType + "";
    //Compcode = "'" + Compcode + "'";
    $('#Grid1SearchBlPass').jqGrid('GridUnload');
    var txtinvoiceNo = $("#txtInvoiceNo").val();

    var BillTypeSelected = $("#ddlBillType").find("option:selected");
    var SelBillType = BillTypeSelected.val();

    $("#Grid1SearchBlPass").jqGrid({
        url: URL + "/BindSearchGrid",
        mtype: 'POST',
        datatype: 'json',
        loadonce: true,
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { Vendor: ddlvendor, InvoiceNO: txtinvoiceNo, RBInvoiceNo: TxtInvoic, GRNNo: TxtGRn, ChallanNo: TxtChallan, BillType: SelBillType, MType: MatType, CmpCode: Compcode, FinID: $("#HFinYear").val() },
        // postData: { Vendor: ddlvendor, InvoiceNO: txtinvoiceNo},
        colNames: ['', 'Grn No', 'Grn Date', 'PO No', 'Invoice No', 'Invoice Date', 'Item', 'Rec Qty', 'Rate', 'Challan No', 'Challan Date', ''
            , 'Vendor', '', '', '', '', '', '', '', '', '', '', ''],
        colModel: [
                        {
                            name: 'Check_Box', index: 'Check_Box', editable: false, search: false, width: 20, align: 'center', resizable: false, edittype: 'checkbox',
                            formatoptions: { disabled: false }, editoptions: { value: "True:False" }, formatter: checkboxFormatter, sortable: false
                        },
                        { name: 'Grn_no', index: 'Grn_no', width: 120, align: 'left', editable: false, search: false },
                        { name: 'Grn_dt', index: 'Grn_dt', width: 90, align: 'left', editable: false, search: false },
                        { name: 'PO_No', index: 'PO_No', width: 80, align: 'left', editable: false, search: false },
                        { name: 'Invoice_no', index: 'Invoice_no', width: 70, align: 'left', search: false },
                        { name: 'invoice_dt', index: 'invoice_dt', width: 95, align: 'left', editable: false, search: false },
                        { name: 'Item', index: 'Item', width: 100, align: 'left', editable: false, search: false },
                        { name: 'Recvd_qty', index: 'Recvd_qty', width: 60, align: 'right', editable: false, search: false },
                        { name: 'rate', index: 'rate', width: 50, align: 'right', editable: false, search: false },
                        { name: 'Challanno', index: 'Challanno', width: 90, align: 'left', editable: false, search: false },
                        { name: 'Challandt', index: 'Challandt', width: 95, align: 'left', editable: false, search: false },
                        { name: 'Vendor', index: 'Vendor', width: 150, align: 'left', editable: false, search: false, hidden: true },
                        { name: 'VendorName', index: 'VendorName', width: 150, align: 'left', editable: false, search: false },
                        { name: 'CutWaste', index: 'CutWaste', width: 1, align: 'right', editable: false, search: false, hidden: true },
                        { name: 'D_Qty', index: 'D_Qty', width: 1, align: 'right', editable: false, search: false, hidden: true },
                        { name: 'FOC_Qty', index: 'FOC_Qty', width: 1, align: 'right', editable: false, search: false, hidden: true },
                        { name: 'Allids', index: 'Allids', width: 1, align: 'right', editable: false, search: false, hidden: true },
                        { name: 'f_qty', index: 'f_qty', width: 1, align: 'right', editable: false, search: false, hidden: true },
                        { name: 'CGST_Per', index: 'CGST_Per', width: 1, align: 'right', editable: false, search: false, hidden: true },
                        { name: 'CGST_VAlue', index: 'CGST_VAlue', width: 1, align: 'right', editable: false, search: false, hidden: true },
                        { name: 'SGST_Per', index: 'SGST_Per', width: 1, align: 'right', editable: false, search: false, hidden: true },
                        { name: 'SGST_VAlue', index: 'SGST_VAlue', width: 1, align: 'right', editable: false, search: false, hidden: true },
                        { name: 'IGST_Per', index: 'IGST_Per', width: 1, align: 'right', editable: false, search: false, hidden: true },
                        { name: 'IGST_VAlue', index: 'IGST_VAlue', width: 1, align: 'right', editable: false, search: false, hidden: true },

        ],
        viewrecords: true,
        height: 250,
        pager: '#Grid1Pagging',
        width: 900,
        rowNum: 400,
        rowList: [400, 800],
        sortorder: 'desc',
        multiSearch: false,
        gridview: true,
        ignoreCase: true,
        jsonReader: {
            page: function (obj) { return 1; },
            total: function (obj) { return 1; },
            records: function (obj) { return obj.d.length; },
            root: function (obj) { return obj.d; },
            repeatitems: false,
        },
    });
    // jQuery("#Grid1SearchBlPass").jqGrid('filterToolbar', { autosearch: true, reloadAfterSubmit: false, stringResult: true, searchOnEnter: false, });
}
function checkboxFormatter(cellvalue, options, rowObject) {
    return '<input type="checkbox" id="ckb' + options.rowId + '" onclick="checkBoxrow(' + options.rowId + ',this)" class="check" name="checkboxIsCC" >';
}
var allInvNo = "";
var AllGRNNo = "";
function checkBoxrow(id, Ctrl) {

    var idDetails = jQuery("#Grid1SearchBlPass").getDataIDs();
    var selInvoice_no = $('#Grid1SearchBlPass').jqGrid("getCell", id, 'Invoice_no');
    var SelGrnNo = $('#Grid1SearchBlPass').jqGrid("getCell", id, 'Grn_no');
    var SelParty = $('#Grid1SearchBlPass').jqGrid("getCell", id, 'Vendor');

    if (selInvoice_no == "")
        CheckRowByGRN(id, Ctrl);

    for (var i = 0; i < idDetails.length; i++) {
        var CurrRow = i + 1;
        var ch = $('#ckb' + CurrRow).prop('checked');

        var Invoice_no = $('#Grid1SearchBlPass').jqGrid("getCell", idDetails[i], 'Invoice_no');
        var GrnNo = $('#Grid1SearchBlPass').jqGrid("getCell", idDetails[i], 'Grn_no');


        if (ch == true && selInvoice_no != Invoice_no && Invoice_no != '') {
            allInvNo += "," + Invoice_no;
        }

        if (ch == true && SelGrnNo != GrnNo && GrnNo != '') {
            AllGRNNo += "," + GrnNo;
        }

    }

    if (selInvoice_no != "" && allInvNo != "") {
        if (!allInvNo.contains(selInvoice_no) && selInvoice_no != '') {
            $('#ckb' + id).prop('checked', false);
            allInvNo = "";
            return;
        }
    }


    if (SelGrnNo != "" && AllGRNNo != "") {
        if (!AllGRNNo.contains(SelGrnNo) && selInvoice_no != '') {
            $('#ckb' + id).prop('checked', false);
            AllGRNNo = "";
            return;
        }
    }

    var ch = $('#ckb' + id).prop('checked');

    for (var i = 0; i < idDetails.length; i++) {
        var CurrRow = i + 1;
        var Invoice_no = $('#Grid1SearchBlPass').jqGrid("getCell", idDetails[i], 'Invoice_no');
        var Party = $('#Grid1SearchBlPass').jqGrid("getCell", idDetails[i], 'Vendor');

        if (selInvoice_no == Invoice_no && SelParty == Party && selInvoice_no != '') {
            if (ch == true) {

                $('#ckb' + CurrRow).prop('checked', true);
            }
            else {
                //  $('#ckb' + CurrRow).prop('checked', false);
            }
        }
    }
}
function CheckRowByGRN(id, Ctrl) {

    var idDetails = jQuery("#Grid1SearchBlPass").getDataIDs();
    var selInvoice_no = $('#Grid1SearchBlPass').jqGrid("getCell", id, 'Invoice_no');
    var SelGrnNo = $('#Grid1SearchBlPass').jqGrid("getCell", id, 'Grn_no');

    for (var i = 0; i < idDetails.length; i++) {
        var CurrRow = i + 1;
        var ch = $('#ckb' + CurrRow).prop('checked');

        var Invoice_no = $('#Grid1SearchBlPass').jqGrid("getCell", idDetails[i], 'Invoice_no');
        var GrnNo = $('#Grid1SearchBlPass').jqGrid("getCell", idDetails[i], 'Grn_no');

        if (ch == true && SelGrnNo != GrnNo && GrnNo != '') {
            AllGRNNo += "," + GrnNo;
        }
    }



    if (SelGrnNo != "" && AllGRNNo != "") {
        if (!AllGRNNo.contains(SelGrnNo) && selInvoice_no != '') {
            $('#ckb' + id).prop('checked', false);
            AllGRNNo = "";
            return;
        }
    }

    var ch = $('#ckb' + id).prop('checked');

    for (var i = 0; i < idDetails.length; i++) {
        var CurrRow = i + 1;

        var GrnNo = $('#Grid1SearchBlPass').jqGrid("getCell", idDetails[i], 'Grn_no');

        if (SelGrnNo == GrnNo && SelGrnNo != '') {
            if (ch == true) {

                $('#ckb' + CurrRow).prop('checked', true);
            }
            else {
                // $('#ckb' + CurrRow).prop('checked', false);
            }
        }
    }

}
function CalInvoiceAmount() {
    var TotGrid = $("#TxtTotalAmount").val();
    // var CalTot = $("#TxtCalInvamount").val();
    var CalTot = ($("#LblCalAmount").text() == "" ? "0" : $("#LblCalAmount").text());
    var text1 = $('#TxtSalTax').val() == "" ? "0" : $('#TxtSalTax').val();
    var text2 = $('#TxtExcise').val() == "" ? "0" : $('#TxtExcise').val();
    //  var text3 = $('#TxtFreight').val() == "" ? "0" : $('#TxtFreight').val();
    var text4 = $('#TxtOther').val() == "" ? "0" : $('#TxtOther').val();
    var AllSubAmt = $('#TxtDiscount').val() == "" ? "0" : $('#TxtDiscount').val();
    var text6 = $('#TxtDebit').val() == "" ? "0" : $('#TxtDebit').val();
    //+parseFloat(text3)
    var tatalAmount = parseFloat(text2) + parseFloat(text4) - parseFloat(AllSubAmt);
    var ActAmt = parseFloat(CalTot) + parseFloat(tatalAmount) + parseFloat(text6);

    //****************GST Calculation******************

    var TotCGST_VAlue = 0;
    var TotSGST_VAlue = 0;
    var TotIGST_VAlue = 0;
    var idDetails = jQuery("#Grid1BillPassing").getDataIDs();

    var MaxCPer = 0;
    var MaxSPer = 0;
    var MaxIPer = 0;


    for (var i = 0; i < idDetails.length; i++) {

        var CGST_Per = $('#Grid1BillPassing').jqGrid('getCell', idDetails[i], 'CGST_Per');
        var SGST_Per = $('#Grid1BillPassing').jqGrid('getCell', idDetails[i], 'SGST_Per');
        var IGST_Per = $('#Grid1BillPassing').jqGrid('getCell', idDetails[i], 'IGST_Per');
        var CGST_VAlue = $('#Grid1BillPassing').jqGrid('getCell', idDetails[i], 'CGST_VAlue');
        var SGST_VAlue = $('#Grid1BillPassing').jqGrid('getCell', idDetails[i], 'SGST_VAlue');
        var IGST_VAlue = $('#Grid1BillPassing').jqGrid('getCell', idDetails[i], 'IGST_VAlue');


        var RowWiseAmt = $("#lblamount" + idDetails[i]).text();

        var CGST = ((Number(RowWiseAmt) * Number(CGST_Per)) / 100);// + .0001;
        var SGST = ((Number(RowWiseAmt) * Number(SGST_Per)) / 100);// + .0001;
        var IGST = ((Number(RowWiseAmt) * Number(IGST_Per)) / 100);// + .0001;

        //if (isNaN(CGST) == false)
        //    TotCGST_VAlue += parseFloat(CGST.toFixed(2));

        //if (isNaN(SGST) == false)
        //    TotSGST_VAlue += parseFloat(SGST.toFixed(2));

        //if (isNaN(IGST) == false)
        //    TotIGST_VAlue += parseFloat(IGST.toFixed(2));

        if (isNaN(CGST) == false)
            TotCGST_VAlue += Number(CGST);

        if (isNaN(SGST) == false)
            TotSGST_VAlue += Number(SGST);

        if (isNaN(IGST) == false)
            TotIGST_VAlue += Number(IGST);


        if (parseFloat(MaxCPer) < parseFloat(CGST_Per))
            MaxCPer = CGST_Per;

        if (parseFloat(MaxSPer) < parseFloat(SGST_Per))
            MaxSPer = SGST_Per;

        if (parseFloat(MaxIPer) < parseFloat(IGST_Per))
            MaxIPer = IGST_Per;
    }

    if ($('#DDLTaxType').find("option:selected").val() == "") {
        if (MaxSPer > 0)
            $('#DDLTaxType').val((MaxSPer * 2)).attr("selected", "selected");
        else
            $('#DDLTaxType').val((MaxIPer)).attr("selected", "selected");
    }

    $("#LblMaxCGSTPer").text(MaxCPer);
    $("#LblMaxSGSTPer").text(MaxSPer);
    $("#LblMaxIGSTPer").text(MaxIPer);

    TotCGST_VAlue = roundFloat(TotCGST_VAlue.toFixed(3), 2);
    TotSGST_VAlue = roundFloat(TotSGST_VAlue.toFixed(3), 2);
    TotIGST_VAlue = roundFloat(TotIGST_VAlue.toFixed(3), 2);

    $("#TXTCGSTvalue").val(TotCGST_VAlue);
    $("#TxtSGSTvalue").val(TotSGST_VAlue);
    $("#TXtIGSTValue").val(TotIGST_VAlue);


    var MaxCPer = $("#LblMaxCGSTPer").text();
    var MaxSPer = $("#LblMaxSGSTPer").text();
    var MaxIPer = $("#LblMaxIGSTPer").text();


    var OtherFreight = 0;
    if ($("#TxtFreightOthers").val() != '')
        OtherFreight = $("#TxtFreightOthers").val();

    var CFreightvalue = 0;// (((parseFloat(OtherFreight) * parseFloat(MaxCPer)) / 100) + .001).toFixed(2);
    // $("#TxtFreightOthersCGST").val(CFreightvalue);

    var SFreightvalue = 0;// (((parseFloat(OtherFreight) * parseFloat(MaxSPer)) / 100) + .001).toFixed(2);
    // $("#TxtFreightOthersSGST").val(SFreightvalue);

    MaxIPer = $('#DDLTaxType').find("option:selected").val();

    var IFreightvalue = 0;

    $("#TxtFreightOthersIGST").val(0);
    $("#TxtFreightOthersCGST").val(0);
    $("#TxtFreightOthersSGST").val(0);

    if (MaxIPer != 0) {
        if (TotIGST_VAlue > 0) {
            IFreightvalue = roundFloat(((parseFloat(OtherFreight) * parseFloat(MaxIPer)) / 100), 2);// + .0001).toFixed(2);
            $("#TxtFreightOthersIGST").val(IFreightvalue);
        }
        else {

            CFreightvalue = roundFloat(((parseFloat(OtherFreight) * parseFloat(MaxIPer / 2)) / 100), 2);// + .0001);

            $("#TxtFreightOthersCGST").val(CFreightvalue);

            SFreightvalue = roundFloat(((parseFloat(OtherFreight) * parseFloat(MaxIPer / 2)) / 100), 2);// + .0001);
            $("#TxtFreightOthersSGST").val(SFreightvalue);
        }
    }


    var Others_NTFreight = $("#TxtOther_NT").val();


    //var TotalFreight = (parseFloat(CFreightvalue) + parseFloat(SFreightvalue) + parseFloat(IFreightvalue) + parseFloat(OtherFreight));
    var TotalFreight = (parseFloat(CFreightvalue) + parseFloat(SFreightvalue) + parseFloat(IFreightvalue) + parseFloat(OtherFreight)).toFixed(2);
    $("#TxtTotalFreightGST").val(TotalFreight);

    var TotalGST = ((parseFloat(TotCGST_VAlue) + parseFloat(TotSGST_VAlue) + parseFloat(TotIGST_VAlue)));
    $("#TxtTotalGST").val(TotalGST);


    //var MaxGstPer = $("#LblMaxGSTPer").text();TxtTotalAmount
    //var OtherFreight = $("#TxtFreightOthers").val();
    //var Freightvalue = (parseFloat(OtherFreight) * parseFloat(MaxGstPer)) / 100;
    //$("#TxtFreightValue").val(Freightvalue.toFixed(2));
    //var NonTaxableFreight = ($("#TxtOther_NT").val() == "" ? "0" : $("#TxtOther_NT").val());

    // var FreightAmt = $("#TxtFreightOthers").val();

    var RoudOff = $('#TxtRoundOff').val() == "" ? "0" : $('#TxtRoundOff').val();

    tatalAmount = tatalAmount + parseFloat(TotalGST) + parseFloat(TotalFreight) + parseFloat(Others_NTFreight);

    ActAmt = ActAmt + parseFloat(TotalGST) + parseFloat(TotalFreight) + parseFloat(Others_NTFreight) + parseFloat(RoudOff);

    var TCSPer = parseFloat($('#TxtTCSPer').val().trim() == "" ? "0" : $('#TxtTCSPer').val());
    var TCSValue = (ActAmt * TCSPer) / 100;
    $('#TxtTCSValue').val(TCSValue.toFixed(2));

    ActAmt = ActAmt + TCSValue;

    //***************************************************
    $('#TxttaxTotal').val(tatalAmount.toFixed(2));
    $('#TxtCalInvamount').val(ActAmt.toFixed(2));
    // $('#LblCalAmount').text(parseFloat(TotGrid) + parseFloat(ActAmt));

}
function checkBox(e) {
    e = e || event;
    e.stopPropagation ? e.stopPropagation() : e.cancelBubble = true;
    $("#ChkRateAll").change(function () {
        if (this.checked) {
            var idDetails = jQuery("#Grid1BillPassing").getDataIDs();
            var currRow = 1;
            var MainRate = $("#TxtPoRate" + currRow).val();
            for (var i = 0 ; i < idDetails.length; i++) {
                currRow = i + 1;
                $("#TxtPoRate" + currRow).val(MainRate);
                BindGridRate(currRow);
            }
        }
    });
    $("#ChkCurrencyAll").change(function () {
        if (this.checked) {
            var idDetails = jQuery("#Grid1BillPassing").getDataIDs();

            var currRow = 1;
            var Maincurrency = $("#DDLCurrencyType" + currRow).val();
            for (var i = 0 ; i < idDetails.length; i++) {
                currRow = i + 1;
                $("#DDLCurrencyType" + currRow).val(Maincurrency);
                BindGridRate(currRow);
            }
        }
    });
    $("#ChkConvUom").change(function () {
        if (this.checked) {
            var idDetails = jQuery("#Grid1BillPassing").getDataIDs();

            var currRow = 1;
            var Maincurrency = $("#DDLInvUOM" + currRow).val();
            for (var i = 0 ; i < idDetails.length; i++) {
                currRow = i + 1;
                $("#DDLInvUOM" + currRow).val(Maincurrency);
                BindGridRate(currRow);
            }
        }
    });
}
function GetGSTDetail() {

    var Billable = "";
    var GridJdata = new Array();
    var idDetails = jQuery("#Grid1BillPassing").getDataIDs();
    var Arrindex = 0;
    var Grn_NO = "";

    for (var j = 0; j < 5; j++) {
        var CurrRow = j + 1;
        if ($('#txtTaxable' + CurrRow).val() != "0" && $('#txtTaxable' + CurrRow).val() != "") {
            GridJdata[Arrindex] = {
                "Grn_no": $('#ddlGrnNo-' + CurrRow).find("option:selected").text()//$('#Grid1BillPassing').jqGrid('getCell', 1, 'Grn_no')
                , "InvoiceNo": $('#txtInvoiceNo').val()
                , "Compcode": $('#ddlGrnNo-' + CurrRow).find("option:selected").val() //$('#Grid1BillPassing').jqGrid('getCell', 1, 'Compcode')// $("#HlblCompCode").text()
                , "TaxableValue": $('#txtTaxable' + CurrRow).val()
                , "IGSTPer": $('#ddlGstper' + CurrRow).find("option:selected").val()
                , "IGSTvalue": $('#lblAmt' + CurrRow).val()
            }
            Arrindex += 1;
        }
    }

    //for (var j = 0; j < idDetails.length; j++) {
    //    var CurrRow = j + 1;

    //    if (Grn_NO != $('#Grid1BillPassing').jqGrid('getCell', CurrRow, 'Grn_no')) {
    //        Grn_NO = $('#Grid1BillPassing').jqGrid('getCell', CurrRow, 'Grn_no');
    //        if ($('#txtTaxable' + CurrRow).val() != "0" && $('#txtTaxable' + CurrRow).val() != "") {
    //            GridJdata[Arrindex] = {
    //                "Grn_no": $('#Grid1BillPassing').jqGrid('getCell', CurrRow, 'Grn_no')
    //                , "InvoiceNo": $('#txtInvoiceNo').val()
    //                , "Compcode": $("#HlblCompCode").text()
    //                , "TaxableValue": $('#txtTaxable' + CurrRow).val()
    //                , "IGSTPer": $('#ddlGstper' + CurrRow).find("option:selected").val()
    //                , "IGSTvalue": $('#lblAmt' + CurrRow).val()
    //            }
    //            Arrindex += 1;
    //        }
    //    }

    //}
    return GridJdata;
}
function SaveBillIGSTDetail() {

    var M_type = $("#HlblMatType").text();
    var GridJdata = GetGSTDetail();
    $.ajax({
        type: 'POST',
        url: URL + "/InsertIGSTData",
        data: "{GridJdata:" + JSON.stringify(GridJdata) + ",MatType:" + JSON.stringify(M_type) + " }",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function () {
            window.location.reload();
            //alert("Record saved Sucessfully !");
        }
    });
}
function SaveBillPassingGrid() {
    var M_type = $("#HlblMatType").text();
    var Compcode = $("#HlblCompCode").text();

    var ComName = $("#HlblCompanyName").text();
    var Loginame = $("#HlblLoginName").text();
    var SfotUName = $("#HsoftUserName").text();


    var txtpassdate = $('#txtpassdate').val();
    var TxtRemarks = $('#TxtRemarks').val();

    var PendingDebitAmt = $("#TxtPendingDebitAmt").val();
    var PendingDebitRemark = $("#TxtPendingDebitRemark").val();

    var GridJdata = GetGridValue();
    $.ajax({
        type: 'POST',
        url: URL + "/InsertGridValue",
        data: "{GridJdata:" + JSON.stringify(GridJdata) + ",PassDate:" + JSON.stringify(txtpassdate) + ",Remarks:" + JSON.stringify(TxtRemarks)
            + ",MatType:" + JSON.stringify(M_type) + " ,CompanyName:" + JSON.stringify(ComName) + ",LoginName:" + JSON.stringify(Loginame)
            + ",softUserName:" + JSON.stringify(SfotUName) + ",Compcode:" + JSON.stringify(Compcode) + " ,PendingDebitAmt:"
            + JSON.stringify(PendingDebitAmt) + ",PendingDebitRemark:" + JSON.stringify(PendingDebitRemark) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function () {
            //alert("Record saved Sucessfully !");
        }
    });
}
function GetGridValue() {
    var Billable = "";
    var GridJdata = new Array();
    var idDetails = jQuery("#Grid1BillPassing").getDataIDs();
    var Arrindex = 0;
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;

        var check = $("#Billckb-" + CurrRow + "").prop('checked') == true;

        if (check == true) {
            Billable = "Y"
        } else {
            Billable = "N"
        }
        GridJdata[Arrindex] = {

            "OldRate": $('#Grid1BillPassing').jqGrid('getCell', CurrRow, 'OldRate')
             , "Grn_dt": $('#Grid1BillPassing').jqGrid('getCell', CurrRow, 'Grn_dt')
             , "Allids": $('#Grid1BillPassing').jqGrid('getCell', CurrRow, 'Allids')
             , "Grn_no": $('#Grid1BillPassing').jqGrid('getCell', CurrRow, 'Grn_no')
             , "Item": $('#Grid1BillPassing').jqGrid('getCell', CurrRow, 'Item')
             , "UOM": $('#Grid1BillPassing').jqGrid('getCell', CurrRow, 'UOM')
             , "Recvd_qty": ($('#TxtGRNQty' + CurrRow).val() == "" ? "0" : $('#TxtGRNQty' + CurrRow).val())
             , "PO_Rate": ($('#TxtPoRate' + CurrRow).val() == "" ? "0" : $('#TxtPoRate' + CurrRow).val())
             , "Inv_UOM": $('#DDLInvUOM' + CurrRow).find("option:selected").val()
             , "Inv_Rate": ($('#TxtInvRate' + CurrRow).val() == "" ? "0" : $('#TxtInvRate' + CurrRow).val())
             , "Inv_Qty": ($('#TxtInvQty' + CurrRow).val() == "" ? "0" : $('#TxtInvQty' + CurrRow).val())
             , "Currency": $('#DDLCurrencyType' + CurrRow).find("option:selected").val()
             , "ConvRate": ($('#lblConvRate' + CurrRow).text() == "" ? "0" : $('#lblConvRate' + CurrRow).text())
             , "rate": ($('#lblrate' + CurrRow).text() == "" ? "0" : $('#lblrate' + CurrRow).text())
             , "CutWaste": ($('#lblCutWaste' + CurrRow).text() == "" ? "0" : $('#lblCutWaste' + CurrRow).text())
             , "FOC_Qty": ($('#lblFOC_Qty' + CurrRow).text() == "" ? "0" : $('#lblFOC_Qty' + CurrRow).text())
             , "D_Qty": ($('#lblD_Qty' + CurrRow).text() == "" ? "0" : $('#lblD_Qty' + CurrRow).text())
             , "Amount": ($('#lblamount' + CurrRow).text() == "" ? "0" : $('#lblamount' + CurrRow).text())
             , "Billabel": Billable
            , "Emb_Qty": ($('#TxtEmbQty' + CurrRow).val() == "" ? "0" : $('#TxtEmbQty' + CurrRow).val())
            , "HSN_CODE": $('#TxtHSN_CODE' + CurrRow).val()
            , "SAC_CODE": $('#TxtSAC_CODE' + CurrRow).val()


        }
        Arrindex += 1;
    }
    return GridJdata;
}
function SaveMaiData() {

    //find txt ddl value cal uper Parts
    var ddlBillType = $('#ddlBillType').find("option:selected");
    var SelddlBillType = ddlBillType.val();
    var ddlvendor = $('#ddlvendor').find("option:selected");
    var Selddlvendor = ddlvendor.val();
    var txtpassdate = $('#txtpassdate').val();
    var txtInvoicedate = $('#txtInvoicedate').val();
    var txtInvoiceNo = $('#txtInvoiceNo').val();
    //find txt value cal lower Parts
    var TxtSalTax = ($('#TxtSalTax').val() == "" ? "0" : $('#TxtSalTax').val())
    var TxtExcise = ($('#TxtExcise').val() == "" ? "0" : $('#TxtExcise').val())
    var TxtFreight = "0";// ($('#TxtFreight').val() == "" ? "0" : $('#TxtFreight').val())
    var TxtOther = ($('#TxtOther').val() == "" ? "0" : $('#TxtOther').val())
    var TxtDiscount = ($('#TxtDiscount').val() == "" ? "0" : $('#TxtDiscount').val())
    var TxtDebit = ($('#TxtDebit').val() == "" ? "0" : $('#TxtDebit').val())
    var TxtTotalAmount = ($('#TxtTotalAmount').val() == "" ? "0" : $('#TxtTotalAmount').val())
    var TxttaxTotal = ($('#TxttaxTotal').val() == "" ? "0" : $('#TxttaxTotal').val())
    var txtCalInvamount = ($('#TxtCalInvamount').val() == "" ? "0" : $('#TxtCalInvamount').val())
    var TxtRemarks = $('#TxtRemarks').val();
    var lblhideId = $("#lblhideId").text();

    var M_type = $("#HlblMatType").text();
    var Compcode = $("#HlblCompCode").text();

    var ComName = $("#HlblCompanyName").text();
    var Loginame = $("#HlblLoginName").text();
    var SfotUName = $("#HsoftUserName").text();

    var Other_NT = $('#TxtOther_NT').val();
    var FreightOthers = $('#TxtFreightOthers').val();
    var RoundOff = ($('#TxtRoundOff').val() == "" ? "0" : $('#TxtRoundOff').val());

    var ImpAssessable = $("#TxtImpAssessable").val();
    var ImpFreight = $("#TxtImpFreight").val();
    var ImpInsurance = $("#TxtImpInsurance").val();
    var ImpOther = $("#TxtImpOther").val();
    var ImpIGSTPer = $("#TxtImpIGSTPer").val();
    var ImpIGSTAmount = $("#TxtImpIGSTAmount").val();
    var ImpTotalAmount = $("#TxtImpTotalAmount").val();
    var IMP_FOB_Value = $("#TxtImpUSValue").val();
    var IMP_Conv_Rate = $("#TxtExchangeRate").val();
    var AllSelectedid = $("#HGRNNos").val();
    var Other_GST_Per = $('#DDLTaxType').find("option:selected").val();

    $.ajax({
        type: 'POST',
        url: URL + "/InsertMainData",
        data: "{InvoiceNo:" + JSON.stringify(txtInvoiceNo) + ",InvoiceDate:" + JSON.stringify(txtInvoicedate) + ",PassDate:" + JSON.stringify(txtpassdate) +
                ",BillType:" + JSON.stringify(SelddlBillType) + ",Vendor:" + JSON.stringify(Selddlvendor) + ",TotalAmount:" + JSON.stringify(TxtTotalAmount) + ",SalTax:" + JSON.stringify(TxtSalTax) +
                ",Excise:" + JSON.stringify(TxtExcise) + ",Freight:" + JSON.stringify(TxtFreight) + ",Other:" + JSON.stringify(TxtOther) +
                ",Discount:" + JSON.stringify(TxtDiscount) + ",CalInvamount:" + JSON.stringify(txtCalInvamount) + ",Debit:" + JSON.stringify(TxtDebit) +
                ",remark:" + JSON.stringify(TxtRemarks) + ",HID:" + JSON.stringify(lblhideId) + ",MatType:" + JSON.stringify(M_type) +
                " ,CompanyName:" + JSON.stringify(ComName) + ",LoginName:" + JSON.stringify(Loginame) + ",softUserName:" + JSON.stringify(SfotUName) +
                ",Compcode:" + JSON.stringify(Compcode) + ",Other_NT:" + JSON.stringify(Other_NT) + ",FreightOthers:" + JSON.stringify(FreightOthers) + ",RoundOff:" + JSON.stringify(RoundOff) +
                ",ImpAssessable:" + JSON.stringify(ImpAssessable) + ",ImpFreight:" + JSON.stringify(ImpFreight) + ",ImpInsurance:" + JSON.stringify(ImpInsurance) +
                 ",ImpOther:" + JSON.stringify(ImpOther) + ",ImpIGSTPer:" + JSON.stringify(ImpIGSTPer) + ",ImpIGSTAmount:" + JSON.stringify(ImpIGSTAmount) +
                 ",ImpTotalAmount:" + JSON.stringify(ImpTotalAmount) + ",IMP_FOB_Value:" + JSON.stringify(IMP_FOB_Value) + ",IMP_Conv_Rate:" + JSON.stringify(IMP_Conv_Rate)
                 + ",Other_GST_Per:" + JSON.stringify(Other_GST_Per) + ",AllSelectedid:" + JSON.stringify(AllSelectedid) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {

            if (response.d == "4") {
                alert("Can't Save in Bill passing! General GRN Amount Limit 20000 ");
            }
            else {
                SaveBillPassingGrid();

                //if (ExtraQtyLock == 'Y')
                //    alert('Invoice saved successfully but not passed Due to GRN Lock!')
                //else {
                alert('Record Saved successfully')
                //}
                CleartxtBox();
            }
        }
    });

}
function GridCalculation(CurrCtrl, CurrRows) {
    var GrnQty = $("#TxtGRNQty" + CurrRows).val();
    var EmbQty = $("#TxtEmbQty" + CurrRows).val();
    if (EmbQty > 0) {
        GrnQty = EmbQty;
    }

    var PORate = $("#TxtPoRate" + CurrRows).val();
    var InvUOM = $("#DDLInvUOM" + CurrRows).val();
    var InvRate = $("#TxtInvRate" + CurrRows).val();
    var InvQty = $("#TxtInvQty" + CurrRows).val();
    var Curency = $("#DDLCurrencyType" + CurrRows).val();

    var idDetails = jQuery("#Grid1BillPassing").getDataIDs();
    var selectUOM = $('#Grid1BillPassing').jqGrid('getCell', idDetails[CurrRows], 'UOM');
    var OldRate = $('#Grid1BillPassing').jqGrid('getCell', idDetails[CurrRows], 'OldRate');

    if (InvUOM.toString().trim().toUpperCase() != '-SELECT-') {
        if (DDLInvUOM.value != selectUOM) {
            var CalQty = (parseFloat((InvQty == "" ? "0" : InvQty)) * parseFloat((InvRate == "" ? "0" : InvRate)));
            var NewPORate = (CalQty / parseFloat((GrnQty == "" ? "0" : GrnQty))).toFixed(2);

            $("#TxtPoRate" + CurrRows).val(NewPORate);
            $("#lblPORate" + CurrRows).text(NewPORate * ($("#lblConvRate").text() == "" ? "0" : $("#lblConvRate").text()));
        }
        else {

            $("#TxtPoRate" + CurrRows).val(OldRate);
            $("#lblPORate" + CurrRows).text(OldRate * ($("#lblConvRate").text() == "" ? "0" : $("#lblConvRate").text()));
        }
    }
    else {
        alert("Please select  UOM first");
        $("#TxtPoRate" + CurrRows).val(0);
        $("#TxtInvQty" + CurrRows).val(0)

    }

}
function GridRateChange(CurrCtrl, CurrRows) {
    BindGridRate(CurrRows);
    //var GrnQty = $("#TxtGRNQty" + CurrRows).val();
    //var PORate = $("#TxtPoRate" + CurrRows).val();
    //var InvUOM = $("#DDLInvUOM" + CurrRows).val();
    //var InvRate = $("#TxtInvRate" + CurrRows).val();
    //var InvQty = $("#TxtInvQty" + CurrRows).val();
    //var Curency = $("#DDLCurrencyType" + CurrRows).val();

    //var idDetails = jQuery("#Grid1BillPassing").getDataIDs();
    //var selectUOM = $('#Grid1BillPassing').jqGrid('getCell', idDetails[CurrRows], 'UOM');
    //var OldRate = $('#Grid1BillPassing').jqGrid('getCell', idDetails[CurrRows], 'OldRate');
    //var Grn_dt = $('#Grid1BillPassing').jqGrid('getCell', idDetails[CurrRows], 'Grn_dt');
    //if (parseFloat(PORate) <= 1) {
    //    alert('Rate can not be 0 or 1 !');
    //}


    //if (Curency.toString().trim().toUpperCase() != "RS") {
    //    var ConvRate = BindCurrencyConversion(Grn_dt, Curency);
    //    $("#lblConvRate" + CurrRows).text(ConvRate);

    //}
    //else
    //    TxtConvert.Text = "1";

    MaxRate(CurrRows);
}
function BindCurrencyConversion(Date, CurrencyType) {

    Date = "'" + Date + "'";
    CurrencyType = "'" + CurrencyType + "'";
    var CurrRate = 0;
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindCurrencyConversionRate",
        contentType: "application/json; charset=utf-8",
        data: { GRNDate: Date, CurrencyType: CurrencyType },
        dataType: "json",
        async: false,
        success: function (response) {
            $.each(response.d, function () {
                CurrRate = this.CONV_RATE;

            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }

    });
    return CurrRate;
}
function CurrenceChange(id) {

    CurrRows = id;
    var DDLCurrencyType = $('#DDLCurrencyType' + CurrRows).find("option:selected");
    var selDDLCurrencyType = DDLCurrencyType.text();


    var GrnQty = $("#TxtGRNQty" + CurrRows).val();
    var PORate = $("#TxtPoRate" + CurrRows).val();
    var InvUOM = $("#DDLInvUOM" + CurrRows).val();
    var InvRate = $("#TxtInvRate" + CurrRows).val();
    var InvQty = $("#TxtInvQty" + CurrRows).val();
    var Curency = $("#DDLCurrencyType" + CurrRows).val();

    var idDetails = jQuery("#Grid1BillPassing").getDataIDs();
    var selectUOM = $('#Grid1BillPassing').jqGrid('getCell', idDetails[CurrRows], 'UOM');
    var OldRate = $('#Grid1BillPassing').jqGrid('getCell', idDetails[CurrRows], 'OldRate');

    if (InvUOM.toString().trim().toUpperCase() != '-SELECT-') {
        BindGridRate(CurrRows);
    }
    else {
        BindGridRate(CurrRows);
        alert("Please select  UOM first");

    }

}
function BindGridRate(CurrRows) {
    //var TxtConvert 

    var idDetails = jQuery("#Grid1BillPassing").getDataIDs();
    var TotalAmt = 0;
    if (CurrRows != "") {

        var GrnQty = $("#TxtGRNQty" + CurrRows).val();
        var EmbQty = $("#TxtEmbQty" + CurrRows).val();
        if (EmbQty > 0) {
            GrnQty = EmbQty;
        }

        var PORate = $("#TxtPoRate" + CurrRows).val();
        var InvUOM = $("#DDLInvUOM" + CurrRows).val();
        var InvRate = $("#TxtInvRate" + CurrRows).val();
        var InvQty = $("#TxtInvQty" + CurrRows).val();
        var Curency = $("#DDLCurrencyType" + CurrRows).val();


        var selectUOM = $('#Grid1BillPassing').jqGrid('getCell', idDetails[CurrRows - 1], 'UOM');
        var OldRate = $('#Grid1BillPassing').jqGrid('getCell', idDetails[CurrRows - 1], 'OldRate');
        var Grn_dt = $('#Grid1BillPassing').jqGrid('getCell', idDetails[CurrRows - 1], 'Grn_dt');
        var Import = $('#Grid1BillPassing').jqGrid('getCell', idDetails[CurrRows - 1], 'Import');

        var ItemDiscount = $('#Grid1BillPassing').jqGrid('getCell', idDetails[CurrRows - 1], 'ItemDiscount');

        if (parseFloat(PORate) < 0) {
            alert('Rate can not be 0  !');
        }

        var BackDt = $('#Grid1BillPassing').jqGrid('getCell', idDetails[CurrRows - 1], 'BackDt');
        if (Curency.trim().toUpperCase() != "RS") {

            if (BackDt == "1") {
                var ConvRate = BindCurrencyConversion(Grn_dt, Curency);
                $("#lblConvRate" + CurrRows).text(ConvRate);
            }

        }
        else
            $("#lblConvRate" + CurrRows).text(1)

        //  $("#TxtPoRate" + CurrRows).val(1)
        // TxtConvert.Text = "1";

        var TotInvRate = (parseFloat(PORate) * parseFloat($("#lblConvRate" + CurrRows).text()));

        var TotAmount = (parseFloat((GrnQty == "" ? "0" : GrnQty)) - parseFloat(($("#lblFOC_Qty" + CurrRows).val() == "" ? "0" : $("#lblFOC_Qty" + CurrRows).val()))) * Number(TotInvRate);


        $("#lblrate" + CurrRows).text(TotInvRate);

        var AmountWithoutDisc = TotAmount - ((TotAmount * parseFloat(ItemDiscount)) / 100);
        TotalAmt += AmountWithoutDisc;
        $("#lblamount" + CurrRows).text(AmountWithoutDisc);

        $("#Grid1BillPassing").jqGrid('setCell', CurrRows, 'StoreAmount', TotAmount);

    }
    // alert(TotalAmt);
    $("#TxtTotalAmount").val(roundFloat(TotalAmt, 2));
    $("#TxtCalInvamount").val(roundFloat(TotalAmt, 2));
    $("#LblCalAmount").text(roundFloat(TotalAmt, 2));

    //$("#TxtTotalAmount").val(TotalAmt.toFixed(2));
    //$("#TxtCalInvamount").val(TotalAmt.toFixed(2));
    //$("#LblCalAmount").text(TotalAmt.toFixed(2));
    CalInvoiceAmount();

    GetGridTotalAmount();

}
function GetGridTotalAmount() {
    var idDetails = jQuery("#Grid1BillPassing").getDataIDs();
    var TotalAmt = 0;
    var CurrAmount = 0;
    var CurrRows = 0;
    for (var j = 0; j < idDetails.length; j++) {
        CurrRows = j + 1;

        CurrAmount = ($("#lblamount" + CurrRows).text() == "" ? "0" : $("#lblamount" + CurrRows).text());
        //CurrAmount = $('#Grid1BillPassing').jqGrid('getCell', idDetails[j], 'Amount');
        TotalAmt += parseFloat(CurrAmount);


    }
    //alert(TotalAmt);
    $("#TxtTotalAmount").val(roundFloat(TotalAmt, 2));
    $("#TxtCalInvamount").val(roundFloat(TotalAmt, 2));
    $("#LblCalAmount").text(roundFloat(TotalAmt, 2));
    CalInvoiceAmount();
}
function ConvertUOMQty(CurrCtrl, CurrRows) {

    var GrnQty = $("#TxtGRNQty" + CurrRows).val();
    var EmbQty = $("#TxtEmbQty" + CurrRows).val();
    if (EmbQty > 0) {
        GrnQty = EmbQty;
    }

    var PORate = $("#TxtPoRate" + CurrRows).val();
    var InvRate = $("#TxtInvRate" + CurrRows).val();
    var InvQty = $("#TxtInvQty" + CurrRows).val();

    var selectUOM = $('#Grid1BillPassing').jqGrid('getCell', CurrRows, 'UOM');
    var newUOM = $('#DDLInvUOM' + CurrRows).find("option:selected").val();

    if (selectUOM.trim().toUpperCase() != newUOM.trim().toUpperCase() && newUOM.trim().toUpperCase() != "-SELECT-") {
        var ActPORate = ((InvQty * InvRate) / GrnQty).toFixed(2);
        $("#TxtPoRate" + CurrRows).val(ActPORate);

    }
    else if ($("#TxtPoRate" + CurrRows).val() == 1 || $("#TxtPoRate" + CurrRows).val() == 0) {
        $("#TxtPoRate" + CurrRows).val('0');
    }

    BindGridRate(CurrRows);
}
function CheckSession() {
    return $.ajax(
  {
      type: "GET",
      url: URL + "/CountSession",
      contentType: "application/json; charset=utf-8",
      data: {},
      dataType: "json",
      async: false,
      success: function (response) {

          if (response.d == 0) {
              alert("Session Expired.Please Re-Login ...");
          }
      },
      failure: function (errMsg) {
          $('#errorMessage').text(errMsg);
      }
  }).responseText;
}
function checkAllids() {
    var idDetails1 = jQuery("#Grid1SearchBlPass").getDataIDs();
    var checklblallid = $("#lblhideId").text();
    for (var i = 0; i < idDetails1.length; i++) {
        var CurrRow = i + 1;
        var Currids = $('#Grid1SearchBlPass').jqGrid("getCell", idDetails1[i], 'Allids');
        if (checklblallid.contains(Currids)) {
            $('#ckb' + CurrRow).prop('checked', true);
        }
    }

}
function CheckPODate() {
    var txttxtInvoiceNo = $("#txtInvoiceNo").val();
    var txtInvoicedate = $("#txtInvoicedate").val();
    var lblhideId = $("#lblhideId").text();
    var optionSelected = $("#ddlvendor").find("option:selected");
    var ddlvendor = optionSelected.val();
    var MatType = $("#HlblMatType").text();
    var Success = false;
    $.ajax({
        type: "POST",
        url: URL + "/CheckPODate",
        dataType: 'json',
        async: false,
        data: "{NewchallanNo:" + JSON.stringify(txttxtInvoiceNo) + ",InvoiceDate:" + JSON.stringify(txtInvoicedate) + ",Vendor:"
                    + JSON.stringify(ddlvendor) + ",AllIds:" + JSON.stringify(lblhideId) + ",MatType:" + JSON.stringify(MatType) + "}",

        contentType: "application/json; charset=utf-8",
        success: function (response) {
            if (response.d == "" || response.d == "0") {
                Success = true;//doesnt goes here
            }
            else {
                Success = false;
                alert("Invoice date can't be less than PO date." + response.d);
            }

        },
        error: function (textStatus, errorThrown) {
            Success = false;//doesnt goes here

        }

    });
    //done after here
    return Success;

}

function CheckduplicateInvoiceNo() {
    var txttxtInvoiceNo = $("#txtInvoiceNo").val();
    var txtInvoicedate = $("#txtInvoicedate").val();
    var lblhideId = $("#lblhideId").text();
    var optionSelected = $("#ddlvendor").find("option:selected");
    var ddlvendor = optionSelected.val();

    return $.ajax(
    {
        type: 'POST',
        url: URL + "/CheckDuplicateInvoiceNo",
        contentType: "application/json; charset=utf-8",
        data: "{NewchallanNo:" + JSON.stringify(txttxtInvoiceNo) + ",InvoiceDate:" + JSON.stringify(txtInvoicedate) + ",Vendor:" + JSON.stringify(ddlvendor) + ",AllIds:" + JSON.stringify(lblhideId) + "}",
        dataType: "json",
        async: false,
        success: function (response) {

            //if (response.d == 0) {
            //    alert('Please check Invoice No. ! Duplicate Invoice No. Found.');
            //}
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    }).responseText;
}

function CheckDuplicateInvoiceNoinSameFinancialYear() {


    var txttxtInvoiceNo = $("#txtInvoiceNo").val();
    var txtInvoicedate = $("#txtInvoicedate").val();

    var optionSelected = $("#ddlvendor").find("option:selected");
    var ddlvendor = optionSelected.val();

    return $.ajax(
{
    type: 'POST',
    url: URL + "/CheckDuplicateInvoiceNoinSameFinancialYear",
    contentType: "application/json; charset=utf-8",
    data: "{NewchallanNo:" + JSON.stringify(txttxtInvoiceNo) + ",InvoiceDate:" + JSON.stringify(txtInvoicedate) + ",Vendor:" + JSON.stringify(ddlvendor) + "}",
    dataType: "json",
    async: false,
    success: function (response) {
        if (parseInt(response.d) == 0) {
            alert('Please check Invoice No ! Duplicate Invoice No Can not be save in same financial year.');
        }
    },
    failure: function (errMsg) {
        $('#errorMessage').text(errMsg);
    }
}).responseText;

}
function CleartxtBox() {
    $('#TxtSalTax').val('')
    $('#TxtExcise').val('')
    $('#TxtFreight').val('')
    $('#TxtOther').val('')
    $('#TxtDiscount').val('')
    $('#TxtDebit').val('')
    $('#TxtTotalAmount').val('')
    $('#TxttaxTotal').val('')
    $('#TxtCalInvamount').val('')
    $('#TxtRemarks').val('');
}
function RebindEditMode() {

    var idDetails = jQuery("#Grid1BillPassing").getDataIDs();
    var TotalAmt = 0;
    for (var i = 0; i < idDetails.length; i++) {
        var rowNo = i + 1;

        var GrnQty = $("#TxtGRNQty" + rowNo).val();
        var EmbQty = $("#TxtEmbQty" + rowNo).val();
        if (EmbQty > 0) {
            GrnQty = EmbQty;
        }

        var PORate = $("#TxtPoRate" + rowNo).val();
        var InvUOM = $("#DDLInvUOM" + rowNo).val();
        var InvRate = $("#TxtInvRate" + rowNo).val();
        var InvQty = $("#TxtInvQty" + rowNo).val();
        var Curency = $("#DDLCurrencyType" + rowNo).val();

        var ItemDiscount = $('#Grid1BillPassing').jqGrid('getCell', rowNo, 'ItemDiscount');

        var TotInvRate = (parseFloat(PORate) * parseFloat($("#lblConvRate" + rowNo).text())).toFixed(4);

        var TotAmount = (parseFloat((GrnQty == "" ? "0" : GrnQty)) - parseFloat(($("#lblFOC_Qty" + rowNo).val() == "" ? "0" : $("#lblFOC_Qty" + rowNo).val()))) * parseFloat(TotInvRate);

        var AmountWithoutDisc = TotAmount - ((TotAmount * (ItemDiscount)) / 100);

        TotalAmt = (TotalAmt) + (AmountWithoutDisc);

        $("#lblamount" + rowNo).text(roundFloat(AmountWithoutDisc, 2));

        // $("#lblamount" + rowNo).text(TotAmount.toFixed(2));

        $("#Grid1BillPassing").jqGrid('setCell', rowNo, 'StoreAmount', TotAmount);

    }
    //setTimeout(function () {

    //    var TotalAmt = 0;
    //    var CurrAmount = 0;
    //    var CurrRows = 0;
    //    for (var j = 0; j < idDetails.length; j++) {
    //        CurrRows = j + 1;

    //        CurrAmount = ($("#lblamount" + CurrRows).text() == "" ? "0" : $("#lblamount" + CurrRows).text());
    //        TotalAmt += parseFloat(CurrAmount);
    //    }
    //alert(TotalAmt);

    $("#TxtTotalAmount").val(roundFloat(TotalAmt, 2));
    $("#TxtCalInvamount").val(roundFloat(TotalAmt, 2));
    $("#LblCalAmount").text(roundFloat(TotalAmt, 2));

    CalInvoiceAmount();
    //}, 500)


}
function RemoveConUOMValue() {

    var idDetails = jQuery("#Grid1BillPassing").getDataIDs();

    for (var i = 0; i < idDetails.length; i++) {
        var UOM = $('#Grid1BillPassing').jqGrid('getCell', idDetails[i], 'UOM');
        var rowNo = i + 1;

        $('#DDLInvUOM' + rowNo).find('[value=' + UOM + ']').remove();

    }

}
function MaxRate(id) {

    var MaxRate = $('#Grid1BillPassing').jqGrid('getCell', id, 'MaxRate')
    var PO_Rate = $('#TxtPoRate' + id).val();
    if (parseFloat(PO_Rate) > parseFloat(MaxRate)) {
        alert("Max rate of this vendor is :" + MaxRate);
    }

}
//// change and add Billabel
function BillableCheckbox(cellvalue, options, rowObject) {

    var Checktring = (cellvalue == 'Y' ? 'checked = checked' : '');

    return '<input type="checkbox" id="Billckb-' + options.rowId + '" ' + Checktring + '  onclick="Billable(' + options.rowId + ',this)" class="check"  >';

}
function Billable(id) {

    var check = $("#Billckb-" + id + "").prop('checked') == true;
    if (check == true) {
        var lblamount = $('#lblamount' + id).text()
        var Flblamount = $('#Grid1BillPassing').jqGrid('getCell', id, 'StoreAmount')
        //$("#Grid1BillPassing").jqGrid('setCell', id, 'StoreAmount', lblamount);
        $('#lblamount' + id).text(Flblamount);
        GetGridTotalAmount();
    }
    else {

        $('#lblamount' + id).text(0);
        GetGridTotalAmount();
    }
}
function BindFinacialDetail() {

    $('#DDLFinyear').find('option').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindFinDetail",

        contentType: "application/json; charset=utf-8",
        data: {},
        dataType: "json",
        async: false,
        success: function (response) {
            $.each(response.d, function () {

                if (this.Active == 1)
                    $('#DDLFinyear').append($("<option selected='true'></option>").attr("value", this.Id).text(this.FinYear));
                else
                    $('#DDLFinyear').append($("<option></option>").attr("value", this.Id).text(this.FinYear));
                //  $('#ddl_Year').append($("<option></option>").attr("value", this.Id).text(this.FinYear));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function RefreshPage() {
    $('#Grid1BillPassing').jqGrid('GridUnload');
    BindVendor($("#HlblMatType").text(), $("#HlblCompCode").text());
    $("#ddlvendor").attr("disabled", false);
    $("#ddlvendor").val(0).attr("selected", "selected");
    $("#TxtSalTax").val('');
    $("#TxtExcise").val('');
    $("#TxtFreight").val('');
    $("#TxtOther").val('');
    $("#TxtDiscount").val('');
    $("#TxtDebit").val('');
    $("#txtInvoiceNo").val('');
    $("#TxtTotalAmount").val('');
    $("#TxttaxTotal").val('');
    $("#TxtCalInvamount").val('');

    $("#txtpassdate").val('');
    $("#TxtRemarks").val('');

    var date = new Date(), y = date.getFullYear(), m = date.getMonth();
    var fSDate = new Date(y - 1, m, 1);
    var fEDate = new Date(y, m + 1, 0);
    $('#txtpassdate').datepicker({
        changeMonth: false,
        changeYear: false,
        showOtherMonths: false,
        yearRange: '-0:+0',
        dateFormat: 'dd-M-yy',
        defaultDate: +0,
        numberOfMonths: 1,
        minDate: 0,
        maxDate: 0,
        showAnim: 'fadeIn',
        showButtonPanel: false

    });
}
function GetTaxDetail(HeadID) {

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindTaxes",
        contentType: "application/json; charset=utf-8",
        data: { HeadID: JSON.stringify(HeadID) },
        dataType: "json",
        async: false,
        success: function (response) {
            $.each(response.d, function () {
                $("#TxtRemarks").val(this.Remarks);
                $("#TxtSalTax").val(this.SalesTax);
                $("#TxtExcise").val(this.Excise);
                $("#TxtFreight").val(this.Freight);
                $("#TxtOther").val(this.Other);
                $("#TxtDiscount").val(this.Discount);
                //$("#TxtDebit").val(this.SalesTax);

            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindDebitInvoice(ddlvendor) {
    $('.DebitNote').find('option').remove();
    //var ddlvendor = optionSelected.val();
    var Compcode = $("#HlblCompCode").text();
    var MatType = $("#HlblMatType").text();

    return $.ajax(
  {
      type: "GET",
      url: URL + "/BindDebitInvoice",
      contentType: "application/json; charset=utf-8",
      data: { CompCode: JSON.stringify(Compcode), vendor: JSON.stringify(ddlvendor), MatType: JSON.stringify(MatType) },
      dataType: "json",
      async: false,
      success: function (response) {
          $('.DebitNote').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
          $.each(response.d, function () {
              $('.DebitNote').append($("<option></option>").attr("value", this.Amount).attr("title", this.Invoice_dt).text(this.invoice_no));
          });
      },
      failure: function (errMsg) {
          $('#errorMessage').text(errMsg);
      }
  }).responseText;
}
function CheckPOLOCKStatus() {

    var MatType = $("#HlblMatType").text();
    var Compcode = $("#HlblCompCode").text();
    var AllSelectedid = $("#HGRNNos").val();

    return $.ajax(
  {
      type: "GET",
      url: URL + "/CheckPOLock",
      contentType: "application/json; charset=utf-8",
      data: { MatType: JSON.stringify(MatType), CompCode: JSON.stringify(Compcode), GRNNOs: JSON.stringify(AllSelectedid) },
      dataType: "json",
      async: false,
      success: function (response) {

          if (response.d == 1) {
              alert("PO is Locked !");
          }
          else if (response.d == 2) {
              alert("GRN is Locked !");
          }
          else if (response.d == 3) {
              alert("PO is Locked !");
          }
          else if (response.d == 4) {
              alert("GRN is Locked !");
          }

      },
      failure: function (errMsg) {
          $('#errorMessage').text(errMsg);
      }
  }).responseText;
}

function BindDebitNote() {
    $("#txtpassdate").removeAttr("disabled");
    var MatType = $("#HlblMatType").text();
    var AllSelectedid = $("#lblhideId").text();
    $('#GrdDebitNote').jqGrid('GridUnload');
    $("#GrdDebitNote").jqGrid({
        url: URL + "/BindDebitNote",
        mtype: 'POST',
        datatype: 'json',
        loadonce: true,
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { MType: MatType, GRNIDs: AllSelectedid },
        colNames: ['Challan #', 'Date', 'Order No<br/> Style No', 'Party Name', 'Desc Of Goods', 'Process', 'Qty', 'Debit Note#', 'Debit Date', 'Debit Amt', '', '', ''],
        colModel: [

                        { name: 'ChallanNo', index: 'Grn_no', width: 60, align: 'left', editable: false, search: false },
                        { name: 'ChallanDate', index: 'ChallanDate', width: 60, align: 'left', editable: false, search: false },
                        { name: 'OrderNo', index: 'OrderNo', width: 80, align: 'left', editable: false, search: false, formatter: OrderStyle },
                        { name: 'PartyName', index: 'PartyName', width: 150, align: 'left', editable: false, search: false },
                        { name: 'Desc', index: 'Desc', width: 200, align: 'left', editable: false, search: false },
                        { name: 'Process', index: 'Process', width: 80, align: 'left', editable: false, search: false },
                        { name: 'Qty', index: 'Qty', width: 40, align: 'right', editable: false, search: false, },
                        { name: 'DN_No', index: 'DN_No', width: 80, align: 'left', editable: false, search: false, formatter: DebitNoteNo },
                        { name: 'DN_DT', index: 'DN_DT', width: 80, align: 'left', editable: false, search: false, formatter: DebitNoteDT },
                        { name: 'DN_AMT', index: 'DN_AMT', width: 80, align: 'left', editable: false, search: false, formatter: DebitNoteAmt },
                        { name: 'STYLENO', index: 'STYLENO', width: 80, align: 'right', editable: false, search: false, hidden: true },
                        { name: 'Vendor', index: 'Vendor', width: 80, align: 'right', editable: false, search: false, hidden: true },
                        { name: 'CompCode', index: 'CompCode', width: 80, align: 'right', editable: false, search: false, hidden: true },
        ],
        viewrecords: true,
        height: 250,
        pager: '#GrdDebitNotePagging',
        width: 980,
        rowNum: 200,
        rowList: [200, 400],
        sortorder: 'desc',
        viewrecords: true,
        multiSearch: false,
        gridview: true,
        ignoreCase: true,
        loadComplete: function () {
            var idDetails = jQuery("#GrdDebitNote").getDataIDs();

            if (idDetails.length > 0) {

                $("#DialogDebitNote").dialog({
                    width: 1000,
                    height: 380,
                    resizable: false,
                    modal: true,
                    autoOpen: true,
                    position: ['center', 'center'],
                    title: 'Pending Challan For Debit Note',
                    close: function () {
                        $("#txtpassdate").text("");
                        $("#txtpassdate").attr("disabled", "disabled");
                        //$("#BttnSave").hide();
                    }
                }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
            }
            var ddlvendor = $('#GrdDebitNote').jqGrid('getCell', 1, 'Vendor')
            BindDebitInvoice(ddlvendor);
        },
        jsonReader: {
            page: function (obj) { return 1; },
            total: function (obj) { return 1; },
            records: function (obj) { return obj.d.length; },
            root: function (obj) { return obj.d; },
            repeatitems: false,
        },
    });
    //jQuery("#GrdDebitNote").jqGrid('filterToolbar', { autosearch: true, reloadAfterSubmit: false, stringResult: true, searchOnEnter: false, });
}

function OrderStyle(cellvalue, options, rowObject) {
    //return '<lable id="LblOrderStyle' + options.rowId + '">' + rowObject.OrderNo + '<br/>' + rowObject.STYLENO + '</lable>';
    return '<label id="LblOrderStyle' + options.rowId + '">' + rowObject.STYLENO + '</label>';
}
function DebitNoteNo(cellvalue, options, rowObject) {
    var ddl = ' <select id="ddlDebitNote' + options.rowId + '" onChange=ddlChangeEvent(' + options.rowId + ') class="DebitNote"></select> ';
    return ddl;
}
function DebitNoteDT(cellvalue, options, rowObject) {
    return '<input type="text" class="DebitDate" disabled="disabled"  id="txtDebitDT' + options.rowId + '" />';
}
function DebitNoteAmt(cellvalue, options, rowObject) {
    return '<input type="text" disabled="disabled" id="txtDebitAmt' + options.rowId + '" />';
}
function ddlChangeEvent(row) {
    var ddlDebittext = $('#ddlDebitNote' + row + '').find("option:selected").text();
    var ddlDebittitle = $('#ddlDebitNote' + row + '').find("option:selected").attr("title");
    var ddlDebitval = $('#ddlDebitNote' + row + '').find("option:selected").val();

    $('#txtDebitDT' + row + '').val(ddlDebittitle);
    $('#txtDebitAmt' + row + '').val(ddlDebitval);
}
function ValidDebitGridValue() {

    var GridJdata = new Array();
    var idDetails = jQuery("#GrdDebitNote").getDataIDs();
    var Valid = "0";
    for (var j = 1; j <= idDetails.length; j++) {
        var ddlDebittext = $('#ddlDebitNote' + j + '').find("option:selected").text();
        if (ddlDebittext.trim() == "-Select-" || ddlDebittext.trim() == "") {
            Valid = "1";
        }

    }

    if (Valid == "1") {
        alert("Please Tag Debit Note No.");
    }
    return Valid;
}

function GetDebitGridValue() {
    var GridJdata = new Array();
    var idDetails = jQuery("#GrdDebitNote").getDataIDs();
    var Arrindex = 0;
    var MatType = $("#HlblMatType").text();

    for (var j = 1; j <= idDetails.length; j++) {
        var CurrRow = j;
        var ddlDebittext = $('#ddlDebitNote' + j + '').find("option:selected").text();
        var ddlDebittitle = $('#ddlDebitNote' + j + '').find("option:selected").attr("title");
        var ddlDebitval = $('#ddlDebitNote' + j + '').find("option:selected").val();

        if (ddlDebittext != "" && ddlDebittext != "-Select-" && ddlDebittitle != "" && ddlDebitval != "") {
            GridJdata[Arrindex] = {
                "CompCode": $('#GrdDebitNote').jqGrid('getCell', CurrRow, 'CompCode')
                , "ChallanNo": $('#GrdDebitNote').jqGrid('getCell', CurrRow, 'ChallanNo')
                , "DN_No": ddlDebittext
                , "DN_Dt": ddlDebittitle
                , "DN_Amt": ddlDebitval
                , "MatType": MatType
            }
        }
        Arrindex += 1;
    }
    return GridJdata;
}

function restrictInputWithnegative(myfield, e, restrictionType, checkdot) {
    if (!e) var e = window.event
    if (e.keyCode) code = e.keyCode;
    else if (e.which) code = e.which;
    var character = String.fromCharCode(code);

    if (character == '-')
        return true;

    // if user pressed esc... remove focus from field...
    if (code == 27) { this.blur(); return false; }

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

function AmountMatch(row) {

    var TxtImpOther = parseFloat($("#TxtImpOther").val() == '' ? '0' : $("#TxtImpOther").val());
    var TxtImpAssessable = parseFloat($("#TxtImpAssessable").val() == '' ? '0' : $("#TxtImpAssessable").val());

    var txtTaxable1 = parseFloat($("#txtTaxable1").val() == '' ? '0' : $("#txtTaxable1").val());
    var txtTaxable2 = parseFloat($("#txtTaxable2").val() == '' ? '0' : $("#txtTaxable2").val());
    var txtTaxable3 = parseFloat($("#txtTaxable3").val() == '' ? '0' : $("#txtTaxable3").val());
    var txtTaxable4 = parseFloat($("#txtTaxable4").val() == '' ? '0' : $("#txtTaxable4").val());
    var txtTaxable5 = parseFloat($("#txtTaxable5").val() == '' ? '0' : $("#txtTaxable5").val());

    var TotalTaxable = txtTaxable1 + txtTaxable2 + txtTaxable3 + txtTaxable4 + txtTaxable5;

    if ((TxtImpOther + TxtImpAssessable) < TotalTaxable) {
        $("#txtTaxable" + row).val('0');
        alert("GST Breakup can't be greater then (Assessable Value+Basic Custom Duty )");
        return false;
    }

    var ddlGstper1 = parseFloat($("#ddlGstper1").find("option:selected").val() == '' ? '0' : $("#ddlGstper1").find("option:selected").val());
    var ddlGstper2 = parseFloat($("#ddlGstper2").find("option:selected").val() == '' ? '0' : $("#ddlGstper2").find("option:selected").val());
    var ddlGstper3 = parseFloat($("#ddlGstper3").find("option:selected").val() == '' ? '0' : $("#ddlGstper3").find("option:selected").val());
    var ddlGstper4 = parseFloat($("#ddlGstper4").find("option:selected").val() == '' ? '0' : $("#ddlGstper4").find("option:selected").val());
    var ddlGstper5 = parseFloat($("#ddlGstper5").find("option:selected").val() == '' ? '0' : $("#ddlGstper5").find("option:selected").val());

    if (txtTaxable1 > 0) {
        var Amt1 = (txtTaxable1 * ddlGstper1 / 100).toFixed(2);
        $("#lblAmt1").val(Amt1);
    }

    if (txtTaxable2 > 0) {
        var Amt2 = (txtTaxable2 * ddlGstper2 / 100).toFixed(2);
        $("#lblAmt2").val(Amt2);
    }

    if (txtTaxable3 > 0) {
        var Amt3 = (txtTaxable3 * ddlGstper3 / 100).toFixed(2);
        $("#lblAmt3").val(Amt3);
    }

    if (txtTaxable4 > 0) {
        var Amt4 = (txtTaxable4 * ddlGstper4 / 100).toFixed(2);
        $("#lblAmt4").val(Amt4);
    }

    if (txtTaxable5 > 0) {
        var Amt5 = (txtTaxable5 * ddlGstper5 / 100).toFixed(2);
        $("#lblAmt5").val(Amt5);
    }
    TotalTaxable = txtTaxable1 + txtTaxable2 + txtTaxable3 + txtTaxable4 + txtTaxable5;
    $("#TxtImpIGSTAmount").val(TotalTaxable);

    var lblAmt1 = parseFloat($("#lblAmt1").val() == '' ? '0' : $("#lblAmt1").val());
    var lblAmt2 = parseFloat($("#lblAmt2").val() == '' ? '0' : $("#lblAmt2").val());
    var lblAmt3 = parseFloat($("#lblAmt3").val() == '' ? '0' : $("#lblAmt3").val());
    var lblAmt4 = parseFloat($("#lblAmt4").val() == '' ? '0' : $("#lblAmt4").val());
    var lblAmt5 = parseFloat($("#lblAmt5").val() == '' ? '0' : $("#lblAmt5").val());

    var lblAmt = lblAmt1 + lblAmt2 + lblAmt3 + lblAmt4 + lblAmt5;
    $("#lblTotalIGSTAmt").val(lblAmt);

    $("#TxtImpTotalAmount").val(TotalTaxable + lblAmt);
}

function TotalIGSTAmount() {
    var lblAmt1 = parseFloat($("#lblAmt1").val() == '' ? '0' : $("#lblAmt1").val());
    var lblAmt2 = parseFloat($("#lblAmt2").val() == '' ? '0' : $("#lblAmt2").val());
    var lblAmt3 = parseFloat($("#lblAmt3").val() == '' ? '0' : $("#lblAmt3").val());
    var lblAmt4 = parseFloat($("#lblAmt4").val() == '' ? '0' : $("#lblAmt4").val());
    var lblAmt5 = parseFloat($("#lblAmt5").val() == '' ? '0' : $("#lblAmt5").val());

    var txtTaxable1 = parseFloat($("#txtTaxable1").val() == '' ? '0' : $("#txtTaxable1").val());
    var txtTaxable2 = parseFloat($("#txtTaxable2").val() == '' ? '0' : $("#txtTaxable2").val());
    var txtTaxable3 = parseFloat($("#txtTaxable3").val() == '' ? '0' : $("#txtTaxable3").val());
    var txtTaxable4 = parseFloat($("#txtTaxable4").val() == '' ? '0' : $("#txtTaxable4").val());
    var txtTaxable5 = parseFloat($("#txtTaxable5").val() == '' ? '0' : $("#txtTaxable5").val());

    var TotalTaxable = txtTaxable1 + txtTaxable2 + txtTaxable3 + txtTaxable4 + txtTaxable5;

    var lblAmt = lblAmt1 + lblAmt2 + lblAmt3 + lblAmt4 + lblAmt5;
    $("#lblTotalIGSTAmt").val(lblAmt);
    $("#TxtImpIGSTAmount").val(TotalTaxable);
    $("#TxtImpTotalAmount").val(parseFloat(TotalTaxable) + parseFloat(lblAmt));
}

function ImportCalculation() {

    //var impValue = parseFloat($("#TxtImpValue").val() == '' ? '0' : $("#TxtImpValue").val());
    //var ImpAssasable = parseFloat($("#TxtImpAssessable").val() == '' ? '0' : $("#TxtImpAssessable").val());
    //var ImpFreight = parseFloat($("#TxtImpFreight").val() == '' ? '0' : $("#TxtImpFreight").val());
    //var ImpInsurance = parseFloat($("#TxtImpInsurance").val() == '0' ? '' : $("#TxtImpInsurance").val());
    //var ImpIGSTper = parseFloat($("#TxtImpIGSTPer").val() == '' ? '0' : $("#TxtImpIGSTPer").val());

    //var TotalTaxAmount = ImpAssasable + ImpFreight + ImpInsurance;
    //var ImpOther = $("#TxtImpOther").val() //(TotalTaxAmount * 1) / 100;
    //if (isNaN(ImpOther)) {
    //    ImpOther = 0;
    //}

    //// $("#TxtImpOther").val(ImpOther);
    //TotalTaxAmount = TotalTaxAmount + ImpOther;

    //var TotalIGSTAMT = (TotalTaxAmount * ImpIGSTper) / 100;

    //if (isNaN(TotalIGSTAMT)) {
    //    TotalIGSTAMT = 0;
    //}

    //$("#TxtImpIGSTAmount").val(TotalIGSTAMT);

    //var TotalAmt = TotalTaxAmount + TotalIGSTAMT;

    //if (isNaN(TotalAmt)) {
    //    TotalAmt = 0;
    //}

    //$("#TxtImpTotalAmount").val(TotalAmt);
}
function ReplicateTCS() {
    var TCSPer = parseFloat($('#TxtTCSPer').val().trim() == '' ? '0' : $('#TxtTCSPer').val());
    var Value = 0;
    var idDetail = jQuery("#GrdGRNDetail").getDataIDs();
    var idSummary = jQuery("#GrdGRNGrouped").getDataIDs();

    Value += parseFloat(($('#TxtCGST').val().trim() == '' ? '0' : $('#TxtCGST').val()));
    Value += parseFloat(($('#TxtSGST').val().trim() == '' ? '0' : $('#TxtSGST').val()));
    Value += parseFloat(($('#TxtIGST').val().trim() == '' ? '0' : $('#TxtIGST').val()));
    Value += parseFloat(($('#TxttotalTaxableAmt').val().trim() == '' ? '0' : $('#TxttotalTaxableAmt').val()));

    var RowTCSPEr = ((Value * TCSPer) / 100).toFixed(3);
    $('#TxtTotalTCS').val(RowTCSPEr);

}
