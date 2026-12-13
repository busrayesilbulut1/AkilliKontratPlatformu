namespace AkilliKontratPlatformu.Models
{
    public class ContractAuditLog : BaseEntity
    {
        public int ContractId { get; set; } // Foreign Key (İlişki)
        public Contract? Contract { get; set; }

        public string IslemTipi { get; set; } = string.Empty; // Oluşturuldu, AI Analizi, Bütünlük Kontrolü
        public string Aciklama { get; set; } = string.Empty;
    }
}