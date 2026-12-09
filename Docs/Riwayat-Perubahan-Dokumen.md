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
