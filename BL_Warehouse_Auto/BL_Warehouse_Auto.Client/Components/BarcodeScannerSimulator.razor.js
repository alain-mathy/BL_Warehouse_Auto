// @ts-nocheck
let mediaStream = null;
let scanInterval = null;

// --- 1. AFFICHER UN CODE-BARRES SUR L'ÉCRAN DU PC ---
const CODE128_PATTERNS = [
    "11011001100", "11001101100", "11001100110", "10010011000", "10010001100", "10001001100", "10011001000", "10011000100", "10001100100", "11001001000",
    "11001000100", "11000100100", "10110011100", "10011011100", "10011001110", "10111001100", "10011101100", "10011100110", "11001110010", "11001011100",
    "11001001110", "11011100100", "11001110100", "11101101110", "11101001100", "11100101100", "11100100110", "11101100100", "11100110100", "11100110010",
    "11011011000", "11011000110", "11000110110", "10100011000", "10001011000", "10001000110", "10110001000", "10001101000", "10001100010", "11010001000",
    "11000101000", "11000100010", "10110111000", "10110001110", "10001101110", "10111011000", "10111000110", "10001110110", "11101110110", "11010001110",
    "11000101110", "11011101000", "11011100010", "11011101110", "11101011000", "11101000110", "11100010110", "11101101000", "11101100010", "11100011010",
    "11101111010", "11001000010", "11110001010", "10100110000", "10100001100", "10010110000", "10010000110", "10000101100", "10000100110", "10110010000",
    "10110000100", "10011010000", "10011000010", "10000110100", "10000110010", "11000010010", "11001010000", "11110111010", "11000010100", "10001111010",
    "10100111100", "10010111100", "10010011110", "10111100100", "10011110100", "10011110010", "11110100100", "11110010100", "11110010010", "11011011110",
    "11011110110", "11110110110", "10101111000", "10100011110", "10001011110", "10111101000", "10111100010", "11110101000", "11110100010", "10111011110",
    "10111101110", "11101011110", "11110101110", "11010000100", "11010010000", "11010011100", "1100011101011"
];

export function renderBarcodeOnScreen(canvasId, text) {
    const canvas = document.getElementById(canvasId);
    if (!canvas || !text) return;

    const codes = [104]; // Start B
    let checksum = 104;

    for (let i = 0; i < text.length; i++) {
        const charCode = text.charCodeAt(i) - 32;
        if (charCode >= 0 && charCode <= 94) {
            codes.push(charCode);
            checksum += charCode * (i + 1);
        }
    }

    codes.push(checksum % 103);
    codes.push(106); // Stop

    const binary = codes.map(c => CODE128_PATTERNS[c]).join("");
    const barWidth = 4; // Barres bien larges pour être lues facilement par un smartphone sur un écran PC
    const quietZone = 30;
    const width = binary.length * barWidth + quietZone * 2;
    const height = 140;

    canvas.width = width;
    canvas.height = height + 40;

    const ctx = canvas.getContext("2d");
    ctx.fillStyle = "#ffffff";
    ctx.fillRect(0, 0, canvas.width, canvas.height);

    ctx.fillStyle = "#000000";
    for (let i = 0; i < binary.length; i++) {
        if (binary[i] === "1") {
            ctx.fillRect(quietZone + i * barWidth, 15, barWidth, height);
        }
    }

    ctx.font = "bold 22px monospace";
    ctx.textAlign = "center";
    ctx.fillText(text, width / 2, height + 34);
}

// --- 2. SCANNER AVEC LA CAMÉRA DU SMARTPHONE ---
export async function startScanner(elementId, dotNetHelper) {
    const container = document.getElementById(elementId);
    if (!container) return;

    container.innerHTML = `<video id="${elementId}-video" style="width:100%; max-height:320px; border-radius:8px; background:#000;" autoplay playsinline muted></video>`;
    const video = document.getElementById(`${elementId}-video`);

    try {
        mediaStream = await navigator.mediaDevices.getUserMedia({
            video: { facingMode: { ideal: "environment" } },
            audio: false
        });
    } catch {
        mediaStream = await navigator.mediaDevices.getUserMedia({
            video: true,
            audio: false
        });
    }

    video.srcObject = mediaStream;
    await video.play();

    if ("BarcodeDetector" in window) {
        const detector = new BarcodeDetector({
            formats: ["ean_13", "ean_8", "code_128", "code_39", "qr_code", "upc_a", "upc_e"]
        });

        scanInterval = setInterval(async () => {
            if (!video || video.readyState < 2) return;
            try {
                const barcodes = await detector.detect(video);
                if (barcodes.length > 0) {
                    const code = barcodes[0].rawValue;
                    await stopScanner();
                    await dotNetHelper.invokeMethodAsync("OnCameraScanSuccess", code);
                }
            } catch { }
        }, 250);
    }
}

export async function stopScanner() {
    if (scanInterval) {
        clearInterval(scanInterval);
        scanInterval = null;
    }
    if (mediaStream) {
        mediaStream.getTracks().forEach(track => track.stop());
        mediaStream = null;
    }
}
