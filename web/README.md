# Arabicopoly WebGL — Vercel deployment

Folder ini disiapkan untuk hosting versi browser (Unity WebGL). APK Android tetap dibuat dari project Unity melalui Android Build Support.

## Export WebGL dari Unity

1. Buka project `Arabicopoly` di Unity.
2. Pastikan modul WebGL Build Support terpasang melalui Unity Hub > Installs > Add modules.
3. Buka `File > Build Profiles` (atau `Build Settings` pada versi editor tertentu).
4. Pilih Web, lalu Switch Platform.
5. Buka `Edit > Project Settings > Player > Web`.
6. Pada Publishing Settings, pilih **Compression Format: Disabled** untuk konfigurasi hosting paling sederhana.
7. Pastikan nama produk `Arabicopoly`.
8. Build ke folder `web/public` pada root repository.
9. Jika Unity menanyakan folder yang sudah berisi file, simpan/replace `index.html` placeholder dan pastikan folder `Build` hasil export ikut tersimpan.
10. Tes hasil build secara lokal melalui server lokal, bukan dengan membuka index.html langsung dari File Explorer.

> Catatan: Unity WebGL dan APK Android adalah dua target build berbeda. WebGL berjalan di browser desktop/mobile yang kompatibel; APK berjalan sebagai aplikasi Android native.

## Deploy lewat GitHub + Vercel

1. Buat repository GitHub baru, misalnya `arabicopoly`.
2. Upload seluruh isi repository, termasuk `Assets/Arabicopoly`, `.gitignore`, `README-ID.md`, dan folder `web`.
3. Di Vercel, pilih **Add New > Project**.
4. Import repository GitHub `arabicopoly`.
5. Pada Project Settings:
   - Root Directory: `web`
   - Framework Preset: `Other`
   - Build Command: kosong / Override off (static site)
   - Output Directory: `public`
   - Install Command: kosong / Override off
6. Deploy.
7. Setiap perubahan pada branch production (umumnya `main`) dapat memicu deployment otomatis setelah integrasi Git diaktifkan.

Vercel akan menayangkan file statis dari `web/public`. Setelah Unity WebGL diekspor ke folder tersebut dan commit dikirim ke GitHub, deployment berikutnya akan menayangkan game browser.

## Batas ukuran GitHub

GitHub menolak file tunggal lebih dari 100 MB pada Git biasa. Unity WebGL menghasilkan file `.wasm` dan `.data` yang bisa besar. Periksa ukuran setiap file sebelum commit. Jangan memasukkan `Library`, `Temp`, `Obj`, atau build Android ke repository. Jika file WebGL melampaui batas, gunakan penyimpanan artefak/object storage yang sesuai atau alur deploy Vercel CLI dari komputer; jangan memaksa file besar masuk Git biasa.

## Android APK tetap tersedia

Untuk APK:
- Kembali ke Unity Build Profiles.
- Pilih Android dan Switch Platform.
- Build APK seperti biasa.

Jangan menghapus atau mengganti isi `Assets/Arabicopoly` untuk menambahkan dukungan WebGL. Gunakan satu project Unity yang sama dan pilih target build sesuai kebutuhan.
