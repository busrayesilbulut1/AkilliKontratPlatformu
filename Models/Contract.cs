using System.ComponentModel.DataAnnotations;

namespace AkilliKontratPlatformu.Models
{
    public class Contract : BaseEntity // Kalıtım (Inheritance)
    {
        private decimal _tutar; // Kapsülleme (Encapsulation) için private alan

        [Required]
        public string Baslik { get; set; } = string.Empty;
        public string TarafAdi { get; set; } = string.Empty;
        public string SozlesmeTuru { get; set; } = "Hizmet"; // Kira, Hizmet, Gizlilik vb.
        public string IcerikMetni { get; set; } = string.Empty;

        public decimal Tutar
        {
            get => _tutar;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Sözleşme tutarı sıfırdan küçük olamaz!");
                _tutar = value;
            }
        }

        public DateTime BaslangicTarihi { get; set; } = DateTime.Today;
        public DateTime BitisTarihi { get; set; } = DateTime.Today.AddMonths(12);
        public string Durum { get; set; } = "Aktif"; // Aktif, Kritik, Süresi Doldu
        public string DijitalImzaHash { get; set; } = string.Empty; // SHA-256 Bütünlük Kodu
        public string YapayZekaOzeti { get; set; } = string.Empty;

        // İlişkili Tablo (1 Sözleşmenin birden fazla denetim/kural kaydı olabilir)
        public List<ContractAuditLog> DenetimGecmisi { get; set; } = new();

        // Çok Biçimlilik (Polymorphism) için virtual metot
        public virtual string RiskDurumuHesapla()
        {
            int kalanGun = (BitisTarihi - DateTime.Today).Days;
            if (kalanGun < 0) return "Süresi Doldu";
            if (kalanGun <= 15) return "Kritik (15 Günden Az)";
            return "Güvenli";
        }
    }
}