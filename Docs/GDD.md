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

Game dimainkan oleh 1 pemain (single player). Tidak ada input username dan tidak ada pemilihan karakter: tombol **MULAI** dari Main Menu langsung membuka layar **Pilih Map (6.13)**, dan Time Record serta progres arena disimpan di satu profil lokal **(usulan: nama di Ranking "PEMAIN")**.

Karakter yang dimainkan adalah **Rex** (sprite pixel art buatan tim, tinggi 64 px), seorang penyintas bersenjata **rifle** dan serangan melee permanen. Pemain menembus tiga area post-apocalyptic, menghadapi musuh, rintangan lingkungan, ruang rahasia (Secret Mission), boss di akhir tiap area, dan tekanan waktu.

*Catatan cakupan versi saat ini:* Game berfokus pada **3 map utama** (*Ruined City*, *Abandoned Factory*, dan *Contaminated Zone*) dengan **2 jenis musuh biasa** (*Zombie Man* dan *Soldier dasar*) serta **1 boss area** di akhir setiap map (*Satpam Mutan*, *Sang Jagal*, dan *SUBJECT-07*). Area ke-4 (*The CORE Facility* beserta *The Commander*), varian musuh tambahan, NPC penyintas, dan puzzle map lama dinonaktifkan/disembunyikan pada versi build saat ini sampai keputusan pengembangan lanjutan dari tim.

### 2. Objectives

- **Utama:** menembus tiga wilayah yang dikuasai wabah dan pasukan *The Dominion* (*Ruined City*, *Abandoned Factory*, dan *Contaminated Zone*), mengalahkan boss penjaga di akhir setiap area untuk membuka pintu keluar, dan menamatkan permainan.
- **Opsional:** menemukan dan menyelesaikan **Secret Mission** di setiap area untuk memperoleh amunisi khusus, serta mengejar **Time Record** tercepat (per area maupun waktu total satu permainan utuh).

### 3. Procedures

- Saat aplikasi dibuka, pemain melihat **Layar Pembuka dan Loading (6.14)** lalu masuk ke **Main Menu (6.2)**.
- Pemain menekan **MULAI** untuk membuka **Pilih Map (6.13)**, lalu memulai dari *Ruined City* atau memilih map lain yang sudah terbuka.
- Di setiap area, pemain bergerak dari kiri ke kanan (dan bebas kembali ke kiri), memanjat tangga lurus maupun tangga miring, melompat, membidik 5 arah dengan crosshair mouse, melawan musuh dengan melee atau rifle, mengambil item dari peti dan drop Soldier, serta mengatur 6 slot storage.
- Pemain menghindari rintangan lingkungan, dapat mencari key item untuk masuk ke **Secret Mission** opsional, lalu memasuki ruang boss di ujung area dan mengalahkan boss area agar pintu keluar terbuka.
- Setiap area memberi **3 nyawa**. Jika HP habis atau pemain jatuh ke lubang, pemain kehilangan 1 nyawa dan kembali ke checkpoint terakhir.
- Alur inti setiap area: **Explore → Fight → Loot → Manage Storage → Find Secret → Defeat Boss → Exit.**

### 4. Rules

- **Melee permanen:** Rex selalu memiliki 1 serangan melee (pukulan popor dan tinju) tanpa amunisi dengan jeda 0,4 detik, tidak bisa dibuang, dan mendapat bonus damage +30%.
- **Senjata tembak tetap:** Rex memakai **rifle** sejak awal *Ruined City* (1 magazine penuh = 30 peluru + 1 magazine cadangan di storage). Senjata ini tidak bisa diganti, ditukar, atau dibuang.
- **Dua slot amunisi ranged:** **slot 1** untuk amunisi biasa dan **slot 2** untuk amunisi khusus dari Secret Mission. Slot 2 kosong sampai pemain memperoleh amunisi khusus. Isi magazine kedua slot dicatat terpisah, sehingga berganti slot tidak membuang peluru **(usulan)**.
- **Crosshair dan tembakan 5 arah:** crosshair tampil di posisi mouse selama gameplay. Rex langsung menghadap sisi crosshair dan memakai pose bidik sesuai arahnya (lurus atas, serong atas, depan, serong bawah, dan lurus bawah saat di udara; di tanah menjadi serong bawah) baik saat diam, berlari, maupun di udara. Berlari dengan crosshair di belakang tubuh memutar langkah mundur. Klik kiri menembak ke arah bidik. Jika memakai tombol tembak cadangan keyboard **J**, crosshair disembunyikan dan Rex menghadap arah gerak sampai mouse digerakkan lagi.
- **Amunisi khusus:** hanya didapat dari peti Secret Mission (tidak dijatuhkan musuh dan tidak ada di peti biasa), sebanyak **60 peluru (2 magazine rifle)** per Secret Mission (Tabel Data 4). Setelah habis, slot 2 kosong kembali. Jenisnya per area: **Amunisi Kejut** (*Ruined City*), **Amunisi Listrik** (*Abandoned Factory*), dan **Amunisi CORE** (*Contaminated Zone*). Rincian efeknya ada di bagian 4.1.
- **Reload:** manual dengan tombol **R** atau otomatis saat magazine habis (3 detik untuk rifle Common). Amunisi diambil dari storage. Reload batal jika pemain mengganti slot atau terkena serangan.
- **Tingkat senjata (rarity):** senjata dimulai dari tingkat **Common**, lalu dapat naik ke **Uncommon** dan **Rare** setiap kali mengambil **kit upgrade**. Tingkat senjata meningkatkan damage, kapasitas magazine, kecepatan tembak, dan jangkauan (Tabel Data 3), serta dibawa ke area berikutnya.
- **Storage 6 slot:** setiap jenis item menempati 1 slot dan kosong kembali saat tumpukannya habis. **Key item** (kunci palka, sekring, kartu ID) disimpan terpisah dan tidak memakai slot storage.
- **Aturan mengambil item:**
  - Jika jenis item sudah ada di storage dan tumpukan belum penuh, item ditambahkan ke tumpukan. Jika tidak muat semua, diambil sebanyak yang muat dan sisanya tetap tergeletak **(usulan)**.
  - Jika tumpukan sudah maksimal, item tidak diambil dan muncul pesan `"[NAMA ITEM] PENUH"` **(usulan)**.
  - Jika jenis item belum ada dan masih ada slot kosong, item masuk ke slot baru.
  - Jika semua slot penuh, muncul pesan `"STORAGE PENUH"` dan pemain harus memakai atau membuang item lebih dulu.
- **Membuang item:** pilih item di inventory lalu tekan **G**, atau seret (*drag*) item keluar panel dengan mouse. Item jatuh sebagai pickup di posisi pemain dan hanya bertahan sampai pemain melewati checkpoint berikutnya.
- **HP, kebal, dan nyawa:** HP awal Rex adalah **150** dengan pengurangan damage diterima **−15%**. Setelah terkena serangan, Rex kebal **1 detik** dan terdorong singkat ke belakang (0,15 detik). Jika HP habis, Rex kehilangan 1 nyawa dan respawn di checkpoint terakhir dengan HP penuh. Jika ketiga nyawa habis (**Game Over**), area diulang dari awal dengan bekal seperti saat pertama masuk area tersebut, nyawa kembali 3, dan timer area kembali ke nol.
- **Rintangan:** jatuh ke lubang atau kolam limbah/cairan beracun langsung menghilangkan 1 nyawa. Rintangan lain (duri, duri jatuh, aliran listrik, gas beracun, turret) mengurangi HP (5.3).
- **Medkit:** memulihkan **50 HP** dalam waktu **3 detik**. Saat **C** ditekan, Rex berjongkok sebentar (0,6 detik, tidak bisa bergerak) untuk membuka medkit, lalu berdiri dan dapat berjalan pelan (50% kecepatan normal) dengan bar progres di atas kepala sampai 3 detik selesai. Jika terkena serangan atau mati sebelum selesai, pemulihan batal dan medkit tidak terpakai.
- **Boss area dan pintu keluar:** setiap area diakhiri pertarungan melawan boss area di ruang boss tertutup. Pintu keluar area baru terbuka setelah boss area dikalahkan.

### 5. Resources

- HP, nyawa (3 per area), amunisi rifle biasa, amunisi khusus, medkit (+50 HP), granat, tingkat senjata, 6 slot storage, dan waktu.
- Didapat dari peti biasa di level, drop Soldier, peti persediaan sebelum ruang boss / dekat pintu keluar, dan peti Secret Mission.
- Batas tumpukan per slot storage (nilai awal): amunisi maksimal 60 per jenis, medkit 3, dan granat 5. Amunisi di dalam magazine tidak memakai slot storage.
- Semua angka adalah nilai awal untuk playtest dan dirinci di *Docs/Tabel-Data.md*.

### 6. Conflict

- **Musuh biasa:** *Zombie Man* dan *Soldier dasar* (dengan kemampuan memanggil bantuan lewat radio).
- **Boss area:** *Satpam Mutan* (Level 1), *Sang Jagal* (Level 2), dan *SUBJECT-07* (Level 3), masing-masing dengan 3 fase dan 3 serangan khusus mulai fase 2.
- **Hambatan:** duri, lubang, duri jatuh, platform bergerak, aliran listrik, gas/cairan beracun, dan turret.
- **Dilema pemain:** mengatur 6 slot storage (medkit, amunisi biasa, granat, atau amunisi khusus), memilih kapan memakai amunisi khusus yang terbatas, serta menimbang risiko mencari Secret Mission melawan target Time Record tercepat.

### 7. Boundaries

Dunia permainan saat ini terdiri atas **tiga area utama** (*Ruined City*, *Abandoned Factory*, dan *Contaminated Zone*) dengan sudut pandang side-scrolling 2D. *The CORE Facility* tersimpan di proyek sebagai rencana pengembangan lanjutan dan disembunyikan dari menu serta build saat ini.

Setiap area utama memiliki satu **Secret Mission** opsional berupa ruangan tertutup berukuran 960 × 540 px (30 × 17 tile) dengan visual lebih gelap dan rintangan rapat. Pintunya berada di layar terakhir sebelum ruang boss dan terkunci sampai pemain menemukan **key item** Secret Mission di level tersebut. Di dalam ruang, pemain menyelesaikan **misi kecil** agar peti amunisi khusus terbuka **(usulan)**. Setiap ruang rahasia dijaga 2 musuh **(usulan)**.

- **Ruined City – Ruang Pemancar Radio Kota:** lantai 3 dan 2 stasiun Radio Kota, dimasuki lewat palka bergembok di atap. Kunci palka ada di jalur atas level. Misi: ambil jeriken bensin, isi genset sampai lampu menyala, lalu siarkan SOS ke Zona Aman di meja siaran. Rintangan: lantai jebol, kabel putus memercik berkala, dan genangan air bersetrum. Dijaga 2 Zombie Man. Hadiah: **Amunisi Kejut**.
- **Abandoned Factory – Ruang Pompa B1:** ruang bawah tanah tempat pompa mengalirkan limbah ke arena boss, dimasuki lewat pintu besi di kolong catwalk dekat generator. Pintu terkunci listrik dan membutuhkan sekring dari atas pipa hijau besar. Misi: tutup 3 katup sehingga semburan uap berhenti. Rintangan: kolam limbah beracun dan 3 semburan uap berselang. Dijaga 2 Soldier dasar. Hadiah: **Amunisi Listrik**.
- **Contaminated Zone – Lab Rahasia Proyek-07:** lab tempat SUBJECT-07 diciptakan, dimasuki lewat loker 07 di bawah mezzanine. Loker membutuhkan kartu ID dari papan scaffold paling atas. Misi: ambil serum penawar dari lemari dan unduh data Proyek-07 di terminal. Rintangan: kolam cairan beracun, tetesan racun berkala, dan pagar listrik berkala. Dijaga 2 Zombie Man. Hadiah: **Amunisi CORE**.

Setelah keluar dari Secret Mission, pemain kembali ke titik pintu masuknya di level utama. Sebuah checkpoint wajib diletakkan tepat setelah pintu masuk tersebut agar amunisi khusus yang baru didapat tersimpan aman untuk respawn begitu checkpoint dilewati.

### 8. Outcome

- **Menang:** mengalahkan ketiga boss area secara berurutan hingga **SUBJECT-07** di *Contaminated Zone* kalah dan pemain melewati pintu keluar (`EXIT`). Layar Area Result menampilkan status *"Semua map selesai"*, lalu tombol **LANJUT** membuka layar **Ending (6.11)**.
- **Kalah (kehilangan nyawa & Game Over):** setiap area memberi 3 nyawa. Saat HP habis atau jatuh ke lubang, nyawa berkurang 1 dan Rex kembali ke checkpoint terakhir dengan HP penuh. Jika ketiga nyawa habis (**Game Over**), area diulang dari awal dengan bekal seperti saat pertama masuk area tersebut, nyawa kembali 3, dan timer area kembali ke nol.
- Nyawa (3) dan HP (150) kembali penuh setiap masuk area baru. Tidak ada item penambah nyawa.
- **Aturan respawn di checkpoint:**
  - Posisi Rex kembali ke checkpoint terakhir dengan HP penuh (atau awal area jika belum melewati checkpoint).
  - Isi storage, amunisi, tingkat senjata, dan amunisi khusus kembali ke kondisi saat checkpoint dilewati.
  - Semua musuh di area muncul kembali, dan boss area kembali ke HP penuh di fase 1.
  - Item, peti, dan kit upgrade yang diambil setelah checkpoint kembali ke kondisi saat checkpoint dilewati. Key item Secret Mission mengikuti kondisi checkpoint **(usulan)**.
  - Pickup yang dibuang pemain setelah checkpoint hilang; pickup yang sudah ada sebelum checkpoint tetap ada.
  - **Timer area tidak di-reset saat respawn di checkpoint.**
  - Amunisi khusus aman dari respawn setelah melewati checkpoint di belakang pintu Secret Mission. Jika mati di dalam Secret Mission, nyawa berkurang 1 dan pemain mengulang dari awal ruang Secret Mission. Jika Game Over, area diulang dari awal sehingga amunisi khusus dari area itu hilang dan Secret Mission dapat diulang.
- **Time Record:**
  - Mencatat waktu per area (*split time*) dan waktu total (jumlah split time ketiga area).
  - Timer area mulai berjalan saat pemain bisa mengendalikan Rex setelah transisi masuk area, dan berhenti saat melewati pintu keluar area.
  - Timer berhenti hanya saat Pause, Pengaturan, dan Game Over. Membuka Inventory **tidak** menghentikan timer maupun gameplay.
  - Split time disimpan ke Ranking langsung saat melewati pintu keluar area.
- **Simpan progres:** progres disimpan secara lokal (profil `"PEMAIN"`) saat melewati pintu keluar area, bukan di checkpoint. Memilih Main Menu dari Pause membatalkan kemajuan di area yang sedang berjalan, tetapi map yang sudah terbuka dan Time Record tetap tersimpan.
- **Ranking lokal:** pada Main Menu tersedia menu **RANKING** untuk melihat Top 10 waktu tercepat per map (*Ruined City*, *Abandoned Factory*, *Contaminated Zone*) dan **Total**, tanpa koneksi internet.
  - Split time tiap map selalu dicatat, termasuk saat dimainkan lewat Pilih Map.
  - **Waktu total** hanya sah jika ketiga area dimainkan berurutan mulai dari *Ruined City* sampai *Contaminated Zone* selesai tanpa kembali ke Main Menu (satu permainan utuh).

## B. Tujuh Unsur Elemen Dramatis

### 1. Challenge

- **Musuh dan boss area:** menghadapi *Zombie Man* yang cepat dan memanjat puing rendah, *Soldier dasar* dengan tembakan rentetan 3 peluru dan panggilan bantuan radio, serta 3 boss area tiga fase yang masing-masing memiliki 3 serangan khusus mulai fase 2.
- **Rintangan lingkungan:** duri, lubang, duri jatuh, platform bergerak, aliran listrik, gas/cairan beracun, dan turret menuntut ketepatan lompatan dan waktu gerak.
- **Sumber daya terbatas:** 6 slot storage dan amunisi terbatas memaksa pemain menentukan kapan harus memakai melee atau granat untuk menghemat peluru.
- **Secret Mission:** tantangan opsional mencari key item di jalur tersembunyi dan menyelesaikan misi singkat di ruang berbahaya demi amunisi khusus.
- **Dilema waktu vs persiapan:** menjelajah demi kit upgrade dan amunisi khusus mempermudah pertarungan boss, tetapi menambah catatan waktu.

### 2. Play

- Pemain bebas memilih pendekatan tempur: melee untuk menghemat peluru, rifle 5 arah dari posisi aman, granat untuk kerumunan, atau amunisi khusus pada momen kritis.
- Bebas memilih rute eksplorasi (jalur atas, tangga, ruang rahasia) atau langsung mengejar Time Record tercepat.

### 3. Premise

- Dunia hancur akibat bencana **The Collapse**, yaitu kecelakaan proyek riset **CORE**.
- Energi CORE menyebar dan memutasi manusia menjadi zombie dan makhluk mutan ganas.
- Organisasi bersenjata **The Dominion** menguasai reruntuhan kota, pabrik, dan fasilitas riset untuk memanfaatkan energi CORE, dan Rex berangkat untuk menembus pertahanan mereka.

### 4. Character

- **Rex (Protagonis):** penyintas tangguh bersenjata **rifle** dan serangan melee permanen (HP 150, damage melee +30%, damage diterima −15%).
- **Musuh biasa:** **Zombie Man** dan **Soldier dasar** (pasukan Dominion).
- **Boss area:**
  - **Satpam Mutan** (*Ruined City*): satpam zombie bertubuh besar (118 px) dengan tangan mutan dan pentungan berpaku.
  - **Sang Jagal** (*Abandoned Factory*): zombie tukang jagal bertubuh besar (118 px) dengan celemek berdarah, golok, dan rantai berkait.
  - **SUBJECT-07** (*Contaminated Zone*): subjek percobaan gagal (118 px) bertangan mutan dengan suntikan dan tangki kimia di punggung.

### 5. Story

- Setelah bencana *The Collapse*, energi CORE memicu wabah mutasi di seluruh wilayah, sementara *The Dominion* menduduki instalasi-instalasi penting.
- Rex menembus tiga wilayah utama secara berurutan:
  1. **Ruined City:** melewati jalanan kota malam yang hancur, stasiun Radio Kota, hingga ruang boss mall yang dijaga **Satpam Mutan**.
  2. **Abandoned Factory:** menyusuri pabrik baja terbengkalai yang penuh limbah dan aliran listrik hingga menghadapi **Sang Jagal**.
  3. **Contaminated Zone:** memasuki fasilitas laboratorium terkontaminasi tempat proyek mutasi dijalankan, lalu mengalahkan eksperimen puncak **SUBJECT-07** untuk membuka pintu keluar terakhir.
- Game dimulai langsung dari layar pembuka & menu tanpa cutscene pembuka, dan setelah ketiga area dituntaskan pemain melihat layar **Ending (6.11)** dengan ringkasan waktu penyelesaian.

### 6. World Building

- Dunia post-apocalyptic bergaya 2D pixel art dengan palet master yang seragam (51 warna) dan pencahayaan bersih tanpa bintik dither kasar.
- Tiga wilayah dengan atmosfer kontras: kota malam yang runtuh dan berkabut, pabrik besi berkarat penuh asap dan limbah, serta laboratorium penelitian yang terkontaminasi cairan dan spora beracun.
- Dihidupkan oleh objek lingkungan bergerak: api tong, jendela terbakar, kipas ventilasi berputar, lampu alarm berdenyut, neon korslet, bendera berkibar, gelembung tabung, dan partikel debu/abu/spora.

### 7. Dramatic Arc

- **Awal:** memasuki *Ruined City* yang sepi namun berbahaya, mengenal kontrol, musuh dasar, dan menghadapi **Satpam Mutan** di ruang mall.
- **Peningkatan:** tekanan meningkat di *Abandoned Factory* dengan limbah beracun, listrik, turret, dan pertarungan intens melawan **Sang Jagal**.
- **Puncak:** menembus *Contaminated Zone* yang sarat gas beracun dan menghadapi **SUBJECT-07** beserta serangan kimianya.
- **Akhir:** pintu `EXIT` terbuka, pemain menyelesaikan seluruh area dan melihat catatan waktu total di layar Ending serta Ranking lokal.

## C. Empat Dinamika Gim

### 1. Dinamika Sistem Game

- Pemain menyesuaikan gaya bertarung dengan sisa amunisi, posisi platform, dan jenis musuh: rifle untuk jangkauan jauh dan 5 arah bidik, granat saat musuh berkumpul, serta melee untuk menghemat peluru melawan Zombie Man (1 pukulan melee Rex langsung mengalahkan Zombie Man di Level 1).
- Karena Rex bisa menembak ke 5 arah sementara Soldier hanya menembak lurus horizontal, posisi vertikal (platform tinggi, tangga miring, atau melompat) memberi keuntungan taktis yang besar.
- Amunisi khusus terbatas (60 peluru per Secret Mission), sehingga pemain menentukan kapan memakainya: **Amunisi Kejut** untuk mendorong musuh menjauh atau ke lubang, **Amunisi Listrik** untuk kelompok musuh dan melumpuhkan turret sesaat, serta **Amunisi CORE** untuk menembus barisan musuh sekaligus.
- Soldier terakhir dalam kelompoknya memanggil bantuan lewat radio jika dibiarkan, mendorong pemain memprioritaskan Soldier lebih dulu.
- Boss area tiga fase dengan 3 serangan khusus acak mulai fase 2 menuntut pemain membaca tanda serangan dan memanfaatkan ruang arena secara aktif.
- Nyawa terbatas (3 per area) dan timer yang terus berjalan saat respawn menciptakan ketegangan konstan.

### 2. Economies

- Tidak ada toko atau mata uang.
- Sumber daya dikelola lewat 6 slot storage: menyimpan lebih banyak medkit atau granat berarti ruang lebih sempit untuk cadangan amunisi biasa dan amunisi khusus.
- Peningkatan kekuatan senjata hanya berasal dari **kit upgrade** yang jarang muncul di peti biasa (4%) atau peti persediaan (25%).

### 3. Interaksi dengan Sistem

- Pemain menggunakan **keyboard dan mouse** (atau keyboard saja pada laptop tanpa mouse dengan tombol cadangan **J**).
- Mouse menggerakkan crosshair untuk arah bidik dan arah hadap Rex, klik kiri menembak, klik kanan atau **F** melee, **A/D** bergerak, **W/S** memanjat tangga, **Spasi** lompat dan melewati tutorial, **R** reload, **Q** granat, **C** medkit, **E** interaksi, **G** buang item, **Tab** inventory, **Esc** pause, dan **1/2/3** ganti slot (melee / amunisi biasa / amunisi khusus).
- HUD menampilkan potret & bar HP Rex, nyawa, senjata dan tingkatnya, amunisi (`isi magazine / cadangan`), jumlah medkit dan granat, bar HP boss saat pertarungan boss, penanda tombol `[E]` dan `[W]`/`[S]`, serta timer area.
- Semua tombol permainan dapat diubah di **PENGATURAN**, dan label tutup tombol di HUD/interaksi otomatis mengikuti pemetaan tombol pemain.

### 4. Penyetelan Sistem

Kesulitan meningkat bertahap dari Level 1 sampai Level 3 melalui peningkatan HP dasar musuh, damage sentuhan, rintangan lingkungan, dan kompleksitas pola serangan boss area:

- **Level 1 (Ruined City):** pengenalan gerak, tangga, melee, tembak 5 arah, Zombie Man, Soldier dasar, duri, lubang, duri jatuh, platform bergerak (S5), Secret Mission *Ruang Pemancar Radio Kota*, dan boss **Satpam Mutan**.
- **Level 2 (Abandoned Factory):** musuh lebih kuat, kolam limbah, aliran listrik, turret, platform bergerak lebih banyak, Secret Mission *Ruang Pompa B1*, dan boss **Sang Jagal**.
- **Level 3 (Contaminated Zone):** musuh paling kuat, gas dan cairan beracun, jalur vertikal laboratorium, Secret Mission *Lab Rahasia Proyek-07*, dan boss **SUBJECT-07**.

Rumus nilai awal untuk playtest (`n` = nomor area 1–3):

- Jumlah musuh dasar = `6 + 3n` (9, 12, 15; *Ruined City* ditambah 4 zombie menjadi 13 **(usulan)**)
- HP dasar musuh = `20 + 10n` (30, 40, 50), dikali pengali per jenis musuh di bagian 5.1
- Damage sentuhan = `8 + 3n` (11, 14, 17)
- HP boss area = **480** untuk setiap boss area (Tabel Data 7)

## Player

Single player (1 pemain)

## Technical Specs

| Aspek | Spesifikasi |
| --- | --- |
| Technical Form | 2D graphics (pixel art) |
| View | Side-scrolling 2D (seluruh permainan, termasuk Secret Mission) |
| Platform | PC / Laptop (Windows 64-bit) |
| Engine | Unity 6.6 (`6000.6.3f1`), template Universal 2D (URP 2D) |
| Language | C# |
| Device | PC / Laptop dengan kontrol keyboard dan mouse |
| Resolution and Art Scale | Resolusi dasar **640 × 360** (Pixel Perfect Camera, Crop Frame Windowbox). Saat fullscreen, game mengikuti resolusi layar (minimal 1280 × 720) dengan pembesaran kelipatan bulat dan bilah hitam bila rasio tidak bulat agar area pandang sama. Mode windowed memakai 1280 × 720 **(usulan)**. Tile **32 × 32 px** (`Pixels Per Unit = 32`, Filter Mode Point, Compression None). Ukuran karakter, musuh, dan boss ada di bagian 7.2. |

## Game Play

Lampu neon yang berkedip dan bara api menyinari jalanan malam *Ruined City* saat Rex melangkah maju dengan rifle di tangan. Ia melompat melewati deretan duri dan lubang, lalu memanjat tangga besi dengan penanda tombol `W`. Seorang Zombie Man melesat dari reruntuhan, dan Rex langsung menumbangkannya dengan satu pukulan melee agar peluru tetap hemat. Di atas gedung, dua Soldier Dominion menembakkan rentetan peluru mendatar; Rex mengarahkan crosshair ke serong atas dan membalas sambil bergerak, lalu segera menghabisi Soldier terakhir sebelum panggilan radionya mendatangkan bantuan. Di atap stasiun Radio Kota, sebuah palka bergembok berkilau sebagai petunjuk menuju Secret Mission — memakan waktu tambahan, tetapi menyimpan **Amunisi Kejut** di dalamnya. Di ujung kota, pintu ruang mall menutup di belakang Rex dan **Satpam Mutan** mengayunkan pentungannya. Timer di pojok kanan atas terus berjalan hingga Satpam Mutan tumbang dan Rex melangkah melewati pintu `KELUAR`.

### Game Play Outline

#### Opening the Game Application

Saat *Last Resistance* dibuka, tampil **Layar Pembuka dan Loading (6.14)** satu kali dengan logo bergambar di atas reruntuhan kota matahari terbenam, adegan Rex dikejar zombie, dan bar loading mulus. Setelah siap, pemain menekan tombol apa saja (atau otomatis lanjut) untuk masuk ke **Main Menu (6.2)** berisi **MULAI**, **RANKING**, **PENGATURAN**, dan **KELUAR**. Menekan **MULAI** langsung membuka layar **Pilih Map (6.13)** untuk memilih map yang sudah terbuka atau memulai **PERMAINAN BARU**.

#### Game Options

- **MULAI:** membuka layar **Pilih Map (6.13)** untuk memainkan map yang sudah terbuka atau memulai permainan baru dari *Ruined City*.
- **RANKING:** menampilkan Top 10 waktu tercepat lokal per map (*Ruined City*, *Abandoned Factory*, *Contaminated Zone*) dan **Total**, tanpa koneksi internet.
- **PENGATURAN:** mengatur volume musik & efek suara, tampilan (fullscreen atau windowed), serta pemetaan ulang kontrol keyboard dan mouse. Dapat dibuka dari Main Menu maupun menu Pause (saat dibuka dari Pause, timer berhenti).
- **KELUAR:** menutup game.

#### Story Synopsis

Dunia runtuh setelah proyek riset CORE meledak dalam bencana **The Collapse**. Energi CORE menyebar dan membuat manusia bermutasi menjadi zombie dan makhluk mutan yang buas. Di tengah kekacauan, organisasi bersenjata **The Dominion** mengambil alih reruntuhan kota, pabrik, dan laboratorium riset untuk menguasai energi CORE.

Rex berangkat menembus *Ruined City*, *Abandoned Factory*, dan *Contaminated Zone* untuk menghancurkan pasukan Dominion dan mengalahkan tiga penjaga mutan terkuat mereka: **Satpam Mutan**, **Sang Jagal**, dan **SUBJECT-07**.

*(Cutscene pembuka dan cutscene ending dinonaktifkan pada versi 3 map saat ini; cerita disampaikan lewat atmosfer lingkungan, objek misi rahasia, dan layar Ending setelah seluruh area selesai.)*

#### Modes

Game berjalan dalam satu mode, **Single Player**, dengan sudut pandang side-scrolling 2D:

- **Area utama:** pemain bergerak melewati rintangan, musuh, dan peti menuju ruang boss di ujung area, mengalahkan boss area, lalu keluar lewat pintu area.
- **Secret Mission:** ruangan tersembunyi opsional (960 × 540 px) dengan rintangan rapat dan misi singkat untuk membuka peti amunisi khusus.

#### Game Elements

**Karakter pemain**

- **Rex (Assault):** HP 150, senjata tetap **rifle**, serangan melee permanen (pukulan popor dan tinju, damage +30%), dan damage diterima berkurang 15%.

**Musuh biasa**

- **Zombie Man:** mengejar pemain (3 tile/detik), memanjat rintangan rendah (≤ 2 tile), dan mencakar dari dekat. HP ringan (10 / 13 / 16 di Level 1–3, mati dalam 2 peluru rifle Common atau 1 melee Rex).
- **Soldier dasar:** berpatroli di platformnya, memberi tanda bidik lalu menembakkan rentetan 3 peluru lurus horizontal. Jika menjadi Soldier terakhir dari kelompoknya dan dibiarkan 3 detik, ia memanggil bantuan lewat radio yang masuk dari tepi kanan layar.

**Boss area (3 boss, tinggi 118 px, 3 fase, 3 serangan khusus mulai fase 2)**

- **Satpam Mutan (Level 1 – Ruined City):** satpam zombie bertubuh besar dengan tangan mutan dan pentungan berpaku. Berlari lurus melewati objek di ruang boss mall. Serangan biasa: cakar, terjang, hantam pentungan bergelombang, dan lempar bola. Serangan khusus: **Home Run Batu**, **Cakar Bawah Tanah**, dan **Peluit Anjing**.
- **Sang Jagal (Level 2 – Abandoned Factory):** zombie tukang jagal bercelemek berdarah dengan golok dan rantai berkait. Serangan biasa: dua tebasan golok, terjang, lompat hantam bergelombang batu, lempar kait, bola racun, serta hujan asam dan panggilan zombie di fase 3. Serangan khusus: **Golok Membara**, **Laso Kait**, dan **Seret Golok**.
- **SUBJECT-07 (Level 3 – Contaminated Zone):** subjek eksperimen bertangan mutan dengan suntikan dan tangki kimia. Serangan biasa: tusukan suntikan, hantam tangan mutan bergelombang, terjang, dan semprotan cairan. Serangan khusus: **Lengan Raksasa**, **Bom Kimia**, dan **Tinju Roket**.

**Rintangan lingkungan:** duri, lubang, duri jatuh, platform bergerak, aliran listrik, gas/cairan beracun, dan turret. Jatuh ke lubang atau kolam limbah/cairan beracun langsung menghilangkan 1 nyawa; rintangan lain mengurangi HP. Turret aktif bisa dihancurkan (5.3).

**Senjata dan item**

- **Melee permanen** (tanpa amunisi, jeda 0,4 detik) dan **rifle tetap** (tembakan 5 arah ke crosshair).
- **2 slot ranged:** slot 1 amunisi biasa, slot 2 amunisi khusus dari Secret Mission (60 peluru / 2 magazine rifle).
- **Tingkat senjata:** Common → Uncommon → Rare lewat **kit upgrade**.
- **Storage 6 slot** untuk amunisi biasa (maks. 60/jenis), amunisi khusus, medkit (maks. 3), dan granat (maks. 5). Key item Secret Mission disimpan terpisah.
- **Medkit:** +50 HP dalam 3 detik (diawali jongkok 0,6 detik lalu berjalan pelan dengan bar progres; batal jika terkena serangan).

#### Game Levels

**Level 1: Ruined City (Pusat Kota).** Kota malam yang hancur dengan mobil terbalik, gedung bertingkat, stasiun Radio Kota, bara api, bendera berkibar, dan lampu neon korslet. Pemain mempelajari seluruh dasar gerak, tangga, melee, tembak 5 arah, duri, lubang, duri jatuh, dan platform bergerak (S5) melawan Zombie Man dan Soldier dasar. Secret Mission: **Ruang Pemancar Radio Kota** (Amunisi Kejut). Ditutup dengan pertarungan melawan **Satpam Mutan** di ruang mall untuk membuka pintu keluar.

**Level 2: Abandoned Factory (Kawasan Pabrik).** Pabrik baja berkarat dengan kipas berputar, lampu alarm, platform bergerak, kolam limbah beracun, aliran listrik, dan turret. Secret Mission: **Ruang Pompa B1** (Amunisi Listrik). Ditutup dengan pertarungan melawan **Sang Jagal**.

**Level 3: Contaminated Zone (Lab Terbengkalai).** Fasilitas laboratorium terkontaminasi dengan tabung kaca, gelembung, spora melayang, saluran ventilasi sebagai pijakan, cairan dan gas beracun, serta lift samping di ruang boss. Secret Mission: **Lab Rahasia Proyek-07** (Amunisi CORE). Ditutup dengan pertarungan melawan **SUBJECT-07** untuk membuka pintu `EXIT` terakhir.

Alur inti setiap area: **Explore → Fight → Loot → Manage Storage → Find Secret → Defeat Boss → Exit**.

#### Player’s Controls

| Aksi | Tombol |
| --- | --- |
| Bergerak kiri / kanan | A / D |
| Memanjat tangga naik / turun | W / S (di tangga miring: W di kaki tangga mulai naik, lalu A/D atau W/S) |
| Lompat / Lewati tutorial | Spasi |
| Bidik dan arah hadap (crosshair) | Mouse |
| Tembak (5 arah ke kursor) | Klik kiri mouse (cadangan keyboard: J ke arah hadap; tahan W = atas, S = serong bawah/bawah) |
| Melee | Klik kanan mouse atau F |
| Reload | R |
| Lempar granat (ke arah kursor) | Q |
| Pakai medkit | C |
| Interaksi (peti, pintu, objek misi rahasia, pickup) | E |
| Buang item | G (atau drag keluar panel di inventory) |
| Buka inventory | Tab |
| Pause | Esc |
| Ganti slot | 1 (melee), 2 (amunisi biasa), 3 (amunisi khusus; tekan lagi untuk berganti jenis) |

*Pemetaan tombol dapat diubah pemain di menu PENGATURAN.*

**HUD:** menampilkan potret Rex, bar HP, nyawa, senjata dan tingkatnya, jenis amunisi dan jumlah (`isi magazine / cadangan`), slot medkit dan granat dengan tombolnya, bar HP boss saat melawan boss, penanda `[E]` dan `[W]`/`[S]`, serta timer area (rincian di 6.5).

#### Winning

Pemain menang setelah mengalahkan **SUBJECT-07** di *Contaminated Zone* dan melewati pintu `EXIT`. Layar Area Result menampilkan *"Semua map selesai"*, lalu tombol **LANJUT** membuka layar **Ending (6.11)**. Waktu total masuk ke tab **Total** di Ranking jika ketiga area dimainkan berurutan dari *Ruined City* dalam satu permainan utuh (A.8).

#### Losing

Pemain kehilangan 1 dari 3 nyawa ketika HP habis atau jatuh ke lubang/kolam beracun, lalu kembali ke **checkpoint terakhir** dengan HP penuh. Isi storage, amunisi, tingkat senjata, amunisi khusus, musuh, dan boss kembali ke kondisi saat checkpoint dilewati. Jika ketiga nyawa habis (**Game Over**), area diulang dari awal dengan bekal saat pertama masuk area, nyawa kembali 3, dan timer area kembali ke nol. **Timer tidak di-reset saat respawn di checkpoint**, sehingga setiap kematian mengorbankan catatan waktu.

#### End

Dari layar Ending, pemain dapat melihat **Ranking** atau kembali ke **Main Menu**. Progres map terbuka dan Time Record tersimpan di perangkat secara lokal.

#### Why Is All This Fun?

- **Keputusan strategis terus-menerus:** memilih isi 6 slot storage, kapan memakai amunisi khusus, dan apakah mengambil risiko memburu Secret Mission di tengah timer yang terus berjalan.
- **Aksi run-and-gun responsif:** tembakan 5 arah dengan crosshair, gerak dan kamera halus, tangga yang luwes, serta feedback suara tembakan AK-47 yang tajam.
- **Pertarungan boss yang bervariasi:** 3 boss unik dengan 3 fase dan 9 serangan khusus berbeda yang menuntut pembacaan pola dan refleks.
- **Dorongan bermain ulang:** mengejar rekor waktu terbaik per area dan total di Ranking lokal.

### Key Features

- 2D Action Platformer / Run-and-Gun bergaya pixel art (palet master 51 warna) di dunia post-apocalyptic
- Karakter **Rex** dengan rifle 5 arah (crosshair mouse), melee permanen, granat, dan medkit
- 3 area utama (*Ruined City*, *Abandoned Factory*, *Contaminated Zone*) dengan lingkungan hidup dan rintangan beragam
- 3 boss area unik (*Satpam Mutan*, *Sang Jagal*, *SUBJECT-07*), masing-masing 3 fase dengan 3 serangan khusus mulai fase 2
- Sistem storage 6 slot, tingkat senjata (Common → Uncommon → Rare), dan 3 jenis amunisi khusus
- 3 Secret Mission tersembunyi (*Ruang Pemancar Radio Kota*, *Ruang Pompa B1*, *Lab Rahasia Proyek-07*) dengan key item dan misi kecil
- Layar pembuka & loading beranimasi, UI HUD kit berbahasa Indonesia dengan key rebinding penuh
- Time Record per area dan total, Ranking lokal Top 10, serta progres map tersimpan otomatis di pintu keluar area

## Design Document

Bagian ini merinci cara kerja objek, sistem, kontrol, UI, visual, audio, dan spesifikasi level. Semua angka adalah nilai awal untuk playtest; rincian numerik dicatat di *Docs/Tabel-Data.md*. Bagian yang masih bersifat usulan ditandai **(usulan)** dan yang masih terbuka ditandai **(keputusan terbuka)**.

### 1. Design Guidelines

**Tujuan desain:** Last Resistance adalah game aksi platformer singkat dan intens di bawah tekanan waktu dan sumber daya terbatas. Setiap area menuntut keputusan kecil yang bermakna soal manajemen storage, penggunaan amunisi khusus, dan risiko eksplorasi Secret Mission.

**Batasan kreatif:**

- **Scope terfokus:** 1 karakter playable (*Rex*), 3 map utama, 3 Secret Mission, 2 jenis musuh biasa (*Zombie Man* dan *Soldier dasar*), dan 3 boss area (*Satpam Mutan*, *Sang Jagal*, *SUBJECT-07*). Tanpa open world, multiplayer, crafting kompleks, skill tree, toko/mata uang, atau procedural map.
- **Platform dan kontrol:** PC / Laptop (Unity, C#) dengan keyboard dan mouse; tetap bisa dimainkan dengan keyboard saja di laptop (tombol cadangan `J`).
- **Visual:** 2D pixel art side-scrolling pada resolusi dasar 640 × 360 (1 tile = 32 px), termasuk Secret Mission.
- **Offline, satu profil lokal:** penyimpanan hanya untuk Time Record, Ranking lokal, progres arena di pintu keluar area, dan pengaturan pemain di perangkat.
- **Adil dan mudah dibaca:** setiap serangan boss, kemampuan radio Soldier, dan rintangan berselang didahului tanda visual dan audio yang jelas.

### 2. Game Design Definitions

- **Fokus utama gameplay:** menjelajah dan bertarung melewati musuh serta rintangan, mengelola storage 6 slot, opsional menyelesaikan Secret Mission, mengalahkan boss area, lalu keluar lewat pintu area secepat mungkin.
- **Menang:** mengalahkan **SUBJECT-07** di *Contaminated Zone* dan melewati pintu `EXIT`, diikuti Area Result dan layar Ending (6.11).
- **Kalah (kehilangan nyawa):** HP habis atau jatuh ke lubang/kolam beracun → nyawa berkurang 1 → respawn di checkpoint terakhir dengan kondisi saat checkpoint dilewati.
- **Game Over:** ketiga nyawa habis → area diulang dari awal dengan bekal saat pertama masuk area, nyawa kembali 3, dan timer area kembali ke nol.
- **Transisi antar-level:** setelah boss area kalah, pintu keluar area terbuka. Peti persediaan tersedia di dekat akhir area. Melewati pintu keluar menghentikan timer area, menyimpan split time ke Ranking, menyimpan progres, dan menampilkan layar **Area Result (6.9)**. Masuk area berikutnya memulihkan nyawa menjadi 3 dan HP penuh, sementara storage, amunisi, tingkat senjata, dan amunisi khusus dibawa lanjut (key item tidak dibawa ke area lain).
- **Simpan progres dan Pilih Map:**
  - Disimpan secara lokal di satu profil (`"PEMAIN"`): daftar map terbuka, status Secret Mission tiap map, serta **bekal masuk** setiap map terbuka (isi storage, amunisi magazine, tingkat senjata, dan amunisi khusus).
  - Progres hanya disimpan saat melewati pintu keluar area, bukan di checkpoint.
  - Memilih map lewat **Pilih Map (6.13)** memulai map dengan bekal tersimpan untuk map tersebut. Menyelesaikan ulang map lebih awal memperbarui bekal map sesudahnya **(usulan)**.
  - **PERMAINAN BARU** menghapus progres map setelah konfirmasi, tanpa menghapus Time Record dan Ranking.
- **Masuk area (usulan):** saat pertama masuk area, kabut malam tersibak (0,4 + 1,6 detik) dan kamera melakukan zoom out (2,2 detik) ke pandangan normal sebelum kendali, HUD, dan timer aktif (total ±3,5 detik; Tabel Data 11). Setelah Ulangi Area, kabut cukup menipis singkat (0,7 detik) tanpa zoom out.
- **Transisi ke Secret Mission (usulan):** pintu Secret Mission terkunci sampai pemain membawa key item area itu (kunci palka, sekring, kartu ID). Tekan **E** pertama kali untuk membuka kunci, **E** berikutnya untuk masuk. Tanpa key item muncul pesan terkunci. Keluar dari ruang mengembalikan pemain ke pintu masuk, tepat sebelum checkpoint wajib.
- **Arah gerak dan kamera (usulan):** pemain bebas bergerak ke kiri maupun kanan; checkpoint **bukan batas satu arah** sehingga pemain dapat kembali ke kiri (misalnya mencari key item Secret Mission). Kamera menyusul halus (`CameraFollow`), mengikuti gerak horizontal dan vertikal, membatasi tepi bawah layar 3 tile di bawah lantai pijakan, dan tidak naik/turun berlebihan saat lompat biasa. Visual Rex dikunci ke kisi piksel layar (`PlayerVisual`). Di ruang boss, pintu arena menutup dan kamera dikunci di dalam arena sampai boss kalah.
- **Akhir sesi:** setelah Ending, atau saat memilih Main Menu dari Pause (dengan konfirmasi), pemain kembali ke Main Menu. Kemajuan area yang belum selesai tidak disimpan, tetapi progres map terbuka sebelumnya tetap aman.

### 3. Game Flowchart

Flowchart menggambarkan alur layar, kontrol, dan kondisi akhir permainan.

*\[Sisipkan gambar: Flowchart-Last-Resistance.png\]*

#### 3.1 Menu

- Aplikasi dibuka → **Layar Pembuka dan Loading (6.14)** (hanya sekali saat aplikasi dimulai) → **Main Menu (6.2)**.
- Main Menu: **MULAI**, **RANKING**, **PENGATURAN**, **KELUAR**.
- **MULAI** → **Pilih Map (6.13)** → memilih map terbuka atau **PERMAINAN BARU** (langsung masuk *Ruined City* tanpa cutscene pembuka).
- **RANKING** dan **PENGATURAN** kembali ke Main Menu. **KELUAR** menutup aplikasi.

#### 3.2 Synopsis

- Cutscene pembuka dinonaktifkan pada versi saat ini. Memulai permainan baru atau memilih *Ruined City* langsung menjalankan transisi masuk area *Ruined City* (2. Game Design Definitions).

#### 3.3 Game Play

- Tiga area dimainkan berurutan: *Ruined City* → *Abandoned Factory* → *Contaminated Zone*. Map yang sudah terbuka juga bisa dipilih langsung lewat **Pilih Map (6.13)**.
- Alur per area: Explore → Fight → Loot → Manage Storage → (opsional) Secret Mission → peti persediaan → ruang boss → kalahkan boss area → pintu keluar (simpan progres) → **Area Result (6.9)** → area berikutnya (atau **Ending (6.11)** setelah *Contaminated Zone*).
- **Pause (Esc)** menghentikan gameplay dan timer; **Inventory (Tab)** tidak menghentikan gameplay maupun timer.

#### 3.4 Player Control

- Pemain mengendalikan Rex dengan keyboard dan mouse (6.1). Setiap aksi langsung memengaruhi properti Rex (4.2) dan memberi feedback visual/audio.

#### 3.5 Game Over (Winning and Losing)

- **Losing:** HP habis atau jatuh ke lubang → nyawa − 1 → jika nyawa > 0, respawn di checkpoint terakhir; jika nyawa = 0, layar **Game Over (6.10)** → Ulangi Area (reset area & timer ke nol) atau Main Menu.
- **Winning:** **SUBJECT-07** kalah → pintu `EXIT` terbuka → melewati pintu keluar → **Area Result** (*"Semua map selesai"*) → **Ending (6.11)** → waktu total masuk Ranking jika sah → Main Menu atau Lihat Ranking.

### 4. Player Definition

Pemain mengendalikan **Rex**, dengan kontrol, properti, senjata, dan aksi sebagai berikut.

#### 4.1 Player Definitions

**Health**

- HP awal Rex: **150** (damage diterima −15%).
- 3 nyawa per area; HP habis atau jatuh ke lubang/kolam beracun mengurangi 1 nyawa.
- HP penuh kembali saat respawn dan saat masuk area baru. Medkit memulihkan 50 HP.

**Weapons**

Rex memakai sprite buatan tim (ronde 2, frame 96 × 96, tinggi 64 px), lengkap dengan pose diam, lari, lompat, jatuh, panjat, reload, serta bidik dan tembak 5 arah.

- **Senjata awal:** **rifle** tetap sejak awal *Ruined City* dengan 1 magazine penuh (30 peluru) dan 1 magazine cadangan (30 peluru) di storage. Tidak dapat diganti, ditukar, atau dibuang.
- **Melee:** 1 serangan permanen (pukulan popor dan tinju), tanpa amunisi, jeda 0,4 detik, damage dasar 12 → **16** setelah modifier Rex (+30%).
- **Rifle Rex:** menembak otomatis selama klik kiri ditahan (damage 8, jeda 0,12 detik, magazine 30, reload 3 detik, jangkauan 16 tile pada tingkat Common; Tabel Data 3), mengikuti **5 arah bidik** ke posisi crosshair (A.4).
- **Slot ranged:** slot 1 untuk amunisi biasa, slot 2 untuk amunisi khusus. Isi magazine keduanya dicatat terpisah **(usulan)**.
- **Tingkat senjata:** Common → Uncommon → Rare lewat **kit upgrade** (4.3). Pengali damage, magazine, jeda tembak, dan jangkauan berlaku untuk amunisi biasa maupun khusus (Tabel Data 3).
- **Amunisi khusus:** 1 jenis per Secret Mission, masing-masing berisi **60 peluru (2 magazine rifle)** (Tabel Data 4). Efek per jenis pada rifle Rex **(usulan)**:
  - **Amunisi Kejut (*Ruang Pemancar Radio Kota*):** mendorong musuh biasa 1 tile dan menghentikan serangannya 0,6 detik (paling sering sekali per 0,6 detik untuk musuh yang sama). Musuh yang terdorong ke lubang langsung kalah.
  - **Amunisi Listrik (*Ruang Pompa B1*):** memercikkan petir ke maksimal 2 musuh lain dalam radius 3 tile (15 damage, paling sering sekali per 0,6 detik). Turret yang terkena mati 3 detik.
  - **Amunisi CORE (*Lab Rahasia Proyek-07*):** peluru menembus semua musuh biasa dalam satu garis hingga batas jangkauan. Boss menghentikan peluru ini.
  - Boss tidak terdorong atau terhenti oleh efek amunisi khusus, tetapi tetap menerima damage.
- **Granat:** dilempar melengkung ke arah kursor (maks. 8 tile) dengan damage area 50 dalam radius 2 tile (Tabel Data 4).

**Actions**

| Aksi | Keterangan |
| --- | --- |
| Bergerak | Kiri dan kanan (A/D) dengan percepatan dan pengereman singkat di darat dan udara (0,08 / 0,06 / 0,12 detik) agar gerak halus **(usulan)**; kecepatan penuh 5,5 tile/detik. Rex selalu menghadap sisi crosshair (A.4); setelah tembakan keyboard `J`, menghadap arah gerak |
| Lompat | Tinggi lompat mengikuti lama tombol Spasi ditahan (1–3 tile), dengan coyote time dan jump buffer ±0,1 detik. Rex bisa menembak sambil melompat |
| Memanjat tangga | Di depan tangga lurus, **W** naik dan **S** turun (dari atas tangga juga bisa turun); kecepatan 3 tile/detik. Platform satu arah di jalur tangga dilewati. Spasi melompat dari tangga. Selama memanjat Rex tidak bisa menembak, melee, lempar granat, atau memakai medkit, dan terlepas jika terkena serangan **(usulan)**. Badan bergeser halus ke tengah tangga, **A/D** saat sejajar pijakan samping melangkah keluar ke pijakan tengah, dan di tangga palka Level 1 menekan **W** di ujung atas langsung keluar **(usulan)**. **Tangga miring (usulan):** **W** di kaki tangga membuat Rex naik anak tangga demi anak tangga; di atas tangga bisa berjalan dengan **A/D** maupun **W/S**, tetap bisa menembak dan melompat, serta tidak meluncur saat diam. Dari lantai atas, berjalan ke arah tangga atau menekan **S** langsung menuruni tangga. Tanpa **W**, pemain lewat bebas di depan kaki tangga. Tangga miring tidak memiliki collider padat sehingga peluru dan pandangan musuh tidak terhalang |
| Melee | Klik kanan atau F. Tanpa amunisi, jeda 0,4 detik, damage 16 |
| Tembak | Klik kiri (atau J). 5 arah ke crosshair: atas, serong atas, depan, serong bawah, bawah (bawah hanya di udara) |
| Reload | Manual dengan R atau otomatis saat magazine habis (3 detik). Batal jika ganti slot atau terkena serangan |
| Ganti slot | 1 melee, 2 amunisi biasa, 3 amunisi khusus (tekan lagi untuk berganti jenis amunisi khusus) |
| Lempar granat | Q, melengkung ke arah kursor, damage area 50 |
| Pakai medkit | C, +50 HP dalam 3 detik. Diawali jongkok 0,6 detik tanpa bergerak, lalu berjalan pelan (2,75 tile/detik) tanpa bisa menyerang dengan bar progres **(usulan)**. Batal jika terkena serangan dan medkit tidak terpakai |
| Interaksi | E: membuka peti, mengambil pickup, membuka/masuk pintu Secret Mission, dan mengaktifkan objek misi di dalam Secret Mission (genset, meja siaran, katup, lemari serum, terminal) |
| Buang item | G atau drag keluar panel inventory. Item jatuh sebagai pickup |

#### 4.2 Player Properties

| Properti | Nilai awal | Berubah karena | Feedback |
| --- | --- | --- | --- |
| HP | 150 | Berkurang saat terkena serangan atau trap; bertambah dengan medkit | Bar HP di HUD berubah; label `KRITIS!` saat menipis; Rex berkedip dan terdorong saat kena serangan |
| Nyawa | 3 per area | Berkurang saat HP habis atau jatuh ke lubang/kolam beracun | Ikon nyawa di HUD berkurang (hati kosong), lalu respawn di checkpoint |
| Kebal setelah kena serangan | 1 detik | Aktif setiap terkena serangan (kecuali gas beracun) | Sprite Rex berkedip tiap 0,1 detik |
| Amunisi magazine | 30 (Common) | Berkurang saat menembak, terisi saat reload | Angka kiri pada format `"30 / 30"` di HUD; ganti ke `[R] ISI ULANG` saat kosong |
| Amunisi cadangan | Maks. 60 per jenis | Berkurang saat reload, bertambah saat mengambil pickup amunisi | Angka kanan pada format `"30 / 30"` di HUD |
| Storage | 6 slot | Mengambil, memakai, atau membuang item | Isi grid di Inventory; notifikasi `"STORAGE PENUH"` atau `"[NAMA ITEM] PENUH"` |
| Tingkat senjata | Common | Naik 1 tingkat saat mengambil kit upgrade (sampai Rare) | Warna/label tingkat pada panel senjata HUD dan notifikasi `"SENJATA NAIK KE [TINGKAT]"` **(usulan)** |
| Slot amunisi | Slot 1 biasa, slot 2 kosong | Slot 2 terisi saat mendapat amunisi khusus, kosong lagi saat habis | Ikon dan nama amunisi aktif di HUD |
| Status reload | 3 detik | Menekan R atau magazine habis | Bar progres reload di dekat karakter **(usulan)** |
| Status medkit | 3 detik | Menekan C | Bar progres di atas karakter; hilang jika batal **(usulan)** |
| Modifier Rex | Melee +30%, damage diterima −15% | Tetap | — |

#### 4.3 Player Rewards (power-ups dan pick-ups)

Tidak ada power-up sementara dan tidak ada item penambah nyawa. Semua hadiah berupa pickup:

| Pickup | Efek | Cara pakai | Sumber |
| --- | --- | --- | --- |
| Medkit | Memulihkan 50 HP | Tekan C (3 detik) | Peti biasa, drop Soldier, peti persediaan |
| Amunisi rifle | Menambah cadangan amunisi (1 magazine sesuai tingkat senjata) | Otomatis masuk storage | Peti biasa, drop Soldier, peti persediaan |
| Granat | Serangan area (50 damage) | Tekan Q | Peti biasa, drop Soldier |
| Kit upgrade | Menaikkan tingkat senjata 1 tingkat (Common → Uncommon → Rare) | Langsung aktif saat diambil, tidak memakai slot storage **(usulan)** | Peti biasa (4%) dan peti persediaan (25%) |
| Amunisi khusus | 60 peluru (2 magazine rifle) dengan efek khusus (4.1) | Masuk storage & slot 2 (tombol 3) | Peti Secret Mission saja |
| Key item Secret Mission (kunci palka, sekring, kartu ID) | Membuka pintu Secret Mission di area yang sama | Disimpan di luar 6 slot storage; dipakai otomatis saat menekan E di pintu rahasia **(usulan)** | Jalur atas / cabang di level terkait |
| Checkpoint | Menyimpan posisi dan kondisi storage, amunisi, tingkat senjata, serta amunisi khusus | Otomatis saat dilewati | Titik segmen level, tepat setelah pintu Secret Mission, dan sebelum ruang boss |

**Aturan peti dan drop (usulan, nilai awal untuk playtest):**

- **Peti biasa:** dibuka dengan **E**, berisi 1 item acak (amunisi 60%, medkit 20%, granat 20%), atau **kit upgrade** dengan peluang **4%** (jika senjata sudah Rare, diganti amunisi). Jenis isi peti diundi sekali saat pertama masuk area agar Game Over tidak dipakai untuk mengundi ulang isi peti; saat respawn, peti yang dibuka setelah checkpoint tertutup kembali dengan isi yang sama.
- **Drop musuh:** hanya **Soldier dasar** yang menjatuhkan item (peluang **30%**, maks. 1 item: amunisi 60%, granat 20%, medkit 20%; tidak menjatuhkan kit upgrade). **Zombie Man** dan **Soldier bantuan** tidak menjatuhkan item.
- **Peti persediaan:** diletakkan menjelang akhir area / ruang boss, berisi pasti 1 medkit + 2 amunisi, ditambah peluang **25%** kit upgrade.
- **Peti Secret Mission:** terkunci sampai misi kecil ruang rahasia selesai, lalu memberi 60 peluru amunisi khusus area tersebut.
- Jika item tidak muat di storage, item tetap tergeletak atau tetap di dalam peti.

### 5. Musuh, Boss, dan Rintangan

Rincian angka kecepatan, damage, jangkauan, dan durasi dicatat di *Docs/Tabel-Data.md*.

#### 5.1 Musuh

- HP musuh = HP dasar area (C.4) × pengali jenis musuh.
- Serangan dan sentuhan tubuh musuh memberi damage sebesar damage sentuhan area (C.4).
- Musuh di Secret Mission memakai angka area utamanya. Musuh yang jatuh ke lubang langsung kalah.
- Pada versi build saat ini digunakan **2 jenis musuh biasa** (sprite ronde 2 buatan tim):

| Musuh | Muncul di | Pengali HP | HP L1 / L2 / L3 | Perilaku | Kemampuan tersembunyi | Tanda |
| --- | --- | --- | --- | --- | --- | --- |
| **Zombie Man** | Semua area | ×0,32 | 10 / 13 / 16 | Mengejar pemain (3 tile/detik, animasi jalan mengikuti laju) dan mencakar dari dekat. Memanjat atau melompati rintangan rendah (≤ 2 tile) | — | — |
| **Soldier dasar** | Semua area | ×1 | 30 / 40 / 50 | Patroli di platform sendiri, berhenti dan menembakkan rentetan 3 peluru lurus horizontal saat pemain terlihat. Tidak turun ke platform lain | Soldier terakhir dalam kelompoknya memanggil bantuan lewat radio | Memegang radio + bunyi 2 bip & seruan radio |

**Rincian cara kerja Soldier (usulan, angka di Tabel Data 6):**

- **Patroli:** bolak-balik 2 tile di sekitar titik awal, berhenti 1 detik di ujung, dan berbalik di tepi platform atau dinding.
- **Menembak:** mengangkat senapan dengan kilau merah di laras dan bunyi kokang (0,4 detik), lalu menembakkan rentetan 3 peluru horizontal (sudut 0°, jangkauan 14 tile). Peluru tertahan dinding dan rintangan padat. Jika pemain hilang dari pandangan selama 1,5 detik, Soldier kembali berpatroli.
- **Memanggil bantuan:** terpicu jika Soldier menjadi yang terakhir tersisa dari kelompok minimal 2 Soldier dan tidak kalah dalam 3 detik (Soldier yang sejak awal sendirian tidak memanggil bantuan). Setelah 1,5 detik memegang radio, bantuan berjumlah 5 Soldier (*Ruined City*), 6 (*Abandoned Factory*), atau 7 (*Contaminated Zone*) masuk bertahap (maks. 3 bersamaan di layar) dari **1 tile di luar tepi kanan layar** pada pijakan setinggi pemain **(usulan)**. Seruan radio dan bantuan batal jika Soldier kalah sebelum radio selesai. Setiap kelompok hanya bisa memanggil bantuan sekali; Soldier bantuan tidak bisa memanggil bantuan lagi, tidak menjatuhkan item, dan mayatnya memudar setelah 2 detik.

*(Varian musuh rancangan lama — Zombie Woman, Wild Zombie, Soldier cepat, dan Soldier granat — disimpan datanya di proyek namun tidak digunakan pada versi 3 map saat ini.)*

#### 5.2 Boss

Setiap area utama ditutup dengan pertarungan melawan **1 boss area** bertinggi **118 px** (palet master 51 warna) di ruang boss tertutup.

**Aturan umum semua boss area:**

- **HP:** **480** (Tabel Data 7).
- **Tiga fase:** berpindah fase pada **67%** dan **33% HP** **(usulan)**, ditandai animasi singkat (1 detik, boss kebal selama transisi). Di fase 3 (*Rage Mode*), semua damage boss dikali **×1,2**, ancang-ancang lebih cepat (0,45 detik), dan jeda antar serangan makin singkat (0,6 detik).
- **Tanda serangan:** setiap serangan didahului ancang-ancang visual dan audio yang jelas (0,65 / 0,6 / 0,45 detik di fase 1 / 2 / 3).
- **Serangan khusus (mulai fase 2):** setiap boss memiliki **3 serangan khusus** (peluang 65% tiap giliran menyerang mulai fase 2 **(usulan)**). Boss tidak pernah mengeluarkan dua serangan khusus berturut-turut dan tidak mengulang serangan khusus yang sama selama masih ada pilihan lain.
- **Charge dan titik lemah:** saat Charge menabrak dinding arena, boss terdiam/pusing selama **2 detik** dan menerima **×1,5 damage** pada titik lemah.
- **Tahan dorongan:** boss tidak terdorong oleh Amunisi Kejut, tidak terhenti serangan biasa, dan menghentikan peluru tembus Amunisi CORE.
- **Panggilan boss:** musuh atau makhluk yang dipanggil boss tidak menjatuhkan item.
- **Setelah boss kalah:** musik boss berhenti, musik area berlanjut, dan pintu keluar area terbuka.

**Daftar boss area dan serangannya:**

1. **Satpam Mutan (*Level 1 – Ruined City*, ruang boss mall):**
   - Berjalan dan berlari lurus melewati objek di lantai ruang boss mall (kolam air mancur, alas patung, atap kios) seolah tanpa halangan, sedangkan bagi Rex objek tersebut tetap menjadi pijakan/penghalang. Tiup peluit menjadi animasi pembuka dan pindah fase.
   - *Serangan biasa:* cakar, terjang (Charge), hantam tanah dengan pentungan yang mengirim gelombang, dan lempar bola dengan ayunan pentungan.
   - *3 serangan khusus (mulai fase 2):*
     - **Home Run Batu:** mencungkil batu dari lantai, melemparnya ke atas, lalu memukulnya dengan pentungan ke arah Rex; batu pecah saat menyentuh lantai/benda padat dan pecahannya juga melukai.
     - **Cakar Bawah Tanah:** menghunjamkan cakar ke lantai (melukai Rex di dekatnya), mengirim gundukan tanah yang mengejar Rex, lalu lantai retak sesaat sebelum cakar raksasa muncul.
     - **Peluit Anjing:** meniup peluit untuk memanggil anjing penjaga dari tepi layar di belakang boss yang berlari dan menerkam (bisa dilompati; bagian dari serangan, bukan musuh ber-HP).
2. **Sang Jagal (*Level 2 – Abandoned Factory*, arena pabrik):**
   - Memutar rantai di atas kepala sebagai animasi pembuka dan pindah fase.
   - *Serangan biasa:* dua tebasan golok (dari atas lalu menyamping), terjang, lompat hantam bergelombang batu, lempar kait jarak dekat (3 tile), bola racun dengan ayunan golok, serta hujan asam dan panggilan zombie di fase 3.
   - *3 serangan khusus (mulai fase 2):*
     - **Golok Membara:** mengasah golok sampai menyala, lalu menebas, menghantam lantai, dan mengirim gelombang api yang bisa dilompati.
     - **Laso Kait:** melempar kait jauh hingga menancap di lantai lalu menariknya menyapu lantai; Rex yang terkena terseret ke depan boss (tarikan bisa dilompati).
     - **Seret Golok:** berlari menyeret golok ke posisi awal Rex, menebas ke atas, lalu mengirim gelombang tanah.
3. **SUBJECT-07 (*Level 3 – Contaminated Zone*, ruang boss lab):**
   - Menyuntik diri sebagai animasi pembuka dan pindah fase.
   - *Serangan biasa:* tusukan suntikan, hantam tanah dengan tangan mutan bergelombang, terjang, dan semprotan cairan dari suntikan.
   - *3 serangan khusus (mulai fase 2):*
     - **Lengan Raksasa:** menyuntik lengan hingga membengkak, lalu menghantam lantai dan mengirim gelombang.
     - **Bom Kimia:** melempar labu melengkung ke posisi Rex yang meledak dan meninggalkan genangan beracun (4 HP tiap 0,5 detik selama 3 detik).
     - **Tinju Roket:** menyalakan tangki punggung lalu melesat cepat ke posisi Rex saat tangki menyala; Rex di dua lift samping juga bisa terkena, sementara platform gantung atas aman.

#### 5.3 Rintangan Lingkungan

Sebagian rintangan aktif terus dan sebagian berselang dengan tanda peringatan sebelum aktif. Saat pemain respawn, semua rintangan kembali ke kondisi awal.

| Rintangan | Cara aktif | Efek | Bisa dihancurkan? |
| --- | --- | --- | --- |
| Duri | Aktif terus (duri di atas platform satu arah tidak melukai dari bawah) | Mengurangi HP dan mendorong pemain | Tidak |
| Lubang & kolam limbah/cairan beracun | Aktif terus | Pemain kehilangan 1 nyawa; musuh yang jatuh langsung kalah | Tidak |
| Duri jatuh **(usulan)** | Lempeng duri tergantung; dipicu saat pemain mendekat, didahului debu/kerikil (acak 0,2–1,2 detik), lalu jatuh cepat sekali dan hancur | 1,5 × damage sentuhan area | Tidak |
| Aliran listrik | Aktif terus (kabel putus, genangan bersetrum) atau berselang (percikan 0,5 detik → aktif 2 detik → mati 2 detik) | Mengurangi HP dan mendorong pemain | Tidak |
| Gas beracun & semburan uap/tetesan racun | Kabut diam (aktif terus) atau semburan berselang (desis 0,5 detik → aktif 2 detik → mati 3 detik) | 4 HP tiap 0,5 detik tanpa dorongan dan tanpa kebal 1 detik | Tidak |
| Turret | Aktif saat pemain dalam 10 tile dan terlihat; lampu merah 0,5 detik lalu rentetan 3 peluru horizontal | Mengurangi HP per peluru | Ya (tembakan, melee, granat); Amunisi Listrik mematikannya 3 detik |
| Platform bergerak | Bergerak bolak-balik 2 tile/detik, berhenti 1 detik di ujung | Tidak melukai; pemain terbawa di atasnya | Tidak |

*Catatan puzzle:* Puzzle map lama (tuas barikade, gerbang berkunci mall, panel fuse, dan katup gas jalur utama) dihapus dari Level 1–3 karena tidak sesuai dengan map revisi 5. Syarat membuka pintu keluar area digantikan oleh kemenangan melawan **boss area** (5.2), sementara mekanik interaksi misi singkat digunakan di dalam ketiga **Secret Mission** (A.7).

#### 5.4 NPC Penyintas (dinonaktifkan sementara)

NPC penyintas dihapus dari Level 1–3 pada versi saat ini sampai sprite NPC baru dari tim siap. Rancangan mekanik penyelamatan NPC dan angkanya disimpan di *Docs/Tabel-Data.md* bagian 12 untuk pengembangan lanjutan.

### 6. User Interface (UI)

#### 6.1 Kontrol Pemain

Tangan kiri memegang keyboard untuk gerak dan aksi, tangan kanan memegang mouse untuk mengarahkan crosshair, menembak, dan melee.

| Aksi | Tombol |
| --- | --- |
| Bergerak kiri / kanan | A / D |
| Memanjat tangga naik / turun | W / S (di tangga miring: W di kaki tangga mulai naik; lalu A/D atau W/S) |
| Lompat / Lewati tutorial | Spasi |
| Bidik dan arah hadap (crosshair) | Mouse |
| Tembak (5 arah ke kursor) | Klik kiri mouse (cadangan: J ke arah hadap; tahan W = atas, S = serong bawah/bawah) |
| Melee | Klik kanan mouse atau F |
| Reload | R |
| Lempar granat (ke arah kursor) | Q |
| Pakai medkit | C |
| Interaksi | E |
| Buang item | G (atau drag keluar panel di inventory) |
| Ganti slot | 1 (melee), 2 (amunisi biasa), 3 (amunisi khusus; tekan lagi untuk berganti jenis) |
| Inventory | Tab |
| Pause | Esc |

**Uji tata letak tanpa mouse:** pada laptop tanpa mouse, game tetap dapat dimainkan penuh dengan keyboard (`J` menembak ke arah hadap, `W`/`S` membidik atas/bawah, `F` melee, `Q` granat ke arah hadap **(usulan)**, `C` medkit, `W`/`S` memanjat tangga dengan penanda tombol di dekat tangga). Semua tombol dapat diubah di **PENGATURAN**.

#### 6.2 Main Menu

- Latar map *Ruined City* dengan api jendela dan bara yang bergerak, serta logo bergambar **LAST RESISTANCE** (sama dengan layar pembuka).
- Tombol berbahasa Indonesia **(usulan)**: **MULAI**, **RANKING**, **PENGATURAN**, dan **KELUAR**.
- Navigasi memakai mouse atau **W/S** + **Enter**, dengan petunjuk tombol di kiri bawah (`W S PILIH`).
- **MULAI** langsung membuka layar **Pilih Map (6.13)**.

#### 6.3 Input Username (dihapus)

Dihapus pada versi saat ini. Progres dan Time Record memakai satu profil lokal **(usulan: `"PEMAIN"`)**.

#### 6.4 Pilih Karakter (dihapus)

Dihapus pada versi saat ini. Karakter yang dimainkan adalah **Rex**.

#### 6.5 HUD (selama gameplay)

Seluruh panel HUD mengikuti desain HUD kit ungu gelap tim **(usulan)**:

- **Kiri atas:** potret Rex, nama, bar HP merah (muncul tulisan `KRITIS!` saat HP menipis di bawah 30%), dan 3 ikon nyawa (nyawa hilang menjadi hati kosong).
- **Kanan atas:** timer area dan petunjuk `[ESC] JEDA`.
- **Kiri bawah:** panel senjata, tingkatnya, jenis amunisi aktif, dan jumlah `"isi magazine / cadangan"`. Saat magazine kosong, batang peluru berganti petunjuk `[R] ISI ULANG`.
- **Kanan bawah:** slot medkit dan granat beserta jumlah dan huruf tombolnya.
- **Atas tengah:** bar HP merah dan nama boss area, hanya muncul saat pertarungan boss berlangsung.
- **Di sekitar karakter:** bar progres reload dan medkit **(usulan)**.
- **Penanda interaksi:** tutup tombol bergambar `[E]` di atas peti, pickup, pintu Secret Mission, dan objek misi rahasia (huruf otomatis mengikuti pengaturan tombol pemain).
- **Penanda tangga (usulan):** tutup tombol `[W]` muncul saat Rex berdiri di kaki tangga (lurus maupun miring), dan `[S]` di ujung atasnya; hilang selama memanjat.
- **Tutorial awal (Ruined City):** kotak tutorial 5 halaman di bawah tengah layar (di antara panel senjata dan slot item agar tidak saling menutupi), berganti otomatis tiap 4 detik **(usulan)**: *Bergerak*, *Menembak*, *Bertarung*, *Lainnya*, dan *Tujuan*. Tombol yang tertulis mengikuti pengaturan pemain. Menekan **Spasi** melewati seluruh tutorial (tanpa membuat Rex melompat). Tampil satu kali per sesi aplikasi dijalankan; gameplay dan timer tetap berjalan **(usulan)**.
- **Petunjuk Soldier bantuan:** teks `"Kalahkan Soldier sebelum bantuan datang!"` muncul sekali saat Soldier pertama kali memakai radio di *Ruined City*.
- **Notifikasi singkat di tengah layar:** `"STORAGE PENUH"`, `"[NAMA ITEM] PENUH"` **(usulan)**, `"SENJATA NAIK KE [TINGKAT]"` **(usulan)**, `"PINTU TERKUNCI"` **(usulan)**, dan `"CHECKPOINT"`.
- Nama tombol panjang dipendekkan di ruang sempit (misalnya `SHIFT KIRI` → `SHIFT`, klik tengah → `M3`), sementara nama lengkap tetap tampil di Pengaturan.

#### 6.6 Inventory (Tab)

- Panel tiga kolom **(usulan)** yang menutupi sebagian layar: **SENJATA** (melee permanen, rifle + tingkat, slot 1 & slot 2), **STORAGE** (grid 6 slot, 2 × 3), dan **KEY ITEM** (di sebelah kanan storage, tidak memakai slot).
- Di bawah panel terdapat kotak keterangan item terpilih (nama, jumlah, cara pakai/buang) serta petunjuk tombol buang (`G`), medkit (`C`), dan tutup (`Tab`).
- Game dan timer **tetap berjalan** saat Inventory terbuka; klik kiri dipakai memilih/menyeret item (tidak menembak), sementara keyboard tetap bisa menggerakkan Rex **(usulan)**. Senjata tidak bisa dibuang.

#### 6.7 Pause (Esc)

- Layar diredupkan dan timer berhenti.
- Menampilkan judul **PAUSE**, nama area, dan waktu area saat ini; tombol terpilih bergaris jingga; petunjuk tombol berada di dalam kotak Pause.
- Tombol: **LANJUTKAN**, **PENGATURAN**, dan **MAIN MENU**.
- Memilih **MAIN MENU** menampilkan kotak konfirmasi berjudul **"KE MAIN MENU?"** (*"Kemajuan di area ini akan hilang. Arena yang sudah terbuka tetap tersimpan. Lanjut?"*) dengan tombol **YA, KELUAR** dan **BATAL** (pilihan awal selalu **BATAL**).

#### 6.8 Settings (PENGATURAN)

- Dapat dibuka dari Main Menu maupun menu Pause.
- Berjudul **PENGATURAN** dengan tiga tab yang berpindah langsung memakai **A/D** atau mouse **(usulan)**:
  - **AUDIO:** volume musik dan volume efek suara (dengan keterangan satu baris).
  - **TAMPILAN:** mode layar fullscreen atau windowed (resolusi mengikuti layar laptop).
  - **KONTROL:** pemetaan ulang tombol keyboard dan mouse dibagi dua kolom (*GERAK DAN ITEM* serta *SENJATA*), ditambah tombol kembalikan default **(usulan)**.
- Pengaturan disimpan secara lokal di perangkat agar tetap bertahan setelah game ditutup.

#### 6.9 Area Result

- Muncul setiap kali Rex melewati pintu keluar area (progres dan split time sudah tersimpan saat layar ini tampil).
- Menampilkan judul **"AREA n SELESAI"**, nama area, baris berikon (waktu area, total sementara jika mulai dari *Ruined City*, status Secret Mission, jumlah Game Over), serta kotak **"Berikutnya"** berisi gambar kecil dan nama map berikutnya.
- Pada area terakhir (*Contaminated Zone*), menampilkan status **"Semua map selesai"** dan tombol **LANJUT** mengarah ke layar **Ending (6.11)**.
- Tombol **LANJUT** dapat diklik dengan mouse atau **Enter**.

#### 6.10 Game Over

- Muncul saat ketiga nyawa habis, menampilkan **"GAME OVER"** dan nama area. Timer berhenti dan di-reset ke nol saat mengulang.
- Tombol: **ULANGI AREA** (mengulang dari awal area dengan bekal awal masuk) dan **MAIN MENU**.

#### 6.11 Ending

- Muncul setelah menamatkan *Contaminated Zone*. Menampilkan waktu total dan waktu tiap area.
- Jika permainan tidak dimulai dari *Ruined City* secara berurutan, waktu total ditulis `"--:--.--"` dengan keterangan `"Waktu total hanya dihitung bila mulai dari Ruined City."` **(usulan)**.
- Tombol: **LIHAT RANKING** dan **MAIN MENU**.

#### 6.12 Ranking

- Menampilkan tab: **Ruined City**, **Abandoned Factory**, **Contaminated Zone**, dan **Total** (berpindah tab dengan **A/D** atau klik; **Esc** kembali ke Main Menu).
- Setiap tab menampilkan Top 10 lokal dengan medali untuk peringkat 1–3, nama profil, dan waktu terbaik (baris kosong `"---"`). Tab aktif disorot jingga, map yang belum terbuka bertanda gembok.
- Tab **Total** hanya mencatat permainan utuh berurutan dari *Ruined City* sampai *Contaminated Zone*.

#### 6.13 Pilih Map (Pilih Arena)

- Muncul langsung setelah menekan **MULAI** dari Main Menu. Judul menampilkan jumlah map terbuka (misalnya `"1 DARI 3 MAP TERBUKA"`).
- Menampilkan **3 kartu map** selebar layar dengan gambar cuplikan besar (bus kota *RUINED CITY*, forklift *FACTORY*, tabung lab *CONTAMINATED*), nomor (`MAP 01`–`03`), nama pendek, dan status (`SELESAI` + waktu terbaik, `BARU – belum dimainkan`, atau gembok `Selesaikan map sebelumnya`).
- Panel rincian di bawah menampilkan subjudul, nama map, **tingkat kesulitan** (1–3 tengkorak, **usulan**), **rekor** waktu terbaik, status **ruang rahasia** (ditemukan / belum, **usulan**), serta tombol **MULAI**. Navigasi dengan **A/D** dan **Enter** atau klik mouse.
- Tombol **PERMAINAN BARU** (`N`) memunculkan konfirmasi (*"Progres akan dihapus. Time Record tetap tersimpan. Lanjut?"*) dengan tombol **YA, HAPUS** dan **BATAL** (pilihan awal **BATAL**), lalu langsung memulai *Ruined City*.
- Tombol **KEMBALI** (`Esc`) ke Main Menu.

#### 6.14 Layar Pembuka dan Loading

- Tampil satu kali saat game dibuka, sebelum Main Menu (tidak muncul lagi saat kembali ke Main Menu).
- Menampilkan logo bergambar **LAST RESISTANCE** (huruf tebal retak berlubang peluru; `"LAST"` jingga, `"RESISTANCE"` putih; jatuh bergantian dengan getaran kecil dan kilau berkala **(usulan)**) di atas reruntuhan *Ruined City* saat matahari terbenam dengan bara api melayang.
- **Adegan loading (usulan):** selama memuat, Rex berlari dari kiri ke arah matahari dikejar 4 zombie mengikuti progres bar; saat bar penuh, Rex berbalik dan menembak zombie satu per satu (hiasan, tidak dimainkan).
- **Bar loading (usulan):** satu batang mulus berujung bulat bergradasi merah ke kuning dengan ujung menyala dan kilau melintas, mengikuti proses muat Main Menu yang sebenarnya.
- Saat siap, tulisan `"MEMUAT"` dan persen berubah menjadi `"TEKAN TOMBOL APA SAJA"`. Tombol keyboard/klik apa saja (atau tunggu otomatis 4 detik **(usulan)**) langsung masuk Main Menu dengan transisi fade gelap (tombol menu terkunci selama fade).
- Audio: hanya suara angin pelan dan 3 variasi tembakan rifle Rex (lebih pelan), lalu musik Main Menu mulai saat Main Menu tampil **(usulan)**. Semua angka durasi ada di Tabel Data 13.

### 7. Visuals

#### 7.1 Gaya dan Keterbacaan

- **Gaya:** 2D pixel art post-apocalyptic side-scrolling dengan **palet master 51 warna** yang seragam antara karakter, musuh, boss, dan map.
- **Kebersihan visual:** bintik putih dan dither berkontras tinggi di sekitar cahaya, kaca, kabut, lantai, dinding, dan siluet boss telah dibersihkan menjadi bidang warna rata bertingkat agar siluet tetap tajam (bintang, tulisan, LED, jendela menyala, pagar kawat, dan rantai dipertahankan).
- **Aturan keterbacaan:**
  1. **Pemain paling menonjol** dengan garis tepi gelap (`#1B1A20`) dan warna kontras terhadap latar.
  2. **Bahaya memakai warna peringatan** (merah, kuning, atau hijau toksik).
  3. **Serangan dan rintangan selalu bertanda** sebelum aktif.
  4. **Objek interaktif mudah dikenali** dengan penanda `[E]` dan `[W]`/`[S]`.
  5. **Latar lebih redup daripada pijakan gameplay** (termasuk latar ruang boss mall yang digelapkan agar pijakan asli menonjol).

#### 7.2 Ukuran dan Skala

Resolusi dasar 640 × 360, tile 32 × 32 px (`Pixels Per Unit = 32`).

| Elemen | Tinggi | Dalam tile |
| --- | --- | --- |
| Rex (sprite ronde 2 buatan tim, frame 96 × 96) | 64 px | 2 |
| Zombie Man & Soldier dasar (sprite ronde 2 buatan tim) | ±64 px | 2 |
| Boss area (*Satpam Mutan*, *Sang Jagal*, *SUBJECT-07*, palet master) | 118 px | ±3,7 |
| Ikon item dan senjata di HUD dan Inventory | 32 × 32 px | 1 |

#### 7.3 Suasana per Area

| Area | Warna utama | Aksen | Objek hidup & suasana |
| --- | --- | --- | --- |
| **Ruined City** | Abu beton, cokelat debu, langit malam biru gelap berbintang & bulan | Jingga api, kuning lampu/neon | Gedung runtuh, mobil terbalik, stasiun Radio Kota, api tong + bara, jendela terbakar, neon korslet (`NeonFlicker`), bendera berkibar, debu/abu melayang (`AmbientMotes`) |
| **Abandoned Factory** | Cokelat karat, baja abu kebiruan | Oranye mesin, merah alarm, hijau limbah | Lorong baja, pipa, platform bergerak, kipas ventilasi berputar, lampu alarm berdenyut/berkedip (`PulseGlow`), busur listrik, kolam limbah, partikel debu |
| **Contaminated Zone** | Hijau toksik, ungu mutasi, abu lab | Putih kusam lab, hijau terang gas/cairan | Ruang laboratorium rusak, tabung kaca bergelembung, aliran lendir, kipas ventilasi berputar, lampu alarm, spora melayang (`AmbientMotes`), saluran ventilasi |
| **Secret Mission** | Versi lebih gelap dari area utama | Satu warna aksen khusus **(keputusan terbuka — placeholder)** | Ruangan tertutup 960 × 540 px dengan kabel memercik, uap/tetesan beracun, dan perangkat misi |

#### 7.4 Efek Visual dan Feedback

- Kilatan moncong rifle, jejak peluru, dan percikan dampak per permukaan. Amunisi Listrik memicu sambaran petir; Amunisi CORE menembakkan sinar energi biru-cyan menembus musuh.
- Pukulan melee, ledakan granat, hentakan & debu Amunisi Kejut **(usulan)**, serta kilau saat senjata naik tingkat **(usulan)**.
- Kedipan putih/merah pada Rex selama 1 detik kebal, debu hantaman dan jejak terjangan boss, pecahan batu/api/genangan kimia serangan khusus boss, serta tanda bahaya rintangan (debu duri jatuh, percikan listrik, desis gas, lampu merah turret).
- Checkpoint menyala saat dilewati **(usulan)** dan peti memancarkan kilau singkat saat dibuka.

#### 7.5 Gaya UI

Mengikuti desain **HUD kit** tim **(usulan)**:

- Panel ungu gelap dengan garis tepi tipis (tanpa bingkai logam berkarat). Bar HP berwarna merah.
- **Kode warna:** jingga untuk judul dan pilihan yang sedang disorot, hijau untuk status selesai/ditemukan, dan merah untuk bahaya/kritis **(usulan)**.
- **Tipografi:** tiga huruf pixel buatan sendiri (tebal untuk label/tombol/angka, tipis untuk keterangan, besar untuk judul layar), semuanya huruf kapital dan terkunci rapi pada kisi piksel agar tidak kabur **(usulan)**.
- **Konsistensi layar menu:** judul berikon di kiri atas, `[ESC] KEMBALI` di kanan atas, dan petunjuk tombol di bawah **(usulan)**.
- Setiap tombol keyboard ditampilkan di dalam gambar tutup tombol dan otomatis mengikuti pemetaan tombol pemain di Pengaturan.
- Seluruh layar menu dapat dinavigasi dengan mouse saja maupun keyboard saja (di Inventory pemilihan item memakai mouse). Kotak konfirmasi selalu berawal pada pilihan aman (**BATAL**).

Rincian animasi, pengaturan impor Unity, dan daftar aset ada di *Docs/Art-Audio-Guide.md*.

### 8. Audio

#### 8.1 Arah Audio

- **Suasana musik:** gelap dan tegang bernuansa industri/elektronik; musik boss lebih cepat dan keras.
- **Kejelasan tempur (usulan):**
  - Tembakan rifle Rex memakai 5 variasi rekaman AK-47 CC0 yang tajam (klip sama tidak berulang berturut-turut).
  - Suara dampak dibedakan per sasaran: daging (zombie), rompi (Soldier), hantaman berat (boss), dan pecahan (tanah/dinding), ditambah erangan kesakitan zombie.
  - Reload berbunyi per tahap (lepas magazine → pasang magazine → kokang) dan memiliki suara tersendiri jika batal.
  - Tembakan Rex dibuat paling jelas dibanding suara musuh dan boss; puncak suara bersamaan ditahan oleh `OutputLimiter` dengan penyangga audio **512 sampel** agar tidak pecah (Tabel Data 15).
  - Soldier yang memanggil bantuan berseru lewat radio (`"Kontak! Kirim bantuan!"` / `"Markas! Butuh bantuan, cepat!"`, dibuat dengan TTS lokal VoxCPM2) **(usulan)**.
- Volume musik dan efek suara diatur terpisah di **PENGATURAN (6.8)**. Kredit sumber audio pihak ketiga disertakan pada `CREDITS_AUDIO.txt` dan *Docs/Sumber-Audio.md*.

#### 8.2 Musik (BGM)

| Track | Dipakai di | Catatan |
| --- | --- | --- |
| Main Menu | Main Menu, Pilih Map, Ranking, Pengaturan | Pelan dan suram |
| Ruined City | Level 1 | Loop |
| Abandoned Factory | Level 2 | Loop, unsur suara mesin |
| Contaminated Zone | Level 3 | Loop, nuansa asing |
| Secret Mission | Ketiga Secret Mission | Lebih sunyi dan misterius **(usulan)** |
| Boss area | Satpam Mutan, Sang Jagal, dan SUBJECT-07 | Loop, cepat dan keras (satu lagu untuk ketiga boss) |
| Jingle Area Clear | Layar Area Result | Pendek, tidak di-loop |
| Jingle Game Over | Layar Game Over | Pendek, tidak di-loop |

**Aturan pergantian musik:**

- Saat pertarungan boss dimulai, musik area memudar (0,8 detik) lalu dijeda, dan musik boss berjalan.
- Setelah boss kalah atau Rex respawn di checkpoint, musik area dilanjutkan dari posisi terakhir; pertarungan ulang memulai musik boss dari awal.
- Musik berhenti saat Jingle Area Clear dan Game Over berbunyi.
- Keras-lembut (RMS) tiap lagu diseimbangkan (Tabel Data 14) dan tetap mengikuti pengatur volume musik di Pengaturan.

#### 8.3 Efek Suara (SFX)

| Kelompok | Efek suara |
| --- | --- |
| Pemain | Langkah, lompat, mendarat, terkena serangan, mati, respawn |
| Senjata | Melee, 5 variasi tembakan rifle, suara kena per sasaran, efek Amunisi Kejut / Listrik / CORE, reload per tahap (lepas, pasang, kokang, batal), amunisi habis, ganti slot, senjata naik tingkat, lempar dan ledakan granat |
| Item | Buka peti, ambil item, ambil kit upgrade, buang item, proses/selesai/batal medkit |
| Musuh | Geraman & serangan Zombie Man, erangan kena, tembakan & kokang Soldier, dua bip & seruan radio bantuan, mati |
| Boss | Ancang-ancang, aum/peluit/rantai/suntikan pindah fase, tiap serangan biasa & khusus, tabrakan Charge, kena, kalah |
| Rintangan & misi | Retak & jatuh duri, percikan & aliran listrik, desis & semburan gas/uap, tembakan & hancur turret, pintu terbuka/terkunci, objek misi Secret Mission, checkpoint aktif, masuk/keluar pintu rahasia |
| UI | Hover dan klik tombol, buka/tutup inventory, pause, notifikasi storage/item penuh, pilih map, map terkunci |

### 9. Level Specs

Susunan detail segmen, koordinat musuh, peti, checkpoint, dan ruang rahasia dicatat di *Docs/Level-Design-Document.md*.

#### 9.1 Metrik Gerak dan Ukuran Level

Tile 32 × 32 px dan tinggi Rex 2 tile (7.2).

| Metrik | Maksimal | Batas aman untuk jalur wajib |
| --- | --- | --- |
| Lompatan biasa: tinggi | 3 tile | 2 tile |
| Lompatan biasa: celah horizontal sambil bergerak | 4 tile | 3 tile |

- Jalur wajib memakai batas aman, bukan batas maksimal.
- Langit-langit tempat pemain melompat minimal **5 tile** di atas lantai (tinggi Rex 2 + lompatan 3).
- Jarak antar lantai gedung bertingkat sekitar 2,5 tile agar lompatan mencapai lantai atas tanpa mentok.
- Karena Soldier menembak lurus horizontal sementara Rex menembak 5 arah, level menyediakan pijakan vertikal, tangga, serta perlindungan agar posisi bertempur terasa taktis.

#### 9.2 Struktur Area dan Checkpoint

- Setiap area dibagi menjadi beberapa segmen yang mengenalkan atau menguji kombinasi rintangan dan musuh, ditutup peti persediaan, ruang boss area, dan pintu keluar.
- Checkpoint diletakkan di awal segmen penting, tepat setelah pintu keluar Secret Mission (wajib, A.7), dan tepat sebelum ruang boss, serta digeser agar tidak menutupi tangga atau objek map.
- Checkpoint **bukan batas satu arah**; pemain bebas berjalan kembali ke kiri untuk mencari key item atau peti.
- Kondisi respawn mengikuti A.8.

#### 9.3 Isi Setiap Area

Jumlah musuh jalur utama mengikuti C.4 (tanpa menghitung 2 penjaga Secret Mission dan Soldier bantuan). Peti biasa tersedia sekitar 1 per 3 musuh; Secret Mission hanya berisi peti amunisi khusus.

| Area | Musuh jalur utama | Rintangan utama | Peti biasa | Peti lain | Secret Mission (hadiah) | Boss area & akhir area |
| --- | --- | --- | --- | --- | --- | --- |
| **Ruined City** | 13: Zombie Man & Soldier dasar **(usulan: +4 zombie di S5b)** | Duri, lubang, duri jatuh, platform bergerak (S5) | 4 | Peti Secret Mission, peti persediaan | **Ruang Pemancar Radio Kota** (Amunisi Kejut) | **Satpam Mutan** → Pintu keluar mall |
| **Abandoned Factory** | 12: Zombie Man & Soldier dasar | Platform bergerak, kolam limbah, aliran listrik, turret | 5 | Peti Secret Mission, peti persediaan | **Ruang Pompa B1** (Amunisi Listrik) | **Sang Jagal** → Pintu keluar pabrik |
| **Contaminated Zone** | 15: Zombie Man & Soldier dasar | Duri, cairan & gas beracun, saluran ventilasi, rintangan sebelumnya | 5 | Peti Secret Mission, peti persediaan | **Lab Rahasia Proyek-07** (Amunisi CORE) | **SUBJECT-07** → Pintu `EXIT` terakhir |

#### 9.4 Secret Mission

- Pintu Secret Mission berada di layar terakhir sebelum ruang boss dan didahului petunjuk lingkungan **(usulan)**; terkunci hingga pemain membawa key item Secret Mission dari jalur atas/cabang level yang sama (kunci palka, sekring, atau kartu ID).
- Bentuk ruangan 960 × 540 px dengan 2 musuh penjaga dan bahaya berselang (angka listrik/gas di Tabel Data 8).
- Peti amunisi khusus baru terbuka setelah seluruh objek misi kecil di dalam ruang selesai dikerjakan **(usulan)**. Di *Ruang Pompa B1*, menutup 3 katup juga menghentikan semburan uap.

#### 9.5 Arena Boss Area

- Setiap level berakhir pada satu ruang boss tertutup dengan lebar memadai dan langit-langit cukup tinggi untuk boss 118 px dan lompatan Rex.
- Tidak ada lubang jatuh di arena boss **(usulan)**.
- **Ruang boss mall (Level 1):** kolam air mancur, alas patung, dan atap kios menjadi pijakan bagi Rex, sementara Satpam Mutan berjalan/berlari lurus melewatinya.
- **Arena pabrik (Level 2):** lantai datar luas untuk menghindari terjangan, gelombang api/tanah, dan tarikan Laso Kait Sang Jagal.
- **Ruang boss lab (Level 3):** dilengkapi dua lift samping (terjangkau serangan tubuh & Tinju Roket SUBJECT-07) serta platform gantung di atasnya yang aman dari Tinju Roket.
- Pintu arena tertutup dan kamera dikunci saat pertarungan berlangsung; pintu keluar terbuka segera setelah boss kalah.

#### 9.6 Target Durasi (usulan)

- Jalur utama satu area tanpa Secret Mission: 5–8 menit untuk pemain baru.
- Secret Mission: tambahan 2–3 menit.
- Target ini digunakan sebagai acuan saat playtest.
