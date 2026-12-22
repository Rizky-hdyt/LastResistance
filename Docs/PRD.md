# PRODUCT REQUIREMENT DOCUMENT (PRD) – LAST RESISTANCE

**Versi Final · Kelompok 6**

| Item | Keterangan |
| ----- | ----- |
| Acuan utama | Game Design Document (GDD) terbaru. GDD tetap menjadi sumber kebenaran. Jika PRD dan GDD berbeda, ikuti GDD |
| Dokumen pendukung | Tabel Data, Level Design Document, Art & Audio Guide, Koleksi Aset Last Resistance |
| Menggantikan | PRD versi lama dan PRD v2 |
| Status proyek | Pre-Production |
| Nilai angka | Semua angka adalah **nilai awal untuk playtest**. Angka rinci ada di Tabel Data |
| Revisi 21 November 2026 | PRD dirampingkan agar tidak mengulang GDD. Aturan permainan diganti peta fitur yang menunjuk ke bagian GDD, dan PRD kini memegang satu daftar keputusan terbuka untuk semua dokumen. Revisi berikutnya di hari yang sama: Unity 6.6, resolusi mengikuti laptop (minimal 1280 × 720), mini boss Core Sentinel, peran ketiga Unique Weapon, titik lemah boss, jumlah musuh panggilan, nama Secret Mission, sumber aset, dan isi peti setelah Game Over |

**Cara membaca rujukan:** huruf dan angka (misalnya A.8 atau C.4) adalah bagian elemen formal dan dinamika di GDD. Angka saja (misalnya 4.1 atau 9.3) adalah bagian Design Document di GDD.

---

## 1. Ringkasan Produk

Last Resistance adalah game 2D Action Platformer / Run-and-Gun bertema post-apocalyptic untuk PC. Pemain menembus kota, pabrik, dan zona mutasi untuk menghentikan The Dominion, sambil mengatur senjata dan item yang terbatas dan berlomba dengan waktu. Fitur utama ada di GDD Key Features, dan spesifikasi teknis ada di GDD Technical Specs.

## 2. Target Pemain dan Pengalaman

* **Target pemain:** pemain PC yang menyukai game aksi platformer dan run-and-gun klasik, serta pemain yang suka mengejar waktu tercepat (speedrun ringan).
* **Pengalaman yang ingin dicapai:** tegang tetapi adil. Pemain selalu tahu kenapa ia terkena damage, selalu punya pilihan (senjata, item, dan risiko eksplorasi), dan ingin mencoba lagi untuk memperbaiki waktu.
* **Durasi:** target durasi setiap area ada di GDD 9.6.

## 3. Peta Fitur

Aturan setiap fitur ditulis di GDD. Tabel ini hanya menunjukkan letak aturannya dan apakah fitur itu masuk MVP.

| Fitur | Masuk MVP | Aturan di GDD | Rincian lain |
| ----- | ----- | ----- | ----- |
| Cerita, cutscene, dan ending | Tidak | B.5, Story Synopsis, 3.2 | Art & Audio Guide 5 (panel cutscene) |
| Karakter Rex, Nova, Kai | 1 karakter dulu | B.4, Game Elements, 4.1, 4.2 | Tabel Data 1, 2 |
| Gerak, lompat, dash, double jump | Ya | 4.1, 9.1 | Tabel Data 1 |
| Melee | Ya | A.4, 4.1 | Tabel Data 2 |
| Senjata tembak, bidik, reload, rarity | Ya | A.4, 4.1 | Tabel Data 3 |
| Granat dan medkit | Ya | A.4, 4.1, 4.3 | Tabel Data 1, 4 |
| Storage 6 slot dan inventory | Ya | A.4, A.5, 6.6 | — |
| Peti dan drop | Ya | 4.3, 9.3 | Tabel Data 5 |
| Nyawa, checkpoint, respawn, dan Game Over | Ya | A.8, 2, 9.2, 6.10 | — |
| Musuh dan kemampuan tersembunyi | Mutant dan Soldier | 5.1 | Tabel Data 6 |
| Boss | The Mutated Brute | Game Elements, 5.2, 9.5 | Level Design Document 1.4, Tabel Data 7 |
| Rintangan dan puzzle | Duri, lubang, duri jatuh | 5.3 | Tabel Data 8, Level Design Document |
| Secret Mission dan Unique Weapon | Gorong-gorong Bawah Kota dan Wasteland Shotgun | A.7, 4.1, 9.4 | Level Design Document 1.3 |
| Level | Ruined City | Game Levels, C.4, 9 | Level Design Document |
| Kontrol | Ya | 6.1 | — |
| UI | HUD, Inventory, Pause, Game Over, Area Result | 6 | Art & Audio Guide 6 |
| Timer dan Ranking | Timer area | A.8, 6.12 | — |
| Visual | Aset MVP | 7 | Art & Audio Guide |
| Audio | 3 BGM dan SFX dasar | 8 | Art & Audio Guide |

## 4. Technical Scope

### 4.1 Scene

```
SplashScreen         (layar pembuka dan loading, GDD 6.14, scene pertama di Build Settings, usulan scene sendiri, 22 Desember 2026)
MainMenu             (Start Game langsung ke LevelSelect; UsernameInput dan CharacterSelect dihapus 13 Desember 2026)
LevelSelect          (Pilih Arena / menu map, GDD 6.13)
Cutscene_Opening     (dihapus 14 Desember 2026: Ruined City langsung dimulai)
Level1_RuinedCity
Secret1_ShelterB12
Level2_Factory
Secret2_HiddenArmory
Level3_ContaminatedZone
Secret3_CoreLaboratory
Final_CoreFacility   (disembunyikan dulu 14 Desember 2026: game cukup 3 map, Contaminated Zone → Ending)
Cutscene_Ending
Ending               (layar Ending, GDD 6.11, usulan scene sendiri, 9 Desember 2026)
Ranking
```

Area Result, Game Over, Pause, Inventory, dan Settings dibuat sebagai panel UI di dalam scene level. Nama scene Secret Mission mengikuti nama di GDD A.7. **Usulan (Tahap 4b, 9 Desember 2026):** Shelter B-12 dibangun di dalam scene Level1_RuinedCity (LDD 1.3) agar kondisi level dan timer tetap utuh; jika disetujui, tiga scene Secret Mission di atas tidak dipakai dan Secret Mission ikut scene level-nya.

### 4.2 Main Systems

Player Controller (movement, jump, coyote time, jump buffer, dash) · Combat System (melee, ranged, aim ke arah kursor) · Weapon System dan Weapon Swap · Ammo dan Reload System · Health System · Lives dan Checkpoint System · Respawn dan Area Reset System · Enemy System dan Hidden Skill · Boss System (fase dan telegraph) · Inventory dan Storage System · Pickup, Chest, dan Drop System · Interaction Prompt ([E]) · Trap System · Puzzle System · Secret Mission System · Timer System · Ranking (penyimpanan lokal) · Settings (audio, tampilan, key rebinding) · Cutscene (bisa dilewati dengan Spasi) · UI System · Scene Management · Camera (Pixel Perfect, 640 × 360)

## 5. MVP

Versi pertama yang harus bisa dimainkan:

1. Satu karakter (saran: Rex, karena aset machete sudah ada) dengan movement, jump, dan kamera
2. Melee
3. Shooting dengan bidik ke arah kursor dan reload
4. 2 weapon slot dan weapon swapping
5. Basic enemy: Mutant dan Dominion Soldier, termasuk kemampuan tersembunyinya
6. HP, damage, dan kebal setelah terkena serangan
7. Item storage 6 slot, peti senjata awal, peti senjata tetap (rifle), dan peti biasa
8. Basic trap: duri, lubang, duri jatuh
9. Nyawa, checkpoint, respawn, dan Game Over
10. Satu level: Ruined City
11. Satu boss: The Mutated Brute
12. Satu Secret Mission dan satu Unique Weapon: Shelter B-12 dan Wasteland Shotgun dengan efek dorong
13. Timer area
14. HUD (termasuk penanda [E] dan petunjuk tombol), Inventory, Pause, Game Over, dan Area Result
15. Kondisi menang dan kalah

Setelah MVP berhasil, dua karakter lain ditambahkan, lalu game dikembangkan menjadi 3 level dan Final Area.

## 6. Development Priority

| Phase | Isi |
| ----- | ----- |
| 1. Core Movement | Player → Movement → Jump → Camera |
| 2. Combat | Melee → Shooting → Aim → Weapon Slot → Weapon Swap → Ammo → Reload |
| 3. Enemy | Basic Enemy → Damage → Death → Hidden Skill |
| 4. Level | Platform → Trap → Checkpoint → Lives dan Respawn → Puzzle → Environment |
| 5. Boss | Boss → Attack Pattern → Phase → Boss Defeat |
| 6. Secret | Clue → Secret Area → Unique Weapon |
| 7. Inventory | Item → Storage → Peti dan Pickup → Drop/Use |
| 8. UI | HUD → Inventory → Pause → Area Result → Game Over |
| 9. Meta | Username → Character Select → Timer → Ranking → Settings |
| 10. Content | Level 1 → Level 2 → Level 3 → Final Area |
| 11. Polish | Audio → Animation → Effects → Bug Fix → Balancing |

## 7. Kriteria Keberhasilan Playtest

MVP dianggap layak dikembangkan lebih lanjut jika saat playtest:

* Pemain baru bisa menyelesaikan Ruined City tanpa penjelasan lisan dari tim.
* Pemain memahami kenapa ia terkena damage dan kehilangan nyawa.
* Pemain bisa menghindari setiap serangan The Mutated Brute setelah melihatnya 1–2 kali.
* Pemain menghadapi minimal satu keputusan storage atau senjata selama level.
* Sebagian pemain menemukan Secret Mission dari petunjuk lingkungan tanpa diberi tahu.
* Pemain bisa menghadapi Soldier bantuan di Ruined City tanpa merasa tidak adil.
* Waktu penyelesaian Ruined City mendekati target durasi di GDD 9.6.
* Tidak ada bug yang membuat pemain terjebak (soft-lock), terutama pada respawn, Game Over, dan storage penuh.

Angka yang terasa terlalu mudah atau terlalu sulit diubah di Tabel Data. Jika yang perlu diubah adalah aturan, GDD diubah lebih dulu.

## 8. Risiko dan Mitigasi

| Risiko | Mitigasi |
| ----- | ----- |
| Animasi untuk 3 karakter dengan proporsi realistis memakan waktu lama | MVP memakai 1 karakter dulu. Animasi lain menyusul setelah gameplay inti berjalan |
| Concept art sangat detail, sulit dijadikan sprite 64 px | Sprite digambar ulang lebih sederhana dengan palet yang sama, mengikuti In-game Sprite Reference |
| Bidik ke segala arah butuh animasi lengan yang berputar | Badan atas dan lengan dibuat terpisah dari kaki, atau memakai 8 arah bidik (Art & Audio Guide 2.1) |
| Boss terlalu besar untuk layar 640 × 360 | Tinggi boss dibatasi 240 px (GDD 7.2) dan arena boss minimal 40 tile (GDD 9.5) |
| 5 Soldier bantuan terlalu berat untuk level pertama | Bantuan baru muncul di S5 (ujian gabungan), dengan petunjuk sekali tampil dan titik masuk yang tetap (Level Design Document 1.2). Jika masih terlalu berat, jumlahnya diturunkan (GDD 5.1) |
| Versi Unity berbeda antar anggota tim | Semua memakai Unity 6.6 dengan nomor patch yang sama dan tidak upgrade di tengah pengerjaan (GDD Technical Specs) |
| Sistem respawn dan reset area rumit dan rawan bug | Dibuat dan diuji lebih awal (Phase 4) sebelum konten bertambah |
| Scope terlalu besar untuk proyek mahasiswa | Ikuti urutan MVP dan batas scope. Level 2, Level 3, dan Final Area hanya dikerjakan setelah MVP berjalan |
| Aset audio belum lengkap | Prioritaskan SFX yang dibutuhkan MVP dan 3 BGM dulu |

## 9. Batas Scope

Batas scope mengikuti GDD: Design Document 1 (Scope tetap kecil), C.2 (tanpa toko dan mata uang), dan A.8 (revisi 9 Desember 2026: hanya Time Record, Ranking, dan progres arena per username + karakter yang disimpan; tidak ada simpan di tengah area). Inventory juga dijaga sederhana, sebatas storage 6 slot dan 2 slot senjata tembak (A.4). Ide di luar batas ini hanya boleh diajukan sebagai usulan.

## 10. Definition of Done

Game dianggap selesai jika pemain dapat:

* Membuka menu map dari Start Game dan memilih arena yang sudah terbuka (revisi 13 Desember 2026)
* Bergerak, melompat, dan memakai kemampuan karakter
* Memakai melee, senjata tembak, granat, dan medkit
* Membawa maksimal 2 ranged weapon, menukarnya, dan reload
* Mengelola storage 6 slot, membuka peti, dan membuang item
* Melawan keempat jenis musuh beserta kemampuan tersembunyinya
* Menghadapi rintangan dan menyelesaikan puzzle
* Kehilangan nyawa, respawn di checkpoint, dan mengalami Game Over sesuai aturan
* Menemukan Secret Mission dan mendapatkan Unique Weapon
* Mengalahkan semua boss, termasuk mini boss Core Sentinel dan The Commander
* Melihat cutscene penghancuran CORE SYSTEM dan ending, atau melewatinya dengan Spasi
* Melihat Time Record per area dan total di Ranking lokal

## 11. Keputusan Terbuka

Daftar ini adalah satu-satunya daftar keputusan terbuka. Dokumen lain cukup merujuk ke sini. Nomor lama dipertahankan agar rujukan tidak berubah; butir yang sudah tidak berlaku atau sudah diputuskan tetap dicatat.

1. ~~Pembagian serangan per fase dan titik lemah Iron Beast dan The Mutant Guardian.~~ **Tidak berlaku** (revisi 9 Desember 2026: boss per area dihapus).
2. ~~Angka serangan boss selain The Mutated Brute, termasuk Core Sentinel.~~ **Tidak berlaku**, diganti butir 8.
3. Kode warna final setiap area. Level 2, Level 3, dan Final Area saat ini memakai tile dan latar placeholder buatan sendiri dengan warna GDD 7.3, sampai tim memilih aset.
4. ~~Letak peti shotgun di Abandoned Factory.~~ **Tidak berlaku** (revisi 9 Desember 2026: senjata tetap per karakter, peti senjata dihapus).
5. Nomor patch lengkap Unity 6.6 (6000.6.x) yang dipasang tim (GDD Technical Specs).
6. ~~Layar Pilih Arena (T1).~~ **Diputuskan 9 Desember 2026**, sudah dibuat (GDD 6.13, scene LevelSelect).
7. ~~Simpan progres arena (T2).~~ **Diputuskan 9 Desember 2026**, GDD A.8 direvisi dan sudah dibuat.
8. **Sprite, nama, dan serangan boss final** (GDD 5.2). Arena di Final_CoreFacility sudah siap, dan alur menang (timer, Ranking, cutscene ending, layar Ending) sudah dibuat. Yang menunggu hanya boss-nya. **17 Desember 2026:** sheet The Commander buatan tim (85 px) dan map The CORE Facility baru sudah diimpor; pola serangan, angka, dan pemasangannya menunggu The CORE Facility dimunculkan lagi (game tetap 3 map).
9. **(usulan, 9 Desember 2026)** Secret Mission dibangun di dalam scene level-nya, bukan scene terpisah (4.1, LDD 1.3, 2.3, 3.3).
10. **(usulan, 9 Desember 2026)** Rancangan Abandoned Factory, Contaminated Zone, dan Final Area di LDD 2–4, termasuk jenis puzzle dan letak musuh.
11. **(usulan, 9 Desember 2026)** Layar Ending sebagai scene sendiri (`Ending`) setelah `Cutscene_Ending`. Panel cutscene ending memakai ulang gambar cutscene pembuka sampai ada gambar The Commander.
12. BGM untuk The CORE Facility, boss final, dan ending. Abandoned Factory, Contaminated Zone, dan ketiga boss area sudah punya musik sendiri (22 Desember 2026, CC0); pilihan lagunya disetujui setelah didengar pada 23 Desember 2026.
13. **(usulan, 22 Desember 2026)** Layar pembuka dan loading sebagai scene sendiri (`SplashScreen`) sebelum `MainMenu`, dengan lama waktu di Tabel Data 13. Logo Unity bawaan masih tampil sebelum layar ini di hasil build; apakah dimatikan, belum diputuskan.

## 12. Perubahan dari PRD Lama

| Topik | PRD lama | PRD final (mengikuti GDD) |
| ----- | ----- | ----- |
| Secret Mission | Top-down 2D | Side-scrolling dengan ruangan tertutup dan bercabang (GDD A.7) |
| Kemampuan Nova | Lebih cepat, lompat lebih tinggi | Dash dan double jump (GDD B.4) |
| Kai | Movement lebih lambat | Tidak ada penalti movement, damage dan jangkauan lebih besar (GDD B.4) |
| Melee | Parang, pisau, atau kapak | Rex machete, Nova dagger, Kai tongkat besi/baseball (GDD 4.1) |
| Medkit | Sekitar 1 detik | 3 detik, bisa sambil bergerak pelan, batal jika terkena serangan (GDD A.4) |
| Kontrol | Keyboard | Keyboard dan mouse, dengan cadangan keyboard (GDD 6.1) |
| Senjata awal | Tidak dijelaskan | Hanya melee, pistol dari peti setelah rintangan pertama (GDD A.4) |
| Drop | Tidak dijelaskan | Persediaan utama dari peti. Hanya Soldier yang bisa drop (GDD 4.3) |
| Nyawa dan checkpoint | Tidak ada | 3 nyawa per area, checkpoint, dan aturan respawn (GDD A.8) |
| Serangan boss | Daftar awal (missile, shield, underground attack, dan lainnya) | Mengikuti concept art boss (GDD Game Elements) |
| Time Record | Berhenti saat final boss kalah | Split time per area dan total, Ranking lokal Top 10 (GDD A.8) |
| Pause | Ada Restart | Lanjutkan, Settings, Main Menu tanpa Restart (GDD 6.7) |
| Main Menu | Ada Character Select | Start Game → Username → Pilih Karakter (GDD 3.1) |
| Trap | Termasuk mine dan ledakan kendaraan | Duri, lubang, duri jatuh, listrik, gas beracun, turret (GDD 5.3) |
| Cerita | Tiga orang dipilih | Pemain memilih satu karakter, dan cerita sama untuk ketiganya (GDD B.5) |
| Ukuran dan metrik | Tidak dijelaskan | Resolusi, ukuran sprite, dan metrik lompat (GDD Technical Specs, 7.2, 9.1) |

## 13. Core Identity

> **"Fight smart, manage your gear, and survive the ruins."**

Pemain tidak hanya menembak semua musuh, tetapi juga memilih senjata yang dibawa, kapan memakai melee, cara menghemat amunisi, item apa yang disimpan di slot terakhir, dan kapan mengambil risiko memburu Secret Mission sambil dikejar waktu.
