# ART & AUDIO GUIDE – LAST RESISTANCE

**Dokumen pendukung GDD · Kelompok 6**

**Acuan GDD:** B.4 Character, Technical Specs, Game Play (Game Elements dan Story Synopsis), Design Document 4.1 Weapons, 5 Musuh, Boss, dan Rintangan, 6 User Interface, 7 Visuals, dan 8 Audio.

**Acuan aset:** tiga paket sprite craftpix (Raider, Zombie, Soldier) untuk karakter dan musuh (revisi 9 Desember 2026), aset Ruined City buatan tim, dan dokumen *Koleksi Aset Last Resistance* (concept art) sebagai acuan suasana.

**Status:** Dokumen ini hanya berisi rincian produksi aset: pengaturan Unity, daftar animasi, daftar aset, format file, status aset, dan prioritas. Gaya visual, ukuran sprite, suasana per area, efek visual, gaya UI, daftar musik, dan daftar efek suara ada di GDD bagian 7 dan 8, sedangkan tanda kemampuan musuh dan rintangan ada di GDD bagian 5. Hal yang tidak ada di GDD ditandai **(usulan)**. Jika ada perubahan desain, GDD diubah lebih dulu, baru dokumen ini.

**Revisi 21 November 2026:** isi desain dipindah ke GDD bagian 7 dan 8 agar tidak dobel.

**Revisi 9 Desember 2026:** menyesuaikan revisi besar GDD. Karakter tinggal Rex dan Kai dari paket Raider, musuh tinggal zombie dan Soldier, Raider_3 menjadi NPC, boss tinggal satu boss final, Unique Weapon diganti amunisi khusus, dan tembakan hanya horizontal. Bagian boss lama, perbaikan teks kartu konsep, dan Nova dihapus.

---

## 1. Pengaturan Sprite di Unity

* **Pengaturan impor:** Pixels Per Unit 32 (1 tile = 1 unit), Filter Mode *Point (no filter)*, dan Compression *None*.
* **Kamera:** komponen *Pixel Perfect Camera* dengan reference resolution 640 × 360 dan Crop Frame *Windowbox*, sehingga layar yang bukan kelipatan 640 × 360 mendapat bilah hitam (GDD Technical Specs).
* **Sheet craftpix:** satu file PNG per animasi, frame berjajar horizontal. Frame Raider dan Soldier 128 × 128 px, frame zombie 96 × 96 px. Pivot setiap sheet diatur dari posisi kaki dan kepala agar tinggi karakter tetap sekitar 2 tile dan tidak "melompat" antar-animasi.
* **Gambar buatan sendiri** (tile placeholder, latar, objek puzzle) dibuat langsung pada 32 px per tile dan diimpor dengan pengaturan yang sama.

## 2. Karakter Pemain

| Karakter | Sprite | Senjata tetap (GDD 4.1) | Melee |
| ----- | ----- | ----- | ----- |
| Rex | Raider_1 | Shotgun | Pukulan popor/tinju dari animasi serangan Raider_1 |
| Kai | Raider_2 | Rifle | Ayunan popor dari animasi serangan Raider_2 |

Raider_3 (pemukul bat) dipakai sebagai **NPC penyintas** (GDD 5.4), dengan warna berbeda di tiap area.

### 2.1 Animasi Pemain

| Animasi | Sumber sheet | Catatan |
| ----- | ----- | ----- |
| Idle | Idle | — |
| Jalan / lari | Walk, Run | — |
| Lompat dan jatuh | Jump | Dibagi menjadi naik dan turun |
| Melee | Attack (Rex: Attack_1) | — |
| Tembak | Shot (Kai: Shot_2, rifle di bahu, sejak 9 Desember 2026) | Hanya horizontal. Pose tembak tampil saat diam; saat berlari, animasi lari tetap jalan dan hanya ada kilatan laras. Tembakan otomatis rifle memperpanjang pose tembak tanpa mengulang dari awal |
| Reload | Recharge | — |
| Lempar granat | **Belum ada di sheet**. Sementara memakai animasi pukulan | Perlu frame lempar **(usulan)** |
| Pakai medkit | **Belum ada di sheet**. Sementara memakai pose jongkok saat mendarat | Perlu frame medkit **(usulan)** |
| Terkena serangan | Hurt | Disertai kedip selama 1 detik kebal |
| Mati | Dead | — |

## 3. Musuh

Perilaku dan tanda kemampuan tersembunyi ada di GDD 5.1, angkanya di Tabel Data.

| Musuh | Sprite | Animasi yang dipakai |
| ----- | ----- | ----- |
| Zombie Man | Zombie Man | Walk, ancang-ancang + Attack (terjangan cakar), Hurt, Dead |
| Zombie Woman | Zombie Woman | Sama dengan Zombie Man, lebih cepat |
| Wild Zombie | Wild Zombie | Merangkak, menerjang, mengamuk. Sprite hanya ±1 tile, jadi area kena badannya dibuat 1,8 tile agar tembakan horizontal Rex (laras 1,3) dan Kai (laras 1,58) tetap kena **(usulan)** |
| Soldier | Soldier_1 | Idle, patroli, bidik, tembak, terkena, mati. Pose radio dari frame tangan di telinga pada sheet Recharge |
| Soldier cepat | Soldier_2 | Sama dengan Soldier |
| Soldier granat | Soldier_3 | Sama dengan Soldier, ditambah lempar granat dengan tanda di tanah |

## 4. Boss Final

Hanya ada satu boss, di arena The CORE Facility (GDD 5.2). **Sprite belum dipilih** (PRD 11 butir 8). Syarat sprite:

* Tinggi paling banyak 240 px (7,5 tile).
* Punya animasi idle, jalan, minimal 2 serangan, terkena, dan mati, serta lebih baik ada animasi ancang-ancang.
* Gaya pixel-nya mirip paket craftpix, dan lisensinya boleh dipakai.

Nama The Commander dipakai jika sprite-nya manusia atau prajurit.

## 5. Lingkungan dan Objek

Suasana tiap area ada di GDD 7.3. Latar parallax memakai 3 lapisan dengan faktor gerak horizontal 0,9 (paling jauh), 0,7, dan 0,5 (paling dekat), ditambah langit yang ikut kamera.

| Area | Tile dan latar |
| ----- | ----- |
| Ruined City | Aset tim (`Art/Environment/RuinedCity`) |
| Abandoned Factory | **Placeholder** buatan sendiri: baja berkarat, panel, pipa (`Art/Environment/Factory`) |
| Contaminated Zone | **Placeholder**: hijau toksik dan ungu mutasi (`Art/Environment/Contaminated`) |
| The CORE Facility | **Placeholder**: logam gelap dan garis energi biru-cyan (`Art/Environment/CoreFacility`) |

Selain tile dan latar, yang dibutuhkan:

* **Objek umum:** peti biasa, peti persediaan, peti Secret Mission, checkpoint, pintu Secret Mission, gerbang dan pintu (`Art/Objects/Gates`: barikade dan rolling door), tuas, katup, panel fuse, generator, pintu keycard, serta item kunci (kunci gerbang, fuse, keycard).
* **Rintangan** dengan keadaan tanda dan aktif (GDD 5.3): duri, lubang, duri jatuh, aliran listrik (padam, memercik, aktif), gas beracun (kabut dan semburan), turret (diam, lampu merah, menembak, hancur, mati), dan platform bergerak.
* **Penghalang arena boss final:** 2 penghalang setinggi 3 tile.
* **Panel cutscene:** 4 panel pembuka dan 5 panel ending (GDD Story Synopsis). Panel ending sementara memakai ulang gambar cutscene pembuka sampai ada gambar boss final dan jembatan runtuh.

## 6. Ikon dan Elemen UI

Gaya UI ada di GDD 7.5, dan tata letak setiap layar ada di GDD 6. Ikon berukuran 32 × 32 px.

* Ikon shotgun dan rifle (dengan label tingkat Common, Uncommon, Rare), kit upgrade, amunisi biasa, Amunisi Kejut, Amunisi Listrik, Amunisi CORE, medkit, granat, kunci gerbang, fuse, keycard, dan nyawa.
* Penanda tombol "[E]", petunjuk tombol di awal Ruined City, petunjuk Soldier bantuan, dan teks "[Spasi] Lewati" di cutscene.
* Bar HP pemain, bar HP boss, serta bar progres reload dan medkit.

## 7. Format File dan Penamaan (usulan)

* **SFX:** WAV, mono, durasi pendek.
* **BGM:** OGG agar ukuran kecil, dengan titik loop yang mulus.
* **Penamaan file:** `kategori_nama_varian`, misalnya `sfx_shotgun_fire_01`, `bgm_ruined_city_loop`. File dari paket craftpix tetap memakai nama aslinya di dalam folder per sprite.

## 8. Status Aset

| Kelompok | Sudah ada | Belum ada |
| ----- | ----- | ----- |
| Karakter | Rex (Raider_1) dan Kai (Raider_2) lengkap, NPC (Raider_3) | Frame lempar granat dan pakai medkit |
| Musuh | Zombie Man, Zombie Woman, Wild Zombie, Soldier_1–3 | — |
| Boss | — | **Sprite boss final** |
| Lingkungan | Ruined City lengkap. Factory, Contaminated, dan CORE Facility berupa placeholder | Tileset dan latar final untuk tiga area itu |
| Cutscene | 4 panel pembuka; 5 panel ending dari gambar pembuka | Gambar khusus ending (boss berlutut, jembatan runtuh) |
| UI | Semua layar, ikon HUD, penanda [E] | — |
| Audio | BGM Main Menu dan Ruined City, SFX dasar, ambience cutscene pembuka, koleksi SFX tim di `Assets/AUDIO PGIM` | **BGM Abandoned Factory, Contaminated Zone, The CORE Facility, boss final, dan ending** (sementara memakai musik Ruined City) |

**Sumber aset dan lisensi:**

* **Paket craftpix (freebie)**, menurut https://craftpix.net/file-licenses/ bagian 2, dibaca 9 Desember 2026:
  * Boleh dipakai di proyek pribadi maupun komersial, boleh diubah, dan game-nya boleh dijual.
  * Kredit tidak wajib, tetapi dihargai. Tim mencantumkannya di credits **(usulan)**.
  * Dilarang menjual atau membagikan file gambarnya (PNG, dan lainnya) secara terpisah, termasuk lewat aplikasi yang membuat file itu bisa diambil orang lain.
  * Dilarang dipakai untuk melatih AI.
  * Akibatnya, repo proyek sebaiknya tidak dibuat publik selama berisi PNG dan zip craftpix.
* **Paket audio** di `Assets/AUDIO PGIM`: Juhani Junkala (*The Essential Retro Video Game Sound Effects Collection*, menurut INFO.txt) dan Kenney (*RPG Audio*, *Impact Sounds*, menurut License.txt) berlisensi **CC0**. Boleh dipakai untuk apa saja tanpa wajib kredit.
* **Dua BGM** (`bgm_main_menu_loop` = EmptyCity, `bgm_ruined_city_loop` = *Post Apocalyptic Wastelands* karya Juhani Junkala) **tidak disertai file lisensi**. Sumber dan lisensinya perlu dicatat oleh anggota tim yang mengunduhnya.
* Lingkungan umum dan SFX lain boleh memakai aset gratis berlisensi CC0, dengan sumber dan lisensinya dicatat.

## 9. Prioritas Aset Berikutnya

1. Sprite boss final (penentu terakhir supaya game bisa ditamatkan).
2. BGM untuk tiga area baru dan pertarungan boss final.
3. Tileset dan latar final Abandoned Factory, Contaminated Zone, dan The CORE Facility.
4. Frame lempar granat dan pakai medkit untuk Rex dan Kai.
5. Gambar khusus cutscene ending.

Keputusan terbuka yang berkaitan dengan aset dicatat di PRD bagian 11 (Keputusan Terbuka).
