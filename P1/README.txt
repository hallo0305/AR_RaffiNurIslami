P1_RaffiNurIslami — Unity 2021.3.45f2 LTS
=========================================

Isi proyek:
- AR Foundation 5.0.6 + Google ARCore XR Plugin 5.0.6
- AR Session dan XR Origin
- AR Camera (kamera perangkat Android)
- AR Plane Manager (deteksi bidang horizontal dan vertikal)
- AR Point Cloud Manager
- AR Raycast + TapToPlaceObject.cs (ketuk bidang untuk meletakkan/memindahkan Cube 10 cm)
- Scene: Assets/Scenes/AR_Main.unity (dibuat otomatis setelah package selesai diimpor)

CARA MEMBUKA
1. Ekstrak folder P1_RaffiNurIslami.
2. Unity Hub > Add > pilih folder P1_RaffiNurIslami.
3. Buka menggunakan Unity 2021.3.45f2 LTS. Tunggu Package Manager mengunduh package.
4. Jika scene belum terbentuk, pilih menu P1 AR > Buat Ulang Scene AR.
5. Buka Edit > Project Settings > XR Plug-in Management > Android, centang Google ARCore.
6. Player > Android > Other Settings:
   - Graphics APIs: nonaktifkan Auto Graphics API, hapus Vulkan, sisakan OpenGLES3.
   - Minimum API Level: Android 8.0 / API 26 (atau API 24 sesuai instruksi modul).
   - Scripting Backend: IL2CPP; Target Architectures: ARM64.
7. File > Build Settings > Android > Switch Platform.
8. Pastikan Assets/Scenes/AR_Main.unity ada di Scenes In Build.
9. Sambungkan HP Android yang mendukung ARCore, aktifkan USB debugging, izinkan komputer.
10. Pilih perangkat pada Run Device lalu klik Build And Run.

PENGGUNAAN DI HP
- Izinkan akses kamera saat diminta.
- Arahkan kamera ke lantai/meja dan gerakkan perlahan agar bidang terdeteksi.
- Setelah bidang muncul, ketuk bidang untuk menaruh Cube biru 10 cm.
- Ketuk lokasi lain untuk memindahkan Cube.

PENTING / BATASAN
- Proyek ini disiapkan sebagai source project Unity, bukan APK yang sudah diuji.
- Build & Run harus dilakukan di komputer yang memiliki Unity 2021.3.45f2, Android Build Support
  (OpenJDK + Android SDK & NDK Tools), dan HP Android ARCore yang kompatibel.
- Kamera hanya berjalan di perangkat Android fisik yang mendukung ARCore; Play Mode di PC
  tidak dapat menguji kamera ARCore seperti HP.
- Setelah package selesai diimpor, periksa XR Plug-in Management dan pilih ARCore sesuai langkah di atas.
