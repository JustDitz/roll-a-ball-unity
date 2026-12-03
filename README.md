# Roll-a-Ball

![Poster Roll-a-Ball: arena 3D dengan kubus, bumper kuning, dan portal biru.](docs/showcase/cover.webp)

**Kumpulkan 12 kubus kuning sebelum musuh merah menangkapmu.** Kendalikan bola biru, pantulkan arah lewat sudut arena, atau potong jalan lewat portal. Musuh bisa ikut teleport, jadi jalan pintas belum tentu membuatmu aman.

Proyek arcade 3D berbasis tutorial [Unity Learn: 3D Beginner Game — Roll-a-Ball](https://learn.unity.com/course/roll-a-ball?version=6.3), dengan mekanik tambahan bergaya pinball. Dibuat dengan **Unity 6.3 (`6000.3.23f1`)**, C#, URP, Input System, TextMeshPro, dan AI Navigation.

[**Cara main**](#cara-main) · [Galeri](#galeri) · [Modifikasi](#modifikasi) · [Jalankan di Unity](#jalankan-di-unity) · [Struktur proyek](#struktur-proyek)

## Cara main

- **Menang:** kumpulkan seluruh 12 kubus. **Kalah:** musuh merah menyentuh bola.
- Dorong kotak hijau, belok di sekitar penghalang, atau pakai ramp untuk mengubah rute.
- Pantau skor dan waktu di HUD. Stopwatch mencatat durasi, bukan menghitung mundur.

| Kontrol | Aksi |
| --- | --- |
| <kbd>W</kbd> <kbd>A</kbd> <kbd>S</kbd> <kbd>D</kbd> atau tombol panah | Gerakkan bola |
| <kbd>R</kbd> | Ulangi ronde setelah menang atau kalah |

## Galeri

### Arena dari atas

[![Scene View dengan sisi lurus, bumper kuning di sudut, dan dua portal biru.](docs/showcase/arena.webp)](docs/Screenshot_1.png)

*Scene View memperlihatkan jalur antarrintangan, bentuk dinding, dan posisi kedua portal. Klik gambar untuk melihat screenshot Unity lengkap.*

### Ronde sedang berjalan

[![Game View ketika 7 dari 12 kubus sudah terkumpul, dengan bola biru di dekat bumper.](docs/showcase/gameplay.webp)](docs/Screenshot_2.png)

*Game View saat skor 7/12. Stopwatch masih berjalan dan musuh merah berada di antara rintangan.*

## Modifikasi

| Tambahan | Cara kerjanya |
| --- | --- |
| **Arena dengan sudut melengkung** | Keempat sisi tetap lurus; tiap sudut berbentuk seperempat lingkaran. Mesh lantai dan NavMesh mengikuti bentuk arena. |
| **Bumper kuning** | Benturan di salah satu dari empat sudut memantulkan bola kembali ke dalam arena. |
| **Portal biru dua arah** | Bola dan musuh bisa berpindah lewat kedua portal. Titik keluar berada di luar pemicu portal pasangan agar tidak langsung teleport balik. Musuh dapat melanjutkan pengejaran. |
| **Stopwatch ronde** | Waktu ditampilkan dalam format `MM:SS.d` dan berhenti saat ronde selesai. |
| **Restart dan petunjuk kontrol** | Saat bermain, petunjuk kontrol hanya menampilkan `WASD / ARROWS`. Layar hasil menampilkan `Press R to restart`. Ronde baru mengembalikan skor, waktu, pickup, dan posisi awal. |

<details>
<summary>Yang berasal dari tutorial dasar</summary>

Gerak bola berbasis `Rigidbody`, kamera pengikut, prefab pickup berputar, skor dan hasil ronde, serta musuh yang mengejar dengan NavMesh. Ramp, penghalang statis, dan kotak dorong juga bagian dari implementasi tutorial.

</details>

## Jalankan di Unity

1. Clone repositori atau pilih **Code > Download ZIP** di GitHub, lalu ekstrak arsipnya.
2. Di Unity Hub, tambahkan folder yang berisi `Assets`, `Packages`, dan `ProjectSettings`. Buka dengan Unity **6000.3.23f1** dan tunggu impor aset selesai.
3. Buka [`Assets/Scenes/MiniGame.unity`](Assets/Scenes/MiniGame.unity), lalu tekan **Play**. `SampleScene.unity` adalah scene template, bukan level utama.

<details>
<summary>Build Windows dan tes Play Mode</summary>

- **Build Windows:** buka **File → Build Profiles**, pilih Windows, pastikan `MiniGame` aktif dalam daftar scene build, lalu pilih **Build**. Contoh direktori keluaran: `Builds/Windows`.
- **Tes:** buka **Window → General → Test Runner**, pilih tab **PlayMode**, lalu jalankan [`MiniGameTests`](Assets/Tests/PlayMode/MiniGameTests.cs). Tes mencakup input dan kamera, pickup, skor, stopwatch, menang/kalah dan restart, NavMesh, kotak dorong, bumper, dan teleportasi bola maupun musuh.

</details>

## Struktur proyek

```text
Rollaball/
├── Assets/
│   ├── Arena/               Mesh arena, material bumper dan portal, serta data NavMesh
│   ├── Materials/           Material lantai, pemain, pickup, musuh, dan rintangan
│   ├── Prefabs/             Prefab PickUp dan DynamicBox
│   ├── Scenes/              MiniGame.unity (scene utama) dan SampleScene.unity
│   ├── Scripts/             Logika permainan dalam C#
│   ├── Settings/            Konfigurasi URP dan profil render
│   ├── Tests/PlayMode/       Tes gameplay di Unity
│   ├── TextMesh Pro/         Font, shader teks, dan aset UI
│   └── InputSystem_Actions.inputactions
├── Packages/                Manifest paket Unity dan versi dependensi
├── ProjectSettings/         Versi Editor, pengaturan proyek, dan daftar scene build
├── docs/                    Screenshot asli dan aset visual README
├── .gitignore               Aturan Git untuk proyek Unity
└── README.md
```

<details>
<summary>Peta skrip C#</summary>

| File | Tanggung jawab |
| --- | --- |
| [`PlayerController.cs`](Assets/Scripts/PlayerController.cs) | Gerakan bola, pengumpulan pickup, skor, dan kondisi menang atau kalah |
| [`CameraController.cs`](Assets/Scripts/CameraController.cs) | Mengikuti bola dengan offset tetap |
| [`EnemyMovement.cs`](Assets/Scripts/EnemyMovement.cs) | Menggerakkan musuh untuk mengejar bola lewat NavMesh |
| [`Rotator.cs`](Assets/Scripts/Rotator.cs) | Memutar kubus pickup |
| [`CornerBumper.cs`](Assets/Scripts/CornerBumper.cs) | Memantulkan bola ke dalam arena |
| [`ArenaPortal.cs`](Assets/Scripts/ArenaPortal.cs) | Mengatur teleportasi bola dan musuh antarportal |
| [`RoundStopwatch.cs`](Assets/Scripts/RoundStopwatch.cs) | Menghitung dan menampilkan waktu ronde |
| [`RoundRestart.cs`](Assets/Scripts/RoundRestart.cs) | Membaca tombol `R` pada layar hasil dan memuat ulang scene |

</details>

Folder hasil build dan cache seperti `Builds`, `Library`, `Temp`, dan `Logs` tidak disertakan di repositori.

## Kredit

- Pengerjaan proyek, modifikasi, dan pengujian dibantu oleh Hermes Agent.
- Aset bawaan berasal dari template Unity dan TextMeshPro. Pemberitahuan lisensi Liberation Sans disertakan bersama aset font.
