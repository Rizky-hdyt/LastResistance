# Game Design Document – Last Resistance (Kelompok 6)

## Identitas

**Kelompok 6**

- Muhammad Aufa Nabihan - 24523083
- Mohammad Rizky Hidayat - 24523091
- Muhamad Aldio Khairullah Santoso - 24523250
- Mutia Salma Hasan - 24523055

**Game Name:** Last Resistance

**Genre:** 2D Action Platformer / Run-and-Gun bertema Post-Apocalyptic (referensi: gabungan antara Super Mario Bros dan Metal Slug)

**Game Elements:**

## A. Delapan Unsur Elemen Formal

### 1. Players

Game dimainkan oleh 1 pemain (single player). Setiap kali pemain menekan Start Game, pemain diminta memasukkan username (maksimal 10 karakter dan tidak boleh kosong) agar Time Record tersimpan atas namanya. Progres permainan tidak disimpan, sehingga username yang sama tetap memulai permainan dari awal.

Pemain memilih salah satu karakter: Rex, Nova, atau Kai. Pemain berperan sebagai penyintas yang berhadapan dengan musuh, trap, boss, dan waktu.

### 2. Objectives

- Utama: menghentikan The Dominion sebelum CORE SYSTEM aktif.
- Melewati tiga wilayah dan mengalahkan boss di setiap level.
- Masuk ke The CORE Facility, mengalahkan The Commander, lalu menghancurkan CORE SYSTEM.
- Opsional: menemukan Secret Mission dan mengejar Time Record tercepat (per area dan total).

### 3. Procedures

- Pemain menekan Start Game, memasukkan username, memilih karakter, lalu permainan dimulai.
- Di setiap area, pemain bergerak dari kiri ke kanan, melompat, melawan musuh dengan melee atau senjata tembak, mengambil item, dan mengatur storage.
- Pemain menghindari trap, menyelesaikan puzzle, dan mencari Secret Mission lewat petunjuk lingkungan.
- Aksi khusus: dash dan double jump (Nova), granat, medkit, dan Unique Weapon.
- Setiap level selesai saat boss area dikalahkan. Setiap area memberi 3 nyawa. Jika HP habis, pemain kehilangan 1 nyawa dan kembali ke checkpoint terakhir.
- Alur inti setiap area: **Explore → Fight → Loot → Manage Storage → Find Secret → Boss Battle.** Pemain menjelajah, melawan musuh, mengambil item dan senjata, mengatur storage, mencari Secret Mission yang bersifat opsional, lalu menghadapi boss area.

### 4. Rules

- Pemain selalu punya 1 melee weapon permanen yang tidak bisa dibuang.
- Pemain memulai permainan hanya dengan melee, tanpa senjata tembak. Setelah melewati rintangan pertama di Ruined City, pemain menemukan peti berisi pistol dan sedikit amunisi (sekitar 1 magazine, nilai awal).
- Maksimal 2 ranged weapon. Jika kedua slot penuh saat pemain mencoba mengambil senjata baru, muncul notifikasi "slot senjata penuh". Pemain membuka inventory dan memilih senjata yang dibuang, lalu menekan E lagi untuk mengambil senjata baru. Senjata yang dibuang jatuh sebagai pickup di lokasi pemain, lengkap dengan sisa amunisi magazine-nya, dan hanya bisa diambil lagi selama pemain belum melewati checkpoint berikutnya.
- Pemain membidik dengan mouse dan menembak dengan klik kiri mouse. Arah bidik mengikuti kursor ke segala arah, termasuk ke bawah dan diagonal bawah. Saat bergerak, karakter menghadap arah geraknya. Saat diam, menembak, atau menyerang melee, karakter menghadap ke sisi kursor, jadi kursor di belakang karakter membuatnya berbalik (revisi 26 November 2026, agar gerak mundur tidak terasa kaku).
- Setiap ranged weapon memakai jenis amunisinya sendiri (amunisi pistol, shotgun, dan rifle). Setiap Unique Weapon memakai amunisi khusus sesuai Unique Weapon-nya. Amunisi khusus ini hanya didapat dari peti Secret Mission bersamaan dengan senjatanya, sebanyak 3 magazine (nilai awal), dan tidak dijatuhkan musuh maupun ditemukan di peti biasa. Setelah amunisi khususnya habis, Unique Weapon tidak bisa dipakai lagi dan dapat dibuang untuk mengosongkan slot.
- Reload dilakukan dengan tombol R, atau otomatis saat magazine habis, dan membutuhkan 2–4 detik tergantung senjata. Amunisi untuk reload diambil dari storage. Reload batal jika pemain mengganti senjata atau terkena serangan.
- Ranged weapon memiliki tingkat rarity Common, Uncommon, Rare, dan Unique. Rarity membedakan damage, fire rate, jangkauan, magazine, dan efek khusus. Angka rinci setiap senjata dicatat di dokumen pendukung Tabel Data.
- Item storage terbatas 6 slot. Setiap jenis item hanya menempati satu slot, dan slot itu kosong kembali saat tumpukannya habis. Key item (keycard, fuse, item objektif) disimpan terpisah dan tidak memakai slot storage.
- Aturan mengambil item:
  - Jika jenis item itu sudah ada di storage dan tumpukannya belum penuh, item ditambahkan ke tumpukan. Jika tidak muat semua, pemain mengambil sebanyak yang muat dan sisanya tetap tergeletak **(usulan)**.
  - Jika tumpukan jenis item itu sudah maksimal, item tidak dapat diambil dan muncul pesan "\[nama item\] penuh" **(usulan)**.
  - Jika jenis item itu belum ada dan masih ada slot kosong, item masuk ke slot baru.
  - Jika jenis item itu belum ada dan semua slot terisi, item tidak dapat diambil dan muncul pesan "storage penuh". Pemain harus memakai atau membuang item terlebih dahulu.
- Item dibuang dengan memilih item di inventory lalu menekan G, atau dengan menyeret (drag) item keluar dari inventory menggunakan mouse. Item yang dibuang jatuh sebagai pickup di lokasi pemain dan hanya bisa diambil lagi selama pemain belum melewati checkpoint berikutnya.
- HP awal: Rex 150, Nova 100, Kai 90. HP habis berarti pemain kehilangan 1 nyawa dan kembali ke checkpoint terakhir dengan HP penuh. Jika ketiga nyawa habis, area diulang dari awal dengan storage, amunisi, dan senjata seperti saat pertama masuk area tersebut, nyawa kembali menjadi 3, dan timer area kembali ke nol.
- Jatuh ke lubang langsung menghilangkan 1 nyawa. Rintangan lain (duri, duri jatuh, listrik, gas beracun, turret) hanya mengurangi HP. Cara kerja setiap rintangan ada di Design Document bagian 5.3.
- Serangan melee tidak memakai amunisi dan memiliki jeda 0,4 detik antar serangan (nilai awal).
- Setelah terkena serangan, pemain kebal 1 detik dan terdorong sedikit ke belakang.
- Medkit memulihkan 50 HP dan butuh sekitar 3 detik untuk dipakai. Saat C ditekan, pemain berjongkok sebentar untuk membuka dan memakai medkit dan tidak bisa bergerak, lalu berdiri dan proses berlanjut dengan bar progres di atas karakter. Selama sisa proses itu pemain bisa bergerak, tetapi lebih lambat, dan tetap bisa terkena serangan. Jika pemain terkena serangan atau mati sebelum proses selesai, pemulihan dibatalkan dan medkit tidak dikonsumsi.
- Secret Mission bersifat opsional dan memberi Unique Weapon yang menempati salah satu slot ranged weapon. Unique Weapon di setiap area: **Wasteland Shotgun** (Ruined City), **Thunder Launcher** (Abandoned Factory), dan **CORE Rifle** (Contaminated Zone).

### 5. Resources

- HP, nyawa, amunisi, medkit (memulihkan 50 HP), granat, senjata, slot storage, dan waktu.
- Didapat dari peti biasa yang tersebar di level, drop Soldier, peti persediaan setelah boss kalah, dan peti Secret Mission.
- Satu slot storage berisi satu jenis item dengan batas tumpukan awal: amunisi maksimal 60 per jenis, medkit 3, dan granat 5. Amunisi khusus Unique Weapon juga memakai slot storage dan hanya didapat dari peti Secret Mission (3 magazine, nilai awal). Amunisi di dalam magazine senjata tidak memakai slot storage.
- Semua angka tersebut adalah nilai awal dan diuji setelah mekanik dasar selesai.

### 6. Conflict

- Musuh: Mutant, Soldier, Robot, Monster, satu mini boss (Core Sentinel) di Final Area, dan 4 boss.
- Hambatan: duri, lubang, duri jatuh, listrik, gas beracun, turret, dan puzzle.
- Dilema pemain: slot terakhir untuk medkit atau amunisi, senjata mana yang dibuang, serta memburu Secret Mission atau mengejar waktu.

### 7. Boundaries

Dunia permainan dibagi menjadi empat area utama, yaitu Ruined City, Abandoned Factory, Contaminated Zone, dan The CORE Facility. Gameplay utama menggunakan sudut pandang side-scrolling dengan pergerakan karakter dari kiri ke kanan.

Terdapat tiga Secret Mission, masing-masing berada di satu main level (Ruined City, Abandoned Factory, dan Contaminated Zone). Secret Mission juga memakai sudut pandang side-scrolling, tetapi dirancang berbeda dari level utama agar terasa sebagai area rahasia:

- Berupa ruangan tertutup yang lebih sempit, seperti ruang bawah tanah atau ruang tersembunyi.
- Jalurnya lebih vertikal dan bercabang (naik, turun, dan memutar), tidak lurus dari kiri ke kanan seperti level utama.
- Latar dan pencahayaannya lebih gelap dengan warna yang berbeda dari area utamanya, sehingga pemain langsung tahu sedang berada di area khusus.
- Berisi musuh, trap, dan lubang yang lebih rapat daripada level utama, dengan peti Unique Weapon di ujung jalur.

Secret Mission bersifat opsional dan ditemukan melalui petunjuk lingkungan. Kontrol dan aturan di dalam Secret Mission sama dengan level utama: pemain dapat bergerak, melompat, dash (Nova), melakukan melee, menembak, melempar granat, dan memakai medkit. Jatuh ke lubang di Secret Mission juga langsung menghilangkan 1 nyawa.

Konsep tiap Secret Mission (aturan umumnya di bagian 9 Level Specs, susunannya di Level Design Document):

- **Ruined City – Shelter B-12:** bekas bunker penyintas yang dimasuki lewat gorong-gorong bawah kota. Jalurnya bercabang dengan lubang dan duri jatuh, dijaga Mutant. Hadiah: Wasteland Shotgun.
- **Abandoned Factory – Hidden Armory:** gudang senjata tersembunyi di ruang mesin pabrik. Jalurnya vertikal dan dinaiki dengan platform bergerak, dihalangi aliran listrik dan turret, dijaga Robot. Hadiah: Thunder Launcher.
- **Contaminated Zone – CORE Laboratory:** laboratorium bawah tanah dengan lorong gelap yang dipenuhi gas beracun, dijaga Monster. Hadiah: CORE Rifle.

Setelah menyelesaikan Secret Mission atau keluar darinya, pemain kembali ke titik pintu masuk Secret Mission di area side-scrolling. Sebuah checkpoint diletakkan tepat setelah titik tersebut, sehingga Unique Weapon yang baru didapat menjadi aman begitu pemain melewati checkpoint itu. Seluruh permainan berlatar dunia Post-Apocalyptic.

### 8. Outcome

- **Menang:** The Commander dikalahkan, lalu penyintas menghancurkan CORE SYSTEM dalam cutscene ending.
- **Kalah:** Setiap area memberi pemain 3 nyawa. Saat HP habis, pemain kehilangan 1 nyawa dan kembali ke checkpoint terakhir yang dilewati. Jika ketiga nyawa habis (Game Over), area diulang dari awal dengan storage, amunisi, dan senjata seperti saat pemain pertama masuk area tersebut, nyawa kembali menjadi 3, dan timer area kembali ke nol.
- Nyawa (3) dan HP kembali penuh setiap pemain masuk area / map baru. Tidak ada item penambah nyawa.
- **Aturan respawn:**
  - Posisi pemain kembali ke checkpoint terakhir dengan HP penuh. Jika belum ada checkpoint yang dilewati, pemain kembali ke awal area.
  - Isi storage, amunisi, dan senjata kembali seperti saat checkpoint tersebut dilewati.
  - Semua musuh di area muncul kembali, termasuk musuh yang sudah dikalahkan sebelum checkpoint.
  - Item dan senjata yang diambil setelah checkpoint muncul kembali di lokasi awalnya. Key item, pintu, tuas, dan panel puzzle juga kembali ke kondisi saat checkpoint dilewati **(usulan)**.
  - Senjata dan item yang dibuang pemain sebagai pickup kembali ke kondisi saat checkpoint dilewati. Pickup yang sudah tergeletak saat itu tetap ada, sedangkan pickup yang dibuang setelah checkpoint tidak ada.
  - Timer tidak di-reset saat pemain respawn di checkpoint.
  - Boss kembali ke HP penuh dan fase 1.
  - Unique Weapon aman dari respawn biasa setelah pemain melewati checkpoint yang terletak tepat setelah pintu keluar Secret Mission. Jika pemain mati sebelum checkpoint itu, Unique Weapon hilang dan Secret Mission kembali ke kondisi awal. Jika terjadi Game Over, area diulang dari awal, sehingga Unique Weapon dari area itu juga hilang dan Secret Mission bisa diulang.
  - Jika pemain mati di dalam Secret Mission, pemain kehilangan 1 nyawa dan mengulang dari awal Secret Mission tersebut.
- **Time Record:**
  - Ada waktu per area (split time) dan waktu total. Waktu total adalah jumlah split time keempat area.
  - Timer area mulai berjalan saat pemain bisa mengendalikan karakter di awal area dan berhenti saat boss area dikalahkan. Area berikutnya mulai dari nol. Di Final Area, timer berhenti saat The Commander dikalahkan, sebelum cutscene penghancuran CORE SYSTEM.
  - Timer berhenti hanya saat pause, settings, cutscene, dan layar Game Over. Membuka inventory tidak menghentikan timer maupun gameplay: musuh tetap bergerak dan dapat menyerang. Timer tetap berjalan saat pemain mati dan respawn di checkpoint, serta saat berada di Secret Mission. Saat Game Over, timer area berhenti dan kembali ke nol, lalu mulai lagi saat area diulang. Time Record hanya mencatat percobaan yang berhasil. Hukuman Game Over adalah mengulang area dari awal, bukan tambahan waktu.
  - Split time disimpan ke Ranking langsung saat boss area dikalahkan, walaupun pemain belum menamatkan game.
- **Main Menu:** memilih Main Menu tidak menyimpan kemajuan permainan dan tidak ada fitur *continue*. Yang tetap tersimpan hanya Time Record.
- **Ranking (lokal):** pada Main Menu terdapat pilihan Ranking untuk melihat Top 10 waktu tercepat per area dan waktu total dari semua username yang pernah bermain di perangkat yang sama, gabungan semua karakter. Setiap username hanya muncul sekali di tiap daftar, dengan waktu terbaiknya. Ranking tidak memerlukan koneksi internet. Ranking total hanya terisi jika semua area sudah diselesaikan.
- Hasil tiap permainan berbeda: waktu penyelesaian, senjata yang didapat, dan Secret Mission ditemukan atau tidak.

## B. Tujuh Unsur Elemen Dramatis

### 1. Challenge

- **Musuh dan boss:** pemain menghadapi Mutant, Soldier, Robot, dan Monster dengan perilaku berbeda, serta empat boss dengan pola serangan dan fase yang berbeda, ditambah mini boss Core Sentinel di Final Area.
- **Rintangan lingkungan:** duri, lubang, duri jatuh, listrik, gas beracun, dan turret menuntut ketepatan gerak, sedangkan puzzle menuntut pemain mencari cara membuka jalur.
- **Sumber daya terbatas:** amunisi dan 6 slot storage memaksa pemain memilih senjata dan item yang dibawa serta kapan memakai melee untuk menghemat amunisi.
- **Secret Mission:** pemain ditantang menemukan Secret Mission yang bersifat opsional lewat petunjuk lingkungan.
- **Dilema:** pemain harus memilih antara menjelajah untuk mendapat Unique Weapon atau mengejar Time Record tercepat. Mengambil risiko menjelajah dapat membantu saat melawan boss, tetapi menambah waktu.
- Kenaikan tingkat kesulitan di setiap level dijelaskan pada bagian Penyetelan Sistem.

### 2. Play

- Pemain bebas memilih karakter sesuai gaya bermain.
- Bebas memilih memakai melee atau senjata tembak dan mengganti senjata saat bertarung.
- Bebas memilih rute dan menjelajahi item atau area rahasia.
- Bisa bermain secepat mungkin untuk menembus ranking Time Record.

### 3. Premise

- Dunia hancur akibat bencana The Collapse, yaitu kecelakaan proyek riset CORE.
- Energi CORE menyebar dan menyebabkan mutasi pada manusia dan hewan.
- The Dominion berusaha mengaktifkan kembali CORE untuk menguasai teknologinya, dan pemain harus menghentikan mereka.

### 4. Character

- **Rex (Assault, tangguh):** HP 150, damage melee +30%, damage yang diterima -15%.
- **Nova (Scout, mobilitas):** HP 100, dash dengan kebal 0,25 detik (cooldown 0,8 detik) dan double jump.
- **Kai (Specialist, jarak jauh):** HP 90, damage senjata tembak +25% dan jangkauan tembak 15% lebih jauh.
- **Musuh:** Mutant, Soldier, Robot, Monster.
- **Boss:** The Mutated Brute, Iron Beast, The Mutant Guardian, The Commander, ditambah mini boss Core Sentinel.

### 5. Story

- Kamp penyintas di pinggiran kota hancur diserang monster saat listrik padam.
- Radio menerima pesan darurat bahwa Dominion menemukan fasilitas CORE.
- Pemain memilih satu dari tiga penyintas, yaitu Rex, Nova, atau Kai, yang berangkat untuk mencari sumber masalah dan menghentikan Dominion.
- Di akhir, penyintas mengalahkan The Commander, menghancurkan CORE SYSTEM, dan lolos dari fasilitas yang runtuh. Saat fajar, ia mengabarkan ke kamp lewat radio bahwa CORE sudah hancur **(usulan)**.
- Ketiga karakter memiliki cerita, adegan pembuka, alur, kondisi, dan tujuan yang sama. Yang berbeda hanya karakter serta skill dan kelebihannya.

### 6. World Building

- Dunia post-apocalyptic dengan visual 2D pixel art.
- Empat wilayah: kota hancur, pabrik tua, hutan mutasi dan laboratorium, serta fasilitas CORE.
- Tiap wilayah menunjukkan dampak The Collapse dan aktivitas Dominion.

### 7. Dramatic Arc

- **Awal:** The Collapse dan serangan ke kamp.
- **Perjalanan:** penyelidikan di Ruined City, Abandoned Factory, dan Contaminated Zone dengan tiga boss.
- **Puncak:** melawan The Commander di fase Core Overload saat arena mulai rusak.
- **Akhir:** The Commander dikalahkan, penyintas menghancurkan CORE SYSTEM dan lolos dari fasilitas yang runtuh, lalu ending ditampilkan. Alur ini sama untuk Rex, Nova, dan Kai.

## C. Empat Dinamika Gim

### 1. Dinamika Sistem Game

- Pemain menyesuaikan strategi dengan kondisi lingkungan, sisa amunisi, dan jenis musuh.
- Musuh banyak dan dekat dihadapi dengan shotgun, melee, atau granat. Musuh jauh dengan rifle. Amunisi habis beralih ke melee.
- Pilihan karakter dan kombinasi senjata memengaruhi cara menyelesaikan level.
- Musuh punya kemampuan tersembunyi: Mutant mengamuk saat HP tinggal 20%, Soldier terakhir dalam kelompoknya memanggil bantuan, Robot memasang shield yang menahan tembakan, dan Monster mengeluarkan serangan khusus setiap kali damage yang diterimanya mencapai 35% HP maksimalnya. Rinciannya ada di Design Document bagian 5.1.
- Semua boss memakai struktur tiga fase sebagai dasar, tetapi pola serangan dan mekanik tiap boss berbeda.
- Nyawa yang terbatas membuat pemain lebih hati-hati, terutama sebelum pertarungan boss.

### 2. Economies

- Amunisi dipakai untuk menyerang, medkit memulihkan 50 HP, dan granat dipakai saat musuh berkumpul.
- Tidak ada toko atau mata uang.
- Pemain menukar senjata lama dengan yang baru dan memilih item yang dibawa di 6 slot storage. Setiap slot yang dipakai untuk medkit atau granat berarti satu jenis amunisi lebih sedikit yang bisa dibawa.

### 3. Interaksi dengan Sistem

- Pemain memakai keyboard dan mouse. Keyboard dipakai untuk bergerak, melompat, melee, mengganti senjata, reload, melempar granat, memakai medkit, berinteraksi, dan membuang item. Mouse dipakai untuk membidik, menembak, dan menyeret item di inventory.
- Ganti senjata: tombol 1 untuk melee, tombol 2 untuk ranged slot pertama, tombol 3 untuk ranged slot kedua.
- Tombol lain: A/D gerak, Spasi lompat dan melewati cutscene, kursor mouse bidik, klik kiri tembak (cadangan keyboard: J, dengan W untuk bidik atas dan S untuk bidik bawah), klik kanan atau F melee, R reload, Q granat, C medkit, Shift dash, E interaksi, G buang item, Tab inventory, Esc pause. Pemetaan tombol masih usulan awal dan dapat berubah setelah playtest.
- HUD menampilkan HP, sisa nyawa, senjata aktif, amunisi dalam format "isi magazine / cadangan di storage" (misalnya 12 / 48), boss HP, dan timer.
- Pemain berkedip dan terdorong saat terkena serangan, dan boss memberi tanda sebelum menyerang.

### 4. Penyetelan Sistem

Kesulitan dikembangkan bertahap dari Level 1 sampai Final Area:

- Level 1 (Ruined City): pengenalan movement, melee, shooting, musuh dasar, dan trap dasar.
- Level 2 (Abandoned Factory): menambah puzzle, lebih banyak platform bergerak (sudah dikenalkan sekali di S5 Ruined City, **usulan**), Soldier yang menembak lebih cepat, dan turret.
- Level 3 (Contaminated Zone): menambah area beracun, musuh mutasi, dan bahaya lingkungan.
- Final Area (The CORE Facility): menggabungkan semua mekanik sebelumnya, ditambah mini boss Core Sentinel dan pertarungan melawan The Commander.

Rumus berikut hanya nilai awal untuk playtest (n = nomor area):

- Jumlah musuh = 6 + 3n (9, 12, 15, 18). Ruined City ditambah 4 Mutant menjadi 13 **(usulan, revisi 28 November 2026)**
- HP dasar musuh = 20 + 10n (30, 40, 50, 60), dikali pengali per jenis musuh di bagian 5.1
- Damage sentuhan = 8 + 3n (11, 14, 17, 20)
- HP boss = 200 + 120n (320, 440, 560, 680). HP mini boss Core Sentinel = setengah HP boss Final Area (340)

## Player

Single player (1 pemain)

## Technical Specs

| Aspek | Spesifikasi |
| --- | --- |
| Technical Form | 2D graphics (pixel art) |
| View | Side-scrolling 2D (seluruh permainan, termasuk Secret Mission) |
| Platform | PC / Laptop |
| Engine | Unity 6.6 (6000.6.x). Semua anggota tim memakai nomor patch yang sama persis, dan proyek dibuat dengan template Universal 2D |
| Language | C# |
| Device | PC / Laptop dengan kontrol keyboard dan mouse |
| Resolution and Art Scale | Resolusi dasar 640 × 360. Saat fullscreen, game memakai resolusi layar laptop, minimal 1280 × 720. Gambar diperbesar dengan kelipatan bulat, misalnya ×2 untuk 1280 × 720 dan ×3 untuk 1920 × 1080. Jika resolusi layar bukan kelipatan 640 × 360 (misalnya 1366 × 768), sisanya diberi bilah hitam di tepi layar, sehingga semua pemain melihat area permainan yang sama. Mode windowed memakai jendela 1280 × 720 **(usulan)**. Tile 32 × 32 px (Pixels Per Unit 32 di Unity). Ukuran karakter, musuh, dan boss ada di bagian 7.2. |

## Game Play

Lampu jalan berkedip di atas mobil-mobil terbalik saat Nova turun ke jalanan Ruined City. Ia hanya membawa senjata melee. Nova melompat ke atap mobil dan melakukan dash melewati deretan duri, lalu menemukan peti berisi pistol dengan sedikit amunisi. Seekor Mutant melompat keluar dari reruntuhan gedung, dan Nova menebasnya dengan senjata melee agar amunisi pistol tetap hemat. Di ujung jalan, beberapa Soldier Dominion melepaskan tembakan yang lambat. Pemain mengarahkan kursor ke atas secara diagonal dan membalas dengan pistol sampai magazine kosong, lalu reload otomatis berjalan beberapa detik yang terasa sangat lama. Sebuah peti di bawah reruntuhan berisi medkit. HP Nova tinggal separuh, tetapi memakai medkit butuh tiga detik tanpa terkena serangan: pakai sekarang di tengah tembakan Soldier, atau simpan untuk The Mutated Brute? Di dinding gedung terlihat tanda yang mengarah ke gorong-gorong, petunjuk menuju Secret Mission. Masuk ke sana berarti waktu terbuang, tetapi Unique Weapon menunggu di dalamnya. Timer di pojok layar terus berjalan, dan di ujung kota The Mutated Brute sudah menunggu.

### Game Play Outline

#### Opening the Game Application

Saat *Last Resistance* pertama kali dibuka, layar menampilkan logo game di atas reruntuhan kota berlatar pixel art yang diselimuti kabut. Lalu muncul Main Menu dengan pilihan Start Game, Ranking, Settings, dan Exit. Ketika pemain menekan Start Game, pemain diminta memasukkan username agar Time Record tersimpan atas namanya, kemudian memilih karakter, menonton cutscene pembuka yang dapat dilewati dengan menekan Spasi, lalu masuk ke Ruined City. Tidak ada fitur *Continue*, jadi setiap sesi dimulai dari awal. Yang tersimpan hanyalah catatan waktu.

#### Game Options

- **Start Game**: pemain memasukkan username (maksimal 10 karakter, tidak boleh kosong), memilih satu dari tiga karakter, lalu masuk ke Ruined City.
- **Ranking**: menampilkan Top 10 lokal, yaitu waktu tercepat per area dan waktu total dari semua username yang pernah bermain di perangkat yang sama, gabungan semua karakter. Setiap username hanya tercatat dengan waktu terbaiknya. Tidak memerlukan koneksi internet.
- **Settings**: mengatur volume, tampilan (fullscreen atau windowed), serta kontrol keyboard dan mouse. Resolusi mengikuti layar laptop (Technical Specs). Settings dapat dibuka dari Main Menu maupun dari menu Pause saat permainan berjalan. Saat dibuka dari menu Pause, timer berhenti.
- **Exit**: keluar dari game.

#### Story Synopsis

Dunia runtuh setelah proyek riset CORE meledak dalam bencana bernama The Collapse. Energi CORE menyebar dan membuat manusia serta hewan bermutasi menjadi makhluk buas. Suatu malam, listrik di kamp penyintas pinggiran kota padam dan kawanan monster menyerbu masuk. Di tengah kekacauan, radio menangkap pesan darurat: The Dominion telah menemukan fasilitas CORE dan berniat mengaktifkannya kembali untuk menguasai teknologinya. Pemain memilih satu dari tiga penyintas, yaitu Rex, Nova, atau Kai, untuk menembus kota, pabrik, dan zona mutasi, lalu menghentikan The Dominion sebelum CORE SYSTEM menyala. Cerita dan tujuan ketiganya sama, yang berbeda hanya skill dan kelebihan masing-masing.

Di The CORE Facility, penyintas melewati Core Sentinel, robot penjaga pintu ruang reaktor, lalu menghadapi The Commander di dalamnya. Saat The Commander terdesak, CORE mulai kelebihan beban (Core Overload) dan arena retak. Setelah The Commander kalah, penyintas menghancurkan CORE SYSTEM sehingga cahayanya padam dan energi CORE berhenti menyebar. Penyintas berlari keluar tepat saat fasilitas runtuh. Saat fajar, ia berdiri di atas reruntuhan kota dan mengabarkan ke kamp lewat radio bahwa CORE sudah hancur. Tanpa pemimpinnya, pasukan Dominion tercerai-berai, dan para penyintas mulai membangun kembali kamp mereka **(usulan)**.

**Cutscene pembuka (usulan, 4 panel):**

1. The Collapse: proyek riset CORE meledak dan cahaya biru menyebar di atas kota.
2. Malam di kamp penyintas: listrik padam dan monster menyerbu masuk.
3. Radio menangkap pesan darurat tentang The Dominion dan fasilitas CORE.
4. Penyintas berangkat menuju kota yang hancur.

**Cutscene ending (usulan, 5 panel):**

1. The Commander jatuh berlutut, zirahnya memercikkan api.
2. Penyintas menghancurkan inti CORE SYSTEM, dan cahaya birunya padam.
3. Fasilitas runtuh, dan penyintas berlari keluar melewati jembatan yang ambruk.
4. Fajar di atas reruntuhan kota. Penyintas mengirim pesan radio ke kamp.
5. Kamp mulai dibangun kembali, lalu judul Last Resistance muncul sebelum layar ending (6.11).

Penyintas di kedua cutscene digambar gelap terkena cahaya bulan (hampir siluet) dari sprite karakter yang dimainkan, jadi tidak perlu gambar khusus untuk Rex, Nova, dan Kai **(usulan; prototipe memakai Rex)**.

#### Modes

Game ini berjalan dalam satu mode, **Single Player**, dengan sudut pandang side-scrolling di seluruh permainan:

- **Area utama**: pemain bergerak dari kiri ke kanan melewati tiap area hingga mencapai boss.
- **Secret Mission**: area opsional berupa ruangan tersembunyi yang lebih sempit, gelap, dan bercabang naik-turun. Kontrolnya sama dengan area utama. Pemain melewati musuh, trap, dan lubang yang lebih rapat untuk mencapai peti berisi Unique Weapon.

#### Game Elements

**Karakter yang bisa dipilih**

- **Rex (Assault)** dengan HP 150. Serangan melee-nya 30% lebih kuat dan damage yang ia terima berkurang 15%. Cocok untuk pemain yang suka menghadapi musuh dari jarak dekat.
- **Nova (Scout)** dengan HP 100. Ia bisa *dash* yang membuatnya kebal 0,25 detik (cooldown 0,8 detik) dan *double jump*. Cocok untuk pemain yang suka bergerak lincah melewati trap.
- **Kai (Specialist)** dengan HP 90. Damage senjata tembaknya 25% lebih besar dan jangkauan tembaknya 15% lebih jauh. Cocok untuk pemain yang suka menembak dari kejauhan.

**Musuh**

- **Mutant** mengamuk saat HP-nya tinggal 20%, lalu bergerak dan menyerang lebih cepat.
- **Soldier** anggota Dominion yang menembak. Jika menjadi Soldier terakhir di kelompoknya dan tidak segera dikalahkan, ia memanggil bantuan lewat radio. Di Ruined City, Soldier dasar menembak lebih lambat. Mulai Abandoned Factory, Soldier menembak lebih cepat.
- **Robot** memasang *shield* untuk menahan tembakan selama beberapa detik. Serangan melee bisa membatalkan shield itu.
- **Monster** mengeluarkan serangan khusus setiap kali damage yang diterimanya mencapai 35% HP maksimalnya. Rincian perilaku setiap musuh ada di Design Document bagian 5.1.

**Boss**

Keempat boss memakai struktur tiga fase, sedangkan mini boss memakai dua fase. Setiap serangan diberi tanda sebelum terjadi, dan serangan bertambah atau menjadi lebih cepat di fase berikutnya. Daftar serangan di bawah mengikuti concept art boss. Aturan umum boss (perpindahan fase, tanda serangan, dan Charge) ada di Design Document bagian 5.2, sedangkan pembagian serangan per fase setiap boss dirinci di Level Design Document.

- **The Mutated Brute** (Ruined City): mutan raksasa yang lambat tetapi sangat kuat. Serangan: *Charge Attack* (serudukan), *Ground Slam* (hantaman tanah dengan damage area), *Grab & Throw* (mencengkeram lalu melempar pemain), dan *Rage Mode* (semakin agresif dan damage naik saat HP rendah).
- **Iron Beast** (Abandoned Factory): mesin perang Dominion berlapis baja. Serangan: *Minigun Burst*, *Rocket Salvo* (jarak jauh), *Ground Slam*, dan *Charge*. Lapisan armor-nya rusak sedikit demi sedikit di setiap fase.
- **The Mutant Guardian** (Contaminated Zone): makhluk penjaga hasil eksperimen CORE. Serangan: *Tentacle Slam* (damage area), *Acid Spit* (proyektil asam), *Charge*, dan *Summon Minions* (memanggil Mutant kecil).
- **Core Sentinel** (mini boss, The CORE Facility): robot penjaga pintu ruang reaktor buatan Dominion. Serangan: *Shield Advance* (maju dengan shield yang aturannya sama seperti Robot; melee atau Thunder Launcher membatalkannya dan membuat Core Sentinel terdiam sesaat), *Arc Floor* (panel lantai dialiri listrik bergantian dengan tanda percikan), dan *Turret Call* (mengaktifkan 2 turret dinding yang bisa dihancurkan). Core Sentinel tidak punya Charge.
- **The Commander** (The CORE Facility): pemimpin Dominion berbaju zirah tempur. Serangan: *Beam Attack* (tembakan energi), *Rocket Salvo*, *Drone Summon* (memanggil drone pendukung), dan *Charge*. Pada fase terakhir, *Core Overload*, arena retak dan runtuh.

**Rintangan lingkungan**: duri, lubang, reruntuhan yang jatuh, aliran listrik, gas beracun, *turret*, dan puzzle yang harus dipecahkan untuk membuka jalur. Jatuh ke lubang langsung menghilangkan 1 nyawa, sedangkan rintangan lain mengurangi HP. Sebagian rintangan aktif terus dan sebagian aktif berselang, dan turret yang aktif bisa dihancurkan (rincian di Design Document bagian 5.3).

**Senjata dan item**

- Pemain selalu membawa **1 senjata melee permanen** yang tidak bisa dibuang, tanpa amunisi.
- Pemain hanya bisa membawa **2 senjata tembak** sekaligus, misalnya shotgun untuk musuh yang mengerubungi dan rifle untuk musuh jauh. Jika slot penuh, muncul notifikasi dan pemain membuka inventory untuk memilih senjata yang dibuang, lalu menekan E untuk mengambil senjata baru. Senjata yang dibuang jatuh sebagai pickup lengkap dengan sisa amunisinya.
  - Selama inventory belum dibuat **(usulan, revisi 28 November 2026)**, senjata tembak yang sedang dipegang langsung ditukar dengan senjata baru, dan senjata lama jatuh sebagai pickup yang bisa diambil lagi dengan E. Jika pemain sedang memegang melee, muncul notifikasi "Slot senjata penuh! Pegang senjata yang mau ditukar (2/3), lalu tekan E". Tombol 3 memilih senjata tembak di slot kedua.
- Setiap senjata tembak memakai amunisinya sendiri, dan setiap Unique Weapon memakai amunisi khusus yang hanya didapat dari peti Secret Mission (3 magazine). Reload dilakukan dengan tombol R atau otomatis saat magazine habis (2–4 detik tergantung senjata), dan batal jika pemain mengganti senjata atau terkena serangan. Senjata tembak memiliki rarity Common, Uncommon, Rare, dan Unique. Ketiga Unique Weapon punya peran berbeda: Wasteland Shotgun untuk jarak dekat, Thunder Launcher untuk area, dan CORE Rifle untuk jarak jauh.
- **Storage 6 slot** menyimpan amunisi (maks. 60 per jenis), medkit (maks. 3), dan granat (maks. 5). Item penting seperti keycard dan fuse disimpan terpisah dan tidak memakai slot. Item dapat dibuang dengan tombol G atau di-drag keluar dari inventory dengan mouse, lalu jatuh sebagai pickup.
- **Medkit** memulihkan 50 HP, tetapi butuh sekitar 3 detik untuk dipakai. Pemain berjongkok sebentar lebih dulu (tidak bisa bergerak), lalu berdiri dan bisa bergerak pelan sampai bar progres penuh. Pemakaian batal jika pemain terkena serangan.

#### Game Levels

**Level 1: Ruined City.** Pemain berangkat dari kamp pengungsian di tepi hutan, lalu menyusuri jalan kota yang hancur saat malam **(usulan, sebelumnya senja)**, dengan mobil terbalik, gedung runtuh, dan lampu jalan yang berkedip. Di sini pemain belajar melompat, melakukan melee, menembak, dan menghindari duri serta lubang sambil menghadapi Mutant dan Soldier dasar yang menembak lebih lambat. Pemain memulai area ini hanya dengan melee, lalu menemukan peti berisi pistol setelah melewati rintangan pertama, dan peti berisi rifle di pertengahan level **(usulan)**. Level ditutup dengan duel melawan boss pertama, **The Mutated Brute**.

**Level 2: Abandoned Factory.** Suasana berubah menjadi lorong baja berkarat dengan mesin yang masih berdenyut. Pemain menghadapi platform bergerak, Soldier yang menembak lebih cepat, *turret* yang menyapu koridor, dan puzzle panel listrik yang harus diselesaikan untuk membuka pintu. Di jalur utamanya ada peti berisi shotgun **(usulan)**. Boss area ini adalah **Iron Beast**.

**Level 3: Contaminated Zone.** Hutan mutasi dan laboratorium yang diselimuti gas beracun. Pemain harus mengatur kecepatan di area gas dan menghadapi Monster yang jauh lebih sulit dibunuh. Penjaga zona ini adalah **The Mutant Guardian**.

**Final Area: The CORE Facility.** Seluruh mekanik sebelumnya digabungkan dalam fasilitas yang penuh jebakan, ditambah mini boss Core Sentinel. Pertarungan puncak melawan **The Commander** berlangsung dalam tiga fase. Pada fase terakhir, *Core Overload*, arena mulai retak dan runtuh di sekitar pemain.

Alur inti di setiap area: **Explore → Fight → Loot → Manage Storage → Find Secret → Boss Battle**. Kesulitan naik bertahap melalui jumlah musuh, HP musuh, damage sentuhan, dan HP boss yang bertambah di tiap level.

#### Player’s Controls

| Aksi | Tombol |
| --- | --- |
| Bergerak kiri / kanan | A / D |
| Lompat | Spasi |
| Bidik (ke segala arah) | Kursor mouse |
| Tembak | Klik kiri mouse (cadangan: J) |
| Bidik tanpa mouse | Tahan W untuk atas atau S untuk bawah **(usulan)**, ditambah A/D untuk diagonal |
| Melee | Klik kanan mouse atau F |
| Reload | R |
| Lempar granat (ke arah kursor) | Q |
| Pakai medkit | C |
| Dash (Nova) | Shift |
| Interaksi (peti, pintu, tuas, panel, item) | E |
| Buang item | G (atau drag dengan mouse di inventory) |
| Buka inventory (termasuk memilih senjata yang dibuang) | Tab |
| Pause | Esc |
| Ganti senjata | 1 (melee), 2 (ranged 1), 3 (ranged 2) |
| Lewati cutscene | Spasi |

*Pemetaan tombol masih usulan awal dan dapat berubah setelah playtest.*

**HUD:** menampilkan HP, sisa nyawa, senjata aktif, amunisi (isi magazine / cadangan di storage), boss HP, dan timer. Rincian tata letak ada di Design Document bagian 6.5.

#### Winning

Pemain menang setelah mengalahkan **The Commander**. Timer berhenti saat itu, lalu cutscene penghancuran **CORE SYSTEM** dan layar ending ditampilkan. Waktu total pemain tercatat di Ranking. Waktu total hanya masuk Ranking jika keempat area selesai.

#### Losing

Pemain gagal ketika HP habis atau jatuh ke lubang, dan kehilangan 1 dari 3 nyawa di area tersebut. Ia kembali ke **checkpoint terakhir** dengan HP penuh. Storage, amunisi, dan senjata kembali seperti saat checkpoint dilewati, semua musuh di area muncul kembali, dan boss kembali ke HP penuh di fase 1. Jika ketiga nyawa habis, area diulang dari awal dengan storage, amunisi, dan senjata seperti saat pertama masuk area tersebut, dan nyawa kembali menjadi 3, sementara timer area kembali ke nol. Nyawa dan HP kembali penuh saat pemain masuk area berikutnya. **Timer tidak di-reset saat respawn di checkpoint**, sehingga setiap kematian terasa seperti waktu yang terbuang.

#### End

Setelah ending, pemain kembali ke Main Menu dan bisa melihat posisinya di Ranking. Tidak ada data permainan yang disimpan selain Time Record. Setiap permainan berbeda karena waktu penyelesaian, senjata yang ditemukan, dan Secret Mission yang berhasil atau tidak berhasil ditemukan.

#### Why Is All This Fun?

- **Selalu ada dilema.** Slot storage terakhir diisi medkit atau amunisi? Senjata mana yang dibuang? Berburu Secret Mission demi Unique Weapon atau mengejar waktu tercepat?
- **Tiga gaya bermain.** Rex untuk serangan jarak dekat yang tangguh, Nova untuk mobilitas, dan Kai untuk serangan jarak jauh, sehingga game terasa berbeda di tiap percobaan.
- **Tekanan dari berbagai arah.** Musuh dengan kemampuan tersembunyi, trap, boss tiga fase, dan timer yang terus berjalan membuat pemain harus selalu waspada.
- **Dorongan bermain ulang.** Ranking lokal per username membuat pemain ingin mengalahkan rekor sendiri atau rekor teman.

### Key Features

- 2D Action Platformer / Run-and-Gun bergaya pixel art di dunia post-apocalyptic
- 3 karakter dengan kemampuan unik: Rex, Nova, dan Kai
- 4 area dengan 4 boss berpola serangan dan fase berbeda
- 4 jenis musuh dengan kemampuan tersembunyi
- Sistem storage 6 slot dan 2 senjata tembak yang menuntut keputusan strategis
- 3 Secret Mission tersembunyi dengan jalur bercabang dan hadiah Unique Weapon
- Time Record per area dan total, dengan Ranking lokal Top 10 berdasarkan username

## Design Document

Bagian ini menjelaskan cara kerja objek di dalam game (karakter, senjata, item, musuh, dan layar), cara mengendalikannya, dan properti yang dimilikinya. Semua angka di bagian ini mengikuti Game Elements di atas dan masih berupa nilai awal untuk playtest. Angka rinci seperti damage, kecepatan, jangkauan, dan durasi dicatat di dokumen pendukung Tabel Data. Bagian yang masih berupa usulan ditandai **(usulan)**, sedangkan yang belum diputuskan ditandai **(keputusan terbuka)**.

### 1. Design Guidelines

**Tujuan desain:** Last Resistance adalah game aksi platformer yang singkat dan intens. Pemain terus berada di bawah tekanan waktu dan sumber daya terbatas, dan setiap area menuntut keputusan kecil: senjata mana yang dibawa, item mana yang disimpan, dan apakah layak mengambil risiko memburu Secret Mission.

**Batasan kreatif:**

- **Scope tetap kecil.** Game hanya berisi 3 karakter, 3 main level, 1 Final Area, 3 Secret Mission, 4 boss, dan 1 mini boss. Tidak ada open world, multiplayer, crafting kompleks, skill tree, sistem RPG besar, character progression, atau procedural map.
- **Platform dan kontrol.** Game dibuat untuk PC / Laptop dengan Unity (C#) dan dimainkan dengan keyboard dan mouse. Semua aksi harus bisa dilakukan tanpa gamepad.
- **Visual.** Seluruh game memakai 2D pixel art bertema post-apocalyptic dengan sudut pandang side-scrolling, termasuk Secret Mission.
- **Satu pemain, tanpa internet.** Data yang disimpan hanya Time Record dan Ranking lokal di perangkat.
- **Adil dan mudah dibaca.** Setiap serangan boss diberi tanda sebelum terjadi. Pemain selalu tahu kenapa ia terkena damage: berkedip, terdorong, dan HP berkurang.
- **Cerita sama untuk semua karakter.** Perbedaan karakter hanya ada di HP, skill, dan kelebihannya, sehingga konten cerita dan cutscene cukup dibuat satu kali.
- **Prioritas MVP.** Versi pertama yang harus bisa dimainkan berisi satu level (Ruined City), satu boss (The Mutated Brute), satu Secret Mission, dan satu Unique Weapon, lengkap dengan kondisi menang dan kalah. Level 2, Level 3, dan Final Area dikembangkan setelah MVP berjalan.

### 2. Game Design Definitions

- **Fokus utama gameplay:** bergerak dari kiri ke kanan melewati musuh dan trap, mengatur senjata dan storage yang terbatas, lalu mengalahkan boss secepat mungkin. Alur inti setiap area adalah Explore → Fight → Loot → Manage Storage → Find Secret → Boss Battle.
- **Menang:** pemain mengalahkan The Commander di The CORE Facility. Timer berhenti, cutscene penghancuran CORE SYSTEM diputar, lalu ending ditampilkan dan waktu total masuk Ranking.
- **Kalah (kehilangan nyawa):** HP habis atau jatuh ke lubang. Pemain kehilangan 1 nyawa dan kembali ke checkpoint terakhir dengan HP penuh, dengan kondisi seperti saat checkpoint dilewati.
- **Game Over:** ketiga nyawa di satu area habis. Area diulang dari awal dengan storage, amunisi, dan senjata seperti saat pertama masuk area itu, nyawa kembali 3, dan timer area kembali ke nol. Game Over tidak mengakhiri sesi.
- **Transisi antar-level:** setelah boss area kalah, timer area berhenti dan split time disimpan ke Ranking. Peti persediaan muncul di arena, dan pemain sempat membukanya serta mengatur storage. Setelah itu pintu keluar arena terbuka, dan layar Area Result ditampilkan saat pemain melewatinya **(usulan: pintu keluar sebagai pemicu)**. Pemain lalu masuk area berikutnya dengan nyawa 3, HP penuh, dan timer area mulai dari nol. Storage, amunisi, senjata, dan Unique Weapon dibawa ke area berikutnya. Key item tidak dibawa ke area berikutnya karena setiap key item hanya dipakai di areanya sendiri.
- **Masuk area (usulan, revisi 28 November 2026):** saat area dimulai, layar tertutup kabut malam. Kabut tersibak ke kiri dan kanan, karakter terlihat dari dekat, lalu kamera mundur (zoom out) ke pandangan normal. Jadi karakter tidak muncul tiba-tiba. Selama sekitar 3,5 detik itu kendali dan HUD belum aktif, dan timer area belum berjalan. Timer mulai saat pemain bisa mengendalikan karakter (A.8). Versi penuh hanya saat pertama kali masuk area; setelah Ulangi Area, kabut cukup menipis singkat. Angkanya di Tabel Data 11.
- **Transisi ke Secret Mission:** pemain berinteraksi (E) dengan pintu tersembunyi yang ditemukan lewat petunjuk lingkungan. Setelah keluar, pemain kembali ke pintu masuk, dan checkpoint diletakkan tepat setelahnya.
- **Arah gerak dan kamera (usulan):** pemain boleh bergerak ke kiri dan ke kanan di antara checkpoint terakhir dan checkpoint berikutnya, tetapi tidak bisa kembali melewati checkpoint yang sudah dilewati. Kamera mengikuti pemain secara horizontal dan vertikal, karena Secret Mission dan jalur atas membutuhkan gerak vertikal. Tepi bawah layar dibatasi 3 tile di bawah permukaan tanah tempat pemain berpijak: satu baris permukaan tanah, lalu dua baris tanah yang makin gelap agar tidak mencolok. Kamera tidak turun saat pemain melompat (revisi 26 November 2026). Saat Boss Battle, pintu arena tertutup dan kamera dibatasi di dalam arena sampai boss kalah.
- **Akhir sesi:** setelah ending, atau saat memilih Main Menu dari menu Pause, pemain kembali ke Main Menu. Tidak ada progres yang disimpan selain Time Record.

### 3. Game Flowchart

Flowchart di bawah menunjukkan hubungan antara layar, alur permainan, kontrol pemain, dan kondisi akhir. Nomor pada kotak merujuk ke subbagian berikut.

*\[Sisipkan gambar: Flowchart-Last-Resistance.png\]*

#### 3.1 Menu

- Game dibuka → logo di atas latar reruntuhan kota → Main Menu.
- Main Menu: **Start Game**, **Ranking**, **Settings**, **Exit**.
- Start Game → input username → pilih karakter → Synopsis (3.2) → Ruined City.
- Ranking dan Settings kembali ke Main Menu. Exit menutup game.

#### 3.2 Synopsis

- Setelah memilih karakter, cutscene pembuka menceritakan The Collapse, serangan monster ke kamp, dan pesan radio tentang The Dominion **(usulan: cutscene berupa 4 panel pixel art berlapis yang bergerak pelan, misalnya parallax, ledakan CORE berdenyut, monster berjalan, dan radio menyala, dengan narasi dan teks; isi panelnya ada di Story Synopsis. Revisi 28 November 2026)**.
- Cutscene sama untuk Rex, Nova, dan Kai. Timer berhenti selama cutscene, dan cutscene bisa dilewati dengan menekan Spasi. Teks kecil "\[Spasi\] Lewati" tampil di pojok kanan bawah selama cutscene **(usulan)**.

#### 3.3 Game Play

- Area 1 sampai 4 dimainkan berurutan: Ruined City → Abandoned Factory → Contaminated Zone → The CORE Facility.
- Di setiap area: Explore → Fight → Loot → Manage Storage → (opsional) Secret Mission → Boss Battle → peti persediaan → pintu keluar arena → Area Result (6.9) → area berikutnya. Di Final Area, kemenangan atas The Commander langsung diikuti cutscene ending.
- Pause (Esc) dan Inventory (Tab) bisa dibuka kapan saja selama gameplay. Pause menghentikan timer, sedangkan Inventory tidak menghentikan timer maupun gameplay.

#### 3.4 Player Control

- Pemain mengendalikan karakter dengan keyboard dan mouse (rincian di 6.1).
- Aksi pemain memengaruhi properti pemain (4.2): menembak mengurangi amunisi, medkit menambah HP, mengambil item mengisi storage, dan terkena serangan mengurangi HP.

#### 3.5 Game Over (Winning and Losing)

- **Losing:** HP habis / jatuh ke lubang → nyawa − 1 → jika nyawa masih ada, respawn di checkpoint. Jika nyawa 0, layar Game Over → area diulang dari awal dan timer area kembali ke nol.
- **Winning:** The Commander kalah → timer berhenti → cutscene CORE SYSTEM dihancurkan (bisa dilewati dengan Spasi) → layar ending (6.11) → waktu total masuk Ranking → Main Menu.

### 4. Player Definition

Pemain mengendalikan satu penyintas, yaitu Rex, Nova, atau Kai. Ketiganya memakai kontrol, senjata, dan item yang sama. Yang berbeda hanya HP awal serta skill dan kelebihannya.

#### 4.1 Player Definitions

**Health**

- HP awal: Rex 150, Nova 100, Kai 90.
- Setiap area memberi 3 nyawa. HP habis atau jatuh ke lubang mengurangi 1 nyawa.
- HP kembali penuh saat respawn dan saat masuk area baru. Medkit memulihkan 50 HP.

**Weapons**

- **Senjata awal:** hanya melee. Pistol pertama didapat dari peti tetap setelah rintangan pertama di Ruined City. Senjata yang terlihat di concept art karakter (pistol pada Nova dan rifle pada Kai) hanya identitas visual, bukan senjata awal di dalam game.
- **Melee:** 1 senjata permanen, tanpa amunisi, jeda 0,4 detik. Melee setiap karakter: **Rex machete (parang)**, **Nova dagger (pisau)**, dan **Kai tongkat besi/baseball**.
- **Ranged:** maksimal 2 slot. Jenis yang direncanakan: pistol, shotgun, dan rifle, dengan rarity Common, Uncommon, Rare, dan Unique. Rifle Common dan shotgun Common didapat dari peti senjata tetap **(usulan, lihat 4.3)**.
- **Unique Weapon:** 1 per Secret Mission, memakai slot ranged dan amunisi khusus (3 magazine dari peti). Ketiganya punya peran berbeda:
  - **Wasteland Shotgun (jarak dekat):** setiap tembakan yang mengenai musuh biasa mendorongnya ke belakang dan menghentikan serangannya sesaat. Musuh yang terdorong ke lubang langsung kalah.
  - **Thunder Launcher (area):** peluru listrik meledak dan memberi damage area, lalu menyambar beberapa musuh di dekatnya. Shield Robot dan Core Sentinel yang terkena langsung batal, sama seperti terkena melee, dan turret yang terkena mati sesaat.
  - **CORE Rifle (jarak jauh):** tembakan energi menembus semua musuh biasa dalam satu garis sampai batas jangkauannya. Boss menghentikan tembakan ini, dan shield tetap menahannya.
  - Selain pembatalan shield Core Sentinel oleh Thunder Launcher, boss tidak terdorong atau terhenti oleh efek Unique Weapon, tetapi tetap menerima damage. Angka setiap efek dicatat di Tabel Data.
- **Granat:** dilempar ke arah kursor dengan lintasan melengkung dan memberi damage ke beberapa musuh sekaligus.
- Angka damage, fire rate, magazine, jangkauan, dan waktu reload setiap senjata dicatat di Tabel Data.

**Actions**

| Aksi | Keterangan |
| --- | --- |
| Bergerak | Kiri dan kanan. Karakter menghadap arah gerak; saat diam, menembak, atau melee menghadap ke sisi kursor (A.4) |
| Lompat | Semua karakter. Tinggi lompat bergantung pada lama tombol ditahan, dengan coyote time dan jump buffer sekitar 0,1 detik (nilai awal). Nova bisa double jump |
| Dash | Khusus Nova. Kebal 0,25 detik, cooldown 0,8 detik |
| Melee | Tanpa amunisi, jeda 0,4 detik |
| Tembak | Ke arah kursor, ke segala arah |
| Reload | Manual dengan R atau otomatis saat magazine habis, 2–4 detik. Batal jika ganti senjata atau terkena serangan |
| Ganti senjata | 1 melee, 2 ranged slot 1, 3 ranged slot 2 |
| Lempar granat | Ke arah kursor, lintasan melengkung, damage area |
| Pakai medkit | +50 HP, 3 detik. Diawali jongkok sebentar tanpa bisa bergerak (lama di Tabel Data 1), lalu pemain bisa bergerak, tetapi lebih lambat, dan tidak bisa menyerang **(usulan)**. Batal jika terkena serangan dan medkit tidak terpakai |
| Interaksi | Membuka peti, mengambil item dan senjata, menarik tuas, panel puzzle, pintu Secret Mission |
| Buang item | G atau drag keluar inventory. Item jatuh sebagai pickup |

#### 4.2 Player Properties

Setiap properti memberi feedback yang terlihat saat nilainya berubah.

| Properti | Nilai awal | Berubah karena | Feedback |
| --- | --- | --- | --- |
| HP | Rex 150 · Nova 100 · Kai 90 | Berkurang saat terkena serangan atau trap. Bertambah dengan medkit | Bar HP di HUD berubah. Karakter berkedip dan terdorong saat terkena serangan |
| Nyawa | 3 per area | Berkurang saat HP habis atau jatuh ke lubang | Ikon nyawa di HUD berkurang, lalu respawn di checkpoint |
| Kebal setelah terkena serangan | 1 detik | Aktif setiap terkena serangan | Karakter berkedip selama kebal |
| Kebal saat dash (Nova) | 0,25 detik | Aktif saat dash | Efek dash pada sprite **(usulan)** |
| Amunisi magazine | Sesuai senjata (Tabel Data) | Berkurang saat menembak, terisi saat reload | Angka kiri pada format "12 / 48" di HUD |
| Amunisi cadangan | Maks. 60 per jenis | Berkurang saat reload, bertambah saat mengambil amunisi | Angka kanan pada format "12 / 48" di HUD |
| Storage | 6 slot | Mengambil, memakai, atau membuang item | Isi slot di inventory. Pesan "storage penuh" atau "\[nama item\] penuh" jika tidak bisa mengambil item |
| Slot senjata | Melee + 2 ranged | Mengambil atau membuang senjata | Ikon senjata aktif di HUD. Notifikasi "slot senjata penuh" |
| Status reload | 2–4 detik | Menekan R atau magazine habis | Bar atau ikon reload di dekat karakter **(usulan)** |
| Status medkit | 3 detik | Menekan C | Bar progres di atas karakter. Hilang jika batal **(usulan)** |
| Kecepatan gerak, tinggi lompat, damage melee dasar | Kecepatan gerak dan damage melee di Tabel Data, tinggi lompat di 9.1 | Tetap, kecuali modifier karakter | — |

Modifier karakter: Rex damage melee +30% dan damage diterima −15%. Kai damage senjata tembak +25% dan jangkauan tembak 15% lebih jauh (nilai awal).

#### 4.3 Player Rewards (power-ups dan pick-ups)

Tidak ada power-up sementara dan tidak ada item penambah nyawa. Semua hadiah berupa pickup:

| Pickup | Efek | Cara pakai | Sumber |
| --- | --- | --- | --- |
| Medkit | Memulihkan 50 HP | Tekan C (3 detik) | Peti biasa, Soldier, peti persediaan |
| Amunisi pistol / shotgun / rifle | Menambah cadangan amunisi sesuai jenis | Otomatis masuk storage | Peti biasa, Soldier, peti persediaan |
| Granat | Serangan area | Tekan Q | Peti biasa, Soldier |
| Senjata tembak | Menambah atau mengganti senjata di slot ranged | Interaksi E | Peti senjata awal dan peti senjata tetap, peti biasa (jarang), Soldier (jarang), peti persediaan boss (jarang) |
| Unique Weapon | Senjata dengan efek khusus | Interaksi E pada peti Secret Mission | Peti Secret Mission |
| Amunisi Unique Weapon | 3 magazine amunisi khusus | Didapat bersama Unique Weapon | Peti Secret Mission saja |
| Key item (keycard, fuse) | Membuka pintu dan jalur, menyelesaikan puzzle | Otomatis dipakai saat interaksi dengan pintu atau panel **(usulan)** | Ditemukan di level |
| Checkpoint | Menyimpan posisi dan kondisi storage, amunisi, dan senjata untuk respawn | Otomatis saat dilewati | Diletakkan di level dan tepat setelah pintu keluar Secret Mission |

**Aturan peti dan drop (usulan, semua angka nilai awal untuk playtest):**

Persediaan utama pemain berasal dari peti, bukan dari musuh, supaya lebih masuk akal: makhluk seperti Mutant dan Monster tidak membawa amunisi.

- **Peti biasa** tersebar di beberapa titik di setiap area, sebagian di jalur utama dan sebagian di tempat tersembunyi yang perlu dijelajahi. Peti dibuka dengan E dan berisi 1 item acak: amunisi (selalu sesuai salah satu senjata yang sedang dibawa pemain), medkit, atau granat. Jika beruntung, peti berisi barang bagus, yaitu senjata rarity Uncommon atau Rare, dengan peluang **4%**. Jumlah peti biasa per area ada di 9.3, dan letaknya di Level Design Document.
- **Peti senjata awal** di Ruined City, setelah rintangan pertama, isinya tetap (tidak acak): pistol dan sekitar 1 magazine amunisi (nilai awal).
- **Peti senjata tetap (usulan):** selain peti senjata awal, ada peti berisi senjata dengan isi tetap di jalur utama: rifle Common di pertengahan Ruined City dan shotgun Common di Abandoned Factory. Setiap peti berisi senjata dan sekitar 1 magazine amunisinya (nilai awal, sama seperti peti senjata awal).
  - **Prototipe (usulan, revisi 28 November 2026):**
    - Karena Abandoned Factory belum dibuat, shotgun Common juga diletakkan di Ruined City, di peti tepat setelah CP3.
    - Peti rifle di akhir S3 juga berisi 3 granat, sampai storage dan peti biasa dibuat.
    - Setiap senjata atau granat yang didapat memunculkan petunjuk singkat, misalnya "Rifle didapat (tombol 3) + 3 granat (Q)".
- Jenis isi peti biasa (amunisi, medkit, granat, atau senjata) diundi sekali saat pemain pertama kali masuk area. Isinya tidak berubah saat pemain mati dan mengulang dari checkpoint, maupun setelah Game Over, agar Game Over tidak dipakai untuk mengundi ulang isi peti. Jenis amunisinya baru ditentukan saat peti dibuka, mengikuti salah satu senjata tembak yang sedang dibawa. Jika pemain tidak membawa senjata tembak, amunisi diganti medkit atau granat **(usulan)**. Peti yang dibuka setelah checkpoint tertutup kembali dengan isi yang sama.
- **Drop musuh disesuaikan dengan jenisnya:**
  - **Soldier** (manusia bersenjata) adalah satu-satunya musuh biasa yang menjatuhkan item. Peluangnya sekitar **30%**, paling banyak 1 item: amunisi, granat, atau medkit. Peluang menjatuhkan senjata 4%, berupa rifle sesuai senjata yang dibawa Soldier, dengan rarity yang ditentukan di Tabel Data **(usulan)**.
  - **Mutant, Monster, dan Robot** tidak menjatuhkan item.
  - Soldier bantuan (5.1) tidak menjatuhkan item, agar pemain tidak memancing bantuan untuk mengumpulkan item.
- **Peti persediaan setelah boss:** saat boss area kalah, sebuah peti persediaan muncul di arena boss. Isinya pasti 3 item, yaitu 1 medkit dan 2 amunisi, sebagai bekal untuk area berikutnya, ditambah peluang 25% berisi senjata rarity Rare. Di Final Area, peti persediaan berisi 1 medkit dan amunisi muncul setelah Core Sentinel kalah, sebagai persiapan melawan The Commander.
- **Peti Secret Mission** isinya tetap: Unique Weapon dan 3 magazine amunisi khususnya.
- **Senjata dari peti atau drop Soldier** datang dengan magazine terisi penuh. Jumlah magazine yang disebut pada isi peti adalah amunisi cadangan yang masuk storage **(usulan)**.
- Jika item tidak dapat diambil (storage penuh atau tumpukannya sudah maksimal), item tetap tergeletak di tanah atau tetap di dalam peti.
- Rincian isi peti dan drop Soldier dicatat di Tabel Data.

### 5. Musuh, Boss, dan Rintangan

Bagian ini menjelaskan perilaku musuh, aturan umum boss, dan cara kerja rintangan. Angka kecepatan, damage, jangkauan, dan durasi yang tidak disebut di sini dicatat di Tabel Data.

#### 5.1 Musuh

- HP musuh = HP dasar area (C.4) × pengali jenis musuh di tabel bawah.
- Serangan musuh biasa dan menyentuh tubuh musuh memberi damage sebesar damage sentuhan area (C.4), kecuali disebut lain di Tabel Data.
- Musuh di Secret Mission memakai angka area utamanya. Musuh yang jatuh ke lubang langsung kalah.
- Setiap kemampuan tersembunyi punya tanda visual dan suara, supaya pemain sempat bereaksi.

| Musuh | Muncul di | Pengali HP | Perilaku | Kemampuan tersembunyi | Tanda |
| --- | --- | --- | --- | --- | --- |
| Mutant | Semua area | ×1,5 **(usulan, revisi 28 November 2026: Mutant lebih tebal dan lebih besar)** | Mendekati pemain yang terlihat, lalu menerjang dan mencakar dari jarak dekat. Saat terhalang rintangan rendah (maksimal 2 tile), Mutant memanjat atau melompatinya agar pemain tidak bisa berlindung di balik puing (revisi 26 November 2026) | Mengamuk saat HP tinggal 20% | Benjolan mutasi menyala terang dan tubuh bergetar |
| Soldier | Semua area | ×1 | Berpatroli, lalu berhenti dan menembak saat pemain terlihat. Tidak mengejar ke platform lain. Menembak lebih lambat di Ruined City dan lebih cepat mulai Abandoned Factory | Soldier terakhir dalam kelompoknya memanggil bantuan | Memegang radio |
| Robot | Abandoned Factory, The CORE Facility | ×1,5 | Berjalan pelan dan menembakkan laser lurus | Memasang shield yang menahan tembakan | Perisai biru menyelubungi tubuh |
| Monster | Contaminated Zone, The CORE Facility | ×2,5 | Mengintai, lalu menerjang saat pemain dekat | Serangan khusus setelah menerima damage tertentu | Tubuh bersinar sebelum serangan khusus |

**Rincian kemampuan tersembunyi (nilai awal):**

- **Mutant mengamuk:** saat HP-nya tinggal 20% atau kurang, Mutant bergerak dan menyerang lebih cepat sampai kalah.
- **Soldier memanggil bantuan:**
  - Pemicu: Soldier menjadi yang terakhir tersisa dari kelompok berisi minimal 2 Soldier dan tidak dikalahkan dalam 3 detik. Soldier yang sejak awal berjaga sendirian tidak memanggil bantuan.
  - Soldier memegang radio sesaat. Jika ia dikalahkan sebelum selesai, bantuan batal.
  - Jumlah bantuan: 5 Soldier di Ruined City, 6 di Abandoned Factory, serta 7 di Contaminated Zone dan The CORE Facility. Mereka datang bertahap dari titik masuk yang ditentukan di Level Design Document, misalnya pintu gedung di depan pemain, dan tidak pernah muncul dari belakang pemain atau di dekat lubang.
  - Setiap kelompok hanya bisa memanggil bantuan satu kali. Soldier bantuan tidak bisa memanggil bantuan lagi, tidak menjatuhkan item (4.3), dan tidak dihitung dalam jumlah musuh di C.4.
- **Cara kerja Soldier di prototipe (usulan, revisi 28 November 2026; angkanya di Tabel Data 6):**
  - **Patroli:** Soldier berjalan bolak-balik di dekat posisi awalnya dan berhenti sebentar di setiap ujung. Ia berbalik di tepi platform atau dinding, jadi tidak pernah turun ke platform lain.
  - **Menembak:**
    - Saat pemain terlihat, Soldier berhenti dan menghadap pemain.
    - Tanda sebelum menembak: senapan diangkat, laras berkilau merah, dan terdengar bunyi kokang.
    - Peluru lurus ditembakkan ke arah pemain, tetapi tidak lebih miring dari batas sudut bidik. Peluru tertahan tanah dan platform.
    - Jika pemain lama hilang dari pandangan, Soldier kembali berpatroli.
  - **Radio:** saat memakai radio, terdengar dua bip lalu seruan minta bantuan. Seruan terputus jika Soldier kalah sebelum radio selesai.
  - **Soldier bantuan keluar dari dalam gedung:**
    - Pintu gedung menyala merah-jingga dari dalam (cahaya darurat Dominion) dan berbunyi.
    - Soldier bantuan melangkah keluar satu per satu, mula-mula berupa siluet gelap yang makin terang. Yang keluar berikutnya melangkah lebih jauh agar tidak bertumpuk di ambang pintu.
    - Pintu hanya dipakai jika berada di depan pemain (arah level), dalam jarak tertentu. Jika belum ada pintu yang memenuhi, bantuan menunggu.
    - Mayat Soldier bantuan memudar setelah beberapa detik.
- **Robot memasang shield:**
  - Pemicu: Robot terkena tembakan senjata tembak dan shield-nya tidak sedang dalam masa tunggu. Tembakan yang memicu shield tetap memberi damage.
  - Shield menahan semua damage dan efek dorong dari senjata tembak, termasuk Wasteland Shotgun dan CORE Rifle. Granat tetap memberi damage **(usulan)**, dan Thunder Launcher langsung membatalkan shield (4.1).
  - Shield aktif paling lama 4 detik. Selama itu Robot diam dan tidak menyerang.
  - Satu serangan melee langsung membatalkan shield dan tetap memberi damage.
  - Setelah shield berakhir atau dibatalkan, ada masa tunggu sebelum Robot bisa memasang shield lagi.
- **Monster mengeluarkan serangan khusus:**
  - Monster mencatat damage yang diterimanya. Setiap kali jumlahnya mencapai 35% HP maksimalnya, Monster langsung melakukan serangan khusus, lalu catatan damage kembali ke nol. Satu Monster melakukan serangan khusus paling banyak 2 kali.
  - Serangan khusus: Monster melompat, lalu menghantam tanah dan mengirim gelombang ke kiri dan kanan. Damage-nya lebih besar daripada serangan biasa, dan serangan ini tidak bisa disela.

#### 5.2 Boss

- **HP:** HP keempat boss dan mini boss mengikuti C.4 dan tidak memakai pengali.
- **Fase:** fase keempat boss berpindah saat HP-nya mencapai 67% dan 33% **(usulan)**. Mini boss Core Sentinel hanya memakai 2 fase dan berpindah fase saat HP-nya 50%. Saat berpindah fase, boss menampilkan animasi singkat dan tidak bisa terkena damage selama animasi itu **(usulan)**.
- **Tanda serangan:** setiap serangan didahului ancang-ancang yang terlihat dan terdengar. Di fase berikutnya, ancang-ancang dan jeda antar serangan makin singkat.
- **Charge:** boss terlalu tinggi untuk dilompati, jadi Charge berhenti saat menabrak penghalang atau dinding arena. Setelah menabrak, boss terdiam sesaat dan bisa diserang dengan aman. Penghalang di arena tidak bisa dihancurkan **(usulan)**. Aturan arena ada di 9.5.
- **Titik lemah:** setiap boss punya titik lemah yang hanya aktif saat boss terdiam, yaitu setelah Charge menabrak penghalang atau dinding arena, atau setelah shield Core Sentinel dibatalkan. Serangan yang mengenai titik lemah memberi damage tambahan (Tabel Data). Letak titik lemah setiap boss ada di Level Design Document.
- **Tahan dorongan:** boss tidak terdorong oleh Wasteland Shotgun dan tidak terhenti oleh serangan biasa, tetapi tetap menerima damage.
- **Damage sentuhan:** menyentuh tubuh boss memberi damage sentuhan area (C.4).
- **Serangan pemanggil:** Summon Minions (The Mutant Guardian) memanggil Mutant kecil, Drone Summon (The Commander) memanggil drone, dan Turret Call (Core Sentinel) mengaktifkan turret dinding. Summon Minions dan Drone Summon mendatangkan 2 musuh setiap kali dipakai, paling banyak 4 di arena sekaligus (nilai awal, dikunci saat Level 3 dan Final Area dirinci). Musuh yang dipanggil tidak menjatuhkan item.
- **Setelah boss kalah:** urutannya mengikuti Transisi antar-level di 2. Game Design Definitions.
- Pembagian serangan setiap boss per fase ada di Level Design Document.

#### 5.3 Rintangan dan Puzzle

Sebagian rintangan aktif terus, dan sebagian aktif berselang dengan tanda peringatan sebelum aktif. Saat pemain respawn, semua rintangan kembali ke kondisi awal, kecuali rintangan yang dimatikan lewat puzzle, yang mengikuti kondisi puzzle-nya (A.8) **(usulan)**.

| Rintangan | Cara aktif | Efek | Bisa dihancurkan? |
| --- | --- | --- | --- |
| Duri | Aktif terus | Mengurangi HP dan mendorong pemain | Tidak |
| Lubang | Aktif terus | Pemain kehilangan 1 nyawa. Musuh yang jatuh langsung kalah | Tidak |
| Duri jatuh | Lempeng duri tergantung di bagian gedung yang runtuh dengan ujung menghadap ke bawah **(usulan)**. Dipicu saat pemain melewati titik di bawahnya. Debu dan kerikil berjatuhan sebagai tanda sebelum jatuh. Jatuh sekali, lalu hancur | Mengurangi HP | Tidak |
| Aliran listrik | Ada yang aktif terus (kabel putus, genangan air) dan ada yang berselang. Yang berselang memercik sebagai tanda sebelum aktif. Sebagian bisa dimatikan lewat puzzle | Mengurangi HP dan mendorong pemain | Tidak |
| Gas beracun | Ada kabut yang diam (aktif terus) dan semburan pipa yang berselang. Semburan didahului desis | Mengurangi HP terus-menerus selama pemain berada di dalam gas, tanpa dorongan dan tanpa kebal 1 detik | Tidak |
| Turret | Aktif saat pemain berada di jangkauannya dan terlihat. Menembak beruntun, lalu jeda. Lampu merah menyala sebagai tanda | Setiap peluru mengurangi HP | Ya, selama aktif, dengan tembakan, melee, atau granat. Thunder Launcher mematikannya sesaat (4.1). Turret yang mati (dimatikan lewat puzzle atau hanya hiasan) tidak menyerang dan tidak bisa dihancurkan |
| Platform bergerak | Bergerak bolak-balik di jalur tetap | Tidak melukai. Pemain ikut terbawa saat berdiri di atasnya | Tidak |

**Puzzle:**

- Puzzle mulai muncul di Abandoned Factory (C.4) dan dipakai untuk membuka pintu atau jalur.
- Jenis puzzle **(usulan)**: tuas yang ditarik dengan E untuk membuka pintu atau mematikan rintangan, pintu terkunci yang dibuka dengan keycard, dan panel listrik yang harus dipasangi fuse agar listrik dari generator mengalir lewat kabel ke panel, lalu membuka pintu.
- Key item dipakai otomatis saat pemain berinteraksi dengan pintu atau panel (4.3).
- Puzzle tidak punya batas waktu sendiri, tetapi timer area tetap berjalan.
- Susunan puzzle di setiap level ada di Level Design Document.

### 6. User Interface (UI)

#### 6.1 Kontrol Pemain

Tangan kiri memegang keyboard untuk gerak dan aksi, tangan kanan memegang mouse untuk membidik, menembak, dan melee. Aksi yang paling sering dipakai (gerak, lompat, tembak, melee) berada di tombol yang paling mudah dijangkau.

| Aksi | Tombol |
| --- | --- |
| Bergerak kiri / kanan | A / D |
| Lompat (double jump untuk Nova) | Spasi |
| Bidik (ke segala arah) | Kursor mouse |
| Tembak | Klik kiri mouse (cadangan: J) |
| Bidik tanpa mouse | Tahan W untuk atas atau S untuk bawah **(usulan)**, ditambah A/D untuk diagonal |
| Melee | Klik kanan mouse atau F |
| Reload | R |
| Lempar granat (ke arah kursor) | Q |
| Pakai medkit | C |
| Dash (Nova) | Shift |
| Interaksi | E |
| Buang item | G (atau drag dengan mouse di inventory) |
| Ganti senjata | 1 (melee), 2 (ranged 1), 3 (ranged 2) |
| Inventory | Tab |
| Pause | Esc |
| Lewati cutscene | Spasi |

*Pemetaan tombol masih usulan awal dan dapat berubah setelah playtest.*

**Uji tata letak terburuk:** jika pemain memakai laptop tanpa mouse, game tetap bisa dimainkan dengan keyboard saja. J menembak ke arah hadap karakter, tahan W untuk bidik atas atau S untuk bidik bawah, dan tambahkan A/D untuk bidik diagonal. Melee memakai F. Granat (Q) dan medkit (C) berada dekat tombol gerak, jadi bisa ditekan bergantian dengan A/D tanpa melepas mouse. Semua tombol dapat diubah di Settings. Tombol cadangan J, W, dan S masih **(usulan)**.

#### 6.2 Main Menu

- Latar reruntuhan kota pixel art dengan kabut dan logo Last Resistance.
- Tombol: Start Game, Ranking, Settings, Exit. Dipilih dengan mouse.

#### 6.3 Input Username

- Kolom teks dengan batas 10 karakter dan tombol Lanjut.
- Jika kolom kosong, tombol Lanjut tidak aktif dan muncul pesan "Username tidak boleh kosong".

#### 6.4 Pilih Karakter

- Tiga kartu karakter: Rex, Nova, Kai. Setiap kartu menampilkan sprite, HP, serta skill dan kelebihannya.
- Klik kartu untuk memilih, lalu tombol Mulai.

#### 6.5 HUD (selama gameplay)

- **Kiri atas:** bar HP dan ikon nyawa (3).
- **Kanan atas:** timer area dan timer total.
- **Kiri bawah:** ikon senjata aktif dan amunisi "isi magazine / cadangan" (misalnya 12 / 48).
- **Kanan bawah:** jumlah granat dan medkit **(usulan)**. Prototipe baru menampilkan jumlah granat (ikon + "x3"); medkit menyusul bersama storage.
- **Atas tengah:** bar HP boss dan nama boss, hanya muncul saat Boss Battle.
- **Di sekitar karakter:** bar progres reload dan medkit **(usulan)**.
- **Penanda interaksi:** ikon tombol "\[E\]" muncul di atas peti, pintu, tuas, panel, pickup, dan pintu Secret Mission saat pemain berada tepat di dekatnya.
- **Petunjuk tombol:** di awal Ruined City, petunjuk singkat muncul untuk gerak, lompat, tembak, melee, dan interaksi, lalu hilang setelah pemain melakukan aksi itu.
- **Petunjuk Soldier bantuan:** saat Soldier pertama kali memakai radio di Ruined City, teks "Kalahkan Soldier sebelum bantuan datang!" muncul satu kali.
- **Notifikasi singkat di tengah layar:** "storage penuh", "\[nama item\] penuh" **(usulan)**, "slot senjata penuh", dan "Checkpoint".

*(Posisi elemen HUD adalah usulan dan dapat diubah setelah playtest.)*

#### 6.6 Inventory (Tab)

- Panel yang menutupi sebagian layar. Game dan timer tetap berjalan.
- Saat inventory terbuka, klik kiri dipakai untuk memilih dan menyeret item, jadi pemain tidak bisa menembak. Pemain tetap bisa bergerak dengan keyboard **(usulan)**.
- **Loadout senjata:** melee (permanen), ranged slot 1, ranged slot 2.
- **Storage:** grid 6 slot (2 × 3), setiap slot menampilkan ikon item dan jumlah tumpukan.
- **Key item:** baris terpisah di bawah storage, tidak memakai slot.
- **Aksi:** pilih item lalu tekan G, atau drag item keluar panel untuk membuangnya. Saat muncul notifikasi "slot senjata penuh", pemain memilih senjata di loadout untuk dibuang, lalu menekan E untuk mengambil senjata baru.

#### 6.7 Pause (Esc)

- Layar diredupkan dan timer berhenti.
- Tombol: **Lanjutkan**, **Settings**, **Main Menu**.
- Memilih Main Menu memunculkan konfirmasi "Progres permainan akan hilang. Lanjut?" **(usulan)**.

#### 6.8 Settings

- Bisa dibuka dari Main Menu dan menu Pause.
- **Audio:** volume musik dan volume efek suara.
- **Tampilan:** fullscreen atau windowed. Resolusi mengikuti layar laptop (Technical Specs).
- **Kontrol:** mengubah pemetaan tombol keyboard dan mouse, termasuk tombol tembak cadangan. Tersedia tombol untuk mengembalikan pengaturan default **(usulan)**.

#### 6.9 Area Result

- Muncul di tiga area pertama saat pemain keluar lewat pintu arena boss, setelah membuka peti persediaan. Di Final Area tidak ada Area Result: kemenangan atas The Commander langsung diikuti cutscene ending.
- Menampilkan nama area, waktu area (split time), total waktu sementara, apakah Secret Mission ditemukan, dan berapa kali Game Over terjadi di area itu. Jumlah Game Over tidak memengaruhi Ranking.
- Tombol: Lanjut ke area berikutnya.

#### 6.10 Game Over

- Muncul saat ketiga nyawa di satu area habis, dengan teks "GAME OVER" dan nama area.
- Timer area berhenti selama layar ini tampil dan kembali ke nol saat area diulang.
- Tombol: **Ulangi Area** (mulai dari awal area dengan kondisi saat pertama masuk) dan **Main Menu**.

#### 6.11 Ending

- Setelah cutscene CORE SYSTEM dihancurkan, layar ending menampilkan waktu total dan waktu setiap area.
- Tombol: **Lihat Ranking** dan **Main Menu**.

#### 6.12 Ranking

- Tab atau pilihan: Ruined City, Abandoned Factory, Contaminated Zone, The CORE Facility, dan Total.
- Setiap tab menampilkan Top 10: peringkat, username, dan waktu terbaik. Kolom karakter yang dipakai **(usulan)**.
- Tombol Kembali ke Main Menu.

### 7. Visuals

#### 7.1 Gaya dan Keterbacaan

- **Gaya:** 2D pixel art post-apocalyptic dengan sudut pandang side-scrolling di seluruh game, termasuk Secret Mission.
- **Referensi suasana:** Super Mario Bros untuk kejelasan platform dan rintangan, dan Metal Slug untuk aksi tembak, ledakan, dan boss besar. Referensi hanya dipakai sebagai inspirasi, bukan aset final.
- **Kesan:** dunia yang hancur dan berbahaya, tetapi tetap mudah dibaca. Pemain harus selalu bisa membedakan platform, bahaya, musuh, dan item dengan cepat.

**Aturan keterbacaan:**

1. **Pemain paling menonjol.** Sprite karakter memakai warna yang kontras dengan latar dan garis tepi gelap.
2. **Bahaya selalu berwarna peringatan.** Duri, listrik, gas beracun, dan area serangan boss memakai merah, kuning, atau hijau terang yang tidak dipakai untuk dekorasi biasa.
3. **Serangan selalu diberi tanda.** Tanda kemampuan tersembunyi musuh (5.1), ancang-ancang boss (5.2), dan tanda rintangan (5.3) harus terlihat jelas.
4. **Objek penting mudah dikenali.** Pickup sedikit berkilau atau naik-turun pelan **(usulan)**, dan penanda "\[E\]" muncul di atas objek yang bisa dipakai (6.5).
5. **Latar tidak mengganggu.** Lapisan latar belakang dibuat lebih redup dan kurang detail daripada lapisan tempat pemain bergerak.

#### 7.2 Ukuran dan Skala

Resolusi dasar 640 × 360 dan tile 32 × 32 px (Technical Specs). Ukuran di bawah adalah tinggi badan, dan semuanya nilai awal.

| Elemen | Tinggi | Dalam tile |
| --- | --- | --- |
| Pemain (Rex, Nova, Kai) | 64 px | 2 |
| Soldier dan Robot | 64 px | 2 |
| Mutant | 90 px **(usulan, revisi 28 November 2026: lebih besar dan kekar)** | 2,8 |
| Monster | 96 px | 3 |
| Core Sentinel (mini boss) | 144 px | 4,5 |
| The Mutated Brute | 192 px (3× pemain) | 6 |
| Iron Beast | 224 px (3,5× pemain) | 7 |
| The Mutant Guardian dan The Commander | 240 px (3,75× pemain, dua pertiga tinggi layar) | 7,5 |
| Senjata yang dipegang (panjang) | 16 px (pistol) sampai 40 px (rifle) | — |
| Ikon item dan senjata di HUD dan inventory | 32 × 32 px | 1 |

Perbandingan ukuran di concept art (Brute 3,5×, Iron Beast 4,5×, Guardian dan Commander 5,5× pemain) sengaja diperkecil agar boss tidak memenuhi layar dan pemain masih punya ruang untuk bergerak. Bentuk dan detail boss tetap mengikuti concept art.

#### 7.3 Suasana per Area

| Area | Warna utama | Aksen | Objek khas | Suasana |
| --- | --- | --- | --- | --- |
| Ruined City | Abu-abu beton, cokelat debu, langit malam biru gelap berbintang dengan bulan **(usulan, sebelumnya senja oranye keunguan)**. Awal area: hutan dan kamp pengungsian | Kuning lampu jalan yang berkedip, oranye karat | Gedung runtuh, mobil terbalik, jalan rusak, lampu jalan | Kota mati yang sepi dan berkabut saat senja |
| Abandoned Factory | Cokelat karat, baja abu kebiruan | Oranye percikan mesin, merah lampu peringatan | Lorong baja, mesin, conveyor, platform bergerak, panel listrik | Bising, sempit, dan berbahaya |
| Contaminated Zone | Hijau toksik, ungu mutasi | Putih kusam laboratorium, hijau terang gas | Pohon dan tanaman mutasi, kabut gas, ruang laboratorium rusak | Asing, beracun, dan mencekam |
| The CORE Facility | Logam gelap, hitam | Biru-cyan cahaya CORE, berubah merah saat Core Overload | Dinding logam, pipa energi, inti CORE | Puncak ketegangan |
| Secret Mission | Versi lebih gelap dari area utamanya | Satu warna aksen khusus **(usulan)** | Ruang bawah tanah atau ruang tersembunyi | Tertutup, sempit, dan misterius |

Kode warna final ditentukan saat membuat tileset Ruined City **(keputusan terbuka)**.

#### 7.4 Efek Visual dan Feedback

- Kilatan moncong senjata, jejak peluru, dan percikan saat peluru mengenai sasaran. Thunder Launcher memakai ledakan dan sambaran listrik, sedangkan CORE Rifle memakai sinar energi biru-cyan yang menembus musuh.
- Tebasan melee dan ledakan granat.
- Karakter berkedip putih atau merah saat terkena serangan dan selama 1 detik kebal.
- Jejak bayangan saat Nova melakukan dash.
- Hentakan dan debu saat Wasteland Shotgun mendorong musuh **(usulan)**.
- Tanda kemampuan tersembunyi musuh (5.1), ancang-ancang serangan boss, dan efek perpindahan fase.
- Benturan saat boss menabrak penghalang setelah Charge.
- Tanda rintangan (5.3): debu sebelum duri jatuh, percikan sebelum listrik aktif, desis dan kabut sebelum gas menyembur, dan lampu merah sebelum turret menembak.
- Darah atau cairan mutasi sederhana yang tidak berlebihan **(usulan)**.
- Checkpoint berupa tiang atau suar yang menyala saat dilewati **(usulan)**, dan cahaya singkat saat peti dibuka.
- Retakan dan runtuhan arena saat Core Overload.

#### 7.5 Gaya UI

- Panel gelap semi-transparan dengan bingkai logam berkarat dan font pixel yang mudah dibaca **(usulan)**.
- Warna HUD: bar HP hijau yang berubah merah saat menipis, nyawa berupa ikon, amunisi dan timer berwarna putih, serta bar HP boss merah. Tata letaknya ada di 6.5.

Daftar animasi, ukuran frame, pengaturan impor di Unity, daftar aset, dan status aset ada di Art & Audio Guide.

### 8. Audio

#### 8.1 Arah Audio

- **Suasana musik:** tegang dan gelap, dengan nuansa industri dan elektronik yang sesuai dunia post-apocalyptic. Musik boss lebih cepat dan keras.
- **Prinsip suara:** setiap aksi penting pemain dan setiap bahaya punya suara yang jelas, supaya pemain bisa bereaksi walaupun tidak melihatnya langsung, misalnya ancang-ancang boss, Soldier yang memanggil bantuan, dan listrik yang akan aktif.
- **Narasi:** cutscene pembuka dibacakan narator dengan gaya bercerita yang lembut, sesuai teks panel di Story Synopsis. Pesan radio The Dominion dibacakan suara lain dengan efek radio.
  - Suara prototipe dibuat dengan TTS lokal VoxCPM2 (lisensi Apache-2.0). Ada dua pilihan narator: Sari (wanita, dipakai sekarang) dan Bima (pria). Pesan radio The Dominion memakai suara pria yang dingin. Pilihan akhir menunggu keputusan tim **(usulan, revisi 28 November 2026)**.
  - Nada narasi biasa seperti orang bercerita (tidak diberatkan), dengan tempo sedang. "CORE" diucapkan "kor". Setiap kalimat dibuat 5 kali, lalu dipilih yang pengucapannya paling jelas menurut pengenal suara bahasa Indonesia **(usulan)**.
  - Musik dikecilkan selama narasi berbicara, dan narasi memakai volume efek suara **(usulan)**.
  - Soldier yang memanggil bantuan berseru lewat radio, misalnya "Kontak! Kirim bantuan!" dan "Markas! Butuh bantuan, cepat!" **(usulan)**.
- **Pengaturan:** volume musik dan volume efek suara diatur terpisah di Settings (6.8).

#### 8.2 Musik (BGM)

| Track | Dipakai di | Catatan |
| --- | --- | --- |
| Main Menu | Main Menu, Input Username, Pilih Karakter, Ranking, Settings | Pelan dan suram |
| Ruined City | Level 1 | Loop |
| Abandoned Factory | Level 2 | Loop, unsur suara mesin |
| Contaminated Zone | Level 3 | Loop, nuansa asing |
| The CORE Facility | Final Area | Loop, paling tegang |
| Secret Mission | Ketiga Secret Mission | Lebih sunyi dan misterius **(usulan)** |
| Boss Battle | Tiga boss area dan Core Sentinel | Cepat dan keras |
| Final Boss | The Commander | Track khusus, makin intens saat Core Overload **(usulan)** |
| Cutscene | Cutscene pembuka dan cutscene ending | — |
| Jingle Area Clear | Layar Area Result | Pendek, tidak di-loop |
| Jingle Game Over | Layar Game Over | Pendek, tidak di-loop |

#### 8.3 Efek Suara (SFX)

| Kelompok | Efek suara |
| --- | --- |
| Pemain | Langkah, lompat, double jump (Nova), dash (Nova), mendarat, terkena serangan, mati, respawn |
| Senjata | Tebasan melee (per jenis), tembakan pistol, shotgun, rifle, dan setiap Unique Weapon (termasuk sambaran listrik Thunder Launcher), reload mulai, selesai, dan batal, magazine kosong, ganti senjata, lempar granat, ledakan granat |
| Item | Membuka peti, mengambil item, mengambil senjata, membuang item, memakai medkit (proses), medkit selesai, medkit batal |
| Musuh | Suara khas Mutant, Soldier, Robot, dan Monster; serangan, terkena, dan mati; Mutant mengamuk; Soldier memanggil bantuan lewat radio; shield Robot aktif, menahan tembakan, dan pecah karena melee; ancang-ancang serangan khusus Monster |
| Boss | Ancang-ancang serangan, setiap jenis serangan, tabrakan Charge ke penghalang, perpindahan fase, kalah, dan retakan arena saat Core Overload |
| Rintangan dan puzzle | Retakan sebelum duri jatuh, duri jatuh, percikan dan aliran listrik, desis dan semburan gas, turret menembak dan hancur, pintu terbuka, tuas, panel puzzle aktif, checkpoint aktif, masuk dan keluar pintu Secret Mission |
| UI | Hover dan klik tombol, buka dan tutup inventory, pause, notifikasi "storage penuh", "\[nama item\] penuh", dan "slot senjata penuh", mengetik username |

Format file, penamaan, dan status aset audio ada di Art & Audio Guide.

### 9. Level Specs

Bagian ini berisi aturan yang berlaku untuk semua level. Peta segmen, letak musuh, peti, dan checkpoint, susunan Secret Mission dan puzzle, serta pembagian serangan boss per fase di setiap level ada di Level Design Document.

#### 9.1 Metrik Gerak dan Ukuran Level

Tile 32 × 32 px dan tinggi pemain 2 tile (7.2). Semua angka adalah nilai awal dan dikunci setelah prototipe movement selesai.

| Metrik | Maksimal | Batas aman untuk jalur wajib |
| --- | --- | --- |
| Lompatan biasa: tinggi | 3 tile | 2 tile |
| Lompatan biasa: celah horizontal sambil bergerak | 4 tile | 3 tile |
| Double jump Nova: tinggi | 5 tile | Hanya untuk jalan pintas atau peti tersembunyi |
| Dash Nova: jarak | 3 tile | Hanya untuk jalan pintas atau peti tersembunyi |

- Jalur wajib harus bisa dilewati Rex dan Kai, yang tidak punya double jump dan dash, dengan batas aman, bukan batas maksimal.
- Kemampuan Nova hanya membuka jalan pintas atau peti tersembunyi, bukan jalur wajib.
- Langit-langit di tempat pemain melompat minimal 5 tile di atas lantai (tinggi pemain 2 tile ditambah lompatan 3 tile), agar lompatan tidak terpotong.

#### 9.2 Struktur Area dan Checkpoint

- Setiap area dibagi menjadi beberapa segmen. Setiap segmen mengajarkan atau menguji satu hal, dan segmen terakhir sebelum arena boss menggabungkan semua yang sudah dipelajari.
- Checkpoint diletakkan di awal segmen penting, tepat setelah pintu keluar Secret Mission (wajib, A.7), dan tepat sebelum arena boss.
- Checkpoint juga menjadi batas satu arah, sehingga pemain tidak bisa kembali melewatinya (2. Game Design Definitions). Karena itu pintu Secret Mission selalu berada sebelum checkpoint wajibnya.
- Kondisi saat respawn mengikuti A.8.

#### 9.3 Isi Setiap Area

Jumlah musuh mengikuti C.4 dan hanya menghitung musuh di jalur utama, tanpa musuh Secret Mission dan Soldier bantuan. Peti biasa disediakan sekitar 1 untuk setiap 3 musuh: separuh di jalur utama dan separuh di tempat tersembunyi (atap, jalur atas, atau cabang). Secret Mission tidak berisi peti biasa, hanya peti Unique Weapon.

| Area | Musuh jalur utama | Rintangan dan puzzle | Peti biasa | Peti lain | Secret Mission (hadiah) | Boss |
| --- | --- | --- | --- | --- | --- | --- |
| Ruined City | 13: 8 Mutant dan 5 Soldier **(usulan: 4 Mutant tambahan di segmen S5b, di atas rumus C.4)** | Duri, lubang, duri jatuh, platform bergerak **(usulan, hanya di S5)**. Tanpa puzzle | 4 | Peti senjata awal (pistol), peti senjata tetap (rifle + 3 granat, **usulan**), peti shotgun setelah CP3 **(usulan prototipe)**, peti Secret Mission, peti persediaan | Shelter B-12 (Wasteland Shotgun) | The Mutated Brute |
| Abandoned Factory | 12: Soldier, Robot, dan Mutant | Platform bergerak, listrik, turret, dan puzzle panel listrik | 5 | Peti senjata tetap (shotgun), peti Secret Mission, peti persediaan | Hidden Armory (Thunder Launcher) | Iron Beast |
| Contaminated Zone | 15: Monster, Mutant, dan Soldier | Gas beracun dan bahaya lingkungan, ditambah rintangan sebelumnya | 5 | Peti Secret Mission, peti persediaan | CORE Laboratory (CORE Rifle) | The Mutant Guardian |
| The CORE Facility | 18: semua jenis musuh | Semua rintangan dan puzzle | 5 | Peti persediaan setelah Core Sentinel | Tidak ada | Core Sentinel (mini boss), lalu The Commander |

#### 9.4 Secret Mission

- Pintu Secret Mission tidak ditandai langsung, tetapi didahului minimal 2 petunjuk lingkungan yang terlihat dari jalur utama, misalnya lampu yang masih menyala, kabel, catatan, radio, simbol, atau pintu yang mencurigakan **(usulan)**.
- Bentuk dan konsep setiap Secret Mission mengikuti A.7.
- Ruang peti di ujung Secret Mission tidak berisi musuh **(usulan)**, agar pemain bisa memilih senjata yang dibuang lewat inventory dengan aman.

#### 9.5 Arena Boss

- Lebar minimal 40 tile (2 layar) dan datar, dengan ruang kosong di atas kepala pemain karena boss bisa setinggi 7,5 tile.
- Arena boss yang punya serangan Charge harus punya penghalang (mobil, mesin, atau pilar) untuk berlindung, karena boss terlalu tinggi untuk dilompati (5.2). Penghalang harus jelas terlihat sebagai benda padat yang bisa dinaiki.
- Tidak ada lubang di arena boss **(usulan)**.
- Pintu arena dan urutan setelah boss kalah mengikuti 2. Game Design Definitions. Pintu keluar arena baru terbuka setelah peti persediaan dibuka.

#### 9.6 Target Durasi (usulan)

- Jalur utama satu area tanpa Secret Mission: 5–8 menit untuk pemain baru.
- Secret Mission: tambahan 2–3 menit.
- Target ini dipakai saat playtest untuk memeriksa apakah level terlalu panjang atau terlalu pendek.
