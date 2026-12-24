# SUMBER AUDIO – LAST RESISTANCE

**Dokumen pendukung Art & Audio Guide 8 · Kelompok 6 · 26 November 2026**

Klip yang dipakai game disalin dari folder `Assets/AUDIO PGIM` ke `Assets/_Project/Audio/` dengan nama sesuai Art & Audio Guide 7 (`kategori_nama_varian`). File asli di `AUDIO PGIM` tidak diubah. Klip dipasang lewat `AgentScripts/BuildAudio.cs`, dan pemetaan efek suara ke klip ada di `Assets/_Project/Data/SoundLibrary.asset`.

## Lisensi Paket

| Paket | Pembuat | Lisensi | Bukti |
| --- | --- | --- | --- |
| The Essential Retro Video Game Sound Effects Collection [512 sounds] | Juhani Junkala | CC0 | `INFO.txt` di dalam paket |
| Impact Sounds 1.0 | Kenney (kenney.nl) | CC0 | `License.txt` di dalam paket |
| RPG Audio | Kenney (kenney.nl) | CC0 | `License.txt` di dalam paket |
| Post Apocalyptic Wastelands [Loop Ready] (BGM Ruined City) | Juhani Junkala (SubspaceAudio) | CC0 | Halaman [Horror Atmosphere](https://opengameart.org/content/horror-atmosphere) di OpenGameArt, ukuran file sama persis (dicek 22 Desember 2026) |
| `EmptyCity.ogg` (BGM Main Menu) | yd | CC0 | Halaman [EmptyCity: Background Music](https://opengameart.org/content/emptycity-background-music) di OpenGameArt, ukuran file sama persis (dicek 22 Desember 2026) |
| `Factory.ogg` (BGM Abandoned Factory) | yd | CC0 | [Factory ambiance](https://opengameart.org/content/factory-ambiance), diunduh 22 Desember 2026 |
| `Insistent.ogg` (BGM Contaminated Zone) | yd | CC0 | [Insistent: background loop](https://opengameart.org/content/insistent-background-loop), diunduh 22 Desember 2026 |
| `heavy_boss_battle_1_bpm200.ogg` (BGM boss) | MintoDog | CC0 | [Heavy Boss Battle 1](https://opengameart.org/content/heavy-boss-battle-1), diunduh 22 Desember 2026 |
| [2 High Quality Explosions](https://opengameart.org/content/2-high-quality-explosions) | Michel Baradari | **CC-BY 3.0 (wajib kredit)** | `info.txt` di dalam paket |
| [15 monster grunt/pain/death sounds](https://opengameart.org/content/15-monster-gruntpaindeath-sounds) | Michel Baradari | **CC-BY 3.0 (wajib kredit)** | Halaman OpenGameArt lewat hasil pencarian, ukuran arsip sama (794,6 KB). Paketnya tanpa berkas lisensi |
| [Q009's weapon sounds](https://opengameart.org/content/q009s-weapon-sounds) | Q009 | **CC-BY-SA 3.0 (wajib kredit, klip ubahan harus berlisensi sama)** | `readme.txt` di dalam paket dan halaman OpenGameArt lewat hasil pencarian. Sebelumnya tertulis CC-BY 3.0, itu keliru |
| [The Free Firearm Sound Library](https://opengameart.org/content/the-free-firearm-sound-library) | Ben Jaszczak, dkk. | CC0 | Halaman OpenGameArt lewat hasil pencarian |
| [Gun reload sounds](https://opengameart.org/content/gun-reload-sounds) | SpringySpringo | CC0 | Halaman OpenGameArt lewat hasil pencarian, nama dan ukuran file sama |
| [Swishes Sound Pack](https://opengameart.org/content/swishes-sound-pack) | artisticdude | CC0 | Halaman OpenGameArt lewat hasil pencarian. Sebelumnya tertulis rubberduck, itu keliru |
| [100 CC0 SFX](https://opengameart.org/content/100-cc0-sfx) | rubberduck | CC0 | Halaman OpenGameArt lewat hasil pencarian |
| [51 UI sound effects](https://opengameart.org/content/51-ui-sound-effects-buttons-switches-and-clicks) | Kenney (kenney.nl) | CC0 | `readme.txt` di dalam paket dan halaman OpenGameArt lewat hasil pencarian |
| [Monster snarls](https://opengameart.org/content/monster-snarls) (`monster-snarl-5.ogg`, `monster-snarl-attack.ogg`, `monsters-snarls-3.ogg`, `monster-snarls-2.ogg`) | Darsycho | CC0 | Halaman OpenGameArt lewat hasil pencarian, nama file sama |
| [`radio_noise_loop.wav`](https://opengameart.org/node/140843) | **Nama pembuat belum ketemu** | CC0 | Halaman OpenGameArt lewat hasil pencarian, nama file sama dan ukurannya cocok (sekitar 1,8 MB) |
| Narasi opening (versi sekarang), pesan radio The Dominion, dan seruan radio Soldier | Dibuat sendiri dengan model TTS lokal **VoxCPM2** (OpenBMB, paket Python `voxcpm` 2.0.3), dijalankan offline di laptop tim | **Apache-2.0**: boleh dipakai, termasuk untuk karya komersial | Model card Hugging Face `openbmb/VoxCPM2` |
| Narasi opening versi lama (`Voice/Raw/`, `Voice/Raw2/`) | Suara neural Microsoft Edge Read Aloud lewat pustaka npm `msedge-tts` 2.1.1 | **Perlu dicek** (syarat pemakaian layanan Microsoft). Sudah tidak dipakai game | — |
| `reload.wav`, `pickupCoin.wav` | Tidak diketahui | **Perlu dicek**. Sudah tidak dipakai game sejak 17 Desember 2026 | — |

CC0 tidak mewajibkan kredit, tetapi semua pembuatnya tetap disebut di `CREDITS_AUDIO.txt` sebagai terima kasih.

**Saat game dibagikan:** sertakan `Assets/_Project/Audio/CREDITS_AUDIO.txt` di folder game atau halaman unduhannya, karena klip CC-BY dan CC-BY-SA wajib dikreditkan dan game tidak punya layar kredit (keputusan tim, 23 Desember 2026). Jika klip diganti, ubah tabel ini dan berkas itu bersamaan.

Halaman OpenGameArt tidak bisa dibuka otomatis pada 23 Desember 2026, jadi baris "lewat hasil pencarian" sebaiknya dibuka sekali di browser sebelum game dibagikan.

## Klip Tembakan, Kena, dan Reload Sejak 23 Desember 2026

Tabel ini yang berlaku untuk klip di bawah; barisnya di dua tabel berikutnya sudah tidak sesuai. Klip dibuat dari potongan rekaman di `AgentScripts/suara/bahan/` dengan `node AgentScripts/suara/bentuk.js Assets/_Project/Audio/SFX`, lalu dipasang `AgentScripts/PasangSuaraTembak.cs` (Tabel Data 15). Semua sumbernya **CC0**.

| Sumber | File di `_Project/Audio/SFX` |
| --- | --- |
| The Free Firearm Sound Library (rekaman AK-47) | `sfx_rifle_fire_01` sampai `_05` |
| The Free Firearm Sound Library (rekaman AR-15) | `sfx_soldier_fire_01` sampai `_03` |
| Gun reload sounds, SpringySpringo | `sfx_rifle_reload_start_01`, `_insert_01`, `_done_01`, `_cancel_01`, `sfx_gun_empty_01`, `sfx_soldier_aim_01` |
| Impact Sounds, Kenney, ditambah derau buatan sendiri | `sfx_bullet_hit_01` sampai `_04`, `sfx_mutant_hit_01` sampai `_03`, `sfx_soldier_hit_01` sampai `_03`, `sfx_brute_hit_01` sampai `_03`, `sfx_player_hit_01` |
| Monster snarls, Darsycho (`monster-snarl-attack.ogg`) | `sfx_mutant_pain_01` sampai `_03` |

`sfx_pistol_reload_01` tidak dipakai lagi. Q009 (CC-BY-SA 3.0) kini hanya ada di `sfx_item_pickup_weapon_01` dan `sfx_brute_crash_01`, dan Michel Baradari (CC-BY 3.0) tidak lagi di `sfx_mutant_hit_01`. Keduanya masih dipakai di klip lain, jadi kreditnya tetap wajib.

## Klip Efek Suara Sejak 17 Desember 2026

Dibaca dari skrip pemasangnya (`InstallRealAudio.cs`, lalu `BuildArcadePixelAudio.cs`, lalu `BuildStudioArcadeAudio.cs`) dan dicocokkan dengan waktu setiap file. Semua klip dipotong serta diubah nada dan filternya. Tabel ini menggantikan baris file yang sama di "Klip yang Dipakai".

| Sumber | File di `_Project/Audio/SFX` |
| --- | --- |
| 2 High Quality Explosions, Michel Baradari (**CC-BY 3.0**) | `sfx_grenade_explode_01`, `sfx_debris_crash_01`, `sfx_brute_slam_01` |
| 15 monster grunt/pain/death sounds, Michel Baradari (**CC-BY 3.0**) | `sfx_player_death_01`, `sfx_soldier_death_01`, `_02`, `sfx_mutant_hit_01`, `sfx_mutant_death_01`, `sfx_brute_roar_01`, `_growl_01`, `_grab_01`, `_death_01` |
| Q009's weapon sounds, Q009 (**CC-BY-SA 3.0**) | `sfx_gun_empty_01`, `sfx_item_pickup_weapon_01`, `sfx_soldier_aim_01`, `sfx_brute_crash_01` |
| The Free Firearm Sound Library | `sfx_rifle_fire_01`, `sfx_pistol_fire_01`, `sfx_shotgun_fire_01`, `sfx_soldier_fire_01`, `_02` |
| Gun reload sounds, SpringySpringo | `sfx_pistol_reload_01` |
| Swishes Sound Pack, artisticdude | `sfx_melee_swing_01`, `_02`, `sfx_grenade_throw_01` |
| 100 CC0 SFX, rubberduck | `sfx_checkpoint_01`, `sfx_medkit_done_01`, `sfx_ui_gameover_01`, `sfx_brute_stomp_01` |
| 51 UI sound effects, Kenney | `sfx_ui_hover_01`, `sfx_ui_click_01`, `sfx_ui_pause_01`, `sfx_ui_resume_01` |
| RPG Audio dan Impact Sounds, Kenney | `sfx_player_jump_01`, `sfx_player_step_01` sampai `_03`, `sfx_player_land_01`, `sfx_player_hit_01`, `sfx_bullet_hit_01`, `sfx_soldier_hit_01`, `sfx_brute_hit_01`, `_step_01`, `sfx_medkit_cancel_01` |

## Klip yang Dipakai

Catatan 23 Desember 2026: untuk file SFX yang juga ada di "Klip Efek Suara Sejak 17 Desember 2026", tabel itulah yang berlaku. Baris BGM, jingle, dan file lain di bawah ini masih sesuai.

| File di `_Project/Audio` | Dipakai untuk (GDD 8) | Sumber |
| --- | --- | --- |
| `BGM/bgm_ruined_city_loop.ogg` | BGM Ruined City (loop) | `BGM/Juhani Junkala - Post Apocalyptic Wastelands [Loop Ready].ogg` |
| `BGM/bgm_main_menu_loop.ogg` | BGM Main Menu (loop) | `BGM/EmptyCity.ogg` |
| `BGM/bgm_factory_loop.ogg` | BGM Abandoned Factory (loop) | `Factory.ogg` (yd), tidak diubah |
| `BGM/bgm_contaminated_zone_loop.ogg` | BGM Contaminated Zone (loop) | `Insistent.ogg` (yd), tidak diubah |
| `BGM/bgm_boss_loop.ogg` | Musik pertarungan ketiga boss (loop) | `heavy_boss_battle_1_bpm200.ogg` (MintoDog), tidak diubah |
| `SFX/sfx_ui_area_clear_01.wav` | Jingle Area Clear | Junkala `General Sounds/Fanfares/sfx_sounds_fanfare1.wav` |
| `SFX/sfx_player_land_01.wav` | Mendarat | Junkala `sfx_movement_jump9_landing.wav` |
| `SFX/sfx_player_hit_01.wav` | Pemain terkena serangan | Junkala `General Sounds/Simple Damage Sounds/sfx_damage_hit2.wav` |
| `SFX/sfx_player_death_01.wav` | Pemain mati | Junkala `Death Screams/Human/sfx_deathscream_human1.wav` |
| `SFX/sfx_melee_swing_01.wav`, `_02` | Tebasan machete | Junkala `Weapons/Melee/sfx_wpn_sword1.wav`, `sword2.wav` |
| `SFX/sfx_melee_hit_01.ogg`, `_02` | Tebasan mengenai musuh | Kenney Impact `impactPunch_heavy_000.ogg`, `_001.ogg` |
| `SFX/sfx_pistol_fire_01.wav` | Tembakan pistol | Junkala `Weapons/Single Shot Sounds/sfx_weapon_singleshot2.wav` |
| `SFX/sfx_pistol_reload_01.wav` | Reload | `SENJATA PEMAIN/reload.wav` |
| `SFX/sfx_gun_empty_01.wav` | Magazine dan cadangan kosong | Junkala `Weapons/Out of Ammo/sfx_wpn_noammo1.wav` |
| `SFX/sfx_bullet_hit_01.wav` | Peluru mengenai tanah/dinding | Junkala `General Sounds/Impacts/sfx_sounds_impact1.wav` |
| `SFX/sfx_chest_open_01.ogg` | Membuka peti | Kenney RPG `metalLatch.ogg` |
| `SFX/sfx_item_pickup_weapon_01.wav` | Mengambil senjata | `SENJATA PEMAIN/pickupCoin.wav` |
| `SFX/sfx_checkpoint_01.wav` | Checkpoint aktif | Junkala `General Sounds/Positive Sounds/sfx_sounds_powerup2.wav` |
| `SFX/sfx_mutant_alert_01.wav` | Mutant mulai mengejar | `MUTANT/monster-snarl-5.ogg`, dipotong 1,2 detik (bagian 4,29–5,49 detik) |
| `SFX/sfx_mutant_attack_01.wav` | Tanda serangan Mutant | `MUTANT/monster-snarl-attack.ogg`, dipotong 0,8 detik (12,87–13,67 detik) |
| `SFX/sfx_mutant_rage_01.wav` | Mutant mengamuk | `MUTANT/monsters-snarls-3.ogg`, dipotong 1,5 detik (2,99–4,49 detik) |
| `SFX/sfx_mutant_hit_01.wav` | Mutant terkena serangan | Junkala `General Sounds/Simple Damage Sounds/sfx_damage_hit5.wav` |
| `SFX/sfx_mutant_death_01.wav` | Mutant mati | Junkala `Death Screams/Alien/sfx_deathscream_alien1.wav` |
| `SFX/sfx_ui_click_01.wav` | Klik tombol | Junkala `General Sounds/Menu Sounds/sfx_menu_select1.wav` |
| `SFX/sfx_ui_gameover_01.wav` | Jingle Game Over | Junkala `General Sounds/Negative Sounds/sfx_sounds_negative1.wav` |
| `SFX/sfx_ui_hover_01.wav` | Kursor/pilihan pindah ke tombol | Junkala `General Sounds/Menu Sounds/sfx_menu_move1.wav` |
| `SFX/sfx_ui_pause_01.wav`, `sfx_ui_resume_01.wav` | Buka dan tutup Pause | Junkala `General Sounds/Pause Sounds/sfx_sounds_pause1_in.wav`, `_out.wav` |
| `SFX/sfx_brute_roar_01.wav`, `_growl_01`, `_hit_01`, `_death_01` | The Mutated Brute: mengaum (awal pertarungan dan pindah fase), geram (tanda serangan), terkena, kalah | Klip Mutant `sfx_mutant_rage_01`, `_alert_01`, `_hit_01`, `_death_01` dengan nada diturunkan (×0,6–0,72) agar terdengar lebih besar dan berat (`AgentScripts/BuildBrute.cs`). Lisensi mengikuti klip asalnya |
| `SFX/sfx_brute_slam_01.wav`, `sfx_brute_grab_01.wav` | Ground Slam menghantam tanah, cengkeraman Grab | `sfx_grenade_explode_01` (×0,72) dan `sfx_melee_hit_01` (×0,8), nada diturunkan |
| `SFX/sfx_brute_stomp_01.wav`, `_crash_01`, `_step_01` | Hentakan kaki sebelum Charge, menabrak mobil atau dinding, langkah kaki | Kenney Impact `impactSoft_heavy_000.ogg` (×0,7), `impactMetal_heavy_000.ogg` (×0,8), `impactSoft_heavy_001.ogg` (×0,65), CC0 |
| `Voice/vo_opening_1_1.wav` … `vo_opening_4_3.wav` | Narasi cutscene pembuka, 11 kalimat (2,2–8,2 detik). **Dihapus dulu (29 Nov 2026):** dilepas dari cutscene dan folder `Voice/` dihapus dari proyek. Bisa dipulihkan dari commit `49b326e` | **VoxCPM2**. Naskah di `AgentScripts/_naskah_opening.json`.<br>Cara membuat:<br>1. Suara narator dirancang dari deskripsi (*Voice Design*: narator bercerita yang lembut, pelan, dan hangat) menjadi satu klip acuan.<br>2. Setiap kalimat dibuat utuh meniru klip acuan itu, dengan emosi per kalimat.<br>3. **Revisi nada (28 Nov):** gaya bercerita biasa dengan nada normal (tidak diberatkan) dan tempo sedang; "CORE" ditulis "Kor" agar tidak terbaca "ko-re". Setiap kalimat dibuat 5 kali dan dipilih otomatis yang paling jelas menurut Whisper (`AgentScripts/Tts/voxcpm_best.py`, laporan nilai per kalimat).<br>4. Diolah `AgentScripts/BuildOpeningAudio.cs` (`BuildNarrationVox`, pengolahan `Natural`): jeda "..." diperpanjang 0,3 detik, tanpa penebalan bass, kompresi lembut, gema sangat tipis.<br>Mentah ada di `Voice/Raw3/Sari` (wanita, dipakai) dan `Voice/Raw3/Bima` (pria). Kalimat 3_2 memakai `Voice/Raw3/Radio` dan diberi efek transmisi radio + `SOLDIER/radio_noise_loop.wav`. Semua kalimat dicek dengan pengenal suara Whisper dan terucap sesuai naskah |
| `SFX/sfx_soldier_radio_01.wav`, `_02` | Soldier memanggil bantuan lewat radio (GDD 5.1 tanda suara) | Dua bip tombol radio (prosedural) + seruan VoxCPM2 "Kontak! Kirim bantuan!" / "Markas! Butuh bantuan, cepat!" (`Voice/Raw3/Soldier`) dengan efek radio + `SOLDIER/radio_noise_loop.wav` |
| `SFX/sfx_soldier_fire_01.wav`, `_02` | Tembakan Soldier | Junkala `Weapons/Single Shot Sounds/sfx_weapon_singleshot7.wav`, `singleshot8.wav` |
| `SFX/sfx_soldier_aim_01.wav` | Tanda Soldier membidik (bunyi kokang) | Junkala `Weapons/Out of Ammo/sfx_wpn_reload.wav` |
| `SFX/sfx_soldier_hit_01.wav` | Soldier terkena serangan | Junkala `General Sounds/Simple Damage Sounds/sfx_damage_hit3.wav` |
| `SFX/sfx_soldier_death_01.wav`, `_02` | Soldier kalah | Junkala `Death Screams/Human/sfx_deathscream_human3.wav`, `human6.wav` |
| `SFX/sfx_door_open_01.ogg`, `_02` | Pintu gedung terbuka saat Soldier bantuan keluar | Kenney RPG `doorOpen_1.ogg`, `doorOpen_2.ogg` |
| `SFX/sfx_rifle_fire_01.wav` | Tembakan rifle | Junkala `Weapons/Single Shot Sounds/sfx_weapon_singleshot10.wav` |
| `SFX/sfx_shotgun_fire_01.wav` | Tembakan shotgun | Junkala `Weapons/Shotgun/sfx_weapon_shotgun1.wav` |
| `SFX/sfx_grenade_throw_01.wav` | Lempar granat | Junkala `Weapons/Melee/sfx_wpn_sword3.wav` (desir ayunan) |
| `SFX/sfx_grenade_explode_01.wav` | Ledakan granat | Junkala `Explosions/Medium Length/sfx_exp_medium3.wav` |
| `SFX/Cutscene/amb_opening_drone_loop.wav`, `amb_opening_wind_loop.wav`, `sfx_opening_boom.wav`, `sfx_opening_listrik_padam.wav`, `sfx_opening_guntur.wav` | Suasana cutscene: dengung, angin, dentuman CORE, listrik padam, guntur | Dibuat sendiri secara prosedural (derau tersaring), tanpa sumber luar |
| `SFX/Cutscene/amb_opening_radio_loop.wav` | Statis radio panel 3 | `SOLDIER/radio_noise_loop.wav` + dengung listrik prosedural |
| `SFX/Cutscene/sfx_opening_geraman.wav` | Geraman monster panel 2 | `MUTANT/monsters-snarls-2.ogg`, bagian terkeras 2,4 detik, diberi gema |
| `SFX/sfx_medkit_start_01.ogg` | Mulai memakai medkit (membuka perban) | Kenney RPG `cloth1.ogg` |
| `SFX/sfx_medkit_done_01.wav` | Medkit selesai, HP pulih | Junkala `General Sounds/Positive Sounds/sfx_sounds_powerup10.wav` |
| `SFX/sfx_medkit_cancel_01.wav` | Medkit batal (terkena serangan) | Junkala `General Sounds/Negative Sounds/sfx_sounds_error1.wav` |

Klip geraman Mutant aslinya 17–19 detik, jadi bagian paling kerasnya dipotong menjadi efek pendek, diberi fade, dan dinormalisasi.

## Pengaturan Impor (Art & Audio Guide 7)

- **SFX:** mono, Decompress On Load, ADPCM. Klip tembakan, kena, dan reload sejak 23 Desember 2026: PCM, tanpa Force To Mono dan Normalize.
- **BGM:** stereo, Streaming, Vorbis kualitas 0,6.
- **Volume:** musik 0,6 dan efek suara 1,0, sebagai nilai bawaan, dan sekarang bisa diubah pemain di Settings (GDD 6.8). Efek suara diberi variasi pitch ±5% agar tidak monoton. Volume tiap lagu disetarakan di `Data/SoundLibrary.asset` (Tabel Data 14).

## Belum Ada Suaranya (GDD 8.3)

Lompat (sengaja dihapus atas permintaan tim, 26 November 2026; suara mendarat tetap ada), langkah kaki, respawn, buka/tutup inventory, notifikasi "storage penuh" dan "slot senjata penuh", serta suara musuh lain dan boss. Paket Junkala dan Kenney masih punya banyak pilihan untuk ini.

## Catatan Folder `AUDIO PGIM`

Folder ini berisi 2.825 file (153 MB), termasuk **5 salinan identik** paket Junkala (±130 MB), 2 salinan Kenney RPG Audio, serta file `.zip`, `.DS_Store`, dan `.url`. Folder ini belum di-commit ke git. Setelah tim setuju, cukup simpan satu salinan setiap paket.
