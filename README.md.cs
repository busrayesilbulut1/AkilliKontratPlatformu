# Akıllı Kontrat Yönetim Platformu (Smart Contract Management Platform)

using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using DevExpress.XtraSpreadsheet.Model;
using System.Runtime.ConstrainedExecution;

Kurumsal sözleşme portföylerini tek merkezden yönetmek, **SHA-256** kriptografik imza ile veri bütünlüğünü güvence altına almak, otomatik vade kuralları işletmek ve **Google Gemini AI** destekli risk denetimi gerçekleştirmek için geliştirilmiş **.NET 10** masaüstü uygulaması.

## Öne Çıkan Özellikler

* **Kriptografik Bütünlük Doğrulama (SHA-256):**Kaydedilen her sözleşme için benzersiz bir SHA-256 dijital imza özeti üretilir; veritabanı üzerinde yetkisiz bir değişiklik yapıldığında tek tıkla tespit edilir.
* **Otomatik Vade & Durum Kuralları:**Sözleşmelerin bitiş tarihlerine göre *Aktif*, *Kritik (Yaklaşan Vade)* ve *Süresi Doldu* durumları dinamik olarak hesaplanır ve KPI özet kartlarına yansıtılır.
* **Gemini AI Risk & Madde Analizi:**Sözleşme metinlerini Google Gemini API üzerinden (veya çevrimdışı testler için `DEMO` moduyla) analiz ederek hukuki/finansal risk özetleri çıkarır.
* **Kurumsal Raporlama (Excel):**Filtrelenmiş sözleşme portföyünü tek tıkla `.xlsx` formatında dışa aktarır.
* **Modern SaaS Arayüzü (DevExpress WXI):**KPI özet kartları, canlı arama/filtreleme destekli veri tablosu ve denetçi panelinden oluşan yüksek okunabilirlikli arayüz.

## Teknoloji Yığını

* **Platform:**C# / .NET 10 (Windows Forms)
* **Arayüz Bileşenleri: **DevExpress XtraForm, RibbonControl, GridControl (`WXI` Vektör Tema)
* **Veritabanı & ORM:**SQLite + Entity Framework Core
***Yapay Zeka:**Google Gemini REST API (Hibrit Canlı / Demo Modu)
* **Güvenlik:** `System.Security.Cryptography.SHA256`

## Kurulum ve Çalıştırma

1.Depoyu bilgisayarınıza klonlayın:
   ```bash
   git clone [https://github.com/KULLANICI_ADIN/AkilliKontratPlatformu.git](https://github.com/KULLANICI_ADIN/AkilliKontratPlatformu.git)