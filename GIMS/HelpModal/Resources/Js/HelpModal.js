var screenImg = "Resources/Img/";

/*$(window).on('load',function(){
        $('#myModal').modal('show');
        
    });
*/
$(document).ready(function(){
    /*$("#orderBreakupBtn").click(changeImage2);
    $("#orderBreakupBtn").click(swap_orderBreakup);
    $("#sizeBreakupBtn").click(changeImage3);
    $("#sizeBreakupBtn").click(swap_sizeBreakup);
    $("#summaryReportBtn").click(changeImage4);
    $("#summaryReportBtn").click(swap_summaryReport);
    $("#detailReportBtn").click(changeImage5);
    $("#detailReportBtn").click(swap_detailReport);
    $("#budgetBtn").click(changeImage6);
    $("#budgetBtn").click(swap_budget);
    $("#BOMBtn").click(changeImage7);
    $("#BOMBtn").click(swap_BOM);
    $("#statusUpdateBtn").click(changeImage8);
    $("#statusUpdateBtn").click(swap_statusUpdate);
  $("#orderBreakupBtn").click(function(){
    $("#myModal").modal();
  });
  $("#sizeBreakupBtn").click(function(){
    $("#myModal").modal();
  });
  $("#summaryReportBtn").click(function(){
    $("#myModal").modal();
  });
  $("#detailReportBtn").click(function(){
    $("#myModal").modal();
  });
  $("#budgetBtn").click(function(){
    $("#myModal").modal();
  });
  $("#BOMBtn").click(function(){
    $("#myModal").modal();
  });
  $("#statusUpdateBtn").click(function(){
    $("#myModal").modal();
  });
  */
      $('#newbuyerorderscroll2title').load('doc1.html #buyerOrderTitle2');
      $('#newbuyerorderscroll3title').load('doc1.html #buyerOrderTitle3');
      $('#newbuyerorderscroll4title').load('doc1.html #buyerOrderTitle4');
      $('#newbuyerorderscroll5title').load('doc1.html #buyerOrderTitle5');
      $('#newbuyerorderscroll6title').load('doc1.html #buyerOrderTitle6');
      $('#newbuyerorderscroll7title').load('doc1.html #BOMTitle');

      $('#newbuyerorderscroll2content').load('doc1.html #buyerOrderContent2');
      $('#newbuyerorderscroll3contenta').load('doc1.html #buyerOrderContent3a');
      $('#newbuyerorderscroll3contentb').load('doc1.html #buyerOrderContent3b');
      $('#newbuyerorderscroll4content').load('doc1.html #buyerOrderContent4');
      $('#newbuyerorderscroll5content').load('doc1.html #buyerOrderContent5');
      $('#newbuyerorderscroll6content').load('doc1.html #buyerOrderContent6');
      $('#newbuyerorderscroll7contenta').load('doc1.html #BOMContenta');
      $('#newbuyerorderscroll7contentb').load('doc1.html #BOMContentb');
      $('#newbuyerorderscroll7contentc').load('doc1.html #BOMContentc');
      $('#newbuyerorderscroll7contentd').load('doc1.html #BOMContentd');
      $('#optionbuttonscroll2title').load('doc1.html #orderBreakupTitle');
      $('#optionbuttonscroll3title').load('doc1.html #sizeBreakupTitle');
      $('#optionbuttonscroll4title').load('doc1.html #summaryReportTitle');
      $('#optionbuttonscroll5title').load('doc1.html #detailReportTitle');
      $('#optionbuttonscroll6title').load('doc1.html #budgetingTitle');
      $('#optionbuttonscroll7title').load('doc1.html #BOMTitle');
      $('#optionbuttonscroll8title').load('doc1.html #statusUpdateTitle');

      $('#optionbuttonscroll2content').load('doc1.html #orderBreakupContent');
      $('#optionbuttonscroll3content').load('doc1.html #sizeBreakupContent');
      $('#optionbuttonscroll4content').load('doc1.html #summaryReportContent');
      $('#optionbuttonscroll5content').load('doc1.html #detailReportContent');
      $('#optionbuttonscroll6contenta').load('doc1.html #budgetingContenta');
      $('#optionbuttonscroll6contentb').load('doc1.html #budgetingContentb');
      $('#optionbuttonscroll6contentc').load('doc1.html #budgetingContentc');
      $('#optionbuttonscroll7contenta').load('doc1.html #BOMContenta');
      $('#optionbuttonscroll7contentb').load('doc1.html #BOMContentb');
      $('#optionbuttonscroll7contentc').load('doc1.html #BOMContentc');
      $('#optionbuttonscroll7contentd').load('doc1.html #BOMContentd');
      $('#optionbuttonscroll8content').load('doc1.html #statusUpdateContent');

  $('#searchfield').keyup(function() {
      if($(this).val() ) {
      $('#data').hide('slow');
      $('#searchresult').show('slow');
      }     
    });
  $('#searchfield').keyup(function(){
    if( !$(this).val() ) {
          $('#data').show('slow');
          $('#searchresult').show('slow');
    }
});
  $('#clear').click(function() {
      $('#data').show('slow');
      if( !$('#searchresult').val() ) {
          $('#searchresult').hide('slow');
    }
    });
});

$(function() {
		$('.pop').on('click', function() {
			$('.imagepreview').attr('src', $(this).find('img').attr('src'));
			$('#imagemodal').modal('show');   
		});		
});

$(function() {
    $('.toggle').on('click', function() {
        if ( $("#first-column").is(":visible") ) { 
    $("#first-column").hide();
    $("#second-column").removeClass("col-xs-12 col-sm-8 col-md-8 col-lg-8").addClass("col-xs-12 col-sm-12 col-md-12 col-lg-12"); 
  } else if ( $("#first-column").is(":hidden") ) { 
    $("#first-column").show();
    $("#second-column").removeClass("col-xs-12 col-sm-12 col-md-12 col-lg-12").addClass("col-xs-12 col-sm-8 col-md-8 col-lg-8"); 
  }
})
    });

$(function() {

  var count = 1;
  var lisize = $("#data > li").length;

  $("#data > li").each(function() {
    if ($(this).children("ul").children("li").length > 0) {
      $(this).children("a").attr("href", ".collapse" + count);
      $(this).children("a").attr("data-toggle", "collapse");
      $(this).children("ul").addClass("collapse collapse" + count);

      count++;
    }
  });

});
/*function search() {
  var input, filter, ul, li, a, i, txtValue;
  input = document.getElementById('searchInput');
  filter = input.value.toUpperCase();
  ul = document.getElementById("ul-nav");
  li = ul.getElementsByTagName('li');

  // Loop through all list items, and hide those who don't match the search query
  for (i = 0; i < li.length; i++) {
    a = li[i].getElementsByTagName("a")[0];
    txtValue = a.textContent || a.innerText;
    if (txtValue.toUpperCase().indexOf(filter) > -1) {
      li[i].style.display = "";
    } else {
      li[i].style.display = "none";
    }
  }
}

function search2() {
  var input, filter, ul, li, a, i;
  input = document.getElementById("searchInput2");
  filter = input.value.toUpperCase();
  ul = document.getElementById("ul-nav-drop");
  li = ul.getElementsByTagName('li');

  // Loop through all list items, and hide those who don't match the search query
  for (i = 0; i < li.length; i++) {
    a = li[i].getElementsByTagName("a")[0];
    txtValue = a.textContent || a.innerText;
    if (txtValue.toUpperCase().indexOf(filter) > -1) {
      li[i].style.display = "";
    } else {
      li[i].style.display = "none";
    }
  }
}*/

function helpPrint() {
    var divContents1 = $('[id^=pop]').html();
    var divContents2 = document.getElementById('helpTopic').innerHTML;
    var divContent3 = $('#topicContent').text();
    var $result = divContent3.split('.').join('.<br />');
    var a = window.open('', '', 'height=750, width=750');
            a.document.write('<html>');
            a.document.write('<style type="text/css" media="print"> @page {size:  auto; margin: 0mm;}html{background-color: #FFFFFF; margin: 0px;}body{margin: 10mm 15mm 10mm 15mm;font-size:20px;font-family:Helvetica !important;}</style>') 
            a.document.write('<body>');
            a.document.write(divContents2);
            a.document.write('<br>');
            a.document.write($result);
            a.document.write('<br>'); 
            a.document.write(divContents1); 
            a.document.write('</body></html>'); 
            a.document.close(); 
            a.print();
}

/*function changeImage_newBuyerOrder1()
            {
                document.getElementById("scrImg").src=screenImg+'New_Buyer_Order/newBuyerOrder1.jpg';
	              $('[id^=img]').hide();
                $('[id^=displayScr]').hide();
                $('#switchdiv').show();
                $('#maindivone').hide();
      $('#maindivtwo').hide();
                
            };

function changeImage_newBuyerOrder2()
            {
                document.getElementById("scrImg").src=screenImg+'New_Buyer_Order/newBuyerOrder2.jpg';
	               $('[id^=img]').hide();
                 $('[id^=displayScr]').hide();
                 $('#switchdiv').show();
                 $('#maindivone').hide();
      $('#maindivtwo').hide();
                
            };

function changeImage_newBuyerOrder3()
            {
                document.getElementById("scrImg").src=screenImg+'New_Buyer_Order/newBuyerOrder3a.jpg';
                document.getElementById("displayScr").src=screenImg+'New_Buyer_Order/newBuyerOrder3b.jpg';
	               $('[id^=img]').hide();
                 $('[id^=displayScr]').show();
                 $('#switchdiv').show();
                 $('#maindivone').hide();
      $('#maindivtwo').hide();
                
            };

function changeImage_newBuyerOrder4()
            {
                document.getElementById("scrImg").src=screenImg+'New_Buyer_Order/newBuyerOrder4.jpg';
	               $('[id^=img]').hide();
                 $('[id^=displayScr]').hide();
                 $('#switchdiv').show();
                 $('#maindivone').hide();
      $('#maindivtwo').hide();
                
            };

function changeImage_newBuyerOrder5()
            {
                document.getElementById("scrImg").src=screenImg+'New_Buyer_Order/newBuyerOrder5.jpg';
	               $('[id^=img]').hide();
                 $('[id^=displayScr]').hide();
                 $('#switchdiv').show();
                 $('#maindivone').hide();
      $('#maindivtwo').hide();
                
            };

function changeImage_newBuyerOrder6()
            {
                document.getElementById("scrImg").src=screenImg+'New_Buyer_Order/newBuyerOrder6.jpg';
                document.getElementById("displayScr").src=screenImg+'New_Buyer_Order/newBuyerOrder6b.jpg';
                document.getElementById("imga").src=screenImg+'New_Buyer_Order/newBuyerOrder6a.jpg';
                document.getElementById("imgb").src=screenImg+'New_Buyer_Order/newBuyerOrder6b.jpg';
                document.getElementById("imgc").src=screenImg+'New_Buyer_Order/newBuyerOrder6c.jpg';

                $('[id^=img]').show();
                 $('[id^=displayScr]').show();
                 $('#switchdiv').show();
                 $('#maindivone').hide();
      $('#maindivtwo').hide();
                
            };

function changeImage_newBuyerOrder7()
            {   
                $('#helpTopic').load('Resources/Data/doc1.html #BOMTitle');
                $('#topicContent').load('Resources/Data/doc1.html #BOMContent');

                document.getElementById("scrImg").src=screenImg+'Option_Button/BOM_detail.jpg';
                 $('[id^=img]').hide();
                 $('[id^=displayScr]').hide();
                 $('#switchdiv').show();
                 $('#maindivone').hide();
      $('#maindivtwo').hide();
                
            };
*/
function changeImage0()
            {
                document.getElementById("scrImg").src=screenImg+'buyerOrderWindowa.jpg';
                document.getElementById("displayScr").src=screenImg+'buyerOrderGreen.jpg';
                $('#displayScr').show();
                $('#switchdiv').show();
                $('#maindivone').hide();
                $('#maindivtwo').hide();
                
            };
/*
function changeImage1()
            {
                document.getElementById("scrImg").src=screenImg+'Option_Button/OptionButton.jpg';
	           $('[id^=img]').hide();
             $('[id^=displayScr]').hide();
             $('#switchdiv').show();
             $('#maindivone').hide();
      $('#maindivtwo').hide();
            };
function changeImage2()
            {
                document.getElementById("scrImg").src=screenImg+'Option_Button/OrderBreakup.jpg';
                document.getElementById("displayScr").src=screenImg+'Option_Button/OrderBreakupForm.jpg';
	               $('[id^=img]').hide();
                $('[id^=displayScr]').show();
                $('#switchdiv').show();
                $('#maindivone').hide();
      $('#maindivtwo').hide();
            };

function changeImage3()
            {
                document.getElementById("scrImg").src=screenImg+'Option_Button/OptionButton.jpg';
                document.getElementById("displayScr").src=screenImg+'Option_Button/sizeBreakup_detail.jpg';
	               $('[id^=img]').hide();
                $('[id^=displayScr]').show();
                $('#switchdiv').show(); 
                $('#maindivone').hide();
      $('#maindivtwo').hide();
            };
function changeImage4()
            {
                document.getElementById("scrImg").src=screenImg+'Option_Button/OptionButton.jpg';
                document.getElementById("displayScr").src=screenImg+'Option_Button/summaryReport_detail.jpg';
	               $('[id^=img]').hide();
                 $('[id^=displayScr]').show();
                 $('#switchdiv').show();
                 $('#maindivone').hide();
      $('#maindivtwo').hide();
                
            };
function changeImage5()
            {
                document.getElementById("scrImg").src=screenImg+'Option_Button/OptionButton.jpg';
                document.getElementById("displayScr").src=screenImg+'Option_Button/detailReport_detail.jpg';
	               $('[id^=img]').hide();
                 $('[id^=displayScr]').show();
                 $('#switchdiv').show();
                 $('#maindivone').hide();
      $('#maindivtwo').hide();

            };
function changeImage6()
            {
                document.getElementById("scrImg").src=screenImg+'Option_Button/OptionButton.jpg';
                document.getElementById("displayScr").src=screenImg+'Option_Button/budget_detail.jpg';
	               $('[id^=img]').hide();
                 $('[id^=displayScr]').show();
                 $('#switchdiv').show();
                 $('#maindivone').hide();
      $('#maindivtwo').hide();

            };
function changeImage7()
            {
                document.getElementById("scrImg").src=screenImg+'Option_Button/OptionButton.jpg';
                document.getElementById("displayScr").src=screenImg+'Option_Button/BOM_detail.jpg';
	               $('[id^=img]').hide();
                 $('[id^=displayScr]').show();
                 $('#switchdiv').show();
                 $('#maindivone').hide();
      $('#maindivtwo').hide();


            };
function changeImage8()
            {
                document.getElementById("scrImg").src=screenImg+'Option_Button/OptionButton.jpg';
                document.getElementById("displayScr").src=screenImg+'Option_Button/statusUpdate_detail.jpg';
	               $('[id^=img]').hide();
                 $('[id^=displayScr]').show();
                 $('#switchdiv').show();
                 $('#maindivone').hide();
      $('#maindivtwo').hide();
            };                       
*/
function swap_Home(){
  $('#switchdiv').show();
  $('#maindivone').hide();
  $('#maindivtwo').hide();
  $('[id^=displayScr]').hide();
  $('#completeReference').show();
document.getElementById("scrImg").src=screenImg+'Home.jpg';
$("#helpTopic").load('doc1.html #homeTitle');
$('#topicContent').load('doc1.html #homeContent');

};
/*
function swap_newBuyerOrder1(){
  $('#helpTopic').load('Resources/Data/doc1.html #buyerOrderTitle1');
  $('#topicContent').load('Resources/Data/doc1.html #buyerOrderContent1');
  $('#completeReference').hide();
};

function swap_newBuyerOrder2(){
  $('#helpTopic').load('Resources/Data/doc1.html #buyerOrderTitle2');
  $('#topicContent').load('Resources/Data/doc1.html #buyerOrderContent2');
  $('#completeReference').hide();

};

function swap_newBuyerOrder3(){
  $('#helpTopic').load('Resources/Data/doc1.html #buyerOrderTitle3');
  $('#topicContent').load('Resources/Data/doc1.html #buyerOrderContent3');
  $('#completeReference').hide();
};

function swap_newBuyerOrder4(){

  $('#helpTopic').load('Resources/Data/doc1.html #buyerOrderTitle4');
  $('#topicContent').load('Resources/Data/doc1.html #buyerOrderContent4');
  $('#completeReference').hide();
};

function swap_newBuyerOrder5(){

  $('#helpTopic').load('Resources/Data/doc1.html #buyerOrderTitle5');
  $('#topicContent').load('Resources/Data/doc1.html #buyerOrderContent5');
  $('#completeReference').hide();
};

function swap_newBuyerOrder6(){

  $('#helpTopic').load('Resources/Data/doc1.html #buyerOrderTitle6');
  $('#topicContent').load('Resources/Data/doc1.html #buyerOrderContent6');
  $('#completeReference').hide();
};
*/
function swap_styleImage(){

$('#helpTopic').load('doc1.html #styleImageTitle');
  $('#topicContent').load('doc1.html #styleImageContent');
  $('#completeReference').hide();
};
/*
function swap_editOrder(){

$('#helpTopic').load('Resources/Data/doc1.html #editOrderTitle');
  $('#topicContent').load('Resources/Data/doc1.html #editOrderContent');
  $('#completeReference').hide();
};

function swap_orderBreakup(){

$('#helpTopic').load('Resources/Data/doc1.html #orderBreakupTitle');
  $('#topicContent').load('Resources/Data/doc1.html #orderBreakupContent');
  $('#completeReference').hide();
};

function swap_sizeBreakup(){

$('#helpTopic').load('Resources/Data/doc1.html #sizeBreakupTitle');
  $('#topicContent').load('Resources/Data/doc1.html #sizeBreakupContent');
  $('#completeReference').hide();
};

function swap_summaryReport(){

$('#helpTopic').load('Resources/Data/doc1.html #summaryReportTitle');
  $('#topicContent').load('Resources/Data/doc1.html #summaryReportContent');
  $('#completeReference').hide();
};

function swap_detailReport(){

$('#helpTopic').load('Resources/Data/doc1.html #detailReportTitle');
  $('#topicContent').load('Resources/Data/doc1.html #detailReportContent');
  $('#completeReference').hide();
};

function swap_budget(){

$('#helpTopic').load('Resources/Data/doc1.html #budgetingTitle');
  $('#topicContent').load('Resources/Data/doc1.html #budgetingContent');
  $('#completeReference').hide();
};

function swap_BOM(){

$('#helpTopic').load('Resources/Data/doc1.html #BOMTitle');
$('#topicContent').load('Resources/Data/doc1.html #BOMContent');
$('#completeReference').hide();
};

function swap_statusUpdate(){

$('#helpTopic').load('Resources/Data/doc1.html #statusUpdateTitle');
  $('#topicContent').load('Resources/Data/doc1.html #statusUpdateContent');
  $('#completeReference').hide();
};
*/
/*function filter(inputSelector, dataSelector) {
  let input = document.getElementById(inputSelector);
  let filter = input.value.toUpperCase();
  let ul = document.getElementById(dataSelector);
  let items = ul.getElementsByTagName('li');

  let matches = [];


  for (let i = 0; i < items.length; i++) {
    currentItem = items[i];

    txtValue = currentItem.textContent || currentItem.innerText || '';

    if (txtValue.toUpperCase().indexOf(filter) > -1) {
      currentItem.style.display = '';
      matches.push(currentItem);
    } else {
      currentItem.style.display = 'none';
    }
  }


  for (let i = 0; i < matches.length; i++) {
    let childListItemsOfMatch = matches[i].getElementsByTagName('li');


    let allChildrenInvisible = true;
    for (let k = 0; k < childListItemsOfMatch.length; k++) {
      if (childListItemsOfMatch[k].style.display == '') {
        allChildrenInvisible = false;
        break;
      }
    }

    if (allChildrenInvisible) {
      for (let k = 0; k < childListItemsOfMatch.length; k++) {
        childListItemsOfMatch[k].style.display = '';
      }
    }
  }
}
*/

function ClearFields() {

     document.getElementById("searchfield").value = "";
}

function order_BuyerSearch(){
      $('#switchdiv').hide();
      $('#maindivtwo').hide();
      $('#maindivone').show();
      $('#maindiv').show();
      $('#maindivone').animate({scrollTop: $('#maindivone').scrollTop() + ($('#newbuyerorderscroll1').offset().top - $('#maindivone').offset().top)});
}

function style_FabricSearch() {
      $('#switchdiv').hide();
      $('#maindivtwo').hide();
      $('#maindivone').show();
      $('#maindiv').show();
      $('#newbuyerorderscroll2title:hidden').appendTo('#maindivone');
      $('#newbuyerorderscroll2image:hidden').appendTo('#maindivone')
      $('#newbuyerorderscroll2content:hidden').appendTo('#maindivone');
      $('#maindivone').animate({scrollTop: $('#maindivone').scrollTop() + ($('#newbuyerorderscroll2title').offset().top - $('#maindivone').offset().top)});
}

function cuttingAverageSearch() {
      $('#switchdiv').hide();
      $('#maindivtwo').hide();
      $('#maindivone').show();
      $('#maindiv').show();
      $('#newbuyerorderscroll3title:hidden').appendTo('#maindivone');
      $('#newbuyerorderscroll3imagea:hidden').appendTo('#maindivone');
      $('#newbuyerorderscroll3contenta:hidden').appendTo('#maindivone');
      $('#newbuyerorderscroll3contentb:hidden').appendTo('#maindivone');
      $('#newbuyerorderscroll3imageb:hidden').appendTo('#maindivone');
      $('#maindivone').animate({scrollTop: $('#maindivone').scrollTop() + ($('#newbuyerorderscroll3title').offset().top - $('#maindivone').offset().top)});
}

function delivery_TnaSearch() {
      $('#switchdiv').hide();
      $('#maindivtwo').hide();
      $('#maindivone').show();
      $('#maindiv').show();
      $('#newbuyerorderscroll4title:hidden').appendTo('#maindivone');
      $('#newbuyerorderscroll4image:hidden').appendTo('#maindivone');
      $('#newbuyerorderscroll4content:hidden').appendTo('#maindivone');
      $('#maindivone').animate({scrollTop: $('#maindivone').scrollTop() + ($('#newbuyerorderscroll4title').offset().top - $('#maindivone').offset().top)});
 }

function fob_PaymentSearch(){
      $('#switchdiv').hide();
      $('#maindivtwo').hide();
      $('#maindivone').show();
      $('#maindiv').show();
      $('#newbuyerorderscroll5title:hidden').appendTo('#maindivone');
      $('#newbuyerorderscroll5image:hidden').appendTo('#maindivone');
      $('#newbuyerorderscroll5content:hidden').appendTo('#maindivone');
      $('#maindivone').animate({scrollTop: $('#maindivone').scrollTop() + ($('#newbuyerorderscroll5title').offset().top - $('#maindivone').offset().top)});
}

function budgetedSearch(){
      $('#switchdiv').hide();
      $('#maindivtwo').hide();
      $('#maindivone').show();
      $('#maindiv').show();
      $('[id^=img]').show();
      $('#newbuyerorderscroll6title:hidden').appendTo('#maindivone');
      $('#newbuyerorderscroll6image:hidden').appendTo('#maindivone');
      $('#newbuyerorderscroll6content:hidden').appendTo('#maindivone');
      $('#maindivone').animate({scrollTop: $('#maindivone').scrollTop() + ($('#newbuyerorderscroll6title').offset().top - $('#maindivone').offset().top)});
}

function editOrderSearch() {
      $('#switchdiv').hide();
      $('#maindivone').hide();
      $('#maindivtwo').show();
      $('#maindiv').show();
      $('#maindivtwo').animate({scrollTop: $('#maindivtwo').scrollTop() + ($('#optionbuttonscroll1').offset().top - $('#maindivtwo').offset().top)});
    }

function orderBreakupSearch(){
      $('#switchdiv').hide();
      $('#maindivone').hide();
      $('#maindivtwo').show();
      $('#maindiv').show();
      $('#optionbuttonscroll2title:hidden').appendTo('#maindivtwo');
      $('#optionbuttonscroll2image:hidden').appendTo('#maindivtwo');
      $('#optionbuttonscroll2content:hidden').appendTo('#maindivtwo');
      $('#maindivtwo').animate({scrollTop: $('#maindivtwo').scrollTop() + ($('#optionbuttonscroll2title').offset().top - $('#maindivtwo').offset().top)});
}

function sizeBreakupSearch() {
      $('#switchdiv').hide();
      $('#maindivone').hide();
      $('#maindivtwo').show();
      $('#maindiv').show();
      $('#optionbuttonscroll3title:hidden').appendTo('#maindivtwo');
      $('#optionbuttonscroll3image:hidden').appendTo('#maindivtwo');
      $('#optionbuttonscroll3content:hidden').appendTo('#maindivtwo');
      $('#maindivtwo').animate({scrollTop: $('#maindivtwo').scrollTop() + ($('#optionbuttonscroll3title').offset().top - $('#maindivtwo').offset().top)});
}

function summaryReportSearch() {
      $('#switchdiv').hide();
      $('#maindivone').hide();
      $('#maindivtwo').show();
      $('#maindiv').show();
      $('#optionbuttonscroll4title:hidden').appendTo('#maindivtwo');
      $('#optionbuttonscroll4image:hidden').appendTo('#maindivtwo');
      $('#optionbuttonscroll4content:hidden').appendTo('#maindivtwo');
      $('#maindivtwo').animate({scrollTop: $('#maindivtwo').scrollTop() + ($('#optionbuttonscroll4title').offset().top - $('#maindivtwo').offset().top)});
}

function detailReportSearch() {
      $('#switchdiv').hide();
      $('#maindivone').hide();
      $('#maindivtwo').show();
      $('#maindiv').show();
      $('#optionbuttonscroll5title:hidden').appendTo('#maindivtwo');
      $('#optionbuttonscroll5image:hidden').appendTo('#maindivtwo');
      $('#optionbuttonscroll5content:hidden').appendTo('#maindivtwo');
      $('#maindivtwo').animate({scrollTop: $('#maindivtwo').scrollTop() + ($('#optionbuttonscroll5title').offset().top - $('#maindivtwo').offset().top)});
}

function budgetingSearch() {
      $('#switchdiv').hide();
      $('#maindivone').hide();
      $('#maindivtwo').show();
      $('#maindiv').show();
      $('[id^=img]').show();
      $('#optionbuttonscroll6title:hidden').appendTo('#maindivtwo');
      $('#optionbuttonscroll6imagea:hidden').appendTo('#maindivtwo');
      $('#optionbuttonscroll6contenta:hidden').appendTo('#maindivtwo');
      $('#optionbuttonscroll6imageb:hidden').appendTo('#maindivtwo');
      $('#optionbuttonscroll6contentb:hidden').appendTo('#maindivtwo');
      $('#optionbuttonscroll6imagec:hidden').appendTo('#maindivtwo');
      $('#optionbuttonscroll6contentc:hidden').appendTo('#maindivtwo');
      $('#maindivtwo').animate({scrollTop: $('#maindivtwo').scrollTop() + ($('#optionbuttonscroll6title').offset().top - $('#maindivtwo').offset().top)});
}

function bom2Search() {
      $('#switchdiv').hide();
      $('#maindivone').hide();
      $('#maindivtwo').show();
      $('#maindiv').show();
      $('#optionbuttonscroll7title:hidden').appendTo('#maindivtwo');
      $('#optionbuttonscroll7imagea:hidden').appendTo('#maindivtwo');
      $('#optionbuttonscroll7contenta:hidden').appendTo('#maindivtwo');
      $('#optionbuttonscroll7imageb:hidden').appendTo('#maindivtwo');
      $('#optionbuttonscroll7contentb:hidden').appendTo('#maindivtwo');
      $('#optionbuttonscroll7imagec:hidden').appendTo('#maindivtwo');
      $('#optionbuttonscroll7contentc:hidden').appendTo('#maindivtwo');
      $('#optionbuttonscroll7imaged:hidden').appendTo('#maindivtwo');
      $('#optionbuttonscroll7contentd:hidden').appendTo('#maindivtwo');
      $('#maindivtwo').animate({scrollTop: $('#maindivtwo').scrollTop() + ($('#optionbuttonscroll7title').offset().top - $('#maindivtwo').offset().top)});
}

function statusUpdationSearch() {
      $('#switchdiv').hide();
      $('#maindivone').hide();
      $('#maindivtwo').show();
      $('#maindiv').show();
      $('#optionbuttonscroll8title:hidden').appendTo('#maindivtwo');
      $('#optionbuttonscroll8image:hidden').appendTo('#maindivtwo');
      $('#optionbuttonscroll8content:hidden').appendTo('#maindivtwo');
      $('#maindivtwo').animate({scrollTop: $('#maindivtwo').scrollTop() + ($('#optionbuttonscroll8title').offset().top - $('#maindivtwo').offset().top)});
}

function BOWFSearch() {
      $('#switchdiv').show();
      $('#helpTopic').load('doc1.html #styleImageTitle');
      $('#topicContent').load('doc1.html #styleImageContent');
      $('#completeReference').hide();
}

$(function() {
    $('#mainlink1').on('click', function() {
      $('#switchdiv').hide();
      $('#maindivtwo').hide();
      $('#maindivone').show();
      $('#maindiv').show();
       
    });   
});

$(function() {
    $('#mainlink2').on('click', function() {
      $('#switchdiv').hide();
      $('#maindivone').hide();
      $('#maindivtwo').show();
      $('#maindiv').show();
      
    });   
});

jQuery(function($) { 
            $('#maindivone').on('scroll', function() {
            let count1 = 0;

                if ($(this).scrollTop() + $(this).innerHeight() >=  $(this)[0].scrollHeight && count1 === 0) { 
                    $('#newbuyerorderscroll2title').appendTo('#maindivone');
                    $('#newbuyerorderscroll2image').appendTo('#maindivone');
                    $('#newbuyerorderscroll2content').appendTo('#maindivone');
                    count1++;
                }

                if ($(this).scrollTop() + $(this).innerHeight() >=  $(this)[0].scrollHeight && count1 === 1) { 
                    $('#newbuyerorderscroll3title').appendTo('#maindivone');
                    $('#newbuyerorderscroll3imagea').appendTo('#maindivone');
                    $('#newbuyerorderscroll3contenta').appendTo('#maindivone');
                    $('#newbuyerorderscroll3contentb').appendTo('#maindivone');
                    $('#newbuyerorderscroll3imageb').appendTo('#maindivone');
                    count1++;
                }

                if ($(this).scrollTop() + $(this).innerHeight() >=  $(this)[0].scrollHeight && count1 === 2) { 
                    $('#newbuyerorderscroll4title').appendTo('#maindivone');
                    $('#newbuyerorderscroll4image').appendTo('#maindivone');
                    $('#newbuyerorderscroll4content').appendTo('#maindivone');
                    count1++;
                }

                if ($(this).scrollTop() + $(this).innerHeight() >=  $(this)[0].scrollHeight && count1 === 3) { 
                    $('#newbuyerorderscroll5title').appendTo('#maindivone');
                    $('#newbuyerorderscroll5image').appendTo('#maindivone');
                    $('#newbuyerorderscroll5content').appendTo('#maindivone');
                    count1++;
                }

                if ($(this).scrollTop() + $(this).innerHeight() >=  $(this)[0].scrollHeight && count1 === 4) { 
                    $('#newbuyerorderscroll6title').appendTo('#maindivone');
                    $('#newbuyerorderscroll6image').appendTo('#maindivone');
                    $('#newbuyerorderscroll6content').appendTo('#maindivone');
                    count1++;
                }

                if ($(this).scrollTop() + $(this).innerHeight() >=  $(this)[0].scrollHeight && count1 === 5) { 
                    $('#newbuyerorderscroll7title').appendTo('#maindivone');
                    $('#newbuyerorderscroll7imagea').appendTo('#maindivone');
                    $('#newbuyerorderscroll7contenta').appendTo('#maindivone');
                    $('#newbuyerorderscroll7imageb').appendTo('#maindivone');
                    $('#newbuyerorderscroll7contentb').appendTo('#maindivone');
                    $('#newbuyerorderscroll7imagec').appendTo('#maindivone');
                    $('#newbuyerorderscroll7contentc').appendTo('#maindivone');
                    $('#newbuyerorderscroll7imaged').appendTo('#maindivone');
                    $('#newbuyerorderscroll7contentd').appendTo('#maindivone');
                    count1++;
                }
            }); 
        });

jQuery(function($) { 
            $('#maindivtwo').on('scroll', function() {
            let count2 = 0;

                if ($(this).scrollTop() + $(this).innerHeight() >=  $(this)[0].scrollHeight && count2 === 0) { 
                    $('#optionbuttonscroll2title').appendTo('#maindivtwo');
                    $('#optionbuttonscroll2image').appendTo('#maindivtwo');
                    
                    $('#optionbuttonscroll2content').appendTo('#maindivtwo');
                    count2++;
                }

                if ($(this).scrollTop() + $(this).innerHeight() >=  $(this)[0].scrollHeight && count2 === 1) { 
                    $('#optionbuttonscroll3title').appendTo('#maindivtwo');
                    $('#optionbuttonscroll3image').appendTo('#maindivtwo');
                    
                    $('#optionbuttonscroll3content').appendTo('#maindivtwo');
                    count2++;
                }

                if ($(this).scrollTop() + $(this).innerHeight() >=  $(this)[0].scrollHeight && count2 === 2) { 
                    $('#optionbuttonscroll4title').appendTo('#maindivtwo');
                    $('#optionbuttonscroll4image').appendTo('#maindivtwo');
                    
                    $('#optionbuttonscroll4content').appendTo('#maindivtwo');
                    count2++;
                }

                if ($(this).scrollTop() + $(this).innerHeight() >=  $(this)[0].scrollHeight && count2 === 3) { 
                    $('#optionbuttonscroll5title').appendTo('#maindivtwo');
                    $('#optionbuttonscroll5image').appendTo('#maindivtwo');
                    
                    $('#optionbuttonscroll5content').appendTo('#maindivtwo');
                    count2++;
                }

                if ($(this).scrollTop() + $(this).innerHeight() >=  $(this)[0].scrollHeight && count2 === 4) { 
                    $('#optionbuttonscroll6title').appendTo('#maindivtwo');
                    $('#optionbuttonscroll6imagea').appendTo('#maindivtwo');
                    $('#optionbuttonscroll6contenta').appendTo('#maindivtwo');
                    $('#optionbuttonscroll6imageb').appendTo('#maindivtwo');
                    $('#optionbuttonscroll6contentb').appendTo('#maindivtwo');
                    $('#optionbuttonscroll6imagec').appendTo('#maindivtwo');
                    $('#optionbuttonscroll6contentc').appendTo('#maindivtwo');
                    count2++;
                }

                if ($(this).scrollTop() + $(this).innerHeight() >=  $(this)[0].scrollHeight && count2 === 5) { 
                    $('#optionbuttonscroll7title').appendTo('#maindivtwo');
                    $('#optionbuttonscroll7imagea').appendTo('#maindivtwo');
                    $('#optionbuttonscroll7contenta').appendTo('#maindivtwo');
                    $('#optionbuttonscroll7imageb').appendTo('#maindivtwo');
                    $('#optionbuttonscroll7contentb').appendTo('#maindivtwo');
                    $('#optionbuttonscroll7imagec').appendTo('#maindivtwo');
                    $('#optionbuttonscroll7contentc').appendTo('#maindivtwo');
                    $('#optionbuttonscroll7imaged').appendTo('#maindivtwo');
                    $('#optionbuttonscroll7contentd').appendTo('#maindivtwo');
                    count2++;
                }

                if ($(this).scrollTop() + $(this).innerHeight() >=  $(this)[0].scrollHeight && count2 === 6) { 
                    $('#optionbuttonscroll8title').appendTo('#maindivtwo');
                    $('#optionbuttonscroll8image').appendTo('#maindivtwo');
                    
                    $('#optionbuttonscroll8content').appendTo('#maindivtwo');
                    count2++;
                }
            }); 
        });     

/*Scroll on link click.*/   

$(function() {
	$('#order_Buyer').on('click', function(){
			$('#switchdiv').hide();
			$('#maindivtwo').hide();
      		$('#maindivone').show();
      		$('#maindiv').show();
            $('#maindivone').animate({scrollTop: $('#maindivone').scrollTop() + ($('#newbuyerorderscroll1').offset().top - $('#maindivone').offset().top)});
        });
});

$(function() {
	$('#style_Fabric').on('click', function(){
			$('#switchdiv').hide();
			$('#maindivtwo').hide();
      		$('#maindivone').show();
      		$('#maindiv').show();
			$('#newbuyerorderscroll2title:hidden').appendTo('#maindivone');
			$('#newbuyerorderscroll2image:hidden').appendTo('#maindivone')
			$('#newbuyerorderscroll2content:hidden').appendTo('#maindivone');
            $('#maindivone').animate({scrollTop: $('#maindivone').scrollTop() + ($('#newbuyerorderscroll2title').offset().top - $('#maindivone').offset().top)});
        });
});

$(function() {
	$('#cuttingAverage').on('click', function(){
			$('#switchdiv').hide();
			$('#maindivtwo').hide();
      		$('#maindivone').show();
      		$('#maindiv').show();
			$('#newbuyerorderscroll3title:hidden').appendTo('#maindivone');
			$('#newbuyerorderscroll3imagea:hidden').appendTo('#maindivone');
			$('#newbuyerorderscroll3contenta:hidden').appendTo('#maindivone');
      $('#newbuyerorderscroll3contentb:hidden').appendTo('#maindivone');
      $('#newbuyerorderscroll3imageb:hidden').appendTo('#maindivone');
            $('#maindivone').animate({scrollTop: $('#maindivone').scrollTop() + ($('#newbuyerorderscroll3title').offset().top - $('#maindivone').offset().top)});
        });
});

$(function() {
	$('#delivery_Tna').on('click', function(){
			$('#switchdiv').hide();
			$('#maindivtwo').hide();
      		$('#maindivone').show();
      		$('#maindiv').show();
			$('#newbuyerorderscroll4title:hidden').appendTo('#maindivone');
			$('#newbuyerorderscroll4image:hidden').appendTo('#maindivone');
			$('#newbuyerorderscroll4content:hidden').appendTo('#maindivone');
            $('#maindivone').animate({scrollTop: $('#maindivone').scrollTop() + ($('#newbuyerorderscroll4title').offset().top - $('#maindivone').offset().top)});
        });
});

$(function() {
	$('#fob_Payment').on('click', function(){
			$('#switchdiv').hide();
			$('#maindivtwo').hide();
      		$('#maindivone').show();
      		$('#maindiv').show();
			$('#newbuyerorderscroll5title:hidden').appendTo('#maindivone');
			$('#newbuyerorderscroll5image:hidden').appendTo('#maindivone');
			$('#newbuyerorderscroll5content:hidden').appendTo('#maindivone');
            $('#maindivone').animate({scrollTop: $('#maindivone').scrollTop() + ($('#newbuyerorderscroll5title').offset().top - $('#maindivone').offset().top)});
        });
});

$(function() {
	$('#budgeted').on('click', function(){
			$('#switchdiv').hide();
			$('#maindivtwo').hide();
      $('#maindivone').show();
      $('#maindiv').show();
      $('[id^=img]').show();
			$('#newbuyerorderscroll6title:hidden').appendTo('#maindivone');
			$('#newbuyerorderscroll6image:hidden').appendTo('#maindivone');
			$('#newbuyerorderscroll6content:hidden').appendTo('#maindivone');
      $('#maindivone').animate({scrollTop: $('#maindivone').scrollTop() + ($('#newbuyerorderscroll6title').offset().top - $('#maindivone').offset().top)});
      });
});

$(function() {
	$('#bom1').on('click', function(){
			$('#switchdiv').hide();
			$('#maindivtwo').hide();
      		$('#maindivone').show();
			$('#optionbuttonscroll7title:hidden').appendTo('#maindivone');
			$('#optionbuttonscroll7imagea:hidden').appendTo('#maindivone');
			$('#optionbuttonscroll7contenta:hidden').appendTo('#maindivone');
      $('#optionbuttonscroll7imageb:hidden').appendTo('#maindivone');
      $('#optionbuttonscroll7contentb:hidden').appendTo('#maindivone');
      $('#optionbuttonscroll7imagec:hidden').appendTo('#maindivone');
      $('#optionbuttonscroll7contentc:hidden').appendTo('#maindivone');
      $('#optionbuttonscroll7imaged:hidden').appendTo('#maindivone');
      $('#optionbuttonscroll7contentd:hidden').appendTo('#maindivone');
            $('#maindivone').animate({scrollTop: $('#maindivone').scrollTop() + ($('#optionbuttonscroll7title').offset().top - $('#maindivone').offset().top)});
        });
});

$(function() {
	$('#editOrder').on('click', function(){
			$('#switchdiv').hide();
      		$('#maindivone').hide();
      		$('#maindivtwo').show();
      		$('#maindiv').show();
            $('#maindivtwo').animate({scrollTop: $('#maindivtwo').scrollTop() + ($('#optionbuttonscroll1').offset().top - $('#maindivtwo').offset().top)});
        });
});

$(function() {
	$('#orderBreakup').on('click', function(){
			$('#switchdiv').hide();
      		$('#maindivone').hide();
      		$('#maindivtwo').show();
      		$('#maindiv').show();
			$('#optionbuttonscroll2title:hidden').appendTo('#maindivtwo');
			$('#optionbuttonscroll2image:hidden').appendTo('#maindivtwo');
			$('#optionbuttonscroll2content:hidden').appendTo('#maindivtwo');
            $('#maindivtwo').animate({scrollTop: $('#maindivtwo').scrollTop() + ($('#optionbuttonscroll2title').offset().top - $('#maindivtwo').offset().top)});
        });
});

$(function() {
	$('#sizeBreakup').on('click', function(){
			$('#switchdiv').hide();
      		$('#maindivone').hide();
      		$('#maindivtwo').show();
      		$('#maindiv').show();
			$('#optionbuttonscroll3title:hidden').appendTo('#maindivtwo');
			$('#optionbuttonscroll3image:hidden').appendTo('#maindivtwo');
			$('#optionbuttonscroll3content:hidden').appendTo('#maindivtwo');
            $('#maindivtwo').animate({scrollTop: $('#maindivtwo').scrollTop() + ($('#optionbuttonscroll3title').offset().top - $('#maindivtwo').offset().top)});
        });
});

$(function() {
	$('#summaryReport').on('click', function(){
			$('#switchdiv').hide();
      		$('#maindivone').hide();
      		$('#maindivtwo').show();
      		$('#maindiv').show();
			$('#optionbuttonscroll4title:hidden').appendTo('#maindivtwo');
			$('#optionbuttonscroll4image:hidden').appendTo('#maindivtwo');
			$('#optionbuttonscroll4content:hidden').appendTo('#maindivtwo');
            $('#maindivtwo').animate({scrollTop: $('#maindivtwo').scrollTop() + ($('#optionbuttonscroll4title').offset().top - $('#maindivtwo').offset().top)});
        });
});

$(function() {
	$('#detailReport').on('click', function(){
			$('#switchdiv').hide();
      		$('#maindivone').hide();
      		$('#maindivtwo').show();
      		$('#maindiv').show();
			$('#optionbuttonscroll5title:hidden').appendTo('#maindivtwo');
			$('#optionbuttonscroll5image:hidden').appendTo('#maindivtwo');
			$('#optionbuttonscroll5content:hidden').appendTo('#maindivtwo');
            $('#maindivtwo').animate({scrollTop: $('#maindivtwo').scrollTop() + ($('#optionbuttonscroll5title').offset().top - $('#maindivtwo').offset().top)});
        });
});

$(function() {
	$('#budgeting').on('click', function(){
			$('#switchdiv').hide();
      $('#maindivone').hide();
      $('#maindivtwo').show();
      $('#maindiv').show();
      $('[id^=img]').show();
			$('#optionbuttonscroll6title:hidden').appendTo('#maindivtwo');
			$('#optionbuttonscroll6imagea:hidden').appendTo('#maindivtwo');
			$('#optionbuttonscroll6contenta:hidden').appendTo('#maindivtwo');
      $('#optionbuttonscroll6imageb:hidden').appendTo('#maindivtwo');
      $('#optionbuttonscroll6contentb:hidden').appendTo('#maindivtwo');
      $('#optionbuttonscroll6imagec:hidden').appendTo('#maindivtwo');
      $('#optionbuttonscroll6contentc:hidden').appendTo('#maindivtwo');
      $('#maindivtwo').animate({scrollTop: $('#maindivtwo').scrollTop() + ($('#optionbuttonscroll6title').offset().top - $('#maindivtwo').offset().top)});
      });
});

$(function() {
	$('#bom2').on('click', function(){
			$('#switchdiv').hide();
      		$('#maindivone').hide();
      		$('#maindivtwo').show();
      		$('#maindiv').show();
			$('#optionbuttonscroll7title:hidden').appendTo('#maindivtwo');
			$('#optionbuttonscroll7imagea:hidden').appendTo('#maindivtwo');
			$('#optionbuttonscroll7contenta:hidden').appendTo('#maindivtwo');
      $('#optionbuttonscroll7imageb:hidden').appendTo('#maindivtwo');
      $('#optionbuttonscroll7contentb:hidden').appendTo('#maindivtwo');
      $('#optionbuttonscroll7imagec:hidden').appendTo('#maindivtwo');
      $('#optionbuttonscroll7contentc:hidden').appendTo('#maindivtwo');
      $('#optionbuttonscroll7imaged:hidden').appendTo('#maindivtwo');
      $('#optionbuttonscroll7contentd:hidden').appendTo('#maindivtwo');
            $('#maindivtwo').animate({scrollTop: $('#maindivtwo').scrollTop() + ($('#optionbuttonscroll7title').offset().top - $('#maindivtwo').offset().top)});
        });
});

$(function() {
	$('#statusUpdation').on('click', function(){
			$('#switchdiv').hide();
      		$('#maindivone').hide();
      		$('#maindivtwo').show();
      		$('#maindiv').show();
			$('#optionbuttonscroll8title:hidden').appendTo('#maindivtwo');
			$('#optionbuttonscroll8image:hidden').appendTo('#maindivtwo');
			$('#optionbuttonscroll8content:hidden').appendTo('#maindivtwo');
            $('#maindivtwo').animate({scrollTop: $('#maindivtwo').scrollTop() + ($('#optionbuttonscroll8title').offset().top - $('#maindivtwo').offset().top)});
        });
});

 