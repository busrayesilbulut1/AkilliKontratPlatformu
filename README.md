# Akıllı Kontrat Yönetim Platformu

C# / .NET Windows Forms ve DevExpress WXI arayüzü ile geliştirilmiş; **SHA-256 kriptografik bütünlük doğrulama**, vade takibi ve **Google Gemini AI** tabanlı risk analizi sunan masaüstü sözleşme yönetim uygulaması.

## Öğrenci Bilgileri
* **Ad Soyad:** Büşra Yeşilbulut
* **Öğrenci Numarası:** 240541094
* **GitHub:** [busrayesilbulut1](https://github.com/busrayesilbulut1)

## Kullanılan Teknoloji ve Araçlar
* **Dil & Platform:** C# / .NET Windows Forms
* **Arayüz (UI):** DevExpress WXI
* **Kriptografi:** `SHA-256` (Bütünlük ve dijital imza doğrulama)
* **Yapay Zekâ Entegrasyonu:** Google Gemini REST API (Risk analizi ve özetleme)
* **Raporlama:** Excel (`.xlsx`) dışa aktarım

## Temel Özellikler
* **Sözleşme Portföyü & KPI Kartları:** Toplam sözleşme sayısı, portföy hacmi ve kritik/yaklaşan vade takibi.
* **SHA-256 Bütünlük Doğrulama:** Kaydedilen her sözleşme için benzersiz hash üretilir; metinde tek bir karakter değişse bile bütünlük bozulması tespit edilir.
* **Gemini AI Risk Denetimi:** Sözleşme metinleri yapay zekâ ile analiz edilerek özet ve risk raporu çıkarılır (çevrimdışı test için `DEMO` modu desteklenir).
* **Excel Raporlama:** Sözleşme kayıtları tek tıkla Excel dosyasına aktarılabilir.

## Ekran Görüntüleri
### 1. Ana Arayüz ve Sözleşme Portföyü
![Ana Arayüz](ekran1.png)

### 2. SHA-256 Bütünlük Doğrulama
![SHA-256 Doğrulama](ekran2.png)

### 3. Gemini AI Risk Analizi
![Gemini AI Analiz](ekran3.png)

## Kurulum ve Çalıştırma
1. Depoyu klonlayın veya indirin.
2. `.sln` dosyasını Visual Studio ile açın ve **F5** ile çalıştırın.
3. Sağ paneldeki *API Anahtarı* alanına kendi Google Gemini API anahtarınızı girin (çevrimdışı test için `DEMO` yazabilirsiniz).

## Güvenlik Notu
* API anahtarı kaynak koda gömülmemiştir; uygulama içerisinden kullanıcı tarafından girilir.