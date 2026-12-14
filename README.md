# Öğrenci Not Takip Sistemi

Görsel Programlama dersi projesi olarak geliştirilmiş, C# Windows Forms masaüstü uygulaması. Veriler SQLite veritabanında saklanır.

## Özellikler

- Öğrenci ekleme, güncelleme ve silme
- Vize, final ve proje notundan ortalama hesaplama
- Not oranlarını (vize / final / proje yüzdesi) öğretmenin kendisinin belirlemesi; toplam 100 olmalı, ayarlar veri tabanında saklanır (varsayılan: vize %40, final %60, proje %0)
- Geçti / Kaldı durumunu otomatik gösterme (ortalama 50 ve üstü: Geçti)
- Giriş kontrolleri: ad ve soyad sadece harf, notlar 0-100 arası sayı olmalı, oranların toplamı 100 olmalı
- Tablodan satır seçince bilgilerin kutulara gelmesi

## Kullanılan Teknolojiler

- C# / .NET 8
- Windows Forms
- SQLite (`Microsoft.Data.Sqlite`)

## Kurulum ve Çalıştırma

1. Projeyi indir veya klonla:
   ```
   git clone https://github.com/elifdagitmac/OgrenciNotTakip.git
   ```
2. `OgrenciNotTakip.csproj` dosyasını Visual Studio 2022 ile aç.
3. **F5** ile çalıştır. SQLite paketi otomatik yüklenir (internet gerekir).

Veritabanı dosyası (`ogrenci.db`) ilk çalıştırmada otomatik oluşturulur. İçinde `Ogrenciler` (öğrenci bilgileri ve notlar) ve `Ayarlar` (not oranları) tabloları bulunur.

## Proje Yapısı

| Dosya | Açıklama |
|---|---|
| `Program.cs` | Uygulamanın giriş noktası |
| `Form1.cs` | Arayüz ve veritabanı işlemleri |
| `OgrenciNotTakip.csproj` | Proje ayarları ve paketler |
