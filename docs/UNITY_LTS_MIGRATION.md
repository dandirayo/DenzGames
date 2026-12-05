# Migrasi Unity 2022.3.74f1 LTS

Source lima game sudah disiapkan untuk migrasi ke **Unity 2022.3.74f1 LTS** (revision `f81e190e19ca`). Persiapan ini tidak menginstal atau menjalankan Unity Editor dan tidak mengubah `ProjectVersion.txt` secara manual. Unity harus melakukan konversi dan serialisasi asset saat project benar-benar dibuka.

## Batasan yang dipertahankan

- Built-in Render Pipeline; tidak ada konversi ke URP/HDRP.
- Legacy Input Manager; tidak ada migrasi ke Input System package.
- Target build Windows x64, Mono, non-Development.
- Migrasi release menunggu build 2022.3 yang sudah diuji. Hotfix DLL Survival Shooter 2.1.1 memakai runtime dan aset standalone yang sudah ada.
- Package yang tidak dipakai sudah dihapus dari manifest. `packages-lock.json` dibiarkan untuk diperbarui oleh Unity Package Manager saat import.

## Sebelum membuka project

1. Kerjakan di laptop non-kantor yang sudah memiliki versi Unity LTS yang diperlukan.
2. Pastikan perubahan source-preparation sudah di-commit dan working tree bersih.
3. Buat salinan/branch migrasi. Jangan mengerjakan dua project sekaligus.
4. Tutup Unity sebelum menjalankan tahap berikutnya.

Upgrade paling aman dilakukan bertahap melalui patch terakhir dari setiap jalur LTS:

```text
Unity 2018.3 project -> 2018.4 LTS -> 2019.4 LTS -> 2020.3 LTS
                    -> 2021.3 LTS -> 2022.3.74f1

Unity 2019.4 project -> 2020.3 LTS -> 2021.3 LTS -> 2022.3.74f1
```

Tower Defense, PONG, Angry Birds, dan Survival Shooter memakai jalur pertama. Endless Runner dimulai dari Unity 2019.4 dan memakai jalur kedua.

## Migrasi otomatis (jalankan nanti)

Script tidak menginstal Editor. Berikan lokasi `Unity.exe` yang sudah tersedia pada mesin migrasi:

```powershell
.\scripts\migrate-unity-projects.ps1 `
  -Project tower-defense `
  -Unity2018LtsPath 'C:\Program Files\Unity\Hub\Editor\2018.4.xf1\Editor\Unity.exe' `
  -Unity2019LtsPath 'C:\Program Files\Unity\Hub\Editor\2019.4.xf1\Editor\Unity.exe' `
  -Unity2020LtsPath 'C:\Program Files\Unity\Hub\Editor\2020.3.xf1\Editor\Unity.exe' `
  -Unity2021LtsPath 'C:\Program Files\Unity\Hub\Editor\2021.3.xf1\Editor\Unity.exe' `
  -Unity2022LtsPath 'C:\Program Files\Unity\Hub\Editor\2022.3.74f1\Editor\Unity.exe'
```

Ganti `xf1` dengan patch LTS terakhir yang tersedia. Ulangi per game. Gunakan `-Project all` hanya setelah setiap project berhasil dimigrasikan dan diuji sendiri-sendiri.

Script akan:

- menolak berjalan jika working tree tidak bersih;
- membuka project berurutan pada setiap versi LTS;
- mengizinkan API updater Unity;
- memeriksa scene aktif dan seluruh prefab dari missing script;
- memastikan `ProjectVersion.txt` sesuai setelah setiap tahap;
- menyimpan log di `artifacts/unity-migration/`.

Tambahkan `-BuildFinal` untuk membuat build Windows x64 setelah migrasi final. Hasil build masuk ke `artifacts/unity-builds/`, bukan menimpa build lama.

## Pemeriksaan manual di Unity 2022.3.74f1

Setelah script berhasil, buka project satu per satu dan periksa:

1. Console tidak memiliki compile error atau missing script.
2. Scene pada Build Settings benar dan dapat masuk Play Mode.
3. Input keyboard/mouse, audio, UI, navigasi musuh, skor, pause, dan main menu tetap berfungsi.
4. Material tidak berwarna magenta dan pencahayaan Built-in tetap sesuai.
5. Build Windows x64 berjalan dari folder baru.
6. Commit hasil konversi tiap game secara terpisah agar mudah ditinjau atau dikembalikan.

Jangan mengubah angka pada `ProjectVersion.txt` tanpa proses import Unity. Perubahan teks saja tidak mengonversi format asset, scene, prefab, package lock, atau pengaturan project.
