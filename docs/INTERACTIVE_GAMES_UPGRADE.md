# Upgrade Interaktif DenzGames

Dokumen ini merangkum fitur source yang ditambahkan sebelum pengujian Unity 2022.3.74f1. UI utama dibuat saat runtime sehingga tidak membutuhkan penyuntingan scene manual.

## Fitur bersama

- Menu utama, pemilihan level/mode, pause, hasil permainan, dan progression lokal.
- Pengaturan volume, brightness, kualitas, fullscreen, resolusi, dan target FPS sesuai dukungan tiap game.
- Navigasi menu melalui mouse, keyboard, atau gamepad Legacy Input Manager.
- Tombol membuka semua konten dan reset progression lokal.
- Background menu original disimpan di `Assets/Resources/DenzGamesUI/` pada setiap project.

## Konten per game

- **Angry Birds Game:** lima tantangan, skor dan bintang, unlock berurutan, kemampuan burung kuning yang sudah berfungsi, restart dan level berikutnya.
- **Endless Runner:** Jalur Santai, Kota Padat, dan Kejar Malam; rekor per rute, total koin, progression berbasis skor, gamepad, pause, dan result screen.
- **Survival Shooter:** Latihan 3 wave, Bertahan 10 wave, Serbuan 20 wave, dan Tanpa Akhir; scaling musuh, skor, best wave, serta right-stick aim dan gamepad shooting.
- **PONG:** challenge ladder AI, unlock Easy/Normal/Hard, dua gamepad, kosmetik, statistik, resolution, dan target FPS.
- **Tower Defense:** campaign berbahasa Indonesia, difficulty Santai/Normal/Sulit, wave preview, unlock/reset campaign, pengaturan display, dan endless mode.

## Pengujian pengguna

1. Buka satu project pada Unity 2022.3.74f1 dan tunggu import serta API updater selesai.
2. Pastikan Console tidak memiliki compile error atau missing script.
3. Jalankan scene aktif dan uji menu, settings, gameplay, pause, hasil, restart, serta kembali ke menu.
4. Tutup dan buka kembali game untuk memastikan settings dan progression tersimpan.
5. Uji mouse/keyboard pada semua game. Uji gamepad gameplay pada PONG, Endless Runner, dan Survival Shooter.
6. Setelah satu game lolos, buat build Windows x64 baru ke `artifacts/unity-builds/`. Jangan menimpa standalone lama sebelum build baru diverifikasi.

Untuk Survival Shooter, cek menu utama dan Pengaturan di jendela 1280×720 dan 1024×768. Judul dan semua tombol harus terlihat. Bar HP dan skor harus muncul saat bermain serta tersembunyi saat menu atau layar hasil terbuka. Cek juga Pilih Mode dan Coba Lagi setelah scene dimuat ulang.

Standalone Survival Shooter 2.1.1 memuat DLL hotfix untuk menu dan HUD. Build ini masih memakai aset dan Input Manager bawaan, sehingga gamepad untuk membidik dan menembak serta gambar menu baru memerlukan build Unity penuh. Perilaku runtime tetap perlu dikonfirmasi dengan menjalankan game.
