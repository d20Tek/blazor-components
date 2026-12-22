// Optional progressive enhancement for Timer, SpanTimer and CountdownTimer in static SSR apps. Without interactivity
// the server renders each timer once, with its correct value and data-* attributes; this script ticks them in the
// browser. At zero it shows the expiration message and dispatches a bubbling "d20tek:timer-expired" event, the
// static stand-in for the TimerExpired callback. Include it once, after blazor.web.js:
//   <script src="_content/D20Tek.BlazorComponents.Timer/Timer.ssr.js"></script>
(() => {
    "use strict";

    if (window.d20TekTimers) {
        return;
    }
    window.d20TekTimers = true;

    const timerSelector = "[data-d20tek-timer]";
    const fullDashArray = 283;
    const secondsPerMinute = 60;
    const secondsPerHour = 3600;
    const millisecondsPerDay = 86400000;
    const tickMilliseconds = 250;

    // Element -> tick state. Enhanced navigation can patch a timer's attributes in place, so the state remembers the
    // attributes it started from and restarts when they change.
    const timers = new Map();

    const pad = value => String(value).padStart(2, "0");

    // Mirrors TimeDisplayFormatter.FormatTimeRemaining: m:ss, or h:mm:ss when there are hours.
    function formatRadial(time, expirationMessage) {
        if (time <= 0) {
            return expirationMessage;
        }

        const hours = Math.floor(time / secondsPerHour);
        const remaining = time % secondsPerHour;
        const minutes = Math.floor(remaining / secondsPerMinute);
        const seconds = remaining % secondsPerMinute;
        return hours > 0 ? `${hours}:${pad(minutes)}:${pad(seconds)}` : `${minutes}:${pad(seconds)}`;
    }

    // Mirrors TimeDisplayFormatter.FormatTimeSpanRemaining: h:mm:ss, or dD h:mm:ss when there are days.
    function formatCountdown(milliseconds, expirationMessage) {
        if (Math.floor(milliseconds / 1000) <= 0) {
            return expirationMessage;
        }

        const days = Math.floor(milliseconds / millisecondsPerDay);
        const totalSeconds = Math.floor((milliseconds % millisecondsPerDay) / 1000);
        const hours = Math.floor(totalSeconds / secondsPerHour);
        const minutes = Math.floor((totalSeconds % secondsPerHour) / secondsPerMinute);
        const seconds = totalSeconds % secondsPerMinute;
        const time = `${hours}:${pad(minutes)}:${pad(seconds)}`;
        return days > 0 ? `${days}D ${time}` : time;
    }

    // Mirrors RadialTimerHelper.CalculateTimeFraction and the dash array in RadialTimer.
    function dashArray(remaining, duration) {
        const fraction = remaining / duration;
        const adjusted = fraction - (1 / duration) * (1 - fraction);
        return `${Math.ceil(adjusted * fullDashArray)} ${fullDashArray}`;
    }

    // Mirrors RadialTimerHelper.GetRemainingPathColor.
    function pathColor(remaining, data) {
        if (remaining <= Number(data.alert)) {
            return data.alertColor;
        }
        return remaining <= Number(data.warning) ? data.warningColor : data.remainingColor;
    }

    function signature(element) {
        return [...element.attributes]
            .filter(attribute => attribute.name.startsWith("data-"))
            .map(attribute => `${attribute.name}=${attribute.value}`)
            .join("|");
    }

    function renderRadial(element, elapsedSeconds) {
        const data = element.dataset;
        const remaining = Math.max(0, Number(data.remaining) - elapsedSeconds);
        const label = element.querySelector(".base-timer__label-inner");
        const path = element.querySelector(".base-timer__path-remaining");
        if (label) {
            label.textContent = formatRadial(remaining, data.expirationMessage);
        }
        if (path) {
            path.setAttribute("stroke-dasharray", dashArray(remaining, Number(data.duration)));
            path.setAttribute("style", `stroke: ${pathColor(remaining, data)}`);
        }
        return remaining <= 0;
    }

    function renderCountdown(element, elapsedMilliseconds) {
        const data = element.dataset;
        const remaining = Math.max(0, Number(data.remainingMs) - elapsedMilliseconds);
        const display = element.querySelector(".base-timer__display");
        if (display) {
            display.textContent = formatCountdown(remaining, data.expirationMessage);
        }
        return Math.floor(remaining / 1000) <= 0;
    }

    function tick() {
        const now = performance.now();

        document.querySelectorAll(timerSelector).forEach(element => {
            const current = signature(element);
            let state = timers.get(element);
            if (!state || state.signature !== current) {
                state = { signature: current, start: now, expired: false };
                timers.set(element, state);
            }
        });

        timers.forEach((state, element) => {
            // Stop driving timers that left the DOM or lost their attributes (an interactive render took over).
            if (!element.isConnected || !element.hasAttribute("data-d20tek-timer")) {
                timers.delete(element);
                return;
            }

            const elapsed = now - state.start;
            const expired = element.dataset.d20tekTimer === "countdown"
                ? renderCountdown(element, elapsed)
                : renderRadial(element, Math.floor(elapsed / 1000));

            if (expired && !state.expired) {
                state.expired = true;
                element.dispatchEvent(new CustomEvent("d20tek:timer-expired", { bubbles: true }));
            }
        });
    }

    function hookBlazor() {
        if (window.Blazor && typeof window.Blazor.addEventListener === "function") {
            window.Blazor.addEventListener("enhancedload", tick);
        }
    }

    if (document.readyState === "loading") {
        document.addEventListener("DOMContentLoaded", hookBlazor, { once: true });
    } else {
        hookBlazor();
    }

    tick();
    setInterval(tick, tickMilliseconds);
})();
