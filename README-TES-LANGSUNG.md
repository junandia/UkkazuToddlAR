# Ukkazu ToddlAR — Daftar Cek Tes Langsung

Tes fisik pertama (2026-12-24) menemukan balon/karakter pink magenta
polos dan tidak bisa diklik: shader bawaan `Standard` ter-strip dari
build. Sudah diperbaiki dengan shader sendiri di `Assets/Resources/`
(ToddlARUnlit/ToddlARTransparent) + area ketuk balon diperbesar +
riple bintang tiap ketukan terbaca. Verifikasi ulang sesudah pull:

- [ ] Balon berwarna sesuai namanya (merah benar merah), wajah senyum
      dan tali tampil, bukan lingkaran pink polos.
- [ ] Ukkas/Momo/Boni/hewan tampil utuh berwarna, bukan oval pink.
- [ ] Ketuk balon/karakter/bintang: riak bintang kuning muncul di
      titik ketuk dan game merespons (benar/salah/ketemu).

Setelah clone/pull repo ini:

1. Buka folder project di Unity 6.7, tunggu kompilasi (Console bersih?).
   Scene `Assets/Scenes/Main.unity` terbuka otomatis. Kalau yang tampil
   scene "Untitled", klik dua kali `Assets/Scenes/Main.unity` sekali;
   dialog "Scene(s) Have Been Modified - Untitled" pilih **Don't Save**
   (scene kosong bawaan, tidak perlu disimpan). Sesudah Main terbuka,
   dialog itu tidak muncul lagi.
2. Sekali di awal: **Ukkazu > Siapkan Project Android**.
3. Colok HP (USB debugging), **File > Build And Run**. Izinkan kamera.

## Hub

- [ ] Aplikasi terbuka landscape, layar hub "UKKAZU ToddlAR" tampil,
      kamera ruangan jadi latar, maskot Ukkas terlihat.
- [ ] Enam kartu game tampil dalam kisi 3 x 2 dan semuanya bisa diklik:
      Tangkap Warna & Angka, Ukkas Cari Bintang, Tangkap Huruf,
      Hijaiyah Terbang, Musik Bintang, Hewan Jinak Ukkas.
- [ ] Tombol SUARA/GETAR di hub berubah dan tersimpan setelah aplikasi
      ditutup-dibuka lagi.
- [ ] Pertama masuk game mana pun: kartu keamanan orang tua tampil
      sekali, tombol SIAP, MULAI! lanjut ke game yang dipilih; kunjungan
      berikutnya langsung masuk game.
- [ ] Di semua game: tombol RUMAH ketuk biasa tidak keluar, tahan
      2 detik kembali ke hub; tombol ORANG TUA tahan 2 detik membuka
      panel orang tua (suara, keluar ke hub, tutup bekerja).

## Tangkap Warna & Angka

- [ ] Pilih WARNA: instruksi besar "Ketuk balon ...!" + lingkaran warna,
      balon besar melayang di depan-samping (putar badan mencarinya).
- [ ] Ketuk balon benar: confetti, melodi, pujian, bintang bertambah.
- [ ] Ketuk balon salah: balon bergoyang, "Coba lagi ya", tanpa hukuman.
- [ ] Pilih ANGKA: "Mana angka N?", angka besar terbaca di balon.
- [ ] Pilih CAMPUR: soal warna dan angka bergantian.
- [ ] Tiap 5 benar: perayaan stiker hewan tampil lalu lanjut main.
- [ ] Panel orang tua game ini: ganti mode, jumlah pilihan 2/3/4.

## Ukkas Cari Bintang

- [ ] Instruksi "Di mana Ukkas?" dan Ukkas tidak langsung terlihat;
      panah teks menunjukkan putar kiri/kanan, nada petunjuk makin
      cepat saat arah makin dekat.
- [ ] Putar badan sampai Ukkas terlihat (kilau bintang mengelilinginya,
      syal merah terlihat), teks berubah "Di depanmu! Ketuk dia!".
- [ ] Ketuk Ukkas: melompat gembira, confetti, bintang bertambah,
      ronde berikutnya Momo, lalu Boni, apel merah, bola biru,
      bintang emas bergantian.

## Tangkap Huruf

- [ ] Instruksi "Ketuk huruf X!", huruf besar terbaca di balon.
- [ ] Awal hanya vokal + huruf mudah; sesudah beberapa benar huruf
      baru mulai muncul.
- [ ] Ketuk benar: pujian contoh benda ("B untuk Bola!"), bintang naik.
- [ ] Ketuk salah: balon bergoyang, "Coba lagi ya".

## Hijaiyah Terbang

- [ ] Instruksi nama Latin "Ketuk huruf Ba!" dan glyph huruf yang
      dicari tampil di lingkaran kecil kiri banner.
- [ ] Glyph Arab di balon tampil benar bentuk hurufnya (bukan kotak,
      bukan huruf terbalik/terpotong) — cek beberapa huruf: Alif, Ba,
      Jim, Sin, Ain, Mim, Ya.
- [ ] Awal hanya kelompok huruf pertama; bertambah bertahap.
- [ ] Ketuk benar: nama huruf + pujian, bintang bertambah.

## Musik Bintang

- [ ] Delapan bintang warna-warni melayang mengelilingi; ketuk bintang
      mengeluarkan nada, bintang berdenyut memutih, kilau beterbangan.
- [ ] Musik latar hub diam selama game ini (nada anak jelas terdengar).
- [ ] Tombol IKUTI NADA UKKAS: 3 bintang menyala bergantian dengan
      nada, lalu "Sekarang giliranmu!".
- [ ] Meniru urutan benar: perayaan + bintang bertambah, urutan baru.
- [ ] Salah urutan: "Dengarkan lagi ya", petunjuk diulang, tanpa hukuman.
- [ ] Tombol MAIN BEBAS kembali ke mode bebas.

## Hewan Jinak Ukkas

- [ ] Kucing tampil di depan, apel melayang di samping; instruksi
      "Ketuk apel, beri makan kucing!".
- [ ] Ketuk apel: apel terbang ke kucing, kucing melompat menari,
      hati beterbangan, suara lucu, apel baru muncul.
- [ ] Ketuk/usap kucing: senang dielus, hati beterbangan.
- [ ] Sesudah 3 kali makan: "kenyang dan senang", lanjut kelinci Boni,
      lalu anak ayam bergantian.
- [ ] Tombol HEWAN LAIN mengganti hewan langsung.

## Umum

- [ ] Seret layar memutar pandangan; ketukan singkat mengetuk objek
      (seretan tidak dianggap ketukan).
- [ ] Musik latar lembut di hub/game lain; mati saat suara dimatikan.
- [ ] Objek tidak menuntut anak berlari; cukup memutar badan pelan.
- [ ] Kembali ke hub dari game mana pun tidak menyisakan objek game
      sebelumnya melayang di hub.
- [ ] Tidak ada iklan/pembelian; tidak ada sisa monster/senjata/
      multiplayer di aplikasi ini.

Kalau ada yang aneh, kirim screenshot + langkah kejadiannya.
