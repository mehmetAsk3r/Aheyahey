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
        form.addEventListener("change", function () {
            var checked = form.querySelector("input[name=Target]:checked");
            if (!checked) return;
            summary.textContent = checked.value === current ? "Paket değişmiyor" : current + " → " + checked.value;
        });
    });

    // Medya: sürükle-bırak ve dosya seçimi; biçim ve boyut kontrolü.
    var drop = document.querySelector("[data-drop]");
    if (!drop) return;
    var input = drop.querySelector("[data-drop-input]");
    var queue = document.querySelector("[data-queue]");
    var count = document.querySelector("[data-queue-count]");
    var MB = 1024 * 1024;
    var rules = [
        { kind: "Ses", ext: ["mp3", "m4a", "aac"], max: 100 * MB },
        { kind: "Görsel", ext: ["jpg", "jpeg", "png", "webp"], max: 5 * MB }
    ];

    function sizeText(bytes) {
        return (bytes / MB).toLocaleString("tr-TR", { maximumFractionDigits: 1 }) + " MB";
    }

    function check(file) {
        var ext = (file.name.split(".").pop() || "").toLowerCase();
        var rule = rules.find(function (r) { return r.ext.indexOf(ext) >= 0; });
        if (!rule) return { ok: false, text: "Bu biçim desteklenmiyor. İzin verilenler: MP3, M4A, AAC, JPG, PNG, WEBP." };
        if (file.size > rule.max) return { ok: false, text: rule.kind + " dosyası en fazla " + sizeText(rule.max) + " olabilir; bu dosya " + sizeText(file.size) + "." };
        return { ok: true, text: rule.kind + " · " + sizeText(file.size) + " · Yüklemeye hazır" };
    }

    function refreshCount() {
        var items = queue.querySelectorAll("li");
        var bad = queue.querySelectorAll("li.is-error").length;
        count.textContent = items.length === 0 ? "Kuyruk boş"
            : items.length + " dosya · " + (items.length - bad) + " hazır · " + bad + " reddedildi";
    }

    function add(files) {
        Array.prototype.forEach.call(files, function (file) {
            var result = check(file);
            var li = document.createElement("li");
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
            remove.addEventListener("click", function () { li.remove(); refreshCount(); input.focus(); });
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
