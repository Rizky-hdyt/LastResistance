# Cek isi ucapan hasil TTS dengan Whisper (bahasa Indonesia): teks yang terdengar vs naskah.
import glob, json, os, sys
import numpy as np
import soundfile as sf
import whisper

root = sys.argv[1]
script = {l["id"]: l["text"] for l in json.load(open(sys.argv[2], encoding="utf-8"))["lines"]}
model = whisper.load_model(sys.argv[3] if len(sys.argv) > 3 else "turbo", device="cuda",
                           download_root=os.path.join(os.path.expanduser("~"), ".voxcpm", "whisper"))
for path in sorted(glob.glob(os.path.join(root, "**", "*.wav"), recursive=True)):
    audio, sr = sf.read(path, dtype="float32")
    if audio.ndim > 1:
        audio = audio.mean(axis=1)
    if sr != 16000:  # resample linear ke 16 kHz
        n = int(len(audio) * 16000 / sr)
        audio = np.interp(np.linspace(0, len(audio) - 1, n), np.arange(len(audio)), audio).astype(np.float32)
    r = model.transcribe(audio, language="id", fp16=True)
    rel = os.path.relpath(path, root)
    lid = os.path.splitext(os.path.basename(path))[0]
    print(f"{rel}\n   dengar: {r['text'].strip()}\n   naskah: {script.get(lid, '-')}", flush=True)
