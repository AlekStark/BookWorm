(function () {
    const THEME_KEY = 'theme';
    const TOGGLE_ID = 'themeToggle';
    const ICON_ID = 'themeIcon';

    // Применяем тему сразу при загрузке страницы (чтобы не мигало)
    const savedTheme = localStorage.getItem(THEME_KEY) || 'light';
    document.documentElement.setAttribute('data-bs-theme', savedTheme);
    updateIcon(savedTheme);

    // Вешаем обработчик на кнопку
    const toggleBtn = document.getElementById(TOGGLE_ID);
    if (toggleBtn) {
        toggleBtn.addEventListener('click', function () {
            const current = document.documentElement.getAttribute('data-bs-theme');
            const next = current === 'dark' ? 'light' : 'dark';
            document.documentElement.setAttribute('data-bs-theme', next);
            localStorage.setItem(THEME_KEY, next);
            updateIcon(next);
        });
    }

    function updateIcon(theme) {
        const iconEl = document.getElementById(ICON_ID);
        if (!iconEl) return;
        iconEl.textContent = theme === 'dark' ? '☀️' : '🌙';
    }
})();
