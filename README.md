# Ukkazu ToddlAR

Satu APK berisi banyak game AR untuk anak TK/toddler, dari Ukkazu Studio.
Kamera HP jadi latar ruangan, anak memutar badan mencari objek virtual,
lalu mengetuknya. Landscape, gyro + seret layar (tanpa ARCore, jadi jalan
di HP yang tidak mendukung ARCore).

> Ukkazu MonstAR adalah aplikasi terpisah dan **tidak** termasuk di sini.

## Game di dalamnya

1. **Tangkap Warna & Angka** — balon besar warna-warni melayang di ruangan.
   Instruksi sangat besar di layar: "Ketuk balon MERAH!" atau "Mana angka 3?".
   Mode Warna (merah, biru, kuning, hijau, ungu, oranye, pink, putih, hitam),
   Mode Angka 1–10, atau Campur. Tanpa kalah, tanpa timer: salah ketuk hanya
   balon bergoyang + "Coba lagi ya"; benar dapat confetti, melodi gembira,
   pujian, dan bintang. Tiap 5 benar ada perayaan + stiker hewan.
2. **Ukkas Cari Bintang** — segera hadir (kartu di hub, belum bisa diklik).
3. **Hewan Jinak Ukkas** — segera hadir (kartu di hub, belum bisa diklik).

Ukkas si tupai syal merah jadi pemandu di hub dan di sudut layar game anak.

## Cara main

- Buka aplikasi, pilih kartu game besar di layar hub.
- Pertama kali muncul kartu keamanan untuk orang tua.
- Pilih mode (Warna / Angka / Campur), lalu anak memutar badan/HP pelan-pelan
  mencari balon, dan mengetuk balon yang diminta.
- Seret layar juga bisa untuk memutar pandangan (mis. di editor/tanpa gyro).
- Tombol **RUMAH** dan **ORANG TUA** harus **ditahan 2 detik** supaya tidak
  kepencet anak. Pengaturan orang tua: mode, jumlah pilihan balon (2/3/4),
  suara nyala/mati, keluar ke hub.
- Pengaturan bersama di hub: suara dan getar.

Suara memakai melodi/nada sintesis + teks instruksi sangat besar. TTS offline
tidak bawaan Unity Android, jadi versi ini tidak memakai suara narator.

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
   `Enter<...>Game()` (dari kartu hub), update per frame bila perlu
   (dipanggil dari `Update` saat game aktif), dan cleanup saat kembali ke hub.
3. Tambahkan satu kartu di `BuildHub()`
   (`Assets/Scripts/Hub/UkkazuToddlAR.cs`) yang memanggil `Enter<...>Game()`.
4. Pakai fondasi bersama: `PlayerCamera`, gyro/seret, `MakeText/MakeButton/
   MakePanel/MakeBox`, `Sprites`, `MakeMascot`, `Play/PlayMelody`, pengaturan
   suara/getar bersama. Simpan pengaturan per game dengan prefix PlayerPrefs
   sendiri (mis. `ToddlAR<NamaGame>...`).
5. Aturan game anak tetap: tanpa kalah/timer/hukuman, tombol sangat besar,
   teks sangat besar, tombol keluar/orang tua ditahan 2 detik.

## Lisensi

Kode dan aset prosedural dibuat untuk Ukkazu Studio. Tidak ada aset berbayar
atau aset pihak ketiga di project ini; semua visual (balon, bintang, maskot
Ukkas, ikon) digambar prosedural dari kode, suara disintesis dari kode.
