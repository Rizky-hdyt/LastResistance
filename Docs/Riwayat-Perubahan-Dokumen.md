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
