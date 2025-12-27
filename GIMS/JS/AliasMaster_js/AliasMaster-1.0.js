var URL = "AliasMaster.aspx";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;
var CheckBoxType = "Checkbox";
$(document).ready(function () {
    $(document).ajaxStart(function () {
        $("#wait").css("display", "block");
    });
    $(document).ajaxComplete(function () {
        $("#wait").css("display", "none");
    });
   
    $("#btnUpdate").hide();
    $("#btnCancel").hide();

    $("#btnCancel").click(function () {
        window.location.reload();
    })

    $("#btnUpdate").click(function () {
        var _DDLBuyer = $("#_DDLBuyer").find('option:selected').val();
        var _DDLBuyerTo = $("#_DDLBuyerTo").find('option:selected').val();
        var _DDLStyle = $("#_DDLStyle").find('option:selected').val();
        var _DDLStyleTo = $("#_DDLStyleTo").find('option:selected').val();
        var _DDLParty = $("#_DDLParty").find('option:selected').val();
        var _DDLPartyTo = $("#_DDLPartyTo").find('option:selected').val();
        var Compcode = $("#DDLPremises").find('option:selected').val();
        var HAliasID = $("#HAliasID").val();
        if (ChkData(_DDLBuyer) || ChkData(_DDLBuyerTo) || ChkData(_DDLStyle) || ChkData(_DDLStyleTo) || ChkData(_DDLParty) || ChkData(_DDLPartyTo)) {
            $.ajax({
                type: 'POST',
                url: URL + "/UpdateRecord",
                data: "{Compcode:" + JSON.stringify(Compcode) +
                    ",Buyer:" + JSON.stringify(_DDLBuyer) +
                    ",BuyerTo:" + JSON.stringify(_DDLBuyerTo) +
                    ",Style:" + JSON.stringify(_DDLStyle) +
                    ",StyleTo:" + JSON.stringify(_DDLStyleTo) +
                    ",Party:" + JSON.stringify(_DDLParty) +
                    ",PartyTo:" + JSON.stringify(_DDLPartyTo) +
                    ",AliasID:" + JSON.stringify(HAliasID) +
                    "}",
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (response) {
                    alert(response.d);
                    BindGrid();
                },
                error: function (textStatus, errorThrown) {
                    alertWithoutNotice('Something Going Wrong  !');
                }
            });
        }
    })
    
    $("#btnSave").click(function () {
        var _DDLBuyer = $("#_DDLBuyer").find('option:selected').val();
        var _DDLBuyerTo = $("#_DDLBuyerTo").find('option:selected').val();
        var _DDLStyle = $("#_DDLStyle").find('option:selected').val();
        var _DDLStyleTo = $("#_DDLStyleTo").find('option:selected').val();
        var _DDLParty = $("#_DDLParty").find('option:selected').val();
        var _DDLPartyTo = $("#_DDLPartyTo").find('option:selected').val();
        var Compcode = $("#DDLPremises").find('option:selected').val();

        if (ChkData(_DDLBuyer) || ChkData(_DDLBuyerTo) || ChkData(_DDLStyle) || ChkData(_DDLStyleTo) || ChkData(_DDLParty) || ChkData(_DDLPartyTo)) {
            $.ajax({
                type: 'POST',
                url: URL + "/SaveRecord",
                data: "{Compcode:" + JSON.stringify(Compcode) +
                    ",Buyer:" + JSON.stringify(_DDLBuyer) +
                    ",BuyerTo:" + JSON.stringify(_DDLBuyerTo) +
                    ",Style:" + JSON.stringify(_DDLStyle) +
                    ",StyleTo:" + JSON.stringify(_DDLStyleTo) +
                    ",Party:" + JSON.stringify(_DDLParty) +
                    ",PartyTo:" + JSON.stringify(_DDLPartyTo) +
                    "}",
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (response) {
                    alert(response.d);
                    BindGrid();
                },
                error: function (textStatus, errorThrown) {
                    alertWithoutNotice('Something Going Wrong  !');
                }
            });
        }
    })

    BindCommonDropDown('DDLPremises', '', 3, '', '');
    $('#DDLPremises').change(function () {
        BindCommonDropDown('_DDLBuyer', '_txtBuyer', 1, '', '');
        BindCommonDropDown('_DDLBuyerTo', '_txtBuyerTo', 1, '', '');
        BindGrid();
    });

    BindCommonDropDown('_DDLBuyer', '_txtBuyer', 1, '', '');
    $("#_txtBuyer").bind("click", function (e) {
        ExpandDropdown("#_DDLBuyer", "#_txtBuyer", 'Buyer');
    });
    $("#_txtBuyer").bind("keyup", function (e) {
        BindCommonDropDown('_DDLBuyer', '_txtBuyer', 1, '', '');
        ExpandDropdown("#_DDLBuyer", "#_txtBuyer", 'Buyer');
    });
    $('#_DDLBuyer').change(function () {        
        $("#_txtBuyer").val($(this).find('option:selected').text());
        BindAtChange('Buyer', '', '', '');
    });

    $("#_txtStyle").bind("click", function (e) {
        ExpandDropdown("#_DDLStyle", "#_txtStyle", 'Style');
    });
    $("#_txtStyle").bind("keyup", function (e) {
       var DependValue = $('#_DDLBuyer').find('option:selected').val();
        BindCommonDropDown('_DDLStyle', '_txtStyle', 2, DependValue, '');
        ExpandDropdown("#_DDLStyle", "#_txtStyle", 'Style');
    });

    BindCommonDropDown('_DDLParty', '_txtParty', 0, '', '');
    $("#_txtParty").bind("click", function (e) {
        ExpandDropdown("#_DDLParty", "#_txtParty", 'Party');
    });
    $("#_txtParty").bind("keyup", function (e) {
        BindCommonDropDown('_DDLParty', '_txtParty', 0, '', '');
        ExpandDropdown("#_DDLParty", "#_txtParty", 'Party');
    });


    BindCommonDropDown('_DDLBuyerTo', '_txtBuyerTo', 1, '', '');
    $("#_txtBuyerTo").bind("click", function (e) {
        ExpandDropdown("#_DDLBuyerTo", "#_txtBuyerTo", 'BuyerTo');
    });
    $("#_txtBuyer").bind("keyup", function (e) {
        var DependValue = $('#_DDLBuyerTo').find('option:selected').val();
        BindCommonDropDown('_DDLBuyerTo', '_txtBuyerTo', 1, '', '');
        ExpandDropdown("#_DDLBuyerTo", "#_txtBuyerTo", 'BuyerTo');
    });
    $('#_DDLBuyerTo').change(function () {        
        $('#_DDLBuyerTo').attr('title', $(this).find('option:selected').text());
        BindAtChange('BuyerTo', '', '', '');
    });
    $("#_txtStyleTo").bind("click", function (e) {
        ExpandDropdown("#_DDLStyleTo", "#_txtStyleTo", 'Style');
    });
    $("#_txtStyleTo").bind("keyup", function (e) {
        BindCommonDropDown('_DDLStyleTo', '_txtStyleTo', 2, '', '');
        ExpandDropdown("#_DDLStyleTo", "#_txtStyleTo", 'Style');
    });

    BindCommonDropDown('_DDLPartyTo', '_txtPartyTo', 0, '', '');
    $("#_txtPartyTo").bind("click", function (e) {
        ExpandDropdown("#_DDLPartyTo", "#_txtPartyTo", 'Party');
    });
    $("#_txtPartyTo").bind("keyup", function (e) {
        BindCommonDropDown('_DDLPartyTo', '_txtPartyTo', 0, '', '');
        ExpandDropdown("#_DDLPartyTo", "#_txtPartyTo", 'Party');
    });
    BindGrid();
});

function ChkData(v) {
    if (v == "" || v == "0")
        return false;
    else
        return true;
}

$(document).click(function (e) {
    if (e.target.nodeName == 'TD' || e.target.className == 'MainDiv' || e.target.className == 'ui-jqgrid-bdiv')
        $(".MainDdl").slideUp();
});

function BindCommonDropDown(DDLCtr, TxtCtrl, Bindtype, Dependval, SelValue) {

    var FilterValue = "";
    if (TxtCtrl !="")
        FilterValue = ($("#" + TxtCtrl).val() == '-Select-' ? "" : $("#" + TxtCtrl).val());

    var Compcode = "";
    if (Bindtype == "1" || Bindtype == "2")
        Compcode = $("#DDLPremises").find('option:selected').val();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindCommonDownControl",
        contentType: "application/json; charset=utf-8",
        data: {
            BindType: JSON.stringify(Bindtype), FilterValue: JSON.stringify(FilterValue)
                , Dependval: JSON.stringify(Dependval), Compcode: JSON.stringify(Compcode)
        },
        dataType: "json",
        async: true, // Back Space problem load error page when false it
        success: function (response) {

            $('#' + DDLCtr).find('option').remove();
            var c = 0;
            if (TxtCtrl != "" && (SelValue == '' || SelValue == '0'))
                $('#' + DDLCtr).append($("<option ></option>").attr("value", "0").text("-Select-"));
            else
                c = 1;

            $.each(response.d, function () {

                if (SelValue == this.DataId || c == 1) {
                    $('#' + DDLCtr).append($("<option selected='selected' title='" + this.Title + "'></option>").attr("value", this.DataId).text(this.DataValue));
                    c = 0;
                }
                else
                    $('#' + DDLCtr).append($("<option title='" + this.Title + "'></option>").attr("value", this.DataId).text(this.DataValue));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}

function BindGrid() {

    var Compcode = $("#DDLPremises").find('option:selected').val();

    $('#GrdAliasMaster').jqGrid('GridUnload')
    $("#GrdAliasMaster").jqGrid({
        url: URL + "/BindGrid",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            Compcode: Compcode
        },
        colNames: ['Buyer', 'Buyer Alias', 'Style', 'Style Alias', 'Party', 'Party Alias', '', '', '', '', '', '', ''],
        colModel: [
                    { name: 'Buyer', index: 'Buyer', align: 'left', width: 80 },
                    { name: 'BuyerAlias', index: 'BuyerAlias', align: 'left', width: 100 },
                    { name: 'STYLE', index: 'STYLE', align: 'left', width: 100 },
                    { name: 'StyleAlias', index: 'StyleAlias', align: 'left', width: 80 },
                    { name: 'Party', index: 'Party', align: 'left', width: 80 },
                    { name: 'PartyAlias', index: 'PartyAlias', align: 'left', width: 80 },
                    { name: 'BuyerID', index: 'BuyerID', align: 'left', width: 80, hidden: true },
                    { name: 'BuyerAliasID', index: 'BuyerAliasID', align: 'left', width: 100, hidden: true },
                    { name: 'StyleID', index: 'StyleID', align: 'center', width: 60, hidden: true },
                    { name: 'StyleAliasID', index: 'StyleAliasID', align: 'right', width: 40, hidden: true },
                    { name: 'PartyID', index: 'PartyID', align: 'right', width: 40, hidden: true },
                    { name: 'PartyAliasID', index: 'PartyAliasID', align: 'right', width: 40, hidden: true },
                    { name: 'AliasID', index: 'AliasID', align: 'right', width: 40, hidden: true },

        ],
        pager: '#GrdAliasMasterDetailpaging',
        height: 300,
        width: 1050,
        rowNum: 1000,
        rowList: [1000, 2000, 5000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: false },
        loadComplete: function () {
         
        },
        ondblClickRow: function (rowId) {
            var rowData = jQuery(this).getRowData(rowId);
            var BuyerID = rowData['BuyerID'];
            var BuyerAliasID = rowData['BuyerAliasID'];
            var StyleID = rowData['StyleID'];
            var StyleAliasID = rowData['StyleAliasID'];
            var PartyID = rowData['PartyID'];
            var PartyAliasID = rowData['PartyAliasID'];

            $("#HAliasID").val(rowData['AliasID']);
            $("#btnUpdate").show();
            $("#btnCancel").show();
            $("#btnSave").hide();

            if (BuyerID != "" && BuyerID != "0") {
                $("#_txtBuyer").val(rowData['Buyer']);
                BindCommonDropDown('_DDLBuyer', '_txtBuyer', 1, '', BuyerID);
            }

   
                $("#_txtBuyerTo").val(rowData['BuyerAlias']);
                BindCommonDropDown('_DDLBuyerTo', '_txtBuyerTo', 1, '', BuyerAliasID);

                $("#_txtParty").val(rowData['Party']);
                BindCommonDropDown('_DDLParty', '_txtParty', 0, '', PartyID);

                $("#_txtPartyTo").val(rowData['PartyAlias']);
                BindCommonDropDown('_DDLPartyTo', '_txtPartyTo', 0, '', PartyAliasID);
            
            if (StyleID != "" && StyleID != "0")
                BindAtChange('Buyer', rowData['STYLE'], BuyerID, StyleID);

            if (StyleAliasID != "" && StyleAliasID != "0")
                BindAtChange('BuyerTo', rowData['StyleAlias'], BuyerAliasID, StyleAliasID);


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
  //  jQuery("#GrdAliasMasterDetail").jqGrid('filterToolbar', { autosearch: true, reloadAfterSubmit: false, stringResult: true, searchOnEnter: false, defaultSearch: "cn" });

}

function ExpandDropdown(DDlCtrl, TxtCtrl, FunType) {
    setTimeout(function () {
        $("#Clone1").remove();

        var $target = $(DDlCtrl);// $("#DDLParty");
        var $clone = $target.clone().removeAttr('id');
        $clone.prop({ id: "Clone1", name: "Clone1" });
        $target.prop({ id: $(DDlCtrl).attr('id'), name: $(DDlCtrl).attr('id') });

        $clone.val($target.val()).css({
            overflow: "auto",
            position: 'absolute',
            'z-index': 9999,
            left: $target.offset().left,
            top: $target.offset().top + $target.outerHeight(),
            width: $target.outerWidth() + 50,
            height: "300px"
        }).attr('size', $clone.find('option').length > 10 ? 10 : $clone.find('option').length).change(function () {
            $target.val($clone.val());
            $(TxtCtrl).val($clone.find('option:selected').text());
            BindAtChange(FunType,'','','');
            return false;

        }).on('click blur', function () {
            //var thisIndex = $(TxtCtrl).index('input:text');
            //var next = thisIndex + 1;
            //var nextElemId = $('input:text').eq(next).attr('id');
            //$('#' + nextElemId).focus();



            $(this).remove();
        }).on('click keypress', function () {
            $target.val($clone.val());
            $(TxtCtrl).val($clone.find('option:selected').text());
            BindAtChange(FunType,'','','');
            $(this).remove();
            return false;
        });
        $('body').append($clone);

        $(TxtCtrl).keypress(function (e) {
            if (e.which == 0) {
                $clone.focus();
            }
        });

        $clone.keypress(function (e) {
            if (e.which == 8) {
                $(TxtCtrl).focus();
            }
        });


    }, 100);
}

function BindAtChange(Type, SelectText, DependValue, SelectValue) {
    if (Type == 'Buyer') {
      
        $("#_txtStyle").val(SelectText);
        if (DependValue == '')
            DependValue = $('#_DDLBuyer').find('option:selected').val();

        BindCommonDropDown('_DDLStyle', '_txtStyle', 2, DependValue, SelectValue);
    }

    if (Type == 'BuyerTo') {
        $("#_txtStyleTo").val(SelectText);
        if (DependValue == '')
            DependValue = $('#_DDLBuyerTo').find('option:selected').val();

        BindCommonDropDown('_DDLStyleTo', '_txtStyleTo', 2, DependValue, SelectValue);
    }
}


