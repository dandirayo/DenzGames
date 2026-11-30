# Tower Defense 2.0

Game tower defense 2D dengan campaign lima level dan mode endless. Source Unity yang sebelumnya hanya tersimpan dalam ZIP kini tersedia di `towerdefense_fileproject/` tanpa cache `Library`, `Temp`, atau `obj`.

## Fitur

- Lima level campaign: Garden Gate, Crossroads, Twin Paths, Night Siege, dan Final Fortress.
- Wave terstruktur, base health, victory/defeat, serta boss dengan fase kedua.
- Lima tower: Rapid, Sniper, Bomb, Frost, dan Support.
- Upgrade dua tier, sell 70%, pilihan target First/Closest/Strongest, dan indikator jangkauan.
- Ekonomi koin, reward kill, bonus wave, serta progression maksimal tiga bintang per level.
- Main menu, level selection, endless mode, pause, kecepatan 1x/2x, volume, brightness, fullscreen, dan kualitas grafik.
- Difficulty Santai/Normal/Sulit, wave preview, resolusi, target FPS, buka semua level, dan reset progression.
- Nama campaign serta UI utama tersedia dalam Bahasa Indonesia dengan artwork peta strategi original.
- Save JSON di `Application.persistentDataPath` dengan recovery jika file rusak.

## Kontrol

- Drag tower dari panel bawah ke slot placement.
- Klik tower yang sudah dipasang untuk upgrade, mengganti target, atau menjualnya.
- Gunakan tombol Start Wave, Speed, dan Pause pada HUD.
- Tekan `Esc` untuk pause atau melanjutkan permainan.

## Source dan build

- Source saat ini tetap kompatibel dengan Unity 2018.3.3f1 agar build lama bisa diperbarui tanpa instalasi Editor tambahan.
- Scene aktif: `Assets/Scenes/SampleScene.unity`.
- Build Windows tersimpan di `towerdefense_standalone.zip` dan dijalankan melalui launcher DenzGames.
- Migrasi final serta reserialisasi aset ke Unity 2022.3.74f1 LTS memerlukan Unity Editor dan belum boleh diklaim selesai hanya dengan mengubah `ProjectVersion.txt`.
