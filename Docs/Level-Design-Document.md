# LEVEL DESIGN DOCUMENT – LAST RESISTANCE

**Dokumen pendukung GDD · Kelompok 6**

**Acuan GDD:** A.7 Boundaries (konsep Secret Mission), A.8 Outcome (checkpoint dan respawn), Design Document 2 (transisi dan kamera), 5 Musuh, Boss, dan Rintangan, serta 9 Level Specs.

**Status:** Dokumen ini hanya berisi rincian per level: peta segmen, letak musuh, peti, dan checkpoint, susunan Secret Mission dan puzzle, serta pembagian serangan boss per fase. Aturan yang berlaku untuk semua level (metrik gerak, checkpoint, isi setiap area, petunjuk Secret Mission, arena boss, dan target durasi) ada di GDD bagian 9, perilaku musuh, boss, dan rintangan di GDD bagian 5, dan angkanya di Tabel Data. Sesuai prioritas MVP, Ruined City ditulis rinci, sedangkan level lain dirinci setelah Level 1 berjalan. Hal yang tidak ada di GDD ditandai **(usulan)**.

**Revisi 21 November 2026:** aturan umum (metrik, checkpoint, jumlah peti, petunjuk Secret Mission, arena boss, arah gerak dan kamera, dan target durasi) dipindah ke GDD bagian 9 agar tidak dobel. Batas HP fase boss pindah ke GDD 5.2, damage boss ke Tabel Data, dan keputusan terbuka ke PRD. Revisi berikutnya di hari yang sama: Soldier bantuan dipindah dari S3 ke S5, nama Secret Mission disahkan, titik lemah Brute, dan rancangan Core Sentinel di Final Area.

---

## 1. Level 1 – Ruined City (rinci, MVP)

Ringkasan isi area (musuh, rintangan, peti, Secret Mission, dan boss) ada di GDD 9.3.

**Fokus belajar:** gerak, lompat, melee, menembak, bidik ke segala arah, tukar senjata, peti dan storage, serta menghindari duri, lubang, dan reruntuhan jatuh.

### 1.1 Peta Segmen

```
[S0 Start] → [S1 Rintangan pertama + peti pistol] → CP1 → [S2 Mutant] → [S3 Soldier + peti rifle]
→ CP2 → [S4 Petunjuk + pintu Secret Mission] → CP3 → [S5 Ujian gabungan] → CP4 → [S6 Arena boss]
                     ↓ (opsional)
            [Secret Mission: Shelter B-12] → kembali ke pintu → CP3
```

### 1.2 Rincian Segmen

| Segmen | Isi | Musuh | Peti | Tujuan desain |
| ----- | ----- | ----- | ----- | ----- |
| **S0 Start** | Jalan datar dan aman, beberapa platform rendah dari mobil | – | – | Pemain mencoba gerak, lompat, dan melee tanpa ancaman. Petunjuk tombol muncul di layar (GDD 6.5) |
| **S1 Rintangan pertama** | Satu lubang kecil, lalu deretan duri pendek | – | **Peti senjata awal** tepat setelah duri | Rintangan pertama dulu, baru pemain mendapat pistol (GDD A.4) |
| **CP1** | Checkpoint pertama | | | Mengamankan pistol |
| **S2 Mutant** | Jalan dengan reruntuhan rendah | 3 Mutant (datang satu per satu, lalu dua bersamaan) | 1 peti biasa di jalur utama | Mengajarkan melee untuk menghemat amunisi dan mengenalkan Mutant yang mengamuk |
| **S3 Soldier** | Gedung rusak bertingkat, Soldier di platform yang lebih tinggi | 2 Soldier yang berjaga sendiri-sendiri di ketinggian berbeda, jadi tidak memanggil bantuan | 1 peti biasa tersembunyi di atap gedung, dan **peti senjata tetap** (rifle) di akhir segmen **(usulan)** | Mengajarkan bidik ke atas dan diagonal tanpa gangguan Soldier bantuan. Soldier di Ruined City menembak lambat sehingga mudah dihindari. Rifle di akhir segmen mengenalkan tukar senjata (tombol 1/2/3) |
| **CP2** | Checkpoint | | | Mengamankan rifle |
| **S4 Petunjuk Secret Mission** | Lampu yang masih menyala, kabel menjuntai ke gorong-gorong, dan catatan di dinding. Pintu gorong-gorong dibuka dengan E | 1 Mutant, 1 Soldier yang berjaga sendiri (tidak memanggil bantuan) | 1 peti biasa dekat petunjuk | Memancing rasa penasaran. Masuk Secret Mission bersifat opsional |
| **CP3** | Checkpoint wajib tepat setelah pintu Secret Mission | | | Unique Weapon aman setelah titik ini |
| **S5 Ujian gabungan** | Lubang beruntun dengan platform mobil, duri, dan reruntuhan jatuh dari gedung. Pintu gedung di ujung kanan segmen menjadi titik masuk Soldier bantuan | 2 Soldier dalam satu kelompok, di tanah yang datar dan jauh dari lubang | 1 peti biasa tersembunyi yang dicapai lewat jalur atas (Nova lebih mudah) | Menguji semua yang sudah dipelajari sebelum boss, sekaligus mengenalkan Soldier bantuan. Pemain belajar mengalahkan Soldier terakhir sebelum radionya selesai, dibantu petunjuk sekali tampil (GDD 6.5) |
| **CP4** | Checkpoint tepat sebelum arena boss | | | Kalah di boss tidak mengulang seluruh level |
| **S6 Arena boss** | Persimpangan jalan yang lebar dan datar, dengan 2 mobil terbalik sebagai penghalang untuk berlindung dari Charge Attack | The Mutated Brute | Peti persediaan muncul setelah boss kalah | Pertarungan fokus pada pola boss |

**Jumlah musuh jalur utama:** 3 (S2) + 2 (S3) + 2 (S4) + 2 (S5) = 9, sesuai GDD 9.3, terdiri dari 4 Mutant dan 5 Soldier.
**Peti biasa:** 4 (S2, S3, S4, S5). **Peti senjata:** 2 (pistol di S1, rifle di akhir S3).

**Catatan playtest:** jika 5 Soldier bantuan di S5 masih terasa terlalu berat untuk level pertama, jumlahnya di GDD 5.1 diturunkan setelah playtest.

### 1.3 Secret Mission – Shelter B-12

* **Pintu masuk:** gorong-gorong di S4 yang mengarah ke bekas bunker penyintas Shelter B-12 (GDD A.7).
* **Alur:**
  1. Turun lewat tangga dan platform ke lorong bawah.
  2. Lorong bercabang. Cabang atas berisi duri dan reruntuhan jatuh, cabang bawah berisi lubang.
  3. Kedua cabang bertemu di ruang tengah yang dijaga 3 Mutant yang rapat.
  4. Naik ke ruang peti di ujung, yang tidak berisi musuh (GDD 9.4).
* **Hadiah:** peti Secret Mission berisi Wasteland Shotgun (isi peti di GDD 4.3).
* **Memanfaatkan lubang:** efek dorong Wasteland Shotgun (GDD 4.1) membuat lubang di Ruined City bisa dipakai untuk menjatuhkan Mutant.
* **Slot senjata penuh:** pemain yang membawa pistol dan rifle akan mendapat notifikasi "slot senjata penuh" saat mengambil Wasteland Shotgun, lalu memilih senjata yang dibuang di ruang peti yang aman.
* **Keluar:** kembali ke pintu masuk di S4, lalu melewati CP3.

### 1.4 Boss – The Mutated Brute

Batas HP perpindahan fase mengikuti GDD 5.2, dan damage serta waktu setiap serangan ada di Tabel Data. Pembagian per fase di bawah adalah **usulan**.

| Fase | Serangan | Tanda sebelum menyerang |
| ----- | ----- | ----- |
| Fase 1 | **Charge Attack:** menyeruduk lurus sampai menabrak mobil atau dinding arena, lalu terdiam dengan punggung terbuka. Pemain berlindung di balik atau di atas mobil. **Ground Slam:** damage area di sekitar titik hantaman, termasuk di atas mobil yang dekat, lalu gelombang di tanah yang harus dilompati | Menunduk dan menghentak kaki sebelum menyeruduk, mengangkat kedua tangan sebelum menghantam tanah |
| Fase 2 | Serangan fase 1, ditambah **Grab & Throw** jika pemain terlalu dekat | Membuka tangan dan mencondongkan badan ke depan |
| Fase 3 | **Rage Mode:** semua serangan lebih cepat dan damage naik. Ground Slam dilakukan dua kali berturut-turut | Organ mutasi menyala merah dan tubuh bergetar |

* **Titik lemah** (dari concept art): organ mutasi di punggung dan kepala. Titik lemah aktif saat Brute terdiam setelah menabrak penghalang dan menerima damage tambahan (GDD 5.2, angkanya di Tabel Data).
* **Catatan taktik:** shotgun kuat di jarak dekat, tetapi mulai fase 2 Brute mencengkeram pemain yang terlalu dekat, jadi pemain perlu memilih kapan mendekat.

---

## 2. Level 2 – Abandoned Factory (dirinci setelah MVP)

* **Peti shotgun:** di jalur utama (GDD 9.3). Letak pastinya ditentukan saat level ini dirinci.
* **Puzzle (usulan dari PRD lama):** Generator → Kabel → Panel → Pintu. Pemain mencari fuse, memasangnya di panel, lalu listrik membuka pintu. Jenis puzzle mengikuti GDD 5.3.
* **Secret Mission:** Hidden Armory, jalur vertikal dengan platform bergerak, listrik, turret, dan Robot (konsep di GDD A.7).
* **Boss Iron Beast:** pembagian serangan per fase dan letak titik lemah belum dirinci.

## 3. Level 3 – Contaminated Zone (dirinci setelah MVP)

* **Secret Mission:** CORE Laboratory, lorong gelap yang dipenuhi gas beracun dan dijaga Monster (konsep di GDD A.7).
* **Boss The Mutant Guardian:** pembagian serangan per fase dan letak titik lemah belum dirinci.

## 4. Final Area – The CORE Facility (dirinci setelah MVP)

* **Core Sentinel** (mini boss, GDD 5.2) di tengah area, menjaga pintu ruang reaktor. Setelah Core Sentinel kalah, peti persediaan muncul, lalu pemain masuk arena The Commander.
  * **Arena:** lantai berpanel listrik, 2 dudukan turret di dinding, dan platform aman di atas panel. Tidak perlu penghalang karena Core Sentinel tidak punya Charge.
  * **Fase 1 (HP 100% sampai 50%):** Shield Advance dan Arc Floor.
  * **Fase 2 (HP di bawah 50%):** ditambah Turret Call, dan panel listrik bergantian lebih cepat.
  * **Titik lemah (usulan):** inti energi di punggung, aktif saat Core Sentinel terdiam setelah shield-nya dibatalkan.
* **The Commander**, pembagian fase **(usulan)**:
  * **Fase 1:** Rocket Salvo dan Charge. Arena perlu penghalang (GDD 9.5).
  * **Fase 2:** ditambah Beam Attack dan Drone Summon.
  * **Fase 3, Core Overload:** semua serangan lebih cepat, sementara arena retak dan runtuh, sehingga pemain harus menghindari bahaya lingkungan sambil menyerang.

---

Keputusan terbuka yang berkaitan dengan level dicatat di satu tempat, yaitu PRD bagian 11 (Keputusan Terbuka).
