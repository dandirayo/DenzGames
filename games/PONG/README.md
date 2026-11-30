# PONG 2.0

PONG 2.0 adalah pembaruan game arcade dua paddle dengan main menu, lawan komputer, pilihan tema, kosmetik bola, pengaturan, dan statistik lokal.

## Fitur

- Local 2 Player dan Player vs AI dengan tingkat Easy, Normal, dan Hard.
- Pilihan target skor First to 3, 5, 7, atau 10.
- Tema Neon Arcade, Retro Monochrome, dan Minimal Modern.
- Enam warna bola serta efek None, Neon Trail, Spark, dan Pulse.
- Pause, rematch, result screen, volume, brightness, fullscreen, dan quality setting.
- Statistik total match, hasil melawan AI, kemenangan PvP, dan rally terpanjang.
- Tangga tantangan AI membuka Easy, Normal, lalu Hard; tersedia Buka Semua dan reset progression.
- Dua gamepad didukung untuk pertandingan lokal, disertai pilihan resolusi dan target FPS.
- Menu memakai artwork arena neon original dan seluruh navigasi utama tersedia dalam Bahasa Indonesia.
- Preferensi dan statistik disimpan melalui `PlayerPrefs` dengan prefix `DenzGames.Pong.v2`.
- Suara arcade dibuat secara procedural saat runtime sehingga tidak membutuhkan aset audio tambahan.

## Kontrol

| Aksi | Kontrol |
|---|---|
| Player 1 naik/turun | `W` / `S` |
| Player 2 naik/turun | Panah atas / bawah |
| Pause/resume | `Esc` |
| Menu | Mouse atau navigasi keyboard |

## Struktur

- `pong_fileproject/` — source project Unity 2018.3.3f1.
- `pong_standalone/` — build Windows yang dijalankan launcher DenzGames.

Scene lama tetap digunakan. UI, AI, tema, audio, serta efek dibuat pada runtime oleh `GameManager`, sehingga pembaruan tidak memerlukan aset atau package Unity baru.

## Validasi

Script dapat dikompilasi terhadap managed assemblies yang terdapat pada build standalone. Pengujian gameplay dilakukan manual dari komputer pengembang atau pengguna yang memiliki lingkungan aman untuk menjalankan game.
