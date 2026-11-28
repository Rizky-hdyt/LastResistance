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
| Revisi 11 | **Audio opening lebih sinematik:** narasi lebih lambat dan berat, diolah (filter, kompresi, gema ruang); pesan radio The Dominion bersuara transmisi radio; suasana per panel (dentuman CORE + dengung, angin + listrik padam + geraman monster, statis radio, angin + guntur). **Ruined City malam hari** (GDD 7.3, usulan): langit berbintang dan bulan, kota gelap dengan jendela menyala, cahaya global redup kebiruan, 25 cahaya 2D (api unggun, lentera, jendela, lampu dinding berkedip, lampu jalan, pintu pabrik), cahaya sekitar Rex dan kilatan tembakan. **S0 = kamp pengungsian di tepi hutan:** pinus berlapis, pohon mati, tenda, api unggun beranimasi, lentera, peti, tong, papan POS PENGUNGSIAN, tanah berumput | lihat `git log` |
| Revisi 12 | **Opening lebih hidup:** 4 panel berlapis dengan parallax dan elemen bergerak (CORE berdenyut + gelombang kejut + kilatan putih, lampu kamp berkedip lalu padam, 3 Mutant bermata merah berjalan masuk, radio dengan jarum bergetar, LED berkedip, gelombang suara, debu melayang, Rex berjalan menuju kota malam), kamera bergeser halus sambil mendekat, bilah sinematik, teks pudar, kartu judul di akhir. **Naskah baru** 11 kalimat, **narator bercerita lembut** (Ava, disusun per frasa dengan jeda), pesan radio suara Ardi berefek radio. **Mutant lebih tebal** (pengali HP ×1,5 → HP 45 di Ruined City) dan **lebih besar** (90 px, 2,8 tile, collider ikut). **Segmen baru S5b Gerombolan Mutant** (x 233–261): 4 Mutant, lubang pancingan, mobil; **CP5** di x 262; arena boss dan pabrik bergeser 30 tile (tembok kanan x 309). Total 8 Mutant. Uji jalan penuh sampai x 302 lolos tanpa terkena, pancingan S5b lolos (Mutant jatuh), Area Result berfungsi | lihat `git log` |
| Revisi 13 | **Dominion Soldier** (GDD 5.1, Tabel Data 6) dari sheet `Assets/Soldier Assets`: 22 frame 64 px (diam, jalan, siaga, bidik, tembak, terkena, radio, mati), garis cahaya bulan tipis di tepi agar terbaca di malam hari. HP 30. Perilaku:<br>• Patroli di platformnya sendiri.<br>• Saat melihat pemain: berhenti, membidik 0,4 detik (senapan naik + laras berkilau merah + bunyi kokang), lalu menembak peluru merah lurus 6 tile/detik setiap 2 detik.<br>• Peluru: damage 11, diterima Rex 9.<br>**Ditempatkan:** S3 (2, berjaga sendiri di lantai 2 dan 3), S4 (1), dan **kelompok S5 (2)**.<br>**Memanggil bantuan:**<br>• Soldier terakhir yang tidak dikalahkan dalam 3 detik memakai radio 1,5 detik: bip radio, seruan suara, dan petunjuk sekali tampil "Kalahkan Soldier sebelum bantuan datang!".<br>• Lalu **5 Soldier bantuan keluar dari dalam gedung** x 228, paling banyak 3 bersamaan: pintu menyala merah-jingga dengan cahaya 2D, dan setiap Soldier melangkah keluar dari kegelapan sebagai siluet yang makin terang.<br>• Jika Soldier terakhir dikalahkan saat memakai radio, bantuan batal.<br>**Opening:** narasi dibuat ulang dengan **TTS lokal VoxCPM2** (Apache-2.0, offline, GPU laptop). Kalimat diucapkan utuh dengan emosi per kalimat, ada dua narator (Sari wanita dipakai, Bima pria), pesan radio The Dominion bersuara pria dingin, dan semuanya dicek Whisper | lihat `git log` |
| Revisi 14 | **Narasi diperbaiki:** nada bercerita biasa (tidak berat), "CORE" diucapkan "kor", setiap kalimat dibuat 5 kali lalu dipilih yang paling jelas menurut Whisper (semua kalimat terdengar persis sesuai naskah), pengolahan suara dibuat ringan. Opening jadi 59 detik.<br>**Masuk level:** kabut malam menutup layar lalu tersibak, Rex terlihat dari dekat, lalu kamera zoom out ke pandangan normal (±3,5 detik). Kendali, HUD, dan timer baru aktif setelahnya.<br>**Senjata baru (Tabel Data 3–4):**<br>• **Rifle** otomatis di peti akhir S3, ditambah 3 granat.<br>• **Shotgun** 5 butir sebaran 30° di peti setelah CP3 (usulan).<br>• Lengan Rex berganti sesuai senjata.<br>• Tombol 3 memilih senjata kedua.<br>• Saat slot penuh, senjata yang dipegang ditukar dan jatuh sebagai pickup [E] yang bisa diambil lagi.<br>• **Granat (Q):** lemparan melengkung ke kursor, meledak saat kena musuh atau setelah 1 detik, 50 damage radius 2 tile, dengan ledakan dan kilatan cahaya.<br>• Jumlah granat tampil di HUD kanan bawah.<br>• Settings mendapat baris ubah tombol "Pilih senjata 2" dan "Lempar granat" | lihat `git log` |
| Revisi 10 | **Narasi suara opening:** 8 kalimat dibacakan suara pria berbahasa Indonesia (TTS neural Microsoft Edge, *id-ID-ArdiNeural*), teks diketik mengikuti tempo suara, musik dikecilkan selama narasi (GDD 8.1, usulan; lisensi perlu dicek di Sumber Audio). **Pintu keluar area 1 = pintu masuk pabrik** yang menghadap samping di batas kanan map: dinding seng, atap gergaji, cerobong berasap, kanopi hazard dengan lampu, papan AREA 2 / PABRIK, cahaya oranye dari dalam; dinding digambar di depan Rex sehingga Rex terlihat masuk ke lorong gelap. Tembok kanan digeser ke x 279 agar arena tetap 40 tile | lihat `git log` |
| Revisi 9 | **Opening** (scene `Cutscene_Opening`, GDD Story Synopsis): 4 panel pixel art (The Collapse, kamp diserbu monster, pesan radio The Dominion, penyintas berangkat) dengan teks diketik, kamera bergeser pelan, Spasi melewati, "[Spasi] Lewati" di pojok. Alur: Main Menu → Start Game → opening → Ruined City (Input Username dan Pilih Karakter menyusul). **Pintu keluar arena** di ujung S6 (gedung, papan KELUAR hijau, lampu stabil): dilewati → timer berhenti → **Area Result** (GDD 6.9: waktu area, total sementara, Secret Mission, jumlah Game Over) → Lanjut. Karena boss belum ada, pintu sudah terbuka; karena Abandoned Factory belum ada, Lanjut kembali ke Main Menu. Tombol Play di Editor selalu mulai dari Main Menu (bisa dimatikan di menu *Last Resistance*) | lihat `git log` |
| Revisi 8 | **Duri jatuh** menggantikan reruntuhan jatuh (GDD 5.3 diubah dulu): lempeng duri ujung ke bawah tergantung di balok gedung, aturan dan angka tetap. **Gedung rusak sungguhan** (dekorasi): jendela gelap, pecah, dan menyala (sebagian berkedip atau sekarat), pintu 2 × 3 tile dengan rolling door bengkok, lampu dinding berkedip; ada 4 gedung (S3, dua di S5, dan pintu Soldier bantuan). Lantai gedung S3 dan jalur atas S5 dinaikkan ke y 2,5 / 5 / 7,5 agar Rex tidak mentok. **HUD baru:** pelat logam tipis, bar HP berbingkai, hati penuh/kosong, jam, slot senjata, ikon peluru | lihat `git log` |
| Revisi 7 | **Variasi rintangan Ruined City** (LDD 1.2a, acuan Super Mario, Mega Man/Celeste, Metal Slug, Castlevania). Map 236 → 275 tile. S2: lubang pancingan (Mutant yang mengejar jatuh) dan trotoar runtuh. S3: duri di lantai gedung (lompati atau naik platform), reruntuhan di pintu keluar. S5: lubang 8 tile dengan **platform bergerak** (GDD 9.3 diubah, usulan), 3 reruntuhan beruntun berirama, jalur atas berduri. Duri di atas platform tidak melukai dari bawah. Bot uji berhasil menamatkan S0–S6 tanpa terkena (`AgentScripts/TestLayout.cs`) | lihat `git log` |
| Revisi 6 | **Latar disejajarkan:** dasar jalan di gambar latar tepat di permukaan tanah. **Lengan saat lari menjauhi kursor:** lengan tetap ke depan; saat menembak ke belakang, badan berbalik ke kursor dan kaki melangkah mundur. **Medkit (C):** jongkok 0,6 detik tanpa bergerak, lalu berdiri dan berjalan 2,75 tile/detik dengan bar progres sampai 3 detik, +50 HP, batal jika terkena serangan (GDD A.4 diubah lebih dulu). Medkit belum bisa didapat dalam game sampai storage dibuat. **Main Menu** memakai latar baru. **Skin UI baru:** pelat logam berbaut, sorotan oranye dengan ujung hazard, panel berpita hazard, slider dan kotak centang baru, digambar 1:1 piksel | lihat `git log` |
| Revisi 5 | **Lengan presisi:** saat memegang senjata tembak, badan atas diambil dari pose bidik tanpa lengan depan (tidak ada lengan dobel); bahu lengan bidik mengikuti naik-turun badan per frame (komponen `ShoulderAnchor`). **5 animasi baru:** terkena serangan, mati (1,4 detik sebelum respawn), bangun saat respawn (0,6 detik, gerak dikunci), medkit dan lempar granat (siap dipanggil saat sistemnya dibuat). **Lingkungan baru** dari `Assets/bg_ruined_city` dan `Assets/env_ruined_city`: latar 4 lapis (langit, kota jauh, tengah, dekat), tile tanah dengan tepi lubang, tembok batas dan fasad, platform satu arah bergaris. Mobil, tiang checkpoint, dan lampu jalan tetap memakai sprite lama | lihat `git log` |
| Revisi 4 | **Rex pixel art baru** (10 GIF di `Assets/rex baru` dipecah ke `Art/Characters/Rex/Pixel/`): idle 9 frame, lari 8, lompat 2 + jatuh 2 (dari GIF lompat di tempat, disejajarkan per frame agar tidak melayang), melee 4 frame. **Lengan pistol**: dipotong dari frame bidik (badan, kepala, kaki dibuang), berputar di bahu mengikuti kursor, peluru keluar dari ujung laras | lihat `git log` |
| Revisi 3 | **Main Menu** (scene pertama di build): latar reruntuhan bergeser pelan dengan kabut, logo, Start Game (sementara langsung ke Ruined City), Ranking (nonaktif, belum tersedia), Settings, Exit, BGM Main Menu. **Settings** (dari Main Menu dan Pause): volume musik dan efek suara, layar penuh/windowed, ubah 11 tombol (klik lalu tekan tombol baru, Esc batal), Default, Kembali. **Pause** (Esc): layar redup, timer berhenti, Lanjutkan / Settings / Main Menu dengan konfirmasi; tidak bisa dibuka saat Game Over. **Game Over** mendapat tombol Main Menu (GDD 6.10). **Font pixel** `LR_Pixel` dipakai di HUD dan semua menu. Panel dan tombol dari sheet UI yang ada | lihat `git log` |
| Revisi 2 | **Map diperpanjang** sampai x 236: S3 gedung bertingkat (3 platform girder satu arah di ketinggian 2/4/6 tile, fasad gedung runtuh), CP2, S4 (lampu petunjuk + Mutant), CP3, S5 ujian gabungan (lubang 2 dan 3 tile, mobil pijakan, 2 duri, **2 reruntuhan jatuh**), CP4, S6 arena boss 40 tile dengan 2 mobil penghalang (boss belum). Tepi bawah layar **3 tile** di bawah tanah (2 baris tanah bergradasi gelap) | lihat `git log` |
| Revisi 1 | Rex memakai **desain B** untuk semua animasi. Tepi bawah layar dibatasi 1 tile di bawah tanah (kamera tidak turun saat melompat). **Audio:** BGM Ruined City dan 17 jenis efek suara (lihat `Docs/Sumber-Audio.md`; suara lompat sengaja dihapus). **Latar dirapikan:** bintik putih dibuang, resolusi ×0,5 agar piksel serasi dengan sprite, palet 20–24 warna, kabut untuk lapisan jauh, langit gradasi bertingkat | lihat `git log` |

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
| Soldier menembak (S3) | Membidik, peluru keluar 0,40 detik kemudian, Rex −9 HP | Tabel Data 6, GDD C.4 |
| Soldier memanggil bantuan (S5) | Radio pada detik 3,01, selesai 4,51. 5 Soldier bantuan dari pintu x 229, paling banyak 3 hidup bersamaan. Bantuan batal jika Soldier terakhir kalah saat radio. Respawn mengembalikan kelompok | GDD 5.1, Tabel Data 6 |
| Soldier berjaga sendiri (S4) | Tidak memakai radio | GDD 5.1 |
| Rifle | Tahan tembak 1 detik: 9 peluru (jeda 0,12), magazine 30 | Tabel Data 3 |
| Shotgun | 5 butir per tembakan, magazine 6 | Tabel Data 3 |
| Tukar senjata (slot penuh) | Rifle yang dipegang ditukar shotgun dan jatuh dengan sisa 21 peluru, lalu bisa diambil lagi. Saat memegang melee muncul notifikasi slot penuh | GDD 4.2 (usulan) |
| Granat | Soldier (HP 30) kalah dalam satu ledakan, Mutant (HP 45) kalah terkena ledakan (damage 50) | Tabel Data 4 |
| Masuk level | Selama animasi, timer belum berjalan dan kendali terkunci. Setelahnya timer berjalan, kendali aktif, kamera 5,63 | GDD 2, A.8 |

Skrip uji ada di `AgentScripts/Test*.cs` dan bisa dijalankan ulang lewat Unity CLI (`unity command script run --file AgentScripts/TestM6.cs --entry TestM6.Run` saat Play mode).

## 2. Screenshot

| | |
| --- | --- |
| ![Rex berlari dengan latar parallax](Screenshots/M4_Rex_lari_latar.png) Rex berlari, latar parallax senja | ![Penanda E di peti senjata](Screenshots/M5_peti_E.png) Penanda [E] di peti senjata awal |
| ![Mutant ancang-ancang](Screenshots/M6_mutant_mendekat.png) Mutant memberi tanda sebelum menerjang | ![Mutant mengamuk](Screenshots/M6_mutant_mengamuk.png) Mutant mengamuk (merah menyala) |
| ![HUD](Screenshots/M7_HUD.png) HUD lengkap saat reload | ![Game Over](Screenshots/Menu_GameOver.png) Layar Game Over |
| ![Main Menu](Screenshots/Menu_MainMenu.png) Main Menu | ![Settings](Screenshots/Menu_Settings.png) Settings |
| ![Pause](Screenshots/Menu_Pause.png) Pause | ![Konfirmasi](Screenshots/Menu_PauseConfirm.png) Konfirmasi ke Main Menu |

Screenshot lain per milestone ada di folder `Docs/Screenshots/`.

## 3. Perubahan Dokumen Desain Selama Prototipe

| Dokumen | Perubahan | Alasan |
| --- | --- | --- |
| GDD 9.1 | Langit-langit minimal **5 tile** (sebelumnya 4) | Tinggi pemain 2 + lompat 3 = 5. Dengan 4 tile, lompatan penuh terpotong (terbukti lewat uji) |
| GDD A.4, 4.1 | Saat bergerak menghadap arah gerak; saat diam, menembak, atau melee menghadap ke sisi kursor | Gerak mundur terasa kaku jika selalu menghadap kursor |
| GDD 5.1 | Mutant memanjat atau melompati rintangan rendah (maks. 2 tile) | Tanpa ini, pemain bisa berlindung di balik puing tanpa risiko |
| GDD 2 | Tepi bawah layar dibatasi 3 tile di bawah permukaan tanah (1 baris permukaan + 2 baris gelap bergradasi) | Permintaan tim: kamera tidak terlalu dekat, tanah bawah tidak mencolok, dan kamera tidak turun-naik saat melompat |
| Tabel Data 1 | Tinggi lompat minimum 1 tile, rumus gravitasi lompat, lama dorongan 0,15 detik, interval kedip 0,1 detik | Angka yang belum ada; disetujui |
| Art & Audio Guide 2.1, 5 | Kecepatan animasi Rex dan faktor parallax 0,9 / 0,7 / 0,5 | Angka yang belum ada; disetujui |

## 4. Aset yang Masih Kurang

Aset concept/sheet yang ada berukuran besar (karakter ±690 px, padahal GDD 7.2 meminta 64 px) dan bergaya pixel art tanpa grid yang tetap. Untuk prototipe, sheet itu **diperkecil otomatis** (folder `Prototype32/`, `Prototype64/`, `Prototype72/`). Hasilnya cukup untuk bukti progres, tetapi **bukan aset final**. File asli tidak diubah.

| Kelompok | Yang kurang |
| --- | --- |
| Rex | Sudah memakai **pixel art asli** dari `Assets/rex baru` (tinggi badan ±62 px). Lengan + pistol diputar di bahu, badan bersenjata tanpa lengan depan. Yang kurang: animasi reload; lengan untuk rifle dan shotgun. Medkit sudah memakai alur jongkok lalu berjalan pelan (GDD A.4 diperbarui) |
| Mutant | Sprite pixel art asli 72 px dan cakaran khusus. Animasi "berubah mengamuk" sudah ada tetapi belum dipakai (sekarang memakai warna merah dan getar) |
| Soldier | Sudah ada (Revisi 13, perkecil otomatis ke 64 px). Yang kurang: drop item Soldier (GDD 4.3) menunggu storage dan item pickup |
| Musuh lain (untuk segmen berikutnya) | Robot, Monster, boss |
| Lingkungan | Ruined City dan Main Menu sudah memakai tile dan latar pixel art baru (`Art/Environment/RuinedCity/Pixel/`). Prop baru (bus, papan reklame, pagar, tumpukan puing, peti, duri, checkpoint, lampu) belum dipakai. Tileset Secret Mission |
| Objek | Peti biasa (sheet ada, belum diproses), peti persediaan, peti Secret Mission, pintu Secret Mission. Sprite penanda [E] (sekarang teks) |
| UI | Font pixel (`Art/UI/Fonts/LR_Pixel`), skin UI (`Art/UI/Skin/`) dan HUD (`Art/UI/Skin/Hud/`) dibuat sendiri dalam pixel art. Logo dari sheet yang ada. Jumlah medkit di HUD belum ada (GDD 6.5, usulan). Yang kurang: bar HP boss, ikon item, layar Username/Pilih Karakter/Ranking |
| VFX | Percikan kena, tebasan, dan ledakan sudah ada sebagai sheet tetapi belum dipakai |
| Audio | BGM Ruined City dan 17 jenis efek suara sudah dipakai (`Docs/Sumber-Audio.md`). Ditambah BGM Main Menu, suara hover, buka/tutup Pause. Yang belum: langkah kaki, respawn, inventory, notifikasi, suara musuh lain dan boss. Lisensi 3 sumber belum diketahui |

## 5. Hal yang Perlu Diputuskan Tim

1. **Desain Rex:** sudah diputuskan **desain B** (26 November 2026). Yang masih perlu: sheet lompat untuk desain B.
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
5. **Audio:** klip yang dipakai sudah disalin ke `Assets/_Project/Audio/` dan sumber serta lisensinya dicatat di `Docs/Sumber-Audio.md`. Masih perlu diputuskan: (a) folder `Assets/AUDIO PGIM` (2.825 file, 153 MB, termasuk **5 salinan identik** paket Junkala) belum di-commit, dan usulnya hanya satu salinan per paket yang disimpan; (b) lisensi `Post Apocalyptic Wastelands`, `reload.wav`, `pickupCoin.wav`, dan `monster-snarl*.ogg` perlu dicek.
6. **Lompat pendek terasa tinggi?** Tinggi minimum 1 tile hanya tercapai jika Spasi ditekan sangat singkat. Tekanan jari biasa (0,05–0,1 detik) menghasilkan ±1,5–2 tile. Perlu dirasakan saat playtest.
7. **Patch Unity (PRD 11 #5):** prototipe dibuat dengan **6000.6.3f1**. Jika tim sepakat, keputusan terbuka ini bisa ditutup.

## 6. Catatan Teknis

- **`AgentScripts/`** (di luar `Assets/`, tidak ikut build) berisi skrip Editor untuk membangun scene dan prefab (`Build*.cs`), memproses aset (`Process*.cs`), menguji (`Test*.cs`), dan mengambil screenshot. Skrip `Build*` bisa dijalankan ulang jika tata letak atau prefab ingin dibangun ulang.
- **Scene uji:** `Scenes/Tests/Test_Movement` (tidak masuk build) berisi lintasan uji metrik lompat GDD 9.1.
- Semua angka gameplay ada di ScriptableObject `Assets/_Project/Data/`: `PlayerData`, `Character_Rex`, `Melee_Machete`, `Weapon_Pistol_Common`, `Area_RuinedCity`, `Enemy_Mutant`.
- Kondisi saat checkpoint (senjata, amunisi, peti, musuh) disimpan dan dipulihkan lewat antarmuka `ICheckpointState`. Sistem storage 6 slot nanti cukup memakai antarmuka yang sama.

## 7. Langkah Berikutnya (mengikuti PRD 6)

1. Isi segmen yang sudah dibangun: Soldier di S3–S5 (posisinya sudah diberi label di scene), peti rifle di akhir S3, pintu Secret Mission di S4, peti biasa di S2–S5.
2. Dominion Soldier beserta kemampuan memanggil bantuan.
3. Storage 6 slot, inventory, peti biasa, dan drop.
4. The Mutated Brute.
5. Secret Mission Shelter B-12 dan Wasteland Shotgun.
6. Scene Input Username, Pilih Karakter, dan Ranking (Start Game sekarang: opening → Ruined City). Boss The Mutated Brute dan peti persediaan, yang nanti membuka pintu keluar arena.
