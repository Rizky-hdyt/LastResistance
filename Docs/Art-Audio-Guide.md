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
| Rex | **Sprite ronde 2** (buatan tim, 13 Desember 2026), `Art/Characters/Rex/Ronde2`, frame 96 × 96, tinggi 64 px, kaki di baris bawah | **Rifle** (revisi 13 Desember 2026, sesuai senjata di sprite; sebelumnya shotgun) | Pukul popor (6 frame) |

**Revisi 13 Desember 2026:** karakter hanya Rex. Kai, sheet Raider_1 dan Raider_2, serta animasi Rex craftpix lama dihapus dari proyek. Rex punya pose tembak 5 arah (atas, serong atas, depan, serong bawah, bawah di udara) dari sheet tembak 4 arah dan lari tembak 4 arah ronde 2; kilatan di sheet lari dibuang karena kilatan dipasang PlayerGun saat menembak.

~~Raider_3 (pemukul bat) dipakai sebagai **NPC penyintas** (GDD 5.4), dengan warna berbeda di tiap area.~~ **Revisi 13 Desember 2026 malam:** NPC dihapus dulu dari level dan sheet Raider_3 dihapus dari proyek. Sprite NPC baru dibuat tim menyusul.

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

**Rex sejak 13 Desember 2026 (sprite ronde 2, `AgentScripts/BuildSpriteRonde2.cs`):** diam 4, lari 8, lompat 4 (frame 1–2 naik, 3 turun, 0 jongkok dipakai untuk medkit), pukul popor 6, tembak 4 (kilatan di frame 1), isi peluru 6, kena serangan + mati 8 (frame 0–1 kena serangan, bangun = mati dibalik), panjat 4, dan **lari membidik** 8 (dibuat dari lari tembak depan dengan kilatan dibuang, karena kilatan berasal dari PlayerGun saat menembak). Lempar granat sementara memakai frame pukul popor 1–3. Tembak serong atas, ke atas, serong bawah, dan tembak 4 arah tidak dipakai (GDD A.4: tembakan horizontal). Catatan pembuat sheet: langkah lari frame 5–8 mengulang kaki yang sama dengan frame 1–4.

## 3. Musuh

Perilaku dan tanda kemampuan tersembunyi ada di GDD 5.1, angkanya di Tabel Data.

| Musuh | Sprite | Animasi yang dipakai |
| ----- | ----- | ----- |
| Zombie Man | **Sprite ronde 2** (13 Desember 2026), `Art/Enemies/Zombies/Ronde2`, 96 × 96, tinggi 60 px | Diam 4, jalan 8, serang 6 (frame 0–1 ancang-ancang, 2–4 terjangan), kena serangan + mati 8 |
| Zombie Woman | Tidak dipakai dulu (revisi 13 Desember 2026 malam; sheet craftpix dihapus) | — |
| Wild Zombie | Tidak dipakai dulu (revisi 13 Desember 2026 malam; sheet craftpix dihapus) | — |
| Soldier | **Sprite ronde 2** (13 Desember 2026), `Art/Enemies/Soldiers/Ronde2`, 96 × 96, tinggi 64 px | Diam 4, jalan 8, tembak 4 (frame 0 bidik, 1–3 tembak), kena serangan + mati 8. Belum ada pose radio, sementara memakai pose diam |
| Soldier cepat | Tidak dipakai dulu (revisi 13 Desember 2026 malam; sheet Soldier_2 dihapus) | — |
| Soldier granat | Tidak dipakai dulu (revisi 13 Desember 2026 malam; sheet Soldier_3 dihapus) | — |

## 4. Boss Final

Hanya ada satu boss, di arena The CORE Facility (GDD 5.2). **Sprite belum dipilih** (PRD 11 butir 8). **17 Desember 2026:** sheet The Commander buatan tim (85 px, 8 sheet: diam, jalan, tembak, lontar, terjang, hantam, serangan khusus Core Overload, kena serang/mati) sudah diimpor di `Art/Bosses/TheCommander`, tetapi belum dipakai karena The CORE Facility masih disembunyikan. Syarat sprite:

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
* **Bintik, dither, dan cahaya map (revisi 14 dan 23 Desember 2026, permintaan tim):** `AgentScripts/HaluskanCahaya.cs` merapikan layer map revisi 5 dan frame objek hidup, per piksel asli (gambar paket 2x: 1 piksel asli = blok 2 × 2). Urutannya: (1) piksel cahaya setengah transparan yang terang diratakan dengan blur kecil dan dipudarkan (alpha × 0,6); (2) dither dipisah menjadi warna dasar dan warna cahaya, lalu digabung menjadi pita rata 4 tingkat, jadi gambar di bawah berkas cahaya tetap tajam; (3) bintik tunggal dan noda 1–3 piksel di permukaan rata disamakan dengan sekitarnya. Yang tidak diubah: bintang, tulisan dan lambang, LED dan jendela menyala, deretan paku, kisi, rantai, pagar kawat, garis tipis. Jala hijau di perancah Kota dihapus karena hanya berupa titik lepas (`TitikLepas`). Papan nama yang hurufnya sendiri berdither didaftarkan di `PapanNama` dalam skrip. Pratinjau tanpa mengubah aset: `Run("pratinjau", "Lab/layer")` ke `Logs/map`; pasang: `Run("pasang")`. Gambar asli disimpan di `_TinjauMap/cahaya_asli` dan selalu menjadi titik awal; jalankan ulang setelah menyalin file paket baru, lalu `RapikanUI` "gambar" agar gambar kartu di Pilih Map (176 × 80 px) ikut diperbarui. `BuildLayarMenu.GambarKecil` sekarang hanya memotong kartu Core Facility yang disembunyikan. Map Core dan sprite sheet pintu/palka tidak diproses.
* **Panel cutscene:** 4 panel pembuka (cutscene pembuka dihapus 14 Desember 2026; gambarnya tetap dipakai ending) dan 5 panel ending (GDD Story Synopsis). Panel ending sementara memakai ulang gambar cutscene pembuka sampai ada gambar boss final dan jembatan runtuh.

## 6. Ikon dan Elemen UI

Gaya UI ada di GDD 7.5, dan tata letak setiap layar ada di GDD 6. Ikon berukuran 32 × 32 px.

* Ikon shotgun dan rifle (dengan label tingkat Common, Uncommon, Rare), kit upgrade, amunisi biasa, Amunisi Kejut, Amunisi Listrik, Amunisi CORE, medkit, granat, kunci gerbang, fuse, keycard, dan nyawa.
* Penanda tombol "[E]", petunjuk tombol di awal Ruined City, petunjuk Soldier bantuan, dan teks "[Spasi] Lewati" di cutscene.
* Bar HP pemain, bar HP boss, serta bar progres reload dan medkit.
* **Revisi 23 Desember 2026 (GDD 7.5):**
  * Semua layar dan HUD ditata oleh satu skrip, `AgentScripts/RapikanUI.cs` ("semua" atau satu bagian, misalnya "menu"). Skrip lama (`BuildMenuKit`, `BuildLayarMenu`, `BuildHudKit`, `BuildInventory`, `BuildEnding`) menimpa tampilan baru, jadi tidak dijalankan lagi. Bila terpaksa, jalankan `RapikanUI` "semua" sesudahnya.
  * Tiga font di `Art/UI/Fonts`: `LR_Pixel` (tebal, 7 px: label, tombol, angka), `LR_Tipis` (tipis, 7 px: keterangan), dan `LR_Judul` (15 px: judul). Bentuk hurufnya ada di `AgentScripts/huruf/huruf.js`, lalu dipasang `AgentScripts/BuatHuruf.cs`.
  * Setiap `Text` wajib punya komponen `PixelText` di atas `Shadow`, supaya hurufnya tepat di kisi piksel.
  * Gambar kit ada di `Art/UI/Skin/HudKit` (tutup tombol, panel padat, ikon judul, gradasi). Gambar kartu map `Thumb_*.png` berukuran 176 × 80 px, dipotong dari map oleh `RapikanUI` "gambar". Jalankan lagi setelah gambar map berubah.
  * Periksa hasilnya di Play mode: `AgentScripts/FotoLayar.cs` (foto dan pemeriksaan tata letak) dan `AgentScripts/UjiNavigasi.cs` (semua tombol dengan keyboard dan mouse).

## 7. Format File dan Penamaan (usulan)

* **SFX:** WAV, mono, durasi pendek. Klip tembakan dan kena sejak 23 Desember 2026 diimpor sebagai PCM tanpa normalisasi, karena keras-lembutnya sudah disetel saat dibuat.
* **BGM:** OGG agar ukuran kecil, dengan titik loop yang mulus.
* **Penamaan file:** `kategori_nama_varian`, misalnya `sfx_shotgun_fire_01`, `bgm_ruined_city_loop`. File dari paket craftpix tetap memakai nama aslinya di dalam folder per sprite.

## 8. Status Aset

| Kelompok | Sudah ada | Belum ada |
| ----- | ----- | ----- |
| Karakter | Rex (sprite ronde 2) | Frame lempar granat dan pakai medkit; **sprite NPC penyintas** (13 Desember 2026) |
| Musuh | Zombie Man dan Soldier (sprite ronde 2). Sprite craftpix musuh dihapus 13 Desember 2026 | Sprite jenis musuh lain jika tim memakainya lagi |
| Boss | Boss area uji coba: **Satpam Mutan** (Level 1, `Art/Bosses/SatpamMutan`, frame 192 × 128, tinggi 96 px, 7 animasi) dan **Sang Jagal** (Level 2, `Art/Bosses/SangJagal`, frame 192 × 128, cambuk rantai 288 × 128, tinggi 99 px), 14 Desember 2026. **Ronde 3** (`Assets/hasil_rapi_ronde3.zip`, 14 Desember 2026): Satpam Mutan seluruhnya ronde 3; Sang Jagal ronde 3 untuk diam, cakar, ludah, terjang (siap, lari, tabrak, pusing), dan lompat-hantam, sedangkan jalan, cambuk rantai, aum, sakit, dan mati tetap v2 (belum ada di ronde 3; tinggi patokan sama, 99 px). Efek ronde 3 di `Art/Bosses/Efek` (frame 192 × 128): debu 8 frame (1–4 gumpalan, 5–8 jejak lari; pivot bawah), cakar Jagal 6 frame (3 tebasan × 2 frame; pivot tengah), sulur Satpam 6 frame (pivot bawah). Impor: `AgentScripts/ImporBossBaru.cs` lalu BuildUjiMap. **Revisi 17 Desember 2026 (menggantikan ronde 3):** keempat boss dibuat ulang setinggi 84–85 px, palet master 51 warna (`Assets/02_palet_master.png`, outline #1B1A20), frame 192 × 128 (rantai Jagal 288 × 128), pivot tengah bawah: Satpam Mutan 8 sheet (`Art/Bosses/SatpamMutan`, + serangan khusus erupsi sulur), Sang Jagal 17 sheet (`Art/Bosses/SangJagal`, + serangan khusus sembur limbah), **SUBJECT-07** 8 sheet (`Art/Bosses/Subject07`; sheet sembur punya sprite tambahan `subject07_sembur_bulan` = proyektil bulan sabit), **The Commander** 8 sheet (`Art/Bosses/TheCommander`, diimpor saja). Busur tebasan sudah tergambar di sheet, jadi efek sulur Satpam dan cakar Jagal ronde 3 tidak dipakai. Map The CORE Facility baru (koridor 2880 × 540 + ruang boss 960 × 540, 4 layer + `collision.json`) di `Art/Environment/Maps/Core`, diimpor saja. Sheet lama di `_Cadangan/BossLama_16Des`. Impor dan pasang: `AgentScripts/PasangBossBaru.cs`. **Dirapikan 17 Desember 2026** (`AgentScripts/RapikanSheetBoss.cs`, sheet sebelum rapi di `_Cadangan/BossSebelumRapi_17Des`): bintik lepas dan titik terang 1 px dihapus, piksel acak di badan diganti warna mayoritas, tepi siluet = outline #1B1A20 (bagian setipis 1–2 px tidak diubah), nada dengan luminans > 0,40 turun satu tingkat di ramp palet; warna aksen dan mustard dilindungi. **Revisi 22 Desember 2026:** Satpam Mutan memakai versi pentungan, 118 px, frame 192 × 160, 10 sheet di `Art/Bosses/SatpamMutan/Pentungan` (sumber `Assets/Boss_Marah_Sheet1_sampai_5.zip`, 35 warna dipetakan ke palet master). Dibuat dan dipasang `AgentScripts/PasangSatpamPentungan.cs`; sheet Satpam 84 px tidak dipakai lagi di Level 1. Frame kena serang (sheet 4, frame 1–4) belum dipakai. **Revisi 23 Desember 2026:** Sang Jagal memakai versi v4 (zombie tukang jagal), 118 px, 12 sheet di `Art/Bosses/SangJagal/V4` (sumber `Assets/Boss_Jagal_v4_Lengkap.zip`, warna dipetakan ke palet master; bisul dan mata hijau neon menjadi kuning palet). Frame 192 × 160, lempar kait 256 × 160 (pivot x 96), lompat tebas 256 × 192, gelombang batu dan semburan tanah 64 × 64. Frame di udara diturunkan ke lantai karena lompatan digerakkan kode, dan rantai di frame lempar terjauh dipendekkan 109 px sesuai jangkauan 3 tile. Lama tiap frame mengikuti panduan paket. Dibuat dan dipasang `AgentScripts/PasangJagalV4.cs`; sheet Jagal 85 px tidak dipakai lagi di Level 2 (tinggal di scene uji `Uji_Pabrik`). Hasil rapi 17 Desember (acuan Rex/Zombie/Soldier): piksel acak 8–10% (9–12%), tepi gelap 95–99% (95–98%), kecerahan rata-rata 0,22–0,29 (0,22–0,36). Cek: `AgentScripts/AnalisisWarnaBoss.cs`. **Revisi 24 Desember 2026 (tiga serangan khusus per boss):** Satpam Mutan memakai sheet v2 (`Assets/Boss_Satpam_v2_Lengkap.zip`; gerakan biasa sama dengan sheet lama dan hanya bisulnya berganti warna, terjang tetap dari sheet lama dengan warna disamakan), + 3 sheet serangan khusus dan 5 sheet efek di folder yang sama. Sang Jagal + 3 sheet serangan khusus dan 2 sheet gelombang di `Art/Bosses/SangJagal/V5` (`Assets/Boss_Jagal_v5_Lengkap.zip`); laso kait 384 × 160 dengan pivot di seperempat lebar. SUBJECT-07 diganti versi baru 118 px, 9 sheet badan dan 6 sheet efek di `Art/Bosses/Subject07/V7` (`Assets/Boss_Lab_v7_Lengkap.zip`); sheet 84 px tidak dipakai lagi di Level 3. Semua warna dipetakan ke palet master (hijau neon menjadi hijau zaitun dan kuning pucat), lama tiap frame mengikuti panduan paket. Dibuat dan dipasang `AgentScripts/PasangBossKhusus.cs`. Paketnya tidak berisi sheet lari SUBJECT-07 (terjangnya memakai frame jalan yang dipercepat) dan tidak berisi suara (memakai suara boss, reruntuhan, dan granat yang sudah ada) | Boss final dan map Final menunggu The CORE Facility dimunculkan lagi |
| Lingkungan | Map revisi 5 Kota, Pabrik, dan Lab (14 Desember 2026) beserta objek hidup animasi 8 frame (`Maps/<map>/ObjekHidup`, dipasang `AgentScripts/BuildObjekHidup.cs`). **25 Desember 2026:** pagar depan tangga miring (`Rel_tangga_besi*.png`, `AgentScripts/PasangTangga.cs`) dan efek suasana tanpa collider (`Maps/<map>/ObjekHidup/Suasana`, `Maps/Bersama`: kipas berputar, bendera, neon korslet, cahaya alarm, bara api, gelembung tabung, debu/abu/spora, serta latar mall digelapkan; dibuat `AgentScripts/map_hidup/gambar.js` dan dipasang `AgentScripts/PasangMapHidup.cs`). Map The CORE Facility baru diimpor 17 Desember 2026 (`Maps/Core`), belum dipasang | Pemasangan map The CORE Facility (menunggu area itu dimunculkan lagi) |
| Cutscene | 4 panel pembuka; 5 panel ending dari gambar pembuka | Gambar khusus ending (boss berlutut, jembatan runtuh) |
| UI | Semua layar, ikon HUD, penanda [E] (ditata ulang 23 Desember 2026, bagian 6). Logo bergambar, bar loading, dan latar depan layar pembuka (`Art/UI/Pembuka`, 23 Desember 2026, dibuat `AgentScripts/pembuka/gambar.js`) | — |
| Audio | BGM Main Menu, Ruined City, Abandoned Factory, Contaminated Zone, dan boss area (22 Desember 2026), jingle Area Clear, SFX dasar, suara tembakan, kena, dan reload yang baru (23 Desember 2026, dibuat `AgentScripts/suara/bentuk.js`), ambience cutscene pembuka, koleksi SFX tim di `Assets/AUDIO PGIM` | **BGM The CORE Facility, boss final, dan ending** (ending sementara memakai musik Main Menu) |

**Sumber aset dan lisensi:**

* **Paket craftpix (freebie)**, menurut https://craftpix.net/file-licenses/ bagian 2, dibaca 9 Desember 2026:
  * Boleh dipakai di proyek pribadi maupun komersial, boleh diubah, dan game-nya boleh dijual.
  * Kredit tidak wajib, tetapi dihargai. Tim mencantumkannya di credits **(usulan)**.
  * Dilarang menjual atau membagikan file gambarnya (PNG, dan lainnya) secara terpisah, termasuk lewat aplikasi yang membuat file itu bisa diambil orang lain.
  * Dilarang dipakai untuk melatih AI.
  * Akibatnya, repo proyek sebaiknya tidak dibuat publik selama berisi PNG dan zip craftpix.
* **Paket audio** di `Assets/AUDIO PGIM`: Juhani Junkala (*The Essential Retro Video Game Sound Effects Collection*, menurut INFO.txt) dan Kenney (*RPG Audio*, *Impact Sounds*, menurut License.txt) berlisensi **CC0**. Boleh dipakai untuk apa saja tanpa wajib kredit.
* **Semua BGM** berasal dari OpenGameArt dan berlisensi **CC0** (dicek 22 Desember 2026). Halaman sumbernya ada di `Docs/Sumber-Audio.md`.
* **SFX sejak 17 Desember 2026:** sebagian berlisensi **CC-BY 3.0** (Michel Baradari) dan **CC-BY-SA 3.0** (Q009), jadi wajib dikreditkan. Game tidak punya layar kredit, jadi `Assets/_Project/Audio/CREDITS_AUDIO.txt` harus disertakan saat game dibagikan. Rincian per klip ada di `Docs/Sumber-Audio.md`.
* Lingkungan umum dan SFX lain boleh memakai aset gratis berlisensi CC0, dengan sumber dan lisensinya dicatat.

## 9. Prioritas Aset Berikutnya

1. Sprite boss final (penentu terakhir supaya game bisa ditamatkan).
2. BGM untuk The CORE Facility dan pertarungan boss final.
3. Tileset dan latar final Abandoned Factory, Contaminated Zone, dan The CORE Facility.
4. Frame lempar granat dan pakai medkit untuk Rex dan Kai.
5. Gambar khusus cutscene ending.

Keputusan terbuka yang berkaitan dengan aset dicatat di PRD bagian 11 (Keputusan Terbuka).
