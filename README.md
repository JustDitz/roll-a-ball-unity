# Roll-a-Ball

Game 3D dari kursus **3D Beginner Game: Roll-a-Ball** (Unity Learn), dibuat dengan Unity **6000.3.23f1** dan Universal Render Pipeline.

Kumpulkan **12 kubus kuning** sebelum musuh merah menangkapmu. Gunakan **WASD** atau **tombol panah** untuk menggerakkan bola. Kotak hijau bisa didorong; gunakan penghalang dan ramp untuk mengubah rute.

![Arena Roll-a-Ball saat permainan dimulai](docs/roll-a-ball.png)

## Menjalankan project

1. Clone repository ini atau pilih **Code > Download ZIP** di GitHub dan ekstrak arsipnya.
2. Di Unity Hub, tambahkan folder repository dan buka dengan Unity **6000.3.23f1**. Tunggu import paket selesai.
3. Buka `Assets/Scenes/MiniGame.unity`, lalu tekan **Play**. Keluar dan masuk Play Mode untuk mengulang ronde.
4. Untuk membuat game Windows: buka **File > Build Profiles**, pilih **Windows**, pastikan `MiniGame` aktif, dan pilih **Build**. Simpan hasil ke `Builds/Windows`.

## Modifikasi: stopwatch ronde

`RoundStopwatch.cs` menampilkan waktu ronde (`MM:SS.d`) di HUD. Waktu mulai dari nol saat scene dimuat dan berhenti saat pemain menang atau kalah. Stopwatch tidak mengubah syarat menang dan tidak membatasi waktu bermain.

## Peta tutorial

| Pelajaran | Hasil di project |
| --- | --- |
| 1. Setting up the game | Scene `MiniGame`, plane Ground, bola Player, pencahayaan, dan material URP |
| 2. Moving the Player | `PlayerInput` meneruskan input Move; `PlayerController` menerapkan gaya ke `Rigidbody` |
| 3. Moving the Camera | `CameraController` mengikuti posisi bola dengan offset tetap di `LateUpdate` |
| 4. Setting up the play area | Empat dinding pembatas |
| 5. Creating collectibles | Prefab `PickUp` dan `Rotator`; 12 instance di arena |
| 6. Detecting collisions | Tag, `BoxCollider` trigger dan `Rigidbody` kinematic pada pickup |
| 7. Displaying score and text | HUD TextMeshPro, penghitung pickup, dan pesan hasil ronde |
| 8. Adding AI Navigation | NavMesh yang sudah dibake, pengejar, ramp dan rintangan statis, kotak dinamis dengan carving, kondisi menang/kalah |
| 9. Building the game | `MiniGame` masuk daftar build; player Windows dijalankan dalam mode windowed |

## Pengujian

Buka **Window > General > Test Runner**, pilih tab **PlayMode**, lalu jalankan `MiniGameTests`. Tes mencakup input dan kamera, pickup dan skor, menang, kalah, stopwatch, serta NavMesh dan kotak dinamis.

## Kredit

Panduan: [Unity Learn — 3D Beginner Game: Roll-a-Ball](https://learn.unity.com/course/roll-a-ball?version=6.3). Project, modifikasi stopwatch, dan verifikasi ini dikerjakan dengan bantuan Hermes Agent. Aset bawaan berasal dari template Unity dan paket TextMeshPro; pemberitahuan font Liberation Sans disertakan bersama aset.
