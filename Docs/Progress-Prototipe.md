# PROGRESS PROTOTIPE – LAST RESISTANCE

**Kelompok 6 · 26 November 2026 · Unity 6000.6.3f1**

Prototipe dasar sebagai bukti progres: Rex di sebagian Ruined City, yaitu segmen **S0, S1, CP1, dan S2** (Level Design Document 1.2). Semua milestone M1–M7 sudah jalan, diuji otomatis di Play mode, dan di-commit satu per satu.

**Cara mencoba:** buka `Assets/_Project/Scenes/Level1_RuinedCity.unity`, atur jendela Game ke 1280 × 720 atau lebih besar, lalu tekan Play.

Kontrol: A/D gerak · Spasi lompat · mouse bidik · klik kiri tembak (cadangan J) · klik kanan/F melee · R reload · E interaksi · 1 melee · 2 pistol.

---

## 1. Yang Sudah Jalan

| Milestone | Isi | Commit |
| --- | --- | --- |
| M1 – Fondasi | Struktur folder sesuai CLAUDE.md, scene `Level1_RuinedCity`, Input Actions (GDD 6.1), Pixel Perfect Camera 640 × 360 Windowbox, ScriptableObject data pemain, Rex, machete, pistol | `cf4a3e7` |
| M2 – Gerak Rex | Jalan 5,5 tile/detik, lompat 1–3 tile sesuai lama Spasi ditahan, coyote time dan jump buffer 0,1 detik, kamera mengikuti. Gravitasi diturunkan dari metrik GDD 9.1 | `b5f84e0` |
| M3 – Graybox level | Tilemap 32 × 32 dengan collider gabungan: S0 (2 mobil sebagai platform rendah), S1 (lubang 2 tile, 2 duri), CP1, S2 (3 puing rendah) | `04815cb` |
| M4 – HP, nyawa, respawn | HP Rex 150, damage diterima −15%, kebal 1 detik + kedip + dorongan 1 tile, duri, lubang, 3 nyawa, checkpoint satu arah, respawn, Game Over + Ulangi Area. Ditambah sprite Rex beranimasi dan latar parallax | `af5c6f0` |
| M5 – Senjata | Machete (16 damage), peti senjata awal dengan penanda [E], pistol ke arah kursor, reload R/otomatis yang batal saat ganti senjata atau terkena serangan, ganti senjata 1/2. Senjata, amunisi, dan peti dipulihkan saat respawn | `c805415` |
| M6 – Musuh | 3 Mutant di S2 (satu sendirian, lalu dua bersamaan): kejar, tanda, terjang, cakar, jeda, mengamuk di HP ≤ 20%, jatuh ke lubang langsung kalah, muncul lagi saat respawn, memanjat puing rendah | `882125d` |
| M7 – HUD | Bar HP + angka, 3 ikon nyawa, ikon senjata + amunisi "isi / cadangan", timer area, bar reload di atas kepala. HUD selalu di dalam area game | `6f063dc` |

### Angka yang terbukti lewat uji otomatis

| Uji | Hasil | Sumber |
| --- | --- | --- |
| Kecepatan jalan | 5,49 tile/detik | Tabel Data 1 (5,5) |
| Lompat penuh / sebentar | 3,00 / 1,00 tile | GDD 9.1, Tabel Data 1 |
| Tangga 2 dan 3 tile, celah 3 dan 4 tile | Bisa (3 dan 4 pas di tepi). Tangga 3,5 dan celah 4,5 gagal | GDD 9.1 |
| Duri ke Rex | −9 HP (11 × 0,85) | GDD C.4, B.4 |
| Machete Rex ke Mutant | 16 → Mutant (HP 30) kalah dengan 2 tebasan | Tabel Data 2, 9 |
| Pistol | 12 damage, 20 tile/detik, ±10 tile, jeda 0,3 detik, reload 2 detik | Tabel Data 3 |
| Mutant normal / mengamuk | Kejar 2,90 / 4,45 tile/detik, tanda 0,40 / 0,30 detik, jeda 1,22 / 0,80 detik | Tabel Data 6 |
| Timer | Tetap berjalan saat respawn, berhenti saat Game Over, nol lagi setelah Ulangi Area | GDD A.8 |

Skrip uji ada di `AgentScripts/Test*.cs` dan bisa dijalankan ulang lewat Unity CLI (`unity command script run --file AgentScripts/TestM6.cs --entry TestM6.Run` saat Play mode).

## 2. Screenshot

| | |
| --- | --- |
| ![Rex berlari dengan latar parallax](Screenshots/M4_Rex_lari_latar.png) Rex berlari, latar parallax senja | ![Penanda E di peti senjata](Screenshots/M5_peti_E.png) Penanda [E] di peti senjata awal |
| ![Mutant ancang-ancang](Screenshots/M6_mutant_mendekat.png) Mutant memberi tanda sebelum menerjang | ![Mutant mengamuk](Screenshots/M6_mutant_mengamuk.png) Mutant mengamuk (merah menyala) |
| ![HUD](Screenshots/M7_HUD.png) HUD lengkap saat reload | ![Game Over](Screenshots/M4_game_over.png) Layar Game Over |

Screenshot lain per milestone ada di folder `Docs/Screenshots/`.

## 3. Perubahan Dokumen Desain Selama Prototipe

| Dokumen | Perubahan | Alasan |
| --- | --- | --- |
| GDD 9.1 | Langit-langit minimal **5 tile** (sebelumnya 4) | Tinggi pemain 2 + lompat 3 = 5. Dengan 4 tile, lompatan penuh terpotong (terbukti lewat uji) |
| GDD A.4, 4.1 | Saat bergerak menghadap arah gerak; saat diam, menembak, atau melee menghadap ke sisi kursor | Gerak mundur terasa kaku jika selalu menghadap kursor |
| GDD 5.1 | Mutant memanjat atau melompati rintangan rendah (maks. 2 tile) | Tanpa ini, pemain bisa berlindung di balik puing tanpa risiko |
| Tabel Data 1 | Tinggi lompat minimum 1 tile, rumus gravitasi lompat, lama dorongan 0,15 detik, interval kedip 0,1 detik | Angka yang belum ada; disetujui |
| Art & Audio Guide 2.1, 5 | Kecepatan animasi Rex dan faktor parallax 0,9 / 0,7 / 0,5 | Angka yang belum ada; disetujui |

## 4. Aset yang Masih Kurang

Aset concept/sheet yang ada berukuran besar (karakter ±690 px, padahal GDD 7.2 meminta 64 px) dan bergaya pixel art tanpa grid yang tetap. Untuk prototipe, sheet itu **diperkecil otomatis** (folder `Prototype32/`, `Prototype64/`, `Prototype72/`). Hasilnya cukup untuk bukti progres, tetapi **bukan aset final**. File asli tidak diubah.

| Kelompok | Yang kurang |
| --- | --- |
| Rex | Sprite pixel art asli 64 px. Lengan/badan atas untuk bidik ke segala arah (sekarang pistol "melayang" di depan bahu). Animasi reload, terkena serangan, mati, respawn. **Dua desain berbeda** (A dan B) dipakai bercampur: gerak memakai A, tebas machete memakai B |
| Mutant | Sprite pixel art asli 72 px dan cakaran khusus. Animasi "berubah mengamuk" sudah ada tetapi belum dipakai (sekarang memakai warna merah dan getar) |
| Musuh lain (untuk segmen berikutnya) | Dominion Soldier (S3), termasuk animasi memegang radio |
| Lingkungan | Tileset 32 px asli: sambungan antar-tile masih terlihat. Latar parallax masih punya beberapa titik putih kecil di jendela. Tileset Secret Mission |
| Objek | Peti biasa (sheet ada, belum diproses), peti persediaan, peti Secret Mission, pintu Secret Mission. Sprite penanda [E] (sekarang teks) |
| UI | **Font pixel**. Panel berbingkai logam berkarat (sheet ada, belum dipakai). Bar HP boss |
| VFX | Percikan kena, tebasan, dan ledakan sudah ada sebagai sheet tetapi belum dipakai |
| Audio | Belum dipakai sama sekali. Lihat bagian 5 nomor 5 |

## 5. Hal yang Perlu Diputuskan Tim

1. **Desain Rex A atau B?** Gerak memakai desain A (bantalan bahu), tebas machete memakai desain B (tali ransel). Pilih satu, lalu animasi lain mengikuti.
2. **Jalur aset final.** Sprite digambar ulang di ukuran GDD 7.2 (sesuai Art & Audio Guide 1), atau hasil perkecil otomatis dirapikan manual?
3. **Angka usulan yang belum dicatat di Tabel Data:**
   - Mutant: lama terjangan 0,25 detik, kilasan merah 0,1 detik, ruang tambahan saat memanjat 0,25 tile, kecepatan animasi
   - Bar HP merah di bawah 30%, ikon nyawa 16 px
   - Kilatan moncong 0,05 detik; ukuran peluru 8 px, kilatan 10 px, peti senjata 48 px
4. **Keputusan kecil yang saya ambil saat membangun (mohon dicek):**
   - Ukuran segmen: S0 30 tile, S1 18 tile, S2 41 tile
   - Lubang S1 selebar 2 tile
   - **2 duri, bukan 3:** lompatan penuh hanya melewati ±3,65 tile di atas ujung duri, sedangkan 3 duri + lebar badan butuh 4 tile
   - Senjata tembak pertama yang diambil langsung dipegang
   - Klik kiri saat slot melee aktif = tebas
5. **Audio:** folder `Assets/AUDIO PGIM` berisi 2.825 file (153 MB), termasuk **5 salinan identik** paket Juhani Junkala (±130 MB) dan 2 salinan Kenney RPG Audio, serta file `.zip`, `.DS_Store`, dan `.url`. Folder ini **belum di-commit**. Usul: simpan satu salinan, hapus duplikatnya, lalu catat sumber dan lisensi tiap file (Art & Audio Guide 8). Sumber `EmptyCity.ogg`, `monster-snarl*.ogg`, `reload.wav`, `pickupCoin.wav`, dan `radio_noise_loop.wav` belum diketahui.
6. **Lompat pendek terasa tinggi?** Tinggi minimum 1 tile hanya tercapai jika Spasi ditekan sangat singkat. Tekanan jari biasa (0,05–0,1 detik) menghasilkan ±1,5–2 tile. Perlu dirasakan saat playtest.
7. **Patch Unity (PRD 11 #5):** prototipe dibuat dengan **6000.6.3f1**. Jika tim sepakat, keputusan terbuka ini bisa ditutup.

## 6. Catatan Teknis

- **`AgentScripts/`** (di luar `Assets/`, tidak ikut build) berisi skrip Editor untuk membangun scene dan prefab (`Build*.cs`), memproses aset (`Process*.cs`), menguji (`Test*.cs`), dan mengambil screenshot. Skrip `Build*` bisa dijalankan ulang jika tata letak atau prefab ingin dibangun ulang.
- **Scene uji:** `Scenes/Tests/Test_Movement` (tidak masuk build) berisi lintasan uji metrik lompat GDD 9.1.
- Semua angka gameplay ada di ScriptableObject `Assets/_Project/Data/`: `PlayerData`, `Character_Rex`, `Melee_Machete`, `Weapon_Pistol_Common`, `Area_RuinedCity`, `Enemy_Mutant`.
- Kondisi saat checkpoint (senjata, amunisi, peti, musuh) disimpan dan dipulihkan lewat antarmuka `ICheckpointState`. Sistem storage 6 slot nanti cukup memakai antarmuka yang sama.

## 7. Langkah Berikutnya (mengikuti PRD 6)

1. Selesaikan sisa Ruined City: S3 (Soldier + peti rifle), S4 (petunjuk Secret Mission), S5, dan arena boss.
2. Dominion Soldier beserta kemampuan memanggil bantuan.
3. Storage 6 slot, inventory, peti biasa, dan drop.
4. The Mutated Brute.
5. Secret Mission Shelter B-12 dan Wasteland Shotgun.
6. Pause, Area Result, dan audio.
