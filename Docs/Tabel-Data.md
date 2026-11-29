# TABEL DATA – LAST RESISTANCE

**Dokumen pendukung GDD · Kelompok 6**

**Acuan GDD:** A.4 Rules, A.5 Resources, C.4 Penyetelan Sistem, Design Document 4.1 Player Definitions, 4.2 Player Properties, 4.3 Player Rewards, 5 Musuh, Boss, dan Rintangan, dan 9.1 Metrik Gerak dan Ukuran Level.

**Status:** Semua angka di dokumen ini adalah **nilai awal** untuk playtest dan belum dikunci. Angka yang sudah ada di GDD tidak diulang di sini, misalnya HP karakter, nyawa, medkit (50 HP, 3 detik), kebal setelah terkena serangan, dash Nova, batas tumpukan storage, peluang peti dan drop, rumus C.4, pengali HP musuh, pemicu kemampuan tersembunyi, dan metrik lompat. Jika yang berubah hanya angka, ubah di dokumen ini. Jika yang berubah adalah aturan, ubah GDD lebih dulu.

**Satuan:** jarak dalam tile (1 tile = 32 px pada resolusi dasar = 1 unit di Unity), waktu dalam detik, dan kecepatan dalam tile per detik. Damage hasil pengali (modifier karakter atau rarity) dibulatkan ke bilangan bulat terdekat.

---

## 1. Pemain (GDD 4.1, 4.2)

| Data | Nilai awal | Catatan |
| --- | --- | --- |
| Kecepatan gerak | 5,5 tile/detik | Sama untuk Rex, Nova, dan Kai |
| Kecepatan gerak saat memakai medkit | 2,75 tile/detik | 50% dari kecepatan normal |
| Lama dash Nova | 0,25 detik | Sama dengan waktu kebal dash. Dengan jarak 3 tile (GDD 9.1), kecepatan dash 12 tile/detik |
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

Machete (Rex), dagger (Nova), dan tongkat besi (Kai) memakai angka yang sama. Perbedaannya hanya tampilan dan modifier Rex.

## 3. Senjata Tembak (GDD 4.1)

| Senjata | Damage per tembakan | Jeda tembak | Magazine | Reload | Jangkauan | Kecepatan peluru | Cara tembak |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Pistol (Common) | 12 | 0,3 detik | 12 | 2 detik | 10 tile | 20 tile/detik | Satu tembakan per klik |
| Rifle (Common) | 8 | 0,12 detik | 30 | 3 detik | 16 tile | 28 tile/detik | Otomatis selama klik ditahan |
| Shotgun (Common) | 6 butir × 5 (total 30) | 0,7 detik | 6 | 3,5 detik | 6 tile | 22 tile/detik | Sebaran 30°, satu tembakan per klik |
| Wasteland Shotgun (Unique, jarak dekat) | 8 butir × 6 (total 48) | 0,8 detik | 4 | 4 detik | 7 tile | 22 tile/detik | Sebaran 25°, satu tembakan per klik |
| Thunder Launcher (Unique, area) | Ledakan 40 dalam radius 2 tile | 1 detik | 3 | 4 detik | 12 tile | 14 tile/detik | Satu tembakan per klik. Peluru meledak saat mengenai musuh, dinding, atau tanah |
| CORE Rifle (Unique, jarak jauh) | 25 ke setiap musuh dalam satu garis | 0,5 detik | 6 | 3,5 detik | 20 tile | Langsung kena (raycast) | Satu tembakan per klik. Menembus musuh biasa, berhenti di boss atau shield |

**Efek dorong Wasteland Shotgun:** musuh biasa yang terkena terdorong 3 tile dan berhenti menyerang selama 0,6 detik. Dorongan dihitung sekali per tembakan untuk setiap musuh, berapa pun butir yang kena.

**Efek Thunder Launcher:** setelah meledak, petir menyambar ke paling banyak 2 musuh lain dalam jarak 3 tile dari titik ledakan, masing-masing 15 damage. Turret yang terkena mati selama 3 detik.

Modifier Kai (damage +25%, jangkauan +15%) mengikuti GDD. Contoh: pistol Kai memberi damage 15 dengan jangkauan 11,5 tile.

**Rarity** (dikalikan ke angka Common):

| Rarity | Damage | Magazine | Jeda tembak | Jangkauan |
| --- | --- | --- | --- | --- |
| Common | ×1 | ×1 | ×1 | ×1 |
| Uncommon | ×1,15 | ×1,25 | ×1 | ×1 |
| Rare | ×1,3 | ×1,5 | ×0,85 | ×1,1 |

Magazine hasil pengali dibulatkan ke atas. Unique Weapon tidak memakai pengali rarity.

## 4. Amunisi dan Granat (GDD 4.1, 4.3)

| Data | Nilai awal | Catatan |
| --- | --- | --- |
| Isi 1 pickup amunisi | 1 magazine senjata yang sesuai: pistol 12, rifle 30, shotgun 6 | Berlaku untuk peti biasa, drop Soldier, dan peti persediaan |
| Amunisi Unique Weapon dari peti Secret Mission | 3 magazine: Wasteland Shotgun 12, Thunder Launcher 9, CORE Rifle 18 | Ditambah magazine penuh di senjatanya (GDD 4.3), jadi total 16, 12, dan 24 tembakan |
| Damage granat | 50 | Sama di seluruh radius ledakan |
| Radius ledakan granat | 2 tile | |
| Waktu meledak | Saat mengenai musuh, atau 1 detik setelah dilempar | |
| Jarak lempar granat | Sampai posisi kursor, paling jauh 8 tile | |
| Jeda antar lemparan | 0,5 detik | |
| Granat melukai pemain | Tidak **(usulan)** | |
| Jeda dari tombol Q sampai granat lepas | 0,12 detik **(usulan)** | Ayunan lengan animasi lempar |
| Lama terbang granat ke posisi kursor | 0,4 detik (dekat) sampai 0,9 detik (8 tile) **(usulan)** | Sebelum sumbu 1 detik habis |
| Gravitasi granat | 30 tile/detik² **(usulan)** | Granat memantul pelan di tanah |
| Granat dari peti rifle S3 | 3 **(usulan)** | Sampai storage dan peti biasa dibuat |

## 5. Isi Peti dan Drop Soldier (GDD 4.3)

Peluang utama (4%, 30%, dan 25%) ada di GDD 4.3. Tabel ini merinci hasil undiannya.

| Sumber | Urutan undian |
| --- | --- |
| Peti biasa | Peluang senjata (GDD) → 75% Uncommon, 25% Rare, dengan jenis acak (pistol, rifle, atau shotgun). Jika bukan senjata → 1 item: amunisi 60%, medkit 20%, granat 20% |
| Soldier | Peluang senjata (GDD) diundi lebih dulu → rifle Common di Ruined City dan Abandoned Factory, rifle Uncommon di Contaminated Zone dan The CORE Facility. Jika tidak → peluang item (GDD): amunisi 60%, granat 20%, medkit 20%. Paling banyak 1 drop |
| Peti persediaan setelah boss | 1 medkit dan 2 amunisi (GDD), masing-masing sesuai senjata tembak yang dibawa. Peluang senjata Rare (GDD) dengan jenis acak |
| Peti persediaan setelah Core Sentinel | 1 medkit dan 2 amunisi |

## 6. Musuh (GDD 5.1)

HP musuh mengikuti rumus C.4 dan pengali di GDD 5.1. Damage serangan sama dengan damage sentuhan area (C.4), kecuali disebut lain.

| Musuh | Kecepatan gerak | Mulai bereaksi | Serangan | Tanda sebelum menyerang | Jeda antar serangan |
| --- | --- | --- | --- | --- | --- |
| Mutant | 3 tile/detik | Pemain terlihat dalam 8 tile | Menerjang 2 tile, cakaran kena dalam 1,5 tile | 0,4 detik | 1,2 detik |
| Mutant mengamuk | 4,5 tile/detik | — | Sama seperti Mutant | 0,3 detik | 0,8 detik |
| Soldier di Ruined City | 2 tile/detik saat patroli | Pemain terlihat dalam 12 tile | Peluru lurus 6 tile/detik | 0,4 detik | 2 detik |
| Soldier mulai Abandoned Factory | 2 tile/detik saat patroli | Pemain terlihat dalam 12 tile | Peluru lurus 9 tile/detik | 0,4 detik | 1,2 detik |
| Robot | 1,5 tile/detik | Pemain terlihat dalam 10 tile | Laser lurus 10 tile/detik, jangkauan 8 tile | 0,5 detik | 2 detik |
| Monster | 2,5 tile/detik | Pemain terlihat dalam 8 tile | Menerjang 4 tile | 0,5 detik | 1,5 detik |
| Serangan khusus Monster | — | — | Gelombang 3 tile ke kiri dan kanan, damage 1,5 × damage sentuhan | 0,8 detik | — |

| Data kemampuan tersembunyi | Nilai awal |
| --- | --- |
| Lama Soldier memegang radio sebelum bantuan datang | 1,5 detik |
| Soldier bantuan di layar pada saat yang sama | Paling banyak 3 |
| Masa tunggu sebelum Robot bisa memasang shield lagi | 3 detik |

**Soldier di prototipe (usulan, revisi 28 November 2026, GDD 5.1):**

| Data | Nilai awal |
| --- | --- |
| Jangkauan peluru Soldier | 14 tile |
| Sudut bidik terbesar dari arah hadap (atas/bawah) | 35° |
| Jarak patroli dari posisi awal | 2 tile ke kiri dan kanan |
| Berhenti di ujung patroli | 1 detik |
| Tetap siaga setelah pemain hilang dari pandangan | 1,5 detik |
| Jeda antar Soldier bantuan yang keluar dari pintu | 1,2 detik |
| Jarak pintu bantuan di depan pemain | 3–16 tile |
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

**The Mutated Brute** (HP 480; rumus C.4 memberi 320, dinaikkan ×1,5 agar boss lebih tebal, MVP):

| Serangan | Damage | Data lain |
| --- | --- | --- |
| Charge Attack | 26 (awal 20) | Kecepatan 9 tile/detik, lebih cepat dari pemain. Berhenti saat menabrak penghalang atau dinding, lalu terdiam 2 detik |
| Ground Slam | 23 (awal 18) dalam radius 3 tile | Mengirim gelombang setinggi 1 tile ke kiri dan kanan dengan kecepatan 7 tile/detik. Gelombang memberi 15 damage (awal 12) dan bisa dilompati |
| Grab & Throw | 32 (awal 25) | Mencengkeram pemain dalam jarak 2 tile di depan Brute, lalu melemparnya sejauh 4 tile |
| Rage Mode (fase 3) | Semua damage ×1,2 | Tanda serangan memakai angka fase 3 di atas |

Angka serangan Iron Beast, The Mutant Guardian, Core Sentinel, dan The Commander diisi saat level itu dirinci.

## 8. Rintangan (GDD 5.3)

| Rintangan | Damage | Waktu dan jangkauan |
| --- | --- | --- |
| Duri | Damage sentuhan area | — |
| Duri jatuh | 1,5 × damage sentuhan area | Area pemicu mulai 2,5 tile sebelum reruntuhan sampai 1 tile sesudahnya (awal: selebar 2 tile). Lama tanda **acak 0,2–1,2 detik** dan kecepatan jatuh **acak 16–22 tile/detik** setiap kali terpicu (awal tetap 0,8 detik dan 12 tile/detik). Pemain yang terus berlari terkena sekitar 1 dari 3 kali (uji 24 kali: 8 kena) |
| Aliran listrik | Damage sentuhan area | Yang berselang: aktif 2 detik, mati 2 detik, tanda 0,5 detik |
| Gas beracun | 4 HP setiap 0,5 detik | Semburan berselang: aktif 2 detik, mati 3 detik, tanda 0,5 detik |
| Turret | Damage sentuhan area per peluru | HP = HP dasar musuh area (C.4). Jangkauan 10 tile. 3 peluru per rentetan dengan jeda 0,2 detik antar peluru, lalu jeda 2 detik. Tanda lampu merah 0,5 detik. Peluru 10 tile/detik |
| Platform bergerak | — | 2 tile/detik, berhenti 1 detik di setiap ujung |

## 9. Cek Cepat

Hasil hitungan dari angka di atas untuk memeriksa rasa permainan saat playtest. Bagian ini bukan angka baru.

- **Soldier di Ruined City (HP 30):** kalah dengan 3 pukulan melee (Rex 2), 3 tembakan pistol (Kai 2), 4 tembakan rifle, atau 1 tembakan shotgun jika semua butir kena.
- **Mutant di Ruined City (HP 45, pengali ×1,5, usulan):** kalah dengan 4 pukulan melee (Rex 3) atau 4 tembakan pistol.
- **Mutant mengamuk:** dengan melee atau pistol, Mutant di Ruined City mengamuk setelah pukulan ketiga (sisa HP 9, batas 20% = 9), jadi pemain sempat melihat tandanya sebelum Mutant kalah. Rex (melee 16) mengalahkannya dengan pukulan ketiga sebelum sempat mengamuk.
- **The Mutated Brute (HP 480 sejak revisi 29 November 2026, awal 320):** butuh sekitar 40 tembakan pistol, 16 tembakan shotgun yang semua butirnya kena, atau 11 tembakan Wasteland Shotgun.
- **Thunder Launcher di Abandoned Factory:** satu ledakan langsung mengalahkan Soldier (HP 40), sedangkan Mutant (HP 60) dan Robot (HP 60) butuh 2 tembakan, tetapi shield-nya langsung batal.
- **CORE Rifle di Contaminated Zone:** Soldier (HP 50) kalah dengan 2 tembakan, Mutant (HP 75) dengan 3 tembakan, dan Monster (HP 125) dengan 5 tembakan. Setiap tembakan mengenai semua musuh biasa dalam satu garis.
- **Pemain di Ruined City:** Nova (HP 100) kalah setelah 10 serangan Soldier atau 5 kali terkena Charge Attack. Kai (HP 90) kalah setelah 9 serangan Soldier, dan Rex (HP 150, damage diterima −15%) setelah 17.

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
