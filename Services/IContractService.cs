using AkilliKontratPlatformu.Models;

namespace AkilliKontratPlatformu.Services
{
    public interface IContractService
    {
        string DijitalImzaUret(Contract sozlesme);
        bool ButunlukDogrula(Contract sozlesme);
        void KurallariCalistir(List<Contract> sozlesmeler);
        Task<string> YapayZekaAnaliziYapAsync(string sozlesmeMetni, string apiKey);
    }
}