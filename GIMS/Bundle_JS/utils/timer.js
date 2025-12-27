function timer() {
  let hour = document.querySelector(".hours");
  let minutes = document.querySelector(".minutes")


  setInterval(() => {
      let times = new Date()
      let hrs = times.getHours();
      let mins = times.getMinutes()
      hour.innerHTML = hrs

      if (mins <= 9) {
          mins = String(mins).padStart(2, 0)
      }
      minutes.innerHTML = mins
      
  }, 1000)

}

timer()