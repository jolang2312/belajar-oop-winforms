# Belajar OOP WinForms

Latihan penerapan konsep Object-Oriented Programming (OOP) menggunakan kelas Siswa di dalam antarmuka desktop C# WinForms.

## Fitur Utama
- **Pemodelan Kelas Siswa:** Implementasi properti OOP pada Class1.cs.
- **Interaksi Form Desktop:** Menampilkan dan memproses objek Siswa melalui Form1.

## Tech Stack
- **Bahasa & Framework:** C#, .NET Framework WinForms
- **Database / Backend:** In-Memory OOP Model
- **Autentikasi & Tools:** Visual Studio

## Struktur Projek
```text
belajarOOP/
├── Class1.cs                   # Definisi kelas Siswa
├── Form1.cs                    # Antarmuka input & output
├── Program.cs
└── belajarOOP.csproj
```

## Cara Menjalankan / Build
1. Buka file `.sln` / `.slnx` atau `.csproj` menggunakan **Visual Studio** (dengan workload *.NET Desktop Development*).
2. Jika projek terhubung ke SQL Server, siapkan database lokal dan sesuaikan connection string di `App.config` atau kelas koneksi.
3. Jalankan **Restore NuGet Packages** jika diperlukan, lalu tekan **F5** atau klik **Start** untuk mem-build dan menjalankan aplikasi.
