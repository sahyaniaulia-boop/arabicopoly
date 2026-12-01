# ARABICOPOLY — Starter Kit Unity (Greybox MVP)

Paket ini adalah starter kit kode dan data untuk diimpor ke proyek Unity baru.
Ini **belum** merupakan game final atau APK siap instalasi. Scene prototype dibuat melalui menu Editor.

## 1. Instalasi Unity

1. Instal Unity Hub: https://unity.com/download
2. Dari Unity Hub > Installs > Install Editor, pilih rilis **Unity 6 LTS** yang ditandai LTS.
3. Pada pilihan Modules, centang:
   - Android Build Support
   - Android SDK & NDK Tools
   - OpenJDK
   - Microsoft Visual Studio Community (jika belum tersedia)
4. Tunggu instalasi selesai.
5. Buka Unity Hub > Projects > New project.
6. Pilih template **3D (URP)**.
7. Nama proyek: `Arabicopoly`.
8. Lokasi disarankan: `D:\UnityProjects\Arabicopoly` (atau folder lain dengan ruang kosong memadai).
9. Klik Create project.

Dokumentasi Android Unity:
https://docs.unity3d.com/Manual/android-sdksetup.html

## 2. Impor starter kit

1. Ekstrak ZIP ini.
2. Salin folder `Assets/Arabicopoly` dari paket ke folder `Assets` pada proyek Unity baru.
3. Kembali ke Unity Editor dan tunggu proses import/compile.
4. Pastikan tidak ada error merah pada Window > General > Console.

## 3. Buat scene prototype

1. Di Unity, pilih menu `Arabicopoly > Create Prototype Scene`.
2. Unity membuat `Assets/Arabicopoly/Scenes/BoardGame.unity`.
3. Buka scene tersebut jika belum terbuka.
4. Tekan tombol Play.
5. Prototype menampilkan papan greybox 28 petak, pion pemain, tombol Roll Dice, Next Turn, dan soal.

Catatan:
- Prototype memakai IMGUI agar starter dapat langsung diuji tanpa setup Canvas manual.
- Ini sengaja merupakan greybox. Art 3D, animasi, Canvas UI, RTL typography, properti, AI, dan laporan guru dikembangkan setelah loop inti stabil.
- Pengaturan jumlah pemain dan kelas ada pada komponen `ArabicopolyPrototype` di GameObject `Arabicopoly_Game` pada Inspector.

## 4. Struktur isi

- `Scripts/Runtime`: logika gameplay, bank soal, player, save.
- `Scripts/Editor`: pembuat scene prototype.
- `Resources/Questions/questions.json`: contoh bank soal 12 item.

Format JSON dibungkus dalam objek:
`{ "questions": [ ... ] }`

Kategori yang dipakai:
- `mufradat`
- `qawaid`
- `qiraah`
- `hiwar`

Grade:
- 7
- 8
- 9

`correctAnswer` adalah indeks array mulai dari nol.

## 5. Build APK Android

Setelah prototype berjalan di Editor:

1. Buka `File > Build Profiles` (pada beberapa versi/konfigurasi lama: `File > Build Settings`).
2. Pilih Android lalu klik `Switch Platform`.
3. Pastikan Android Build Support, SDK & NDK Tools, dan OpenJDK sudah terpasang.
4. Buka `Edit > Project Settings > Player`.
5. Pada Android:
   - Company Name: `Arabicopoly Studio`
   - Product Name: `Arabicopoly`
   - Package Name: `com.yourstudio.arabicopoly` (ganti `yourstudio` dengan identitas pengembang yang kamu gunakan).
   - Orientation: Landscape Left atau Auto Rotation yang dibatasi landscape.
6. Untuk uji perangkat, gunakan Scripting Backend IL2CPP atau Mono sesuai target dan kompatibilitas; konfigurasi default Unity dapat dipakai untuk build uji awal.
7. Kembali ke Build Profiles, pilih Android.
8. Pastikan `Build App Bundle (Google Play)` tidak dicentang jika ingin APK biasa.
9. Klik Build, pilih folder `Builds/Arabicopoly.apk`.
10. Pindahkan APK ke ponsel Android dan instal. Jika diminta, izinkan instalasi dari sumber tersebut.

Untuk memasang langsung melalui USB:
- Aktifkan Developer Options dan USB debugging pada ponsel.
- Sambungkan ponsel ke PC.
- Pastikan perangkat terdeteksi.
- Pilih Build And Run jika tersedia.

## 6. Jika Android tidak muncul

Unity Hub > Installs > ikon gear pada Unity Editor > Add modules:
- Android Build Support
- Android SDK & NDK Tools
- OpenJDK

Setelah instalasi, restart Unity Editor.

## 7. Batasan prototype awal

Yang sudah disediakan:
- Papan 28 petak dibuat otomatis.
- Pion 1–4 pemain lokal.
- Dadu dan gerakan waypoint.
- Giliran pemain.
- Soal acak per kategori dan kelas.
- Reward koin dan XP.
- Save lokal JSON.

Belum termasuk:
- Model karakter dan lingkungan final.
- Animasi dadu dan karakter.
- UI Canvas final.
- Pembelian/upgrade properti dan biaya sewa.
- AI lawan.
- Audio pengucapan.
- Arabic RTL shaping.
- 300 soal tervalidasi guru.
- Dashboard guru dan ekspor laporan.

## 8. Troubleshooting

**Menu Arabicopoly tidak muncul**
- Pastikan file `ArabicopolySceneBuilder.cs` berada di folder `Scripts/Editor`.
- Pastikan tidak ada error kompilasi pada Console.
- Tunggu Unity selesai import.

**Soal tidak ditemukan**
- Pastikan file ada di `Assets/Arabicopoly/Resources/Questions/questions.json`.
- Pastikan nama file `questions.json`.
- Pastikan JSON valid dan memiliki properti `questions`.

**Build Android gagal**
- Periksa Android Build Support, SDK & NDK, dan OpenJDK di Unity Hub.
- Buka Edit > Preferences > External Tools dan pastikan opsi instalasi Unity tercentang.
- Periksa Console dan catat pesan error pertama.

**Pion tidak bergerak / scene kosong**
- Pastikan scene dibuat melalui menu Arabicopoly > Create Prototype Scene.
- Tekan Play setelah scene selesai dibuat.
- Periksa Console untuk exception.

## 9. Tahap berikutnya

Setelah greybox berjalan, lanjutkan:
1. Canvas UI landscape yang responsif.
2. Model 3D dan animasi karakter.
3. World map empat wilayah.
4. Kartu soal dengan RTL yang benar.
5. Sistem properti dan ekonomi.
6. Evaluasi belajar per kompetensi.
7. Uji coba dengan guru dan siswa MTs/SMP.
