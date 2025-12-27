let dialogForm = document.getElementById("dialog-form")

let myDialogObj = dialogForm ? $(dialogForm).dialog({
  position: { my: "center center", at: "center ", },
  autoOpen: false,
  title: "Dialog Title",
  show: { effect: 'slide', speed: 1000 },
  modal: true,
  width: 400,
  height: 400,
}) : null;


export function ajaxModal(title, urls, width = 400, height = 400) {

  if (!urls) return

  $.ajax({
    url: urls,

    success: function (data) {
      // myDialogObj.dialog("title", title )
      myDialogObj.html(data);

      myDialogObj.dialog("option", "width", width);
      myDialogObj.dialog("option", "height", height);
      myDialogObj.dialog("option", "title", title)
      myDialogObj.dialog('open');
      //set the height and width as per your custom requirement or leave it, if you want auto adjustments.
      //open the dialog using object reference.
    },
    error: function (request) {

      myDialogObj.html("Sorry! Page Not Found");
      myDialogObj.dialog("option", "title", title)
      myDialogObj.dialog('open');

    }



  });
  return false;
}






export function globalModal(id,width,height,title,htm , clsBtn){
  let styleTableLoader = document.getElementById("style-table-loader")
   styleTableLoader ?  styleTableLoader.style.display = "none"   : "" 

let myDialogObj1 = id ? $(id).dialog({
  position: {   my: "center center",
  at: "center",
  of: window},
  autoOpen: false,
  title: "Dialog Title",
  show: { effect: 'slide', speed: 1000 },
  modal: true,
  width: 400,
  height: 400,
}) : null;



myDialogObj1.html(htm);
myDialogObj1.dialog("option", "width", width);
myDialogObj1.dialog("option", "height", height);
myDialogObj1.dialog("option", "title", title)
myDialogObj1.dialog('open');

    $(clsBtn).click(function () {
        myDialogObj1.dialog('close');

    })
}


// for pattern request page



