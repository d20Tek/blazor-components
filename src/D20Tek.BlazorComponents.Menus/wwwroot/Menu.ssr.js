// Optional progressive enhancement for PopoverPanel in static SSR apps. The panel opens and closes without this
// script (the browser's Popover API handles the trigger, light dismiss and Esc); this script closes it when
// navigation starts from inside it and after enhanced navigation. Include it once, after blazor.web.js:
//   <script src="_content/D20Tek.BlazorComponents.Menus/Menu.ssr.js"></script>
(() => {
    "use strict";

    if (window.d20TekPopoverMenus) {
        return;
    }
    window.d20TekPopoverMenus = true;

    const popoverSelector = ".d20tek-popover-panel__panel";

    function isOpen(popover) {
        try {
            return popover.matches(":popover-open");
        } catch {
            return false;
        }
    }

    function closeContaining(element) {
        const popover = element.closest(popoverSelector);
        if (popover && isOpen(popover)) {
            popover.hidePopover();
        }
    }

    // Popover open state is not an attribute, so an enhanced-navigation DOM update leaves an open panel open.
    // Close it when a link or form inside it starts the navigation, and after every enhanced load as a backstop.
    function closeAll() {
        document.querySelectorAll(popoverSelector).forEach(popover => {
            if (isOpen(popover)) {
                popover.hidePopover();
            }
        });
    }

    document.addEventListener("click", event => {
        if (!(event.target instanceof Element)) {
            return;
        }
        const link = event.target.closest("a[href]");
        if (link) {
            closeContaining(link);
        }
    });

    document.addEventListener("submit", event => {
        if (event.target instanceof Element) {
            closeContaining(event.target);
        }
    });

    function hookBlazor() {
        if (window.Blazor && typeof window.Blazor.addEventListener === "function") {
            window.Blazor.addEventListener("enhancedload", closeAll);
        }
    }

    if (document.readyState === "loading") {
        document.addEventListener("DOMContentLoaded", hookBlazor, { once: true });
    } else {
        hookBlazor();
    }
})();
