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


function DeleteAlertSwal(res) {
    Swal.fire({
        icon: 'success',
        title: res,
        title: 'Success',
        text: 'The record has been deleted from the system.',
        confirmButtonText: 'OK'
    });
}



function SavedAlertSwal(res) {
    Swal.fire({
        icon: 'success',
        title: res,
        text: 'The record has been Saved from the system.',
        confirmButtonText: 'OK'
    });
}

function AlertSwal(res) {
    Swal.fire({
        icon: "error",
        title: res,
    });
}

function AlertSwalReturnValue(res) {
    Swal.fire({
        icon: "error",
        text: res,
    });
}

function SavedAlertSwalWitFunction(message, URL) {
    Swal.fire({
        icon: 'success',
        title: 'Success!',
        text: message,
        confirmButtonText: 'OK'
    }).then((result) => {
        if (result.isConfirmed) {
            window.location.href = URL;
        }
    });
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

function onlyNumbers(e) {
    var keynum;
    var keychar;

    if (window.event) {  //IE
        keynum = e.keyCode;
    }
    if (e.which) { //Netscape/Firefox/Opera
        keynum = e.which;
    }
    if ((keynum == 8 || keynum == 9 || keynum == 46 || (keynum >= 35 && keynum <= 40) ||
        (event.keyCode >= 96 && event.keyCode <= 105))) return true;

    if (keynum == 110 || keynum == 190) {
        var checkdot = document.getElementById('price').value;
        var i = 0;
        for (i = 0; i < checkdot.length; i++) {
            if (checkdot[i] == '.') return false;
        }
        if (checkdot.length == 0) document.getElementById('price').value = '0';
        return true;
    }
    keychar = String.fromCharCode(keynum);

    return !isNaN(keychar);
}

function Getdate() {
    var date = new Date();
    var day = date.getDate();
    var month = date.getMonth() + 1;
    var year = date.getFullYear();
    return year + '-' + (month < 10 ? '0' + month : month) + '-' + (day < 10 ? '0' + day : day);
}

function SetPageing(currentPage, generateFunction, totalPages, SecondFUnction, PageID) {
    if (SecondFUnction != '') {
        var generateOnClick = (pageNumber, additionalParam = '') => {
            return `onclick="${generateFunction}(${SecondFUnction},${pageNumber}, '${additionalParam}')"`;
        };
    }
    else {
        var generateOnClick = (pageNumber, additionalParam = '') => {
            return `onclick="${generateFunction}(${pageNumber}, '${additionalParam}')"`;
        };
    }

    const paginationContainer = document.getElementById(PageID);
    paginationContainer.innerHTML = '';

    if (currentPage > 1) {
        paginationContainer.innerHTML += `
            <li class="page-item">
                <a style="background-color:#12A1D1" class="page-link text-white" ${generateOnClick(1)} aria-label="First">
                    <span aria-hidden="true">First</span>
                </a>
            </li>
            <li class="page-item">
                <a style="background-color:#12A1D1" class="page-link text-white" ${generateOnClick(currentPage - 1)} aria-label="Previous">
                    <span aria-hidden="true">Previous</span>
                </a>
            </li>`;
    }

    var Tonumber = totalPages > 5 ? (parseInt(currentPage) + 2) : totalPages;
    var StartIndex = currentPage - 2 < 1 ? 1 : currentPage - 2;

    for (let i = StartIndex; i <= Tonumber; i++) {
        paginationContainer.innerHTML += `
            <li style="min-width:40px;" class="page-item ${i === currentPage ? 'active' : ''}">
                <a class="page-link" ${generateOnClick(i)}>${i}</a>
            </li>`;
    }

    if (currentPage < totalPages) {
        paginationContainer.innerHTML += `
            <li class="page-item text-white">
                <a style="background-color:#12A1D1" class="page-link text-white" ${generateOnClick(currentPage + 1)} aria-label="Next">
                    <span aria-hidden="true">Next</span>
                </a>
            </li>
            <li class="page-item">
                <a style="background-color:#12A1D1" class="page-link text-white" ${generateOnClick(totalPages)} aria-label="Last">
                    <span aria-hidden="true">Last</span>
                </a>
            </li>`;
    }
}
