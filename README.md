# AjansDestek

Ajanslar için teklif talebi ve iş takip uygulaması. Müşteri teklif ister ve takip kodu alır, ajans yöneticisi talepleri panelden yönetir.

## Özellikler

- Doğrulamalı teklif formu
- Her talep için rastgele takip kodu
- Takip koduyla veya e-posta ve telefonla talep sorgulama
- Takip sayfasında ad ve e-posta maskeleme
- Çerez tabanlı yönetici girişi
- Yönetici panelinde özet kartları, arama, durum filtresi, durum güncelleme ve silme
- Talep detay sayfası ve tarihli iç notlar
- Teslim tarihi belirleme ve gecikme uyarısı

## Teknolojiler

C#, ASP.NET Core MVC (.NET 10), Entity Framework Core, SQL Server LocalDB, Bootstrap, CSS

## Ekran Görüntüleri

### Ana Sayfa
![Ana sayfa](ekran-goruntuleri/anasayfa.png)

### Teklif Formu
![Teklif formu](ekran-goruntuleri/teklif.png)

### Talep Takibi
![Talep takibi](ekran-goruntuleri/takip.png)

### Yönetici Girişi
![Yönetici girişi](ekran-goruntuleri/giris.png)

### Yönetici Paneli
![Yönetici paneli](ekran-goruntuleri/panel.png)

> Görüntülerdeki kayıtlar deneme verisidir.

## Kurulum

1. Depoyu klonlayın ve `AjansDestek.slnx` dosyasını Visual Studio ile açın.
2. Projeye sağ tıklayıp **Kullanıcı Gizli Dizilerini Yönet** seçeneğiyle yönetici bilgilerini ekleyin:

```json
{
  "Yonetici": {
    "KullaniciAdi": "admin",
    "Sifre": "kendi-sifreniz"
  }
}
```

3. Paket Yöneticisi Konsolu'nda `Update-Database` komutunu çalıştırın.
4. `F5` ile projeyi başlatın.

## Planlanan Geliştirmeler

- Takip kodunun e-posta ile gönderilmesi
- Giriş ve sorgulama için deneme sınırı
- Canlı yayın

## Geliştirici

Arda Abdullah Yörükoğlu, Bandırma Onyedi Eylül Üniversitesi Bilgisayar Programcılığı öğrencisi
