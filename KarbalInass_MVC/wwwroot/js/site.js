const menu = document.getElementById("menu");
menu.addEventListener("click", () => {
    const open = document.getElementById("links").classList.toggle("open");
    menu.setAttribute("aria-expanded", String(open));
});
