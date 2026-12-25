(() => {
    const panel = document.querySelector("[data-dashboard]");
    const button = document.getElementById("reload-dashboard");
    const error = document.getElementById("dashboard-error");
    const skeleton = document.getElementById("dashboard-pending");
    function animate(node) {
        const value = Number(node.dataset.count);
        if (!value || matchMedia("(prefers-reduced-motion: reduce)").matches) return;
        const format = new Intl.NumberFormat("tr-TR");
        const start = performance.now();
        function tick(time) {
            const t = Math.min(1, Math.max(0, (time - start) / 720));
            node.textContent = format.format(Math.round(value * (1 - (1 - t) ** 3)));
            if (t < 1) requestAnimationFrame(tick);
        }
        requestAnimationFrame(tick);
    }
    async function load() {
        button.disabled = true;
        error.hidden = true;
        panel.setAttribute("aria-busy", "true");
        panel.replaceChildren(skeleton.content.cloneNode(true));
        try {
            const response = await fetch(panel.dataset.dashboard, { cache: "no-store" });
            if (response.redirected) { location.reload(); return; }
            if (!response.ok) throw new Error();
            const fragment = new DOMParser().parseFromString(await response.text(), "text/html");
            const summary = fragment.querySelector("[data-statistics]");
            if (!summary) throw new Error();
            panel.replaceChildren(summary);
            summary.querySelectorAll("[data-count]").forEach(animate);
        } catch {
            panel.replaceChildren();
            error.hidden = false;
        } finally {
            button.disabled = false;
            panel.setAttribute("aria-busy", "false");
        }
    }
    button.addEventListener("click", load);
    load();
})();