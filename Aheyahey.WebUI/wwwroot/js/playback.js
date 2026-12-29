(() => {
    const panel = document.querySelector("[data-song]");
    const id = panel.dataset.song;
    const player = panel.querySelector("audio");
    const start = panel.querySelector("#listen");
    const message = panel.querySelector("[role=status]");
    const token = panel.querySelector("[name=__RequestVerificationToken]").value;

    async function post(url) {
        const response = await fetch(url, { method: "POST", headers: { RequestVerificationToken: token } });
        if (response.status === 401) location.assign("/Auth/Login?songId=" + id);
        if (response.status === 403) location.assign("/Auth/AccessDenied");
        if (!response.ok) throw new Error("Playback request failed");
        return response;
    }

    function reset() {
        player.hidden = true;
        start.hidden = start.disabled = false;
    }

    player.onended = reset;
    player.onerror = () => {
        reset();
        message.textContent = "Ses açılamadı. Erişiminizi kontrol edip tekrar deneyin.";
    };
    start.onclick = async () => {
        start.disabled = true;
        message.textContent = "";
        try {
            const response = await post("/Song/Playback/" + id);
            const { playbackId } = await response.json();
            player.onplaying = async () => {
                player.onplaying = null;
                try { await post("/Song/Play/" + id + "/" + playbackId); }
                catch { message.textContent = "Dinleme kaydedilemedi."; }
            };
            player.src = "/Song/Stream/" + id + "?playbackId=" + playbackId;
            player.hidden = false;
            start.hidden = true;
            await player.play();
        } catch (error) {
            if (error.name === "NotAllowedError") {
                message.textContent = "Oynatıcıdaki başlat düğmesine basın.";
                return;
            }
            reset();
            message.textContent = "Oynatma başlatılamadı.";
        }
    };
})();