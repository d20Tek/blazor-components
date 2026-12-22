// Optional progressive enhancement for StaticDialog in static SSR apps. The dialog opens and closes without
// this script in browsers that support invoker commands and closedby; this script adds fallbacks for older
// browsers and keeps dialogs in step with Blazor enhanced navigation. Include it once, after blazor.web.js:
//   <script src="_content/D20Tek.BlazorComponents.Modal/Modal.ssr.js"></script>
(() => {
    "use strict";

    if (window.d20TekStaticDialog) {
        return;
    }
    window.d20TekStaticDialog = true;

    const dialogSelector = "dialog.static-dialog";
    const supportsCommands = "command" in HTMLButtonElement.prototype;
    const supportsClosedBy = "closedBy" in HTMLDialogElement.prototype;

    function findStaticDialog(id) {
        const dialog = id ? document.getElementById(id) : null;
        return dialog && dialog.matches(dialogSelector) ? dialog : null;
    }

    // Invoker commands fallback: <button commandfor="id" command="show-modal|close">.
    function handleCommand(target) {
        const button = target.closest("button[commandfor][command]");
        const dialog = button ? findStaticDialog(button.getAttribute("commandfor")) : null;
        if (!dialog) {
            return false;
        }

        const command = button.getAttribute("command").toLowerCase();
        if (command === "show-modal" && !dialog.open) {
            dialog.showModal();
        } else if (command === "close" && dialog.open) {
            dialog.close();
        }
        return true;
    }

    // closedby="any" fallback: close the top modal when a pointer press and click both land outside its box.
    // Backdrop clicks can target the dialog or the document element, so test positions rather than the target;
    // checking the press as well keeps a drag that starts inside the dialog from closing it.
    let lastPointerDown = null;

    function isOutside(dialog, x, y) {
        const rect = dialog.getBoundingClientRect();
        return x < rect.left || x > rect.right || y < rect.top || y > rect.bottom;
    }

    function topModalDialog() {
        const modals = Array.from(document.querySelectorAll(`${dialogSelector}[open]`)).filter(isModal);
        return modals.length > 0 ? modals[modals.length - 1] : null;
    }

    function handleBackdropClick(event) {
        // Keyboard-activated clicks report no pointer position.
        if (event.detail === 0) {
            return;
        }

        const dialog = event.target.closest(dialogSelector) ?? topModalDialog();
        if (!dialog || !isModal(dialog) || dialog.getAttribute("closedby") !== "any") {
            return;
        }

        const pressedOutside = !lastPointerDown || isOutside(dialog, lastPointerDown.x, lastPointerDown.y);
        if (pressedOutside && isOutside(dialog, event.clientX, event.clientY)) {
            dialog.close();
        }
    }

    // Close the dialog before a link inside it navigates, so enhanced navigation never updates the page
    // behind an open modal.
    function handleLinkClick(target) {
        const link = target.closest("a[href]");
        const dialog = link ? link.closest(dialogSelector) : null;
        if (dialog && dialog.open) {
            dialog.close();
        }
    }

    function isModal(dialog) {
        try {
            return dialog.matches(":modal");
        } catch {
            return false;
        }
    }

    // OpenOnRender renders the open attribute, which shows the dialog non-modally; upgrade it to a modal.
    function openOnRender() {
        document.querySelectorAll(`${dialogSelector}[data-open-on-render]`).forEach(dialog => {
            if (isModal(dialog)) {
                return;
            }
            if (dialog.open) {
                dialog.close();
            }
            dialog.showModal();
        });
    }

    // After enhanced navigation or an enhanced form post, close dialogs the new page did not ask to keep open.
    // Blazor's DOM update removes the open attribute from a modal dialog without taking it out of the top layer,
    // which leaves the page inert behind an invisible modal; close() ignores a dialog without the attribute,
    // so restore it first.
    function onEnhancedLoad() {
        document.querySelectorAll(`${dialogSelector}:not([data-open-on-render])`).forEach(dialog => {
            if (!dialog.open && !isModal(dialog)) {
                return;
            }
            if (!dialog.open) {
                dialog.setAttribute("open", "");
            }
            dialog.close();
        });
        openOnRender();
    }

    if (!supportsClosedBy) {
        document.addEventListener("pointerdown", event => {
            lastPointerDown = { x: event.clientX, y: event.clientY };
        }, true);
    }

    document.addEventListener("click", event => {
        if (!(event.target instanceof Element)) {
            return;
        }
        if (!supportsCommands && handleCommand(event.target)) {
            return;
        }
        handleLinkClick(event.target);
        if (!supportsClosedBy) {
            handleBackdropClick(event);
        }
    });

    function hookBlazor() {
        if (window.Blazor && typeof window.Blazor.addEventListener === "function") {
            window.Blazor.addEventListener("enhancedload", onEnhancedLoad);
            return true;
        }
        return false;
    }

    function onReady() {
        hookBlazor();
        openOnRender();
    }

    if (document.readyState === "loading") {
        document.addEventListener("DOMContentLoaded", onReady, { once: true });
    } else {
        onReady();
    }
})();
