(function () {
    var themeKey = "biblioteka-theme";
    var isDarkMode = localStorage.getItem(themeKey) === "dark";

    if (isDarkMode) {
        document.documentElement.classList.add("dark-mode");
    }

    document.addEventListener("DOMContentLoaded", function () {
        var button = document.getElementById("themeToggle");
        var icon = button.querySelector(".material-icons");

        function updateButton() {
            isDarkMode = document.documentElement.classList.contains("dark-mode");
            var label = isDarkMode ? "Przełącz na tryb jasny" : "Przełącz na tryb nocny";

            icon.textContent = isDarkMode ? "nights_stay" : "wb_sunny";
            button.setAttribute("aria-label", label);
            button.setAttribute("title", label);
            button.setAttribute("aria-pressed", isDarkMode);
        }

        button.addEventListener("click", function () {
            isDarkMode = document.documentElement.classList.toggle("dark-mode");
            localStorage.setItem(themeKey, isDarkMode ? "dark" : "light");
            updateButton();
        });

        updateButton();
    });
})();
