# LEVEL DESIGN DOCUMENT – LAST RESISTANCE

**Dokumen pendukung GDD · Kelompok 6**

**Acuan GDD:** A.7 Boundaries (konsep Secret Mission), A.8 Outcome (checkpoint dan respawn), Design Document 2 (transisi dan kamera), 5 Musuh, Boss, dan Rintangan, serta 9 Level Specs.

**Status:** Dokumen ini hanya berisi rincian per level: peta segmen, letak musuh, peti, dan checkpoint, susunan Secret Mission dan puzzle, serta pembagian serangan boss per fase. Aturan yang berlaku untuk semua level (metrik gerak, checkpoint, isi setiap area, petunjuk Secret Mission, arena boss, dan target durasi) ada di GDD bagian 9, perilaku musuh, boss, dan rintangan di GDD bagian 5, dan angkanya di Tabel Data. Sesuai prioritas MVP, Ruined City ditulis rinci, sedangkan level lain dirinci setelah Level 1 berjalan. Hal yang tidak ada di GDD ditandai **(usulan)**.

**Revisi 21 November 2026:** aturan umum (metrik, checkpoint, jumlah peti, petunjuk Secret Mission, arena boss, arah gerak dan kamera, dan target durasi) dipindah ke GDD bagian 9 agar tidak dobel. Batas HP fase boss pindah ke GDD 5.2, damage boss ke Tabel Data, dan keputusan terbuka ke PRD. Revisi berikutnya di hari yang sama: Soldier bantuan dipindah dari S3 ke S5, nama Secret Mission disahkan, titik lemah Brute, dan rancangan Core Sentinel di Final Area.

---

## 1. Level 1 – Ruined City (rinci, MVP)

Ringkasan isi area (musuh, rintangan, peti, Secret Mission, dan boss) ada di GDD 9.3.

**Fokus belajar:** gerak, lompat, melee, menembak, bidik ke segala arah, tukar senjata, peti dan storage, serta menghindari duri, lubang, dan duri jatuh. Platform bergerak dikenalkan sekali di S5 **(usulan)** sebagai persiapan Abandoned Factory.

### 1.1 Peta Segmen

```
[S0 Start] → [S1 Rintangan pertama + peti pistol] → CP1 → [S2 Mutant] → [S3 Soldier + peti rifle]
→ CP2 → [S4 Petunjuk + pintu Secret Mission] → CP3 → [S5 Ujian gabungan] → CP4 → [S5b Gerombolan Mutant]
→ CP5 → [S6 Arena boss]
                     ↓ (opsional)
            [Secret Mission: Shelter B-12] → kembali ke pintu → CP3
```

### 1.2 Rincian Segmen

| Segmen | Isi | Musuh | Peti | Tujuan desain |
| ----- | ----- | ----- | ----- | ----- |
| **S0 Start** | Kamp pengungsian di tepi hutan pada malam hari: tenda, api unggun, lentera, peti. Datar dan aman, mobil terbengkalai sebagai platform rendah **(usulan)** | – | – | Pemain mencoba gerak, lompat, dan melee tanpa ancaman. Petunjuk tombol muncul di layar (GDD 6.5) |
| **S1 Rintangan pertama** | Satu lubang kecil, lalu deretan duri pendek | – | **Peti senjata awal** tepat setelah duri | Rintangan pertama dulu, baru pemain mendapat pistol (GDD A.4) |
| **CP1** | Checkpoint pertama | | | Mengamankan pistol |
| **S2 Mutant** | Jalan dengan reruntuhan rendah, trotoar runtuh setinggi 1 tile, dan satu lubang kecil di antara Mutant pertama dan pasangan Mutant **(usulan)** | 3 Mutant (datang satu per satu, lalu dua bersamaan) | 1 peti biasa di jalur utama | Mengajarkan melee untuk menghemat amunisi dan mengenalkan Mutant yang mengamuk. Lubang kecil mengajarkan bahwa Mutant yang mengejar bisa dipancing jatuh (GDD 5.3) |
| **S3 Soldier** | Gedung rusak bertingkat, Soldier di platform yang lebih tinggi. Lantai bawah gedung berduri, jadi pemain memilih melompati duri atau naik lewat platform; duri jatuh di pintu keluar gedung **(usulan)** | 2 Soldier yang berjaga sendiri-sendiri di ketinggian berbeda, jadi tidak memanggil bantuan | 1 peti biasa tersembunyi di atap gedung, dan **peti senjata tetap** (rifle) di akhir segmen **(usulan)** | Mengajarkan bidik ke atas dan diagonal tanpa gangguan Soldier bantuan. Soldier di Ruined City menembak lambat sehingga mudah dihindari. Rifle di akhir segmen mengenalkan tukar senjata (tombol 1/2/3) |
| **CP2** | Checkpoint | | | Mengamankan rifle |
| **S4 Petunjuk Secret Mission** | Lampu yang masih menyala, kabel menjuntai ke gorong-gorong, dan catatan di dinding. Pintu gorong-gorong dibuka dengan E | 1 Mutant, 1 Soldier yang berjaga sendiri (tidak memanggil bantuan) | 1 peti biasa dekat petunjuk | Memancing rasa penasaran. Masuk Secret Mission bersifat opsional |
| **CP3** | Checkpoint wajib tepat setelah pintu Secret Mission | | | Unique Weapon aman setelah titik ini |
| **S5 Ujian gabungan** | Lubang beruntun dengan platform mobil, duri, lubang lebar 10 tile yang hanya bisa diseberangi dengan 2 platform bergerak (3 lompatan) **(usulan)**, lalu 3 duri jatuh beruntun dari gedung dan jalur atas berduri. Pintu gedung di ujung kanan segmen menjadi titik masuk Soldier bantuan | 2 Soldier dalam satu kelompok, di tanah yang datar dan jauh dari lubang | 1 peti biasa tersembunyi yang dicapai lewat jalur atas (Nova lebih mudah) | Menguji semua yang sudah dipelajari sebelum boss, sekaligus mengenalkan Soldier bantuan. Pemain belajar mengalahkan Soldier terakhir sebelum radionya selesai, dibantu petunjuk sekali tampil (GDD 6.5) |
| **CP4** | Checkpoint setelah ujian gabungan | | | Ujian S5 tidak perlu diulang |
| **S5b Gerombolan Mutant** **(usulan, revisi 28 November 2026)** | Jalan raya lebar di depan pabrik: puing rendah, lubang pancingan 2 tile, mobil terbalik sebagai pijakan dan tempat berlindung | 4 Mutant (satu, satu, lalu dua bersamaan) | – | Pemanasan sebelum boss: menguji melee dan menghemat amunisi melawan Mutant yang lebih tebal, sekaligus mengulang trik memancing Mutant ke lubang |
| **CP5** | Checkpoint tepat sebelum arena boss **(usulan)** | | | Kalah di boss tidak mengulang seluruh level |
| **S6 Arena boss** | Persimpangan jalan yang lebar dan datar, dengan 2 mobil terbalik sebagai penghalang untuk berlindung dari Charge Attack | The Mutated Brute | Peti persediaan muncul setelah boss kalah | Pertarungan fokus pada pola boss |

**Jumlah musuh jalur utama:** 3 (S2) + 2 (S3) + 2 (S4) + 2 (S5) + 4 (S5b) = 13, sesuai GDD 9.3, terdiri dari 8 Mutant dan 5 Soldier **(usulan)**.
**Peti biasa:** 4 (S2, S3, S4, S5). **Peti senjata:** 3: pistol di S1, rifle + 3 granat di akhir S3 (x 133, granat **usulan**), dan shotgun tepat setelah CP3 (x 164,5) **(usulan prototipe, revisi 28 November 2026; GDD menaruh shotgun di Abandoned Factory)**.

**Catatan playtest:** jika 5 Soldier bantuan di S5 masih terasa terlalu berat untuk level pertama, jumlahnya di GDD 5.1 diturunkan setelah playtest.

#### 1.2a Tata Letak Prototipe (tile) **(usulan)**

Posisi dalam tile dari tembok kiri (x = −1). Permukaan tanah di y = 0. Batas lompatan mengikuti GDD 9.1: naik maksimal 3 tile, celah maksimal 4 tile (aman 3 tile).

| Segmen | x | Isi |
| --- | --- | --- |
| S0 | 0–30 | Datar, 2 mobil terbalik (x 10, 19) sebagai platform rendah |
| S1 | 30–48 | Lubang 2 tile (x 34–35), 2 duri (x 40–41), peti pistol (x 44,5) |
| CP1 | 48 | |
| S2 | 49–100 | Puing rendah (x 57), Mutant 1 (x 64), puing rendah (x 69), **lubang pancingan 2 tile (x 74–75)**, **trotoar runtuh 1 tile (x 80–86)**, puing rendah (x 89), Mutant 2 dan 3 (x 92, 94) |
| S3 | 101–136 | Gedung rusak (x 105–130) dengan jendela dan lampu berkedip, pintu masuk di x 105 dan pintu keluar di x 128, lantai platform satu arah di y 2,5 / 5 / 7,5 (Rex tidak mentok), **2 duri di lantai bawah gedung (x 112–113)**, bisa dilompati atau dihindari lewat platform, **duri jatuh di pintu keluar (x 128)**. Soldier berjaga sendiri di lantai y 5 (x 113,5) dan lantai y 7,5 (x 120). Peti rifle + 3 granat (x 133) |
| CP2 | 137 | |
| S4 | 138–162 | Lampu padam (x 140) dan lampu menyala (x 146), pintu Secret Mission (x 151), Mutant 4 (x 156), Soldier berjaga sendiri (x 159). Tanpa rintangan: jeda sebelum ujian |
| CP3 | 162 | |
| S5 | 163–231 | Peti shotgun (x 164,5) **(usulan)**, lubang 2 tile (x 168–169), mobil pijakan (x 172), lubang 3 tile (x 175–177), 2 duri (x 182–183), duri jatuh dari gedung kecil (x 184–190) di x 187, **lubang 10 tile (x 192–201) dengan 2 platform bergerak 3 tile yang bergerak bersamaan 1,5 tile dan selalu berjarak 1 tile, sehingga butuh 3 lompatan: tanah → platform A → platform B → tanah (revisi 29 November 2026, usulan; awal: lubang 8 tile dengan 1 platform)**, **3 duri jatuh beruntun (x 205, 208, 211)** dari gedung (x 202–216, pintu di x 208), **jalur atas** (platform y 2,5 di x 214–219 dan y 5 di x 219–227, duri di x 222) ke peti tersembunyi, kelompok 2 Soldier di ujung kanan (x 222,5 dan 225,5), pintu masuk Soldier bantuan pada gedung x 226–231 (pintu di x 228). Saat bantuan datang, pintu menyala merah-jingga dan Soldier bantuan melangkah keluar dari x 229 ke arah pemain **(usulan)** |
| CP4 | 232 | |
| S5b | 233–261 | **(usulan)** Puing rendah (x 236), Mutant 5 (x 240), **lubang pancingan 2 tile (x 245–246)**, Mutant 6 (x 250), mobil terbalik (x 253), Mutant 7 dan 8 (x 257, 259) |
| CP5 | 262 | |
| S6 | 264–304 | Arena boss 40 tile, mobil penghalang (x 274, 294). **Pintu keluar area = pintu masuk pabrik** (area 2) yang menghadap samping, kusen di x 304,5: pemain berjalan masuk ke lorong gelap, lalu Area Result muncul. Tembok kanan di x 309 |

**Acuan desain dari game sejenis:**

- **Super Mario (pola *kishōtenketsu*):** setiap rintangan dikenalkan dengan aman, dikembangkan, diberi kejutan, lalu diuji bersama yang lain. Di Ruined City: lubang dan duri dikenalkan di S1, dikembangkan di S2 (lubang sebagai senjata melawan Mutant) dan S3 (duri sebagai pilihan jalur), lalu diuji bersama di S5.
- **Mega Man dan Celeste:** mekanik baru muncul pertama kali di tempat yang aman. Platform bergerak muncul di atas lubang yang lebar, tetapi tepi lubangnya rata dengan tanah dan platform berhenti 1 detik di setiap ujung (Tabel Data 8), sehingga pemain sempat membaca polanya.
- **Metal Slug dan Contra:** mobil rongsok menjadi pijakan sekaligus perlindungan, dan rintangan diletakkan dekat posisi musuh agar pemain harus membagi perhatian.
- **Castlevania:** duri jatuh beruntun dengan irama tetap. Pemain yang terus berlari selamat, sedangkan pemain yang ragu-ragu di tengah deretan terkena.
- **Jeda napas:** S4 sengaja tanpa rintangan sebelum ujian S5, mengikuti irama tegang–santai yang umum di game aksi.

### 1.3 Secret Mission – Shelter B-12

* **Pintu masuk:** gorong-gorong di S4 yang mengarah ke bekas bunker penyintas Shelter B-12 (GDD A.7).
* **Alur:**
  1. Turun lewat tangga dan platform ke lorong bawah.
  2. Lorong bercabang. Cabang atas berisi duri dan duri jatuh, cabang bawah berisi lubang.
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
