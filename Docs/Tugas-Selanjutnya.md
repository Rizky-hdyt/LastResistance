# TUGAS SELANJUTNYA – LAST RESISTANCE

**Kelompok 6 · 30 November 2026 · Catatan hasil evaluasi prototipe**

## 1. Masalah yang Ditemukan

Prototipe sekarang baru berisi **Level 1 – Ruined City** (scene `Level1_RuinedCity`). Karena itu, saat dimainkan **belum terlihat perbedaan mekanik antar-level**:

- Pemain tidak tahu apa yang membedakan Level 1 dengan Level 2: mekanik baru, rintangan baru, musuh baru, atau item/hadiah baru.
- Di dalam game belum ada tempat yang memperlihatkan bahwa game punya beberapa arena dengan ciri masing-masing.
- Perbedaan itu sebenarnya sudah tertulis di dokumen (GDD C.4, Game Levels, dan 9.3), tetapi belum muncul di gim.

### Perbedaan per level menurut GDD (sudah ada di dokumen, belum ada di gim)

| | Level 1 – Ruined City | Level 2 – Abandoned Factory | Level 3 – Contaminated Zone | Final – The CORE Facility |
| --- | --- | --- | --- | --- |
| Musuh baru | Mutant, Soldier (tembak lambat) | **Robot** (shield), Soldier tembak lebih cepat | **Monster** | Semua jenis musuh |
| Rintangan baru | Duri, lubang, duri jatuh, platform bergerak (sekali, S5) | **Listrik, turret**, lebih banyak platform bergerak | **Gas beracun**, bahaya lingkungan | Semua rintangan |
| Puzzle | Tidak ada | **Puzzle panel listrik** (fuse → panel → pintu) | Rintangan sebelumnya | Semua puzzle |
| Peti/item khusus | Pistol, rifle + granat, shotgun (prototipe) | Peti senjata tetap: **shotgun** | – | Peti persediaan setelah Core Sentinel |
| Secret Mission (hadiah) | Shelter B-12 (Wasteland Shotgun) | Hidden Armory (**Thunder Launcher**) | CORE Laboratory (**CORE Rifle**) | – |
| Boss | The Mutated Brute | **Iron Beast** | **The Mutant Guardian** | Core Sentinel → The Commander |

Sumber: GDD 9.3 (Isi Setiap Area), C.4 (Penyetelan Sistem), 5.1 (Musuh), Level Design Document 2–4.

## 2. Tugas yang Akan Dikerjakan

### T1. Menu pilih arena (Level Select) — **usulan, perlu persetujuan tim**

Setelah Start Game (dan Input Username / Pilih Karakter), muncul layar **pilihan arena**:

- Menampilkan 4 arena: Ruined City, Abandoned Factory, Contaminated Zone, The CORE Facility.
- Arena yang **sudah terbuka** bisa dipilih. Arena yang **belum terbuka** tampil terkunci (gembok / gelap) dan tidak bisa dipilih.
- Setiap kartu arena menampilkan ciri khasnya (musuh baru, rintangan baru, boss, hadiah Secret Mission) sesuai tabel di atas, agar perbedaan antar-level terlihat jelas.
- Arena berikutnya terbuka setelah boss arena sebelumnya dikalahkan.
- Scene baru (usulan nama): `LevelSelect`, ditambahkan ke daftar scene PRD 4.1.

### T2. Simpan progres permainan (Save / Continue) — **mengubah GDD, perlu persetujuan tim**

Agar pemain bisa melanjutkan di lain waktu, progres harus disimpan secara lokal. Ini **bertentangan dengan aturan GDD sekarang**, jadi GDD harus diubah lebih dulu sebelum kode dibuat (aturan kerja CLAUDE.md no. 10).

Bagian GDD yang harus direvisi:

| Bagian | Isi sekarang | Perlu diubah menjadi |
| --- | --- | --- |
| A.1 Players (baris 22) | "Progres permainan tidak disimpan, username yang sama tetap memulai dari awal" | Progres (arena terbuka) disimpan per username |
| A.8 Outcome (baris 119) | "Tidak ada fitur *continue*. Yang tetap tersimpan hanya Time Record" | Ada Continue / pilih arena yang sudah terbuka |
| Opening the Game Application (baris 241) | "Tidak ada fitur Continue, setiap sesi dimulai dari awal" | Disesuaikan dengan alur Level Select |
| End (baris 363) | "Tidak ada data yang disimpan selain Time Record" | Disesuaikan |
| Design Guidelines 1 (baris 395) | "Data yang disimpan hanya Time Record dan Ranking lokal" | Ditambah data progres arena |
| Game Design Definitions 2 (baris 410) | "Tidak ada progres yang disimpan selain Time Record" | Disesuaikan |
| 3.1 Menu / 6.2 Main Menu | Start Game → Username → Pilih Karakter → Cutscene → Ruined City | Ditambah layar Level Select |
| PRD 9 Batas Scope, CLAUDE.md aturan 2 | "tanpa save/continue" | Dikecualikan untuk progres arena |

### T3. Membuat Level 2 – Abandoned Factory (minimal satu potongan yang bisa dimainkan)

Supaya pilihan arena tidak kosong dan perbedaan mekanik benar-benar terasa:

- Scene `Level2_Factory` dengan tileset pabrik (GDD 7.3).
- Mekanik pembeda: listrik, turret, puzzle panel listrik (fuse → panel → pintu), Robot dengan shield, Soldier menembak lebih cepat.
- Peti senjata tetap shotgun di jalur utama (letaknya masih PRD 11 #4).
- Boss Iron Beast (pola fase masih PRD 11 #1).

Urutan pengerjaan tetap mengikuti PRD 6. Sisa MVP Level 1 (Secret Mission Shelter B-12, Username, Pilih Karakter, Ranking) sebaiknya selesai dulu atau dikerjakan bersamaan.

## 3. Pertanyaan yang Harus Dijawab Tim Sebelum Dikerjakan

1. **Apa saja yang disimpan?** Hanya arena yang sudah terbuka, atau juga isi storage, senjata, amunisi, dan Unique Weapon saat masuk arena itu?
2. **Jika arena dipilih langsung**, pemain mulai dengan bekal apa? (Menurut GDD 2, storage dan senjata dibawa dari area sebelumnya.)
3. **Disimpan per username atau satu slot saja?**
4. **Pengaruh ke Ranking:** split time per area tetap dicatat, tetapi apakah Total time hanya sah jika keempat area dimainkan berurutan dalam satu sesi?
5. **Kapan progres disimpan?** Saat boss kalah (bersamaan dengan split time), atau juga di checkpoint?
6. **Apakah karakter terkunci per save** atau boleh ganti karakter saat melanjutkan?
7. **Ada tombol hapus progres / New Game?**

## 4. Langkah Setelah Disetujui

1. Tim menyetujui T1 dan T2 serta menjawab pertanyaan di bagian 3.
2. Revisi GDD (bagian di tabel T2), PRD 4.1 dan 9, CLAUDE.md aturan 2, lalu catat di `Riwayat-Perubahan-Dokumen.md`.
3. Buat sistem simpan lokal (`Scripts/Meta/`), layar `LevelSelect` (`Scripts/UI/`), dan sambungkan ke Area Result.
4. Bangun Level 2 sesuai T3.
5. Uji di Play mode: kalahkan The Mutated Brute → keluar ke Main Menu → Start Game lagi → Abandoned Factory tampil terbuka dan bisa dipilih.
