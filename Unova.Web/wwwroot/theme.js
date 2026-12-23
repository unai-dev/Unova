// Aplica el tema guardado antes de pintar, para que no haya destello. Los ids validos vienen de <html data-themes>
(function () {
    var KEY = "unova.theme";
    var root = document.documentElement;
    var ids = (root.dataset.themes || "").split(" ");

    function read() {
        var saved = null;
        try { saved = localStorage.getItem(KEY); } catch (e) { }
        //Valores de la version anterior, que solo tenia claro y oscuro
        if (saved === "light") saved = "bosque";
        if (saved === "dark") saved = "noche";
        if (ids.indexOf(saved) >= 0) return saved;
        return matchMedia("(prefers-color-scheme: dark)").matches ? "noche" : "bosque";
    }

    root.dataset.theme = read();

    window.unovaTheme = {
        get: read,
        set: function (id) {
            try { localStorage.setItem(KEY, id); } catch (e) { }
            root.dataset.theme = id;
        }
    };
})();

// Igual con la tipografia. Los ids validos vienen de <html data-fonts>
(function () {
    var KEY = "unova.font";
    var root = document.documentElement;
    var ids = (root.dataset.fonts || "").split(" ");

    function read() {
        var saved = null;
        try { saved = localStorage.getItem(KEY); } catch (e) { }
        return ids.indexOf(saved) >= 0 ? saved : "unova";
    }

    root.dataset.font = read();

    window.unovaFont = {
        get: read,
        set: function (id) {
            try { localStorage.setItem(KEY, id); } catch (e) { }
            root.dataset.font = id;
        }
    };
})();
