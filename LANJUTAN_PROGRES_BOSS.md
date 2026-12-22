# Serah-Terima Progres: Boss & Map Core (dari sesi Antigravity, 16–17 Des 2026)

## STATUS 17 Des 2026 (sesi Claude Code) — boss L1–L3 SUDAH TERPASANG
Keputusan user 17 Des: (1) SUBJECT-07 dipasang di Level 3, (2) game tetap 3 map: The Commander + map Core hanya diimpor,
Final_CoreFacility tetap disembunyikan, (3) angka serangan khusus = Ground Slam Brute (23 damage, 3 tile, mulai fase 2).

Selesai dan diuji di Play mode (Console 0 error):
- To-Do 1: angka karangan di `MutantBossData`/`SangJagalData` diganti 23 / 3 tile / fase 2 (+ `specialFromPhase`).
- To-Do 2: impor lewat `AgentScripts/PasangBossBaru.cs` (bukan ImporBossDanMapCore, karena itu mengiris ulang sheet lama).
- To-Do 3: kolider Satpam (1,30 × 2,53), Jagal (spriteScale 85/70 = 1,214), titik mulut, frame tanda/kena sheet baru.
- To-Do 4–6: SUBJECT-07 = `MutantZombieBoss` + `Data/Boss_Subject07.asset` (bukan script baru). Serangan khusus ketiga boss
  tersambung. Pintu EXIT Level 3 terkunci sampai SUBJECT-07 kalah. Satpam & SUBJECT-07 kini berjalan di sela serangan.
- To-Do 8: `AgentScripts/UjiBossRevisi.cs` (lawan / khusus / kalahkan) untuk Level 1, 2, 3: semua lolos.
- Dokumen diperbarui: GDD A.1, LDD 3.4, Tabel Data 7, Art Guide 4 & 8, PRD 11 #8, Riwayat §18, CLAUDE.md.

- Lanjutan: 33 sheet boss L1–L3 dirapikan (`AgentScripts/RapikanSheetBoss.cs`; asli di `_Cadangan/BossSebelumRapi_17Des`).
  Menjalankan ulang selalu mulai dari cadangan itu. Sheet The Commander belum dirapikan (belum dipakai).

Ditunda (keputusan tim): To-Do 7 (The Commander + map Core di Final_CoreFacility). Script `CommanderBoss` belum dibuat.
Catatan: scene Uji_Kota/Uji_Pabrik/Uji_Lab (scene uji lama) tidak ikut diperbarui.

> Catatan ini disusun dari log sesi Antigravity CLI yang terhenti karena limit kuota.
> Klaim "sudah selesai / 0 error" di bawah ini berasal dari agen sebelumnya, jadi **periksa dulu** sebelum dianggap benar.

## Info Proyek
- Proyek: **Last Resistance**, Unity 6.6 / URP 2D, 2D action platformer post-apocalyptic
- Lokasi: `C:/project uji coba/LastResistance`
- Aturan pixel art: PPU 32, Filter Point, Compression None, Pixel Perfect Camera 640×360
- Palet master: `Assets/02_palet_master.png` (51 warna, outline `#1B1A20` 1 px, tanpa neon/cyan)
- Referensi tinggi karakter: Rex 63–64 px (frame 96×96), Zombie 60 px, Soldier 64–65 px
- Panduan developer: `CLAUDE.md`, `Docs/Art-Audio-Guide.md`, `Docs/Level-Design-Document.md`, `Docs/GDD.md`, `Docs/Riwayat-Perubahan-Dokumen.md`

## Permintaan User (yang harus tetap dipegang)
- Buat ulang boss Level 1, 2, 3, dan Boss Final, plus map Final.
- Tinggi badan boss **84–85 px** (sedikit lebih tinggi dari Rex, jauh di bawah boss lama 96–99 px).
- Gaya pixel art harus **sama dengan Rex, Zombie, Soldier**. Warna kalem, tidak terlalu menyala/kontras, bentuk tidak terlalu aneh.
- Boss Level 1 & 3 harus **menyeramkan/misterius**.
- Tiap boss punya **minimal 1 serangan khusus**.
- Frame tiap sheet konsisten, tidak ada yang rusak/terpotong, gerakan mulus.
- Map Final harus nyambung dengan konsep 3 map lain (Kota → Pabrik → Lab).

## Yang Sudah Selesai (menurut agen sebelumnya)
Semua boss: frame 192×128 px (rantai Sang Jagal 288×128), pivot Bottom-Center, kaki rata di baris bawah, 0 piksel di luar palet master.

| Boss | Tinggi | Sheet | Folder | Serangan khusus |
|---|---|---|---|---|
| L1 Satpam Mutan (horor parasit mall: wajah tertutup bayangan topi retak, akar daging parasit di bahu jadi sabit tulang-sulur) | 84 px | 8 | `Assets/_Project/Art/Bosses/SatpamMutan` | `satpam_serangan_khusus_erupsi_sulur_192x128_8frame.png` (Erupsi Akar Parasit) |
| L2 Sang Jagal (helm olive + masker gas lensa oker, tabung baja di punggung, golok jagal, rantai) | 85 px | 17 | `Assets/_Project/Art/Bosses/SangJagal` | `serangan_khusus_sembur_limbah_8frame_10fps.png` (Semburan Uap Limbah) |
| L3 SUBJECT-07 (helm segel besi buta dengan celah amber, straitjacket lab compang-camping, belenggu, cakar pucat) | 84 px | 8 | `Assets/_Project/Art/Bosses/Subject07` | `subject07_serangan_khusus_ledakan_belenggu_192x128_8frame.png` (Ledakan Belenggu Psikis) |
| Final The Commander (zirah taktis arang/gunmetal, visor amber, jubah perwira navy, senapan serbu) | 85 px | 8 | `Assets/_Project/Art/Bosses/TheCommander` | `commander_serangan_khusus_core_overload_192x128_8frame.png` (Core Overload, GDD 5.2) |

Map Final – The CORE Facility:
- Koridor 2880×540 (4 layer + `collision.json`): `Assets/_Project/Art/Environment/Maps/Core`
- Ruang boss 960×540 (4 layer + `collision.json`, 2 blok generator cover + 3 catwalk): `Assets/_Project/Art/Environment/Maps/Core/Boss`

Lainnya:
- Importer Unity: `AgentScripts/ImporBossDanMapCore.cs` → `unity command execute ImporBossDanMapCore.Run` (slice semua sheet boss + layer map Core)
- Pratinjau: `_TinjauMap/BossDanCoreBaru/` (`comparison_3x.png`, `contact_*.png`, `preview_core_*.png`)
- Cadangan sprite boss lama: `_Cadangan/BossLama_16Des`

## Yang Sedang Dikerjakan Saat Terhenti: "pasang ke projectnya"
Rencana agen sebelumnya:
1. Pasang semua sprite sheet keempat boss (termasuk jalan & serangan khusus) dan map Core ke project Unity.
2. Hubungkan keempat level ke katalog map & menu.
3. Verifikasi lewat Unity CLI: tanpa error kompilasi maupun runtime.

Progres terakhir sebelum limit:
- **Sudah mengedit `MutantBossData.cs` dan `SangJagalData.cs`.** Edit ini bisa saja **setengah jadi**, jadi periksa dulu dan cek error kompilasi di Unity.
- File yang sudah dibaca sebagai konteks: `BuildUjiMap.cs` (tellFrame/hitFrame sekitar baris 703–712), `BuildFinal.cs`, `MutantZombieBoss.cs`, `SangJagalBoss.cs`, `BossSpore.cs`, `BossShockwave.cs`, `BossHealthBar.cs`, `GameVictory.cs`, `GameAudio.cs` (ID audio yang dibutuhkan sudah ada), `AreaTimer.cs`, `PlayerCharacterApplier.cs`, `EditorBuildSettings.asset` (kedua varian ending aktif di build settings).
- Kondisi awal: Level 3 belum punya boss (pintu EXIT langsung terbuka); `Final_CoreFacility` sempat disembunyikan (revisi 14 Des 2026).

## Sisa To-Do
1. Cek & selesaikan edit `MutantBossData.cs` dan `SangJagalData.cs`.
2. Jalankan importer `ImporBossDanMapCore.Run` (atau impor manual dengan setting yang sama).
3. Sesuaikan collider/scale prefab SatpamMutan & SangJagal untuk tinggi baru 84–85 px. Pastikan tellFrame/hitFrame cocok dengan jumlah frame baru.
4. Buat script + data boss untuk SUBJECT-07 dan The Commander (pola sama dengan boss yang ada).
5. Sambungkan logika serangan khusus keempat boss ke script boss masing-masing.
6. Pasang SUBJECT-07 di `Level3_ContaminatedZone` (ganti EXIT yang langsung terbuka dengan pertarungan boss).
7. Pasang The Commander + map Core di `Final_CoreFacility`, munculkan lagi di katalog map/menu & build settings.
8. Uji main tiap level: tidak ada error di Console, animasi mulus, boss tidak melayang/terpotong.

## Catatan Penting
- Skrip pipeline pixel art (pixel_tools.js, master_palette_51.js, template_sheet_tools.js, assemble_perfect_sheets.js, build_smooth_boss_sheets_v3.js, dll.) ada **di luar folder proyek**:
  `C:\Users\Lenovo\.gemini\antigravity-cli\brain\a3a719c1-31e9-4a86-b271-1819c7843b6e\scratch\`
  Salin ke proyek (misalnya `AgentScripts/pixel_pipeline/`) kalau masih mau dipakai.
- Sprite dibuat dengan generator gambar (Nano Banana) di Antigravity lalu dikuantisasi ke palet. Claude tidak punya generator gambar yang sama. Revisi sprite berikutnya lebih cocok dilakukan dengan edit piksel lewat skrip atau Aseprite.
