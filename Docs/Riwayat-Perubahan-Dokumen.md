# RIWAYAT PERUBAHAN DOKUMEN – LAST RESISTANCE

**Kelompok 6 · 28 November 2026**

Dokumen ini mencatat semua perubahan pada dokumen desain sejak versi awal (commit `03b01e9`, 26 November 2026, "Setup awal project") sampai prototipe terakhir. Isinya dikelompokkan per dokumen. Setiap baris berisi bagian yang berubah, isi sebelum dan sesudah, alasan, dan statusnya.

**Status:**

- **Disetujui:** sudah disetujui tim saat prototipe.
- **Usulan:** sudah dipakai di prototipe dan ditandai **(usulan)** di dokumennya, tetapi belum dikunci tim. Perlu dibahas saat rapat atau playtest.

## Ringkasan

| Dokumen | Jumlah perubahan | Isi utama |
| --- | --- | --- |
| GDD | 11 | Arah hadap karakter, kamera, langit-langit 5 tile, Mutant memanjat, medkit jongkok, reruntuhan jatuh menjadi duri jatuh, platform bergerak di Ruined City |
| Tabel Data | 8 | Angka baru untuk lompat, terkena serangan, mati, bangun, medkit, dan rintangan duri jatuh |
| Level Design Document | 7 | Isi S2, S3, S5 diperinci dan tata letak tile baru (1.2a) beserta acuan desain |
| PRD | 3 | Penamaan duri jatuh |
| Art & Audio Guide | 5 | Kecepatan animasi, faktor parallax, animasi Rex baru, animasi medkit, duri jatuh |
| Dokumen baru | 3 | Progress Prototipe, Sumber Audio, dan dokumen ini |

## 1. Game Design Document (GDD)

| Bagian | Sebelum | Sesudah | Alasan | Status |
| --- | --- | --- | --- | --- |
| A.4 dan tabel Actions 4.1 | Karakter **otomatis** menghadap ke sisi kursor | Saat bergerak, karakter menghadap **arah gerak**. Saat diam, menembak, atau melee, karakter menghadap ke sisi kursor | Gerak mundur terasa kaku jika badan selalu menghadap kursor | Disetujui (26 Nov) |
| A.4 dan Game Play – Game Elements (Medkit) | Pemain tetap bisa bergerak pelan selama 3 detik memakai medkit | Saat C ditekan, pemain **berjongkok sebentar** tanpa bisa bergerak, lalu berdiri dan bisa berjalan pelan dengan **bar progres** di atas karakter sampai 3 detik selesai | Menyesuaikan sheet animasi medkit (berjongkok membuka medkit) | Disetujui (27 Nov), lama jongkok masih usulan |
| Tabel Actions 4.1 (Pakai medkit) | Bisa bergerak lebih lambat dan tidak bisa menyerang | Diawali jongkok tanpa bisa bergerak (lama di Tabel Data 1), lalu bergerak lebih lambat dan tidak bisa menyerang | Sama dengan baris di atas | Usulan |
| 2 Game Design Definitions (Arah gerak dan kamera) | Kamera mengikuti pemain horizontal dan vertikal | Ditambah: tepi bawah layar dibatasi **3 tile di bawah tanah** (1 baris permukaan + 2 baris tanah yang makin gelap), dan kamera **tidak turun saat melompat** | Kamera tidak terlalu dekat, tanah bawah tidak mencolok, dan layar tidak turun-naik saat melompat | Disetujui (26 Nov) |
| 5.1 (Mutant) | Mendekati pemain lalu menerjang dan mencakar | Ditambah: saat terhalang rintangan rendah (**maksimal 2 tile**), Mutant memanjat atau melompatinya | Tanpa ini pemain bisa berlindung di balik puing tanpa risiko | Disetujui (26 Nov) |
| 9.1 (Metrik level) | Langit-langit minimal **4 tile** di atas lantai | Minimal **5 tile** (tinggi pemain 2 + lompatan 3) | Dengan 4 tile, lompatan penuh terpotong (terbukti lewat uji) | Disetujui (26 Nov) |
| 5.3 (Rintangan) | **Reruntuhan jatuh** | **Duri jatuh:** lempeng duri tergantung di bagian gedung yang runtuh dengan ujung menghadap ke bawah. Cara aktif (pemicu, tanda debu, jatuh sekali, hancur) tidak berubah | Permintaan tim agar rintangan terlihat lebih menarik | Usulan (27 Nov) |
| A.4, A.6, B.1, 7.4, 8.3 (penyebutan) | "reruntuhan jatuh" | "duri jatuh" | Menyamakan nama dengan 5.3 | Ikut perubahan 5.3 |
| A.7 (Shelter B-12) | Jalur bercabang dengan lubang dan reruntuhan jatuh | Lubang dan duri jatuh | Menyamakan nama | Ikut perubahan 5.3 |
| 9.3 (Ruined City) | Rintangan: duri, lubang, reruntuhan jatuh | Duri, lubang, duri jatuh, **platform bergerak (hanya di S5)** | Variasi rintangan di Ruined City; platform bergerak dikenalkan sekali sebagai persiapan Abandoned Factory | Usulan (27 Nov) |
| C.4 Penyetelan Sistem (Level 2) | Level 2 menambah platform bergerak | Level 2 menambah **lebih banyak** platform bergerak (sudah dikenalkan sekali di S5 Ruined City) | Menyesuaikan perubahan 9.3 | Usulan |
| 5.1 (Soldier) | Hanya aturan umum: berpatroli, menembak, Soldier terakhir memanggil bantuan dari titik masuk di LDD | Ditambah **cara kerja di prototipe**:<br>• Patroli di platform sendiri.<br>• Tanda bidik: senapan naik, laras berkilau merah, bunyi kokang.<br>• Peluru ke arah pemain dengan batas sudut.<br>• Seruan radio terputus jika Soldier kalah.<br>• **Soldier bantuan keluar dari dalam gedung:** pintu menyala merah-jingga, siluet melangkah keluar dari kegelapan, dan pintu hanya dipakai jika di depan pemain | Permintaan tim agar bantuan terlihat keluar dari bangunan | Usulan (28 Nov) |
| 2 (Masuk area, baru) | — | Kabut malam tersibak, karakter terlihat dari dekat, lalu zoom out. Kendali, HUD, dan timer aktif setelahnya | Permintaan tim agar karakter tidak muncul tiba-tiba | Usulan (28 Nov) |
| 4.2 (Slot senjata penuh) | Memilih senjata yang dibuang lewat inventory | Selama inventory belum ada, senjata yang dipegang ditukar dan jatuh sebagai pickup. Tombol 3 untuk slot kedua | Supaya rifle dan shotgun bisa dicoba sebelum inventory dibuat | Usulan (28 Nov) |
| 4.3 dan 9.3 (Peti senjata tetap) | Rifle di Ruined City, shotgun di Abandoned Factory | Prototipe: peti shotgun juga di Ruined City setelah CP3, dan peti rifle S3 berisi 3 granat | Permintaan tim menambah senjata lain; Abandoned Factory belum dibuat | Usulan (28 Nov) |
| 6.5 (HUD kanan bawah) | Jumlah granat dan medkit (usulan) | Jumlah granat sudah tampil, medkit menyusul | — | Usulan |
| 8.1 (Narasi) | Jenis suara narator menunggu pilihan tim | Suara dibuat dengan TTS lokal VoxCPM2: narator Sari atau Bima, suara pria dingin untuk radio Dominion, dan seruan radio Soldier | Suara sebelumnya terasa kaku seperti robot | Usulan (28 Nov) |

## 2. Tabel Data

Semua baris berikut adalah **baris baru** di Tabel Data 1 (Pemain), kecuali baris terakhir.

| Angka | Nilai | Keterangan | Status |
| --- | --- | --- | --- |
| Tinggi lompat minimum (Spasi ditekan sebentar) | 1 tile | Tinggi maksimal 3 tile tetap dari GDD 9.1 | Disetujui (26 Nov) |
| Gravitasi dan kecepatan awal lompat | Dihitung (±45,4 tile/detik², ±16,5 tile/detik) | Bukan angka baru, diturunkan dari GDD 9.1 dan kecepatan gerak 5,5 | Disetujui (26 Nov) |
| Lama dorongan saat terkena serangan | 0,15 detik | Input gerak dikunci selama itu | Disetujui (26 Nov) |
| Interval kedip selama kebal | 0,1 detik | | Disetujui (26 Nov) |
| Lama animasi mati sebelum respawn atau Game Over | 1,4 detik | 7 frame × 0,2 detik. Timer tetap berjalan. Jatuh ke lubang tetap langsung kehilangan nyawa | Usulan (27 Nov) |
| Lama animasi bangun saat respawn | 0,6 detik | Gerak, serangan, dan tembakan dikunci | Usulan (27 Nov) |
| Lama jongkok saat mulai memakai medkit | 0,6 detik | Termasuk dalam 3 detik pemakaian | Usulan (27 Nov) |
| Tabel Data 8: Reruntuhan jatuh | — | Diganti nama menjadi **Duri jatuh**. Angka tetap: 1,5 × damage sentuhan, pemicu 2 tile, tanda 0,8 detik, jatuh 12 tile/detik | Ikut GDD 5.3 |
| Tabel Data 6: Soldier di prototipe (tabel baru) | Jangkauan peluru 14 tile, sudut bidik 35°, patroli 2 tile + berhenti 1 detik, siaga 1,5 detik, jeda bantuan 1,2 detik, pintu 3–16 tile di depan pemain, keluar dari kegelapan 0,6 detik, mayat bantuan memudar 2 detik | Detail cara kerja GDD 5.1 | Usulan (28 Nov) |

## 3. Level Design Document

| Bagian | Sebelum | Sesudah | Status |
| --- | --- | --- | --- |
| 1 (Fokus belajar) | Menghindari duri, lubang, dan reruntuhan jatuh | Menghindari duri, lubang, dan duri jatuh. Ditambah: platform bergerak dikenalkan sekali di S5 | Usulan |
| 1.2 S2 Mutant | Jalan dengan reruntuhan rendah | Ditambah **trotoar runtuh** setinggi 1 tile dan **lubang pancingan** di antara Mutant pertama dan pasangan Mutant. Tujuan: mengajarkan bahwa Mutant yang mengejar bisa dipancing jatuh | Usulan |
| 1.2 S3 Soldier | Gedung rusak bertingkat, Soldier di platform tinggi | Ditambah: **duri di lantai bawah gedung** (pilih melompati atau naik lewat platform) dan **duri jatuh** di pintu keluar gedung | Usulan |
| 1.2 S5 Ujian gabungan | Lubang beruntun dengan platform mobil, duri, dan reruntuhan jatuh | Ditambah **lubang 8 tile dengan platform bergerak**, **3 duri jatuh beruntun**, dan **jalur atas berduri** ke peti tersembunyi | Usulan |
| 1.2a (baru) | — | **Tata letak prototipe dalam tile** untuk semua segmen S0–S6. Panjang area 275 tile, lantai gedung di y 2,5 / 5 / 7,5, pintu gedung, dan pintu masuk Soldier bantuan | Usulan |
| 1.2a Acuan desain (baru) | — | Pola dari game sejenis: Super Mario (*kishōtenketsu*), Mega Man dan Celeste (mekanik baru di tempat aman), Metal Slug dan Contra (mobil sebagai pijakan dan perlindungan), Castlevania (rintangan berirama), serta jeda napas di S4 | Usulan |
| 1.3 Shelter B-12 | Cabang atas berisi duri dan reruntuhan jatuh | Duri dan duri jatuh | Ikut GDD 5.3 |
| 1.2a S3, S4, S5 (Soldier) | Soldier belum ditempatkan | Posisi Soldier:<br>• S3: lantai y 5 (x 113,5) dan lantai y 7,5 (x 120), berjaga sendiri-sendiri.<br>• S4: x 159, berjaga sendiri.<br>• S5: kelompok di x 222,5 dan 225,5. Bantuan keluar dari pintu x 228 yang menyala | Usulan (28 Nov) |

## 4. PRD

| Bagian | Sebelum | Sesudah |
| --- | --- | --- |
| 3 Peta Fitur (Rintangan dan puzzle) | Duri, lubang, reruntuhan jatuh | Duri, lubang, duri jatuh |
| 5 (MVP, Basic trap) | Duri, lubang, reruntuhan jatuh | Duri, lubang, duri jatuh |
| 12 Perubahan dari PRD Lama (Trap) | ..., reruntuhan jatuh, ... | ..., duri jatuh, ... |

Semua perubahan PRD hanya penamaan, mengikuti GDD 5.3. Urutan kerja, isi MVP, dan keputusan terbuka tidak berubah.

## 5. Art & Audio Guide

| Bagian | Perubahan | Status |
| --- | --- | --- |
| 2.1 (Kecepatan animasi) | Baru: idle 6, lari 12, lompat 10, jatuh 8 frame per detik. Melee 4 frame dalam jeda 0,4 detik | Disetujui (26 Nov) |
| 2.1 (Animasi Rex) | Baru: Rex memakai sheet pixel art `Assets/rex baru`. Saat memegang senjata tembak, badan atas diambil dari pose bidik tanpa lengan depan, dan lengan + senjata diputar di bahu. Kecepatan animasi tambahan untuk terkena serangan, mati, bangun, medkit, dan granat. Saat menembak ke belakang sambil bergerak, animasi lari diputar mundur | Usulan (27 Nov) |
| 2.1 (Pakai medkit) | Sebelum: diulang selama 3 detik sambil berjalan pelan, 4 frame. Sesudah: jongkok membuka medkit sekali, lalu kembali ke pose biasa dengan bar progres, 6 frame | Usulan (27 Nov) |
| 5 Lingkungan dan Objek (Latar parallax) | Baru: 3 lapisan dengan faktor gerak horizontal 0,9 / 0,7 / 0,5 | Disetujui (26 Nov) |
| 5 Lingkungan dan Objek, 9 Prioritas Aset (Rintangan) | "reruntuhan jatuh (retak, jatuh, hancur)" menjadi "duri jatuh (retak, jatuh, hancur)" | Ikut GDD 5.3 |

## 6. Dokumen Baru

| Dokumen | Isi |
| --- | --- |
| `Docs/Progress-Prototipe.md` | Laporan prototipe: milestone M1–M7 dan Revisi 1–8, angka yang terbukti lewat uji, screenshot, aset yang masih kurang, dan hal yang perlu diputuskan tim |
| `Docs/Sumber-Audio.md` | Daftar klip audio yang dipakai, sumber, dan lisensinya, termasuk klip yang lisensinya belum diketahui |
| `Docs/Riwayat-Perubahan-Dokumen.md` | Dokumen ini |

## 7. Aturan yang Dipakai di Prototipe tetapi Belum Tertulis di GDD

Hal-hal berikut dibuat saat prototipe sebagai detail cara kerja. Tidak ada aturan GDD yang dilanggar, tetapi sebaiknya ditinjau tim dan, jika disetujui, ditulis di dokumen.

| Hal | Cara kerja di prototipe | Usul tempat di dokumen |
| --- | --- | --- |
| Duri di atas platform satu arah | Tidak melukai pemain yang datang dari bawah (misalnya melompat menembus platform), karena terhalang pijakannya | GDD 5.3 (Duri) |
| Pengaturan disimpan di perangkat | Volume, mode layar, dan pemetaan tombol tetap tersimpan setelah game ditutup. GDD menyebut yang disimpan hanya Time Record dan Ranking, jadi ini perlu keputusan | GDD 6.8 dan A.8 |
| Menembak ke belakang sambil bergerak | Badan berbalik ke kursor dan kaki melangkah mundur. Saat tidak menembak dan kursor di belakang, lengan tetap mengarah ke depan | GDD A.4 |
| Lantai gedung bertingkat | Jarak antarlantai 2,5 tile, agar pemain (2 tile) tidak mentok dan lantai berikutnya masih terjangkau lompatan 3 tile | GDD 9.1 |
| Lampu gedung berkedip | Dekorasi saja: jendela menyala stabil, berkedip, atau hampir mati | GDD 7.3 (sudah menyebut lampu jalan berkedip) |
| HUD | Nyawa yang hilang ditampilkan sebagai hati kosong. Bar HP merah saat HP di bawah 30% (usulan di Progress) | GDD 6.5 |

## 8. Keputusan yang Masih Terbuka

1. **Pengaturan disimpan di perangkat** (bagian 7): apakah aturan "yang disimpan hanya Time Record dan Ranking" diperluas untuk pengaturan?
2. **Angka usulan** di Tabel Data 1: lama animasi mati 1,4 detik, bangun 0,6 detik, dan jongkok medkit 0,6 detik. Perlu dirasakan saat playtest.
3. **Platform bergerak di Ruined City** dan **duri jatuh**: apakah tim setuju mengunci perubahan GDD 5.3 dan 9.3 ini?
4. **Tata letak LDD 1.2a:** apakah lubang 8 tile dengan platform bergerak terasa terlalu lama menunggu (hingga ±3 detik)?
5. **Lisensi audio** yang belum diketahui: lihat `Docs/Sumber-Audio.md`.
6. **Patch Unity** (PRD 11 #5): prototipe memakai 6000.6.3f1.
7. **Mutant lebih tebal dan segmen S5b** (revisi 28 November 2026): pengali HP Mutant ×1,5 berlaku di semua area (Abandoned Factory HP 60, Contaminated Zone HP 75), dan Ruined City menjadi 13 musuh, di atas rumus C.4. Perlu disepakati tim.
8. **Suara narator opening:** narasi sekarang dibuat dengan TTS lokal VoxCPM2 (Apache-2.0). Ada dua pilihan narator, Sari (wanita, dipakai) dan Bima (pria); tim memilih salah satu. Model VoxCPM2 (±10 GB) dipasang di laptop di luar folder proyek (`%USERPROFILE%\.voxcpm`), jadi tidak ikut git.
9. **Cara kerja Soldier** (GDD 5.1 dan Tabel Data 6, usulan revisi 28 November 2026): angka patroli 2 tile, sudut bidik 35°, jangkauan peluru 14 tile, jeda bantuan 1,2 detik, dan pintu bantuan 3–16 tile di depan pemain perlu dirasakan saat playtest.
10. **Drop item Soldier** (GDD 4.3: peluang 30%, senjata 4%) belum dibuat, karena storage 6 slot dan item pickup belum ada (PRD 6).
11. **Senjata di Ruined City** (revisi 28 November 2026): shotgun di peti setelah CP3 dan 3 granat di peti rifle adalah usulan prototipe. Saat Abandoned Factory, storage, dan peti biasa dibuat, tim memutuskan apakah dikembalikan sesuai GDD.
12. **Animasi masuk area** (kabut + zoom out ±3,5 detik): perlu dirasakan saat playtest, terutama setelah Game Over (versi singkat 0,7 detik).

## 9. Revisi Besar 9 Desember 2026 (GDD)

Perubahan desain ini diputuskan tim pada 9 Desember 2026. Sprite karakter dan musuh diganti aset craftpix (paket Raider, Zombie, dan Soldier). Yang sudah direvisi baru **GDD**. PRD, Tabel Data, Level Design Document, Art & Audio Guide, dan CLAUDE.md menyusul, lalu kode.

| Bagian GDD | Sebelum | Sesudah | Status |
| --- | --- | --- | --- |
| Karakter (A.1, B.4, Game Elements, 4) | Rex, Nova, Kai | **Rex dan Kai**. Nova dihapus, termasuk dash dan double jump (tombol Shift, metrik 9.1, efek dan suara dash) | Disetujui |
| Senjata (A.4, 4.1) | Mulai dengan melee, pistol dari peti, 2 slot senjata bebas ditukar dan dibuang | **Senjata tetap per karakter**: Rex shotgun (Raider_1), Kai rifle (Raider_2), sejak awal. Pistol, peti senjata awal/tetap, tukar dan buang senjata dihapus. Melee berupa pukulan popor/tinju. Slot 1 amunisi biasa, slot 2 amunisi khusus | Disetujui |
| Rarity (A.4, 4.1, 4.3) | Senjata Common/Uncommon/Rare/Unique dari peti dan drop | **Tingkat senjata** Common → Uncommon → Rare lewat **kit upgrade** (peti biasa 4%, peti persediaan 25%). Soldier tidak lagi menjatuhkan senjata | Disetujui |
| Unique Weapon (A.4, A.7, 4.1) | Wasteland Shotgun, Thunder Launcher, CORE Rifle | **Amunisi khusus** 3 magazine dari Secret Mission: Amunisi Kejut (dorong), Amunisi Listrik (sambaran berantai, matikan turret), Amunisi CORE (tembus) | Disetujui |
| Arah tembak (A.4, 4.1, 6.1, 5.1) | Bidik ke segala arah mengikuti kursor | **Hanya horizontal** untuk pemain, Soldier, turret, dan tembakan lurus boss. Tombol bidik W/S dihapus. Granat tetap melengkung ke arah kursor | Disetujui |
| Musuh (A.6, 5.1, 7.2) | Mutant, Soldier, Robot, Monster | **Zombie Man, Zombie Woman (cepat, HP rendah), Wild Zombie (menerjang, mengamuk di HP 20%), Soldier dasar, Soldier cepat, Soldier granat** (beberapa titik saja) | Disetujui |
| Boss (B.4, Game Elements, 5.2, 9.5) | 4 boss + mini boss Core Sentinel | **1 boss final** (The Commander, nama sementara). Sprite, ukuran, dan serangan menyusul | Disetujui |
| Tujuan area (A.2, A.3, C.4, 5.3, 9.3) | Kalahkan boss area | **Selesaikan puzzle** untuk membuka pintu keluar. Ruined City: selamatkan NPC → kunci gerbang + 1 tuas. Abandoned Factory: fuse → panel listrik. Contaminated Zone: keycard → katup gas. Final: gabungan | Disetujui |
| NPC (A.4, 5.4 baru) | — | **NPC penyintas** (Raider_3) di setiap main level, tidak bisa mati, memberi key item setelah zombie di sekitarnya dikalahkan. Zona penyelamatan diulang saat respawn | Disetujui |
| Timer dan transisi (A.8, 2) | Timer berhenti saat boss kalah, peti persediaan di arena boss | Timer berhenti dan split time disimpan saat **melewati pintu keluar area**. Peti persediaan di dekat pintu keluar | Disetujui |
| Simpan progres dan Pilih Arena (A.1, A.8, 2, 3.1, 6.2, 6.7, 6.9, 6.12, 6.13 baru) | Tidak ada save/continue | **Progres per username + karakter** (arena terbuka + bekal saat masuk tiap arena), disimpan di pintu keluar area. Layar **Pilih Arena** dan **New Game**. Waktu total hanya sah untuk permainan utuh dari Ruined City tanpa kembali ke Main Menu | Disetujui (T1 + T2 di `Tugas-Selanjutnya.md`) |
| Level Specs (9.1, 9.2, 9.3) | — | Aturan platform untuk tembakan horizontal, checkpoint sebelum/sesudah zona NPC, tabel isi area baru dengan musuh baru per level | Disetujui |

Keputusan terbuka baru dari revisi ini:

1. Jumlah amunisi khusus untuk rifle Kai (3 magazine rifle = 90 peluru, jauh di atas shotgun Rex = 18).
2. Pengali HP Zombie Woman dan Wild Zombie, serta angka Soldier granat.
3. Sprite, ukuran, nama final, dan daftar serangan boss final.
4. Angka efek amunisi khusus pada rifle (Tabel Data).

Keputusan terbuka #7 (Mutant ×1,5), #10 (drop senjata Soldier), dan #11 (senjata di Ruined City) di bagian 8 tidak berlaku lagi karena revisi ini.

**Pembaruan 9 Desember 2026 (sore):** keputusan terbuka baru #1 (amunisi khusus Kai 60 peluru, Rex 18), #2 (Zombie Woman ×1, Wild Zombie ×2, Soldier granat), dan #4 (efek amunisi khusus di rifle dibatasi 0,6 detik) disetujui dan dicatat di Tabel Data 3, 4, dan 6. Tabel Data juga diperbarui untuk Tahap 1 pembuatan game: senjata tetap, kit upgrade, Soldier tanpa drop senjata, sudut bidik Soldier 0°. Yang masih terbuka: #3 sprite dan serangan boss final.

**Tahap 3 (9 Desember 2026):** Level Design Document Ruined City disesuaikan dengan revisi GDD: tuas + barikade di S1 (menggantikan peti pistol), S5b menjadi zona penyelamatan NPC (4 Zombie Man penjaga, NPC di atap mobil x 253), S6 menjadi peti persediaan + gerbang keluar berkunci, bagian boss The Mutated Brute dihapus, peti rifle dan shotgun dihapus, hadiah Shelter B-12 menjadi Amunisi Kejut. Semua penempatan baru berstatus **usulan**.

**Tahap 4 (9 Desember 2026):** amunisi khusus di slot 2 (Amunisi Kejut: dorong 3 tile shotgun / 1 tile rifle, berhenti 0,6 detik, lama dorongan 0,15 detik **usulan** di Tabel Data 3), label tingkat senjata dan jenis amunisi di HUD, dan Secret Mission Shelter B-12. Shelter B-12 dibangun di dalam scene Ruined City (usulan, LDD 1.3), bukan scene terpisah seperti di PRD 4.1; PRD menunggu persetujuan tim.

**Tahap 5 (9 Desember 2026):** Kai dibuat (sprite craftpix Raider_2, rifle tetap, HP 90, tembak +25%, jangkauan +15%, melee ayunan popor, 60 peluru amunisi khusus) dan scene `CharacterSelect` sesuai GDD 6.4 (dua kartu, Mulai, Kembali). Start Game di Main Menu sekarang menuju Pilih Karakter, lalu cutscene pembuka dan Ruined City. Input Username dan Pilih Arena menyusul di Tahap 6. Tidak ada angka atau aturan baru.

**Tahap 6 (9 Desember 2026):** Input Username (GDD 6.3), Pilih Arena (scene `LevelSelect`, GDD 6.13), Ranking (GDD 6.12), dan simpan progres lokal (file JSON per perangkat: progres arena + bekal per username dan karakter, Time Record). PRD 4.1 ditambah `LevelSelect`, PRD 9 dan CLAUDE.md aturan 2 disesuaikan dengan revisi GDD A.8. Teks konfirmasi Pause diganti sesuai GDD 6.7. Usulan Shelter B-12 di dalam scene level dicatat di PRD 4.1.

**Tahap 7a (9 Desember 2026):** rancangan Level 2 Abandoned Factory ditulis di LDD 2.1–2.3 (**usulan**: segmen F0–F6, 12 musuh, 5 peti biasa, NPC → fuse → panel, Hidden Armory dengan Amunisi Listrik). Mekanik baru dibuat: aliran listrik (aktif terus/berselang, bisa dimatikan tuas), turret dinding, Amunisi Listrik (petir ke 2 musuh, 15 damage, turret mati 3 detik), Zombie Woman, Soldier cepat (Soldier_2), fuse, dan data area Abandoned Factory. Angka mengikuti Tabel Data 3, 6, dan 8 (HazardData).

**Tahap 7b (9 Desember 2026):** scene `Level2_Factory` dibangun sesuai LDD 2 (usulan) dengan tile dan latar pabrik buatan sendiri (placeholder, GDD 7.3), lalu ditambahkan ke Build Settings. Area Result Ruined City sekarang melanjutkan ke Abandoned Factory dengan bekal yang dibawa, dan Pilih Arena bisa memulai Abandoned Factory. Musik masih memakai musik Ruined City.

**Tahap 7c (9 Desember 2026):** rancangan Level 3 Contaminated Zone di LDD 3.1–3.3 (**usulan**: C0–C6, 15 musuh, 5 peti biasa, NPC → keycard → ruang katup → 2 katup mematikan semburan dan membuka gerbang keluar, CORE Laboratory dengan Amunisi CORE). Mekanik baru: Wild Zombie (mengamuk di HP 20%), Soldier granat (granat melengkung dengan tanda jatuh), gas beracun (kabut dan semburan, damage tick tanpa dorongan), katup dan gerbang kelompok katup, Amunisi CORE (menembus musuh biasa). Scene `Level3_ContaminatedZone` dibangun dengan tile dan latar placeholder (hijau toksik, ungu). **Usulan baru:** area kena Wild Zombie setinggi 1,4 tile walaupun sprite-nya merangkak (±1 tile), agar tembakan horizontal tetap mengenainya.

**Tahap 7d (9 Desember 2026):** rancangan Final Area di LDD 4 (**usulan**: K0–K5, 18 musuh, 5 peti biasa, tanpa NPC dan Secret Mission; fuse dan keycard ditemukan di level; tiga pintu reaktor berurutan: panel fuse, pintu keycard, 2 katup; peti persediaan; arena boss 40 tile dengan 2 penghalang). Scene `Final_CoreFacility` dibangun dengan tile dan latar placeholder (logam gelap, biru-cyan). Core Sentinel dihapus dari LDD. Boss final belum dibuat karena sprite-nya belum dipilih, jadi permainan belum bisa ditamatkan.

**Perbaikan (9 Desember 2026):** gambar pintu gerbang (`Gate_Barricade`, `Gate_RollingDoor`) ikut terhapus bersama folder art Brute di Tahap 3, sehingga barikade S1 dan semua gerbang keluar tidak terlihat (tetap menahan pemain). Kedua gambar dipulihkan dari git dengan GUID yang sama dan dipindah ke `Art/Objects/Gates`.

**Alur menang dan ending (9 Desember 2026):** `GameVictory.Win` (dipanggil boss final saat kalah) menghentikan timer, mencatat split The CORE Facility, menyimpan split dan waktu total (jika permainan utuh) ke Ranking, lalu memuat `Cutscene_Ending`. Waktu disimpan sebelum cutscene, bukan sesudah layar ending seperti urutan di GDD A.8, agar tetap tercatat walaupun pemain menutup game di tengah cutscene. Cutscene ending 5 panel mengikuti teks GDD Story Synopsis dan sementara memakai ulang gambar cutscene pembuka. Layar Ending (GDD 6.11) dibuat sebagai scene sendiri `Ending` (**usulan**, PRD 4.1 dan 11 butir 11).

**PRD 11 diperbarui (9 Desember 2026):** butir 1, 2, dan 4 tidak berlaku, butir 6 dan 7 sudah diputuskan, dan butir baru 8–12 ditambahkan (boss final, Secret Mission di dalam scene level, rancangan LDD 2–4, scene Ending, BGM). Nomor lama dipertahankan.

**Art & Audio Guide direvisi (9 Desember 2026):** disesuaikan dengan revisi GDD (sprite craftpix Raider, Zombie, Soldier; satu boss final; amunisi khusus). Bagian boss lama, perbaikan teks kartu konsep, dan Nova dihapus. Ditambah status tile placeholder, syarat sprite boss final, dan catatan lisensi craftpix serta paket audio yang perlu dicek tim.

**Perbaikan lompatan (9 Desember 2026):** puncak lompat pemain tepat 3 tile (GDD 9.1), jadi permukaan setinggi 3 tile tidak bisa dipijak. Beberapa jalur level juga melanggar batas aman GDD 9.1 (naik paling banyak 2 tile). Akibatnya Shelter B-12, Hidden Armory, catwalk fuse Final K2, dan seluruh Contaminated Zone setelah x 100 tidak bisa diselesaikan. Perbaikannya (`AgentScripts/FixJumpHeights.cs`):
- Platform diturunkan ke kelipatan 2 tile beserta musuh, peti, fuse, dan duri di atasnya: Ruined City S3 dan S5, Factory F2 dan F4, Contaminated C2 dan C4, CORE Laboratory, Final K2 dan K3.
- Anak tangga satu arah ditambah: Shelter B-12 y 4, Hidden Armory y 4 dan y 12, serta langkan Soldier granat Contaminated C2.
- Penghalang arena boss final diturunkan dari 3 ke 2 tile agar bisa dinaiki (GDD 9.5).
- Diuji dengan analisis jangkauan (`ProbeReach`) dan lompatan penuh di Play mode (`ProbeJump`). LDD disesuaikan.

**Pose tembak Kai (9 Desember 2026, permintaan tim):** klip `Kai_Shot` memakai sheet Raider_2/Shot_2 (rifle di bahu). Ujung laras rifle sekarang 1,58 tile dari kaki (sebelumnya lebih rendah), jadi area kena badan Wild Zombie dinaikkan dari 1,4 ke 1,8 tile agar tembakan horizontal Kai tetap mengenai zombie yang merangkak (**usulan**). Area serang sentuh Wild Zombie tetap.

**NPC ikut bertarung, Zombie Man lebih lambat, Secret Mission lebih panjang (9 Desember 2026, permintaan tim):**
- **GDD 5.4 direvisi:**
  - Saat pemain mendekat (12 tile), zombie penjaga menyerang NPC dan NPC membalas dengan bat.
  - NPC bisa gugur, tapi hanya oleh cakaran zombie. Jika NPC gugur, key item jatuh di tempatnya dan tetap bisa diambil.
  - Jika pemain mati sebelum key item diambil, NPC dan zombie penjaga kembali ke awal.
  - Angka NPC (**usulan**) ada di Tabel Data 12 baru: HP 200, bat 5 damage per 1,2 detik, jangkauan 1,6 tile.
- **Zombie Man:** kecepatan 3 → 2 tile/detik (**usulan**, Tabel Data 6). Animasi jalannya ikut diperlambat ×0,67.
- **Zombie memanjat:** perbandingan tinggi panjat diberi toleransi 0,1 tile. Sebelumnya rintangan tepat setinggi 2 tile terukur ±2,01 karena *contact offset* fisika, sehingga zombie tidak bisa naik ke blok tempat NPC berdiri.
- **Secret Mission dibangun ulang** (`AgentScripts/BuildSecretMissions.cs`, LDD 1.3, 2.3, 3.3, **usulan**), mengikuti GDD A.7 (vertikal, bercabang, rintangan lebih rapat) dan target 9.6:
  - Shelter B-12: 54 → 150 tile, jalur bercabang atas/bawah, 11 Zombie Man.
  - Hidden Armory: 44 → 102 tile, 3 tingkat dengan 2 lift, 4 Soldier, 2 turret.
  - CORE Laboratory: 53 → 152 tile, naik lalu turun, 5 Wild Zombie.
  - Semua jalur diuji dengan `ProbeReach` (geometri) dan `ProbeJump`/`ProbeLift` (lompatan dan lift sungguhan). Pintu masuk dan keluar juga diuji.

**Bonus medkit NPC selamat (9 Desember 2026, permintaan tim):** NPC yang diselamatkan hidup-hidup memberi 1 medkit selain key item (GDD 5.4, Tabel Data 12, `Npc_Survivor.asset`). Jika tumpukan medkit atau storage penuh, medkit tetap dipegang NPC dan bisa diambil lagi dengan E. NPC yang gugur hanya menjatuhkan key item.

## 10. Revisi 13 Desember 2026: sprite ronde 2, tangga panjat, dan ruang rahasia

Tim memasukkan dua paket: `sprite_ronde2.zip` (Rex, Zombie, Soldier buatan tim) dan `map_revisi_rex64_ruang_rahasia.zip` (ruang rahasia untuk ketiga map revisi). Fitur tangga panjat sudah disetujui 12 Desember 2026, dan sprite panjat Rex ada di paket ini.

| Dokumen / bagian | Sebelum | Sesudah | Status |
| --- | --- | --- | --- |
| GDD 4.1 Weapons, Art & Audio Guide 2–3 | Rex = craftpix Raider_1, Zombie Man dan Soldier dasar = craftpix | Rex, Zombie Man, dan Soldier dasar memakai **sprite ronde 2** (96 × 96, PPU 32). Zombie Woman, Wild Zombie, Soldier cepat, Soldier granat, Kai, dan NPC tetap craftpix sampai sheet barunya ada | Dikerjakan |
| GDD 4.1 Actions, 6.1, Player's Controls; Tabel Data 1 | Tangga di map dilewati (hanya bisa dilompati) | **Memanjat tangga W/S**: tanpa gravitasi, lewat platform satu arah, Spasi melompat dari tangga, tidak bisa menyerang saat memanjat, terlepas jika terkena serangan (usulan). Kecepatan 3 tile/detik dan jangkauan 0,3 tile **(usulan)**. Dua baris ubah tombol baru di Settings (Panjat naik/turun) | Disetujui 12 Desember, angka usulan |
| GDD A.7, 2 Transisi, 4.1 Amunisi khusus, 9.3, 9.4; LDD 1.3, 2.3, 3.3; Tabel Data 8 | Shelter B-12, Hidden Armory, CORE Laboratory: jalur tile panjang (102–152 tile) | **Ruang Pemancar Radio Kota, Ruang Pompa B1, Lab Rahasia Proyek-07**: satu ruang 960 × 540 px. Pintu terkunci sampai key item ditemukan (kunci palka, sekring, kartu ID). Misi kecil di dalam (genset + siaran SOS, 3 katup, serum + data) membuka peti amunisi khusus. Hadiah tetap sesuai GDD (Kejut, Listrik, CORE). Bahaya memakai angka listrik/gas Tabel Data 8 | **Usulan**, menunggu persetujuan tim |
| CLAUDE.md | Tangga panjat di daftar usulan yang belum disetujui | Dihapus dari daftar (sudah disetujui dan dimuat GDD) | Selesai |

Catatan dan keputusan baru:

1. **Kunci palka Kota dipindah** dari menara jaga (x 3386 px, letak di paket) ke atas jembatan layang (x 2896 px), karena menara jaga berada di balik CP4 dan checkpoint adalah batas satu arah. Pemain yang mengambil kunci di menara tidak bisa kembali ke palka. **(usulan)**
2. **Hadiah tambahan dari paket gambar tidak dipakai:** kiriman pasokan sebelum boss mall, hujan asam Sang Jagal mati, serum kebal racun, dan data kelemahan boss. Semua itu aturan baru; jika tim mau, GDD perlu diubah dulu.
3. **Lab:** tidak ada checkpoint tepat setelah loker 07. Batas satu arahnya akan memotong jalan kembali ke tangga besi, karena zona NPC di bawah mezzanine buntu. Amunisi CORE aman setelah CP5 di mezzanine.
4. **Ruang rahasia lebih pendek** dari Secret Mission lama (satu layar setengah, bukan 100–150 tile), jadi target tambahan 2–3 menit (GDD 9.6) mungkin tidak tercapai. Perlu dilihat saat playtest.
5. Lapisan cahaya ruang pompa diturunkan alpha-nya ke 0,45, karena proyek memakai color space Linear dan cahaya semi-transparan tampil kira-kira 2× lebih terang dari gambar paket.
6. **Belum masuk GDD:** percobaan boss area (Mutant Zombie di Level 1, Sang Jagal di Level 2, 12 Desember 2026) dan penempatan baru map revisi (LDD 1.2a dan sejenisnya masih memakai tata letak lama).

## 11. Revisi 13 Desember 2026 (sore): satu karakter, menu langsung, tembak 5 arah, checkpoint bebas, musuh lebih sulit

Permintaan tim setelah uji coba. Semua langsung dikerjakan di kode dan data.

| Dokumen / bagian | Sebelum | Sesudah | Status |
| --- | --- | --- | --- |
| GDD A.1, 3.1, 6.3, 6.4, 6.13; PRD 4.1, 5; CLAUDE.md | Start Game → Input Username → Pilih Karakter (Rex/Kai) → (Pilih Arena) | **Satu karakter (Rex)**. Start Game langsung ke **menu map** (Pilih Arena) dengan judul "n DARI 4 MAP TERBUKA". Layar Input Username dan Pilih Karakter dihapus. Progres dan Time Record memakai satu profil lokal "PEMAIN" **(usulan)**. Ruined City dimulai dari cutscene pembuka | Disetujui (permintaan tim) |
| GDD A.4, 4.1, 6.1, Player's Controls | Tembakan hanya horizontal | **Tembak 5 arah** ke kursor: atas, serong atas, depan, serong bawah, bawah (bawah hanya di udara). J + W/S untuk keyboard saja. Pose tembak dari sheet tembak 4 arah dan lari tembak 4 arah Rex ronde 2 | Disetujui (permintaan tim) |
| GDD 2 (arah gerak), 9.2, 9.4 | Checkpoint = batas satu arah | Checkpoint tetap menyimpan dan menjadi titik respawn, tetapi **pemain boleh kembali** ke arah checkpoint sebelumnya. Kunci palka Kota kembali ke menara jaga (letak paket) | Disetujui (permintaan tim) |
| LDD (catatan awal), Level1–3 | Rintangan tata letak lama ikut terbawa ke map revisi | Dihapus kecuali **duri**: reruntuhan jatuh, listrik, turret, kabut/semburan gas, tuas listrik F2. Puzzle dan bahaya ruang rahasia tetap | Disetujui (permintaan tim) |
| Tabel Data 6 | Zombie Man 2, Zombie Woman 4, Wild Zombie 2,5 (mengamuk 3,75) tile/detik. Soldier 1 peluru, jeda 2 / 1,2 detik | Zombie Man **3**, Zombie Woman **4,5**, Wild Zombie **3,25** (mengamuk **4,5**). Soldier dasar dan cepat menembak **rentetan 3 peluru** berjarak 0,08 detik **(usulan)**, jeda **1,6 / 1** detik. Soldier granat tidak berubah | Disetujui, angka usulan |
| Art & Audio Guide 2 | Rex Raider_1, Kai Raider_2 | Kai, Raider_1, Raider_2, dan animasi Rex craftpix dihapus dari proyek. Raider_3 tetap untuk NPC | Selesai |

Catatan:

1. Rentetan 3 peluru membuat damage Soldier per tembakan menjadi 3× damage sentuhan area jika semuanya kena. Jika terlalu sulit saat playtest, turunkan jumlah peluru atau damage per peluru di Tabel Data 6.
2. Musuh lain (Zombie Woman, Wild Zombie, Soldier cepat, Soldier granat) dan NPC masih memakai sprite craftpix karena belum ada sheet barunya.
3. Senjata rifle (`Weapon_Rifle_*`) tidak dihapus karena masih dirujuk `ChestLoot`.

## 12. Revisi 13 Desember 2026 (malam): rifle Rex, dua musuh, NPC dan puzzle lama dihapus

Permintaan tim setelah uji coba revisi sore. Semua langsung dikerjakan di kode, data, dan scene (`AgentScripts/BuildDuaMusuhRifle.cs`).

| Dokumen / bagian | Sebelum | Sesudah | Status |
| --- | --- | --- | --- |
| GDD A.1, A.4, 4.1, 4.2; Tabel Data 3, 4; Art & Audio Guide 2 | Rex memakai shotgun (5 butir menyebar), amunisi khusus 18 | Rex memakai **rifle** sesuai senjata di sprite: otomatis, 1 peluru lurus per tembakan, angka rifle Tabel Data 3 (8 damage, jeda 0,12 detik, magazine 30). Bekal awal 30 + 30. Amunisi khusus **60** peluru (2 magazine rifle) | Disetujui (permintaan tim) |
| GDD A.1, 5.1, 9.3; Tabel Data 6; LDD; Art & Audio Guide 3 | Zombie Man, Zombie Woman, Wild Zombie, Soldier dasar, cepat, granat (4 jenis masih craftpix) | **Hanya Zombie Man dan Soldier dasar** dengan sprite baru. Keempat jenis lain diganti di posisi yang sama di Level 1–3 dan Final. Prefab, animasi, dan sheet craftpix-nya dihapus; aset angka (Enemy_*) disimpan | Disetujui (permintaan tim) |
| GDD A.1, 5.4; Tabel Data 12; LDD; Art & Audio Guide 2 | NPC penyintas (Raider_3) di tiap main level memberi key item | **NPC dihapus dulu** dari Level 1–3, sheet Raider_3 dihapus. Script dan angka NPC disimpan untuk sprite NPC baru dari tim | Disetujui (permintaan tim) |
| GDD A.1, 5.3, 9.3; LDD | Puzzle map lama di Level 1–3: tuas + barikade S1, gerbang berkunci mall, panel fuse + gerbang F6, pintu keycard + katup + gerbang C6 | **Dihapus** (art tidak cocok dengan map baru). Pintu keluar Ruined City dan Abandoned Factory terbuka saat boss area kalah, pintu keluar Contaminated Zone langsung terbuka **(usulan)**. Final belum diubah | Disetujui (permintaan tim), cara membuka pintu keluar usulan |
| Menu map (ArenaCatalog) | "Musuh baru" per level dan baris puzzle | "Musuh: Zombie, Soldier", baris puzzle dihapus | Selesai |

Catatan:

1. Ditemukan bug lama dari pemasangan map revisi: collider tilemap map lama masih tersimpan walau tile-nya sudah kosong, sehingga ada lantai tak terlihat di y 0. Pemain yang jatuh ke lubang map baru (misalnya lumpur beracun Contaminated Zone) tertahan lantai itu dan tidak kehilangan nyawa. Collider-nya sudah dibuat ulang (kosong), dan semua checkpoint, titik kembali, dan arena boss tetap berpijak.
2. Karena Soldier cepat diganti Soldier dasar, Soldier di Abandoned Factory dan Contaminated Zone sekarang menembak dengan jeda 1,6 detik (sebelumnya 1 detik).
3. Zip craftpix di folder `Assets/` tidak dihapus (file sumber milik tim, tidak dilacak git).

## 13. Revisi 14 Desember 2026: boss baru, map revisi 5, tampilan menu baru, cutscene pembuka dihapus

Permintaan tim: pakai sheet boss Level 1 dan 2 yang baru, pakai semua map revisi, ganti tampilan Pause, Ranking, Area Selesai, dan Pilih Map, dan hapus cutscene pembuka.

| Dokumen / bagian | Sebelum | Sesudah | Status |
| --- | --- | --- | --- |
| GDD A.1; Art & Audio Guide 8 | Boss Level 1 sprite Mutant Zombie (±160 px), Sang Jagal 70 px | **Satpam Mutan** (96 px; cakar = cambuk sulur, terjang, hantam tanah, sembur = aum, animasi mati) dan **Sang Jagal v2** (96 px, badan dan jangkauan efek ×1,37). Angka boss tetap | Disetujui (permintaan tim) |
| GDD A.1; LDD (catatan awal) | Map revisi Rex 64 px | **Map revisi 5**: bangunan Kota ditinggikan, pagar dan tangga seukuran Pabrik, tangga baru stasiun radio, palka naik, objek hidup animasi. Ruang boss SUBJECT-07 dipasang di Contaminated Zone, pintu keluar area di sana (**usulan**) | Disetujui (permintaan tim), letak pintu keluar usulan |
| GDD 6.13, 6.12, 6.7, 6.9 | Kartu teks ciri khas arena; tabel ranking polos; Pause dan Area Result sederhana | Tampilan desain tim. Pilih Map: gambar kecil, status SELESAI/BARU/terkunci, panel rincian dengan **kesulitan (usulan)**, rekor, dan **ruang rahasia ditemukan (usulan, disimpan bersama progres arena)** | Disetujui (permintaan tim), dua isi usulan |
| GDD Story Synopsis, 9.1, 6.13; PRD 4.1; CLAUDE.md | Ruined City dimulai dari cutscene pembuka | **Cutscene pembuka dihapus** (scene dan 10 aset khususnya). Panel pembuka tetap dipakai cutscene ending | Disetujui (permintaan tim) |

Catatan:

1. Builder ulang: `BuildUjiMap levels` → `BuildRuangRahasia all` → `BuildDuaMusuhRifle` → `BuildObjekHidup` → `BuildLayarMenu`. Sprite boss disalin dulu oleh `ImporBossBaru`.
2. Gambar kecil The CORE Facility sementara diambil dari ruang lab SUBJECT-07 karena map CORE belum ada.
3. Perbaikan tangga ruang rahasia Kota (laporan tim): tangga kanan menembus lubang pelat lantai selebar 1 tile, sedangkan badan Rex 0,9 tile, jadi kepala tersangkut di sudut pelat dan pemain terjebak di lantai bawah. Badan Rex sekarang dirampingkan menjadi 0,6 tile selama memanjat (Tabel Data 1, **usulan**) dan kembali normal saat turun dari tangga. Semua tangga ruang rahasia Level 1–3 diuji naik dan turun.
4. Catatan uji yang tidak sengaja tersimpan (Time Record Contaminated Zone 00:04.03, map 3–4 terbuka) sudah dibatalkan atas persetujuan pengguna.

## 14. Revisi 14 Desember 2026 (lanjutan): cukup 3 map, zombie lebih lemah

| Dokumen / bagian | Sebelum | Sesudah | Status |
| --- | --- | --- | --- |
| GDD A.1, 6.11–6.13; PRD 4.1; CLAUDE.md | 4 map, Contaminated Zone → The CORE Facility | **3 map dulu.** The CORE Facility disembunyikan (ArenaCatalog, Build Settings; scene dan data disimpan). Contaminated Zone area terakhir: Area Result "Semua map selesai", waktu total masuk Ranking Total, Lanjut → layar Ending tanpa cutscene ending | Disetujui (permintaan tim) |
| GDD 5.1; Tabel Data 6 | Zombie Man pengali HP ×1,5 (45 / 60 / 75) | **×0,32** (10 / 13 / 16): mati dengan 2 peluru rifle Common di ketiga map | Disetujui (permintaan tim) |

Catatan:

1. Melee Rex (16) sekarang mengalahkan zombie dalam satu pukulan, dan rifle Rare (10) mengalahkan zombie Ruined City dengan satu peluru.
2. Builder: `AgentScripts/BuildTigaMap.cs`, lalu `BuildLayarMenu` (kartu dan tab mengikuti katalog). Uji: `AgentScripts/UjiTigaMapZombie.cs`.

## 15. Revisi 14 Desember 2026 (lanjutan): tangga miring bisa dijalani

| Dokumen / bagian | Sebelum | Sesudah | Status |
| --- | --- | --- | --- |
| GDD 4.1 (Memanjat tangga), Player's Controls; Tabel Data 1 | Tangga miring = anak tangga satu arah setinggi 1 tile yang harus dilompati satu per satu. Tangga ruang rahasia Pabrik (naik ke kiri) salah pasang: semua anak tangga bertumpuk di ujung atas, jadi pemain langsung jatuh | **Lereng satu arah** yang dijalani dengan A/D (kecepatan sama dengan gerak biasa, diam tidak meluncur, bisa menembak dan melompat). Lereng mulai 1 tile di atas lantai agar lantai di bawah tangga tetap bisa dilewati; **W di kaki tangga** langsung naik ke lereng (jangkauan 1 tile, **usulan**) | Laporan tim, cara naik usulan |

Catatan: berlaku untuk tangga besi Lab, tangga besi koridor Pabrik, dan tangga besi ruang rahasia Pabrik (`AgentScripts/BuildTanggaMiring.cs`; BuildUjiMap dan BuildRuangRahasia membuat lereng yang sama saat dijalankan ulang). Gambar Rex diturunkan saat berdiri di lereng agar kakinya pas di anak tangga.

## 16. Revisi 14 Desember 2026 (lanjutan): sprite boss ronde 3, pintu map lama dihapus, crosshair, cahaya dan dither dihaluskan

| Dokumen / bagian | Sebelum | Sesudah | Status |
| --- | --- | --- | --- |
| GDD A.1 (revisi 14 Desember), Art Guide 8 | Satpam Mutan dan Sang Jagal v2 | Satpam Mutan seluruhnya sheet ronde 3. Sang Jagal: diam, cakar, ludah, terjang, lompat-hantam dari ronde 3; jalan, cambuk rantai, aum, sakit, mati tetap v2. Efek ronde 3: sulur Satpam saat cakar kena, 3 efek cakar Jagal (satu per tebasan), gumpalan debu, jejak debu saat Jagal menerjang | Permintaan tim |
| GDD 5.1 (Soldier bantuan), Tabel Data 6, LDD (revisi 14 Desember lanjutan) | Soldier bantuan keluar dari pintu gedung yang menyala merah (art map lama) | Pintu bantuan dan pintu pabrik lama dihapus. Bantuan muncul 1 tile di luar tepi kanan layar lalu berjalan masuk | Penghapusan: permintaan tim. Cara masuk: **usulan** |
| LDD (revisi 14 Desember lanjutan) | Rolling door di pintu KELUAR ruang boss mall; lampu jalan dan semak di S4; anak tangga tile Ruined City di depan tabung kaca C2 | Dihapus. Tabung kaca C2 menjadi platform satu arah: dilewati di depannya, tetap bisa dipijak | Penghapusan: permintaan tim. Tabung: **usulan** |
| GDD A.4, Player's Controls, 4.1, 6.1 | Menghadap arah gerak; menghadap kursor hanya saat diam, menembak, atau melee. Pose bidik atas/serong hanya saat menembak | **Crosshair** di posisi mouse. Rex selalu menghadap sisi crosshair dan langsung memakai pose bidiknya saat diam, lari (langkah mundur bila crosshair di belakang), dan di udara. Tembakan J mematikan mode mouse sampai mouse digerakkan. Di menu, kursor biasa | Permintaan tim |
| GDD A.1, Art Guide 5 | Halo api dan lampu berupa lingkaran titik-titik, berkas cahaya Pabrik bertitik putih, dither di bangunan dan objek | Cahaya diratakan dan dipudarkan. Dither padat di bangunan dan objek dihaluskan (tulisan, outline, dan detail kontras tinggi tetap) | Permintaan tim |

Catatan:
- Urutan pembangunan ulang: ImporBossBaru, pulihkan prefab varian musuh dari `cdccb68`, BuildUjiMap levels, BuildRuangRahasia all, BuildDuaMusuhRifle, BuildObjekHidup, BuildTigaMap, BuildLayarMenu, BuildTanggaMiring, **BuildHapusPintuLama**, **BuildCrosshair**, lalu **HaluskanCahaya**.
- HaluskanCahaya menimpa gambar map di Assets; gambar asli paket disimpan di `_TinjauMap/cahaya_asli`.
- Uji: `UjiBossBaru`, `UjiCakarBoss`, `FotoEfekBoss`, `UjiCrosshair`, `UjiBantuanTepi`, `UjiTabungLab`.

## 17. Revisi 14 Desember 2026 (lanjutan): tutorial awal, tombol Lanjut

| Dokumen / bagian | Sebelum | Sesudah | Status |
| --- | --- | --- | --- |
| GDD 6.5 (Petunjuk tombol) | Petunjuk singkat di awal Ruined City yang hilang setelah aksinya dilakukan (belum dibuat) | Tutorial 5 halaman di bawah tengah layar (Bergerak, Menembak, Bertarung, Lainnya, Tujuan), berganti tiap 4 detik, tombol mengikuti pengaturan kontrol. Spasi melewati seluruh tutorial tanpa melompat. Satu kali per game dijalankan | Permintaan tim. Lama halaman dan "satu kali": **usulan** |
| GDD 6.9 (Area Result) | Tombol LANJUT dengan tutup tombol ENTER | Tombol LANJUT saja, diklik dengan mouse (Enter tetap bisa) | Permintaan tim |
| GDD 6.2, 6.7, 6.13 | Tutup tombol ENTER di tombol MULAI dan petunjuk bawah Pilih Map ("ENTER MULAI") serta petunjuk Main Menu ("ENTER PILIH"); petunjuk tombol Pause menggantung di bawah kotak | Semua tulisan ENTER dihapus (tombol tetap bisa diklik atau Enter). Main Menu: "W S PILIH". Petunjuk Pause di dalam kotak. Ranking, Pengaturan, dan HUD (ESC, C, Q) sudah rapi, tidak diubah | Permintaan tim |

Catatan: tutorial dan tombol dibangun `AgentScripts/BuildLayarMenu.cs` (lalu BuildCrosshair dijalankan ulang). Komponen `UI/TutorialHint.cs`; PlayerMovement mengabaikan Spasi yang menutup tutorial. Uji: `AgentScripts/UjiTutorial.cs` (tutorial, lewati, hasil, klik).

## 18. Revisi 17 Desember 2026: boss baru 84–85 px, SUBJECT-07 di Level 3, serangan khusus boss

| Dokumen / bagian | Sebelum | Sesudah | Status |
| --- | --- | --- | --- |
| GDD A.1 (revisi 17 Desember), Art Guide 4 dan 8 | Satpam Mutan ronde 3 (96 px) dan Sang Jagal ronde 3 + v2 (99 px); boss Level 3 dan sprite boss final belum ada | Sprite boss dibuat ulang setinggi 84–85 px dengan palet master 51 warna: Satpam Mutan, Sang Jagal, SUBJECT-07 (baru), dan The Commander (diimpor saja). Map The CORE Facility baru diimpor saja | Permintaan tim |
| GDD A.1, 5.3 (catatan revisi 13 Desember malam); LDD revisi 13–14 Desember, 3.4 (baru) | Pintu EXIT Contaminated Zone langsung terbuka sampai boss Level 3 siap | **SUBJECT-07 dipasang** di ruang boss Lab (pola Satpam Mutan, angka acuan Brute). Pintu EXIT terkunci sampai SUBJECT-07 kalah | Permintaan tim (keputusan 17 Desember 2026) |
| GDD A.1; Tabel Data 7 (baru: serangan khusus boss area); LDD 3.4 | Belum ada serangan khusus | Satu serangan khusus per boss mulai fase 2: Erupsi Akar Parasit (Satpam), Sembur Uap Limbah (Jagal), Ledakan Belenggu Psikis (SUBJECT-07). 23 damage, jangkauan 3 tile (angka Ground Slam Brute) | Bentuk serangan: permintaan tim. Angka: keputusan 17 Desember 2026 (memakai Ground Slam) |
| GDD A.1; Tabel Data 7 | Satpam Mutan berdiri di tempat (belum ada animasi jalan) | Satpam Mutan dan SUBJECT-07 berjalan mendekati pemain di sela serangan, 2 tile/detik (angka Brute) | Mengikuti Tabel Data 7 |
| GDD A.1 (revisi 14 Desember), Art Guide 8 | Efek sulur Satpam saat cakar kena dan 3 efek cakar Jagal | Tidak dipakai: busur tebasan sudah tergambar di sheet baru. Debu hantaman dan jejak debu tetap | Penyesuaian aset |
| CLAUDE.md aturan 1, PRD 11 butir 8 | The CORE Facility disembunyikan; boss final menunggu sprite | Tetap disembunyikan (game tetap 3 map). Sprite The Commander dan map Core sudah ada di project untuk nanti | Keputusan 17 Desember 2026 |

Catatan:
- Dipasang `AgentScripts/PasangBossBaru.cs` (impor sheet baru dan map Core; Satpam di Level 1, Jagal di Level 2, SUBJECT-07 di Level 3). Sheet lama Satpam/Jagal yang ukurannya sama tidak diiris ulang. Sheet lama disimpan di `_Cadangan/BossLama_16Des`.
- Kode: `MutantZombieBoss` (jalan, serangan khusus erupsi/ledakan), `SangJagalBoss` (sembur uap limbah; frame tanda/kena dan rentang tinggi per animasi kini diatur di scene), `MutantBossData` dan `SangJagalData` (angka serangan khusus). Data baru `Data/Boss_Subject07.asset`, proyektil `Prefabs/Bosses/Subject07_BulanSabit.prefab`.
- Uji: `AgentScripts/UjiBossRevisi.cs` (lawan, khusus, kalahkan untuk Level 1–3), `AgentScripts/UkurFrameBoss.cs` (tinggi badan dan frame terpotong).
- Lanjutan 17 Desember 2026 (permintaan tim): sheet Satpam Mutan, Sang Jagal, dan SUBJECT-07 dirapikan (`AgentScripts/RapikanSheetBoss.cs`): bintik putih hasil generate di tepi dan tekstur berbintik dihapus, tepi siluet memakai outline #1B1A20, nada terang turun satu tingkat di palet master. Ukuran frame, tinggi badan, dan irisan sprite tidak berubah. GDD A.1 dan Art Guide 8 dicatat.

## 19. Revisi 22 Desember 2026: Satpam Mutan versi pentungan, boss lari lurus di ruang boss mall

| Dokumen / bagian | Sebelum | Sesudah | Status |
| --- | --- | --- | --- |
| GDD A.1, Art Guide 8 | Satpam Mutan 84 px (parasit sulur) | Versi pentungan 118 px di semua fase, palet master | Disetujui (permintaan tim) |
| GDD A.1, Tabel Data 7 | Serangan khusus Erupsi Akar Parasit; semburan bola parasit | Hantaman Pentungan; bola dilempar dengan ayunan pentungan. Angka tetap | Penyesuaian aset, pemetaan gerakan **usulan** |
| GDD A.1, LDD | Boss melompati kolam air mancur dan alas patung | Boss lurus di lantai melewati kolam, alas patung, dan atap kios. Bagi Rex tetap padat | Disetujui (permintaan tim) |

Catatan:
- Kode: `MutantZombieBoss` (daftar `passThrough`, `loopEndFrame`, animasi `stun`), `BossShockwave` dan `BossSpore` (tidak berhenti di objek tempatnya muncul). SUBJECT-07 tidak memakai daftar itu.
- Pasang: `AgentScripts/PasangSatpamPentungan.cs` (sheet, pasang). Uji: `AgentScripts/UjiSatpamPentungan.cs` (lari, aksi, tamat). `PasangBossBaru` "level1" memasang sprite lama, jangan dijalankan lagi untuk Level 1.
- Cadangan scene, data, dan skrip sebelum revisi: `_Cadangan/SatpamMutanLama_22Des`.

## 20. Revisi 22 Desember 2026 (lanjutan): layar pembuka dan loading

| Dokumen / bagian | Sebelum | Sesudah | Status |
| --- | --- | --- | --- |
| GDD A.1, 3.1, 6.14 (baru) | Logo sebelum Main Menu sudah tertulis (3.1), tetapi belum dibuat; game langsung membuka Main Menu | **Layar pembuka dan loading** satu kali saat game dibuka: judul, bar yang mengikuti proses muat Main Menu, "TEKAN TOMBOL APA SAJA", lalu Main Menu | Permintaan tim. Masuk sendiri, transisi gelap, dan tanpa musik: **usulan** |
| PRD 4.1, 11 butir 13 | Scene pertama `MainMenu` | Scene pertama `SplashScreen`, lalu `MainMenu` | **Usulan** (scene sendiri) |
| Tabel Data 13 (baru) | — | Lama waktu layar pembuka | **Usulan** |

Catatan:
- Bukan cutscene pembuka: panel cerita tetap dihapus (revisi 14 Desember 2026).
- Kode: `UI/SplashScreen.cs`, `UI/SplashData.cs`; data `Data/SplashData.asset`. Scene `MainMenu` tidak diubah.
- Pasang: `AgentScripts/BuildLayarPembuka.cs` (menyalin latar dari MainMenu; jalankan ulang jika latar Main Menu berubah). Uji: `AgentScripts/UjiLayarPembuka.cs` (mulai, tombol, klik, kembali).

## 21. Revisi 22 Desember 2026 (lanjutan): musik per level, musik boss, dan jingle

| Dokumen / bagian | Sebelum | Sesudah | Status |
| --- | --- | --- | --- |
| GDD 8.2 | Level 1–3 memakai musik Ruined City; boss area tanpa musik sendiri | Abandoned Factory dan Contaminated Zone punya lagu sendiri; satu lagu untuk ketiga boss; aturan pergantian musik | Permintaan tim. Pilihan lagu dan aturan disetujui setelah didengar (23 Desember 2026) |
| GDD 6.14 | Layar pembuka tanpa suara | Suara angin pelan, tetap tanpa musik | **Usulan** |
| Tabel Data 13, 14 (baru) | — | Volume angin, volume tiap lagu, lama pergantian | **Usulan** |
| PRD 11 butir 12, Art Guide 8 dan 9, Sumber Audio | BGM area dan lisensi dua BGM lama belum ada | Diperbarui; semua BGM CC0 | Selesai |

Catatan:
- Kode: `GameAudio` (musik boss, volume tiap lagu), `SoundLibrary` (musik boss dan daftar lagu), `BossArena`, `AreaExit`, `SplashScreen`, `SfxId.AreaClear`.
- Pasang: `AgentScripts/PasangMusik.cs`, lalu `AgentScripts/BuildLayarPembuka.cs`. Uji: `AgentScripts/UjiMusik.cs` (menu, 1, 2, 3). Ukur keras-lembut: `AgentScripts/UkurAudio.cs`.

## 22. Revisi 23 Desember 2026: tampilan baru layar pembuka

| Dokumen / bagian | Sebelum | Sesudah | Status |
| --- | --- | --- | --- |
| GDD 6.14 | Judul teks polos di atas latar yang digelapkan, bar beruas kotak-kotak | Logo bergambar, matahari terbenam, Rex dikejar zombie selama memuat lalu menembak mereka saat siap, bar batang mulus yang menyala | Permintaan tim (terlalu polos, bar terlalu kotak-kotak). Bentuk adegan dan logo: **usulan** |
| Tabel Data 13 | Bar 1,5 detik, masuk sendiri 3 detik, kedipan 1 detik | 3 detik, 4 detik, 1,2 detik; ditambah angka logo, bar, dan adegan | **Usulan** |
| Art Guide 8 | — | Gambar layar pembuka | Selesai |

Catatan:
- Kode baru: `UI/SplashLogo.cs`, `UI/SplashStage.cs`, `UI/SplashBar.cs`, `UI/UiEmbers.cs`. `UI/SplashScreen.cs` tetap mengatur muatan dan perpindahan ke Main Menu.
- Gambar: `node AgentScripts/pembuka/gambar.js`, lalu pasang dengan `AgentScripts/BuildLayarPembuka.cs`. Latar depan memakai potongan map Ruined City, tokoh memakai sprite ronde 2.
- Uji: `AgentScripts/UjiLayarPembuka.cs` (mulai, adegan, tombol, klik, kembali). Gambar: `Docs/Screenshots/Layar_Pembuka.png`.
- Main Menu masih memakai judul teks lama.

## 23. Revisi 23 Desember 2026 (lanjutan): sumber dan lisensi audio

| Dokumen / bagian | Sebelum | Sesudah | Status |
| --- | --- | --- | --- |
| Sumber Audio, `CREDITS_AUDIO.txt` | Q009 tertulis CC-BY 3.0, suara ayunan tertulis rubberduck, sumber geraman Mutant dan derau radio belum diketahui | Q009 **CC-BY-SA 3.0**, ayunan artisticdude, geraman Darsycho (CC0), derau radio CC0 (nama pembuat belum ketemu); ditambah tabel klip per sumber | Koreksi |
| Art Guide 8 | — | SFX yang wajib dikreditkan; `CREDITS_AUDIO.txt` disertakan saat game dibagikan | Disetujui (tanpa layar kredit di game) |

## 24. Revisi 23 Desember 2026 (lanjutan): Sang Jagal v4

| Dokumen / bagian | Sebelum | Sesudah | Status |
| --- | --- | --- | --- |
| GDD A.1, Art Guide 8, LDD | Sang Jagal 85 px (helm, masker gas, tabung) | Zombie tukang jagal 118 px di semua fase, palet master | Disetujui (permintaan tim) |
| GDD A.1, Tabel Data 7 | Serangan khusus Sembur Uap Limbah | **Lompat Tebas**, tetap 23 damage dan 3 tile ke depan (dari tempat mendarat), bisa dilompati | Disetujui. Jarak lompat maju, jarak mendarat 1 tile, dan tinggi 3,2 tile: **usulan** |
| GDD A.1 | Cakar 3 tebasan, ludah dari masker, cambuk rantai, gelombang lumpur, aum | 2 tebasan golok (11 damage per tebasan tetap), racun dilempar dengan ayunan golok, lempar kait (3 tile tetap), gelombang batu, memutar rantai | Pemetaan gerakan disetujui; jumlah tebasan mengikuti sheet (**usulan**) |

Catatan:
- Kode: `SangJagalBoss` (`LeapSlash` menggantikan `Steam`, lama tiap frame `frameMs`, tanda serangan berulang `tellLoopFrom`, `roarOffset`, animasi terhuyung saat pindah fase di dalam 1 detik yang sama), `SangJagalData` (`specialLandDistance`, `specialJumpHeight`).
- Prefab baru: `Jagal_GelombangBatu`, `Jagal_SemburanTanah`. `Jagal_UapLimbah` dan `Jagal_Gelombang` tidak dipakai lagi di Level 2.
- Pasang: `AgentScripts/PasangJagalV4.cs` (sheet, pasang). Uji: `AgentScripts/UjiJagalV4.cs` (aksi, lompat, alami, tamat). `PasangBossBaru` "level2" memasang sprite lama, jangan dijalankan lagi untuk Level 2.
- Cadangan scene, data, dan skrip sebelum revisi: `_Cadangan/SangJagalLama_23Des`.

## 25. Revisi 23 Desember 2026 (lanjutan): bintik putih dan dither di map dibersihkan

| Dokumen / bagian | Sebelum | Sesudah | Status |
| --- | --- | --- | --- |
| GDD A.1, Art Guide 5 | Hanya dither berkontras rendah yang dihaluskan; berkas cahaya Lab, kaca toko, kabut, lantai, dan dinding masih bertitik putih | Bintik dan dither berkontras tinggi juga dibersihkan menjadi bidang warna rata, di Level 1–3 termasuk ruang boss, ruang rahasia, dan objek hidup | Permintaan tim |

Catatan:
- `AgentScripts/HaluskanCahaya.cs` ditulis ulang (versi 2). Hanya isi gambar yang berubah; ukuran gambar, scene, dan collider tetap.
- Jala hijau bertitik di perancah Kota dihapus. Gambar kartu Pilih Map (`Thumb_*.png`) dipotong ulang dari map yang sudah bersih.
- Bintang di langit Kota sengaja dibiarkan. Gambar asli paket tetap di `_TinjauMap/cahaya_asli`.

## 26. Revisi 23 Desember 2026 (lanjutan): suara tembakan, tulisan, dan tampilan UI

| Dokumen / bagian | Sebelum | Sesudah | Status |
| --- | --- | --- | --- |
| GDD 8.1, Tabel Data 15 (baru), Sumber Audio | Satu suara tembakan rifle, suara kena yang mirip untuk semua sasaran, satu bunyi reload, suara musuh menenggelamkan tembakan | 5 variasi tembakan rifle, suara kena per sasaran, zombie mengerang, reload per tahap, keras-lembut diseimbangkan, puncak suara ditahan pembatas | Permintaan tim (suara menembak tidak cocok). Klip dan semua angka: **usulan** |
| GDD 6.14, Tabel Data 13 | Volume tembakan layar pembuka 0,45, satu klip | 0,32 dan 3 klip bergantian | **Usulan** (mengikuti klip rifle baru) |
| GDD 7.5, Art Guide 6 | Bingkai logam berkarat, satu font | Panel ungu gelap HUD kit, tiga font pixel, susunan layar seragam, gambar tutup tombol | Permintaan tim (tulisan dan UI/UX lebih rapi). Rinciannya **usulan** |
| GDD 6.2, 6.7, 6.8, 6.13 | Start Game, Settings, Exit, New Game | MULAI, PENGATURAN, KELUAR, PERMAINAN BARU | **Usulan** |
| GDD 6.5, 6.6, 6.11 | Kotak tutorial menutupi panel senjata; key item di bawah storage; waktu total kosong tanpa penjelasan | Kotak tutorial di antara panel; key item di kanan storage; keterangan kapan waktu total dihitung | **Usulan** |

Catatan:
- Tidak ada fitur, tombol, atau angka gameplay yang berubah. Lama reload dan jeda tembak tetap.
- UI: `AgentScripts/RapikanUI.cs` membangun ulang tampilan semua scene dan prefab panel; font dari `AgentScripts/BuatHuruf.cs`. Komponen baru `UI/PixelText.cs`, `UI/PixelRow.cs`, `UI/KeyNames.cs`, dan `Interaction/KeyPrompt.cs`.
- Urutan pembangunan ulang level di catatan bagian sebelumnya tetap berlaku, ditambah `RapikanUI` "semua" di paling akhir (urutan ini belum dicoba ulang).
- Gambar kartu map sekarang 176 × 80 px dan dipotong `RapikanUI` "gambar". `BuildLayarMenu.GambarKecil` tidak lagi menimpanya, hanya memotong kartu Core Facility.
- Audio: klip dari `AgentScripts/suara/bentuk.js`, dipasang `AgentScripts/PasangSuaraTembak.cs`. Komponen baru `Core/OutputLimiter.cs`. Penyangga suara proyek 1024 menjadi 512 sampel. `InstallRealAudio`, `BuildArcadePixelAudio`, dan `BuildStudioArcadeAudio` menimpa klip ini, jangan dijalankan lagi.
- Uji: `AgentScripts/FotoLayar.cs`, `AgentScripts/UjiNavigasi.cs`, `AgentScripts/UjiSuaraTembak.cs`. Suara dinilai dari hasil ukur, jadi masih perlu didengar langsung oleh tim.

## 27. Revisi 24 Desember 2026: tiga serangan khusus per boss

| Dokumen / bagian | Sebelum | Sesudah | Status |
| --- | --- | --- | --- |
| GDD A.1, Tabel Data 7, LDD 3.4 | 1 serangan khusus per boss: Hantaman Pentungan, Lompat Tebas, Ledakan Belenggu Psikis | 3 per boss. Satpam Mutan: **Home Run Batu**, **Cakar Bawah Tanah**, **Peluit Anjing**. Sang Jagal: **Golok Membara**, **Laso Kait**, **Seret Golok**. SUBJECT-07: **Lengan Raksasa**, **Bom Kimia**, **Tinju Roket** | Disetujui (permintaan tim) |
| Tabel Data 7 | Damage 23, jangkauan 3 tile | Damage dari angka yang sudah ada: 23, gelombang 15, kait 32, tinju 26, genangan 4 HP setiap 0,5 detik. Jarak pakai, kecepatan benda, dan peluang 65% bertanda (u) | Damage disetujui. Angka bertanda (u): **usulan** |
| GDD A.1, Art Guide 8 | SUBJECT-07 84–85 px (helm segel besi) | Subjek percobaan bertangan mutan 118 px, nama tetap. Rex di dua lift samping ikut terjangkau serangan tubuhnya | Disetujui (permintaan tim) |
| GDD A.1 | Gerakan biasa SUBJECT-07 lama; hantam tanah Satpam dengan kepalan; bisul Satpam jingga | Tusukan suntikan, hantam tangan mutan, terjang, semprotan cairan; hantam tanah Satpam dengan pentungan; bisul kuning pucat. Angka serangan biasa tetap | Mengikuti sheet tim. Pemetaan gerakan: **usulan** |

Catatan:
- Kode: `BossSpecials` (memilih serangan, tanda, area kena, membersihkan benda) dengan turunan `SatpamSpecials`, `JagalSpecials`, dan `LabSpecials`; angkanya di `Data/Boss_Khusus_*.asset`. Benda serangan: `BossHazard`, `BossDog`, `BossSpore`, dan `BossShockwave`. `IBossBody` = bagian `MutantZombieBoss` dan `SangJagalBoss` yang dipakai serangan khusus. `PlayerMovement.ApplyPull` = seretan Laso Kait. Kode dan angka serangan khusus lama dihapus.
- Pasang: `AgentScripts/PasangBossKhusus.cs` (sheet, aset, satpam, jagal, lab). Uji: `AgentScripts/UjiBossKhusus.cs` (khusus, biasa, hindar, alami, putus, tamat). `PasangBossBaru`, `PasangJagalV4`, dan `PasangSatpamPentungan` jangan dijalankan lagi.
- Paket sprite tidak berisi suara, jadi serangan memakai suara boss, reruntuhan, dan granat yang sudah ada.
- Scene uji `Scenes/Uji/Uji_*` masih memakai boss lama, tanpa serangan khusus.

## 28. Revisi 25 Desember 2026: perbaikan tangga, gerak halus, dan suasana map Level 1–3

Permintaan tim: perbaiki error pada tangga dan objek map, haluskan gerakan karakter, dan perbagus suasana map Level 1–3.

| Dokumen / bagian | Sebelum | Sesudah | Status |
| --- | --- | --- | --- |
| GDD 4.1 (Memanjat tangga), 6.1, 6.5, Player's Controls; Tabel Data 1 | Tangga miring memakai collider lereng yang menghalangi peluru; tidak ada penanda tombol tangga; turun dari tangga panjat di lantai tengah dan palka kurang mulus | Tangga miring menjadi garis tanpa collider yang dijalankan `PlayerMovement` (peluru dan pandangan musuh lewat), bisa dijalani dengan A/D atau W/S, disertai pagar depan (`Rel_*.png`). Penanda tombol W/S (`LadderPrompt`) muncul di kaki/ujung tangga. Di tangga panjat, badan bergeser halus ke tengah tangga, A/D turun ke pijakan tengah, dan W di ujung tangga palka Level 1 langsung keluar. Saluran ventilasi di atas mezzanine Level 3 dijadikan pijakan satu arah | Perbaikan: permintaan tim. Cara kerja dan angka baru: **usulan** |
| GDD 4.1 (Bergerak); Tabel Data 1 | Kecepatan gerak langsung penuh saat tombol ditekan; klip loop Ronde 2 mengulang frame terakhir dua kali; kamera menempel langsung | Percepatan/pengereman singkat di darat dan udara (0,08 / 0,06 / 0,12 detik), klip loop Rex/Soldier/Zombie dirapikan (keyframe ganda dibuang), kamera menyusul halus (`CameraFollow`) dan tidak naik saat lompat biasa, visual Rex dikunci ke kisi piksel layar (`PlayerVisual`), kecepatan animasi jalan Zombie mengikuti lajunya | Permintaan tim. Angka gerak dan kamera: **usulan** |
| Art & Audio Guide 8 (Lingkungan) | Map revisi 5 + objek hidup dasar (api, dll.) | Suasana map Level 1–3 tanpa collider (`PasangMapHidup.cs`): kipas berputar, lampu alarm berdenyut/berkedip (`PulseGlow`), neon korslet (`NeonFlicker`), bendera berkibar, gelembung tabung, bara di atas api, dan partikel debu/abu/spora (`AmbientMotes`). Latar ruang boss mall digelapkan agar pijakan asli menonjol. Checkpoint yang menutupi tangga atau objek map (CP2/CP4 Level 1; CP1/CP4 dan ZombieMan_W4 Level 2) digeser | Permintaan tim. Rincian efek dan posisi: **usulan** |

Catatan:
- Pasang: `node AgentScripts/tangga/gambar.js` → `AgentScripts/PasangTangga.cs` ("semua"), `AgentScripts/HaluskanGerak.cs`, `node AgentScripts/map_hidup/gambar.js` → `AgentScripts/PasangMapHidup.cs` ("semua").
- Uji: `AgentScripts/UjiTangga.cs`, `AgentScripts/UjiGerakHalus.cs`, `AgentScripts/FotoGerak.cs`, dan `AgentScripts/FotoPeta.cs`. Verifikasi Play mode Level 1–3 (`_TinjauMap/Revisi25Des/m1`, `m2`, `m3`) menunjukkan 0 error dan 0 warning konsol.

## 29. Revisi 28 Desember 2026: penyelarasan menyeluruh isi GDD

| Dokumen / bagian | Sebelum | Sesudah | Status |
| --- | --- | --- | --- |
| GDD (seluruh bagian A–C dan Design Document 1–9) | Perubahan terbaru masih menumpuk sebagai blok revisi di A.1, sementara beberapa bagian lain masih menyisakan teks desain lama (Kai, Rex shotgun, input username, pilih karakter, NPC penyintas, puzzle jalur utama, 4 area / The Commander, cutscene pembuka/ending, dan metrik lama) | Seluruh isi GDD diselaraskan 100% dengan kondisi proyek versi 3 map terbaru (Rex rifle 5 arah, 2 musuh biasa, 3 boss area 118 px dengan 3 serangan khusus, 3 Secret Mission ruang rahasia, UI HUD kit berbahasa Indonesia, layar pembuka, audio rifle baru, tangga & gerak halus, serta suasana map Level 1–3). Tidak ada aturan atau angka gameplay baru yang ditambahkan | Disetujui (permintaan tim) |
