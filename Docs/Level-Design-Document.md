# LEVEL DESIGN DOCUMENT – LAST RESISTANCE

**Dokumen pendukung GDD · Kelompok 6**

**Acuan GDD:** A.7 Boundaries (konsep Secret Mission), A.8 Outcome (checkpoint dan respawn), Design Document 2 (transisi dan kamera), 5 Musuh, Boss, dan Rintangan, serta 9 Level Specs.

**Status:** Dokumen ini hanya berisi rincian per level: peta segmen, letak musuh, peti, dan checkpoint, susunan Secret Mission dan puzzle, serta pembagian serangan boss per fase. Aturan yang berlaku untuk semua level (metrik gerak, checkpoint, isi setiap area, petunjuk Secret Mission, arena boss, dan target durasi) ada di GDD bagian 9, perilaku musuh, boss, dan rintangan di GDD bagian 5, dan angkanya di Tabel Data. Sesuai prioritas MVP, Ruined City ditulis rinci, sedangkan level lain dirinci setelah Level 1 berjalan. Hal yang tidak ada di GDD ditandai **(usulan)**.

**Revisi 21 November 2026:** aturan umum (metrik, checkpoint, jumlah peti, petunjuk Secret Mission, arena boss, arah gerak dan kamera, dan target durasi) dipindah ke GDD bagian 9 agar tidak dobel. Batas HP fase boss pindah ke GDD 5.2, damage boss ke Tabel Data, dan keputusan terbuka ke PRD. Revisi berikutnya di hari yang sama: Soldier bantuan dipindah dari S3 ke S5, nama Secret Mission disahkan, titik lemah Brute, dan rancangan Core Sentinel di Final Area.

---

## 1. Level 1 – Ruined City (rinci, MVP)

Ringkasan isi area (musuh, rintangan, peti, Secret Mission, dan boss) ada di GDD 9.3.

**Revisi 13 Desember 2026 (permintaan tim):** di ketiga main level (map revisi), rintangan dari tata letak lama yang ikut terbawa dihapus, kecuali **duri**: duri jatuh/reruntuhan, aliran listrik (genangan dan kabel), turret, kabut dan semburan gas, serta tuas listrik F2. Puzzle tetap (tuas + barikade S1, panel fuse, katup C6; katup tetap membuka gerbang keluar walau semburannya sudah tidak ada). Bahaya di dalam ruang rahasia tetap, karena bagian dari map baru. Checkpoint bukan lagi batas satu arah. Tabel segmen di bawah yang masih menyebut rintangan tersebut tidak berlaku untuk map revisi.

**Revisi 13 Desember 2026 malam (permintaan tim):**
- Puzzle map lama juga dihapus dari ketiga main level, karena art-nya tidak cocok: tuas + barikade S1, gerbang berkunci mall S6 (Ruined City), panel fuse + gerbang F6 (Abandoned Factory), serta pintu keycard, katup, dan gerbang C6 (Contaminated Zone). Pintu keluar Ruined City dan Abandoned Factory terbuka saat boss area kalah, dan pintu keluar Contaminated Zone langsung terbuka **(usulan)**; sejak 17 Desember 2026 terbuka saat SUBJECT-07 kalah.
- NPC penyintas (S5b, F5, C5) dihapus dulu sampai sprite NPC baru siap. Zombie penjaganya tetap sebagai musuh biasa.
- Semua Zombie Woman dan Wild Zombie diganti **Zombie Man**, dan semua Soldier cepat dan Soldier granat diganti **Soldier dasar**, di posisi yang sama (termasuk penjaga ruang rahasia dan The CORE Facility). Kelompok Soldier memanggil bantuan Soldier dasar.
- Tabel segmen di bawah yang masih menyebut NPC, puzzle, atau keempat musuh itu tidak berlaku untuk map revisi.

**Revisi 14 Desember 2026 (map revisi 5):** bangunan Kota ditinggikan dan atap stasiun Radio Kota naik ke y 216 px. Palka rahasia ikut naik, dan tangga baru di dinding stasiun radio (x 3268) jadi jalan naik ke atap. Dari menara jaga, atap radio tidak lagi bisa dicapai dengan lompatan; lewat tangga atau jembatan layang. Tangga Lab dirampingkan (16 px). Contaminated Zone sekarang memasang ruang boss SUBJECT-07: pintu LAB di mezzanine membawa ke ruang itu, dan pintu keluar area ada di pintu EXIT kanan ruang (langsung terbuka sampai boss Level 3 dipasang 17 Desember 2026). Objek hidup (api, cairan, tetesan, aliran lendir, listrik) hanya tampilan; bahayanya tetap dari collision.json.

**Revisi 14 Desember 2026 (lanjutan, permintaan tim "full pakai map revisi 5"):** sisa objek dan mekanisme pintu dari tata letak lama dihapus dari Level 1–3:
- Pintu bantuan Soldier di S5, F4, dan C4 (pintu gedung yang menyala merah) dan pintu pabrik lama F4. Kelompok Soldier tetap ada; bantuannya masuk dari luar tepi kanan layar (**usulan**, GDD 5.1, Tabel Data 6). Kolom "pintu bantuan Soldier" di tabel segmen tidak berlaku.
- Ruined City: rolling door di pintu KELUAR ruang boss mall (pintu kaca KELUAR sudah tergambar di map; pintu keluar area tetap terkunci sampai Satpam Mutan kalah), lampu jalan padam/menyala dan semak di S4.
- Contaminated Zone C2: anak tangga lama (tile Ruined City) di depan tabung kaca pecah. Tabung kaca (126 px, lebih tinggi dari lompatan) menjadi platform satu arah setinggi tutupnya: pemain lewat di depan tabung di lantai dan masih bisa berdiri di atasnya; scaffold tetap dicapai lewat tangga panjat atau lompatan ke scaffold bawah (**usulan**).
- Gerbang arena Pabrik (gambar map revisi) tetap.

**Revisi 17 Desember 2026 (permintaan tim, boss baru 84–85 px):** ketiga boss area memakai sprite baru dan masing-masing punya 1 serangan khusus mulai fase 2 (GDD A.1 revisi 17 Desember, Tabel Data 7). Boss Level 3 **SUBJECT-07** dipasang di ruang boss Contaminated Zone (3.4). Satpam Mutan dan SUBJECT-07 kini berjalan mendekati pemain di sela serangan. Tata letak ruang boss tidak berubah.

**Revisi 22 Desember 2026 (permintaan tim):** Satpam Mutan diganti versi pentungan setinggi 118 px (GDD A.1 revisi 22 Desember). Di ruang boss mall, boss berlari dan berjalan lurus di lantai melewati kolam air mancur, alas patung, dan atap kios; kolider objek itu tidak berubah bagi Rex.

**Revisi 23 Desember 2026 (permintaan tim):** Sang Jagal diganti versi v4 setinggi 118 px dengan serangan khusus Lompat Tebas (GDD A.1 revisi 23 Desember, Tabel Data 7). Tata letak ruang boss Abandoned Factory tidak berubah.

**Revisi 24 Desember 2026 (permintaan tim):** setiap boss area punya 3 serangan khusus, dan SUBJECT-07 memakai sprite baru setinggi 118 px (GDD A.1 revisi 24 Desember, Tabel Data 7). Tata letak ketiga ruang boss tidak berubah. Di ruang boss Lab, tubuh SUBJECT-07 (3,6 tile) kini lebih tinggi dari dua lift samping (2,7 tile), jadi Rex di atas lift masih terjangkau serangan tubuhnya. Boss berjalan melewati lift dan platform tanpa tersangkut.

**Fokus belajar (revisi 9 Desember 2026):** gerak, lompat, melee, menembak lurus horizontal (berdiri sejajar atau melompat), peti dan storage, tuas, menyelamatkan NPC, serta menghindari duri, lubang, dan duri jatuh. Platform bergerak dikenalkan sekali di S5 **(usulan)** sebagai persiapan Abandoned Factory.

### 1.1 Peta Segmen

```
[S0 Start] → [S1 Rintangan pertama + tuas barikade] → CP1 → [S2 Zombie] → [S3 Soldier]
→ CP2 → [S4 Petunjuk + pintu Secret Mission] → CP3 → [S5 Ujian gabungan] → CP4 → [S5b Penyelamatan NPC]
→ CP5 → [S6 Peti persediaan + gerbang keluar berkunci] → Area Result
                     ↓ (opsional)
            [Secret Mission: Shelter B-12] → kembali ke pintu → CP3
```

### 1.2 Rincian Segmen

| Segmen | Isi | Musuh | Peti | Tujuan desain |
| ----- | ----- | ----- | ----- | ----- |
| **S0 Start** | Kamp pengungsian di tepi hutan pada malam hari: tenda, api unggun, lentera, peti. Datar dan aman, mobil terbengkalai sebagai platform rendah **(usulan)** | – | – | Pemain mencoba gerak, lompat, dan melee tanpa ancaman. Petunjuk tombol muncul di layar (GDD 6.5) |
| **S1 Rintangan pertama** | Satu lubang kecil, lalu deretan duri pendek. Barikade menutup jalan, dibuka dengan **tuas** di depannya **(usulan, revisi 9 Desember 2026)** | – | – | Rintangan pertama, lalu mengajarkan interaksi E lewat tuas (GDD 5.3: tuas di Ruined City) |
| **CP1** | Checkpoint pertama | | | |
| **S2 Zombie** | Jalan dengan reruntuhan rendah, trotoar runtuh setinggi 1 tile, dan satu lubang kecil di antara zombie pertama dan pasangan zombie **(usulan)** | 3 Zombie Man (datang satu per satu, lalu dua bersamaan) | 1 peti biasa di jalur utama | Mengajarkan melee untuk menghemat amunisi. Lubang kecil mengajarkan bahwa zombie yang mengejar bisa dipancing jatuh (GDD 5.3) |
| **S3 Soldier** | Gedung rusak bertingkat, Soldier di platform yang lebih tinggi. Lantai bawah gedung berduri, jadi pemain memilih melompati duri atau naik lewat platform; duri jatuh di pintu keluar gedung **(usulan)** | 2 Soldier yang berjaga sendiri-sendiri di ketinggian berbeda, jadi tidak memanggil bantuan | 1 peti biasa tersembunyi di atap gedung | Mengajarkan tembakan horizontal: naik ke lantai yang sejajar atau menembak sambil melompat. Soldier di Ruined City menembak lambat sehingga mudah dihindari. **Catatan revisi 9 Desember 2026:** Soldier di lantai y 7,5 berada 7,5 tile di atas tanah, jadi pemain harus naik lewat platform (GDD 9.1); dicek saat playtest |
| **CP2** | Checkpoint | | | |
| **S4 Petunjuk Secret Mission** | Lampu yang masih menyala, kabel menjuntai ke gorong-gorong, dan catatan di dinding. Pintu gorong-gorong dibuka dengan E | 1 Zombie Man, 1 Soldier yang berjaga sendiri (tidak memanggil bantuan) | 1 peti biasa dekat petunjuk | Memancing rasa penasaran. Masuk Secret Mission bersifat opsional |
| **CP3** | Checkpoint wajib tepat setelah pintu Secret Mission | | | Amunisi khusus aman setelah titik ini |
| **S5 Ujian gabungan** | Lubang beruntun dengan platform mobil, duri, lubang lebar 10 tile yang hanya bisa diseberangi dengan 2 platform bergerak (3 lompatan) **(usulan)**, lalu 3 duri jatuh beruntun dari gedung dan jalur atas berduri. Pintu gedung di ujung kanan segmen menjadi titik masuk Soldier bantuan | 2 Soldier dalam satu kelompok, di tanah yang datar dan jauh dari lubang | 1 peti biasa tersembunyi yang dicapai lewat jalur atas | Menguji semua yang sudah dipelajari, sekaligus mengenalkan Soldier bantuan. Pemain belajar mengalahkan Soldier terakhir sebelum radionya selesai, dibantu petunjuk sekali tampil (GDD 6.5) |
| **CP4** | Checkpoint tepat sebelum zona penyelamatan NPC (GDD 9.2) | | | Ujian S5 tidak perlu diulang |
| **S5b Penyelamatan NPC** **(usulan, revisi 9 Desember 2026)** | Jalan raya lebar di depan pabrik: puing rendah, lubang pancingan 2 tile, mobil terbalik. **NPC penyintas** (Raider_3) terjebak di atap mobil dan dikepung zombie (GDD 5.4) | 4 Zombie Man penjaga (satu, satu, lalu dua bersamaan) | – | Puzzle Ruined City: kalahkan semua penjaga, bicara dengan NPC (E), terima **kunci gerbang kota**. Mengulang trik memancing zombie ke lubang |
| **CP5** | Checkpoint tepat sesudah zona penyelamatan NPC (GDD 9.2) | | | Kunci gerbang aman setelah titik ini |
| **S6 Gerbang keluar** **(usulan, revisi 9 Desember 2026)** | Persimpangan jalan yang lebar dan datar (bekas arena boss), 2 mobil terbalik sebagai hiasan. **Gerbang keluar kota** (pintu masuk pabrik) terkunci dan dibuka dengan kunci dari NPC | – | Peti persediaan tepat sebelum gerbang (GDD 4.3) | Akhir area: melewati gerbang menghentikan timer dan menampilkan Area Result (GDD 2). The Mutated Brute dihapus |

**Jumlah musuh jalur utama:** 3 (S2) + 2 (S3) + 2 (S4) + 2 (S5) + 4 (S5b) = 13, sesuai GDD 9.3, terdiri dari 8 Zombie Man dan 5 Soldier dasar **(usulan)**.
**Peti biasa:** 4 (S2, S3, S4, S5). Peti senjata dihapus karena senjata tetap per karakter (revisi 9 Desember 2026).

**Catatan playtest:** jika 5 Soldier bantuan di S5 masih terasa terlalu berat untuk level pertama, jumlahnya di GDD 5.1 diturunkan setelah playtest.

#### 1.2a Tata Letak Prototipe (tile) **(usulan)**

Posisi dalam tile dari tembok kiri (x = −1). Permukaan tanah di y = 0. Batas lompatan mengikuti GDD 9.1: jalur memakai batas aman, naik paling banyak 2 tile dan celah paling lebar 3 tile. Puncak lompatan tepat 3 tile, jadi permukaan setinggi 3 tile tidak bisa dipijak (perbaikan 9 Desember 2026).

| Segmen | x | Isi |
| --- | --- | --- |
| S0 | 0–30 | Datar, 2 mobil terbalik (x 10, 19) sebagai platform rendah |
| S1 | 30–48 | Lubang 2 tile (x 34–35), 2 duri (x 40–41), **tuas (x 44) dan barikade (x 46,5)** (revisi 9 Desember 2026, sebelumnya peti pistol x 44,5) |
| CP1 | 48 | |
| S2 | 49–100 | Puing rendah (x 57), Zombie Man 1 (x 64), puing rendah (x 69), **lubang pancingan 2 tile (x 74–75)**, **trotoar runtuh 1 tile (x 80–86)**, puing rendah (x 89), Zombie Man 2 dan 3 (x 92, 94) |
| S3 | 101–136 | Gedung rusak (x 105–130) dengan jendela dan lampu berkedip, pintu masuk di x 105 dan pintu keluar di x 128, lantai platform satu arah di y 2 / 4 / 6 (semula 2,5 / 5 / 7,5, diturunkan 9 Desember 2026), **2 duri di lantai bawah gedung (x 112–113)**, bisa dilompati atau dihindari lewat platform, **duri jatuh di pintu keluar (x 128)**. Soldier berjaga sendiri di lantai y 5 (x 113,5) dan lantai y 7,5 (x 120). Peti rifle dihapus (revisi 9 Desember 2026) |
| CP2 | 137 | |
| S4 | 138–162 | Lampu padam (x 140) dan lampu menyala (x 146), pintu Secret Mission (x 151), Zombie Man 4 (x 156), Soldier berjaga sendiri (x 159). Tanpa rintangan: jeda sebelum ujian |
| CP3 | 162 | |
| S5 | 163–231 | lubang 2 tile (x 168–169), mobil pijakan (x 172), lubang 3 tile (x 175–177), 2 duri (x 182–183), duri jatuh dari gedung kecil (x 184–190) di x 187, **lubang 10 tile (x 192–201) dengan 2 platform bergerak 3 tile yang bergerak bersamaan 1,5 tile dan selalu berjarak 1 tile, sehingga butuh 3 lompatan: tanah → platform A → platform B → tanah (revisi 29 November 2026, usulan; awal: lubang 8 tile dengan 1 platform)**, **3 duri jatuh beruntun (x 205, 208, 211)** dari gedung (x 202–216, pintu di x 208), **jalur atas** (platform y 2,5 di x 214–219 dan y 5 di x 219–227, duri di x 222) ke peti tersembunyi, kelompok 2 Soldier di ujung kanan (x 222,5 dan 225,5), pintu masuk Soldier bantuan pada gedung x 226–231 (pintu di x 228). Saat bantuan datang, pintu menyala merah-jingga dan Soldier bantuan melangkah keluar dari x 229 ke arah pemain **(usulan)** |
| CP4 | 232 | |
| S5b | 233–261 | **(usulan)** Puing rendah (x 236), Zombie Man 5 (x 240), **lubang pancingan 2 tile (x 245–246)**, Zombie Man 6 (x 250), mobil terbalik (x 253) dengan **NPC penyintas di atapnya** (revisi 9 Desember 2026), Zombie Man 7 dan 8 (x 257, 259). Keempat zombie adalah penjaga NPC |
| CP5 | 262 | |
| S6 | 264–304 | Bekas arena boss 40 tile, mobil hiasan (x 274, 294). **Peti persediaan (x 300)** dan **gerbang keluar berkunci** (interaksi E di x 303,4, rolling door x 304,6) (revisi 9 Desember 2026). **Pintu keluar area = pintu masuk pabrik** (area 2) yang menghadap samping, kusen di x 304,5: pemain berjalan masuk ke lorong gelap, lalu Area Result muncul. Tembok kanan di x 309 |

**Acuan desain dari game sejenis:**

- **Super Mario (pola *kishōtenketsu*):** setiap rintangan dikenalkan dengan aman, dikembangkan, diberi kejutan, lalu diuji bersama yang lain. Di Ruined City: lubang dan duri dikenalkan di S1, dikembangkan di S2 (lubang sebagai senjata melawan zombie) dan S3 (duri sebagai pilihan jalur), lalu diuji bersama di S5.
- **Mega Man dan Celeste:** mekanik baru muncul pertama kali di tempat yang aman. Platform bergerak muncul di atas lubang yang lebar, tetapi tepi lubangnya rata dengan tanah dan platform berhenti 1 detik di setiap ujung (Tabel Data 8), sehingga pemain sempat membaca polanya.
- **Metal Slug dan Contra:** mobil rongsok menjadi pijakan sekaligus perlindungan, dan rintangan diletakkan dekat posisi musuh agar pemain harus membagi perhatian.
- **Castlevania:** duri jatuh beruntun dengan irama tetap. Pemain yang terus berlari selamat, sedangkan pemain yang ragu-ragu di tengah deretan terkena.
- **Jeda napas:** S4 sengaja tanpa rintangan sebelum ujian S5, mengikuti irama tegang–santai yang umum di game aksi.

### 1.3 Secret Mission – Ruang Pemancar Radio Kota (revisi 13 Desember 2026)

Menggantikan Shelter B-12 (ruang tile 150 tile, `BuildSecretMissions.cs`). Gambar dan kolisi dari paket `map_revisi_rex64_ruang_rahasia.zip`, dibangun `AgentScripts/BuildRuangRahasia.cs` (jalankan setelah `BuildUjiMap levels`). Semua letak **usulan**.

* **Pintu masuk:** palka bergembok di atap stasiun Radio Kota (map x 3104, y 200 px), sebelum CP4. Gembok berkilau dan lampu petunjuk lama menjadi tanda (GDD 9.4). Butuh **kunci palka**.
* **Kunci palka:** di platform menara jaga (x 3386 px), letak dari paket, dinaiki lewat tangga menara. Sempat dipindah ke jembatan layang karena menara ada di balik CP4 (batas satu arah), lalu dikembalikan setelah checkpoint bukan lagi batas satu arah (13 Desember 2026).
* **Ruang (960 × 540 px, x 200 tile):** lantai atas (studio siaran) dan lantai bawah (ruang genset), lantai jebol 96 px di antaranya, tangga kanan ke lantai atas kanan, tangga palka di kiri atas sebagai pintu keluar.
* **Misi:** ambil jeriken bensin di rak dinding kiri bawah → isi genset (lampu dan ON AIR menyala) → siarkan SOS di meja siaran (butuh genset menyala). Setelah itu peti amunisi khusus terbuka.
* **Rintangan:** kabel putus memercik (listrik berselang) di lantai atas, genangan air bersetrum (listrik aktif terus) di lantai bawah. Angka dari Tabel Data 8.
* **Musuh:** 2 Zombie Man di lantai bawah (x 470 dan 840 px).
* **Hadiah:** peti Secret Mission (x 72 px, lantai atas dekat tangga palka) berisi **Amunisi Kejut** (Rex 18, Kai 60 peluru).
* **Keluar:** E di tangga palka → kembali ke atap Radio Kota (x 3136 px), lalu CP4 di jalan setelahnya.

### 1.4 Boss – dihapus (revisi 9 Desember 2026)

The Mutated Brute dihapus dari Ruined City. Area ini sekarang ditutup dengan puzzle penyelamatan NPC dan gerbang keluar berkunci (1.2, GDD 5.3 dan 5.4). Satu-satunya boss adalah boss final di The CORE Facility (GDD 5.2), yang pembagian serangan per fasenya dirinci setelah sprite-nya dipilih.

---

## 2. Level 2 – Abandoned Factory (rancangan usulan, Tahap 7, 9 Desember 2026)

Ringkasan isi area ada di GDD 9.3. Semua penempatan di bawah berstatus **usulan** dan diuji saat playtest.

**Fokus belajar:** Zombie Woman yang cepat, Soldier cepat, aliran listrik (aktif terus dan berselang), turret, lebih banyak platform bergerak, dan puzzle panel listrik (NPC → fuse → panel → pintu keluar).

### 2.1 Peta Segmen

```
[F0 Masuk pabrik] → [F1 Conveyor + Zombie Woman] → CP1 → [F2 Lorong listrik + tuas] → CP2 → [F3 Koridor turret + pintu Hidden Armory]
→ CP3 → [F4 Ujian gabungan] → CP4 → [F5 Penyelamatan NPC] → CP5 → [F6 Generator, panel fuse, peti persediaan, pintu keluar]
                     ↓ (opsional)
            [Secret Mission: Hidden Armory] → kembali ke pintu → CP3
```

### 2.2 Rincian Segmen

| Segmen | x | Isi | Musuh | Peti | Tujuan desain |
| --- | --- | --- | --- | --- | --- |
| F0 Masuk pabrik | 0–20 | Lorong gelap dari pintu Ruined City, datar dan aman | – | – | Jeda setelah Area Result |
| F1 Conveyor | 20–60 | 2 platform bergerak di atas lubang 6 tile, mesin sebagai pijakan | 1 Zombie Woman, 1 Zombie Man | 1 peti biasa di jalur utama | Mengenalkan Zombie Woman yang lebih cepat dari Zombie Man |
| CP1 | 60 | | | | |
| F2 Lorong listrik | 61–110 | Genangan berlistrik (aktif terus) dan kabel putus berselang. Tuas di x 72 mematikan genangan pertama | 2 Soldier cepat berjaga sendiri di platform berbeda (catwalk y 2 dan y 4) | 2 peti biasa: 1 di tanah, 1 di jalur atas | Mengenalkan listrik dan tuas yang mematikan rintangan (GDD 5.3) |
| CP2 | 110 | | | | |
| F3 Koridor turret | 111–150 | 1 turret dinding menembak horizontal, peti kayu sebagai tempat berlindung. Petunjuk Secret Mission: lampu merah berkedip dan kabel ke pintu servis (x 145) | 2 Zombie Woman, 1 Soldier dasar | 1 peti biasa | Mengenalkan turret dan cara berlindung dari tembakan horizontal |
| CP3 | 150 | Checkpoint wajib setelah pintu Secret Mission | | | Amunisi Listrik aman setelah titik ini |
| F4 Ujian gabungan | 151–210 | Platform bergerak di atas lubang lebar, listrik berselang, pintu bantuan Soldier | 1 Soldier cepat dan 1 Soldier dasar dalam satu kelompok | 1 peti biasa tersembunyi | Menguji semua yang sudah dipelajari |
| CP4 | 210 | Checkpoint sebelum zona NPC | | | |
| F5 Penyelamatan NPC | 211–245 | NPC penyintas terjebak di atas mesin press, dikepung zombie | 2 Zombie Woman, 1 Zombie Man (penjaga) | – | NPC memberi **fuse** (GDD 5.3) |
| CP5 | 246 | Checkpoint sesudah zona NPC | | | Fuse aman setelah titik ini |
| F6 Panel fuse | 247–275 | Generator → kabel → panel (pasang fuse dengan E) → pintu keluar pabrik terbuka. Peti persediaan sebelum pintu | – | Peti persediaan | Akhir area: melewati pintu keluar menghentikan timer dan menampilkan Area Result |

**Jumlah musuh jalur utama:** 2 + 2 + 3 + 2 + 3 = 12 (GDD 9.3): 5 Zombie Woman, 2 Zombie Man, 3 Soldier cepat, 2 Soldier dasar. **Peti biasa:** 5 (GDD 9.3): F1, F2 (2), F3, F4.

**Prototipe (Tahap 7b):** scene `Level2_Factory`, lantai y 0, atap y 12, tembok x −1 dan 279. Lubang F1 x 34–39 (1 platform bergerak), lubang F4 x 158–167 (2 platform bergerak). Turret F3 di x 141 di atas dudukan 1 tile, penghalang setinggi 2 tile di x 125 dan 133. NPC di atas mesin press x 226–228 (tinggi 2). Generator x 252, panel fuse x 266, gerbang keluar x 274,6. Hidden Armory di x 298–341 (atap y 16): platform y 3 dan y 6, platform naik x 320–323 (y 6 → 10), catwalk y 10, ruang peti x 333–339 (y 13) dengan turret di dinding bawahnya.

### 2.3 Secret Mission – Ruang Pompa B1 (revisi 13 Desember 2026)

Menggantikan Hidden Armory (ruang tile 102 tile). Dibangun `AgentScripts/BuildRuangRahasia.cs`. Semua letak **usulan**.

* **Pintu masuk:** pintu besi geser di kolong catwalk I dekat generator (koridor x 1700 px), di zona NPC F5 (antara CP4 dan CP5). Kotak sekring rusak yang memercik merah di sampingnya menjadi tanda. Butuh **sekring**.
* **Sekring:** di atas pipa hijau besar F (x 1346 px), lewat rute atas kontainer D → konveyor E → perancah G2 (tangga). Ada sebelum CP3, jadi tidak perlu kembali melewati checkpoint.
* **Ruang (960 × 540 px, skala 1x, x 200 tile):** landasan masuk kiri atas → tangga besi miring → catwalk M → tangga L1 ke lantai kiri bawah; platform gantung H1 di atas kolam limbah; rumah pompa dengan tangga L2; pipa T dan catwalk U di kanan atas.
* **Misi:** tutup katup 1 (lantai kiri bawah), katup 2 (atas rumah pompa), dan katup 3 (catwalk U). Panel lampu di samping pintu menunjukkan jumlah katup yang sudah tertutup. Setelah ketiganya tertutup, 3 semburan uap berhenti dan peti terbuka.
* **Rintangan:** kolam limbah beracun (lubang), 3 semburan uap (gas berselang, Tabel Data 8).
* **Musuh:** Soldier dasar di lantai kiri bawah (x 200 px) dan Soldier cepat di lantai kanan bawah (x 880 px).
* **Hadiah:** peti Secret Mission (landasan masuk, x 180 px) berisi **Amunisi Listrik**.
* **Keluar:** pintu tangga B1 di kiri atas → kembali ke depan pintu (koridor x 1726 px), lalu CP5.

**Art:** belum ada aset pabrik. Prototipe memakai tile pixel buatan sendiri (baja berkarat, panel, pipa) sesuai warna GDD 7.3 sampai aset final tersedia **(usulan)**.

## 3. Level 3 – Contaminated Zone (rancangan usulan, Tahap 7c, 9 Desember 2026)

Ringkasan isi area ada di GDD 9.3. Semua penempatan di bawah berstatus **usulan**.

**Fokus belajar:** Wild Zombie yang menerjang dan mengamuk, Soldier granat (lemparan melengkung mengenai pemain di ketinggian lain), gas beracun (kabut diam dan semburan berselang), dan puzzle katup gas.

### 3.1 Peta Segmen

```
[C0 Tepi hutan] → [C1 Hutan mutasi] → CP1 → [C2 Rawa gas] → CP2 → [C3 Gerbang lab + pintu CORE Laboratory]
→ CP3 → [C4 Ujian gabungan] → CP4 → [C5 Penyelamatan NPC] → CP5 → [C6 Ruang katup (keycard), lorong keluar]
                     ↓ (opsional)
            [Secret Mission: CORE Laboratory] → kembali ke pintu → CP3
```

### 3.2 Rincian Segmen

| Segmen | x | Isi | Musuh | Peti | Tujuan desain |
| --- | --- | --- | --- | --- | --- |
| C0 Tepi hutan | 0–20 | Datar dan aman | – | – | Jeda setelah Area Result |
| C1 Hutan mutasi | 20–65 | 2 kabut gas diam, lubang 2 tile | 2 Wild Zombie, 1 Zombie Woman | 1 peti biasa | Mengenalkan gas dan Wild Zombie |
| CP1 | 65 | | | | |
| C2 Rawa gas | 66–115 | 3 semburan gas berselang di tanah, catwalk y 2 di atasnya, lalu anak tangga y 2 ke langkan Soldier granat (y 4) yang harus dipanjat | 1 Soldier granat di langkan tinggi, 1 Zombie Man, 1 Zombie Woman | 1 peti biasa di catwalk | Mengenalkan Soldier granat: berlindung di ketinggian tidak cukup |
| CP2 | 115 | | | | |
| C3 Gerbang lab | 116–160 | Duri dan listrik berselang (rintangan sebelumnya). Petunjuk Secret Mission: lampu hijau dan kabel ke pintu lab (x 155) | 2 Soldier cepat, 1 Wild Zombie | 1 peti biasa | Mengulang rintangan lama dengan musuh baru |
| CP3 | 160 | Checkpoint wajib setelah pintu Secret Mission | | | Amunisi CORE aman setelah titik ini |
| C4 Ujian gabungan | 161–215 | Lubang lebar dengan platform bergerak, kabut gas, pintu bantuan Soldier | 1 Soldier granat + 1 Soldier cepat (satu kelompok), 1 Zombie Woman | 1 peti biasa tersembunyi | Menguji semua yang sudah dipelajari |
| CP4 | 215 | | | | |
| C5 Penyelamatan NPC | 216–250 | NPC terjebak di atas meja lab yang tinggi | 1 Wild Zombie, 1 Zombie Woman, 1 Zombie Man (penjaga) | 1 peti biasa | NPC memberi **keycard** ruang katup |
| CP5 | 251 | | | | Keycard aman setelah titik ini |
| C6 Ruang katup | 252–290 | Pintu ruang katup dibuka keycard. 2 katup mematikan 2 semburan gas di lorong keluar; gerbang keluar terbuka setelah kedua katup diputar. Peti persediaan sebelum gerbang | – | Peti persediaan | Puzzle katup gas (GDD 5.3) |

**Jumlah musuh jalur utama:** 3 + 3 + 3 + 3 + 3 = 15 (GDD 9.3): 4 Wild Zombie, 4 Zombie Woman, 2 Zombie Man, 3 Soldier cepat, 2 Soldier granat (Tabel Data 6). **Peti biasa:** 5.

### 3.3 Secret Mission – Lab Rahasia Proyek-07 (revisi 13 Desember 2026)

Menggantikan CORE Laboratory (ruang tile 152 tile). Dibangun `AgentScripts/BuildRuangRahasia.cs`. Semua letak **usulan**.

* **Pintu masuk:** loker 07 di bawah mezzanine (x 2562 px, lantai bawah). Pembaca kartu yang berkedip merah dan cahaya hijau dari ventilasi loker menjadi tanda. Butuh **kartu ID Proyek-07**.
* **Kartu ID:** di papan scaffold paling atas (x 1280 px), lewat tangga scaffold. Ada sebelum CP2.
* **Ruang (960 × 540 px, x 200 tile):** lantai kiri (meja lab, catwalk A + tangga A), kolam cairan beracun 128 px di tengah dengan platform gantung C dan D, catwalk B + tangga B, lantai kanan dan panggung terminal.
* **Misi:** ambil serum penawar di lemari serum (catwalk B, di balik pagar listrik) dan unduh data Proyek-07 di terminal (panggung kanan). Setelah keduanya, peti terbuka.
* **Rintangan:** kolam cairan beracun (lubang), tetesan racun (gas berselang) di atas catwalk A, pagar listrik berselang di catwalk B (Tabel Data 8).
* **Musuh:** 2 Wild Zombie (lantai kanan x 640 px dan lantai kiri x 360 px).
* **Hadiah:** peti Secret Mission (lantai kanan, x 776 px) berisi **Amunisi CORE**.
* **Keluar:** pintu KELUAR di kiri → kembali ke depan loker (x 2600 px). Checkpoint berikutnya adalah CP5 di mezzanine, setelah zona NPC (tidak ada checkpoint tepat setelah loker karena batas satu arah akan memotong jalan ke tangga besi).

**Art:** prototipe memakai tile dan latar pixel buatan sendiri dengan warna GDD 7.3 (hijau toksik, ungu mutasi) **(usulan)**.

### 3.4 Boss Level 3 – SUBJECT-07 (17 Desember 2026)

Dipasang di ruang boss Lab (960 × 540 px, 10 unit di kanan level), dimasuki lewat pintu LAB di mezzanine. Dibangun `AgentScripts/PasangBossBaru.cs`; sprite dan serangannya sejak 24 Desember 2026 dari `AgentScripts/PasangBossKhusus.cs`.

* **Letak:** boss di x 480 px (saran paket map), menghadap pintu masuk. Pemicu pertarungan mulai x 192 px (4 tile dari checkpoint ruang boss), seperti ruang boss mall Level 1. Checkpoint ruang boss di x 112 px; zona kamera membatasi kamera di ruang itu setelah respawn.
* **Pintu keluar area:** pintu EXIT kanan ruang (x 896 px), terkunci sampai SUBJECT-07 kalah, lalu Area Result.
* **Serangan per fase** (pola Satpam Mutan, angka Tabel Data 7):

| Fase | Serangan |
| --- | --- |
| 1 | Tusukan suntikan (pemain dekat), terjang sampai menabrak dinding lalu terdiam (titik lemah ×1,5), hantam tanah + 2 gelombang yang bisa dilompati. Berjalan mendekati pemain di sela serangan |
| 2 | Ditambah cairan yang disemprotkan dari suntikan (melengkung ke posisi pemain) dan tiga serangan khusus: **Lengan Raksasa**, **Bom Kimia**, dan **Tinju Roket** (24 Desember 2026, menggantikan Ledakan Belenggu Psikis) |
| 3 | Rage Mode: damage ×1,2, hantam dua kali, semprotan tiga cairan |

* **Tempat aman dari Tinju Roket:** dua platform gantung (5 tile dari lantai). Lift samping tidak aman. Bom Kimia tetap menjangkau platform gantung, dan genangannya tertinggal di sana.

* **Titik lemah:** saat terdiam setelah terjang (GDD 5.2).
* **Bar HP boss:** "SUBJECT-07" di atas tengah layar selama pertarungan.

## 4. Final Area – The CORE Facility (rancangan usulan, Tahap 7d, 9 Desember 2026)

Ringkasan isi area ada di GDD 9.3. Core Sentinel dihapus (revisi GDD 9 Desember 2026). Tidak ada Secret Mission dan tidak ada NPC: fuse dan keycard ditemukan tergeletak di level (GDD 4.3: key item "ditemukan di level"). Semua penempatan berstatus **usulan**.

### 4.1 Peta Segmen

```
[K0 Gerbang fasilitas] → [K1 Duri dan lubang] → CP1 → [K2 Listrik, turret, fuse] → CP2 → [K3 Gas, keycard]
→ CP3 → [K4 Kunci reaktor: panel fuse → pintu keycard → 2 katup] → CP4 → [K5 Lorong terakhir, peti persediaan] → [Arena boss final]
```

### 4.2 Rincian Segmen

| Segmen | x | Isi | Musuh | Peti | Tujuan desain |
| --- | --- | --- | --- | --- | --- |
| K0 Gerbang fasilitas | 0–20 | Datar dan aman, cahaya biru-cyan CORE | – | – | Jeda setelah Area Result |
| K1 Duri dan lubang | 20–70 | Duri, lubang dengan platform bergerak | 2 Zombie Man, 1 Zombie Woman | 1 peti biasa | Mengulang rintangan Ruined City |
| CP1 | 70 | | | | |
| K2 Listrik dan turret | 71–125 | Genangan listrik dimatikan tuas, turret, catwalk. **Fuse** tergeletak di ujung catwalk | 2 Soldier cepat, 1 Soldier dasar | 1 peti biasa | Mengulang rintangan Abandoned Factory dan mendapatkan fuse |
| CP2 | 125 | | | | |
| K3 Gas | 126–180 | Kabut dan semburan gas, langkan tinggi. **Keycard** tergeletak di langkan tersembunyi | 2 Wild Zombie, 1 Zombie Woman, 1 Soldier granat | 1 peti biasa | Mengulang rintangan Contaminated Zone dan mendapatkan keycard |
| CP3 | 180 | | | | |
| K4 Kunci reaktor | 181–235 | Tiga pintu berurutan: panel fuse, pintu keycard, lalu ruang 2 katup yang membuka pintu ketiga. Pintu bantuan Soldier | 1 Wild Zombie, 1 Zombie Woman, 1 Soldier cepat + 1 Soldier dasar (satu kelompok) | 1 peti biasa | Gabungan ketiga puzzle (GDD 5.3) |
| CP4 | 235 | | | | |
| K5 Lorong terakhir | 236–280 | Duri jatuh, listrik berselang. Peti persediaan sebelum arena (GDD 4.3) | 1 Wild Zombie, 1 Zombie Woman, 1 Zombie Man, 1 Soldier granat | 1 peti biasa, peti persediaan | Ujian terakhir sebelum boss |
| Arena boss final | 281–322 | 40 tile, datar, tanpa lubang, 2 mesin penghalang setinggi 2 tile yang bisa dinaiki, untuk berlindung dari Charge (GDD 9.5). Checkpoint tepat sebelum arena | The Commander (menyusul) | – | Pertarungan boss final |

**Jumlah musuh jalur utama:** 3 + 3 + 4 + 4 + 4 = 18 (GDD C.4): 4 Wild Zombie, 4 Zombie Woman, 3 Zombie Man, 3 Soldier cepat, 2 Soldier dasar, 2 Soldier granat. **Peti biasa:** 5.

### 4.3 Boss Final – The Commander (nama sementara)

Sprite, ukuran, dan daftar serangannya menunggu sprite boss final dipilih **(keputusan terbuka, GDD 5.2)**. Usulan pola serangan dari GDD 5.2 (tembakan horizontal, Charge, lontaran melengkung dengan tanda di tanah, panggil bantuan, Core Overload di fase 3) dirinci setelah sprite ada. Prototipe Tahap 7d menyiapkan arena saja; tanpa boss, permainan belum bisa ditamatkan.

---

Keputusan terbuka yang berkaitan dengan level dicatat di satu tempat, yaitu PRD bagian 11 (Keputusan Terbuka).
