# TABEL DATA – LAST RESISTANCE

**Dokumen pendukung GDD · Kelompok 6**

**Acuan GDD:** A.4 Rules, A.5 Resources, C.4 Penyetelan Sistem, Design Document 4.1 Player Definitions, 4.2 Player Properties, 4.3 Player Rewards, 5 Musuh, Boss, dan Rintangan, dan 9.1 Metrik Gerak dan Ukuran Level.

**Status:** Semua angka di dokumen ini adalah **nilai awal** untuk playtest dan belum dikunci. Angka yang sudah ada di GDD tidak diulang di sini, misalnya HP karakter, nyawa, medkit (50 HP, 3 detik), kebal setelah terkena serangan, batas tumpukan storage, peluang peti dan drop, rumus C.4, pengali HP musuh, pemicu kemampuan tersembunyi, dan metrik lompat. Jika yang berubah hanya angka, ubah di dokumen ini. Jika yang berubah adalah aturan, ubah GDD lebih dulu.

**Satuan:** jarak dalam tile (1 tile = 32 px pada resolusi dasar = 1 unit di Unity), waktu dalam detik, dan kecepatan dalam tile per detik. Damage hasil pengali (modifier karakter atau rarity) dibulatkan ke bilangan bulat terdekat.

---

## 1. Pemain (GDD 4.1, 4.2)

| Data | Nilai awal | Catatan |
| --- | --- | --- |
| Kecepatan gerak | 5,5 tile/detik | Sama untuk Rex dan Kai |
| Kecepatan gerak saat memakai medkit | 2,75 tile/detik | 50% dari kecepatan normal |
| Waktu dari diam sampai kecepatan penuh | 0,08 detik **(usulan, 25 Desember 2026)** | Di tanah. Sebelumnya langsung penuh, jadi gerak terasa tersentak. Jarak lompat 4 tile tidak berubah selama ada ancang-ancang ±0,25 tile |
| Waktu dari kecepatan penuh sampai berhenti | 0,06 detik **(usulan, 25 Desember 2026)** | Di tanah, juga saat berbalik arah |
| Waktu mengubah kecepatan di udara | 0,12 detik **(usulan, 25 Desember 2026)** | Dari diam sampai penuh atau sebaliknya |
| Kecepatan memanjat tangga | 3 tile/detik **(usulan, 13 Desember 2026)** | Naik dan turun sama (GDD 4.1 Memanjat tangga). Sekitar 55% kecepatan gerak |
| Jangkauan meraih tangga | 0,3 tile **(usulan)** | Jarak tengah badan dari tepi tangga yang masih bisa dipanjat dengan W/S |
| Jangkauan naik tangga miring | 1 tile **(usulan, 14 Desember 2026)** | Jarak dari kaki atau ujung atas tangga miring yang masih bisa mulai naik dengan W atau turun dengan S. Di tangga, kecepatan sepanjang tangga = kecepatan gerak biasa |
| Tinggi anak tangga miring yang masih bisa dinaiki dari lantai | 1 tile **(usulan, 25 Desember 2026)** | Pemain yang menekan W sedikit di dalam tangga diangkat halus 9 tile/detik (paling lama ±0,1 detik). Bagian tangga di bawah tinggi ini tidak menangkap pemain yang jatuh, jadi lantai di depan kaki tangga tetap bebas dilewati |
| Kecepatan bergeser ke tengah tangga atau ke pijakan | 6 tile/detik **(usulan, 25 Desember 2026)** | Saat mulai memanjat dan saat melangkah ke pijakan di puncak |
| Jarak kaki ke pijakan samping yang masih bisa dituju dengan A/D saat memanjat | 0,4 tile **(usulan, 25 Desember 2026)** | Rex naik atau turun sebentar sampai sejajar, lalu melangkah |
| Lebar badan saat memanjat | 0,6 tile **(usulan, 14 Desember 2026)** | Badan normal 0,9 tile. Tangga ruang rahasia Kota menembus lubang lantai selebar 1 tile; dengan badan penuh, kepala Rex tersangkut di sudut pelat. Lebar normal kembali saat turun dari tangga |
| Jarak terdorong saat terkena serangan | 1 tile | |
| Jarak interaksi (E) | 1 tile | Penanda "[E]" muncul dalam jarak ini |
| Lama dorongan saat terkena serangan | 0,15 detik | Disetujui tim 26 November 2026. Selama itu input gerak dikunci; jarak dorongan tetap 1 tile |
| Interval kedip selama kebal | 0,1 detik | Disetujui tim 26 November 2026 |
| Lama animasi mati sebelum respawn atau Game Over | 1,4 detik **(usulan)** | 7 frame × 0,2 detik. Timer area tetap berjalan (GDD A.8). Jatuh ke lubang tetap langsung kehilangan nyawa |
| Lama animasi bangun saat respawn | 0,6 detik **(usulan)** | Gerak, serangan, dan tembakan dikunci selama animasi |
| Lama jongkok saat mulai memakai medkit | 0,6 detik **(usulan)** | Termasuk dalam 3 detik pemakaian medkit (GDD A.4). Gerak dikunci, lalu berdiri dan berjalan dengan kecepatan medkit sampai selesai |
| Tinggi lompat minimum (Spasi ditekan sebentar) | 1 tile | Disetujui tim 26 November 2026. Tinggi maksimal 3 tile ada di GDD 9.1 |
| Gravitasi dan kecepatan awal lompat | Dihitung, bukan angka baru | Dari GDD 9.1 (tinggi 3 tile, celah 4 tile) dan kecepatan gerak 5,5 tile/detik, dengan lengkung lompat simetris: waktu ke puncak = 4 ÷ (2 × 5,5) ≈ 0,364 detik, gravitasi = 2 × 3 ÷ 0,364² ≈ 45,4 tile/detik², kecepatan awal ≈ 16,5 tile/detik (di Unity sedikit dikoreksi untuk langkah fisika 0,02 detik). Jika tinggi lompat, celah, atau kecepatan gerak diubah, angka ini ikut berubah |

## 2. Melee (GDD 4.1)

| Data | Nilai awal | Catatan |
| --- | --- | --- |
| Damage | 12 | Rex 16 (+30%, dibulatkan dari 15,6) |
| Jangkauan | 1,5 tile di depan karakter | |

Pukulan popor dan tinju (Rex) serta ayunan popor (Kai) memakai angka yang sama (revisi GDD 9 Desember 2026). Perbedaannya hanya tampilan dan modifier Rex.

## 3. Senjata Tembak (GDD 4.1)

Revisi GDD 9 Desember 2026: senjata tetap per karakter, semua tembakan lurus horizontal. Pistol dan ketiga Unique Weapon dihapus.

| Senjata | Damage per tembakan | Jeda tembak | Magazine | Reload | Jangkauan | Kecepatan peluru | Cara tembak |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Shotgun (Common, tidak dipakai sejak 13 Desember 2026) | 6 butir × 5 (total 30) | 0,7 detik | 6 | 3,5 detik | 6 tile | 22 tile/detik | Sebaran 30° di sekitar garis mendatar, satu tembakan per klik |
| **Rifle Rex (Common)** (revisi 13 Desember 2026) | 8 | 0,12 detik | 30 | 3 detik | 16 tile | 28 tile/detik | Otomatis selama klik ditahan |

Revisi 13 Desember 2026: Rex memakai rifle (angka rifle di atas, tanpa modifier Kai karena Kai dihapus). Tembakan mengikuti 5 arah bidik (GDD A.4).

**Tingkat senjata** (dikalikan ke angka Common, naik 1 tingkat per kit upgrade):

| Tingkat | Damage | Magazine | Jeda tembak | Jangkauan |
| --- | --- | --- | --- | --- |
| Common | ×1 | ×1 | ×1 | ×1 |
| Uncommon | ×1,15 | ×1,25 | ×1 | ×1 |
| Rare | ×1,3 | ×1,5 | ×0,85 | ×1,1 |

Magazine hasil pengali dibulatkan ke atas.

**Amunisi khusus** (GDD 4.1, disetujui 9 Desember 2026). Damage mengikuti senjata dan tingkatnya. Di rifle, efek dibatasi waktu agar tidak terlalu kuat karena rifle menembak setiap 0,12 detik:

| Amunisi | Shotgun (tidak dipakai) | Rifle Rex (13 Desember 2026) |
| --- | --- | --- |
| Kejut | Terdorong 3 tile dan berhenti menyerang 0,6 detik, sekali per tembakan untuk setiap musuh, berapa pun butir yang kena | Terdorong 1 tile dan berhenti menyerang 0,6 detik, paling sering sekali per 0,6 detik untuk musuh yang sama |
| Listrik | Petir ke paling banyak 2 musuh lain dalam 3 tile dari musuh yang terkena, 15 damage, sekali per tembakan | Sama, tetapi paling sering sekali per 0,6 detik |
| CORE | Setiap butir menembus semua musuh biasa sampai batas jangkauan (6 tile) | Peluru menembus semua musuh biasa sampai batas jangkauan |

Turret yang terkena Amunisi Listrik mati 3 detik. Boss menghentikan peluru Amunisi CORE, tidak terdorong, dan tidak terhenti. Lama gerak terdorong Amunisi Kejut: 0,15 detik **(usulan)**.

## 4. Amunisi dan Granat (GDD 4.1, 4.3)

| Data | Nilai awal | Catatan |
| --- | --- | --- |
| Bekal awal di Ruined City | Magazine penuh + 1 magazine cadangan di storage: Rex 30 + 30 (rifle, revisi 13 Desember 2026; sebelumnya shotgun 6 + 6) | GDD 4.1 |
| Isi 1 pickup amunisi | 1 magazine senjata karakter (tingkat saat ini): shotgun 6, rifle 30 | Berlaku untuk peti biasa, drop Soldier, dan peti persediaan |
| Amunisi khusus dari peti Secret Mission | Rex **60 peluru (2 magazine rifle)** (revisi 13 Desember 2026; sebelumnya 18 peluru shotgun) | Angka rifle disetujui 9 Desember 2026. Magazine slot 2 langsung terisi penuh, sisanya masuk storage. Total damage maksimal Common: 480 |
| Damage granat | 50 | Sama di seluruh radius ledakan |
| Radius ledakan granat | 2 tile | |
| Waktu meledak | Saat mengenai musuh, atau 1 detik setelah dilempar | |
| Jarak lempar granat | Sampai posisi kursor, paling jauh 8 tile | |
| Jeda antar lemparan | 0,5 detik | |
| Granat melukai pemain | Tidak **(usulan)** | |
| Jeda dari tombol Q sampai granat lepas | 0,12 detik **(usulan)** | Ayunan lengan animasi lempar |
| Lama terbang granat ke posisi kursor | 0,4 detik (dekat) sampai 0,9 detik (8 tile) **(usulan)** | Sebelum sumbu 1 detik habis |
| Gravitasi granat | 30 tile/detik² **(usulan)** | Granat memantul pelan di tanah |

## 5. Isi Peti dan Drop Soldier (GDD 4.3)

Peluang utama (4%, 30%, dan 25%) ada di GDD 4.3. Tabel ini merinci hasil undiannya (revisi 9 Desember 2026: senjata diganti kit upgrade).

| Sumber | Urutan undian |
| --- | --- |
| Peti biasa | Peluang kit upgrade (GDD) diundi lebih dulu. Jika senjata sudah Rare, diganti amunisi. Jika bukan kit upgrade → 1 item: amunisi 60%, medkit 20%, granat 20% |
| Soldier | Peluang item (GDD): amunisi 60%, granat 20%, medkit 20%. Paling banyak 1 drop. Tidak ada senjata maupun kit upgrade |
| Peti persediaan di dekat pintu keluar | 1 medkit dan 2 amunisi (GDD) sesuai senjata karakter, ditambah peluang kit upgrade (GDD) jika senjata belum Rare |
| Peti persediaan sebelum arena boss final | 1 medkit dan 2 amunisi |

## 6. Musuh (GDD 5.1)

HP musuh mengikuti rumus C.4 dan pengali di GDD 5.1. Damage serangan sama dengan damage sentuhan area (C.4), kecuali disebut lain.

**Revisi 13 Desember 2026 malam:** hanya Zombie Man dan Soldier dasar yang dipakai. Angka Zombie Woman, Wild Zombie, Soldier cepat, dan Soldier granat tetap disimpan (aset data tidak dihapus) agar mudah dipakai lagi.

| Musuh | Kecepatan gerak | Mulai bereaksi | Serangan | Tanda sebelum menyerang | Jeda antar serangan |
| --- | --- | --- | --- | --- | --- |
Revisi 9 Desember 2026: Mutant, Robot, dan Monster dihapus. Angka zombie diturunkan dari angka musuh lama (disetujui 9 Desember 2026).

| Musuh | Pengali HP (GDD 5.1) | HP L1 / L2 / L3 / Final | Kecepatan gerak | Mulai bereaksi | Serangan | Tanda sebelum menyerang | Jeda antar serangan |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Zombie Man | **×0,32** (revisi 14 Desember 2026, permintaan tim: mati dengan 2 peluru rifle Common; sebelumnya ×1,5) | **10 / 13 / 16** / 19 (sebelumnya 45 / 60 / 75 / 90) | **3 tile/detik** (revisi 13 Desember 2026, permintaan tim: lebih cepat agar lebih sulit; sebelumnya 2) | Pemain terlihat dalam 8 tile | Menerjang 2 tile, cakaran kena dalam 1,5 tile | 0,4 detik | 1,2 detik |
| Zombie Woman | ×1 | – / 40 / 50 / 60 | **4,5 tile/detik** (revisi 13 Desember 2026; sebelumnya 4) | Pemain terlihat dalam 8 tile | Sama seperti Zombie Man | 0,4 detik | 1,2 detik |
| Wild Zombie | ×2 | – / – / 100 / 120 | Merangkak **3,25 tile/detik** (revisi 13 Desember 2026; sebelumnya 2,5) | Pemain terlihat dalam 8 tile | Menerjang 4 tile | 0,5 detik | 1,5 detik |
| Wild Zombie mengamuk | — | — | **4,5 tile/detik** (revisi 13 Desember 2026; sebelumnya 3,75) | — | Sama seperti Wild Zombie | 0,3 detik | 0,8 detik |
| Soldier dasar | ×1 | 30 / 40 / 50 / 60 | 2 tile/detik saat patroli | Pemain terlihat dalam 12 tile | Rentetan **3 peluru** berjarak 0,08 detik (revisi 13 Desember 2026, **usulan**), 6 tile/detik, damage per peluru = damage sentuhan area | 0,4 detik | **1,6 detik** (sebelumnya 2) |
| Soldier cepat | ×1 | – / 40 / 50 / 60 | 2 tile/detik saat patroli | Pemain terlihat dalam 12 tile | Rentetan **3 peluru** berjarak 0,08 detik, 9 tile/detik | 0,4 detik | **1 detik** (sebelumnya 1,2) |

**Soldier granat** (mulai Contaminated Zone, 2 di L3 dan 3 di Final; pengali HP ×1; disetujui 9 Desember 2026):

| Data | Nilai awal | Asal angka |
| --- | --- | --- |
| Damage ledakan | 1,5 × damage sentuhan area (L3 26, Final 30) | Serangan khusus Monster lama |
| Radius ledakan | 2 tile | Granat pemain |
| Jarak lempar | Paling jauh 8 tile (mulai bereaksi dalam 8 tile) | Granat pemain |
| Lama terbang dan gravitasi | 0,4–0,9 detik, 30 tile/detik² | Granat pemain |
| Tanda (tarik pin) | 0,6 detik | Lebih lama dari tanda tembak Soldier |
| Jeda antar lemparan | 3 detik | Usulan baru |
| Tanda jatuh di tanah | Tampil selama granat terbang | GDD 5.1 |

| Data kemampuan tersembunyi | Nilai awal |
| --- | --- |
| Lama Soldier memegang radio sebelum bantuan datang | 1,5 detik |
| Soldier bantuan di layar pada saat yang sama | Paling banyak 3 |

**Soldier di prototipe (usulan, revisi 28 November 2026, GDD 5.1):**

| Data | Nilai awal |
| --- | --- |
| Jangkauan peluru Soldier | 14 tile |
| Sudut bidik terbesar dari arah hadap (atas/bawah) | 0° (revisi 9 Desember 2026: tembakan hanya horizontal, sebelumnya 35°) |
| Jarak patroli dari posisi awal | 2 tile ke kiri dan kanan |
| Berhenti di ujung patroli | 1 detik |
| Tetap siaga setelah pemain hilang dari pandangan | 1,5 detik |
| Jeda antar Soldier bantuan yang keluar dari pintu | 1,2 detik |
| Jarak pintu bantuan di depan pemain | 3–16 tile |
| Tanpa pintu bantuan (revisi 14 Desember 2026): Soldier bantuan muncul di luar tepi kanan layar sejauh | 1 tile (**usulan**), lalu berjalan masuk; tetap paling jauh 16 tile dari pemain |
| Lama Soldier bantuan keluar dari kegelapan pintu | 0,6 detik |
| Mayat Soldier bantuan memudar setelah | 2 detik |
| Damage peluru Soldier | Damage sentuhan area (Ruined City 11, diterima Rex 9) |

## 7. Boss (GDD 5.2)

**Revisi playtest 29 November 2026 (permintaan tim):** boss lebih tebal, jeda antar serangan lebih singkat, dan damage lebih sakit. Angka awal ditulis dalam kurung. Kecepatan jalan Brute di sela serangan 2 tile/detik (usulan, awal 1,5).

**Berlaku untuk semua boss:**

| Data | Fase 1 | Fase 2 | Fase 3 |
| --- | --- | --- | --- |
| Lama tanda sebelum menyerang | 0,65 detik (awal 0,8) | 0,6 detik (awal 0,8) | 0,45 detik (awal 0,6) |
| Jeda antar serangan | 1,2 detik (awal 2) | 0,9 detik (awal 1,5) | 0,6 detik (awal 1) |

| Data | Nilai awal |
| --- | --- |
| Lama boss terdiam setelah Charge menabrak penghalang atau dinding | 2 detik |
| Lama Core Sentinel terdiam setelah shield-nya dibatalkan | 2 detik |
| Damage ke titik lemah saat boss terdiam | ×1,5 |
| Lama animasi pindah fase (boss kebal) | 1 detik |

**The Mutated Brute** (dihapus revisi 9 Desember 2026, angka disimpan sebagai acuan untuk boss final; HP 480; rumus C.4 memberi 320, dinaikkan ×1,5 agar boss lebih tebal):

| Serangan | Damage | Data lain |
| --- | --- | --- |
| Charge Attack | 26 (awal 20) | Kecepatan 9 tile/detik, lebih cepat dari pemain. Berhenti saat menabrak penghalang atau dinding, lalu terdiam 2 detik |
| Ground Slam | 23 (awal 18) dalam radius 3 tile | Mengirim gelombang setinggi 1 tile ke kiri dan kanan dengan kecepatan 7 tile/detik. Gelombang memberi 15 damage (awal 12) dan bisa dilompati |
| Grab & Throw | 32 (awal 25) | Mencengkeram pemain dalam jarak 2 tile di depan Brute, lalu melemparnya sejauh 4 tile |
| Rage Mode (fase 3) | Semua damage ×1,2 | Tanda serangan memakai angka fase 3 di atas |

**Boss area (Satpam Mutan, Sang Jagal, SUBJECT-07):** angka dasarnya dari Brute di atas (HP 480, Charge, Ground Slam, Grab & Throw sebagai cakar, Rage Mode, jalan 2 tile/detik). Angka tambahan yang belum ada di tabel ini (bola spora, cambuk rantai, hujan asam, dan lain-lain) tercatat sebagai usulan di aset data boss (`Assets/_Project/Data/Boss_*.asset`).

**Serangan khusus boss area (revisi 24 Desember 2026):** tiga per boss (awal satu per boss, 17 Desember 2026). Damage memakai angka Brute di atas dan gas beracun di bagian 8. Angka bertanda (u) adalah **usulan** untuk playtest; sebagian diambil dari panduan paket sprite. Syarat jarak dihitung dari tengah tubuh boss, jangkauan dari tepi tubuhnya. Asetnya `Assets/_Project/Data/Boss_Khusus_*.asset`.

| Serangan khusus | Damage | Dipakai jika | Data lain |
| --- | --- | --- | --- |
| **Satpam Mutan:** Home Run Batu | 23, batu atau pecahannya | Rex sejauh 4 tile (u) atau lebih | Batu terbang 0,6 detik (u) dengan gravitasi 10 tile/detik² (u) ke posisi Rex saat batu dipukul. Pecahan selebar 3 dan setinggi 1,5 tile (u) |
| Cakar Bawah Tanah | 23, hunjaman lalu cakar raksasa | Kaki Rex paling tinggi 3 tile dari lantai (u) | Hunjaman menjangkau 2 tile seperti cakar biasa. Gundukan mengejar 7 tile/detik (kecepatan gelombang) paling lama 2 detik (u). Lantai retak 0,5 detik (u) sebelum cakar melukai |
| Peluit Anjing | 23 | Kaki Rex paling tinggi 1,2 tile dari lantai (u) | Anjing berlari 9,7 tile/detik (u) dan menerkam satu kali saat Rex 2,6 tile di depannya (u), lalu keluar layar |
| **Sang Jagal:** Golok Membara | 23, tebasan atau hantaman; gelombang api 15 | Rex di lantai, paling jauh 8 tile (u) | Golok menjangkau 2 tile seperti tebasan biasa. Gelombang api 7 tile/detik, setinggi 1,5 tile (u) |
| Laso Kait | 32 (Grab & Throw) | Rex di lantai, 4 tile (u) sampai 8,45 tile, tanpa dinding di antaranya | Kait menancap 7,75 tile di depan boss (dari gambar), lalu menyapu lantai setinggi 1 tile (u). Rex yang kena diseret sampai 2,6 tile di depan boss |
| Seret Golok | 23, sapuan atau tebasan; gelombang tanah 15 | Rex di lantai, sejauh 5 tile (u) atau lebih | Lari 9 tile/detik (Charge) ke posisi Rex saat lari dimulai, menyapu 2,5 tile (u) sebelum titik itu, jangkauan 2,3 tile (u). Gelombang 7 tile/detik, setinggi 1 tile |
| **SUBJECT-07:** Lengan Raksasa | 23; gelombang 15 | Rex paling jauh 8 tile (u), kakinya paling tinggi 3 tile dari lantai (u) | Lengan menjangkau 3 tile (Ground Slam). Gelombang 7 tile/detik, setinggi 1 tile |
| Bom Kimia | 23, labu atau ledakan; genangan 4 HP setiap 0,5 detik | Rex sejauh 3 tile (u) atau lebih | Labu melayang 0,9 detik seperti bola biasa. Ledakan selebar 3 dan setinggi 2,2 tile (u). Genangan selebar 2,6 tile, mendidih 3 detik (u) |
| Tinju Roket | 26 (Charge) | Rex sejauh 5 tile (u) atau lebih, kakinya paling tinggi 3 tile dari lantai (u) | Melesat 11,9 tile/detik (u) ke posisi Rex saat tangki menyala, mendarat 2,5 tile (u) sebelum titik itu |
| Berlaku untuk semuanya | Fase 3: ×1,2 (Rage Mode) | Mulai fase 2, peluang 65% setiap giliran menyerang (u), tidak pernah dua kali berturut-turut | Lama tanda sama dengan serangan lain (tabel "Berlaku untuk semua boss") |

Angka serangan Iron Beast, The Mutant Guardian, Core Sentinel, dan The Commander diisi saat level itu dirinci.

## 8. Rintangan (GDD 5.3)

| Rintangan | Damage | Waktu dan jangkauan |
| --- | --- | --- |
| Duri | Damage sentuhan area | — |
| Duri jatuh | 1,5 × damage sentuhan area | Area pemicu mulai 2,5 tile sebelum reruntuhan sampai 1 tile sesudahnya (awal: selebar 2 tile). Lama tanda **acak 0,2–1,2 detik** dan kecepatan jatuh **acak 16–22 tile/detik** setiap kali terpicu (awal tetap 0,8 detik dan 12 tile/detik). Pemain yang terus berlari terkena sekitar 1 dari 3 kali (uji 24 kali: 8 kena) |
| Aliran listrik | Damage sentuhan area | Yang berselang: aktif 2 detik, mati 2 detik, tanda 0,5 detik |
| Gas beracun | 4 HP setiap 0,5 detik | Semburan berselang: aktif 2 detik, mati 3 detik, tanda 0,5 detik |
| Bahaya ruang rahasia (revisi 13 Desember 2026, usulan) | Mengikuti baris listrik atau gas di atas | Kabel memercik, genangan bersetrum, dan pagar listrik = aliran listrik. Semburan uap dan tetesan racun = gas beracun. Waktu nyala/mati dari baris di atas, bukan dari paket gambar (paket menyarankan periode 2,2–3 detik). Kolam limbah/cairan beracun = lubang |
| Turret | Damage sentuhan area per peluru | HP = HP dasar musuh area (C.4). Jangkauan 10 tile. 3 peluru per rentetan dengan jeda 0,2 detik antar peluru, lalu jeda 2 detik. Tanda lampu merah 0,5 detik. Peluru 10 tile/detik |
| Platform bergerak | — | 2 tile/detik, berhenti 1 detik di setiap ujung |

## 9. Cek Cepat

Hasil hitungan dari angka di atas untuk memeriksa rasa permainan saat playtest. Bagian ini bukan angka baru.

- **Soldier di Ruined City (HP 30):** kalah dengan 3 pukulan melee (Rex 2), 3 tembakan pistol (Kai 2), 4 tembakan rifle, atau 1 tembakan shotgun jika semua butir kena.
- **Mutant di Ruined City (HP 45, pengali ×1,5, usulan):** kalah dengan 4 pukulan melee (Rex 3) atau 4 tembakan pistol.
- **Mutant mengamuk:** dengan melee atau pistol, Mutant di Ruined City mengamuk setelah pukulan ketiga (sisa HP 9, batas 20% = 9), jadi pemain sempat melihat tandanya sebelum Mutant kalah. Rex (melee 16) mengalahkannya dengan pukulan ketiga sebelum sempat mengamuk.
- **The Mutated Brute (dihapus revisi 9 Desember 2026; HP 480 sejak revisi 29 November 2026, awal 320):** butuh sekitar 40 tembakan pistol, 16 tembakan shotgun yang semua butirnya kena, atau 11 tembakan Wasteland Shotgun.
- **Thunder Launcher di Abandoned Factory:** satu ledakan langsung mengalahkan Soldier (HP 40), sedangkan Mutant (HP 60) dan Robot (HP 60) butuh 2 tembakan, tetapi shield-nya langsung batal.
- **CORE Rifle di Contaminated Zone:** Soldier (HP 50) kalah dengan 2 tembakan, Mutant (HP 75) dengan 3 tembakan, dan Monster (HP 125) dengan 5 tembakan. Setiap tembakan mengenai semua musuh biasa dalam satu garis.
- **Pemain di Ruined City:** Kai (HP 90) kalah setelah 9 serangan Soldier, dan Rex (HP 150, damage diterima −15%) setelah 17.

## 10. Acuan dari Game Lain

Angka di dokumen ini disusun untuk Last Resistance, dengan acuan berikut sebagai titik awal.

| Angka di Last Resistance | Acuan | Sumber |
| --- | --- | --- |
| Kecepatan gerak 5,5 tile/detik | Super Mario Bros: kecepatan jalan maksimal 1,5 px/frame dan lari 2,5 px/frame (60 fps) dengan tile 16 px. Kecepatan jalan setara 90 px/detik atau sekitar 5,6 tile/detik. Yang dipakai kecepatan jalan, bukan lari, karena pemain sering menembak sambil bergerak | [TASVideos](https://tasvideos.org/Forum/Posts/468463), [speedrun.com](https://www.speedrun.com/smb1/guides/pbl9d) |
| Jeda melee 0,4 detik (GDD) | Hollow Knight: jeda serangan nail tanpa charm 0,41 detik | [Hollow Knight Wiki: Quick Slash](https://hollowknight.wiki/w/Quick_Slash) |
| Pistol dengan magazine 12 | Enter the Gungeon, Colt 1851: magazine 12, reload 1,5 detik, damage 6. Reload di Last Resistance sengaja lebih lama (2–4 detik, GDD A.4) agar terasa menegangkan | [Enter the Gungeon Wiki: Colt 1851](https://enterthegungeon.wiki.gg/wiki/Colt_1851) |
| Shotgun 6 butir dengan jeda 0,7 detik | Enter the Gungeon, Regular Shotgun: 6 butir × 4 damage, magazine 8, reload 1,8 detik, jeda tembak 0,6 | [Enter the Gungeon Wiki: Regular Shotgun](https://enterthegungeon.gamepedia.com/Regular_Shotgun) |
| Dorongan Wasteland Shotgun 3 tile | Metal Slug: musuh infanteri yang terkena Shotgun terlempar jauh | [Metal Slug Wiki: Shotgun](https://metalslug.fandom.com/wiki/File:MSX_Shotgun.ogg) |
| Brute terdiam 2 detik setelah menabrak | Hollow Knight: boss yang terkena stagger tidak berdaya selama beberapa detik, sehingga pemain sempat menyerang | [Hollow Knight Wiki: Combat](https://hollowknight.wiki/w/Combat_(Hollow_Knight)) |
| Serangan khusus Monster setiap 35% HP (GDD 5.1) | Monster Hunter: monster mengamuk setelah menerima jumlah damage tertentu (Rathalos: 550), dan batas status kembali ke nol setelah terpicu | [Monster Hunter Wiki](https://monsterhunterwiki.org/wiki/User:Zugzwang/Sandbox/LargeMonsterV4), [Fextralife: MH Rise Combat](https://monsterhunterrise.wiki.fextralife.com/Combat) |

Angka lain, seperti peluang 4%, 3 magazine, dan 3 item di peti persediaan, dipilih dari rentang yang sebelumnya tertulis di GDD.

## 11. Masuk Area (GDD 2 Game Design Definitions, usulan revisi 28 November 2026)

| Data | Nilai awal | Catatan |
| --- | --- | --- |
| Kabut tebal diam di awal | 0,4 detik | Layar tertutup penuh |
| Kabut menipis dan tersibak ke samping | 1,6 detik | Karakter terlihat dari dekat |
| Zoom out mulai | 1,3 detik setelah area dimuat | Setelah kabut hampir hilang |
| Lama zoom out | 2,2 detik | Dari 0,4× pandangan normal ke pandangan normal |
| HUD muncul | 0,5 detik | Setelah kendali aktif |
| Kabut singkat setelah Ulangi Area | 0,7 detik | Tanpa zoom out |

## 12. NPC Penyintas (GDD 5.4, revisi 9 Desember 2026, usulan)

NPC ikut bertarung melawan zombie penjaga dan bisa gugur. Semua angka **usulan** untuk playtest, disimpan di `Data/Npc_Survivor.asset`.

**Revisi 13 Desember 2026 malam:** NPC dihapus dulu dari Level 1–3 sampai sprite NPC baru dari tim siap. Angka di bawah disimpan untuk NPC baru.

| Data | Nilai | Catatan |
| --- | --- | --- |
| HP NPC | 200 | Sama di semua level |
| Damage cakaran zombie ke NPC | Sama dengan damage sentuhan area (GDD C.4) | 11 / 14 / 17 di Ruined City / Abandoned Factory / Contaminated Zone |
| Damage bat NPC | 5 per ayunan | Kecil, agar NPC tidak bisa menang sendirian |
| Jeda ayunan bat | 1,2 detik | — |
| Jangkauan bat | 1,6 tile dari tepi badan | — |
| Pertarungan dimulai | Pemain dalam 12 tile (horizontal) dari NPC | Sebelum itu zombie penjaga diam mengepung |
| Bonus NPC selamat | 1 medkit | Hanya jika NPC diselamatkan hidup-hidup (permintaan tim 9 Desember 2026). Tidak ada bonus jika NPC gugur |

Hasil uji (NPC melawan sendirian, pemain tidak menolong): Ruined City ±22 detik (4 Zombie Man), Abandoned Factory ±12 detik, Contaminated Zone ±11 detik. Setelah gugur, key item jatuh dan tetap bisa diambil.

## 13. Layar Pembuka dan Loading (GDD 6.14, revisi 23 Desember 2026, usulan)

Semua angka **usulan**, disimpan di `Data/SplashData.asset`.

| Data | Nilai awal | Catatan |
| --- | --- | --- |
| Layar muncul dari gelap | 0,6 detik | — |
| Bar 0 ke 100% paling cepat | 3 detik (sebelumnya 1,5) | Memberi waktu untuk adegan lari. Bar tidak pernah mendahului muatan sebenarnya; jika muatan lebih lama, bar ikut menunggu |
| Masuk Main Menu sendiri setelah bar penuh | 4 detik (sebelumnya 3) | Langsung masuk jika tombol atau klik ditekan |
| Layar menggelap sebelum Main Menu | 0,4 detik | — |
| Main Menu muncul dari gelap | 0,6 detik | Tombol menu belum bisa ditekan |
| Satu denyut tulisan petunjuk | 1,2 detik (sebelumnya 1) | Terang, redup, terang |
| Volume suara angin | 0,8 | Dikali volume efek suara di Settings |
| Logo: jeda sebelum jatuh, lama jatuh tiap kata | 0,3 detik, 0,3 detik | Kata kedua jatuh saat kata pertama mendarat |
| Logo: getaran saat mendarat | 3 px selama 0,25 detik | — |
| Logo: kilau | Setiap 3 detik, lama 0,7 detik | — |
| Bar: kilau melintas, denyut cahaya ujung | 1,4 detik, 9 rad/detik | — |
| Rex: animasi lari, diam, tembak | 14, 6, 12 frame/detik | — |
| Zombie: animasi, langkah maju setelah bar penuh | 11 frame/detik, 26 px/detik | Jarak saat memuat mengikuti isi bar |
| Tembakan: jeda, kecepatan peluru, volume | 0,5 detik, 1100 px/detik, 0,32 (sebelumnya 0,45) | Hanya hiasan, bukan angka senjata Rex. Memakai 3 variasi suara rifle bergantian. Volume diturunkan karena klip rifle baru lebih keras (bagian 15) |
| Api tong | 10 frame/detik | — |

## 14. Musik (GDD 8.2, revisi 22 Desember 2026, usulan)

Semua angka **usulan**, disimpan di `Data/SoundLibrary.asset`. Volume lagu dikali volume musik di Settings. Nilainya dipilih dari hasil ukur keras-lembut (RMS) setiap file, karena lagu boss aslinya jauh lebih keras daripada musik area.

| Data | Nilai awal | RMS file asli |
| --- | --- | --- |
| Main Menu | 1,0 | −31 dB |
| Ruined City | 0,65 | −21 dB |
| Abandoned Factory | 1,0 | −27 dB |
| Contaminated Zone | 1,0 | −24 dB |
| Boss area | 0,5 | −14 dB |
| Pergantian musik area dan boss | 0,8 detik | — |
| Jingle Area Clear | 0,8 | — |

## 15. Suara Tembakan dan Pertempuran (GDD 8.1, revisi 23 Desember 2026, usulan)

Semua angka **usulan**, disimpan di `Data/SoundLibrary.asset` dan dipasang `AgentScripts/PasangSuaraTembak.cs`. Volume dikali volume efek suara di Settings. Jeda terpendek mencegah suara yang sama menumpuk, misalnya saat satu peluru mengenai beberapa zombie. Nilainya dipilih dari hasil ukur, belum dari playtest.

| Suara | Variasi | Volume | Jeda terpendek |
| --- | --- | --- | --- |
| Tembakan rifle | 5 | 0,75 | — |
| Tembakan pistol, shotgun (belum dipakai Rex) | 1 | 0,75 | — |
| Tembakan Soldier | 3 | 0,5 | 0,04 detik |
| Soldier membidik | 1 | 0,6 | 0,05 detik |
| Peluru kena tanah atau dinding | 4 | 0,4 | 0,05 detik |
| Zombie kena / Soldier kena | 3 / 3 | 0,5 | 0,05 detik |
| Boss kena | 3 | 0,55 | 0,05 detik |
| Zombie mengerang kesakitan | 3 | 0,4 | 0,9 detik |
| Rex terkena serangan | 1 | 0,8 | — |
| Amunisi habis | 1 | 0,7 | 0,35 detik |
| Reload: magazine dilepas | 1 | 0,8 | — |
| Reload: magazine dipasang / kokang | 1 / 1 | 0,6 | — |
| Reload batal | 1 | 0,6 | 0,1 detik |

Suara lain yang klipnya tetap, hanya volumenya diseimbangkan:

| Suara | Volume lama | Volume baru | Jeda terpendek |
| --- | --- | --- | --- |
| Zombie mulai mengejar | 0,7 | 0,3 | 0,25 detik |
| Zombie menyerang / mengamuk / mati | 0,8 / 0,9 / 0,8 | 0,4 / 0,6 / 0,45 | 0,08 / 0,1 / 0,08 detik |
| Soldier mati / seruan radio | 0,8 / 0,95 | 0,55 / 0,5 | 0,08 detik / — |
| Boss mengaum / menggeram | 1 / 0,9 | 0,8 / 0,8 | — |
| Boss menghentak / menabrak / mencengkeram / kalah | 1 | 0,6 / 0,55 / 0,7 / 0,75 | — |

| Data lain | Nilai | Catatan |
| --- | --- | --- |
| Magazine terpasang | 50% lama reload | `reloadInsertAt` di setiap `Weapon_*.asset` |
| Kokang | 0,25 detik sebelum reload selesai | `reloadDoneLead`. Lama reload sendiri tidak berubah |
| Penyangga suara Unity | 512 sampel (sebelumnya 1024) | Jarak antar-tembakan terdengar rata. Diatur di Project Settings, Audio |
