export function toastNotification(text, delay = 2500) {
    let toastTimer;
    clearTimeout(toastTimer)
    let toastDiv = document.createElement("div")
    toastDiv.innerText = text
    toastDiv.classList.add("toast_notification")
    document.body.append(toastDiv)
    toastDiv.classList.add("toast_opened")
    toastDiv.classList.remove("toast_closed")
    toastDiv.style.display = "block"
    toastTimer = setTimeout(() => {
        toastDiv.classList.remove("toast_opened")
        toastDiv.classList.add("toast_closed")
        toastDiv.style.display = "none"

    }, delay)

}