P2_RaffiNurIslami — Unity 2021.3.45f2 LTS
P2 AR Pipeline, Tracking 6-DoF, Diagnostic HUD

ISI PROYEK
- AR Foundation 5.0.6 dan ARCore XR Plugin 5.0.6
- AR Session, XR Origin, AR Camera, ARCameraManager, ARCameraBackground
- AR Plane Manager, AR Point Cloud Manager, AR Raycast Manager
- Plane prefab dengan ARPlane + ARPlaneMeshVisualizer
- HUD overlay dengan FPS, tracking state/reason, posisi XYZ, yaw, jumlah bidang
- Mitigasi untuk InsufficientFeatures, ExcessiveMotion, InsufficientLight, FPS rendah

LANGKAH
1. Ekstrak ZIP, Unity Hub > Add > pilih folder ini.
2. Buka dengan Unity 2021.3.45f2 LTS dan tunggu Package Manager selesai.
3. Pilih menu P2 AR > Buat Scene Diagnostik P2.
4. Buka Assets/Scenes/P2_TrackingDiagnosticsScene.unity.
5. File > Build Settings > Android > Switch Platform.
6. Edit > Project Settings > XR Plug-in Management > Android > centang Google ARCore.
7. Project Settings > Player > Android > Other Settings: matikan Auto Graphics API,
   hapus Vulkan dan sisakan OpenGLES3. Minimum API Level Android 8.0/API 26.
8. Untuk IL2CPP, aktifkan ARM64. Pasang Android Build Support, SDK, NDK, OpenJDK.
9. Pastikan hanya scene P2 yang dicentang di Scenes In Build.
10. Hubungkan HP Android yang mendukung ARCore, aktifkan USB Debugging, pilih Run Device,
    lalu klik Build And Run. Izinkan akses kamera.

PENTING TENTANG LAYAR HITAM
ARCameraBackground memerlukan ARCore loader aktif, izin kamera, dan perangkat ARCore
yang didukung. Kamera ARCore tidak dapat diuji dengan benar di Play Mode PC.
Arahkan HP ke area terang yang memiliki tekstur/pola dan gerakkan perlahan.

CATATAN
Ini adalah proyek sumber Unity yang disiapkan untuk dibuka dan dibuild. APK belum diuji
pada HP fisik dari sini. Build And Run memerlukan Unity dan perangkat Android milik pengguna.
