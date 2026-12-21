// Simple theme manager for the SSR sample app. Persists the selected theme in
// localStorage and applies it to <html> via data-theme + color-scheme so that
// the D20Tek components (which opt into dark via the data-theme marker and the
// host color-scheme) render in the chosen theme. Static SSR has no @onclick, so
// one document-level click listener handles the [data-theme-toggle] button.
(function () {
    const storageKey = 'd20tek-sample-theme';
    const root = document.documentElement;

    function saved() {
        try {
            return localStorage.getItem(storageKey) === 'dark' ? 'dark' : 'light';
        } catch {
            return 'light';
        }
    }

    function apply(theme) {
        // theme is 'light' or 'dark'.
        root.setAttribute('data-theme', theme);
        root.style.colorScheme = theme;
        for (const button of document.querySelectorAll('[data-theme-toggle]')) {
            button.setAttribute('aria-pressed', theme === 'dark' ? 'true' : 'false');
        }
    }

    // Apply as early as possible to avoid a flash of the wrong theme.
    apply(saved());

    // Attached once to the document, so it survives enhanced navigation replacing the page's elements.
    document.addEventListener('click', function (event) {
        const button = event.target instanceof Element ? event.target.closest('[data-theme-toggle]') : null;
        if (!button) {
            return;
        }

        const next = root.getAttribute('data-theme') === 'dark' ? 'light' : 'dark';
        apply(next);
        try {
            localStorage.setItem(storageKey, next);
        } catch {
            // Storage unavailable: the theme still applies for this page view.
        }
    });

    // blazor.web.js has run by DOMContentLoaded. Enhanced navigation patches the DOM from the server's markup,
    // which has no data-theme, so re-apply the saved theme after each enhanced page load.
    document.addEventListener('DOMContentLoaded', function () {
        apply(saved());
        if (window.Blazor && typeof window.Blazor.addEventListener === 'function') {
            window.Blazor.addEventListener('enhancedload', function () { apply(saved()); });
        }
    });
})();
