$(function () {

    /*$('#search-input').click(function (){
        if ($('#search-column option:selected').text()==="--SELECT--"){
            alert("Select a valid Column Name!");
            $('#search-input').prop("disabled", true);
        }else {
            $('#search-input').prop("disabled", false);
        }
    })*/
    $('#addfield-1').click(function () {
        $('#search-input-div-1').fadeIn();
    })
    $('#addfield-2').click(function () {
        $('#search-input-div-2').fadeIn();
    })
    $('#multi-loc-chck').click(function () {

        if ($(this).is(":checked")) {

            $('#multi-loc-search').show();
            $('#search-input').hide();
            $('#search-clear').hide();
            $('#search-column').hide();
        }
        else if ($(this).is(":not(:checked)")) {

            $('#multi-loc-search').hide();
            $('#search-input').show();
            $('#search-clear').show();
            $('#search-column').show();
            location.reload();
        }
    });

    $('#addfield-3').click(function () {
        $('#search-input-div-4').fadeIn();
    })
    $('#addfield-4').click(function () {
        $('#search-input-div-5').fadeIn();
    })
    $('#multi-code-chck').click(function () {
        if ($(this).is(":checked")) {

            $('#multi-code-search').show();
            $('#search-input').hide();
            $('.search-clear').hide();

            $('#search-column').hide();
        }
        else if ($(this).is(":not(:checked)")) {

            $('#multi-code-search').hide();
            $('#search-input').show();
            $('.search-clear').show();

            $('#search-column').show();
            location.reload();
        }
    });

    $('#addfield-5').click(function () {
        $('#search-input-div-8').fadeIn();
    })
    $('#addfield-6').click(function () {
        $('#search-input-div-9').fadeIn();
    })
    $('#multi-employee-chck').click(function () {

        if ($(this).is(":checked")) {

            $('#multi-employee-search').show();
            $('#search-input').hide();
            $('.search-clear').hide();

            $('#search-column').hide();
        }
        else if ($(this).is(":not(:checked)")) {

            $('#multi-employee-search').hide();
            $('#search-input').show();
            $('.search-clear').show();

            $('#search-column').show();
            location.reload();
        }
    });

    $('#addfield-7').click(function () {
        $('#search-input-div-11').fadeIn();
    })
    $('#addfield-8').click(function () {
        $('#search-input-div-12').fadeIn();
    })
    $('#multi-father-chck').click(function () {

        if ($(this).is(":checked")) {

            $('#multi-father-search').show();
            $('#search-input').hide();
            $('.search-clear').hide();

            $('#search-column').hide();
        }
        else if ($(this).is(":not(:checked)")) {

            $('#multi-father-search').hide();
            $('#search-input').show();
            $('.search-clear').show();

            $('#search-column').show();
            location.reload();
        }
    });

    $('#addfield-9').click(function () {
        $('#search-input-div-14').fadeIn();
    })
    $('#addfield-10').click(function () {
        $('#search-input-div-15').fadeIn();
    })
    $('#multi-doj-chck').click(function () {

        if ($(this).is(":checked")) {

            $('#multi-doj-search').show();
            $('#search-input').hide();
            $('.search-clear').hide();

            $('#search-column').hide();
        }
        else if ($(this).is(":not(:checked)")) {

            $('#multi-doj-search').hide();
            $('#search-input').show();
            $('.search-clear').show();

            $('#search-column').show();
            location.reload();
        }
    });

    $('#addfield-11').click(function () {
        $('#search-input-div-17').fadeIn();
    })
    $('#addfield-12').click(function () {
        $('#search-input-div-18').fadeIn();
    })
    $('#multi-department-chck').click(function () {

        if ($(this).is(":checked")) {

            $('#multi-department-search').show();
            $('#search-input').hide();
            $('.search-clear').hide();

            $('#search-column').hide();
        }
        else if ($(this).is(":not(:checked)")) {

            $('#multi-department-search').hide();
            $('#search-input').show();
            $('.search-clear').show();

            $('#search-column').show();
            location.reload();
        }
    });

    $('#addfield-13').click(function () {
        $('#search-input-div-20').fadeIn();
    })
    $('#addfield-14').click(function () {
        $('#search-input-div-21').fadeIn();
    })
    $('#multi-designation-chck').click(function () {

        if ($(this).is(":checked")) {

            $('#multi-designation-search').show();
            $('#search-input').hide();
            $('.search-clear').hide();

            $('#search-column').hide();
        }
        else if ($(this).is(":not(:checked)")) {

            $('#multi-designation-search').hide();
            $('#search-input').show();
            $('.search-clear').show();

            $('#search-column').show();
            location.reload();
        }
    });

    $('#addfield-15').click(function () {
        $('#search-input-div-23').fadeIn();
    })
    $('#addfield-16').click(function () {
        $('#search-input-div-24').fadeIn();
    })
    $('#multi-email-chck').click(function () {

        if ($(this).is(":checked")) {

            $('#multi-email-search').show();
            $('#search-input').hide();
            $('.search-clear').hide();

            $('#search-column').hide();
        }
        else if ($(this).is(":not(:checked)")) {

            $('#multi-email-search').hide();
            $('#search-input').show();
            $('.search-clear').show();

            $('#search-column').show();
            location.reload();
        }
    });

    $('#addfield-17').click(function () {
        $('#search-input-div-26').fadeIn();
    })
    $('#addfield-18').click(function () {
        $('#search-input-div-27').fadeIn();
    })
    $('#multi-ext-chck').click(function () {

        if ($(this).is(":checked")) {

            $('#multi-ext-search').show();
            $('#search-input').hide();
            $('.search-clear').hide();

            $('#search-column').hide();
        }
        else if ($(this).is(":not(:checked)")) {

            $('#multi-ext-search').hide();
            $('#search-input').show();
            $('.search-clear').show();

            $('#search-column').show();
            location.reload();
        }
    });

    $('#addfield-19').click(function () {
        $('#search-input-div-29').fadeIn();
    })
    $('#addfield-20').click(function () {
        $('#search-input-div-30').fadeIn();
    })
    $('#multi-reporting-chck').click(function () {

        if ($(this).is(":checked")) {

            $('#multi-reporting-search').show();
            $('#search-input').hide();
            $('.search-clear').hide();

            $('#search-column').hide();
        }
        else if ($(this).is(":not(:checked)")) {

            $('#multi-reporting-search').hide();
            $('#search-input').show();
            $('.search-clear').show();

            $('#search-column').show();
            location.reload();
        }
    });

    /*$('#col-1-chck').click(function(){
            if($(this).is(":checked") && $('#hide-col-chck').is(":checked")){
                $('.col-1-chck').show();
            }
            else if($(this).is(":not(:checked)") || $('#hide-col-chck').is(":not(:checked)")){

             $('.col-1-chck').hide();
            }
        });
    $('#col-2-chck').click(function(){
            if($(this).is(":checked") && $('#hide-col-chck').is(":checked")){
                $('.col-2-chck').show();
            }
            else if($(this).is(":not(:checked)") || $('#hide-col-chck').is(":not(:checked)")){

             $('.col-2-chck').hide();
            }
        });
    $('#col-3-chck').click(function(){
            if($(this).is(":checked") && $('#hide-col-chck').is(":checked")){
                $('.col-3-chck').show();
            }
            else if($(this).is(":not(:checked)") || $('#hide-col-chck').is(":not(:checked)")){

             $('.col-3-chck').hide();
            }
        });
    $('#col-4-chck').click(function(){
            if($(this).is(":checked") && $('#hide-col-chck').is(":checked")){
                $('.col-4-chck').show();
            }
            else if($(this).is(":not(:checked)") || $('#hide-col-chck').is(":not(:checked)")){

             $('.col-4-chck').hide();
            }
        });
    $('#col-5-chck').click(function(){
            if($(this).is(":checked") && $('#hide-col-chck').is(":checked")){
                $('.col-5-chck').show();
            }
            else if($(this).is(":not(:checked)") || $('#hide-col-chck').is(":not(:checked)")){

             $('.col-5-chck').hide();
            }
        });
    $('#col-6-chck').click(function(){
            if($(this).is(":checked") && $('#hide-col-chck').is(":checked")){
                $('.col-6-chck').show();
            }
            else if($(this).is(":not(:checked)") || $('#hide-col-chck').is(":not(:checked)")){

             $('.col-6-chck').hide();
            }
        });
    $('#col-7-chck').click(function(){
            if($(this).is(":checked") && $('#hide-col-chck').is(":checked")){
                $('.col-7-chck').show();
            }
            else if($(this).is(":not(:checked)") || $('#hide-col-chck').is(":not(:checked)")){

             $('.col-7-chck').hide();
            }
        });
    $('#col-8-chck').click(function(){
            if($(this).is(":checked") && $('#hide-col-chck').is(":checked")){
                $('.col-8-chck').show();
            }
            else if($(this).is(":not(:checked)") || $('#hide-col-chck').is(":not(:checked)")){

             $('.col-8-chck').hide();
            }
        });
    $('#col-9-chck').click(function(){
            if($(this).is(":checked") && $('#hide-col-chck').is(":checked")){
                $('.col-9-chck').show();
            }
            else if($(this).is(":not(:checked)") || $('#hide-col-chck').is(":not(:checked)")){

             $('.col-9-chck').hide();
            }
        });
    $('#col-11-chck').click(function(){
            if($(this).is(":checked") && $('#hide-col-chck').is(":checked")){
                $('.col-11-chck').show();
            }
            else if($(this).is(":not(:checked)") || $('#hide-col-chck').is(":not(:checked)")){

             $('.col-11-chck').hide();
            }
        });
    */
    $('.more-filters-link').click(function () {
        $('#topFilters').toggle();
        $('.rowthree').toggle();
        $('.rowfour').toggle();
        $('#view').toggle();
    });
    $('#show-12-chck').click(function () {
        if ($(this).is(":checked") && $('#hide-col-chck').is(":checked")) {
            $('.show-12-chck').show();
        }
        else if ($(this).is(":not(:checked)") || $('#hide-col-chck').is(":not(:checked)")) {

            $('.show-12-chck').hide();
        }
    });

    $('#show-10-chck').click(function () {
        if ($(this).is(":checked") && $('#hide-col-chck').is(":checked")) {
            $('.show-10-chck').show();
        }
        else if ($(this).is(":not(:checked)") || $('#hide-col-chck').is(":not(:checked)")) {

            $('.show-10-chck').hide();
        }
    });

    $('#hide-10-chck').click(function () {
        if ($(this).is(":checked") && $('#hide-col-chck').is(":checked")) {
            $('.hide-10-chck').hide();
        }
        else if ($(this).is(":not(:checked)") || $('#hide-col-chck').is(":not(:checked)")) {

            $('.hide-10-chck').show();
        }
    });

    $('.search-clear').click(function () {
        $('#search-input').val('');
        location.reload();
    });

    $('.universal-search-clear').click(function () {
        $('.searchAll').val('');
        location.reload();
    });

    /*$('#hide-col-chck').click(function(){
            if($(this).is(":checked")){
                $('#hide-col-div').show();
            }
            else if($(this).is(":not(:checked)")){

             $('#hide-col-div').hide();
            }
        });*/
    /*$checkbox = $('input[id^="col-"]');

    $checkbox.click(checkArray);
    $checkbox.click(uncheckArray);
    function checkArray(){
        var $chkArray = [];
        $chkArray = $.map($checkbox, function(el){
            if(el.checked) { return el.id };
        });
        for(var i=0;i<$chkArray.length;i++){
            $chkArray[i]="."+$chkArray[i];
        }
        $('#OK').click(function() {
        $($chkArray).each(function(index, element) {
        $(element).hide();
    });

 });
    }*/
    function uncheckArray() {
        var $unchkArray = [];
        $unchkArray = $.map($checkbox, function (el) {
            if (!el.checked) { return el.id };
        });
        for (var i = 0; i < $unchkArray.length; i++) {
            $unchkArray[i] = "." + $unchkArray[i];
        }
        $('#OK').click(function () {
            $($unchkArray).each(function (index, element) {
                $(element).show();
            });

        });
    }
});
//dummy login

$(function () {
    $("#validate").click(function () {
        var username = document.getElementById("usrname").value;
        var password = document.getElementById("psw").value;
        if (username == "username" && password == "password") {
            window.location = "#";
            return false;
        }
    });
});

/*$(function () {
    $('#search-column').change(function (){
        if ($('#search-column option:selected').text()!="--SELECT--"){
            $('#search-input').prop("disabled", false);
        }else {
            $('#search-input').prop("disabled", true);
        }
                })
    });*/


$(function () {
    $('#search-column').change(function () {
        var dropDown = document.getElementById("search-column");
        var dropDownVal = dropDown.options[dropDown.selectedIndex].text;
        console.log(dropDownVal);
    });
});

function EmployeeLink(Code) {
    alert(Code);
}

function EmployeeOnload(hide) {
    hideshowHeader(hide);
}

function hideshowHeader(type) {
    if (type == 1) {
        $('#surround').css("min-width", "100%");
        $('#surround').css("margin-left", "0px");
        $('#surround').css("margin-right", "0px");
        $('#surround').css("min-height", "100vh");
        $('#headers').css("display", "none");
        $('#design-button-show').show();
        $('#design-button-hide').hide();
    }
    else {
        $('#surround').css("min-width", "97%");
        $('#surround').css("margin-left", "1.5%");
        $('#surround').css("margin-right", "1.5%");
        $('#surround').css("min-height", "100vh");
        $('#headers').css("display", "block");
        $('#design-button-hide').show();
        $('#design-button-show').hide();
    }
}

$(function () {
    $('#design-button-hide').click(function () {
        hideshowHeader(1);
    });
    $('#design-button-show').click(function () {
        hideshowHeader(0);
    });
    $('#status').prop('selectedIndex', 1);
    $('.Fromdate').prop('disabled', true);
    $('.Todate').prop('disabled', true);
    $('#hide-col-chck').click(function () {
        if ($(this).is(":checked")) {
            $('#view').css("pointer-events", "none");
        } else if ($(this).is(":not(:checked)")) {
            $('#view').css("pointer-events", "auto");
        }
    })
});

$(function () {
    $('#search-column').change(function () {
        if ($('#search-column option:selected').text() === "Code") {
            $('#multi-code-div').show();
            $('#multi-employee-div').hide();
            $('#multi-loc-div').hide();
            $('#multi-father-div').hide();
            $('#multi-doj-div').hide();
            $('#multi-department-div').hide();
            $('#multi-designation-div').hide();
            $('#multi-email-div').hide();
            $('#multi-ext-div').hide();
            $('#multi-reporting-div').hide();

        }
        else if ($('#search-column option:selected').text() === "EmployeeName") {
            $('#multi-code-div').hide();
            $('#multi-employee-div').show();
            $('#multi-loc-div').hide();
            $('#multi-father-div').hide();
            $('#multi-doj-div').hide();
            $('#multi-department-div').hide();
            $('#multi-designation-div').hide();
            $('#multi-email-div').hide();
            $('#multi-ext-div').hide();
            $('#multi-reporting-div').hide();
        }
        else if ($('#search-column option:selected').text() === "LOCATION_NAME") {
            $('#multi-code-div').hide();
            $('#multi-employee-div').hide();
            $('#multi-loc-div').show();
            $('#multi-father-div').hide();
            $('#multi-doj-div').hide();
            $('#multi-department-div').hide();
            $('#multi-designation-div').hide();
            $('#multi-email-div').hide();
            $('#multi-ext-div').hide();
            $('#multi-reporting-div').hide();
        }
        else if ($('#search-column option:selected').text() === "FATHER_NAME") {
            $('#multi-code-div').hide();
            $('#multi-employee-div').hide();
            $('#multi-loc-div').hide();
            $('#multi-father-div').show();
            $('#multi-doj-div').hide();
            $('#multi-department-div').hide();
            $('#multi-designation-div').hide();
            $('#multi-email-div').hide();
            $('#multi-ext-div').hide();
            $('#multi-reporting-div').hide();
        }
        else if ($('#search-column option:selected').text() === "DOJ") {
            $('#multi-code-div').hide();
            $('#multi-employee-div').hide();
            $('#multi-loc-div').hide();
            $('#multi-father-div').hide();
            $('#multi-doj-div').show();
            $('#multi-department-div').hide();
            $('#multi-designation-div').hide();
            $('#multi-email-div').hide();
            $('#multi-ext-div').hide();
            $('#multi-reporting-div').hide();
        }
        else if ($('#search-column option:selected').text() === "DEPARTMENT_NAME") {
            $('#multi-code-div').hide();
            $('#multi-employee-div').hide();
            $('#multi-loc-div').hide();
            $('#multi-father-div').hide();
            $('#multi-doj-div').hide();
            $('#multi-department-div').show();
            $('#multi-designation-div').hide();
            $('#multi-email-div').hide();
            $('#multi-ext-div').hide();
            $('#multi-reporting-div').hide();
        }
        else if ($('#search-column option:selected').text() === "DESIGNATION_NAME") {
            $('#multi-code-div').hide();
            $('#multi-employee-div').hide();
            $('#multi-loc-div').hide();
            $('#multi-father-div').hide();
            $('#multi-doj-div').hide();
            $('#multi-department-div').hide();
            $('#multi-designation-div').show();
            $('#multi-email-div').hide();
            $('#multi-ext-div').hide();
            $('#multi-reporting-div').hide();
        }
        else if ($('#search-column option:selected').text() === "E_MAIL") {
            $('#multi-code-div').hide();
            $('#multi-employee-div').hide();
            $('#multi-loc-div').hide();
            $('#multi-father-div').hide();
            $('#multi-doj-div').hide();
            $('#multi-department-div').hide();
            $('#multi-designation-div').hide();
            $('#multi-email-div').show();
            $('#multi-ext-div').hide();
            $('#multi-reporting-div').hide();
        }
        else if ($('#search-column option:selected').text() === "ContactExtNo") {
            $('#multi-code-div').hide();
            $('#multi-employee-div').hide();
            $('#multi-loc-div').hide();
            $('#multi-father-div').hide();
            $('#multi-doj-div').hide();
            $('#multi-department-div').hide();
            $('#multi-designation-div').hide();
            $('#multi-email-div').hide();
            $('#multi-ext-div').show();
            $('#multi-reporting-div').hide();
        }
        else if ($('#search-column option:selected').text() === "Reporting_TO") {
            $('#multi-code-div').hide();
            $('#multi-employee-div').hide();
            $('#multi-loc-div').hide();
            $('#multi-father-div').hide();
            $('#multi-doj-div').hide();
            $('#multi-department-div').hide();
            $('#multi-designation-div').hide();
            $('#multi-email-div').hide();
            $('#multi-ext-div').hide();
            $('#multi-reporting-div').show();
        }
    })
});


$(function () {
    /*$('#search-input').keyup(function (){
        if($(this).val()){
            
            $('.search-clear').show();
        } else if(!$(this).val()){
            
            $('.search-clear').hide();
        }
    });*/
    $('#searchAll').keyup(function () {
        if ($(this).val()) {

            $('.universal-search-clear').show();
        } else if (!$(this).val()) {

            $('.universal-search-clear').hide();
        }
    });
    /*$('#search-column').change( function (){
        if($('#searchAll').val()){
            
        }
        else if (!$('#searchAll').val()){
            
        }
    })*/
    /*$('input[id^="si-"]').keyup(function (){
        if($(this).val()){
            $('#search-input').prop('disabled', true);
        } else if(!$(this).val()){
            $('#search-input').prop('disabled', false);
        }
        });*/
});

/*$(function Print() {
        $('#print-button').click(function () {

        var grid = document.getElementById("tblone");
        //Reference the CheckBoxes in Table.
        var checkBoxes = grid.getElementsByTagName("INPUT");
        divContents1 ="";
        //Loop through the CheckBoxes.
        for (var i = 0; i < checkBoxes.length; i++) {
            if (checkBoxes[i].checked) {
                var row = checkBoxes[i].parentNode.parentNode;

                 divContents1 += '<tr>';
                 divContents1 += '<td style="border: 1px solid black;">';
                 divContents1 += row.cells[1].innerHTML;
                 divContents1 += '</td>';
                 divContents1 += '<td style="border: 1px solid black;">';
                 divContents1 += row.cells[2].innerHTML;
                 divContents1 += '</td>';
                 divContents1 += '<td style="border: 1px solid black;">';
                 divContents1 += row.cells[3].innerHTML;
                 divContents1 += '</td>';
                 divContents1 += '<td style="border: 1px solid black;">';
                 divContents1 += row.cells[4].innerHTML;
                 divContents1 += '</td>';
                 divContents1 += '<td style="border: 1px solid black;">';
                 divContents1 += row.cells[5].innerHTML;
                 divContents1 += '</td>';
                 divContents1 += '<td style="border: 1px solid black;">';
                 divContents1 += row.cells[6].innerHTML;
                 divContents1 += '</td>';
                 divContents1 += '<td style="border: 1px solid black;">';
                 divContents1 += row.cells[7].innerHTML;
                 divContents1 += '</td>';
                 divContents1 += '<td style="border: 1px solid black;">';
                 divContents1 += row.cells[8].innerHTML;
                 divContents1 += '</td>';
                 divContents1 += '<td style="border: 1px solid black;">';
                 divContents1 += row.cells[10].innerHTML;
                 divContents1 += '</td>';
                 divContents1 +='</tr>';
                 
                

            }
        }

                var a = window.open('', '', 'height=750, width=750');
                a.document.write('<html>');
                a.document.write('<style type="text/css" media="print"> @page {size:  auto; margin: 0mm;}html{background-color: #FFFFFF; margin: 0px;}table{margin: 0mm;font-size:16px !important;font-family:Calibri !important;}</style>'); 
                a.document.write('<body>');
                a.document.write('<table style="border: 1px solid black !important;">');
                a.document.write('<tr>')
                a.document.write('<th>Code')
                a.document.write('</th>')
                a.document.write('<th>Employee')
                a.document.write('</th>')
                a.document.write('<th>Location')
                a.document.write('</th>')
                a.document.write('<th>Father Name')
                a.document.write('</th>')
                a.document.write('<th>DOJ')
                a.document.write('</th>')
                a.document.write('<th>Department')
                a.document.write('</th>')
                a.document.write('<th>Designation')
                a.document.write('</th>')
                a.document.write('<th>Email ID')
                a.document.write('</th>')
                a.document.write('<th>Ext. No.')
                a.document.write('</th>')
                a.document.write('</tr>')
                a.document.write(divContents1);
                a.document.write('</table>');
                a.document.write('</body></html>');
                a.document.close();
                a.print();
});
        });*/
/*$(function () {
    $('th').click(function() {
        $('#hide-col-chck').prop('disabled', true);
        $('input[id^="col-"][id$="-chck"]').prop('disabled', true);
    })
});*/

/*$(function () {
        $("#hide-col-chck").click(function () {
            if ($(this).is(":checked")) {
                $('th').css("pointer-events","none");
                $('#print-button').css("pointer-events","none");
            }
            else {
                $('th').css("pointer-events","auto");
                $('#print-button').css("pointer-events","auto");
                
            }
        });
    });*/

/*$(function () {
        $('input[id^="col-"][id$="-chck"]').click(function () {
            if ($(this).is(":checked")) {
                $('th').css("pointer-events","none");
                $('#print-button').css("pointer-events","none");

            }
            else {
                $('th').css("pointer-events","auto");
                $('#print-button').css("pointer-events","auto");
            }
        });
    });*/

/*$(function selectAll () {
    $('#select-all-1').on('click',function(){
        if(this.checked){
            $('.print-checkbox-1').each(function(){
                this.checked = true;
            });
        }else{
             $('.print-checkbox-1').each(function(){
                this.checked = false;
            });
        }
    });
    });
*/
$('.print-checkbox-1').on('click', function () {
    if ($('.print-checkbox-1:checked').length == $('.print-checkbox-1').length) {
        $('#select-all-1').prop('checked', true);
    } else {
        $('#select-all-1').prop('checked', false);
    }
});

$(function checkbox() {
    $('#codeHeader').click();
    $('#codeHeader').click();
    $('input[id^="col-"][id$="-chck"]').each(function () {
        this.checked = true;
    });
    $('input[id^="show-"][id$="-chck"]').each(function () {
        this.checked = false;
    });
    $('input[id^="multi-"][id$="-chck"]').each(function () {
        this.checked = false;
    });
    $('#hide-col-chck').each(function () {
        this.checked = false;
    });
    $('#select-all-1').each(function () {
        this.checked = false;
    });
    $('.print-checkbox-1').each(function () {
        this.checked = false;
    });
});

/*$(function Print(){
    $('#print-button').click(function (){
        var grid = document.getElementById("tblone");
        //Reference the CheckBoxes in Table.
        var checkBoxes = grid.getElementsByTagName("INPUT");
        divContents1 ="";
        //Loop through the CheckBoxes.
        for (var i = 0; i < checkBoxes.length; i++) {
            if (checkBoxes[i].checked) {
                var row = checkBoxes[i].parentNode.parentNode;

                 divContents1 += '<tr>';
                 divContents1 += '<td style="border: 1px solid black;">';
                 divContents1 += row.cells[1].innerHTML;
                 divContents1 += '</td>';
                 divContents1 += '<td style="border: 1px solid black;">';
                 divContents1 += row.cells[2].innerHTML;
                 divContents1 += '</td>';
                 divContents1 += '<td style="border: 1px solid black;">';
                 divContents1 += row.cells[3].innerHTML;
                 divContents1 += '</td>';
                 divContents1 += '<td style="border: 1px solid black;">';
                 divContents1 += row.cells[4].innerHTML;
                 divContents1 += '</td>';
                 divContents1 += '<td style="border: 1px solid black;">';
                 divContents1 += row.cells[5].innerHTML;
                 divContents1 += '</td>';
                 divContents1 += '<td style="border: 1px solid black;">';
                 divContents1 += row.cells[6].innerHTML;
                 divContents1 += '</td>';
                 divContents1 += '<td style="border: 1px solid black;">';
                 divContents1 += row.cells[7].innerHTML;
                 divContents1 += '</td>';
                 divContents1 += '<td style="border: 1px solid black;">';
                 divContents1 += row.cells[8].innerHTML;
                 divContents1 += '</td>';
                 divContents1 += '<td style="border: 1px solid black;">';
                 divContents1 += row.cells[10].innerHTML;
                 divContents1 += '</td>';
                 divContents1 +='</tr>';
                 
                

            }
        }

                var a = window.open('', '', 'height=500, width=1000');
                a.document.write('<html>');
                a.document.write('<style type="text/css" media="print"> @page {size:  auto; margin: 0mm;}html{background-color: #FFFFFF; margin: 0px;}table{margin: 0mm;font-size:16px !important;font-family:Calibri !important;}</style>'); 
                a.document.write('<body>');
                a.document.write('<table style="border: 1px solid black !important;">');
                a.document.write('<tr>')
                a.document.write('<th>Code')
                a.document.write('</th>')
                a.document.write('<th>Employee')
                a.document.write('</th>')
                a.document.write('<th>Location')
                a.document.write('</th>')
                a.document.write('<th>Father Name')
                a.document.write('</th>')
                a.document.write('<th>DOJ')
                a.document.write('</th>')
                a.document.write('<th>Department')
                a.document.write('</th>')
                a.document.write('<th>Designation')
                a.document.write('</th>')
                a.document.write('<th>Email ID')
                a.document.write('</th>')
                a.document.write('<th>Ext. No.')
                a.document.write('</th>')
                a.document.write('</tr>')
                a.document.write(divContents1);
                a.document.write('</table>');
                a.document.write('</body></html>');
                a.document.close();
                a.print();
    })
});
*/
$(function handlingDates() {
    /*Date.prototype.toDateInputValue = (function() {
    var local = new Date(this);
    local.setMinutes(this.getMinutes() - this.getTimezoneOffset());
    return local.toJSON().slice(0,10);
    });
    var sixmonths = new Date(new Date().getTime() - 24 * 60 * 60 * 1000 * 180);

    // Set values
    $(".Fromdate").val(getFormattedDate(sixmonths));

    // Get date formatted as YYYY-MM-DD
    function getFormattedDate (date) {
    return date.getFullYear()
        + "-"
        + ("0" + (date.getMonth() + 1)).slice(-2)
        + "-"
        + ("0" + date.getDate()).slice(-2);
    }
    $('.Todate').val(new Date().toDateInputValue());
    */
    $('#status').click(function () {
        if ($('#status option:selected').text() === "Inactive") {
            $('.Fromdate').prop('disabled', false);
            $('.Todate').prop('disabled', false);

        }
        else if ($('#status option:selected').text() === "Active") {
            $('.Fromdate').prop('disabled', true);
            $('.Todate').prop('disabled', true);
        }
    });
});


$(function () {
    $('#TDate').datepicker("setDate", 1).datepicker("option", "maxDate", "new Date()");
    $('#FDate').datepicker("setDate", -180).datepicker("option", "maxDate", "-2d");
})