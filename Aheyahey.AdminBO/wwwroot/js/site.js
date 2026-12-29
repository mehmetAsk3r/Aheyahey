// Aheyahey Yönetim Paneli: küçük sayfa davranışları. Kütüphane gerektirmez.
(function () {
    "use strict";

    var plans = ["Free", "Standard", "Premium", "Diamond"];

    // Şarkı formu: seçilen en düşük paketi kimlerin dinleyebileceğini yazar.
    document.querySelectorAll("[data-plan-hint]").forEach(function (box) {
        var text = box.querySelector("[data-plan-hint-text]");
        function update() {
            var checked = box.querySelector("input[type=radio]:checked");
            if (!checked) { text.textContent = "Bir paket seçin."; return; }
            var allowed = plans.slice(plans.indexOf(checked.value));
            text.textContent = allowed.length === plans.length
                ? "Free seçildi. Tüm üyeler bu şarkıyı dinleyebilir."
                : checked.value + " seçildi. " + allowed.join(", ").replace(/, ([^,]*)$/, " ve $1") + " üyeleri bu şarkıyı dinleyebilir.";
        }
        box.addEventListener("change", update);
        update();
    });

    // Paket değiştirme: değişiklik özetini günceller.
    document.querySelectorAll("[data-plan-change]").forEach(function (form) {
        var current = form.getAttribute("data-current");
        var summary = form.querySelector("[data-plan-summary]");
        function updatePlan() {
            var checked = form.querySelector("input[name=Target]:checked");
            if (!checked) return;
            form.querySelector('button[type="submit"]').disabled = checked.value === current;
            summary.textContent = checked.value === current ? "Paket değişmiyor" : current + " → " + checked.value;
        }
        form.addEventListener("change", updatePlan);
        updatePlan();
    });

    // Medya: sürükle-bırak ve dosya seçimi; biçim ve boyut kontrolü.
    var drop = document.querySelector("[data-drop]");
    if (!drop) return;
    var input = drop.querySelector("[data-drop-input]");
    var queue = document.querySelector("[data-queue]");
    var count = document.querySelector("[data-queue-count]");
    var MB = 1024 * 1024;
    var rules = [
        { kind: "Ses", ext: ["mp3", "m4a", "aac", "flac"], max: 100 * MB },
        { kind: "Görsel", ext: ["jpg", "jpeg", "png", "webp"], max: 5 * MB }
    ];

    function sizeText(bytes) {
        return (bytes / MB).toLocaleString("tr-TR", { maximumFractionDigits: 1 }) + " MB";
    }

    function check(file) {
        var ext = (file.name.split(".").pop() || "").toLowerCase();
        var rule = rules.find(function (r) { return r.ext.indexOf(ext) >= 0; });
        if (!file.size) return { ok: false, text: "Dosya boş." };
        if (!rule) return { ok: false, text: "Bu biçim desteklenmiyor. İzin verilenler: MP3, M4A, AAC, FLAC, JPG, PNG, WEBP." };
        if (file.size > rule.max) return { ok: false, text: rule.kind + " dosyası en fazla " + sizeText(rule.max) + " olabilir; bu dosya " + sizeText(file.size) + "." };
        return { ok: true, text: rule.kind + " · " + sizeText(file.size) + " · Yüklemeye hazır" };
    }

    const start = document.querySelector("[data-upload]");
    const pending = new Map();
    let busy = false;

    function send(file, row) {
        return new Promise(resolve => {
            const xhr = new XMLHttpRequest();
            const data = new FormData();
            data.append("file", file);
            data.append("__RequestVerificationToken", document.querySelector('input[name="__RequestVerificationToken"]').value);
            const detail = row.querySelector("small");
            const progress = document.createElement("progress");
            progress.max = 100;
            progress.value = 0;
            progress.setAttribute("aria-label", file.name);
            progress.style.accentColor = "var(--bo-accent)";
            detail.after(progress);
            xhr.open("POST", start.dataset.upload);
            xhr.responseType = "json";
            xhr.timeout = 300000;
            xhr.upload.onprogress = e => {
                if (!e.lengthComputable) return;
                progress.value = Math.floor(100 * e.loaded / e.total);
                detail.textContent = progress.value + "% aktarıldı";
            };
            xhr.upload.onload = () => {
                progress.removeAttribute("value");
                detail.textContent = "Sunucuda doğrulanıyor…";
            };
            xhr.onloadend = () => {
                progress.remove();
                const item = xhr.response;
                if (xhr.status === 200 && item && item.id) {
                    detail.textContent = "Yüklendi · #" + item.id;
                    row.className = "is-done";
                    const tr = document.querySelector("[data-library]").insertRow(0);
                    ["#" + item.id + " · " + item.name, item.contentType,
                        (item.size / 1024).toFixed(1) + " KB", item.duration ? item.duration.split(".")[0] : "—",
                        item.bitrate ? item.bitrate + " kbps" : "—"].forEach(value => tr.insertCell().textContent = value);
                    if (item.contentType.startsWith("audio/")) {
                        const button = document.createElement("button");
                        button.type = "button";
                        button.className = "btn btn-sm bo-btn-ghost";
                        button.dataset.preview = tr.parentElement.dataset.base + "/" + item.id;
                        button.dataset.title = item.name;
                        button.textContent = "▶ Ön dinle";
                        tr.cells[0].append(button);
                    }
                    const link = document.createElement("a");
                    link.href = document.querySelector("[data-library]").dataset.license + "/" + item.id;
                    link.className = "btn btn-sm bo-btn-ghost";
                    link.textContent = "Lisans eksik →";
                    tr.insertCell().append(link);
                } else {
                    row.className = "is-error";
                    detail.textContent = xhr.status === 400 || xhr.status === 413
                        ? "Dosya reddedildi. Biçimi, içeriği ve boyutu kontrol edin."
                        : "Yükleme doğrulanamadı. Oturumu ve kütüphaneyi kontrol edin.";
                }
                resolve();
            };
            xhr.send(data);
        });
    }

    start.addEventListener("click", async () => {
        busy = true;
        start.disabled = true;
        try {
            for (const [row, file] of pending) {
                row.querySelector("button").disabled = true;
                await send(file, row);
                pending.delete(row);
                row.querySelector("button").disabled = false;
                refreshCount();
            }
        } finally {
            busy = false;
            refreshCount();
        }
    });

    function refreshCount() {
        start.disabled = busy || !pending.size;
        var items = queue.querySelectorAll("li");
        var bad = queue.querySelectorAll("li.is-error").length;
        count.textContent = items.length === 0 ? "Kuyruk boş"
            : items.length + " dosya · " + pending.size + " bekliyor · " + queue.querySelectorAll("li.is-done").length + " yüklendi · " + bad + " reddedildi";
    }

    function add(files) {
        Array.prototype.forEach.call(files, function (file) {
            var result = check(file);
            var li = document.createElement("li");
            if (result.ok) pending.set(li, file);
            li.className = result.ok ? "is-ready" : "is-error";
            var info = document.createElement("div");
            var name = document.createElement("strong");
            name.textContent = file.name;
            var detail = document.createElement("small");
            detail.textContent = result.ok ? result.text : "Reddedildi: " + result.text;
            info.append(name, detail);
            var remove = document.createElement("button");
            remove.type = "button";
            remove.className = "btn btn-sm bo-btn-ghost";
            remove.textContent = "Kaldır";
            remove.setAttribute("aria-label", file.name + " dosyasını kuyruktan kaldır");
            remove.addEventListener("click", function () { pending.delete(li); li.remove(); refreshCount(); input.focus(); });
            li.append(info, remove);
            queue.append(li);
        });
        refreshCount();
    }

    input.addEventListener("change", function () { add(input.files); input.value = ""; });
    ["dragenter", "dragover"].forEach(function (type) {
        drop.addEventListener(type, function (e) { e.preventDefault(); drop.classList.add("is-over"); });
    });
    ["dragleave", "drop"].forEach(function (type) {
        drop.addEventListener(type, function () { drop.classList.remove("is-over"); });
    });
    drop.addEventListener("drop", function (e) { e.preventDefault(); add(e.dataTransfer.files); });
})();

(() => {
    const loader = document.getElementById("bo-loading");
    if (!loader) return;
    let timer;
    function loading(active) {
        clearTimeout(timer);
        loader.hidden = !active;
        document.querySelector("main").setAttribute("aria-busy", String(active));
        if (active) timer = setTimeout(() => loading(false), 30000);
    }
    window.addEventListener("pageshow", () => loading(false));
    window.addEventListener("keydown", e => { if (e.key === "Escape") loading(false); });
    window.addEventListener("click", e => {
        const a = e.target.closest("a[href]");
        if (e.defaultPrevented || e.button || e.ctrlKey || e.shiftKey || e.altKey || e.metaKey ||
            !a || a.target || a.download || a.origin !== location.origin || a.hash) return;
        loading(true);
    });
    window.addEventListener("submit", e => {
        if (e.defaultPrevented) return;
        const question = e.target.dataset.confirm;
        if (!loader.hidden || (question && !window.confirm(question))) e.preventDefault();
        else loading(true);
    });
})();

document.addEventListener("click", event => {
    const trigger = event.target.closest("[data-preview]");
    if (!trigger) return;
    const previous = document.querySelector("[data-player]");
    previous?.querySelector("audio").pause();
    previous?.remove();
    const panel = document.createElement("section");
    panel.dataset.player = "";
    panel.className = "bo-card bo-results my-3 p-3 d-flex align-items-center flex-wrap gap-2";
    panel.innerHTML = '<strong class="text-break flex-grow-1" role="status"></strong><audio controls class="mw-100"></audio><button type="button" class="btn bo-btn-ghost">Kapat</button>';
    const audio = panel.querySelector("audio");
    const title = panel.querySelector("strong");
    title.textContent = trigger.dataset.title;
    audio.src = trigger.dataset.preview;
    audio.onerror = () => title.textContent = "Ses açılamadı. Dosyayı ve oturumunuzu kontrol edin.";
    panel.querySelector("button").onclick = () => {
        audio.pause();
        panel.remove();
        trigger.focus();
    };
    trigger.closest("table").parentElement.before(panel);
    audio.play().catch(() => { if (!audio.error) title.textContent += " · Oynat düğmesine basın."; });
    panel.scrollIntoView({block: "nearest"});
});
