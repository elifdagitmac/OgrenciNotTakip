# Öğrenci Not Takip Sistemi

Görsel Programlama (BIP2033) dersi projesi. C# Windows Forms masaüstü uygulaması, SQLite veritabanı.

**Ekip:** Elif Nur Dağıtmaç (20240108006), Çınar Ali Kaya (20240108033)

## Özellikler
- **Ana menü:** Öğrenci Ekle, Öğrenci Listesi, Not Oranları, Çıkış (ekran geçişleri)
- **Öğrenci Ekle / Düzenle:** ad, soyad, numara, vize, final, proje notu; girişler kontrol edilir; ortalama canlı hesaplanır
- **Öğrenci Listesi:** DataGridView ayrı ekranda; arama, Geçti/Kaldı filtresi, özet kartları, renkli satırlar, çift tıklayınca düzenleme, silme (onaylı)
- **Not Oranları:** vize/final/proje yüzdeleri (toplam 100) veritabanında saklanır
- Ortalama ≥ 50 ise **Geçti**, değilse **Kaldı**

## Çalıştırma
Visual Studio ile `OgrenciNotTakip.sln` açın, F5 / Ctrl+F5. .NET 8 gerekir. Veritabanı (`ogrenci.db`) ilk açılışta otomatik oluşur.

## Dosyalar
`Form1.cs` ana menü · `ListeForm.cs` liste · `OgrenciForm.cs` ekle/düzenle · `OranForm.cs` oranlar · `Veri.cs` SQLite işlemleri · `Stil.cs` ortak tasarım
