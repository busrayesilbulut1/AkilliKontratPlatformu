using AkilliKontratPlatformu.Data;
using AkilliKontratPlatformu.Models;
using AkilliKontratPlatformu.Services;
using DevExpress.XtraBars;
using Microsoft.EntityFrameworkCore;

namespace AkilliKontratPlatformu
{
    public partial class Form1 : DevExpress.XtraEditors.XtraForm
    {
        private readonly IContractService _contractService;
        private Contract? _seciliSozlesme;

        public Form1()
        {
            InitializeComponent();
            _contractService = new SmartContractService();

            // Durum Rozeti Renklendirmesi (GridView)
            gridView1.RowCellStyle += (s, e) =>
            {
                if (e.Column.FieldName == "Durum" && e.CellValue != null)
                {
                    string durum = e.CellValue.ToString()!;
                    if (durum.Contains("Süresi Doldu"))
                    {
                        e.Appearance.BackColor = Color.FromArgb(254, 226, 226);
                        e.Appearance.ForeColor = Color.FromArgb(153, 27, 27);
                        e.Appearance.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
                    }
                    else if (durum.Contains("Kritik"))
                    {
                        e.Appearance.BackColor = Color.FromArgb(254, 243, 199);
                        e.Appearance.ForeColor = Color.FromArgb(146, 64, 14);
                        e.Appearance.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
                    }
                    else if (durum == "Aktif")
                    {
                        e.Appearance.BackColor = Color.FromArgb(209, 250, 229);
                        e.Appearance.ForeColor = Color.FromArgb(6, 95, 70);
                        e.Appearance.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
                    }
                }
            };

            OlaylariBagla();
            VeritabaniniHazirlaVeYukle();
        }

        private void OlaylariBagla()
        {
            btnYeniSozlesme.ItemClick += BtnYeniSozlesme_ItemClick;
            btnKaydetGuncelle.ItemClick += BtnKaydetGuncelle_ItemClick;
            btnSil.ItemClick += BtnSil_ItemClick;
            btnButunlukDogrula.ItemClick += BtnButunlukDogrula_ItemClick;
            btnYapayZekaAnaliz.ItemClick += BtnYapayZekaAnaliz_ItemClick;
            btnExcelAktar.ItemClick += BtnExcelAktar_ItemClick;

            btnHizliKaydet.Click += (s, e) => KaydetVeImzala();
            btnHizliAi.Click += async (s, e) => await YapayZekaAnaliziniCalistirAsync();

            gridView1.FocusedRowChanged += (s, e) => SeciliSatiriFormaYukle();
            gridView1.RowClick += (s, e) => SeciliSatiriFormaYukle();
        }

        private void VeritabaniniHazirlaVeYukle()
        {
            using var db = new AppDbContext();
            db.Database.EnsureCreated();

            if (!db.Contracts.Any())
            {
                var ornek = new Contract
                {
                    Baslik = "Kurumsal Yazılım Bakım ve Destek Sözleşmesi",
                    TarafAdi = "Anadolu Teknoloji A.Ş.",
                    SozlesmeTuru = "Hizmet Sözleşmesi",
                    Tutar = 145000m,
                    BaslangicTarihi = DateTime.Today.AddMonths(-11),
                    BitisTarihi = DateTime.Today.AddDays(10),
                    IcerikMetni = "Taraflar işbu sözleşme kapsamında 7/24 teknik destek ve sistem bakım hizmeti konusunda mutabıktır. Ödemeler aylık fatura kesimini takip eden 15 gün içinde yapılır; gecikme halinde aylık %5 gecikme cezası uygulanır."
                };
                ornek.DijitalImzaHash = _contractService.DijitalImzaUret(ornek);
                db.Contracts.Add(ornek);
                db.SaveChanges();
            }

            ListeyiYenile();
        }

        private void ListeyiYenile()
        {
            using var db = new AppDbContext();
            var liste = db.Contracts.OrderByDescending(x => x.Id).ToList();

            _contractService.KurallariCalistir(liste);
            db.SaveChanges();

            // KPI Özet Kartlarını Güncelle
            lblKpiToplamDeger.Text = $"{liste.Count} Kayıt";
            lblKpiHacimDeger.Text = $"{liste.Sum(x => x.Tutar):N0} ₺";
            int kritikSayisi = liste.Count(x => x.Durum != null && (x.Durum.Contains("Kritik") || x.Durum.Contains("Süresi Doldu")));
            lblKpiKritikDeger.Text = $"{kritikSayisi} Sözleşme";

            gridSozlesmeler.DataSource = liste;
            gridView1.BestFitColumns();

            if (gridView1.Columns["IcerikMetni"] != null)
                gridView1.Columns["IcerikMetni"].Visible = false;
            if (gridView1.Columns["YapayZekaOzeti"] != null)
                gridView1.Columns["YapayZekaOzeti"].Visible = false;
            if (gridView1.Columns["DijitalImzaHash"] != null)
                gridView1.Columns["DijitalImzaHash"].Width = 140;
        }

        private void SeciliSatiriFormaYukle()
        {
            if (gridView1.GetFocusedRow() is not Contract secili)
                return;

            _seciliSozlesme = secili;
            txtBaslik.Text = secili.Baslik;
            txtTarafAdi.Text = secili.TarafAdi;
            cmbTur.SelectedItem = secili.SozlesmeTuru;
            calcTutar.Text = secili.Tutar.ToString("N2");
            dtBaslangic.DateTime = secili.BaslangicTarihi == default ? DateTime.Today : secili.BaslangicTarihi;
            dtBitis.DateTime = secili.BitisTarihi == default ? DateTime.Today.AddYears(1) : secili.BitisTarihi;
            memoIcerik.Text = secili.IcerikMetni;
            memoAiSonuc.Text = secili.YapayZekaOzeti ?? string.Empty;
        }

        private void BtnYeniSozlesme_ItemClick(object sender, ItemClickEventArgs e)
        {
            _seciliSozlesme = null;
            txtBaslik.Text = string.Empty;
            txtTarafAdi.Text = string.Empty;
            cmbTur.SelectedIndex = 0;
            calcTutar.Text = "0";
            dtBaslangic.DateTime = DateTime.Today;
            dtBitis.DateTime = DateTime.Today.AddYears(1);
            memoIcerik.Text = string.Empty;
            memoAiSonuc.Text = string.Empty;
            txtBaslik.Focus();
        }

        private void BtnKaydetGuncelle_ItemClick(object sender, ItemClickEventArgs e) => KaydetVeImzala();

        private void KaydetVeImzala()
        {
            if (string.IsNullOrWhiteSpace(txtBaslik.Text) || string.IsNullOrWhiteSpace(txtTarafAdi.Text))
            {
                MessageBox.Show("Sözleşme başlığı ve karşı taraf adı zorunludur.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(calcTutar.Text.Replace(".", "").Replace(",", "."), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal tutar))
            {
                decimal.TryParse(calcTutar.Text, out tutar);
            }

            using var db = new AppDbContext();
            Contract kayit;

            if (_seciliSozlesme == null)
            {
                kayit = new Contract();
                db.Contracts.Add(kayit);
            }
            else
            {
                kayit = db.Contracts.First(x => x.Id == _seciliSozlesme.Id);
            }

            kayit.Baslik = txtBaslik.Text.Trim();
            kayit.TarafAdi = txtTarafAdi.Text.Trim();
            kayit.SozlesmeTuru = cmbTur.SelectedItem?.ToString() ?? "Hizmet Sözleşmesi";
            kayit.Tutar = tutar;
            kayit.BaslangicTarihi = dtBaslangic.DateTime.Date;
            kayit.BitisTarihi = dtBitis.DateTime.Date;
            kayit.IcerikMetni = memoIcerik.Text;
            kayit.YapayZekaOzeti = memoAiSonuc.Text;

            kayit.DijitalImzaHash = _contractService.DijitalImzaUret(kayit);
            db.SaveChanges();

            ListeyiYenile();
            MessageBox.Show("Sözleşme başarıyla kaydedildi ve SHA-256 ile dijital olarak imzalandı.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnSil_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (_seciliSozlesme == null)
            {
                MessageBox.Show("Lütfen silmek için listeden bir sözleşme seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"'{_seciliSozlesme.Baslik}' sözleşmesini silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            using var db = new AppDbContext();
            var silinecek = db.Contracts.FirstOrDefault(x => x.Id == _seciliSozlesme.Id);
            if (silinecek != null)
            {
                db.Contracts.Remove(silinecek);
                db.SaveChanges();
            }

            BtnYeniSozlesme_ItemClick(sender, e);
            ListeyiYenile();
        }

        private void BtnButunlukDogrula_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (_seciliSozlesme == null)
            {
                MessageBox.Show("Bütünlük doğrulaması için listeden bir sözleşme seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var db = new AppDbContext();
            var guncelKayit = db.Contracts.AsNoTracking().First(x => x.Id == _seciliSozlesme.Id);
            bool gecerli = _contractService.ButunlukDogrula(guncelKayit);

            if (gecerli)
            {
                MessageBox.Show($"DOĞRULANDI (SHA-256 Bütünlüğü Sağlam)\n\nİmza Özeti:\n{guncelKayit.DijitalImzaHash}",
                    "Kriptografik Doğrulama Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("UYARI: Sözleşme verileri imza sonrasında yetkisiz olarak değiştirilmiş! SHA-256 özeti uyuşmuyor.",
                    "Bütünlük İhlali Tespit Edildi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnYapayZekaAnaliz_ItemClick(object sender, ItemClickEventArgs e) => await YapayZekaAnaliziniCalistirAsync();

        private async Task YapayZekaAnaliziniCalistirAsync()
        {
            try
            {
                btnYapayZekaAnaliz.Enabled = false;
                btnHizliAi.Enabled = false;
                memoAiSonuc.Text = "Sözleşme metni analiz ediliyor, lütfen bekleyin...";

                string sonuc = await _contractService.YapayZekaAnaliziYapAsync(memoIcerik.Text, txtApiKey.Text);
                memoAiSonuc.Text = sonuc;
            }
            catch (Exception ex)
            {
                memoAiSonuc.Text = string.Empty;
                MessageBox.Show(ex.Message, "Yapay Zeka Analiz Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                btnYapayZekaAnaliz.Enabled = true;
                btnHizliAi.Enabled = true;
            }
        }

        private void BtnExcelAktar_ItemClick(object sender, ItemClickEventArgs e)
        {
            using var sfd = new SaveFileDialog
            {
                Filter = "Excel Dosyası (*.xlsx)|*.xlsx",
                FileName = $"AkilliKontratRaporu_{DateTime.Now:yyyyMMdd_HHmm}.xlsx"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                gridView1.ExportToXlsx(sfd.FileName);
                MessageBox.Show("Sözleşme listesi Excel dosyasına aktarıldı.", "Dışa Aktarım Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}