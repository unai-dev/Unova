// Muestra u oculta la contraseña. Login es SSR estatico, asi que ahi no funcionan los eventos de Blazor (@onclick).
// Se escucha en document para que siga funcionando tras la navegacion mejorada, que no vuelve a ejecutar scripts
document.addEventListener("click", function (e) {
    var button = e.target.closest(".pwd-toggle");
    if (!button) return;
    var input = document.getElementById(button.getAttribute("aria-controls"));
    var show = input.type === "password";
    input.type = show ? "text" : "password";
    button.setAttribute("aria-pressed", show);
});
