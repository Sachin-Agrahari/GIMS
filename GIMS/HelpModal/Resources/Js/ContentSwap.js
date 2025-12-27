function swap_styleImage(){

$.ajaxSetup({beforeSend: function(xhr){
  if (xhr.overrideMimeType)
  {
    xhr.overrideMimeType("application/json");
  }
}
});

    $.getJSON( "Resources/Data/doc1.json", function( data ) {
     $("#helpTopic").text(data.helptopic_styleImage);
     $('#topicContent').text(data.topicContent_styleImage);
});
};

function swap_editOrder(){

$.ajaxSetup({beforeSend: function(xhr){
  if (xhr.overrideMimeType)
  {
    xhr.overrideMimeType("application/json");
  }
}
});

    $.getJSON( "Resources/Data/doc1.json", function( data ) {
     $("#helpTopic").text(data.helptopic_editOrder);
     $('#topicContent').text(data.topicContent_editOrder);
});
};

function swap_orderBreakup(){

$.ajaxSetup({beforeSend: function(xhr){
  if (xhr.overrideMimeType)
  {
    xhr.overrideMimeType("application/json");
  }
}
});

    $.getJSON( "Resources/Data/doc1.json", function( data ) {
     $("#helpTopic").text(data.helptopic_orderBreakup);
     $('#topicContent').text(data.topicContent_orderBreakup);
});
};

function swap_sizeBreakup(){

$.ajaxSetup({beforeSend: function(xhr){
  if (xhr.overrideMimeType)
  {
    xhr.overrideMimeType("application/json");
  }
}
});

    $.getJSON( "Resources/Data/doc1.json", function( data ) {
     $("#helpTopic").text(data.helptopic_sizeBreakup);
     $('#topicContent').text(data.topicContent_sizeBreakup);
});
};

function swap_summaryReport(){

$.ajaxSetup({beforeSend: function(xhr){
  if (xhr.overrideMimeType)
  {
    xhr.overrideMimeType("application/json");
  }
}
});

    $.getJSON( "Resources/Data/doc1.json", function( data ) {
     $("#helpTopic").text(data.helptopic_summaryReport);
     $('#topicContent').text(data.topicContent_summaryReport);
});
};

function swap_detailReport(){

$.ajaxSetup({beforeSend: function(xhr){
  if (xhr.overrideMimeType)
  {
    xhr.overrideMimeType("application/json");
  }
}
});

    $.getJSON( "Resources/Data/doc1.json", function( data ) {
     $("#helpTopic").text(data.helptopic_detailReport);
     $('#topicContent').text(data.topicContent_detailReport);
});
};

function swap_budget(){

$.ajaxSetup({beforeSend: function(xhr){
  if (xhr.overrideMimeType)
  {
    xhr.overrideMimeType("application/json");
  }
}
});

    $.getJSON( "Resources/Data/doc1.json", function( data ) {
     $("#helpTopic").text(data.helptopic_budget);
     $('#topicContent').text(data.topicContent_budget);
});
};

function swap_BOM(){

$.ajaxSetup({beforeSend: function(xhr){
  if (xhr.overrideMimeType)
  {
    xhr.overrideMimeType("application/json");
  }
}
});

    $.getJSON( "Resources/Data/doc1.json", function( data ) {
     $("#helpTopic").text(data.helptopic_BOM);
     $('#topicContent').text(data.topicContent_BOM);
});
};

function swap_statusUpdate(){

$.ajaxSetup({beforeSend: function(xhr){
  if (xhr.overrideMimeType)
  {
    xhr.overrideMimeType("application/json");
  }
}
});

    $.getJSON( "Resources/Data/doc1.json", function( data ) {
     $("#helpTopic").text(data.helptopic_statusUpdate);
     $('#topicContent').text(data.topicContent_statusUpdate);
});
};

function swap_orderBreakup_detail()
      {
        document.getElementById("scrImg").src='Resources/Img/OrderBreakupForm.jpg';
$.ajaxSetup({beforeSend: function(xhr){
  if (xhr.overrideMimeType)
  {
    xhr.overrideMimeType("application/json");
  }
}
});

    $.getJSON( "Resources/Data/doc1.json", function( data ) {
     $("#helpTopic").text(data.helptopic_helptopic_orderBreakup_detail);
     $('#topicContent').text(data.topicContent_orderBreakup_detail);
});
};

function swap_sizeBreakup_detail()
      {
        document.getElementById("scrImg").src='Resources/Img/sizeBreakup_detail.jpg';
$.ajaxSetup({beforeSend: function(xhr){
  if (xhr.overrideMimeType)
  {
    xhr.overrideMimeType("application/json");
  }
}
});

    $.getJSON( "Resources/Data/doc1.json", function( data ) {
     $("#helpTopic").text(data.helptopic_sizeBreakup_detail);
     $('#topicContent').text(data.topicContent_sizeBreakup_detail);
});
};

function swap_summaryReport_detail()
      {
        document.getElementById("scrImg").src='Resources/Img/summaryReport_detail.jpg';
$.ajaxSetup({beforeSend: function(xhr){
  if (xhr.overrideMimeType)
  {
    xhr.overrideMimeType("application/json");
  }
}
});

    $.getJSON( "Resources/Data/doc1.json", function( data ) {
     $("#helpTopic").text(data.helptopic_summaryReport_detail);
     $('#topicContent').text(data.topicContent_summaryReport_detail);
});
};

function swap_detailReport_detail()
      {
        document.getElementById("scrImg").src='Resources/Img/detailReport_detail.jpg';
$.ajaxSetup({beforeSend: function(xhr){
  if (xhr.overrideMimeType)
  {
    xhr.overrideMimeType("application/json");
  }
}
});

    $.getJSON( "Resources/Data/doc1.json", function( data ) {
     $("#helpTopic").text(data.helptopic_detailReport_detail);
     $('#topicContent').text(data.topicContent_detailReport_detail);
});
};

function swap_budget_detail()
      {
        document.getElementById("scrImg").src='Resources/Img/budget_detail.jpg';
$.ajaxSetup({beforeSend: function(xhr){
  if (xhr.overrideMimeType)
  {
    xhr.overrideMimeType("application/json");
  }
}
});

    $.getJSON( "Resources/Data/doc1.json", function( data ) {
     $("#helpTopic").text(data.helptopic_budget_detail);
     $('#topicContent').text(data.topicContent_budget_detail);
});
};

function swap_BOM_detail()
      {
        document.getElementById("scrImg").src='Resources/Img/BOM_detail.jpg';
$.ajaxSetup({beforeSend: function(xhr){
  if (xhr.overrideMimeType)
  {
    xhr.overrideMimeType("application/json");
  }
}
});

    $.getJSON( "Resources/Data/doc1.json", function( data ) {
     $("#helpTopic").text(data.helptopic_BOM_detail);
     $('#topicContent').text(data.topicContent_BOM_detail);
});
};


function swap_statusUpdate_detail()
      {
        document.getElementById("scrImg").src='Resources/Img/statusUpdate_detail.jpg';
$.ajaxSetup({beforeSend: function(xhr){
  if (xhr.overrideMimeType)
  {
    xhr.overrideMimeType("application/json");
  }
}
});

    $.getJSON( "Resources/Data/doc1.json", function( data ) {
     $("#helpTopic").text(data.helptopic_statusUpdate_detail);
     $('#topicContent').text(data.topicContent_statusUpdate_detail);
});
};