// Optional progressive enhancement for PopoverPanel and PopoverMenu in static SSR apps. Both open and close without
// this script (the browser's Popover API handles the trigger, light dismiss, Esc and focus return); this script
// closes them when navigation starts from inside them and after enhanced navigation, and adds menu keyboard support
// (arrow keys, Home/End, type-ahead, Tab closes). Include it once, after blazor.web.js:
//   <script src="_content/D20Tek.BlazorComponents.Menus/Menu.ssr.js"></script>
(() => {
    "use strict";

    if (window.d20TekPopoverMenus) {
        return;
    }
    window.d20TekPopoverMenus = true;

    const menuSelector = ".d20tek-popover-menu__popup";
    const popoverSelector = `.d20tek-popover-panel__panel, ${menuSelector}`;
    const itemSelector = '[role="menuitem"]:not([aria-disabled="true"]):not([disabled])';

    // Which item to focus when a menu opens: the trigger's ArrowUp asks for the last one.
    let focusOnOpen = "first";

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

    // Popover open state is not an attribute, so an enhanced-navigation DOM update leaves an open popover open.
    // Close it when a link or form inside it starts the navigation, and after every enhanced load as a backstop.
    function closeAll() {
        document.querySelectorAll(popoverSelector).forEach(popover => {
            if (isOpen(popover)) {
                popover.hidePopover();
            }
        });
    }

    function getItems(menu) {
        return Array.from(menu.querySelectorAll(itemSelector));
    }

    function moveFocus(menu, direction) {
        const items = getItems(menu);
        if (items.length === 0) {
            return;
        }

        let index = items.indexOf(document.activeElement);
        switch (direction) {
            case "first": index = 0; break;
            case "last": index = items.length - 1; break;
            case "next": index = index < 0 ? 0 : (index + 1) % items.length; break;
            case "previous": index = index <= 0 ? items.length - 1 : index - 1; break;
        }

        items[index].focus();
    }

    function typeAhead(menu, character) {
        const items = getItems(menu);
        const lower = character.toLowerCase();
        const start = items.indexOf(document.activeElement) + 1;

        for (let i = 0; i < items.length; i++) {
            const item = items[(start + i) % items.length];
            if ((item.textContent || "").trim().toLowerCase().startsWith(lower)) {
                item.focus();
                return;
            }
        }
    }

    function menuForTrigger(element) {
        const trigger = element.closest("button[popovertarget]");
        const target = trigger && document.getElementById(trigger.getAttribute("popovertarget"));
        return target && target.matches(menuSelector) ? target : null;
    }

    function handleMenuKey(event, menu) {
        switch (event.key) {
            case "ArrowDown": moveFocus(menu, "next"); break;
            case "ArrowUp": moveFocus(menu, "previous"); break;
            case "Home": moveFocus(menu, "first"); break;
            case "End": moveFocus(menu, "last"); break;
            case "Tab":
                // Hiding returns focus to the trigger, then the default Tab action moves past the menu.
                menu.hidePopover();
                return;
            default:
                if (event.key.length === 1 && !event.ctrlKey && !event.altKey && !event.metaKey) {
                    typeAhead(menu, event.key);
                    break;
                }
                return;
        }
        event.preventDefault();
    }

    function handleTriggerKey(event, menu) {
        if (event.key !== "ArrowDown" && event.key !== "ArrowUp") {
            return;
        }
        event.preventDefault();

        const direction = event.key === "ArrowDown" ? "first" : "last";
        if (isOpen(menu)) {
            moveFocus(menu, direction);
        } else {
            focusOnOpen = direction;
            menu.showPopover();
        }
    }

    document.addEventListener("keydown", event => {
        if (!(event.target instanceof Element) || event.defaultPrevented) {
            return;
        }

        const menu = event.target.closest(menuSelector);
        if (menu && isOpen(menu)) {
            handleMenuKey(event, menu);
            return;
        }

        const triggered = menuForTrigger(event.target);
        if (triggered) {
            handleTriggerKey(event, triggered);
        }
    });

    // toggle doesn't bubble, so listen in the capture phase. It fires after the menu is shown, so it can take focus.
    document.addEventListener("toggle", event => {
        const menu = event.target;
        if (!(menu instanceof Element) || !menu.matches(menuSelector)) {
            return;
        }

        if (event.newState === "open") {
            moveFocus(menu, focusOnOpen);
        }
        focusOnOpen = "first";
    }, true);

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
