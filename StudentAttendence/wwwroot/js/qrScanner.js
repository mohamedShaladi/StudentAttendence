let html5QrCode = null;
let dotNetRef = null;
let lastScanned = "";

export async function start(elementId, dotNetReference) {
    dotNetRef = dotNetReference;
    lastScanned = "";

    if (typeof Html5Qrcode === "undefined") {
        await dotNetRef.invokeMethodAsync("OnScannerError", "مكتبة مسح QR غير محمّلة.");
        return;
    }

    html5QrCode = new Html5Qrcode(elementId);
    const config = { fps: 10, qrbox: { width: 250, height: 250 }, aspectRatio: 1.0 };

    try {
        await html5QrCode.start(
            { facingMode: "environment" },
            config,
            (decodedText) => {
                if (!dotNetRef || decodedText === lastScanned)
                    return;
                lastScanned = decodedText;
                dotNetRef.invokeMethodAsync("OnQrScanned", decodedText);
            },
            () => { }
        );
    } catch (err) {
        await dotNetRef.invokeMethodAsync("OnScannerError", err?.message ?? String(err));
    }
}

export async function stop() {
    if (!html5QrCode)
        return;

    try {
        if (html5QrCode.isScanning) {
            await html5QrCode.stop();
        }
        html5QrCode.clear();
    } catch {
        // ignore cleanup errors
    } finally {
        html5QrCode = null;
        dotNetRef = null;
        lastScanned = "";
    }
}

export async function restart(elementId, dotNetReference) {
    await stop();
    await start(elementId, dotNetReference);
}
