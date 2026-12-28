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

Game dimainkan oleh 1 pemain (single player). **Revisi 13 Desember 2026 (permintaan tim)**: tidak ada lagi input username dan pilih karakter. Start Game langsung membuka menu map (Pilih Arena, 6.13), dan Time Record serta progres disimpan di satu profil lokal **(usulan: nama di Ranking "PEMAIN")**.

Karakter hanya **Rex** (sprite buatan tim, revisi 13 Desember 2026; Kai dan sprite craftpix pemain dihapus). Pemain berperan sebagai penyintas yang berhadapan dengan musuh, trap, puzzle, boss final, dan waktu. Bagian lain dokumen yang masih menyebut Kai tidak berlaku lagi.

**Revisi 13 Desember 2026 malam (permintaan tim):**
- Rex memakai **rifle**, sesuai senjata yang ia pegang di sprite ronde 2 (sebelumnya shotgun).
- Musuh **hanya 2 jenis dulu**, keduanya sprite baru buatan tim: **Zombie Man** dan **Soldier dasar**. Zombie Woman, Wild Zombie, Soldier cepat, dan Soldier granat tidak dipakai dulu, dan sprite craftpix-nya dihapus. Posisi mereka di level diisi Zombie Man atau Soldier dasar.
- **NPC penyintas dihapus dulu** dari Level 1–3. Sprite NPC baru dibuat tim menyusul, dan sampai saat itu aturan 5.4 belum berlaku.
- **Puzzle map lama dihapus dari Level 1–3**, karena art-nya tidak cocok dengan map baru: tuas dan barikade di awal Ruined City, gerbang berkunci mall, panel fuse Abandoned Factory, serta pintu keycard dan katup Contaminated Zone. Pintu keluar Ruined City dan Abandoned Factory terbuka saat boss area (uji coba 12 Desember 2026) kalah. Pintu keluar Contaminated Zone langsung terbuka sampai boss Level 3 siap **(usulan)**; sejak 17 Desember 2026 terbuka saat SUBJECT-07 kalah. The CORE Facility belum diubah.
- Bagian lain dokumen yang masih menyebut shotgun Rex, keempat musuh itu, NPC, atau puzzle tersebut di Level 1–3 tidak berlaku sampai tim memutuskan lagi.

**Revisi 14 Desember 2026 (permintaan tim):**
- **Boss area (uji coba 12 Desember 2026) memakai sprite baru dari tim:** Level 1 = **Satpam Mutan** (menggantikan sprite Mutant Zombie; serangannya tetap cakar = cambuk sulur, terjang, hantam tanah, dan sembur = aum, dengan animasi mati), Level 2 = **Sang Jagal v2** (setinggi 96 px, sebelumnya 70 px). Angka boss tetap dari Tabel Data 7.
- **Map revisi 5 dipakai di semua level:** bangunan Kota ditinggikan (70–80 px per lantai), pagar dan tangga seukuran Pabrik (tangga baru di dinding stasiun Radio Kota, palka rahasia ikut naik), serta "objek hidup" (api, jendela berapi, cairan beracun, tetesan, aliran lendir, busur listrik) sebagai animasi 8 frame. Ruang boss SUBJECT-07 dipasang di Contaminated Zone; pintu keluar area ada di pintu EXIT ruang itu (langsung terbuka sampai boss Level 3 dipasang 17 Desember 2026, kini terbuka saat SUBJECT-07 kalah).
- **Cutscene pembuka dihapus.** Ruined City langsung dimulai dari Pilih Map (Story Synopsis cutscene pembuka dan 9.1 tidak berlaku). Cutscene ending tetap.
- **Tampilan baru** Pilih Map (6.13), Ranking (6.12), Pause (6.7), dan Area Result (6.9) mengikuti desain tim.
- **Game cukup 3 map dulu** (permintaan tim, 14 Desember 2026): The CORE Facility disembunyikan dari Pilih Map, Ranking, dan build (scene dan datanya disimpan untuk nanti). Contaminated Zone menjadi area terakhir: Area Result menampilkan "Semua map selesai", waktu total permainan utuh masuk Ranking Total, lalu Lanjut membuka layar Ending (6.11) tanpa cutscene ending.
- **Zombie Man lebih lemah:** mati dengan 2 peluru rifle Common. Pengali HP 1,5 → 0,32 (HP 10 / 13 / 16 di Ruined City / Abandoned Factory / Contaminated Zone, Tabel Data 6). Pukulan melee Rex (16) sekarang mengalahkan zombie dalam satu pukulan.
- **Sprite boss ronde 3** (14 Desember 2026): Satpam Mutan memakai ketujuh sheet ronde 3. Sang Jagal memakai sheet ronde 3 untuk diam, cakar beruntun, ludah, terjang, dan lompat-hantam; jalan, cambuk rantai, aum, sakit, dan mati tetap dari sheet v2 karena belum ada di ronde 3. Efek ronde 3 dipakai: cambuk sulur Satpam saat cakar kena, tiga efek cakar Jagal (satu per tebasan beruntun), gumpalan debu saat hantam/mendarat/tabrak, dan jejak debu saat Jagal menerjang. Angka boss tidak berubah.
- **Mekanisme pintu map lama dihapus dari Level 1–3** (map sepenuhnya revisi 5): pintu bantuan Soldier (pintu gedung yang menyala merah), pintu pabrik lama di Abandoned Factory, rolling door di pintu KELUAR ruang boss mall (gambar map sudah punya pintu kaca KELUAR; pintu keluar area tetap terbuka setelah Satpam Mutan kalah), lampu jalan dan semak lama di Ruined City, serta anak tangga lama di depan tabung kaca pecah Contaminated Zone (tabung kini bisa dilewati di depannya dan tetap bisa dipijak, **usulan**). Soldier bantuan masuk dari luar tepi kanan layar (5.1, **usulan**).
- **Crosshair dan bidik langsung** (A.4, 6.1): crosshair tampil di posisi mouse selama gameplay. Rex langsung menghadap sisi crosshair dan memakai pose bidik arahnya (atas, serong, bawah) saat diam, lari, dan di udara, tanpa menunggu menembak; lari dengan crosshair di belakang = langkah mundur. Setelah menembak dengan J (cadangan keyboard), crosshair disembunyikan dan Rex menghadap arah gerak sampai mouse digerakkan lagi. Di menu (jeda, pengaturan, inventory, hasil area, game over) crosshair diganti kursor biasa.
- **Tutorial awal** di bawah layar saat Ruined City dimulai, bisa dilewati dengan Spasi (6.5). Tulisan ENTER dihapus dari tombol LANJUT (Area Selesai, 6.9), tombol MULAI dan petunjuk bawah Pilih Map (6.13), serta petunjuk bawah Main Menu (6.2, kini "W S PILIH"). Petunjuk tombol Pause dipindah ke dalam kotak Pause (6.7). Enter dan klik tetap bisa dipakai.
- **Cahaya dan dither dihaluskan** (7.1): bintik putih dan gradasi titik-titik (dither) di sekitar lampu, api, berkas cahaya, serta di bangunan dan objek map dihaluskan dan cahaya dibuat lebih pudar. Tulisan, garis tepi, dan detail kontras tinggi tetap tajam. **Diperluas 23 Desember 2026 (permintaan tim):** bintik putih dan dither berkontras tinggi juga dibersihkan (berkas cahaya, kaca, kabut, lantai, dinding) dan menjadi bidang warna rata bertingkat. Tata letak, collider, dan gaya pixel art tidak berubah; bintang, tulisan, LED, jendela menyala, dan rantai tetap.

**Revisi 17 Desember 2026 (permintaan tim):**
- **Sprite boss dibuat ulang** setinggi 84–85 px (sedikit lebih tinggi dari Rex 64 px, sebelumnya 96–99 px), gaya dan palet sama dengan Rex, Zombie, dan Soldier (palet master 51 warna). Level 1 = **Satpam Mutan** (horor parasit mall), Level 2 = **Sang Jagal** (helm, masker gas, tabung baja, golok, rantai), Level 3 = **SUBJECT-07** (helm segel besi, straitjacket lab, belenggu). Sheet The Commander dan map The CORE Facility baru juga sudah ada di project, tetapi **The CORE Facility tetap disembunyikan** (game tetap 3 map, keputusan tim 17 Desember 2026).
- **Boss Level 3 SUBJECT-07 dipasang** di ruang boss Contaminated Zone. Polanya sama dengan Satpam Mutan (cakar, terjang, hantam tanah dengan gelombang, lontaran bulan sabit psikis mulai fase 2), angkanya acuan Brute di Tabel Data 7. **Pintu EXIT Contaminated Zone kini terkunci sampai SUBJECT-07 kalah** (sebelumnya langsung terbuka).
- **Setiap boss punya 1 serangan khusus**, dipakai mulai fase 2 dengan tanda serangan biasa (5.2): Satpam Mutan = **Erupsi Akar Parasit** (akar meledak dari tanah lurus ke depan, bisa dilompati), Sang Jagal = **Sembur Uap Limbah** (semburan dari masker setinggi kepala, lurus ke depan), SUBJECT-07 = **Ledakan Belenggu Psikis** (ledakan di sekeliling tubuh). Angkanya memakai Ground Slam Brute: 23 damage, jangkauan 3 tile (Tabel Data 7). Kepulan debu kecil menandai ujung jangkauan.
- **Satpam Mutan dan SUBJECT-07 berjalan** mendekati pemain di sela serangan (2 tile/detik, Tabel Data 7), seperti Sang Jagal. Sebelumnya Satpam hanya berpindah lewat terjangan karena belum ada animasi jalan.
- Efek tebasan tambahan (sulur Satpam dan tiga efek cakar Jagal ronde 3) tidak dipakai lagi, karena busur tebasan sudah tergambar di sheet baru. Debu hantaman dan jejak debu terjangan tetap.
- **Sheet ketiga boss dirapikan** agar senada dengan Rex, Zombie, dan Soldier: bintik putih hasil generate di tepi siluet dan tekstur berbintik di badan dihapus, tepi siluet memakai outline gelap #1B1A20, dan nada terang diturunkan satu tingkat di palet master (efek seperti percikan, uap, dan mata tidak diubah). Art Guide 8.

**Revisi 22 Desember 2026 (permintaan tim, menggantikan butir Satpam Mutan pada revisi 17 Desember):**
- **Boss Level 1 Satpam Mutan diganti penuh** dengan versi pentungan: satpam zombie besar berkemeja krem, bertangan mutan penuh bisul, membawa pentungan berpaku. Tingginya **118 px** (pengecualian dari patokan 84–85 px; Sang Jagal dan SUBJECT-07 tetap). Dipakai di semua fase. Namanya tetap Satpam Mutan.
- **Angka dan pola serangan tidak berubah** (Tabel Data 7), hanya gerakannya: cakar, terjang, pukul tanah dengan gelombang, bola dilempar dengan ayunan pentungan (menggantikan semburan), dan serangan khusus **Hantaman Pentungan** (menggantikan Erupsi Akar Parasit; tetap 23 damage, 3 tile lurus ke depan, bisa dilompati, mulai fase 2). Tiup peluit hanya animasi pembuka pertarungan dan pindah fase, bukan serangan. Boss memakai animasi pusing saat terdiam setelah menabrak dinding.
- **Boss berlari dan berjalan lurus di lantai ruang boss mall**, melewati kolam air mancur, alas patung, dan atap kios seolah tidak ada halangan. Bagi Rex objek itu tetap bisa dipijak dan tetap menghalangi.

**Revisi 22 Desember 2026, layar pembuka (permintaan tim):**
- **Layar pembuka dan loading** tampil satu kali saat game dibuka, sebelum Main Menu: judul LAST RESISTANCE di atas reruntuhan kota berkabut dengan bar loading (6.14). Ini bukan cutscene pembuka; panel cerita tetap dihapus.

**Revisi 23 Desember 2026, Sang Jagal v4 (permintaan tim, menggantikan butir Sang Jagal pada revisi 17 Desember):**
- **Boss Level 2 Sang Jagal diganti penuh** dengan versi zombie tukang jagal: bertubuh besar, bercelemek berdarah, membawa golok, dengan rantai berkait di tangan mutannya. Tanpa helm, masker gas, dan tabung. Tingginya **118 px**, sama dengan Satpam Mutan (SUBJECT-07 tetap 84–85 px). Dipakai di semua fase. Namanya tetap Sang Jagal.
- **Angka damage dan jangkauan tidak berubah** (Tabel Data 7), hanya gerakannya: cakar beruntun menjadi **dua tebasan golok** (dari atas, lalu menyamping; sebelumnya tiga), terjang, lompat hantam dengan gelombang batu, lempar kait (menggantikan cambuk rantai, tetap 3 tile), dan bola racun dilempar dengan ayunan golok menyamping (menggantikan ludah). Memutar rantai di atas kepala adalah animasi pembuka pertarungan dan pindah fase, bukan serangan. Hujan asam dan panggilan zombie di fase 3 tetap.
- **Serangan khusus Lompat Tebas** menggantikan Sembur Uap Limbah, mulai fase 2: Sang Jagal melompat mendekati pemain lalu membelah lantai dengan golok. Tetap 23 damage, 3 tile lurus ke depan dari tepi tubuh saat mendarat, dan pecahan lantainya bisa dilompati. Jarak lompatan dan tinggi lompatan: **usulan** (Tabel Data 7).

**Revisi 24 Desember 2026, tiga serangan khusus per boss (permintaan tim, menggantikan butir serangan khusus dan sprite SUBJECT-07 pada revisi 17, 22, dan 23 Desember):**
- **Setiap boss area punya 3 serangan khusus** (sebelumnya 1), dipakai mulai fase 2 dengan tanda serangan biasa (5.2). Boss tidak memakai dua serangan khusus berturut-turut dan tidak mengulang serangan khusus yang sama selama masih ada pilihan lain. Serangan biasa setiap boss tetap ada. Semua angka di Tabel Data 7.
- **Satpam Mutan** (menggantikan Hantaman Pentungan):
  - **Home Run Batu:** mencungkil batu dari lantai, melemparnya ke atas, lalu memukulnya dengan pentungan ke arah Rex. Batu pecah saat mengenai lantai atau benda padat, dan pecahannya juga melukai.
  - **Cakar Bawah Tanah:** cakar dihunjamkan ke lantai (mengenai Rex yang dekat), gundukan tanah merayap mengejar Rex, lalu lantai retak sebagai tanda sebelum cakar raksasa keluar.
  - **Peluit Anjing:** meniup peluit, lalu seekor anjing penjaga berlari dari tepi layar di belakang boss dan menerkam. Anjing adalah bagian dari serangan ini, bukan jenis musuh baru: tidak punya HP dan pergi sendiri. Bisa dilompati.
- **Sang Jagal** (menggantikan Lompat Tebas):
  - **Golok Membara:** golok diasah sampai menyala, lalu tebasan, hantaman ke lantai, dan gelombang api di lantai yang bisa dilompati.
  - **Laso Kait:** kait dilempar jauh, menancap di lantai, lalu ditarik kembali menyapu lantai. Rex yang kena terseret ke depan boss. Tarikannya bisa dilompati. Lempar kait biasa (3 tile) tetap dipakai saat Rex dekat.
  - **Seret Golok:** berlari sambil menyeret golok ke tempat Rex berdiri saat boss mulai lari, menebas ke atas, lalu mengirim gelombang tanah.
- **SUBJECT-07** memakai sprite baru, subjek percobaan gagal bertangan mutan dengan suntikan dan tangki kimia, setinggi **118 px** (sebelumnya 84–85 px). Namanya tetap SUBJECT-07. Serangan khususnya menggantikan Ledakan Belenggu Psikis:
  - **Lengan Raksasa:** menyuntik lengannya sampai membengkak, lalu menghantam lantai dan mengirim gelombang.
  - **Bom Kimia:** labu dilempar melengkung ke posisi Rex, meledak, dan meninggalkan genangan yang melukai seperti gas beracun (5.3).
  - **Tinju Roket:** tangki di punggungnya menyala, lalu ia melesat ke tempat Rex berdiri saat tangki menyala. Rex di dua lift samping ruang boss juga bisa kena; platform gantung di atasnya aman.
- Serangan biasa SUBJECT-07 hanya berganti gerakan (angka tetap): cakar menjadi tusukan suntikan, hantam tanah dengan tangan mutan, terjang, dan bulan sabit psikis menjadi cairan yang disemprotkan dari suntikan. Menyuntik diri adalah animasi pembuka pertarungan dan pindah fase.
- Satpam Mutan memakai sheet baru dari tim. Hantam tanah biasanya kini memakai hantaman pentungan (sebelumnya kepalan tangan). Bisul, mata, dan sabetan cakarnya berubah dari jingga ke kuning pucat: di sheet tim warnanya hijau, lalu disesuaikan ke palet master.

### 2. Objectives

- Utama: menghentikan The Dominion sebelum CORE SYSTEM aktif.
- Melewati tiga wilayah dengan menyelesaikan puzzle untuk membuka pintu keluar setiap area.
- Masuk ke The CORE Facility, mengalahkan boss final, lalu menghancurkan CORE SYSTEM.
- Opsional: menemukan Secret Mission dan mengejar Time Record tercepat (per area dan total).

### 3. Procedures

- Pemain menekan Start Game, memasukkan username, memilih karakter, lalu memulai permainan baru atau memilih arena yang sudah terbuka.
- Di setiap area, pemain bergerak dari kiri ke kanan, melompat, melawan musuh dengan melee atau senjata tembak, mengambil item, dan mengatur storage.
- Pemain menghindari trap, menyelamatkan NPC penyintas, menyelesaikan puzzle, dan mencari Secret Mission lewat petunjuk lingkungan.
- Aksi khusus: granat, medkit, dan amunisi khusus.
- Setiap level selesai saat pemain melewati pintu keluar area, yang terbuka setelah puzzle area diselesaikan. Setiap area memberi 3 nyawa. Jika HP habis, pemain kehilangan 1 nyawa dan kembali ke checkpoint terakhir.
- Alur inti setiap area: **Explore → Fight → Loot → Manage Storage → Find Secret → Solve Puzzle → Exit.** Pemain menjelajah, melawan musuh, mengambil item, mengatur storage, mencari Secret Mission yang bersifat opsional, menyelamatkan NPC dan menyelesaikan puzzle, lalu keluar lewat pintu area. Di Final Area, alurnya ditutup dengan pertarungan melawan boss final.

### 4. Rules

- Pemain selalu punya 1 melee permanen yang tidak bisa dibuang.
- **Senjata tembak tetap per karakter (revisi 9 Desember 2026):** Rex memakai rifle sejak awal permainan (revisi 13 Desember 2026; sebelumnya shotgun, Kai dihapus). Senjata ini tidak bisa diganti, ditukar, atau dibuang. Di awal Ruined City, senjata terisi 1 magazine penuh ditambah sekitar 1 magazine amunisi cadangan di storage (nilai awal).
- Senjata punya 2 slot ranged: **slot 1** berisi senjata dengan amunisi biasa, dan **slot 2** berisi senjata yang sama dengan amunisi khusus dari Secret Mission. Slot 2 kosong sampai pemain mendapatkan amunisi khusus. Isi magazine kedua slot dicatat terpisah, jadi berganti slot tidak membuang peluru **(usulan)**.
- **Tembakan 5 arah (Revisi 13 Desember 2026 (permintaan tim), menggantikan tembakan horizontal 9 Desember):** pemain menembak ke arah kursor mouse dengan klik kiri, dibulatkan ke 5 arah: lurus atas, serong atas, depan, serong bawah, dan lurus bawah (lurus bawah hanya saat di udara; di tanah menjadi serong bawah). Sprite Rex punya pose tembak untuk setiap arah saat diam, lari, dan di udara. Tembakan musuh tidak berubah. ~~Saat bergerak, karakter menghadap arah geraknya. Saat diam, menembak, atau menyerang melee, karakter menghadap ke sisi kursor (revisi 26 November 2026).~~ **Revisi 14 Desember 2026 (permintaan tim):** crosshair tampil di posisi mouse, dan karakter selalu menghadap sisi crosshair serta langsung memakai pose bidik arahnya (atas, serong, bawah) tanpa menunggu menembak, juga saat lari (crosshair di belakang = langkah mundur) dan di udara. Setelah tembakan keyboard J, karakter menghadap arah gerak sampai mouse digerakkan lagi.
- Senjata memakai jenis amunisinya sendiri: amunisi rifle untuk Rex. Amunisi khusus hanya didapat dari peti Secret Mission, dan tidak dijatuhkan musuh maupun ditemukan di peti biasa. Jumlahnya 60 peluru (2 magazine rifle, revisi 13 Desember 2026; sebelumnya 18 peluru shotgun), nilai awal di Tabel Data 4. Setelah amunisi khusus habis, slot 2 kosong kembali.
- Reload dilakukan dengan tombol R, atau otomatis saat magazine habis, dan membutuhkan 2–4 detik tergantung senjata. Amunisi untuk reload diambil dari storage. Reload batal jika pemain mengganti slot atau terkena serangan.
- **Tingkat senjata (rarity, revisi 9 Desember 2026):** senjata setiap karakter punya tingkat Common, Uncommon, dan Rare, dimulai dari Common. Pemain menaikkan tingkat senjata 1 tingkat setiap kali mengambil **kit upgrade**. Tingkat membedakan damage, fire rate, jangkauan, dan magazine. Tingkat senjata dibawa ke area berikutnya. Angka pengali setiap tingkat dicatat di dokumen pendukung Tabel Data.
- Item storage terbatas 6 slot. Setiap jenis item hanya menempati satu slot, dan slot itu kosong kembali saat tumpukannya habis. Key item (kunci gerbang, fuse, keycard) disimpan terpisah dan tidak memakai slot storage.
- Aturan mengambil item:
  - Jika jenis item itu sudah ada di storage dan tumpukannya belum penuh, item ditambahkan ke tumpukan. Jika tidak muat semua, pemain mengambil sebanyak yang muat dan sisanya tetap tergeletak **(usulan)**.
  - Jika tumpukan jenis item itu sudah maksimal, item tidak dapat diambil dan muncul pesan "\[nama item\] penuh" **(usulan)**.
  - Jika jenis item itu belum ada dan masih ada slot kosong, item masuk ke slot baru.
  - Jika jenis item itu belum ada dan semua slot terisi, item tidak dapat diambil dan muncul pesan "storage penuh". Pemain harus memakai atau membuang item terlebih dahulu.
- Item dibuang dengan memilih item di inventory lalu menekan G, atau dengan menyeret (drag) item keluar dari inventory menggunakan mouse. Item yang dibuang jatuh sebagai pickup di lokasi pemain dan hanya bisa diambil lagi selama pemain belum melewati checkpoint berikutnya.
- HP awal: Rex 150 dan Kai 90. HP habis berarti pemain kehilangan 1 nyawa dan kembali ke checkpoint terakhir dengan HP penuh. Jika ketiga nyawa habis, area diulang dari awal dengan storage, amunisi, tingkat senjata, dan amunisi khusus seperti saat pertama masuk area tersebut, nyawa kembali menjadi 3, dan timer area kembali ke nol.
- Jatuh ke lubang langsung menghilangkan 1 nyawa. Rintangan lain (duri, duri jatuh, listrik, gas beracun, turret) hanya mengurangi HP. Cara kerja setiap rintangan ada di Design Document bagian 5.3.
- Serangan melee tidak memakai amunisi dan memiliki jeda 0,4 detik antar serangan (nilai awal).
- Setelah terkena serangan, pemain kebal 1 detik dan terdorong sedikit ke belakang.
- Medkit memulihkan 50 HP dan butuh sekitar 3 detik untuk dipakai. Saat C ditekan, pemain berjongkok sebentar untuk membuka dan memakai medkit dan tidak bisa bergerak, lalu berdiri dan proses berlanjut dengan bar progres di atas karakter. Selama sisa proses itu pemain bisa bergerak, tetapi lebih lambat, dan tetap bisa terkena serangan. Jika pemain terkena serangan atau mati sebelum proses selesai, pemulihan dibatalkan dan medkit tidak dikonsumsi.
- Secret Mission bersifat opsional dan memberi **amunisi khusus** untuk senjata karakter, yang dipakai lewat slot 2 (revisi 9 Desember 2026, menggantikan Unique Weapon). Amunisi khusus di setiap area: **Amunisi Kejut** (Ruined City), **Amunisi Listrik** (Abandoned Factory), dan **Amunisi CORE** (Contaminated Zone). Efeknya ada di Design Document bagian 4.1.
- Setiap area utama punya **NPC penyintas** yang terjebak dan dikepung zombie. Menyelamatkannya memberi key item untuk puzzle area itu. NPC tidak bisa mati (5.4).

### 5. Resources

- HP, nyawa, amunisi, amunisi khusus, medkit (memulihkan 50 HP), granat, tingkat senjata, slot storage, dan waktu.
- Didapat dari peti biasa yang tersebar di level, drop Soldier, peti persediaan di dekat pintu keluar area, peti Secret Mission, dan NPC penyintas (key item).
- Satu slot storage berisi satu jenis item dengan batas tumpukan awal: amunisi maksimal 60 per jenis, medkit 3, dan granat 5. Setiap jenis amunisi khusus juga memakai satu slot storage dan hanya didapat dari peti Secret Mission (3 magazine, nilai awal). Amunisi di dalam magazine senjata tidak memakai slot storage.
- Semua angka tersebut adalah nilai awal dan diuji setelah mekanik dasar selesai.

### 6. Conflict

- Musuh: Zombie Man dan Soldier dasar (revisi 13 Desember 2026: Zombie Woman, Wild Zombie, Soldier cepat, dan Soldier granat tidak dipakai dulu), dan 1 boss final di The CORE Facility.
- Hambatan: duri, lubang, duri jatuh, listrik, gas beracun, turret, dan puzzle.
- Dilema pemain: slot terakhir untuk medkit, amunisi, atau amunisi khusus, kapan memakai amunisi khusus yang terbatas, serta memburu Secret Mission atau mengejar waktu.

### 7. Boundaries

Dunia permainan dibagi menjadi empat area utama, yaitu Ruined City, Abandoned Factory, Contaminated Zone, dan The CORE Facility. Gameplay utama menggunakan sudut pandang side-scrolling dengan pergerakan karakter dari kiri ke kanan.

Terdapat tiga Secret Mission, masing-masing berada di satu main level (Ruined City, Abandoned Factory, dan Contaminated Zone). Secret Mission juga memakai sudut pandang side-scrolling, tetapi dirancang berbeda dari level utama agar terasa sebagai area rahasia:

- Berupa ruangan tertutup yang lebih sempit, seperti ruang bawah tanah atau ruang tersembunyi.
- Jalurnya lebih vertikal dan bercabang (naik, turun, dan memutar), tidak lurus dari kiri ke kanan seperti level utama.
- Latar dan pencahayaannya lebih gelap dengan warna yang berbeda dari area utamanya, sehingga pemain langsung tahu sedang berada di area khusus.
- Berisi musuh, trap, dan lubang yang lebih rapat daripada level utama, dengan peti amunisi khusus di ujung jalur.

Secret Mission bersifat opsional dan ditemukan melalui petunjuk lingkungan. Kontrol dan aturan di dalam Secret Mission sama dengan level utama: pemain dapat bergerak, melompat, melakukan melee, menembak, melempar granat, dan memakai medkit. Jatuh ke lubang di Secret Mission juga langsung menghilangkan 1 nyawa.

Konsep tiap Secret Mission (aturan umumnya di bagian 9 Level Specs, susunannya di Level Design Document):

Revisi 13 Desember 2026 (map ruang rahasia dari tim): setiap Secret Mission sekarang satu ruang 960 × 540 px (30 × 17 tile) dengan gambar sendiri. Pintunya berada di layar terakhir sebelum ruang boss dan terkunci sampai pemain menemukan **key item** di level itu. Di dalam ruang, pemain menyelesaikan **misi kecil**, lalu peti amunisi khusus terbuka **(usulan)**. Nama lama (Shelter B-12, Hidden Armory, CORE Laboratory) diganti nama ruang baru di bawah. Musuh di dalam ruang: 2 per ruang **(usulan)**.

- **Ruined City – Ruang Pemancar Radio Kota:** lantai 3 dan 2 stasiun Radio Kota, dimasuki lewat palka bergembok di atap. Kunci palka ada di atas jembatan layang **(usulan; paket meletakkannya di menara jaga, tetapi itu di balik checkpoint CP4)**. Misi: ambil jeriken bensin, isi genset sampai lampu menyala, lalu siarkan SOS ke Zona Aman di meja siaran. Rintangan: lantai jebol, kabel putus memercik berkala, dan genangan air bersetrum. Dijaga 2 Zombie Man. Hadiah: Amunisi Kejut.
- **Abandoned Factory – Ruang Pompa B1:** ruang bawah tanah berisi pompa yang mengalirkan limbah ke arena boss, dimasuki lewat pintu besi di kolong catwalk dekat generator. Pintunya terkunci listrik dan butuh sekring dari atas pipa hijau besar. Misi: tutup 3 katup; setelah itu semburan uap berhenti. Rintangan: kolam limbah beracun dan 3 semburan uap berselang. Dijaga 2 Soldier. Hadiah: Amunisi Listrik.
- **Contaminated Zone – Lab Rahasia Proyek-07:** lab tempat SUBJECT-07 dibuat, dimasuki lewat loker 07 di bawah mezzanine. Loker butuh kartu ID dari papan scaffold paling atas. Misi: ambil serum penawar dari lemari dan unduh data Proyek-07 di terminal. Rintangan: kolam cairan beracun, tetesan racun berkala, dan pagar listrik berkala. Dijaga 2 Wild Zombie. Hadiah: Amunisi CORE.

Setelah menyelesaikan Secret Mission atau keluar darinya, pemain kembali ke titik pintu masuk Secret Mission di area side-scrolling. Sebuah checkpoint diletakkan tepat setelah titik tersebut, sehingga amunisi khusus yang baru didapat menjadi aman begitu pemain melewati checkpoint itu. Seluruh permainan berlatar dunia Post-Apocalyptic.

### 8. Outcome

- **Menang:** boss final dikalahkan, lalu penyintas menghancurkan CORE SYSTEM dalam cutscene ending.
- **Kalah:** Setiap area memberi pemain 3 nyawa. Saat HP habis, pemain kehilangan 1 nyawa dan kembali ke checkpoint terakhir yang dilewati. Jika ketiga nyawa habis (Game Over), area diulang dari awal dengan storage, amunisi, tingkat senjata, dan amunisi khusus seperti saat pemain pertama masuk area tersebut, nyawa kembali menjadi 3, dan timer area kembali ke nol.
- Nyawa (3) dan HP kembali penuh setiap pemain masuk area / map baru. Tidak ada item penambah nyawa.
- **Aturan respawn:**
  - Posisi pemain kembali ke checkpoint terakhir dengan HP penuh. Jika belum ada checkpoint yang dilewati, pemain kembali ke awal area.
  - Isi storage, amunisi, tingkat senjata, dan amunisi khusus kembali seperti saat checkpoint tersebut dilewati.
  - Semua musuh di area muncul kembali, termasuk musuh yang sudah dikalahkan sebelum checkpoint.
  - Item dan kit upgrade yang diambil setelah checkpoint muncul kembali di lokasi awalnya. Key item, pintu, tuas, katup, dan panel puzzle juga kembali ke kondisi saat checkpoint dilewati **(usulan)**.
  - Penyelamatan NPC yang belum selesai diulang dari awal: zombie yang mengepungnya muncul kembali (5.4).
  - Item yang dibuang pemain sebagai pickup kembali ke kondisi saat checkpoint dilewati. Pickup yang sudah tergeletak saat itu tetap ada, sedangkan pickup yang dibuang setelah checkpoint tidak ada.
  - Timer tidak di-reset saat pemain respawn di checkpoint.
  - Boss final kembali ke HP penuh dan fase 1.
  - Amunisi khusus aman dari respawn biasa setelah pemain melewati checkpoint yang terletak tepat setelah pintu keluar Secret Mission. Jika pemain mati sebelum checkpoint itu, amunisi khusus hilang dan Secret Mission kembali ke kondisi awal. Jika terjadi Game Over, area diulang dari awal, sehingga amunisi khusus dari area itu juga hilang dan Secret Mission bisa diulang.
  - Jika pemain mati di dalam Secret Mission, pemain kehilangan 1 nyawa dan mengulang dari awal Secret Mission tersebut.
- **Time Record:**
  - Ada waktu per area (split time) dan waktu total. Waktu total adalah jumlah split time keempat area.
  - Timer area mulai berjalan saat pemain bisa mengendalikan karakter di awal area dan berhenti saat pemain melewati pintu keluar area (revisi 9 Desember 2026). Area berikutnya mulai dari nol. Di Final Area, timer berhenti saat boss final dikalahkan, sebelum cutscene penghancuran CORE SYSTEM.
  - Timer berhenti hanya saat pause, settings, cutscene, dan layar Game Over. Membuka inventory tidak menghentikan timer maupun gameplay: musuh tetap bergerak dan dapat menyerang. Timer tetap berjalan saat pemain mati dan respawn di checkpoint, serta saat berada di Secret Mission. Saat Game Over, timer area berhenti dan kembali ke nol, lalu mulai lagi saat area diulang. Time Record hanya mencatat percobaan yang berhasil. Hukuman Game Over adalah mengulang area dari awal, bukan tambahan waktu.
  - Split time disimpan ke Ranking langsung saat pemain melewati pintu keluar area, walaupun pemain belum menamatkan game.
- **Simpan progres (revisi 9 Desember 2026):** progres disimpan saat pemain melewati pintu keluar area, bersamaan dengan split time. Tidak ada penyimpanan di checkpoint. Memilih Main Menu di tengah area menghilangkan kemajuan di area itu, tetapi arena yang sudah terbuka tetap tersimpan. Rincian data yang disimpan ada di 2. Game Design Definitions.
- **Ranking (lokal):** pada Main Menu terdapat pilihan Ranking untuk melihat Top 10 waktu tercepat per area dan waktu total dari semua username yang pernah bermain di perangkat yang sama, gabungan semua karakter. Setiap username hanya muncul sekali di tiap daftar, dengan waktu terbaiknya. Ranking tidak memerlukan koneksi internet.
  - Split time setiap area selalu dicatat, termasuk saat area dimainkan lewat Pilih Arena.
  - Waktu total hanya sah jika keempat area dimainkan berurutan dari Ruined City sampai boss final dikalahkan, tanpa kembali ke Main Menu (satu permainan utuh).
- Hasil tiap permainan berbeda: waktu penyelesaian, tingkat senjata yang dicapai, dan Secret Mission ditemukan atau tidak.

## B. Tujuh Unsur Elemen Dramatis

### 1. Challenge

- **Musuh dan boss:** pemain menghadapi tiga jenis zombie dan tiga jenis Soldier dengan perilaku berbeda, lalu boss final dengan pola serangan tiga fase di The CORE Facility.
- **Rintangan lingkungan:** duri, lubang, duri jatuh, listrik, gas beracun, dan turret menuntut ketepatan gerak, sedangkan puzzle menuntut pemain mencari cara membuka jalur.
- **Sumber daya terbatas:** amunisi dan 6 slot storage memaksa pemain memilih item yang dibawa serta kapan memakai melee untuk menghemat amunisi.
- **Secret Mission:** pemain ditantang menemukan Secret Mission yang bersifat opsional lewat petunjuk lingkungan.
- **Dilema:** pemain harus memilih antara menjelajah untuk mendapat amunisi khusus dan kit upgrade atau mengejar Time Record tercepat. Mengambil risiko menjelajah membuat pertarungan berikutnya lebih mudah, tetapi menambah waktu.
- Kenaikan tingkat kesulitan di setiap level dijelaskan pada bagian Penyetelan Sistem.

### 2. Play

- Pemain bebas memilih karakter sesuai gaya bermain.
- Bebas memilih memakai melee, amunisi biasa, atau amunisi khusus saat bertarung.
- Bebas memilih rute dan menjelajahi item atau area rahasia.
- Bisa bermain secepat mungkin untuk menembus ranking Time Record.

### 3. Premise

- Dunia hancur akibat bencana The Collapse, yaitu kecelakaan proyek riset CORE.
- Energi CORE menyebar dan menyebabkan mutasi pada manusia dan hewan.
- The Dominion berusaha mengaktifkan kembali CORE untuk menguasai teknologinya, dan pemain harus menghentikan mereka.

### 4. Character

- **Rex (Assault, tangguh, rifle):** HP 150, damage melee +30%, damage yang diterima -15%.
- **Kai (Specialist, jarak jauh, rifle):** HP 90, damage senjata tembak +25% dan jangkauan tembak 15% lebih jauh.
- **Musuh:** Zombie Man dan Soldier Dominion (revisi 13 Desember 2026: jenis lain tidak dipakai dulu).
- **NPC penyintas:** penyintas yang terjebak di setiap area utama dan memberi key item setelah diselamatkan.
- **Boss:** 1 boss final di The CORE Facility, yaitu The Commander (nama sementara; sprite dan pola serangan menyusul, **keputusan terbuka**).

### 5. Story

- Kamp penyintas di pinggiran kota hancur diserang zombie saat listrik padam.
- Radio menerima pesan darurat bahwa Dominion menemukan fasilitas CORE.
- Pemain memilih satu dari dua penyintas, yaitu Rex atau Kai, yang berangkat untuk mencari sumber masalah dan menghentikan Dominion. Di perjalanan, ia menyelamatkan penyintas lain yang terjebak.
- Di akhir, penyintas mengalahkan The Commander, menghancurkan CORE SYSTEM, dan lolos dari fasilitas yang runtuh. Saat fajar, ia mengabarkan ke kamp lewat radio bahwa CORE sudah hancur **(usulan)**.
- Kedua karakter memiliki cerita, adegan pembuka, alur, kondisi, dan tujuan yang sama. Yang berbeda hanya karakter, senjata, serta skill dan kelebihannya.

### 6. World Building

- Dunia post-apocalyptic dengan visual 2D pixel art.
- Empat wilayah: kota hancur, pabrik tua, hutan mutasi dan laboratorium, serta fasilitas CORE.
- Tiap wilayah menunjukkan dampak The Collapse dan aktivitas Dominion.

### 7. Dramatic Arc

- **Awal:** The Collapse dan serangan ke kamp.
- **Perjalanan:** penyelidikan di Ruined City, Abandoned Factory, dan Contaminated Zone, sambil menyelamatkan penyintas yang terjebak dan membuka jalan lewat puzzle.
- **Puncak:** melawan The Commander di fase Core Overload saat arena mulai rusak.
- **Akhir:** The Commander dikalahkan, penyintas menghancurkan CORE SYSTEM dan lolos dari fasilitas yang runtuh, lalu ending ditampilkan. Alur ini sama untuk Rex dan Kai.

## C. Empat Dinamika Gim

### 1. Dinamika Sistem Game

- Pemain menyesuaikan strategi dengan kondisi lingkungan, sisa amunisi, dan jenis musuh.
- Rex dengan shotgun unggul melawan musuh yang dekat dan bergerombol, sedangkan Kai dengan rifle unggul melawan musuh jauh. Granat dipakai saat musuh berkumpul, dan melee dipakai untuk menghemat amunisi.
- Pemain bisa menembak ke atas dan ke bawah (revisi 13 Desember 2026), tetapi musuh tetap menembak hampir mendatar, jadi posisi tetap penting: pemain bisa menyerang dari platform yang lebih tinggi atau lebih rendah, sementara musuh harus sejajar.
- Amunisi khusus terbatas, jadi pemain memilih kapan memakainya: dorongan Amunisi Kejut di dekat lubang, Amunisi Listrik untuk kelompok musuh dan turret, atau Amunisi CORE untuk barisan musuh di lorong.
- Musuh punya kemampuan tersembunyi: Wild Zombie mengamuk saat HP tinggal 20%, dan Soldier terakhir dalam kelompoknya memanggil bantuan. Rinciannya ada di Design Document bagian 5.1.
- Boss final memakai struktur tiga fase.
- Nyawa yang terbatas membuat pemain lebih hati-hati, terutama di zona penyelamatan NPC dan sebelum pertarungan boss final.

### 2. Economies

- Amunisi dipakai untuk menyerang, medkit memulihkan 50 HP, dan granat dipakai saat musuh berkumpul.
- Tidak ada toko atau mata uang.
- Senjata tidak bisa ditukar. Kekuatan senjata naik lewat kit upgrade yang jarang ditemukan. Pemain memilih item yang dibawa di 6 slot storage. Setiap slot yang dipakai untuk medkit, granat, atau amunisi khusus berarti ruang yang lebih sedikit untuk item lain.

### 3. Interaksi dengan Sistem

- Pemain memakai keyboard dan mouse. Keyboard dipakai untuk bergerak, melompat, melee, mengganti slot, reload, melempar granat, memakai medkit, berinteraksi, dan membuang item. Mouse dipakai untuk memilih sisi tembak, menembak, membidik granat, dan menyeret item di inventory.
- Ganti slot: tombol 1 untuk melee, tombol 2 untuk amunisi biasa (slot 1), tombol 3 untuk amunisi khusus (slot 2). Jika pemain punya lebih dari satu jenis amunisi khusus, menekan 3 lagi berganti ke jenis berikutnya **(usulan)**.
- Tombol lain: A/D gerak, Spasi lompat dan melewati cutscene, mouse menggerakkan crosshair yang menentukan arah bidik dan arah hadap (revisi 14 Desember 2026), klik kiri tembak (cadangan keyboard: J, ke arah hadap), klik kanan atau F melee, R reload, Q granat, C medkit, E interaksi, G buang item, Tab inventory, Esc pause. Pemetaan tombol masih usulan awal dan dapat berubah setelah playtest.
- HUD menampilkan HP, sisa nyawa, senjata dan tingkatnya, jenis amunisi aktif, amunisi dalam format "isi magazine / cadangan di storage" (misalnya 6 / 24), HP boss final, dan timer.
- Pemain berkedip dan terdorong saat terkena serangan, dan boss memberi tanda sebelum menyerang.

### 4. Penyetelan Sistem

Kesulitan dikembangkan bertahap dari Level 1 sampai Final Area. Setiap level memperkenalkan musuh, rintangan, dan puzzle baru (revisi 9 Desember 2026):

- Level 1 (Ruined City): pengenalan movement, melee, shooting, Zombie Man, Soldier dasar yang menembak lambat, trap dasar, dan puzzle sederhana (selamatkan NPC → kunci gerbang, ditambah 1 tuas).
- Level 2 (Abandoned Factory): menambah Zombie Woman, Soldier yang menembak lebih cepat, listrik, turret, lebih banyak platform bergerak (sudah dikenalkan sekali di S5 Ruined City, **usulan**), dan puzzle panel listrik dengan fuse.
- Level 3 (Contaminated Zone): menambah Wild Zombie, Soldier pelempar granat di beberapa titik, gas beracun, dan puzzle katup gas.
- Final Area (The CORE Facility): menggabungkan semua musuh, rintangan, dan puzzle sebelumnya, lalu ditutup dengan pertarungan melawan boss final.

Rumus berikut hanya nilai awal untuk playtest (n = nomor area):

- Jumlah musuh = 6 + 3n (9, 12, 15, 18). Ruined City ditambah 4 zombie menjadi 13 **(usulan, revisi 28 November 2026)**
- HP dasar musuh = 20 + 10n (30, 40, 50, 60), dikali pengali per jenis musuh di bagian 5.1
- Damage sentuhan = 8 + 3n (11, 14, 17, 20)
- HP boss final = 200 + 120n dengan n = 4, yaitu 680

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

Lampu jalan berkedip di atas mobil-mobil terbalik saat Rex turun ke jalanan Ruined City dengan shotgun di tangan dan sedikit amunisi cadangan. Ia melompat ke atap mobil untuk melewati deretan duri. Seorang Zombie Man terhuyung keluar dari reruntuhan gedung, dan Rex menghantamnya dengan popor shotgun agar amunisi tetap hemat. Di ujung jalan, beberapa Soldier Dominion berdiri di atas puing dan melepaskan tembakan yang lambat. Tembakan Rex hanya lurus ke depan, jadi ia melompat agar sejajar dengan mereka dan membalas sampai magazine kosong, lalu reload otomatis berjalan beberapa detik yang terasa sangat lama. Di atas sebuah mobil, seorang penyintas berpemukul bat terjebak dikepung zombie. Setelah diselamatkan, ia menyerahkan kunci gerbang yang menghalangi jalan keluar kota. HP Rex tinggal separuh, tetapi memakai medkit butuh tiga detik tanpa terkena serangan: pakai sekarang, atau simpan untuk jalan di depan? Di atap stasiun Radio Kota sebuah palka bergembok berkilau, dan kuncinya tergeletak di atas jembatan layang: petunjuk menuju Secret Mission. Masuk ke sana berarti waktu terbuang, tetapi amunisi khusus menunggu di dalamnya. Timer di pojok layar terus berjalan sampai Rex melewati gerbang keluar kota.

### Game Play Outline

#### Opening the Game Application

Saat *Last Resistance* pertama kali dibuka, layar menampilkan logo game di atas reruntuhan kota berlatar pixel art yang diselimuti kabut. Lalu muncul Main Menu dengan pilihan Start Game, Ranking, Settings, dan Exit. Ketika pemain menekan Start Game, pemain diminta memasukkan username agar Time Record dan progres tersimpan atas namanya, kemudian memilih karakter. Jika username dan karakter itu belum punya progres, cutscene pembuka diputar (dapat dilewati dengan menekan Spasi), lalu pemain masuk ke Ruined City. Jika sudah punya progres, layar Pilih Arena (6.13) muncul, dan pemain bisa melanjutkan dari arena yang sudah terbuka atau memulai New Game (revisi 9 Desember 2026).

#### Game Options

- **Start Game**: pemain memasukkan username (maksimal 10 karakter, tidak boleh kosong), memilih satu dari dua karakter, lalu masuk ke Ruined City atau ke layar Pilih Arena jika sudah punya progres.
- **Ranking**: menampilkan Top 10 lokal, yaitu waktu tercepat per area dan waktu total dari semua username yang pernah bermain di perangkat yang sama, gabungan semua karakter. Setiap username hanya tercatat dengan waktu terbaiknya. Tidak memerlukan koneksi internet.
- **Settings**: mengatur volume, tampilan (fullscreen atau windowed), serta kontrol keyboard dan mouse. Resolusi mengikuti layar laptop (Technical Specs). Settings dapat dibuka dari Main Menu maupun dari menu Pause saat permainan berjalan. Saat dibuka dari menu Pause, timer berhenti.
- **Exit**: keluar dari game.

#### Story Synopsis

Dunia runtuh setelah proyek riset CORE meledak dalam bencana bernama The Collapse. Energi CORE menyebar dan membuat manusia bermutasi menjadi zombie yang buas. Suatu malam, listrik di kamp penyintas pinggiran kota padam dan kawanan zombie menyerbu masuk. Di tengah kekacauan, radio menangkap pesan darurat: The Dominion telah menemukan fasilitas CORE dan berniat mengaktifkannya kembali untuk menguasai teknologinya. Pemain memilih satu dari dua penyintas, yaitu Rex atau Kai, untuk menembus kota, pabrik, dan zona mutasi, lalu menghentikan The Dominion sebelum CORE SYSTEM menyala. Di sepanjang jalan, ia menemukan penyintas lain yang terjebak, dan setiap penyintas yang diselamatkan membantu membuka jalan berikutnya. Cerita dan tujuan keduanya sama, yang berbeda hanya senjata, skill, dan kelebihan masing-masing.

Di The CORE Facility, penyintas menembus pertahanan terakhir Dominion, lalu menghadapi The Commander di ruang reaktor. Saat The Commander terdesak, CORE mulai kelebihan beban (Core Overload) dan arena retak. Setelah The Commander kalah, penyintas menghancurkan CORE SYSTEM sehingga cahayanya padam dan energi CORE berhenti menyebar. Penyintas berlari keluar tepat saat fasilitas runtuh. Saat fajar, ia berdiri di atas reruntuhan kota dan mengabarkan ke kamp lewat radio bahwa CORE sudah hancur. Tanpa pemimpinnya, pasukan Dominion tercerai-berai, dan para penyintas mulai membangun kembali kamp mereka **(usulan)**.

**Cutscene pembuka (usulan, 4 panel):**

1. The Collapse: proyek riset CORE meledak dan cahaya biru menyebar di atas kota.
2. Malam di kamp penyintas: listrik padam dan zombie menyerbu masuk.
3. Radio menangkap pesan darurat tentang The Dominion dan fasilitas CORE.
4. Penyintas berangkat menuju kota yang hancur.

**Cutscene ending (usulan, 5 panel):**

1. The Commander jatuh berlutut, zirahnya memercikkan api.
2. Penyintas menghancurkan inti CORE SYSTEM, dan cahaya birunya padam.
3. Fasilitas runtuh, dan penyintas berlari keluar melewati jembatan yang ambruk.
4. Fajar di atas reruntuhan kota. Penyintas mengirim pesan radio ke kamp.
5. Kamp mulai dibangun kembali, lalu judul Last Resistance muncul sebelum layar ending (6.11).

Penyintas di kedua cutscene digambar gelap terkena cahaya bulan (hampir siluet) dari sprite karakter yang dimainkan, jadi tidak perlu gambar khusus untuk Rex dan Kai **(usulan; prototipe memakai Rex)**.

#### Modes

Game ini berjalan dalam satu mode, **Single Player**, dengan sudut pandang side-scrolling di seluruh permainan:

- **Area utama**: pemain bergerak dari kiri ke kanan melewati tiap area, menyelesaikan puzzle, lalu keluar lewat pintu area. Di Final Area, pemain mencapai arena boss final.
- **Secret Mission**: area opsional berupa ruangan tersembunyi yang lebih sempit, gelap, dan bercabang naik-turun. Kontrolnya sama dengan area utama. Pemain melewati musuh, trap, dan lubang yang lebih rapat untuk mencapai peti berisi amunisi khusus.

#### Game Elements

**Karakter yang bisa dipilih** (revisi 9 Desember 2026: Nova dihapus)

- **Rex (Assault)** dengan HP 150 dan **rifle** (revisi 13 Desember 2026). Serangan melee-nya (pukulan popor dan tinju) 30% lebih kuat dan damage yang ia terima berkurang 15%. Cocok untuk pemain yang suka menghadapi musuh dari jarak dekat.
- **Kai (Specialist)** dengan HP 90 dan **rifle**. Melee-nya berupa ayunan popor. Damage senjata tembaknya 25% lebih besar dan jangkauan tembaknya 15% lebih jauh. Cocok untuk pemain yang suka menembak dari kejauhan.

**Musuh** (revisi 9 Desember 2026: hanya zombie dan Soldier; Mutant, Robot, dan Monster dihapus)

- **Zombie Man** zombie dasar yang mengejar dan mencakar pemain dari dekat.
- **Zombie Woman** (tidak dipakai dulu, revisi 13 Desember 2026) lebih cepat daripada Zombie Man, tetapi HP-nya lebih rendah.
- **Wild Zombie** (tidak dipakai dulu, revisi 13 Desember 2026) merangkak, lalu menerjang dari jarak dekat. Saat HP-nya tinggal 20%, ia mengamuk dan bergerak serta menyerang lebih cepat.
- **Soldier** anggota Dominion yang menembak lurus horizontal. Jika menjadi Soldier terakhir di kelompoknya dan tidak segera dikalahkan, ia memanggil bantuan lewat radio. Ada tiga jenis: Soldier dasar yang menembak lambat (Ruined City), Soldier yang menembak lebih cepat (mulai Abandoned Factory), dan Soldier pelempar granat yang hanya ditempatkan di beberapa titik (mulai Contaminated Zone). Rincian perilaku setiap musuh ada di Design Document bagian 5.1.

**NPC penyintas**

- Di setiap area utama ada penyintas yang terjebak dan dikepung zombie. Setelah zombie di sekitarnya dikalahkan, pemain berbicara dengannya (E) dan menerima key item untuk puzzle area itu. NPC tidak bisa mati. Rinciannya ada di Design Document bagian 5.4. **Revisi 13 Desember 2026: NPC dihapus dulu dari Level 1–3 sampai sprite NPC baru siap.**

**Boss**

Hanya ada 1 boss, yaitu boss final di The CORE Facility (revisi 9 Desember 2026: The Mutated Brute, Iron Beast, The Mutant Guardian, dan mini boss Core Sentinel dihapus). Boss final memakai struktur tiga fase. Setiap serangan diberi tanda sebelum terjadi, dan serangan bertambah atau menjadi lebih cepat di fase berikutnya. Aturan umum boss ada di Design Document bagian 5.2.

- **The Commander** (nama sementara): pemimpin Dominion. Pada fase terakhir, *Core Overload*, arena retak dan runtuh. Sprite, ukuran, dan daftar serangannya menunggu sprite boss final dipilih **(keputusan terbuka)**.

**Rintangan lingkungan**: duri, lubang, duri jatuh, aliran listrik, gas beracun, *turret*, dan puzzle yang harus dipecahkan untuk membuka jalur. Jatuh ke lubang langsung menghilangkan 1 nyawa, sedangkan rintangan lain mengurangi HP. Sebagian rintangan aktif terus dan sebagian aktif berselang, dan turret yang aktif bisa dihancurkan (rincian di Design Document bagian 5.3).

**Senjata dan item**

- Pemain selalu membawa **1 melee permanen** yang tidak bisa dibuang, tanpa amunisi.
- Rex memakai **1 senjata tembak tetap**, yaitu rifle (revisi 13 Desember 2026). Senjata ini tidak bisa diganti atau dibuang, dan menembak ke 5 arah bidik (A.4).
- Senjata punya 2 slot: slot 1 untuk amunisi biasa dan slot 2 untuk amunisi khusus dari Secret Mission (3 magazine). Reload dilakukan dengan tombol R atau otomatis saat magazine habis (2–4 detik tergantung senjata), dan batal jika pemain mengganti slot atau terkena serangan.
- **Tingkat senjata:** Common, Uncommon, dan Rare. Senjata naik 1 tingkat setiap kali pemain mengambil kit upgrade dari peti.
- **Storage 6 slot** menyimpan amunisi (maks. 60 per jenis), amunisi khusus, medkit (maks. 3), dan granat (maks. 5). Key item seperti kunci gerbang, fuse, dan keycard disimpan terpisah dan tidak memakai slot. Item dapat dibuang dengan tombol G atau di-drag keluar dari inventory dengan mouse, lalu jatuh sebagai pickup.
- **Medkit** memulihkan 50 HP, tetapi butuh sekitar 3 detik untuk dipakai. Pemain berjongkok sebentar lebih dulu (tidak bisa bergerak), lalu berdiri dan bisa bergerak pelan sampai bar progres penuh. Pemakaian batal jika pemain terkena serangan.

#### Game Levels

**Level 1: Ruined City.** Pemain berangkat dari kamp pengungsian di tepi hutan, lalu menyusuri jalan kota yang hancur saat malam **(usulan, sebelumnya senja)**, dengan mobil terbalik, gedung runtuh, dan lampu jalan yang berkedip. Di sini pemain belajar melompat, melakukan melee, menembak, dan menghindari duri serta lubang sambil menghadapi Zombie Man dan Soldier dasar yang menembak lambat. Pemain memulai area ini dengan senjata karakternya. Puzzle-nya paling sederhana: menyelamatkan NPC penyintas yang memberi kunci gerbang, ditambah 1 tuas untuk mengajarkan interaksi E. Level ditutup dengan peti persediaan dan gerbang keluar kota.

**Level 2: Abandoned Factory.** Suasana berubah menjadi lorong baja berkarat dengan mesin yang masih berdenyut. Pemain menghadapi Zombie Woman yang cepat, Soldier yang menembak lebih cepat, platform bergerak, aliran listrik, dan *turret* yang menyapu koridor. Puzzle-nya panel listrik: NPC penyintas memberi fuse, fuse dipasang di panel agar listrik dari generator mengalir dan membuka pintu keluar, dan tuas dipakai untuk mematikan aliran listrik di jalur.

**Level 3: Contaminated Zone.** Hutan mutasi dan laboratorium yang diselimuti gas beracun. Pemain harus mengatur kecepatan di area gas dan menghadapi Wild Zombie yang menerjang serta Soldier pelempar granat di beberapa titik. Puzzle-nya katup gas: NPC penyintas memberi keycard ruang katup, lalu pemain memutar katup untuk mematikan semburan gas yang menghalangi jalan keluar.

**Final Area: The CORE Facility.** Seluruh musuh, rintangan, dan puzzle sebelumnya digabungkan dalam fasilitas yang penuh jebakan sebelum arena boss final. Pertarungan puncak melawan **The Commander** berlangsung dalam tiga fase. Pada fase terakhir, *Core Overload*, arena mulai retak dan runtuh di sekitar pemain.

Alur inti di setiap area: **Explore → Fight → Loot → Manage Storage → Find Secret → Solve Puzzle → Exit**. Kesulitan naik bertahap melalui jenis musuh baru, jumlah musuh, HP musuh, damage sentuhan, dan puzzle yang makin bertahap di tiap level.

#### Player’s Controls

| Aksi | Tombol |
| --- | --- |
| Bergerak kiri / kanan | A / D |
| Memanjat tangga naik / turun | W / S (revisi 13 Desember 2026). Di tangga miring, W di kaki tangga mulai naik; setelah itu A/D atau W/S (25 Desember 2026) |
| Lompat | Spasi |
| Bidik dan arah hadap (crosshair, revisi 14 Desember 2026) | Mouse |
| Tembak (5 arah ke kursor) | Klik kiri mouse (cadangan: J ke arah hadap; tahan W = atas, S = serong bawah/bawah) |
| Melee | Klik kanan mouse atau F |
| Reload | R |
| Lempar granat (ke arah kursor) | Q |
| Pakai medkit | C |
| Interaksi (peti, pintu, tuas, katup, panel, NPC, item) | E |
| Buang item | G (atau drag dengan mouse di inventory) |
| Buka inventory | Tab |
| Pause | Esc |
| Ganti slot | 1 (melee), 2 (amunisi biasa), 3 (amunisi khusus; tekan lagi untuk berganti jenis) |
| Lewati cutscene | Spasi |

*Pemetaan tombol masih usulan awal dan dapat berubah setelah playtest.*

**HUD:** menampilkan HP, sisa nyawa, senjata dan tingkatnya, jenis amunisi aktif, amunisi (isi magazine / cadangan di storage), HP boss final, dan timer. Rincian tata letak ada di Design Document bagian 6.5.

#### Winning

Pemain menang setelah mengalahkan **The Commander**, boss final. Timer berhenti saat itu, lalu cutscene penghancuran **CORE SYSTEM** dan layar ending ditampilkan. Waktu total hanya masuk Ranking jika keempat area dimainkan berurutan dalam satu permainan utuh (A.8).

#### Losing

Pemain gagal ketika HP habis atau jatuh ke lubang, dan kehilangan 1 dari 3 nyawa di area tersebut. Ia kembali ke **checkpoint terakhir** dengan HP penuh. Storage, amunisi, tingkat senjata, dan amunisi khusus kembali seperti saat checkpoint dilewati, semua musuh di area muncul kembali, dan boss final kembali ke HP penuh di fase 1. Jika ketiga nyawa habis, area diulang dari awal dengan bekal seperti saat pertama masuk area tersebut, dan nyawa kembali menjadi 3, sementara timer area kembali ke nol. Nyawa dan HP kembali penuh saat pemain masuk area berikutnya. **Timer tidak di-reset saat respawn di checkpoint**, sehingga setiap kematian terasa seperti waktu yang terbuang.

#### End

Setelah ending, pemain kembali ke Main Menu dan bisa melihat posisinya di Ranking. Data yang tersimpan adalah Time Record dan progres arena per username dan karakter. Setiap permainan berbeda karena waktu penyelesaian, tingkat senjata yang dicapai, dan Secret Mission yang berhasil atau tidak berhasil ditemukan.

#### Why Is All This Fun?

- **Selalu ada dilema.** Slot storage terakhir diisi medkit, amunisi, atau amunisi khusus? Pakai amunisi khusus sekarang atau simpan? Berburu Secret Mission demi amunisi khusus atau mengejar waktu tercepat?
- **Dua gaya bermain.** Rex dengan shotgun untuk pertarungan jarak dekat yang tangguh, dan Kai dengan rifle untuk serangan jarak jauh, sehingga game terasa berbeda di tiap percobaan.
- **Tekanan dari berbagai arah.** Musuh dengan kemampuan tersembunyi, trap, puzzle, boss final tiga fase, dan timer yang terus berjalan membuat pemain harus selalu waspada.
- **Dorongan bermain ulang.** Ranking lokal per username dan pilihan arena yang sudah terbuka membuat pemain ingin mengalahkan rekor sendiri atau rekor teman.

### Key Features

- 2D Action Platformer / Run-and-Gun bergaya pixel art di dunia post-apocalyptic
- 2 karakter dengan senjata dan kemampuan berbeda: Rex (shotgun) dan Kai (rifle)
- 4 area dengan musuh, rintangan, dan puzzle baru di setiap area, ditutup boss final tiga fase
- 6 jenis musuh (3 zombie dan 3 Soldier) dengan kemampuan tersembunyi
- NPC penyintas yang diselamatkan untuk membuka jalan
- Sistem storage 6 slot, tingkat senjata, dan amunisi khusus yang menuntut keputusan strategis
- 3 Secret Mission tersembunyi dengan jalur bercabang dan hadiah amunisi khusus
- Time Record per area dan total, Ranking lokal Top 10, dan progres arena yang tersimpan per username

## Design Document

Bagian ini menjelaskan cara kerja objek di dalam game (karakter, senjata, item, musuh, dan layar), cara mengendalikannya, dan properti yang dimilikinya. Semua angka di bagian ini mengikuti Game Elements di atas dan masih berupa nilai awal untuk playtest. Angka rinci seperti damage, kecepatan, jangkauan, dan durasi dicatat di dokumen pendukung Tabel Data. Bagian yang masih berupa usulan ditandai **(usulan)**, sedangkan yang belum diputuskan ditandai **(keputusan terbuka)**.

### 1. Design Guidelines

**Tujuan desain:** Last Resistance adalah game aksi platformer yang singkat dan intens. Pemain terus berada di bawah tekanan waktu dan sumber daya terbatas, dan setiap area menuntut keputusan kecil: item mana yang disimpan, kapan memakai amunisi khusus, dan apakah layak mengambil risiko memburu Secret Mission.

**Batasan kreatif:**

- **Scope tetap kecil.** Game hanya berisi 2 karakter, 3 main level, 1 Final Area, 3 Secret Mission, 6 jenis musuh, dan 1 boss final (revisi 9 Desember 2026). Tidak ada open world, multiplayer, crafting kompleks, skill tree, sistem RPG besar, character progression di luar tingkat senjata, atau procedural map.
- **Platform dan kontrol.** Game dibuat untuk PC / Laptop dengan Unity (C#) dan dimainkan dengan keyboard dan mouse. Semua aksi harus bisa dilakukan tanpa gamepad.
- **Visual.** Seluruh game memakai 2D pixel art bertema post-apocalyptic dengan sudut pandang side-scrolling, termasuk Secret Mission.
- **Satu pemain, tanpa internet.** Data yang disimpan hanya Time Record, Ranking lokal, dan progres arena per username dan karakter di perangkat.
- **Adil dan mudah dibaca.** Setiap serangan boss diberi tanda sebelum terjadi. Pemain selalu tahu kenapa ia terkena damage: berkedip, terdorong, dan HP berkurang.
- **Cerita sama untuk semua karakter.** Perbedaan karakter hanya ada di HP, senjata, skill, dan kelebihannya, sehingga konten cerita dan cutscene cukup dibuat satu kali.
- **Prioritas MVP.** Versi pertama yang harus bisa dimainkan berisi satu level (Ruined City) dengan puzzle penyelamatan NPC, satu Secret Mission, dan satu jenis amunisi khusus, lengkap dengan kondisi menang (melewati gerbang keluar kota) dan kalah. Level 2, Level 3, dan Final Area dengan boss final dikembangkan setelah MVP berjalan.

### 2. Game Design Definitions

- **Fokus utama gameplay:** bergerak dari kiri ke kanan melewati musuh dan trap, mengatur amunisi dan storage yang terbatas, menyelamatkan NPC dan menyelesaikan puzzle, lalu keluar dari area secepat mungkin. Alur inti setiap area adalah Explore → Fight → Loot → Manage Storage → Find Secret → Solve Puzzle → Exit.
- **Menang:** pemain mengalahkan The Commander, boss final di The CORE Facility. Timer berhenti, cutscene penghancuran CORE SYSTEM diputar, lalu ending ditampilkan dan waktu total masuk Ranking jika sah (A.8).
- **Kalah (kehilangan nyawa):** HP habis atau jatuh ke lubang. Pemain kehilangan 1 nyawa dan kembali ke checkpoint terakhir dengan HP penuh, dengan kondisi seperti saat checkpoint dilewati.
- **Game Over:** ketiga nyawa di satu area habis. Area diulang dari awal dengan storage, amunisi, tingkat senjata, dan amunisi khusus seperti saat pertama masuk area itu, nyawa kembali 3, dan timer area kembali ke nol. Game Over tidak mengakhiri sesi.
- **Transisi antar-level (revisi 9 Desember 2026):** setelah puzzle area selesai, pintu keluar area terbuka. Peti persediaan diletakkan di dekat pintu keluar, sehingga pemain sempat membukanya dan mengatur storage. Saat pemain melewati pintu keluar, timer area berhenti, split time disimpan ke Ranking, progres disimpan, dan layar Area Result ditampilkan. Pemain lalu masuk area berikutnya dengan nyawa 3, HP penuh, dan timer area mulai dari nol. Storage, amunisi, tingkat senjata, dan amunisi khusus dibawa ke area berikutnya. Key item tidak dibawa ke area berikutnya karena setiap key item hanya dipakai di areanya sendiri.
- **Simpan progres dan Pilih Arena (revisi 9 Desember 2026):**
  - Progres disimpan secara lokal **per username dan per karakter**. Rex dan Kai memakai amunisi yang berbeda, jadi bekal satu karakter tidak bisa dipakai karakter lain, dan karakter terkunci untuk setiap progres.
  - Yang disimpan: daftar arena yang sudah terbuka, dan **bekal saat masuk setiap arena yang terbuka**, yaitu isi storage, amunisi di magazine, tingkat senjata, dan amunisi khusus.
  - Progres disimpan hanya saat pemain melewati pintu keluar area, bukan di checkpoint. Arena berikutnya terbuka saat itu juga.
  - Jika pemain memilih arena lewat Pilih Arena (6.13), ia mulai dengan bekal yang tersimpan untuk arena itu. Jika arena yang lebih awal dimainkan ulang dan diselesaikan, bekal arena sesudahnya diganti dengan bekal yang baru **(usulan)**.
  - **New Game** menghapus progres username dan karakter itu setelah konfirmasi. Time Record dan Ranking tidak ikut terhapus.
- **Masuk area (usulan, revisi 28 November 2026):** saat area dimulai, layar tertutup kabut malam. Kabut tersibak ke kiri dan kanan, karakter terlihat dari dekat, lalu kamera mundur (zoom out) ke pandangan normal. Jadi karakter tidak muncul tiba-tiba. Selama sekitar 3,5 detik itu kendali dan HUD belum aktif, dan timer area belum berjalan. Timer mulai saat pemain bisa mengendalikan karakter (A.8). Versi penuh hanya saat pertama kali masuk area; setelah Ulangi Area, kabut cukup menipis singkat. Angkanya di Tabel Data 11.
- **Transisi ke Secret Mission:** pemain berinteraksi (E) dengan pintu tersembunyi yang ditemukan lewat petunjuk lingkungan. Revisi 13 Desember 2026 **(usulan)**: pintu terkunci sampai pemain membawa key item Secret Mission dari level itu (kunci palka, sekring, kartu ID). E pertama memakai key item dan membuka pintu, E berikutnya masuk. Tanpa key item muncul pesan terkunci. Key item ini tidak memakai slot storage (A.4). Setelah keluar, pemain kembali ke pintu masuk, dan checkpoint diletakkan tepat setelahnya.
- **Arah gerak dan kamera (usulan):** pemain boleh bergerak ke kiri dan ke kanan dengan bebas. **Revisi 13 Desember 2026 (permintaan tim)**: checkpoint tetap menyimpan kondisi dan menjadi titik respawn, tetapi **bukan lagi batas satu arah**, jadi pemain boleh kembali ke arah checkpoint sebelumnya. Kamera mengikuti pemain secara horizontal dan vertikal, karena Secret Mission dan jalur atas membutuhkan gerak vertikal. Tepi bawah layar dibatasi 3 tile di bawah permukaan tanah tempat pemain berpijak: satu baris permukaan tanah, lalu dua baris tanah yang makin gelap agar tidak mencolok. Kamera tidak turun saat pemain melompat (revisi 26 November 2026). Saat pertarungan boss final, pintu arena tertutup dan kamera dibatasi di dalam arena sampai boss kalah.
- **Akhir sesi:** setelah ending, atau saat memilih Main Menu dari menu Pause, pemain kembali ke Main Menu. Kemajuan di area yang sedang dimainkan tidak disimpan, tetapi progres arena yang tersimpan di pintu keluar area sebelumnya tetap ada.

### 3. Game Flowchart

Flowchart di bawah menunjukkan hubungan antara layar, alur permainan, kontrol pemain, dan kondisi akhir. Nomor pada kotak merujuk ke subbagian berikut.

*\[Sisipkan gambar: Flowchart-Last-Resistance.png\]*

#### 3.1 Menu

- Game dibuka → logo di atas latar reruntuhan kota → Main Menu.
- Revisi 22 Desember 2026: logo itu adalah layar pembuka dan loading (6.14). Hanya tampil saat game dibuka, tidak saat kembali ke Main Menu.
- Main Menu: **Start Game**, **Ranking**, **Settings**, **Exit**.
- Start Game → **Pilih Arena / menu map (6.13)** **Revisi 13 Desember 2026 (permintaan tim)**: input username dan pilih karakter dihapus. Ruined City dimulai dari Synopsis (3.2). Arena lain yang sudah terbuka dimulai dengan bekal tersimpan. New Game → Synopsis → Ruined City.
- Ranking dan Settings kembali ke Main Menu. Exit menutup game.

#### 3.2 Synopsis

- Saat memulai permainan baru, cutscene pembuka menceritakan The Collapse, serangan zombie ke kamp, dan pesan radio tentang The Dominion **(usulan: cutscene berupa 4 panel pixel art berlapis yang bergerak pelan, misalnya parallax, ledakan CORE berdenyut, monster berjalan, dan radio menyala, dengan narasi dan teks; isi panelnya ada di Story Synopsis. Revisi 28 November 2026)**.
- Timer berhenti selama cutscene, dan cutscene bisa dilewati dengan menekan Spasi. Teks kecil "\[Spasi\] Lewati" tampil di pojok kanan bawah selama cutscene **(usulan)**.

#### 3.3 Game Play

- Area 1 sampai 4 dimainkan berurutan: Ruined City → Abandoned Factory → Contaminated Zone → The CORE Facility. Arena yang sudah terbuka juga bisa dipilih langsung lewat Pilih Arena (6.13).
- Di setiap area: Explore → Fight → Loot → Manage Storage → (opsional) Secret Mission → selamatkan NPC → Solve Puzzle → peti persediaan → pintu keluar area (simpan progres) → Area Result (6.9) → area berikutnya. Di Final Area, setelah puzzle selesai pemain masuk arena boss final, dan kemenangan atas The Commander langsung diikuti cutscene ending.
- Pause (Esc) dan Inventory (Tab) bisa dibuka kapan saja selama gameplay. Pause menghentikan timer, sedangkan Inventory tidak menghentikan timer maupun gameplay.

#### 3.4 Player Control

- Pemain mengendalikan karakter dengan keyboard dan mouse (rincian di 6.1).
- Aksi pemain memengaruhi properti pemain (4.2): menembak mengurangi amunisi, medkit menambah HP, mengambil item mengisi storage, dan terkena serangan mengurangi HP.

#### 3.5 Game Over (Winning and Losing)

- **Losing:** HP habis / jatuh ke lubang → nyawa − 1 → jika nyawa masih ada, respawn di checkpoint. Jika nyawa 0, layar Game Over → area diulang dari awal dan timer area kembali ke nol.
- **Winning:** The Commander kalah → timer berhenti → cutscene CORE SYSTEM dihancurkan (bisa dilewati dengan Spasi) → layar ending (6.11) → waktu total masuk Ranking jika sah → Main Menu.

### 4. Player Definition

Pemain mengendalikan satu penyintas, yaitu Rex atau Kai. Keduanya memakai kontrol, item, dan aturan yang sama. Yang berbeda adalah HP awal, senjata tembak (Rex shotgun, Kai rifle), melee, serta skill dan kelebihannya.

#### 4.1 Player Definitions

**Health**

- HP awal: Rex 150 dan Kai 90.
- Setiap area memberi 3 nyawa. HP habis atau jatuh ke lubang mengurangi 1 nyawa.
- HP kembali penuh saat respawn dan saat masuk area baru. Medkit memulihkan 50 HP.

**Weapons**

Bagian ini direvisi 9 Desember 2026: senjata tetap per karakter, tembakan horizontal, tingkat senjata lewat kit upgrade, dan Unique Weapon diganti amunisi khusus. Sprite Kai memakai craftpix Raider_2. Sejak 13 Desember 2026 Rex memakai sprite buatan tim (ronde 2, frame 96 × 96, tinggi 64 px), termasuk pose lari sambil menembak dan memanjat. Pose tembak serong dan ke atas di sheet tidak dipakai karena tembakan hanya horizontal.

- **Senjata awal:** Rex membawa **rifle** sejak awal Ruined City (revisi 13 Desember 2026; sebelumnya shotgun), dengan 1 magazine penuh dan sekitar 1 magazine amunisi cadangan di storage (nilai awal). Tidak ada lagi peti senjata awal, peti senjata tetap, maupun pistol.
- **Melee:** 1 serangan permanen, tanpa amunisi, jeda 0,4 detik. Rex memakai pukulan popor senjata dan tinju.
- **Senjata tembak:** tetap dan tidak bisa diganti, ditukar, atau dibuang. Rifle Rex menembak otomatis selama tombol tembak ditahan, satu peluru lurus per tembakan (Tabel Data 3). Tembakan mengikuti 5 arah bidik (A.4, revisi 13 Desember 2026).
- **Slot ranged:** slot 1 berisi amunisi biasa dan slot 2 berisi amunisi khusus. Keduanya memakai senjata yang sama, dan isi magazine setiap slot dicatat terpisah **(usulan)**.
- **Tingkat senjata:** Common → Uncommon → Rare. Senjata naik 1 tingkat setiap kali pemain mengambil kit upgrade (4.3). Pengali damage, magazine, jeda tembak, dan jangkauan setiap tingkat ada di Tabel Data. Tingkat senjata juga berlaku saat memakai amunisi khusus.
- **Amunisi khusus:** 1 jenis per Secret Mission, dari peti Secret Mission: Rex 18 peluru, Kai 60 peluru (Tabel Data 4). Damage-nya mengikuti senjata dan tingkatnya, ditambah efek berikut **(usulan)**:
  - **Amunisi Kejut (Ruang Pemancar Radio Kota):** musuh biasa yang terkena terdorong ke belakang dan berhenti menyerang sesaat. Musuh yang terdorong ke lubang langsung kalah. Untuk shotgun, dorongan dihitung sekali per tembakan untuk setiap musuh. Untuk rifle, dorongan pada musuh yang sama paling sering sekali selama musuh itu masih berhenti menyerang.
  - **Amunisi Listrik (Ruang Pompa B1):** peluru yang mengenai musuh memercikkan petir ke beberapa musuh lain di dekatnya. Turret yang terkena mati sesaat.
  - **Amunisi CORE (Lab Rahasia Proyek-07):** peluru menembus semua musuh biasa dalam satu garis sampai batas jangkauannya. Boss menghentikan peluru ini.
  - Boss tidak terdorong atau terhenti oleh efek amunisi khusus, tetapi tetap menerima damage. Angka setiap efek dicatat di Tabel Data.
- **Granat:** dilempar ke arah kursor dengan lintasan melengkung dan memberi damage ke beberapa musuh sekaligus.
- Angka damage, fire rate, magazine, jangkauan, dan waktu reload setiap senjata dicatat di Tabel Data.

**Actions**

| Aksi | Keterangan |
| --- | --- |
| Bergerak | Kiri dan kanan, dengan percepatan dan pengereman singkat agar gerak halus **(25 Desember 2026, usulan)**; kecepatan penuh tetap 5,5 tile/detik. Karakter selalu menghadap sisi crosshair (A.4, revisi 14 Desember 2026); setelah tembakan keyboard J menghadap arah gerak |
| Lompat | Tinggi lompat bergantung pada lama tombol ditahan, dengan coyote time dan jump buffer sekitar 0,1 detik (nilai awal). Pemain bisa menembak sambil melompat untuk mengenai musuh di platform yang lebih tinggi |
| Memanjat tangga | **(revisi 13 Desember 2026, disetujui 12 Desember)** Di depan tangga, W naik dan S turun (dari atas tangga juga bisa turun). Platform satu arah di jalur tangga dilewati. Di puncak, pemain berdiri di pijakan atasnya. Spasi melompat dari tangga. Selama memanjat pemain tidak bisa menembak, melee, melempar granat, atau memakai medkit, dan terlepas dari tangga jika terkena serangan **(usulan)**. Kecepatan panjat di Tabel Data 1. **Turun di lantai tengah (25 Desember 2026, usulan):** A/D saat kaki sejajar dengan pijakan di samping tangga membuat Rex melangkah ke pijakan itu. Badan bergeser halus ke tengah tangga (tidak melompat ke tengah), dan di puncak Rex melangkah penuh ke pijakan. Di tangga palka, W di ujung atas langsung keluar (sama dengan E). **Tangga miring (revisi 25 Desember 2026, usulan):** W di kaki tangga (boleh sambil berjalan ke arah tangga) membuat Rex naik dari lantai anak tangga demi anak tangga, tanpa melompat ke tengah tangga. Di tangga, A/D berjalan naik turun, W/S juga bisa, dan Rex tetap bisa menembak dan melompat. Diam di tengah tidak meluncur. Dari lantai atas, berjalan ke arah tangga atau menekan S langsung menuruninya sampai lantai. Tanpa W, pemain lewat di depan tangga di lantai bawah. Melompat ke tangga tetap bisa. Peluru dan pandangan musuh tidak terhalang tangga |
| Melee | Tanpa amunisi, jeda 0,4 detik |
| Tembak | Ke arah kursor, dibulatkan ke 5 arah: atas, serong atas, depan, serong bawah, bawah (bawah hanya di udara). Revisi 13 Desember 2026 |
| Reload | Manual dengan R atau otomatis saat magazine habis, 2–4 detik. Batal jika ganti slot atau terkena serangan |
| Ganti slot | 1 melee, 2 amunisi biasa, 3 amunisi khusus (tekan lagi untuk berganti jenis amunisi khusus) |
| Lempar granat | Ke arah kursor, lintasan melengkung, damage area |
| Pakai medkit | +50 HP, 3 detik. Diawali jongkok sebentar tanpa bisa bergerak (lama di Tabel Data 1), lalu pemain bisa bergerak, tetapi lebih lambat, dan tidak bisa menyerang **(usulan)**. Batal jika terkena serangan dan medkit tidak terpakai |
| Interaksi | Membuka peti, mengambil item, berbicara dengan NPC, menarik tuas, memutar katup, panel puzzle, pintu Secret Mission, objek misi di dalam Secret Mission (genset, meja siaran, katup, lemari serum, terminal) |
| Buang item | G atau drag keluar inventory. Item jatuh sebagai pickup |

#### 4.2 Player Properties

Setiap properti memberi feedback yang terlihat saat nilainya berubah.

| Properti | Nilai awal | Berubah karena | Feedback |
| --- | --- | --- | --- |
| HP | Rex 150 · Kai 90 | Berkurang saat terkena serangan atau trap. Bertambah dengan medkit | Bar HP di HUD berubah. Karakter berkedip dan terdorong saat terkena serangan |
| Nyawa | 3 per area | Berkurang saat HP habis atau jatuh ke lubang | Ikon nyawa di HUD berkurang, lalu respawn di checkpoint |
| Kebal setelah terkena serangan | 1 detik | Aktif setiap terkena serangan | Karakter berkedip selama kebal |
| Amunisi magazine | Sesuai senjata dan tingkatnya (Tabel Data) | Berkurang saat menembak, terisi saat reload | Angka kiri pada format "6 / 24" di HUD |
| Amunisi cadangan | Maks. 60 per jenis | Berkurang saat reload, bertambah saat mengambil amunisi | Angka kanan pada format "6 / 24" di HUD |
| Storage | 6 slot | Mengambil, memakai, atau membuang item | Isi slot di inventory. Pesan "storage penuh" atau "\[nama item\] penuh" jika tidak bisa mengambil item |
| Tingkat senjata | Common | Naik 1 tingkat saat mengambil kit upgrade, sampai Rare | Warna atau label tingkat pada ikon senjata di HUD, dan notifikasi "Senjata naik ke \[tingkat\]" **(usulan)** |
| Slot amunisi | Slot 1 amunisi biasa, slot 2 kosong | Slot 2 terisi saat mendapat amunisi khusus, kosong lagi saat habis | Ikon jenis amunisi aktif di HUD |
| Status reload | 2–4 detik | Menekan R atau magazine habis | Bar atau ikon reload di dekat karakter **(usulan)** |
| Status medkit | 3 detik | Menekan C | Bar progres di atas karakter. Hilang jika batal **(usulan)** |
| Kecepatan gerak, tinggi lompat, damage melee dasar | Kecepatan gerak dan damage melee di Tabel Data, tinggi lompat di 9.1 | Tetap, kecuali modifier karakter | — |

Modifier karakter: Rex damage melee +30% dan damage diterima −15%. Kai damage senjata tembak +25% dan jangkauan tembak 15% lebih jauh (nilai awal).

#### 4.3 Player Rewards (power-ups dan pick-ups)

Tidak ada power-up sementara dan tidak ada item penambah nyawa. Semua hadiah berupa pickup:

| Pickup | Efek | Cara pakai | Sumber |
| --- | --- | --- | --- |
| Medkit | Memulihkan 50 HP | Tekan C (3 detik) | Peti biasa, Soldier, peti persediaan |
| Amunisi shotgun / rifle | Menambah cadangan amunisi sesuai senjata karakter | Otomatis masuk storage | Peti biasa, Soldier, peti persediaan |
| Granat | Serangan area | Tekan Q | Peti biasa, Soldier |
| Kit upgrade | Menaikkan tingkat senjata 1 tingkat (Common → Uncommon → Rare) | Langsung dipakai saat diambil, tidak memakai slot storage **(usulan)** | Peti biasa (jarang) dan peti persediaan (jarang) |
| Amunisi khusus | 3 magazine amunisi dengan efek khusus (4.1) | Masuk storage, dipakai lewat slot 2 (tombol 3) | Peti Secret Mission saja |
| Key item (kunci gerbang, fuse, keycard) | Membuka pintu dan jalur, menyelesaikan puzzle | Otomatis dipakai saat interaksi dengan pintu atau panel **(usulan)** | NPC penyintas (5.4), atau ditemukan di level |
| Checkpoint | Menyimpan posisi dan kondisi storage, amunisi, tingkat senjata, dan amunisi khusus untuk respawn | Otomatis saat dilewati | Diletakkan di level dan tepat setelah pintu keluar Secret Mission |

**Aturan peti dan drop (usulan, semua angka nilai awal untuk playtest):**

Persediaan utama pemain berasal dari peti, bukan dari musuh, supaya lebih masuk akal: zombie tidak membawa amunisi.

- **Peti biasa** tersebar di beberapa titik di setiap area, sebagian di jalur utama dan sebagian di tempat tersembunyi yang perlu dijelajahi. Peti dibuka dengan E dan berisi 1 item acak: amunisi sesuai senjata karakter, medkit, atau granat. Jika beruntung, peti berisi **kit upgrade** dengan peluang **4%** (revisi 9 Desember 2026, sebelumnya senjata Uncommon atau Rare). Jika senjata sudah Rare, peti berisi item biasa. Jumlah peti biasa per area ada di 9.3, dan letaknya di Level Design Document.
- Jenis isi peti biasa (amunisi, medkit, granat, atau kit upgrade) diundi sekali saat pemain pertama kali masuk area. Isinya tidak berubah saat pemain mati dan mengulang dari checkpoint, maupun setelah Game Over, agar Game Over tidak dipakai untuk mengundi ulang isi peti. Peti yang dibuka setelah checkpoint tertutup kembali dengan isi yang sama.
- **Drop musuh disesuaikan dengan jenisnya:**
  - **Soldier** (manusia bersenjata) adalah satu-satunya musuh biasa yang menjatuhkan item. Peluangnya sekitar **30%**, paling banyak 1 item: amunisi, granat, atau medkit. Soldier tidak menjatuhkan senjata maupun kit upgrade (revisi 9 Desember 2026).
  - **Zombie** tidak menjatuhkan item.
  - Soldier bantuan (5.1) tidak menjatuhkan item, agar pemain tidak memancing bantuan untuk mengumpulkan item.
- **Peti persediaan di dekat pintu keluar area (revisi 9 Desember 2026):** diletakkan tepat sebelum pintu keluar setiap main level. Isinya pasti 3 item, yaitu 1 medkit dan 2 amunisi, sebagai bekal untuk area berikutnya, ditambah peluang 25% berisi kit upgrade. Di Final Area, peti persediaan berisi 1 medkit dan amunisi diletakkan sebelum arena boss final.
- **Peti Secret Mission** isinya tetap: 3 magazine amunisi khusus dari Secret Mission itu.
- Jika item tidak dapat diambil (storage penuh atau tumpukannya sudah maksimal), item tetap tergeletak di tanah atau tetap di dalam peti.
- Rincian isi peti dan drop Soldier dicatat di Tabel Data.

### 5. Musuh, Boss, dan Rintangan

Bagian ini menjelaskan perilaku musuh, aturan umum boss, dan cara kerja rintangan. Angka kecepatan, damage, jangkauan, dan durasi yang tidak disebut di sini dicatat di Tabel Data.

#### 5.1 Musuh

- HP musuh = HP dasar area (C.4) × pengali jenis musuh di tabel bawah.
- Serangan musuh biasa dan menyentuh tubuh musuh memberi damage sebesar damage sentuhan area (C.4), kecuali disebut lain di Tabel Data.
- Musuh di Secret Mission memakai angka area utamanya. Musuh yang jatuh ke lubang langsung kalah.
- Setiap kemampuan tersembunyi punya tanda visual dan suara, supaya pemain sempat bereaksi.

Revisi 9 Desember 2026: musuh hanya zombie dan Soldier, memakai sprite craftpix (Zombie Man, Zombie Woman, Wild Zombie, dan tiga Soldier). Mutant, Robot, dan Monster dihapus. Variasi didapat dari jenis-jenis berikut, dan setiap level memperkenalkan jenis baru (C.4).

**Revisi 13 Desember 2026 malam:** hanya Zombie Man dan Soldier dasar yang dipakai, dengan sprite baru buatan tim. Baris Zombie Woman, Wild Zombie, Soldier cepat, dan Soldier granat di bawah disimpan sebagai rancangan tetapi tidak dipakai dulu. Posisi mereka di level diisi Zombie Man atau Soldier dasar, jadi jumlah musuh tetap.

| Musuh | Muncul di | Pengali HP | Perilaku | Kemampuan tersembunyi | Tanda |
| --- | --- | --- | --- | --- | --- |
| Zombie Man | Semua area | **×0,32** (revisi 14 Desember 2026: mati dengan 2 peluru rifle; sebelumnya ×1,5) | Mendekati pemain yang terlihat, lalu mencakar dari jarak dekat. Saat terhalang rintangan rendah (maksimal 2 tile), ia memanjat atau melompatinya agar pemain tidak bisa berlindung di balik puing | — | — |
| Zombie Woman | Mulai Abandoned Factory | ×1 (lebih rendah dari Zombie Man) | Seperti Zombie Man, tetapi bergerak lebih cepat | — | — |
| Wild Zombie | Mulai Contaminated Zone | ×2 | Merangkak mendekati pemain, lalu menerjang dari jarak dekat | Mengamuk saat HP tinggal 20% | Tubuh bergetar dan menggeram keras |
| Soldier dasar | Semua area | ×1 | Berpatroli, lalu berhenti dan menembak saat pemain terlihat. Setiap tembakan berupa rentetan 3 peluru yang keluar hampir bersamaan (revisi 13 Desember 2026, angka di Tabel Data 6). Tidak mengejar ke platform lain | Soldier terakhir dalam kelompoknya memanggil bantuan | Memegang radio |
| Soldier cepat | Mulai Abandoned Factory | ×1 | Seperti Soldier dasar, tetapi menembak lebih cepat | Sama dengan Soldier dasar | Memegang radio |
| Soldier granat | Mulai Contaminated Zone, hanya di beberapa titik (Level Design Document) | ×1 | Berjaga di tempat dan melempar granat dengan lintasan melengkung ke arah pemain. Granatnya meledak dengan damage area | Sama dengan Soldier dasar | Menarik pin dan mengayunkan lengan sebelum melempar |

**Rincian kemampuan tersembunyi (nilai awal):**

- **Wild Zombie mengamuk:** saat HP-nya tinggal 20% atau kurang, Wild Zombie bergerak dan menyerang lebih cepat sampai kalah.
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
    - Peluru ditembakkan lurus horizontal ke arah pemain (revisi 9 Desember 2026, sebelumnya miring dengan batas sudut bidik). Pemain di platform yang lebih tinggi atau lebih rendah tidak terkena. Peluru tertahan dinding dan rintangan.
    - Jika pemain lama hilang dari pandangan, Soldier kembali berpatroli.
  - **Radio:** saat memakai radio, terdengar dua bip lalu seruan minta bantuan. Seruan terputus jika Soldier kalah sebelum radio selesai.
  - **Soldier bantuan keluar dari dalam gedung:**
    - Pintu gedung menyala merah-jingga dari dalam (cahaya darurat Dominion) dan berbunyi.
    - Soldier bantuan melangkah keluar satu per satu, mula-mula berupa siluet gelap yang makin terang. Yang keluar berikutnya melangkah lebih jauh agar tidak bertumpuk di ambang pintu.
    - Pintu hanya dipakai jika berada di depan pemain (arah level), dalam jarak tertentu. Jika belum ada pintu yang memenuhi, bantuan menunggu.
    - **Revisi 14 Desember 2026 (usulan):** pintu bantuan map lama dihapus dari Level 1–3 karena art-nya tidak cocok dengan map revisi 5. Tanpa pintu, Soldier bantuan muncul 1 tile di luar tepi kanan layar (arah level, jadi tetap di depan pemain) di pijakan terdekat dengan tinggi pemain, lalu berjalan masuk. Jarak di Tabel Data 6.
    - Mayat Soldier bantuan memudar setelah beberapa detik.
- **Soldier granat (usulan):** granat dilempar dengan lintasan melengkung, jadi bisa mengenai pemain di platform yang lebih tinggi atau lebih rendah. Granat meledak saat menyentuh tanah dengan damage area, dan bayangan atau titik merah di tanah menandai tempat jatuhnya. Soldier granat hanya ditempatkan di beberapa titik agar tidak membuat aturan tembakan horizontal kehilangan arti. Angkanya dicatat di Tabel Data.

#### 5.2 Boss

Revisi 9 Desember 2026: boss per area dan mini boss dihapus. Hanya ada 1 boss final, The Commander (nama sementara), di akhir The CORE Facility. Sprite, ukuran, dan daftar serangannya menyusul setelah sprite boss final dipilih **(keputusan terbuka)**. Aturan umum berikut tetap berlaku untuknya.

- **HP:** 680 (C.4), tanpa pengali.
- **Fase:** tiga fase, berpindah saat HP-nya mencapai 67% dan 33% **(usulan)**. Saat berpindah fase, boss menampilkan animasi singkat dan tidak bisa terkena damage selama animasi itu **(usulan)**. Pada fase terakhir, *Core Overload*, arena retak dan runtuh.
- **Tanda serangan:** setiap serangan didahului ancang-ancang yang terlihat dan terdengar. Di fase berikutnya, ancang-ancang dan jeda antar serangan makin singkat.
- **Tembakan horizontal:** seperti musuh lain, tembakan lurus boss hanya horizontal. Serangan area atau lontaran melengkung dicatat terpisah saat daftar serangannya dibuat.
- **Charge (jika ada):** boss terlalu tinggi untuk dilompati, jadi Charge berhenti saat menabrak penghalang atau dinding arena. Setelah menabrak, boss terdiam sesaat dan bisa diserang dengan aman. Penghalang di arena tidak bisa dihancurkan **(usulan)**. Aturan arena ada di 9.5.
- **Titik lemah:** aktif hanya saat boss terdiam, misalnya setelah Charge menabrak penghalang. Serangan yang mengenai titik lemah memberi damage tambahan (Tabel Data). Letaknya ditentukan bersama sprite boss di Level Design Document.
- **Tahan dorongan:** boss tidak terdorong oleh Amunisi Kejut dan tidak terhenti oleh serangan biasa, tetapi tetap menerima damage.
- **Damage sentuhan:** menyentuh tubuh boss memberi damage sentuhan Final Area (C.4).
- **Musuh yang dipanggil boss** (jika ada) tidak menjatuhkan item.
- **Setelah boss kalah:** timer berhenti, lalu cutscene ending diputar (3.5).

#### 5.3 Rintangan dan Puzzle

Sebagian rintangan aktif terus, dan sebagian aktif berselang dengan tanda peringatan sebelum aktif. Saat pemain respawn, semua rintangan kembali ke kondisi awal, kecuali rintangan yang dimatikan lewat puzzle, yang mengikuti kondisi puzzle-nya (A.8) **(usulan)**.

| Rintangan | Cara aktif | Efek | Bisa dihancurkan? |
| --- | --- | --- | --- |
| Duri | Aktif terus | Mengurangi HP dan mendorong pemain | Tidak |
| Lubang | Aktif terus | Pemain kehilangan 1 nyawa. Musuh yang jatuh langsung kalah | Tidak |
| Duri jatuh | Lempeng duri tergantung di bagian gedung yang runtuh dengan ujung menghadap ke bawah **(usulan)**. Dipicu saat pemain melewati titik di bawahnya. Debu dan kerikil berjatuhan sebagai tanda sebelum jatuh. Jatuh sekali, lalu hancur | Mengurangi HP | Tidak |
| Aliran listrik | Ada yang aktif terus (kabel putus, genangan air) dan ada yang berselang. Yang berselang memercik sebagai tanda sebelum aktif. Sebagian bisa dimatikan lewat puzzle | Mengurangi HP dan mendorong pemain | Tidak |
| Gas beracun | Ada kabut yang diam (aktif terus) dan semburan pipa yang berselang. Semburan didahului desis | Mengurangi HP terus-menerus selama pemain berada di dalam gas, tanpa dorongan dan tanpa kebal 1 detik | Tidak |
| Turret | Aktif saat pemain berada di jangkauannya dan terlihat. Menembak beruntun lurus horizontal, lalu jeda. Lampu merah menyala sebagai tanda | Setiap peluru mengurangi HP | Ya, selama aktif, dengan tembakan, melee, atau granat. Amunisi Listrik mematikannya sesaat (4.1). Turret yang mati (dimatikan lewat puzzle atau hanya hiasan) tidak menyerang dan tidak bisa dihancurkan |
| Platform bergerak | Bergerak bolak-balik di jalur tetap | Tidak melukai. Pemain ikut terbawa saat berdiri di atasnya | Tidak |

**Puzzle:**

Revisi 9 Desember 2026: puzzle menggantikan boss area sebagai syarat membuka pintu keluar, jadi setiap area, termasuk Ruined City, punya puzzle. Semua puzzle memakai interaksi yang sama (tuas, katup, panel, dan key item), sehingga tidak perlu sistem baru per level.

**Revisi 13 Desember 2026 malam:** puzzle di tabel ini dihapus dari Level 1–3, karena art map lama (tuas, barikade, gerbang rolling door, panel fuse, katup) tidak cocok dengan map baru. Untuk sementara pintu keluar Ruined City dan Abandoned Factory terbuka saat boss area kalah, dan pintu keluar Contaminated Zone langsung terbuka **(usulan)**; sejak 17 Desember 2026 pintu itu terbuka saat boss Level 3 SUBJECT-07 kalah. Puzzle baru menunggu art dari tim. The CORE Facility belum diubah.

| Area | Puzzle |
| --- | --- |
| Ruined City | Paling sederhana. Selamatkan NPC → dapat kunci gerbang → gerbang keluar kota terbuka. Ditambah 1 tuas untuk mengajarkan interaksi E |
| Abandoned Factory | Panel listrik. NPC memberi fuse → fuse dipasang di panel → listrik dari generator mengalir lewat kabel ke panel → pintu keluar terbuka. Ditambah tuas untuk mematikan aliran listrik di jalur |
| Contaminated Zone | Katup gas. NPC memberi keycard ruang katup → pemain memutar beberapa katup (cara kerjanya sama dengan tuas) → semburan gas yang menghalangi jalan keluar berhenti |
| The CORE Facility | Gabungan ketiganya sebelum arena boss final |

- Pintu keluar area tidak bisa dibuka tanpa menyelesaikan puzzle area itu.
- Key item dipakai otomatis saat pemain berinteraksi dengan pintu atau panel (4.3).
- Puzzle tidak punya batas waktu sendiri, tetapi timer area tetap berjalan.
- Susunan puzzle di setiap level ada di Level Design Document.

#### 5.4 NPC Penyintas (revisi 9 Desember 2026)

**Revisi 13 Desember 2026 malam:** NPC dihapus dulu dari Level 1–3, dan sprite craftpix Raider_3 dihapus. Aturan di bawah dipakai lagi saat sprite NPC baru dari tim siap.

- Setiap main level punya 1 NPC penyintas yang terjebak, misalnya di atap mobil atau di balik barikade, dan dikepung zombie. Sprite-nya craftpix Raider_3 (penyintas berpemukul bat). Warna bajunya berbeda di setiap level, karena setiap NPC adalah penyintas yang berbeda.
- **NPC ikut bertarung (revisi 9 Desember 2026, permintaan tim):** saat pemain mendekat (Tabel Data 12), zombie penjaga mulai menyerang NPC dan NPC membalas dengan bat di posisinya. Bat NPC lemah, jadi NPC tidak bisa menang sendirian. Zombie penjaga mengincar sasaran terdekat, NPC atau pemain.
- **NPC bisa mati**, tetapi hanya oleh cakaran zombie. Serangan pemain dan Soldier tidak mengenai NPC. HP NPC ada di Tabel Data 12.
- **NPC diselamatkan:** kalahkan semua zombie penjaga selagi NPC masih hidup, lalu berbicara dengan NPC (E). NPC memberi key item untuk puzzle area itu, misalnya kunci gerbang, fuse, atau keycard (5.3). Sebagai terima kasih, NPC yang selamat juga memberi **bonus 1 medkit** (Tabel Data 12, permintaan tim 9 Desember 2026). Jika storage atau tumpukan medkit penuh, medkit tetap dipegang NPC dan bisa diambil lagi (E), seperti sisa isi peti.
- **NPC gugur:** key item jatuh di tempat NPC (ikon di atas jasadnya) dan bisa diambil dengan E, jadi pemain tidak pernah buntu.
- Jika pemain mati sebelum key item diambil, zona penyelamatan kembali ke awal saat respawn: NPC hidup lagi dengan HP penuh, dan zombie penjaga muncul kembali. Checkpoint diletakkan tepat sebelum dan tepat sesudah zona penyelamatan.
- NPC tidak ikut berjalan bersama pemain. Ia bertahan di posisinya (di atas mobil, mesin, atau meja lab), dan zombie memanjat untuk mencakarnya.

### 6. User Interface (UI)

#### 6.1 Kontrol Pemain

Tangan kiri memegang keyboard untuk gerak dan aksi, tangan kanan memegang mouse untuk memilih sisi tembak, menembak, dan melee. Aksi yang paling sering dipakai (gerak, lompat, tembak, melee) berada di tombol yang paling mudah dijangkau.

| Aksi | Tombol |
| --- | --- |
| Bergerak kiri / kanan | A / D |
| Memanjat tangga naik / turun | W / S (revisi 13 Desember 2026). Di tangga miring, W di kaki tangga mulai naik; setelah itu A/D atau W/S (25 Desember 2026) |
| Lompat | Spasi |
| Bidik dan arah hadap (crosshair, revisi 14 Desember 2026) | Mouse |
| Tembak (5 arah ke kursor) | Klik kiri mouse (cadangan: J ke arah hadap; tahan W = atas, S = serong bawah/bawah) |
| Melee | Klik kanan mouse atau F |
| Reload | R |
| Lempar granat (ke arah kursor) | Q |
| Pakai medkit | C |
| Interaksi | E |
| Buang item | G (atau drag dengan mouse di inventory) |
| Ganti slot | 1 (melee), 2 (amunisi biasa), 3 (amunisi khusus; tekan lagi untuk berganti jenis) |
| Inventory | Tab |
| Pause | Esc |
| Lewati cutscene | Spasi |

*Pemetaan tombol masih usulan awal dan dapat berubah setelah playtest.*

**Uji tata letak terburuk:** jika pemain memakai laptop tanpa mouse, game tetap bisa dimainkan dengan keyboard saja. J menembak ke arah hadap karakter; menahan W membidik ke atas (serong atas sambil bergerak) dan S ke serong bawah (lurus bawah saat di udara) (revisi 13 Desember 2026). W dan S juga memanjat tangga jika pemain berdiri di depan tangga. Tanda tombol W atau S muncul di dekat tangga yang bisa dipakai (6.5). Melee memakai F. Granat (Q) dan medkit (C) berada dekat tombol gerak, jadi bisa ditekan bergantian dengan A/D tanpa melepas mouse. Tanpa mouse, granat dilempar ke arah hadap karakter **(usulan)**. Semua tombol dapat diubah di Settings. Tombol cadangan J masih **(usulan)**.

#### 6.2 Main Menu

- Latar reruntuhan kota pixel art dengan kabut dan logo Last Resistance.
- Tombol: Start Game, Ranking, Settings, Exit. Dipilih dengan mouse. Start Game mengarah ke Input Username, Pilih Karakter, lalu Pilih Arena (6.13) jika sudah ada progres.
- **Revisi 23 Desember 2026 (permintaan tim: tulisan dan desain lebih rapi):**
  - Tulisan tombol memakai bahasa Indonesia: **MULAI**, **RANKING**, **PENGATURAN**, **KELUAR** **(usulan)**. Fungsinya tetap; MULAI membuka Pilih Arena (6.13).
  - Tombol dipilih dengan mouse atau W/S, lalu klik atau Enter. Petunjuk tombol ada di kiri bawah.
  - Latar memakai kota Ruined City dengan api jendela dan bara yang bergerak. Logonya sama dengan layar pembuka (6.14).

#### 6.3 Input Username (dihapus 13 Desember 2026)

- Layar ini dihapus (permintaan tim). Start Game langsung membuka Pilih Arena (6.13). Progres dan Time Record memakai satu profil lokal **(usulan: "PEMAIN")**.

Aturan lama (tidak berlaku):

- Kolom teks dengan batas 10 karakter dan tombol Lanjut.
- Jika kolom kosong, tombol Lanjut tidak aktif dan muncul pesan "Username tidak boleh kosong".

#### 6.4 Pilih Karakter (dihapus 13 Desember 2026)

- Layar ini dihapus (permintaan tim). Karakter hanya Rex.

Aturan lama (tidak berlaku):

- Dua kartu karakter: Rex dan Kai. Setiap kartu menampilkan sprite, senjata (shotgun atau rifle), HP, serta skill dan kelebihannya.
- Kartu karakter yang sudah punya progres untuk username ini menampilkan arena terjauh yang sudah terbuka **(usulan)**.
- Klik kartu untuk memilih, lalu tombol Mulai.

#### 6.5 HUD (selama gameplay)

- **Kiri atas:** bar HP dan ikon nyawa (3).
- **Kanan atas:** timer area dan timer total.
- **Kiri bawah:** ikon senjata dengan tingkatnya, jenis amunisi aktif (biasa atau nama amunisi khusus), dan amunisi "isi magazine / cadangan" (misalnya 6 / 24).
- **Kanan bawah:** jumlah granat dan medkit **(usulan)**. Prototipe baru menampilkan jumlah granat (ikon + "x3"); medkit menyusul bersama storage.
- **Atas tengah:** bar HP dan nama boss final, hanya muncul saat pertarungan boss final.
- **Di sekitar karakter:** bar progres reload dan medkit **(usulan)**.
- **Penanda interaksi:** ikon tombol "\[E\]" muncul di atas peti, pintu, tuas, katup, panel, NPC, pickup, dan pintu Secret Mission saat pemain berada tepat di dekatnya. Bentuknya tutup tombol bergambar (revisi 23 Desember 2026), dan hurufnya ikut berubah jika tombol Interaksi diganti di Pengaturan.
- **Penanda tangga (25 Desember 2026, usulan):** tutup tombol W muncul saat Rex berdiri di kaki tangga (lurus maupun miring), dan S saat ia berdiri di ujung atasnya. Hilang selama memanjat.
- **Petunjuk tombol:** ~~di awal Ruined City, petunjuk singkat muncul untuk gerak, lompat, tembak, melee, dan interaksi, lalu hilang setelah pemain melakukan aksi itu.~~ **Revisi 14 Desember 2026 (permintaan tim): tutorial di bawah tengah layar** saat Ruined City dimulai, 5 halaman yang berganti sendiri (4 detik per halaman, **usulan**): Bergerak (gerak, lompat, panjat), Menembak (bidik mouse, tembak, isi peluru), Bertarung (pukul, granat, medkit), Lainnya (interaksi, inventory, jeda), dan Tujuan (kalahkan boss lalu masuk pintu KELUAR). Tombol yang tertulis mengikuti pengaturan kontrol. **Spasi melewati seluruh tutorial** (penekanan itu tidak membuat karakter melompat). Tutorial tampil satu kali setiap game dijalankan, jadi tidak muncul lagi saat mengulang area setelah Game Over **(usulan)**. Gameplay dan timer area tetap berjalan selama tutorial.
- **Petunjuk Soldier bantuan:** saat Soldier pertama kali memakai radio di Ruined City, teks "Kalahkan Soldier sebelum bantuan datang!" muncul satu kali.
- **Notifikasi singkat di tengah layar:** "storage penuh", "\[nama item\] penuh" **(usulan)**, "Senjata naik ke \[tingkat\]" **(usulan)**, "Pintu terkunci" saat puzzle belum selesai **(usulan)**, dan "Checkpoint".
- **Revisi 23 Desember 2026 (permintaan tim: lebih rapi), usulan:**
  - Kiri atas: potret, nama, HP, dan nyawa. Tulisan KRITIS! muncul saat HP menipis. Kanan atas: waktu area dan petunjuk \[ESC\] JEDA.
  - Kiri bawah: senjata dan amunisi. Saat magazine kosong, batang peluru diganti petunjuk \[R\] ISI ULANG. Kanan bawah: slot medkit dan granat dengan huruf tombolnya.
  - Kotak tutorial berada di antara panel senjata dan slot item, jadi tidak saling menutupi.
  - Nama tombol yang panjang dipendekkan di tempat sempit, misalnya SHIFT KIRI menjadi SHIFT dan klik tengah menjadi M3. Nama lengkapnya tetap tertulis di Pengaturan.

*(Posisi elemen HUD adalah usulan dan dapat diubah setelah playtest.)*

#### 6.6 Inventory (Tab)

- Panel yang menutupi sebagian layar. Game dan timer tetap berjalan.
- Saat inventory terbuka, klik kiri dipakai untuk memilih dan menyeret item, jadi pemain tidak bisa menembak. Pemain tetap bisa bergerak dengan keyboard **(usulan)**.
- **Loadout:** melee (permanen), senjata karakter dengan tingkatnya, slot 1 (amunisi biasa), dan slot 2 (amunisi khusus).
- **Storage:** grid 6 slot (2 × 3), setiap slot menampilkan ikon item dan jumlah tumpukan.
- **Key item:** baris terpisah di bawah storage, tidak memakai slot.
- **Aksi:** pilih item lalu tekan G, atau drag item keluar panel untuk membuangnya. Senjata tidak bisa dibuang.
- **Revisi 23 Desember 2026 (permintaan tim: lebih rapi), usulan:** panel dibagi tiga kolom, yaitu SENJATA, STORAGE, dan KEY ITEM (sekarang di kanan storage). Di bawahnya ada kotak keterangan berisi nama item terpilih, jumlahnya, dan cara memakai atau membuangnya, lalu petunjuk tombol buang, medkit, dan tutup.

#### 6.7 Pause (Esc)

- Layar diredupkan dan timer berhenti.
- Tombol: **Lanjutkan**, **Settings**, **Main Menu**.
- Revisi 14 Desember 2026 (desain tim): di bawah judul PAUSE tampil nama area dan waktu area saat ini; tombol terpilih bergaris oranye; petunjuk W/S pilih dan Esc lanjutkan.
- Memilih Main Menu memunculkan konfirmasi "Kemajuan di area ini akan hilang. Arena yang sudah terbuka tetap tersimpan. Lanjut?" **(usulan)**.
- Revisi 23 Desember 2026 (usulan): tombol Settings bertuliskan **PENGATURAN**. Kotak konfirmasi berjudul "KE MAIN MENU?" dengan tombol YA, KELUAR dan BATAL. Pilihan awalnya BATAL, dan keyboard hanya berpindah di antara dua tombol itu.

#### 6.8 Settings

- Bisa dibuka dari Main Menu dan menu Pause.
- **Audio:** volume musik dan volume efek suara.
- **Tampilan:** fullscreen atau windowed. Resolusi mengikuti layar laptop (Technical Specs).
- **Kontrol:** mengubah pemetaan tombol keyboard dan mouse, termasuk tombol tembak cadangan. Tersedia tombol untuk mengembalikan pengaturan default **(usulan)**.
- Revisi 23 Desember 2026 (permintaan tim: lebih rapi), usulan: layar ini berjudul **PENGATURAN** dengan tiga tab, yaitu AUDIO, TAMPILAN, dan KONTROL. A/D berpindah tab dan isinya langsung berganti. Setiap pengaturan audio dan tampilan punya keterangan satu baris. Daftar tombol dibagi dua kolom: GERAK DAN ITEM, serta SENJATA.

#### 6.9 Area Result

- Muncul di tiga area pertama saat pemain melewati pintu keluar area. Progres sudah tersimpan saat layar ini tampil. Di Final Area tidak ada Area Result: kemenangan atas The Commander langsung diikuti cutscene ending.
- Menampilkan nama area, waktu area (split time), total waktu sementara (hanya jika permainan dimulai dari Ruined City tanpa kembali ke Main Menu), apakah Secret Mission ditemukan, dan berapa kali Game Over terjadi di area itu. Jumlah Game Over tidak memengaruhi Ranking.
- Tombol: **Lanjut** ke area berikutnya dan **Main Menu** **(usulan)**.
- Revisi 14 Desember 2026 (permintaan tim): tombol LANJUT tanpa tulisan ENTER; diklik dengan mouse (Enter tetap bisa).
- Revisi 14 Desember 2026 (desain tim): nama area di bawah judul "AREA n SELESAI", baris berikon (waktu area, total sementara, Secret Mission, Game Over), dan kotak "Berikutnya" berisi gambar kecil serta nama area berikutnya. Tombol Main Menu belum dibuat (masih usulan).

#### 6.10 Game Over

- Muncul saat ketiga nyawa di satu area habis, dengan teks "GAME OVER" dan nama area.
- Timer area berhenti selama layar ini tampil dan kembali ke nol saat area diulang.
- Tombol: **Ulangi Area** (mulai dari awal area dengan kondisi saat pertama masuk) dan **Main Menu**.

#### 6.11 Ending

- Setelah cutscene CORE SYSTEM dihancurkan, layar ending menampilkan waktu total dan waktu setiap area.
- Tombol: **Lihat Ranking** dan **Main Menu**.
- Revisi 23 Desember 2026 (usulan): jika permainan tidak dimulai dari Ruined City, waktu total ditulis "--:--.--" dengan keterangan "Waktu total hanya dihitung bila mulai dari Ruined City."

#### 6.12 Ranking

- Tab atau pilihan: Ruined City, Abandoned Factory, Contaminated Zone, The CORE Facility, dan Total.
- Setiap tab menampilkan Top 10: peringkat, username, dan waktu terbaik. Kolom karakter yang dipakai **(usulan)**.
- Tab Total hanya berisi waktu dari permainan utuh yang dimulai dari Ruined City tanpa kembali ke Main Menu (A.8).
- Tombol Kembali ke Main Menu.
- Revisi 14 Desember 2026 (desain tim): tab aktif oranye, tab map yang belum terbuka bergembok, medali untuk peringkat 1–3, baris kosong "---", Esc kembali, A/D berpindah tab.

#### 6.13 Pilih Arena (revisi 9 Desember 2026)

- **Revisi 13 Desember 2026 (permintaan tim)**: muncul langsung setelah Start Game (menu map). Judul menampilkan jumlah map yang sudah terbuka, misalnya "1 DARI 4 MAP TERBUKA".
- Menampilkan 4 kartu arena: Ruined City, Abandoned Factory, Contaminated Zone, dan The CORE Facility. Arena yang sudah terbuka bisa dipilih. Arena yang belum terbuka tampil gelap dengan gembok dan tidak bisa dipilih.
- Setiap kartu menampilkan ciri khas arenanya, yaitu musuh baru, rintangan baru, puzzle, dan hadiah Secret Mission (9.3), agar perbedaan antar-level terlihat jelas.
- Memilih arena memulai arena itu dengan bekal yang tersimpan untuknya.
- Tombol **New Game** menghapus progres setelah konfirmasi "Progres akan dihapus. Time Record tetap tersimpan. Lanjut?", lalu memulai Ruined City (revisi 14 Desember 2026: tanpa cutscene pembuka; tombol N).
- Tombol **Kembali** ke Main Menu (Esc).
- **Revisi 14 Desember 2026 (desain tim "Pilih map"):** kartu berisi gambar kecil map, nomor (MAP 01), nama pendek, dan status: "SELESAI" + waktu terbaik, "BARU – belum dimainkan", atau gembok "Selesaikan map sebelumnya". Panel rincian map yang dipilih menampilkan subjudul, nama, **kesulitan** (1–4 tengkorak, **usulan**), **rekor** (waktu terbaik dari Time Record), dan **ruang rahasia ditemukan atau belum** (**usulan**: dicatat bersama progres arena saat area selesai), serta tombol MULAI. A/D memilih kartu, Enter memulai. Ciri khas arena tidak lagi tampil di kartu.
- **Revisi 23 Desember 2026 (permintaan tim: lebih rapi), usulan:** tiga kartu map memenuhi lebar layar dengan gambar yang lebih besar (bus kota, forklift, tabung lab). Tombol New Game bertuliskan **PERMAINAN BARU** (tombol N tetap). Kotak konfirmasinya memakai tombol YA, HAPUS dan BATAL dengan pilihan awal BATAL; kalimat konfirmasinya tidak berubah.

#### 6.14 Layar Pembuka dan Loading (revisi 22 Desember 2026, permintaan tim)

- Tampil satu kali saat game dibuka, sebelum Main Menu. Kembali ke Main Menu dari level, Pilih Arena, Ranking, atau Ending tidak menampilkannya lagi.
- Logo LAST RESISTANCE di atas kota yang hancur saat matahari terbenam, dengan bar loading, tulisan "MEMUAT", dan angka persen di bawahnya. Bar mengikuti proses muat Main Menu yang sebenarnya dan tidak pernah mendahuluinya.
- **Tampilan (revisi 23 Desember 2026, permintaan tim: layar pertama terlalu polos dan barnya terlalu kotak-kotak):**
  - Logo bergambar, bukan teks biasa: huruf tebal retak dan berlubang peluru, "LAST" jingga dan "RESISTANCE" putih. Kedua kata jatuh bergantian dengan getaran kecil, lalu sesekali dilewati kilau **(usulan)**.
  - Selama memuat, Rex berlari dari kiri ke arah matahari dan dikejar 4 zombie. Jarak larinya mengikuti isi bar. Setelah siap, Rex berbalik dan menembak zombie satu per satu **(usulan)**. Adegan ini hanya hiasan, tidak bisa dimainkan.
  - Bar berupa satu batang mulus berujung bulat, tanpa ruas: merah di kiri sampai kuning di kanan, dengan ujung menyala dan kilau yang bergerak **(usulan)**.
  - Jalan, kontainer, bus kota, dan tong api diambil dari map Ruined City. Bara api melayang di udara **(usulan)**.
- Setelah muatan siap, "MEMUAT" dan angka persen diganti "TEKAN TOMBOL APA SAJA". Tombol keyboard atau klik mouse langsung masuk ke Main Menu. Tekanan tombol sebelum muatan siap diabaikan.
- Tanpa ditekan, game masuk ke Main Menu sendiri setelah beberapa detik **(usulan)**.
- Pindah ke Main Menu dengan layar menggelap lalu terang lagi **(usulan)**. Selama transisi, tombol Main Menu belum bisa ditekan, supaya tekanan untuk melewati layar tidak ikut memilih Start Game.
- Tanpa cerita, narasi, dan musik. Hanya ada suara angin pelan dan tembakan Rex (suara rifle yang sama dengan di dalam game, lebih pelan), yang ikut hilang saat layar menggelap; musik Main Menu mulai saat Main Menu muncul **(usulan)**.
- Semua lama waktu ada di Tabel Data 13 **(usulan)**.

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
| Pemain (Rex dan Kai, craftpix Raider_1 dan Raider_2) | 64 px | 2 |
| NPC penyintas (sprite baru menyusul; craftpix Raider_3 dihapus 13 Desember 2026) | 64 px | 2 |
| Soldier (tiga jenis craftpix) | 64 px | 2 |
| Zombie Man (sprite ronde 2 buatan tim, 13 Desember 2026; Zombie Woman dan Wild Zombie tidak dipakai dulu) | Sekitar 64 px | 2 |
| Boss final (The Commander) | Paling tinggi 240 px (3,75× pemain, dua pertiga tinggi layar). Ukuran pastinya mengikuti sprite yang dipilih **(keputusan terbuka)** | ≤ 7,5 |
| Ikon item dan senjata di HUD dan inventory | 32 × 32 px | 1 |

Tinggi badan pada sprite craftpix sekitar 62–67 px di dalam frame 96 × 96 px (zombie) dan 128 × 128 px (raider dan Soldier), jadi cocok dengan tinggi pemain 64 px. Boss final dibatasi paling tinggi 7,5 tile agar tidak memenuhi layar dan pemain masih punya ruang untuk bergerak.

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

- Kilatan moncong senjata, jejak peluru, dan percikan saat peluru mengenai sasaran. Amunisi Listrik memakai sambaran listrik, sedangkan Amunisi CORE memakai sinar energi biru-cyan yang menembus musuh.
- Pukulan melee dan ledakan granat. Ledakan granat (pemain dan Soldier granat) memakai efek Explosion dari paket craftpix Soldier **(usulan)**.
- Karakter berkedip putih atau merah saat terkena serangan dan selama 1 detik kebal.
- Hentakan dan debu saat Amunisi Kejut mendorong musuh **(usulan)**.
- Kilau singkat pada senjata saat tingkatnya naik **(usulan)**.
- Tanda kemampuan tersembunyi musuh (5.1), ancang-ancang serangan boss, dan efek perpindahan fase.
- Benturan saat boss menabrak penghalang setelah Charge (jika boss final punya Charge).
- Tanda rintangan (5.3): debu sebelum duri jatuh, percikan sebelum listrik aktif, desis dan kabut sebelum gas menyembur, dan lampu merah sebelum turret menembak.
- Darah atau cairan mutasi sederhana yang tidak berlebihan **(usulan)**.
- Checkpoint berupa tiang atau suar yang menyala saat dilewati **(usulan)**, dan cahaya singkat saat peti dibuka.
- Retakan dan runtuhan arena saat Core Overload.

#### 7.5 Gaya UI

- Panel gelap semi-transparan dengan bingkai logam berkarat dan font pixel yang mudah dibaca **(usulan)**.
- Warna HUD: bar HP hijau yang berubah merah saat menipis, nyawa berupa ikon, amunisi dan timer berwarna putih, serta bar HP boss merah. Tata letaknya ada di 6.5.
- **Revisi 23 Desember 2026 (permintaan tim: tulisan dan UI/UX lebih rapi). Menggantikan dua butir di atas, mengikuti HUD kit tim:**
  - Panel ungu gelap dengan garis tipis, tanpa bingkai logam berkarat. Bar HP merah.
  - Jingga selalu berarti judul atau pilihan yang sedang disorot. Hijau berarti selesai atau ditemukan, merah berarti bahaya **(usulan)**.
  - Tiga huruf pixel buatan sendiri: tebal untuk label, tombol, dan angka; tipis untuk keterangan; besar untuk judul layar **(usulan)**. Semua tulisan memakai huruf besar dan tepat di kisi piksel, jadi tidak ada huruf yang kabur atau miring sebelah.
  - Susunan setiap layar menu sama: judul berikon di kiri atas, \[ESC\] KEMBALI di kanan atas, dan petunjuk tombol di bawah **(usulan)**.
  - Setiap tombol keyboard ditulis di dalam gambar tutup tombol. Untuk aksi permainan, hurufnya mengikuti tombol yang dipilih pemain di Pengaturan.
  - Semua layar menu bisa dipakai dengan mouse saja atau keyboard saja (di Inventory, item tetap dipilih dengan mouse). Kotak konfirmasi selalu mulai dari pilihan yang aman (BATAL).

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
- **Tembakan (revisi 23 Desember 2026, permintaan tim: suara menembak terasa aneh dan tidak cocok), usulan:**
  - Tembakan rifle Rex memakai rekaman AK-47 asli yang letupannya langsung terdengar. Ada 5 variasi, dan klip yang sama tidak pernah berbunyi dua kali berturut-turut.
  - Setiap sasaran punya suara kena sendiri: daging untuk zombie, rompi untuk Soldier, hantaman berat untuk boss, dan pecahan untuk tanah atau dinding. Zombie sesekali mengerang kesakitan.
  - Reload berbunyi per tahap sesuai gerakannya: magazine dilepas, magazine dipasang, lalu kokang. Reload yang batal punya suara sendiri.
  - Tembakan Rex selalu paling jelas. Tembakan Soldier, geraman zombie, dan suara boss dibuat lebih pelan supaya tidak menenggelamkannya.
  - Suara yang berbunyi bersamaan tidak boleh pecah: puncaknya ditahan pembatas otomatis (Tabel Data 15).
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
| Boss area | Satpam Mutan, Sang Jagal, dan SUBJECT-07 (revisi 22 Desember 2026) | Loop, cepat dan keras. Satu lagu untuk ketiga boss (disetujui 23 Desember 2026) |
| Final Boss | The Commander (boss final) | Cepat dan keras, makin intens saat Core Overload **(usulan)** |
| Cutscene | Cutscene pembuka dan cutscene ending | — |
| Jingle Area Clear | Layar Area Result | Pendek, tidak di-loop |
| Jingle Game Over | Layar Game Over | Pendek, tidak di-loop |

Aturan pergantian musik (revisi 22 Desember 2026, disetujui 23 Desember 2026):

- Musik boss mulai bersamaan dengan pertarungan. Musik area memudar lalu dijeda.
- Setelah boss kalah, atau pemain mati dan kembali ke checkpoint, musik area dilanjutkan dari tempat terakhir. Pertarungan ulang memulai musik boss dari awal.
- Musik berhenti saat jingle Area Clear dan Game Over.
- Keras-lembut setiap lagu disamakan supaya pergantian musik tidak mengagetkan (Tabel Data 14). Volume musik di Settings tetap mengatur semuanya.

#### 8.3 Efek Suara (SFX)

| Kelompok | Efek suara |
| --- | --- |
| Pemain | Langkah, lompat, mendarat, terkena serangan, mati, respawn |
| Senjata | Pukulan melee (per karakter), tembakan shotgun dan rifle, efek setiap amunisi khusus (hentakan Amunisi Kejut, sambaran Amunisi Listrik, sinar Amunisi CORE), reload mulai, selesai, dan batal, magazine kosong, ganti slot, senjata naik tingkat, lempar granat, ledakan granat |
| Item | Membuka peti, mengambil item, mengambil kit upgrade, membuang item, memakai medkit (proses), medkit selesai, medkit batal |
| Musuh | Suara khas zombie dan Soldier; serangan, terkena, dan mati; Wild Zombie menggeram dan mengamuk; Soldier memanggil bantuan lewat radio; Soldier granat menarik pin |
| NPC | Seruan minta tolong saat dikepung, ucapan terima kasih saat diselamatkan **(usulan)** |
| Boss | Ancang-ancang serangan, setiap jenis serangan, tabrakan Charge ke penghalang (jika ada), perpindahan fase, kalah, dan retakan arena saat Core Overload |
| Rintangan dan puzzle | Retakan sebelum duri jatuh, duri jatuh, percikan dan aliran listrik, desis dan semburan gas, turret menembak dan hancur, pintu dan gerbang terbuka, pintu terkunci, tuas, katup diputar, panel puzzle aktif, checkpoint aktif, masuk dan keluar pintu Secret Mission |
| UI | Hover dan klik tombol, buka dan tutup inventory, pause, notifikasi "storage penuh" dan "\[nama item\] penuh", mengetik username, memilih arena, arena terkunci |

Format file, penamaan, dan status aset audio ada di Art & Audio Guide.

### 9. Level Specs

Bagian ini berisi aturan yang berlaku untuk semua level. Peta segmen, letak musuh, peti, dan checkpoint, susunan Secret Mission, zona penyelamatan NPC, dan puzzle, serta pembagian serangan boss final per fase ada di Level Design Document.

#### 9.1 Metrik Gerak dan Ukuran Level

Tile 32 × 32 px dan tinggi pemain 2 tile (7.2). Semua angka adalah nilai awal dan dikunci setelah prototipe movement selesai.

| Metrik | Maksimal | Batas aman untuk jalur wajib |
| --- | --- | --- |
| Lompatan biasa: tinggi | 3 tile | 2 tile |
| Lompatan biasa: celah horizontal sambil bergerak | 4 tile | 3 tile |

- Jalur wajib dibuat dengan batas aman, bukan batas maksimal.
- Langit-langit di tempat pemain melompat minimal 5 tile di atas lantai (tinggi pemain 2 tile ditambah lompatan 3 tile), agar lompatan tidak terpotong.
- **Tembakan horizontal (revisi 9 Desember 2026):** musuh penembak di platform lain harus bisa dicapai, yaitu platform-nya paling tinggi 3 tile di atas pijakan pemain (bisa dikenai sambil melompat), atau ada jalan naik ke ketinggian yang sama. Pemain juga harus punya tempat berlindung dari tembakan horizontal, misalnya platform lebih rendah atau penghalang.

#### 9.2 Struktur Area dan Checkpoint

- Setiap area dibagi menjadi beberapa segmen. Setiap segmen mengajarkan atau menguji satu hal, dan segmen terakhir sebelum pintu keluar area (atau arena boss final) menggabungkan semua yang sudah dipelajari.
- Checkpoint diletakkan di awal segmen penting, tepat setelah pintu keluar Secret Mission (wajib, A.7), tepat sebelum dan sesudah zona penyelamatan NPC (5.4), dan tepat sebelum arena boss final.
- Setiap main level diakhiri peti persediaan lalu pintu keluar area yang terkunci sampai puzzle selesai (5.3).
- **Revisi 13 Desember 2026 (permintaan tim)**: checkpoint **bukan lagi batas satu arah**; pemain boleh kembali ke arah checkpoint sebelumnya. Pintu Secret Mission tetap diletakkan sebelum checkpoint wajibnya.
- Kondisi saat respawn mengikuti A.8.

#### 9.3 Isi Setiap Area

Jumlah musuh mengikuti C.4 dan hanya menghitung musuh di jalur utama, termasuk zombie di zona penyelamatan NPC, tanpa musuh Secret Mission dan Soldier bantuan. Peti biasa disediakan sekitar 1 untuk setiap 3 musuh: separuh di jalur utama dan separuh di tempat tersembunyi (atap, jalur atas, atau cabang). Secret Mission tidak berisi peti biasa, hanya peti amunisi khusus.

Revisi 9 Desember 2026: boss per area diganti puzzle, dan setiap level memperkenalkan musuh baru (ditebalkan).

**Revisi 13 Desember 2026 malam:** di game sekarang semua musuh varian di tabel ini diganti Zombie Man dan Soldier dasar di posisi yang sama, sedangkan NPC dan puzzle Level 1–3 dihapus (5.1, 5.3, 5.4). Tabel menunggu revisi tim.

| Area | Musuh jalur utama | Rintangan | Puzzle (5.3) | Peti biasa | Peti lain | Secret Mission (hadiah) | Akhir area |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Ruined City | 13: 8 **Zombie Man** dan 5 **Soldier dasar** **(usulan: 4 zombie tambahan di segmen S5b, di atas rumus C.4)** | Duri, lubang, duri jatuh, platform bergerak **(usulan, hanya di S5)** | Selamatkan NPC → kunci gerbang, ditambah 1 tuas | 4 | Peti Secret Mission, peti persediaan | Ruang Pemancar Radio Kota (Amunisi Kejut) | Gerbang keluar kota |
| Abandoned Factory | 12: **Zombie Woman**, Zombie Man, Soldier dasar, dan **Soldier cepat** | Platform bergerak, listrik, turret | NPC → fuse → panel listrik, ditambah tuas listrik | 5 | Peti Secret Mission, peti persediaan | Ruang Pompa B1 (Amunisi Listrik) | Pintu keluar pabrik |
| Contaminated Zone | 15: **Wild Zombie**, Zombie Woman, Zombie Man, Soldier cepat, dan **Soldier granat** di beberapa titik | Gas beracun dan bahaya lingkungan, ditambah rintangan sebelumnya | NPC → keycard → katup gas | 5 | Peti Secret Mission, peti persediaan | Lab Rahasia Proyek-07 (Amunisi CORE) | Pintu keluar laboratorium |
| The CORE Facility | 18: semua jenis musuh | Semua rintangan | Gabungan ketiga puzzle | 5 | Peti persediaan sebelum arena boss final | Tidak ada | Boss final The Commander |

Komposisi pasti setiap jenis musuh per area dicatat di Level Design Document.

#### 9.4 Secret Mission

- Pintu Secret Mission tidak ditandai langsung, tetapi didahului minimal 2 petunjuk lingkungan yang terlihat dari jalur utama, misalnya lampu yang masih menyala, kabel, catatan, radio, simbol, atau pintu yang mencurigakan **(usulan)**.
- Bentuk dan konsep setiap Secret Mission mengikuti A.7.
- Ruang peti di ujung Secret Mission tidak berisi musuh **(usulan)**, agar pemain bisa mengatur storage dengan aman, karena amunisi khusus memakai satu slot storage. Revisi 13 Desember 2026: ruang rahasia sekarang hanya satu ruang, jadi peti diletakkan di ujung jalur misi dan aman setelah 2 penjaganya dikalahkan **(usulan)**.
- Revisi 13 Desember 2026 **(usulan)**: key item pintu Secret Mission diletakkan di jalur atas atau cabang di level yang sama. Karena checkpoint bukan lagi batas satu arah, key item boleh berada setelah checkpoint (kunci palka Kota di menara jaga, letak dari paket map).
- Revisi 13 Desember 2026 **(usulan)**: peti amunisi khusus terkunci sampai semua objek misi di ruang itu selesai. Bahaya berselang di dalam ruang memakai angka listrik dan gas di Tabel Data 8. Misi Ruang Pompa B1 juga mematikan semburan uap.

#### 9.5 Arena Boss Final

- Hanya ada satu arena boss, di akhir The CORE Facility.
- Lebar minimal 40 tile (2 layar) dan datar, dengan ruang kosong di atas kepala pemain karena boss bisa setinggi 7,5 tile.
- Jika boss final punya serangan Charge, arena harus punya penghalang (mesin atau pilar) untuk berlindung, karena boss terlalu tinggi untuk dilompati (5.2). Penghalang harus jelas terlihat sebagai benda padat yang bisa dinaiki.
- Tidak ada lubang di arena boss **(usulan)**.
- Pintu arena tertutup saat pertarungan dimulai (2. Game Design Definitions). Setelah boss kalah, cutscene ending langsung diputar.

#### 9.6 Target Durasi (usulan)

- Jalur utama satu area tanpa Secret Mission: 5–8 menit untuk pemain baru.
- Secret Mission: tambahan 2–3 menit.
- Target ini dipakai saat playtest untuk memeriksa apakah level terlalu panjang atau terlalu pendek.
