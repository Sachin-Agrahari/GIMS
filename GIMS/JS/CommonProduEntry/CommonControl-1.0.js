function MasterOpenPop(URL) {
    //  args.Width = args.Width || "1150px";


    $dialog = $('<div id="DialogPOP" ></div>')
    .html('<iframe style="border: 0px; " src="' + URL + '" width="100%" height="100%" align="center"></iframe>')
    .dialog({
        autoOpen: false,
        modal: false,
        resizable: true,
        position: ['center', 'center'],
        height: 590,
        width: '700px',
        title: "",
    });

    $dialog.dialog('open').prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
}

function MasterOpenPop_WithoutDialog(URL) {
    window.open(URL, 'Report', 'width=700,height=500,left=50,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');
}

function ReplaceText(Text) {
    var ChangeChk = " <div class='dropdown'>";
    ChangeChk += " <button class='dropbtn'>" + Text + "</button> ";
    ChangeChk += " <div class='dropdown-content'> ";
    ChangeChk += "  <a href='#'>Link 1</a>   ";
    ChangeChk += " </div>";
    ChangeChk += "</div> ";
}


function Frm_MasterPartyCheck(Compcode, party, Date, FormType, hideControl) {

    $.ajax(
    {
        type: "GET",
        url: "/GGWebService.asmx/Check_PartyStatus",
        contentType: "application/json; charset=utf-8",
        async: false,
        data: { Compcode: JSON.stringify(Compcode), party: JSON.stringify(party), Date: JSON.stringify(Date), FormType: JSON.stringify(FormType) },
        dataType: "json",
        success: function (response) {
            if (response.d != "") {
                alert(response.d);
                if (hideControl != "") {
                    $("#" + hideControl).hide();
                }
            }
            else {
                $("#" + hideControl).show();
            }
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });

}