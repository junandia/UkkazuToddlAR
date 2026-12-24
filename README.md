# Ukkazu ToddlAR

Satu APK berisi banyak game AR untuk anak TK/toddler, dari Ukkazu Studio.
Kamera HP jadi latar ruangan, anak memutar badan mencari objek virtual,
lalu mengetuknya. Landscape, gyro + seret layar (tanpa ARCore, jadi jalan
di HP yang tidak mendukung ARCore).

> Ukkazu MonstAR adalah aplikasi terpisah dan **tidak** termasuk di sini.

## Game di dalamnya

Enam game dalam kisi kartu besar di layar hub, semuanya bisa dimainkan.
Semua tanpa kalah, tanpa timer, tanpa hukuman: salah hanya "Coba lagi ya".

1. **Tangkap Warna & Angka** — balon besar warna-warni melayang di ruangan.
   Instruksi sangat besar: "Ketuk balon MERAH!" atau "Mana angka 3?".
   Mode Warna (merah, biru, kuning, hijau, ungu, oranye, pink, putih, hitam),
   Mode Angka 1–10, atau Campur. Benar dapat confetti, melodi gembira,
   pujian, dan bintang. Tiap 5 benar ada perayaan + stiker hewan.
2. **Ukkas Cari Bintang** — Ukkas bersembunyi di sekeliling ruangan, anak
   memutar badan mencarinya dibantu kilau bintang, panah arah, dan nada
   petunjuk yang makin cepat saat makin dekat. Ketemu, ketuk dia: Ukkas
   melompat gembira memberi bintang. Ronde berikutnya bergantian Momo,
   Boni, apel merah, bola biru, dan bintang emas.
3. **Tangkap Huruf** — balon huruf A–Z, instruksi "Ketuk huruf B!". Mulai
   dari vokal + huruf mudah, huruf baru terbuka bertahap. Benar: contoh
   benda berawalan huruf itu ("B untuk Bola!").
4. **Hijaiyah Terbang** — balon huruf hijaiyah (Alif, Ba, Ta, … Ya),
   instruksi nama huruf tampil Latin supaya orang tua bisa membimbing
   ("Ketuk huruf Ba!"; ح dibaca "Ha", ه dibaca "ha kecil"). Kelompok
   huruf bertambah bertahap. Glyph Arab **bukan** teks font perangkat
   (font bawaan Unity/Android tidak menjamin shaping RTL, bisa jadi
   kotak): glyph digenerate jadi tekstur dari font Noto Naskh Arabic
   Bold (SIL Open Font License 1.1) bentuk huruf isolasi, lalu ditanam
   sebagai base64 di `Assets/Scripts/HijaiyahTerbang/HijaiyahGlyphs.cs`,
   jadi bentuk huruf selalu benar dan sama di semua HP.
5. **Musik Bintang** — delapan bintang nada pentatonik melayang
   mengelilingi anak. Mode bebas: ketuk bintang, nada selalu enak
   didengar, bintang berdenyut dan berubah warna. Tombol **IKUTI NADA
   UKKAS**: Ukkas menyanyikan 3 nada (bintang menyala), anak meniru;
   salah tidak dihukum, petunjuk diulang lembut. Selesai dapat bintang.
6. **Hewan Jinak Ukkas** — anak hewan lucu (kucing, kelinci Boni, anak
   ayam) datang mendekat. Ketuk apel untuk memberi makan (apel terbang
   ke hewan, hewan melompat menari, hati beterbangan), ketuk/usap hewan
   untuk mengelus. Tiga kali makan = kenyang dan senang, lanjut hewan
   berikutnya. Tanpa skor; hati terkumpul sebagai tanda sayang.

Ukkas si tupai syal merah jadi pemandu di hub dan di sudut layar game.
Karakter (Ukkas, Momo berkacamata bulat, Boni, hewan, apel, bola,
bintang) semua prosedural dari kode, tanpa aset pihak ketiga.

## Cara main

- Buka aplikasi, pilih kartu game besar di layar hub (6 kartu).
- Pertama kali masuk game mana pun muncul kartu keamanan orang tua sekali.
- Anak memutar badan/HP pelan-pelan mencari objek, lalu mengetuknya.
  Seret layar juga bisa untuk memutar pandangan (mis. di editor/tanpa gyro).
- Tombol **RUMAH** dan **ORANG TUA** di semua game harus **ditahan
  2 detik** supaya tidak kepencet anak. Panel orang tua: pengaturan
  khusus game (mis. jumlah pilihan balon), suara nyala/mati, keluar ke hub.
- Pengaturan bersama di hub: suara dan getar.
- Tanpa iklan dan tanpa pembelian di area anak.

Suara memakai melodi/nada sintesis + teks instruksi sangat besar. TTS offline
tidak bawaan Unity Android, jadi versi ini tidak memakai suara narator;
orang tua membacakan instruksi adalah bagian dari desain main bersama.

## Keamanan anak

- Main di ruangan lapang, jauh dari tangga dan barang pecah belah.
- Orang tua mendampingi selama bermain.
- Anak cukup memutar badan pelan-pelan, tidak perlu berlari.
- Berhenti bila anak pusing atau lelah. Sesi bebas, tidak ada hukuman kalah.

## Cara build

- Unity **6.7 (6000.7.1f1)** + Android Build Support (OpenJDK, Android SDK & NDK).
- Buka folder project ini di Unity Hub, tunggu kompilasi selesai.
- Sekali di awal: menu **Ukkazu > Siapkan Project Android**
  (company Ukkazu Studio, package id `id.ukkazu.toddlar`, landscape,
  min API 24, Input System saja).
- Colok HP (USB debugging), lalu **File > Build And Run**, atau
  **Ukkazu > Build APK Tes** untuk membuat file APK.
- Izinkan kamera saat aplikasi pertama dibuka.

Tidak perlu menyusun scene/prefab/UI manual: semua dibuat dari kode
(bootstrap otomatis). Scene `Assets/Scenes/Main.unity` hanya wadah kosong.

## Cara menambah game baru

Struktur kode dibuat modular supaya game berikutnya tinggal menambah modul:

1. Buat folder `Assets/Scripts/<NamaGame>/` berisi file C# dengan
   `public partial class Hub` di namespace `UkkazuToddlAR`
   (contoh: `Assets/Scripts/TangkapWarnaAngka/TangkapWarnaAngka.cs`).
2. Modul menyediakan: `Build<...>UI()` (dipanggil sekali dari `Awake`),
   `Enter<...>Game()` (dari kartu hub, bungkus dengan `EnterWithSafety`),
   update per frame bila perlu (dipanggil dari `Update` saat game aktif),
   dan cleanup saat kembali ke hub (dipanggil dari `ShowHub`).
3. Tambahkan satu kartu di `BuildHub()`
   (`Assets/Scripts/Hub/UkkazuToddlAR.cs`) yang memanggil `Enter<...>Game()`.
4. Pakai fondasi bersama (`Assets/Scripts/Shared/ToddlARShared.cs`):
   `MakeGameHud` (banner instruksi + bintang + tombol tahan RUMAH/ORANG
   TUA), `OpenParentSettings`, `DetectTapGeneric`, `FindBalloonAt`,
   `TapHitsObject`, `AnimateBalloons/UpdateConfetti/SpawnConfetti/
   SpawnHearts`, `MakeCharacter` (Ukkas/Momo/Boni/kucing/ayam/apel/bola/
   bintang prosedural), `OrbitPos/CamYaw`, `Play/PlayMelody`. Simpan
   pengaturan per game dengan prefix PlayerPrefs sendiri
   (mis. `ToddlAR<NamaGame>...`).
5. Aturan game anak tetap: tanpa kalah/timer/hukuman, tombol sangat besar,
   teks sangat besar, tombol keluar/orang tua ditahan 2 detik.

## Lisensi

Kode dan aset prosedural dibuat untuk Ukkazu Studio. Semua visual (balon,
bintang, karakter Ukkas/Momo/Boni/hewan, ikon) digambar prosedural dari
kode, suara disintesis dari kode. Satu-satunya pengecualian: tekstur glyph
huruf hijaiyah digenerate dari font Noto Naskh Arabic Bold berlisensi
SIL Open Font License 1.1 (bebas dipakai dan disebar, termasuk komersial);
font-nya sendiri tidak ikut disebar, hanya gambar huruf hasil generate
yang tertanam di kode.
