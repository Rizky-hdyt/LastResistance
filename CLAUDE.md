# Last Resistance – Kelompok 6

Game 2D Action Platformer / Run-and-Gun bertema post-apocalyptic untuk PC (keyboard + mouse), single player.
Tugas mata kuliah Pengembangan Gim UII.

Balas dan jelaskan dalam bahasa Indonesia. Nama class, variabel, dan file boleh bahasa Inggris.

## Teknologi

- Unity 6.6, terpasang 6000.6.3f1 (nomor patch final masih keputusan terbuka #5 di Docs/PRD.md bagian 11, sampai seluruh tim sepakat).
- Template Universal 2D (URP 2D), bahasa C#.
- Input memakai Input System (Input Actions), karena Settings butuh key rebinding (GDD 6.8).
- Pixel art: Pixels Per Unit 32 (1 tile = 32 px = 1 unit), Filter Mode Point, Compression None.
- Kamera: Pixel Perfect Camera, reference resolution 640 × 360, Crop Frame Windowbox (GDD Technical Specs, Art & Audio Guide 1).

## Sumber kebenaran (folder Docs/)

| File | Isi | Kapan dibaca |
| --- | --- | --- |
| Docs/GDD.md | Semua aturan permainan | Selalu. Jika dokumen lain berbeda, GDD yang menang |
| Docs/PRD.md | Scene (4.1), sistem (4.2), MVP (5), urutan kerja (6), keputusan terbuka (11) | Saat memilih apa yang dikerjakan |
| Docs/Tabel-Data.md | Semua angka (kecepatan, damage, ammo, waktu) | Saat menulis nilai gameplay |
| Docs/Level-Design-Document.md | Segmen level, letak musuh dan peti, pola boss | Saat membangun level dan boss |
| Docs/Art-Audio-Guide.md | Pengaturan impor, animasi, daftar aset | Saat mengimpor aset dan membuat animasi |

Cara membaca rujukan: huruf + angka (A.8, C.4) = bagian elemen formal dan dinamika di GDD. Angka saja (4.1, 9.3) = bagian Design Document di GDD.

## Aturan kerja

1. **Ikuti urutan Development Priority** (PRD 6) dan MVP (PRD 5). Karakter hanya Rex dengan rifle (revisi 13 Desember 2026; Kai dihapus). Musuh hanya Zombie Man dan Soldier dasar dulu; NPC dan puzzle map lama dihapus dari Level 1–3 (revisi 13 Desember 2026 malam). Cutscene pembuka dihapus dan boss area Level 1–2 memakai sprite Satpam Mutan dan Sang Jagal v2 (14 Desember 2026). Game cukup 3 map dulu: Final_CoreFacility disembunyikan (keluar dari ArenaCatalog dan Build Settings), Contaminated Zone area terakhir lalu layar Ending. Level 1–3 sepenuhnya map revisi 5: pintu bantuan Soldier dan objek map lama dihapus (Soldier bantuan masuk dari tepi layar, usulan), sprite boss ronde 3 (Jagal: jalan, rantai, aum, sakit, mati masih v2), crosshair + Rex menghadap crosshair, cahaya dan dither map dihaluskan oleh AgentScripts/HaluskanCahaya.cs (14 Desember 2026). Boss dibuat ulang setinggi 84–85 px (17 Desember 2026): Satpam Mutan (L1), Sang Jagal (L2), dan SUBJECT-07 (L3, pintu EXIT terbuka saat ia kalah), masing-masing 1 serangan khusus mulai fase 2 (angka Ground Slam), dipasang AgentScripts/PasangBossBaru.cs. Sheet The Commander dan map Core baru hanya diimpor; Final_CoreFacility tetap disembunyikan. Satpam Mutan (L1) diganti versi pentungan setinggi 118 px dan lari lurus melewati objek ruang boss mall, dipasang AgentScripts/PasangSatpamPentungan.cs (22 Desember 2026). Sang Jagal (L2) diganti versi v4 zombie tukang jagal setinggi 118 px dengan serangan khusus Lompat Tebas, dipasang AgentScripts/PasangJagalV4.cs (23 Desember 2026). Semua layar menu dan HUD ditata ulang AgentScripts/RapikanUI.cs (font: BuatHuruf.cs), suara tembakan dipasang AgentScripts/PasangSuaraTembak.cs; skrip UI dan audio yang lebih lama jangan dijalankan lagi (23 Desember 2026). Setiap boss area punya 3 serangan khusus mulai fase 2 (menggantikan yang 1) dan SUBJECT-07 memakai sprite baru setinggi 118 px, dipasang AgentScripts/PasangBossKhusus.cs; skrip pasang boss yang lebih lama jangan dijalankan lagi (24 Desember 2026). Tangga panjat/miring + penanda W/S dipasang AgentScripts/PasangTangga.cs, gerak/kamera halus + klip loop dirapikan AgentScripts/HaluskanGerak.cs, dan suasana map Level 1–3 + pergeseran checkpoint dipasang AgentScripts/PasangMapHidup.cs (25 Desember 2026).
2. **Jangan menambah fitur di luar scope**: tanpa open world, multiplayer, crafting kompleks, skill tree, toko/mata uang, simpan di tengah area. Yang disimpan hanya Time Record, Ranking lokal, dan progres arena di pintu keluar area (GDD A.8 dan 2, revisi 9 Desember 2026; sejak 13 Desember 2026 satu profil lokal, tanpa username dan pilih karakter). Ide baru ditandai sebagai **usulan** dan ditanyakan dulu.
3. **Angka gameplay tidak di-hardcode.** Simpan di ScriptableObject di `Assets/_Project/Data/`, dengan nilai awal dari Docs/Tabel-Data.md. Semua angka di sana masih nilai awal untuk playtest.
4. **Jangan mengarang angka atau aturan.** Jika sesuatu belum ada di dokumen atau tercatat di PRD 11, tanyakan dulu.
5. **Satu MonoBehaviour per file `.cs`**, nama file sama dengan nama class (agar build player tidak rusak).
6. Script disimpan di `Assets/_Project/Scripts/<Sistem>/` sesuai struktur di bawah.
7. **Editor terhubung lewat Unity CLI.** Jalankan `unity status` lebih dulu. Jika state `ready`, ubah scene, GameObject, dan prefab lewat Editor (`unity command ...`), jangan mengedit file `.unity`, `.prefab`, atau `.asset` secara manual.
8. Jika Editor masuk Safe Mode karena error kompilasi, perbaiki error C# dulu.
9. Setelah selesai satu bagian, jelaskan singkat apa yang berubah dan cara mengujinya di Play mode.
10. Jika aturan di GDD terasa salah atau tidak bisa dibuat, laporkan ke tim. GDD diubah lebih dulu, baru kodenya.

## Struktur folder

```
Assets/_Project/
├── Scenes/        # nama scene sesuai PRD 4.1
├── Scripts/
│   ├── Player/        # movement, jump, coyote time, jump buffer, dash
│   ├── Combat/        # melee, ranged, aim ke kursor
│   ├── Weapons/       # weapon slot, swap, ammo, reload
│   ├── Health/        # HP, kebal setelah terkena serangan
│   ├── Lives/         # nyawa, checkpoint, respawn, reset area
│   ├── Enemies/       # Mutant, Soldier, Robot, Monster + kemampuan tersembunyi
│   ├── Bosses/        # fase, tanda serangan
│   ├── Inventory/     # storage 6 slot, peti, pickup, drop
│   ├── Interaction/   # penanda [E]
│   ├── Level/         # trap, puzzle, Secret Mission
│   ├── Meta/          # timer, ranking lokal, settings
│   ├── UI/            # HUD, inventory, pause, area result, game over
│   └── Core/          # scene management, cutscene, kamera
├── Data/          # ScriptableObject berisi angka dari Tabel Data
├── Prefabs/
├── Art/
├── Audio/
├── Animations/
└── Settings/      # Input Actions, URP 2D
```

## Scene (PRD 4.1)

MainMenu, LevelSelect, Level1_RuinedCity, Secret1_ShelterB12, Level2_Factory, Secret2_HiddenArmory, Level3_ContaminatedZone, Secret3_CoreLaboratory, Final_CoreFacility, Cutscene_Ending, Ending, Ranking.
Area Result, Game Over, Pause, Inventory, dan Settings adalah panel UI di dalam scene level.

## Usulan yang belum disetujui tim

- Warna aksen Secret Mission (GDD 7.3) masih keputusan terbuka. Pakai warna placeholder.