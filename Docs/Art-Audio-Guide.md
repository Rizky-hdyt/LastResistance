# ART & AUDIO GUIDE – LAST RESISTANCE

**Dokumen pendukung GDD · Kelompok 6**

**Acuan GDD:** B.4 Character, Technical Specs, Game Play (Game Elements dan Story Synopsis), Design Document 4.1 Weapons, 5 Musuh, Boss, dan Rintangan, 6 User Interface, 7 Visuals, dan 8 Audio.

**Acuan aset:** dokumen *Koleksi Aset Last Resistance* (concept art 3 karakter, Mutant, Dominion Soldier, 4 boss, weapon sheet, 4 environment sheet, dan daftar 18 audio).

**Status:** Dokumen ini hanya berisi rincian produksi aset: cara mengubah concept art menjadi sprite, pengaturan Unity, daftar animasi, daftar aset, perbaikan teks di kartu konsep, format file, status aset, dan prioritas MVP. Gaya visual, ukuran sprite, suasana per area, efek visual, gaya UI, daftar musik, dan daftar efek suara ada di GDD bagian 7 dan 8, sedangkan tanda kemampuan musuh dan rintangan ada di GDD bagian 5. Hal yang tidak ada di GDD ditandai **(usulan)**. Jika ada perubahan desain, GDD diubah lebih dulu, baru dokumen ini.

**Revisi 21 November 2026:** isi desain (arah visual, ukuran, palet, efek visual, gaya UI, musik, dan efek suara) dipindah ke GDD bagian 7 dan 8 agar tidak dobel. Ditambah animasi bidik ke segala arah, medkit sambil berjalan, shield Robot, panel cutscene, penanda [E], dan perbaikan teks di kartu konsep. Revisi berikutnya di hari yang sama: Core Sentinel, pengaturan bilah hitam (Windowbox), petunjuk Soldier bantuan, dan sumber aset.

---

## 1. Dari Concept Art ke Sprite

* Concept art (512 × 512 px atau lebih) adalah acuan desain, bukan sprite final. Sprite di game digambar ulang pada ukuran di GDD 7.2 dengan palet yang sama, mengikuti bagian *In-game Sprite Reference* di setiap kartu konsep.
* Kanvas frame karakter pemain 96 × 96 px agar ayunan melee dan senjata panjang muat **(usulan)**.
* **Pengaturan impor di Unity:** Pixels Per Unit 32 (1 tile = 1 unit), Filter Mode *Point (no filter)*, dan Compression *None*.
* **Kamera:** komponen *Pixel Perfect Camera* dengan reference resolution 640 × 360 dan Crop Frame *Windowbox*, sehingga layar yang bukan kelipatan 640 × 360 mendapat bilah hitam (GDD Technical Specs). Komponen ini sudah tersedia di proyek yang dibuat dengan template Universal 2D.

## 2. Karakter Pemain

Ketiga karakter memakai set animasi yang sama. Perbedaannya ada pada siluet, warna, dan senjata melee.

| Karakter | Identitas visual (dari concept art) | Melee (GDD 4.1) |
| ----- | ----- | ----- |
| Rex (Assault) | Badan kekar, rompi dan perlengkapan militer hijau, palet hijau zaitun dan cokelat | Machete (parang) |
| Nova (Scout) | Badan ramping, jaket berkerudung gelap dengan aksen kuning, palet biru gelap dan kuning | Dagger (pisau), aset belum ada |
| Kai (Specialist) | Pakaian taktis hitam, kacamata biru, aksen biru menyala | Tongkat besi / baseball, aset belum ada |

### 2.1 Daftar Animasi Pemain

| Animasi | Catatan | Frame (usulan) |
| ----- | ----- | ----- |
| Idle | Bernapas pelan | 4 |
| Lari | — | 8 |
| Lompat (naik) dan jatuh | — | 2 + 2 |
| Double jump | Khusus Nova | 3 |
| Dash | Khusus Nova, dengan jejak bayangan | 3 |
| Melee | Satu animasi per jenis melee | 5 |
| Bidik dan tembak | Bidik mengikuti kursor ke segala arah (GDD A.4). Badan atas, lengan, dan senjata dibuat terpisah dari kaki, lalu diputar mengikuti kursor **(usulan)**. Alternatifnya, 8 arah bidik dengan sprite masing-masing. Pilih salah satu saat prototipe | 2 untuk lengan yang diputar, atau 2 per arah |
| Reload | Bisa dibatalkan di tengah | 6 |
| Lempar granat | — | 4 |
| Pakai medkit | Jongkok membuka dan memakai medkit sekali, lalu kembali ke pose biasa dengan bar progres di atas karakter (GDD A.4) | 6 |
| Terkena serangan | Disertai kedip selama 1 detik kebal | 2 |
| Mati | — | 6 |
| Respawn di checkpoint | Muncul dengan efek cahaya singkat **(usulan)** | 4 |

Total animasi untuk 3 karakter cukup besar, jadi untuk MVP **satu karakter dulu** dibuat lengkap. Dua karakter lain menyusul **(usulan)**.

Kecepatan animasi prototipe (disetujui tim 26 November 2026): idle 6, lari 12, lompat 10, jatuh 8 frame per detik. Melee memakai 4 frame dalam jeda melee 0,4 detik (10 frame per detik).

Rex memakai sheet pixel art di `Assets/rex baru` (27 November 2026). Saat memegang senjata tembak, badan atas diambil dari pose bidik tanpa lengan depan, kaki dari sheet idle/lari/lompat, dan lengan + senjata digambar terpisah lalu diputar di bahu (opsi lengan terpisah di tabel di atas). Kecepatan animasi tambahan **(usulan)**: terkena serangan 2 frame × 0,1 detik, mati 7 frame × 0,2 detik, bangun 3 frame × 0,2 detik, medkit jongkok 6 frame × 0,1 detik (sekali). Saat menembak ke belakang sambil bergerak, animasi lari diputar mundur, lempar granat 7 frame × 0,1 detik.

## 3. Musuh

Perilaku dan tanda kemampuan tersembunyi ada di GDD 5.1.

| Musuh | Ciri visual | Animasi |
| ----- | ----- | ----- |
| Mutant | Manusia bermutasi dengan kulit kemerahan dan benjolan oranye, sesuai concept art | Idle, jalan, menerjang, terkena, mati, mengamuk |
| Soldier | Seragam Dominion dengan helm dan rifle, sesuai concept art | Idle, jalan, tembak, terkena, mati, memegang radio |
| Robot | Mesin penjaga berkaki dengan lampu mata **(usulan, belum ada concept art)** | Idle, jalan, tembak laser, shield aktif, shield pecah, terkena, mati |
| Monster | Hewan bermutasi besar **(usulan, belum ada concept art)** | Idle, jalan, menerjang, ancang-ancang serangan khusus, hantaman, terkena, mati |

## 4. Boss dan Mini Boss

| Boss | Konsep visual (dari concept art) | Animasi khusus |
| ----- | ----- | ----- |
| The Mutated Brute | Mutan raksasa dengan benjolan organ mutasi oranye menyala dan duri tulang di punggung | Menabrak penghalang lalu terdiam, Rage Mode |
| Iron Beast | Mesin perang berlapis baja industri bertanda D-07, dengan minigun dan roket pod | Variasi sprite armor rusak di setiap fase, menabrak penghalang |
| The Mutant Guardian | Makhluk mutasi bertentakel dengan cakar besar dan mata majemuk | Menabrak penghalang, memanggil Mutant kecil |
| Core Sentinel (mini boss) | Robot penjaga ruang reaktor yang lebih besar dan berat dari Robot biasa. Belum ada concept art, jadi dirancang bersama Robot agar bentuknya sekeluarga | Shield aktif dan pecah, terdiam, memicu lantai listrik, mengaktifkan turret |
| The Commander | Pemimpin Dominion berbaju zirah tempur dengan jubah merah, senjata energi, dan drone | Menabrak penghalang, Core Overload |

Setiap boss juga butuh animasi untuk setiap serangan (daftar serangan di GDD Game Elements), ancang-ancang sebelum menyerang, perpindahan fase, dan kalah.

### 4.1 Perbaikan Teks di Kartu Konsep

Teks di kartu konsep sebaiknya disamakan dengan GDD:

| Kartu | Tertulis | Diganti menjadi |
| ----- | ----- | ----- |
| The Mutated Brute | Area "Abandoned City" | Ruined City |
| Iron Beast | Area "Industrial Ruins" | Abandoned Factory |
| Iron Beast | Tahan serangan jarak dekat | Dihapus, karena di GDD boss hanya tahan dorongan (GDD 5.2) |
| The Mutant Guardian | Area "Research Facility" | Contaminated Zone |
| The Mutant Guardian | Mid-boss | Boss Contaminated Zone |
| The Commander | Area "Dominion Headquarters" | The CORE Facility |
| The Commander | Pasukan pendukung | Drone pendukung (Drone Summon) |
| Nova | Fast movement / kecepatan gerak tinggi | Dash dan double jump. Kecepatan gerak sama untuk semua karakter (Tabel Data) |
| Mutant | Tahan serangan ringan | Mengamuk saat HP tinggal 20% (GDD 5.1) |

## 5. Lingkungan dan Objek

Suasana dan objek khas tiap area ada di GDD 7.3. Latar parallax memakai 3 lapisan dengan faktor gerak horizontal 0,9 (paling jauh), 0,7, dan 0,5 (paling dekat), disetujui tim 26 November 2026. Selain tileset dan latar parallax per area, dibutuhkan:

* **Objek umum:** peti biasa, peti senjata (untuk peti senjata awal dan peti senjata tetap), peti persediaan, peti Secret Mission, checkpoint, pintu tersembunyi Secret Mission, pintu arena boss, tuas, panel puzzle, generator, keycard, dan fuse.
* **Rintangan** sebagai sprite terpisah, lengkap dengan keadaan tanda dan aktif (GDD 5.3): duri, lubang, reruntuhan jatuh (retak, jatuh, hancur), aliran listrik (padam, memercik, aktif), gas beracun (kabut dan semburan), turret (diam, lampu merah, menembak, hancur, mati), dan platform bergerak.
* **Penghalang arena boss:** mobil terbalik di Ruined City, mesin di Abandoned Factory, dan pilar di area lain.
* **Arena Core Sentinel:** panel lantai listrik (padam, memercik, aktif) dan dudukan turret di dinding.
* **Pembeda peti:** peti biasa memakai kotak amunisi militer hijau dari sheet Ruined City, peti persediaan memakai *Armored Crate* dari sheet The CORE Facility, peti Secret Mission berwarna khusus dan bercahaya, dan peti senjata memakai satu desain yang sama.
* **Panel cutscene:** 4 panel pembuka dan 5 panel ending dengan penyintas digambar sebagai siluet (GDD Story Synopsis).

## 6. Ikon dan Elemen UI

Gaya UI ada di GDD 7.5, dan tata letak setiap layar ada di GDD 6. Ikon berukuran 32 × 32 px.

* Ikon setiap senjata: machete, dagger, tongkat besi, pistol, shotgun, rifle, Wasteland Shotgun, Thunder Launcher, dan CORE Rifle.
* Ikon setiap jenis amunisi, medkit, granat, keycard, fuse, dan nyawa.
* Penanda tombol "[E]" di atas objek, petunjuk tombol di awal Ruined City, petunjuk Soldier bantuan, dan teks "[Spasi] Lewati" di cutscene.
* Bar HP pemain, bar HP boss, serta bar progres reload dan medkit.

## 7. Format File dan Penamaan (usulan)

* **SFX:** WAV, mono, durasi pendek.
* **BGM:** OGG agar ukuran kecil, dengan titik loop yang mulus.
* **Penamaan file:** `kategori_nama_varian`, misalnya `sfx_shotgun_fire_01`, `bgm_ruined_city_loop`, `spr_nova_run`.

## 8. Status Aset (berdasarkan Koleksi Aset)

| Kelompok | Sudah ada (concept/sheet) | Belum ada |
| ----- | ----- | ----- |
| Karakter | Rex, Nova, Kai (turnaround, portrait, sprite reference) | Sprite sheet animasi in-game |
| Musuh | Mutant, Dominion Soldier | **Robot, Monster** |
| Boss | The Mutated Brute, Iron Beast, The Mutant Guardian, The Commander | **Core Sentinel** |
| Senjata | Machete, Pistol, Shotgun, Rifle, Wasteland Shotgun, Thunder Launcher, CORE Rifle | **Dagger, tongkat besi/baseball**, granat, medkit |
| Lingkungan | 4 sheet area: parallax 3 lapis, terrain, platform, modular objects, dekorasi | Tileset **Secret Mission** (versi gelap dari tiap area), **checkpoint**, **peti senjata**, **peti Secret Mission**, sprite rintangan, penghalang arena selain mobil |
| Cutscene | — | 4 panel pembuka dan 5 panel ending |
| UI | — | Seluruh layar UI, ikon HUD, dan penanda [E] |
| Audio | 18 aset: tembakan pistol, shotgun, rifle, launcher; melee swing dan hit; player hit dan death; enemy hit dan death; boss roar, attack, special; explosion; dash; double jump; alarm; button click | **Semua BGM**, dan SFX lompat, mendarat, reload, ganti senjata, peti, ambil item, medkit, checkpoint, listrik, gas, reruntuhan, turret, pintu, radio Soldier, shield Robot, dan notifikasi UI |

**Sumber aset:** karakter, musuh, dan boss digambar sendiri dari concept art. Lingkungan umum dan SFX boleh memakai aset gratis berlisensi CC0, dengan sumber dan lisensinya dicatat.

## 9. Prioritas Aset untuk MVP

MVP mengikuti GDD Design Guidelines: satu level, satu boss, satu Secret Mission, dan satu Unique Weapon.

1. Satu karakter lengkap dengan semua animasi di 2.1 (saran: Rex, karena machete sudah ada di weapon sheet).
2. Tileset Ruined City dan latar belakangnya.
3. Mutant dan Dominion Soldier, termasuk animasi mengamuk dan memegang radio.
4. The Mutated Brute.
5. Tileset Secret Mission Ruined City dan Wasteland Shotgun.
6. Peti, checkpoint, duri, lubang, reruntuhan jatuh, dan mobil penghalang di arena boss.
7. HUD, Inventory, Pause, Game Over, Area Result, dan penanda [E].
8. 3 BGM (Main Menu, Ruined City, Boss Battle) dan SFX dasar. Sebagian sudah ada (tembak, melee, terkena, mati, UI). Yang masih perlu dibuat: lompat, reload, peti, checkpoint, radio Soldier, dan reruntuhan.

Keputusan terbuka yang berkaitan dengan aset dicatat di PRD bagian 11 (Keputusan Terbuka).
