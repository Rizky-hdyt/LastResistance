# SUMBER AUDIO – LAST RESISTANCE

**Dokumen pendukung Art & Audio Guide 8 · Kelompok 6 · 26 November 2026**

Klip yang dipakai game disalin dari folder `Assets/AUDIO PGIM` ke `Assets/_Project/Audio/` dengan nama sesuai Art & Audio Guide 7 (`kategori_nama_varian`). File asli di `AUDIO PGIM` tidak diubah. Klip dipasang lewat `AgentScripts/BuildAudio.cs`, dan pemetaan efek suara ke klip ada di `Assets/_Project/Data/SoundLibrary.asset`.

## Lisensi Paket

| Paket | Pembuat | Lisensi | Bukti |
| --- | --- | --- | --- |
| The Essential Retro Video Game Sound Effects Collection [512 sounds] | Juhani Junkala | CC0 | `INFO.txt` di dalam paket |
| Impact Sounds 1.0 | Kenney (kenney.nl) | CC0 | `License.txt` di dalam paket |
| RPG Audio | Kenney (kenney.nl) | CC0 | `License.txt` di dalam paket |
| Post Apocalyptic Wastelands [Loop Ready] | Juhani Junkala | **Perlu dicek** (kemungkinan CC0, OpenGameArt) | Tidak ada file lisensi di folder |
| `EmptyCity.ogg` (BGM Main Menu) | Tidak diketahui | **Perlu dicek** | — |
| `reload.wav`, `pickupCoin.wav` | Tidak diketahui | **Perlu dicek** | — |
| `monster-snarl-5.ogg`, `monster-snarl-attack.ogg`, `monsters-snarls-3.ogg` | Tidak diketahui | **Perlu dicek** | — |

CC0 tidak mewajibkan kredit, tetapi menyebut Juhani Junkala dan Kenney di layar kredit tetap disarankan.

## Klip yang Dipakai

| File di `_Project/Audio` | Dipakai untuk (GDD 8) | Sumber |
| --- | --- | --- |
| `BGM/bgm_ruined_city_loop.ogg` | BGM Ruined City (loop) | `BGM/Juhani Junkala - Post Apocalyptic Wastelands [Loop Ready].ogg` |
| `BGM/bgm_main_menu_loop.ogg` | BGM Main Menu (loop) | `BGM/EmptyCity.ogg` |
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
| `SFX/sfx_medkit_start_01.ogg` | Mulai memakai medkit (membuka perban) | Kenney RPG `cloth1.ogg` |
| `SFX/sfx_medkit_done_01.wav` | Medkit selesai, HP pulih | Junkala `General Sounds/Positive Sounds/sfx_sounds_powerup10.wav` |
| `SFX/sfx_medkit_cancel_01.wav` | Medkit batal (terkena serangan) | Junkala `General Sounds/Negative Sounds/sfx_sounds_error1.wav` |

Klip geraman Mutant aslinya 17–19 detik, jadi bagian paling kerasnya dipotong menjadi efek pendek, diberi fade, dan dinormalisasi.

## Pengaturan Impor (Art & Audio Guide 7)

- **SFX:** mono, Decompress On Load, ADPCM.
- **BGM:** stereo, Streaming, Vorbis kualitas 0,6.
- **Volume:** musik 0,6 dan efek suara 1,0, sebagai nilai bawaan, dan sekarang bisa diubah pemain di Settings (GDD 6.8). Efek suara diberi variasi pitch ±5% agar tidak monoton.

## Belum Ada Suaranya (GDD 8.3)

Lompat (sengaja dihapus atas permintaan tim, 26 November 2026; suara mendarat tetap ada), langkah kaki, respawn, buka/tutup inventory, notifikasi "storage penuh" dan "slot senjata penuh", serta suara musuh lain dan boss. Paket Junkala dan Kenney masih punya banyak pilihan untuk ini.

## Catatan Folder `AUDIO PGIM`

Folder ini berisi 2.825 file (153 MB), termasuk **5 salinan identik** paket Junkala (±130 MB), 2 salinan Kenney RPG Audio, serta file `.zip`, `.DS_Store`, dan `.url`. Folder ini belum di-commit ke git. Setelah tim setuju, cukup simpan satu salinan setiap paket.
