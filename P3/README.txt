P3_RaffiNurIslami - Unity 2021.3.45f2 LTS
Praktikum 03: Rendering & Shader untuk AR

ISI PROJECT
- AR Foundation + ARCore package dependencies
- Scene otomatis: P3_ShaderRenderingScene
- AR camera background, AR Session, XR Origin, horizontal plane detection, tap-to-place demo cube
- ARShadowReceiver.shader (shadow receiver)
- DepthMask.shader (ColorMask 0 + ZWrite On)
- ARLightEstimator.cs (ambient/color/light estimation)
- PBR cube material dan HUD status/FPS/plane tracking

CARA MEMBUKA
1. Extract folder P3_RaffiNurIslami.
2. Unity Hub > Add > pilih folder P3_RaffiNurIslami.
3. Buka dengan Unity 2021.3.45f2 LTS. Tunggu Package Manager selesai mengunduh paket.
4. Jika scene belum terbuka otomatis: menu P3 AR > Buat Ulang Scene Praktikum P3.
5. Buka Edit > Project Settings > XR Plug-in Management > Android, centang Google ARCore.
6. Pastikan Android Build Support, SDK/NDK dan OpenJDK terpasang melalui Unity Hub.
7. File > Build Settings > Android > pastikan P3_ShaderRenderingScene tercentang dan menjadi satu-satunya scene.
8. Hubungkan HP Android dengan USB debugging aktif, pilih perangkat, lalu Build And Run. Nama APK: AR_P3_Shaders.apk.

CARA UJI APLIKASI
- Jalankan di HP fisik yang mendukung ARCore dan sudah memasang/ memperbarui Google Play Services for AR.
- Beri izin kamera saat diminta.
- Arahkan kamera ke lantai/meja yang cukup terang dan memiliki tekstur; gerakkan HP perlahan sampai bidang terdeteksi.
- Ketuk bidang di layar untuk meletakkan kubus uji. HUD menampilkan FPS, jumlah plane dan status tracking.
- Shader DepthMask dan Light Estimation disiapkan untuk demonstrasi praktikum.

PENTING - KAMERA / LAYAR HITAM
- Jangan menguji AR dengan tombol Play di Editor; gunakan Build And Run pada HP Android fisik.
- HP harus ada dalam daftar perangkat ARCore yang didukung. HP yang tidak didukung tidak dapat menjalankan ARCore walaupun APK berhasil terpasang.
- Aktifkan Google ARCore di XR Plug-in Management > Android.
- Pastikan izin kamera diberikan, USB debugging aktif, serta Android Build Support (SDK/NDK/OpenJDK) terpasang.
- Jika tetap hitam: hapus aplikasi dari HP, pastikan Google Play Services for AR tersedia/terbarui, lalu Build And Run ulang.

BATASAN
Folder ini disiapkan sebagai proyek sumber Unity, bukan APK yang sudah dibangun. Saya tidak dapat menguji kamera pada HP Anda dari sini; keberhasilan kamera bergantung pada dukungan ARCore perangkat dan konfigurasi Unity/Android lokal. Praktikum pada modul memang meminta melanjutkan proyek P1/P2 yang sudah ada; folder ini menyertakan baseline AR baru agar bisa dibuka mandiri, tetapi tidak membawa aset atau konfigurasi khusus dari proyek P1/P2 Anda.
