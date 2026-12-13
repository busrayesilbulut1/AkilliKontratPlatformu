using DevExpress.Utils;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace AkilliKontratPlatformu
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private RibbonControl ribbonControl1;
        private RibbonPage ribbonPage1;
        private RibbonPageGroup rpgIslemler;
        private RibbonPageGroup rpgAkilliAraclar;

        private BarButtonItem btnYeniSozlesme;
        private BarButtonItem btnKaydetGuncelle;
        private BarButtonItem btnSil;
        private BarButtonItem btnButunlukDogrula;
        private BarButtonItem btnYapayZekaAnaliz;
        private BarButtonItem btnExcelAktar;

        private PanelControl pnlSolAlan;
        private Panel pnlUstBaslik;
        private LabelControl lblPlatformBaslik;
        private LabelControl lblPlatformAltBaslik;

        private TableLayoutPanel tblKpiKartlar;
        private PanelControl pnlKpiToplam;
        private LabelControl lblKpiToplamBaslik;
        private LabelControl lblKpiToplamDeger;

        private PanelControl pnlKpiHacim;
        private LabelControl lblKpiHacimBaslik;
        private LabelControl lblKpiHacimDeger;

        private PanelControl pnlKpiKritik;
        private LabelControl lblKpiKritikBaslik;
        private LabelControl lblKpiKritikDeger;

        private PanelControl pnlGridKart;
        private GridControl gridSozlesmeler;
        private GridView gridView1;

        private PanelControl pnlDetay;
        private Panel pnlDetayHeader;
        private LabelControl lblDetayBaslik;

        private TextEdit txtBaslik;
        private TextEdit txtTarafAdi;
        private ComboBoxEdit cmbTur;
        private TextEdit calcTutar;
        private DateEdit dtBaslangic;
        private DateEdit dtBitis;
        private TextEdit txtApiKey;
        private MemoEdit memoIcerik;
        private MemoEdit memoAiSonuc;
        private SimpleButton btnHizliKaydet;
        private SimpleButton btnHizliAi;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            Color renkZemin = Color.FromArgb(241, 245, 249);       // Slate-100
            Color renkYuzey = Color.White;                         // Saf Beyaz Kart
            Color renkKoyuBaslik = Color.FromArgb(15, 23, 42);     // Slate-900
            Color renkEtiket = Color.FromArgb(71, 85, 105);        // Slate-600
            Color renkAltMetin = Color.FromArgb(100, 116, 139);    // Slate-500
            Color renkEmerald = Color.FromArgb(5, 150, 105);       // Emerald-600
            Color renkAmber = Color.FromArgb(217, 119, 6);         // Amber-600

            this.ribbonControl1 = new RibbonControl();
            this.ribbonPage1 = new RibbonPage("Sözleşme Yönetimi");
            this.rpgIslemler = new RibbonPageGroup("Kayıt && İmza");
            this.rpgAkilliAraclar = new RibbonPageGroup("Denetim && Yapay Zeka");

            this.btnYeniSozlesme = new BarButtonItem();
            this.btnKaydetGuncelle = new BarButtonItem();
            this.btnSil = new BarButtonItem();
            this.btnButunlukDogrula = new BarButtonItem();
            this.btnYapayZekaAnaliz = new BarButtonItem();
            this.btnExcelAktar = new BarButtonItem();

            this.pnlSolAlan = new PanelControl();
            this.pnlUstBaslik = new Panel();
            this.lblPlatformBaslik = new LabelControl();
            this.lblPlatformAltBaslik = new LabelControl();

            this.tblKpiKartlar = new TableLayoutPanel();
            this.pnlKpiToplam = new PanelControl();
            this.lblKpiToplamBaslik = new LabelControl();
            this.lblKpiToplamDeger = new LabelControl();

            this.pnlKpiHacim = new PanelControl();
            this.lblKpiHacimBaslik = new LabelControl();
            this.lblKpiHacimDeger = new LabelControl();

            this.pnlKpiKritik = new PanelControl();
            this.lblKpiKritikBaslik = new LabelControl();
            this.lblKpiKritikDeger = new LabelControl();

            this.pnlGridKart = new PanelControl();
            this.gridSozlesmeler = new GridControl();
            this.gridView1 = new GridView();

            this.pnlDetay = new PanelControl();
            this.pnlDetayHeader = new Panel();
            this.lblDetayBaslik = new LabelControl();

            this.txtBaslik = new TextEdit();
            this.txtTarafAdi = new TextEdit();
            this.cmbTur = new ComboBoxEdit();
            this.calcTutar = new TextEdit();
            this.dtBaslangic = new DateEdit();
            this.dtBitis = new DateEdit();
            this.txtApiKey = new TextEdit();
            this.memoIcerik = new MemoEdit();
            this.memoAiSonuc = new MemoEdit();
            this.btnHizliKaydet = new SimpleButton();
            this.btnHizliAi = new SimpleButton();

            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlSolAlan)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlKpiToplam)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlKpiHacim)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlKpiKritik)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlGridKart)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridSozlesmeler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlDetay)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtBaslik.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTarafAdi.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbTur.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.calcTutar.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtBaslangic.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtBitis.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtApiKey.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.memoIcerik.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.memoAiSonuc.Properties)).BeginInit();
            this.pnlSolAlan.SuspendLayout();
            this.pnlUstBaslik.SuspendLayout();
            this.tblKpiKartlar.SuspendLayout();
            this.pnlKpiToplam.SuspendLayout();
            this.pnlKpiHacim.SuspendLayout();
            this.pnlKpiKritik.SuspendLayout();
            this.pnlGridKart.SuspendLayout();
            this.pnlDetay.SuspendLayout();
            this.pnlDetayHeader.SuspendLayout();
            this.SuspendLayout();

            // Ribbon (Sade & Modern)
            this.ribbonControl1.Dock = DockStyle.Top;
            this.ribbonControl1.RibbonStyle = RibbonControlStyle.Office365;
            this.ribbonControl1.ShowApplicationButton = DefaultBoolean.False;
            this.ribbonControl1.ToolbarLocation = RibbonQuickAccessToolbarLocation.Hidden;
            this.ribbonControl1.Pages.Add(this.ribbonPage1);
            this.ribbonPage1.Groups.AddRange(new[] { this.rpgIslemler, this.rpgAkilliAraclar });

            this.btnYeniSozlesme.Caption = "Yeni Sözleşme";
            this.btnKaydetGuncelle.Caption = "Kaydet && SHA-256 İmzala";
            this.btnSil.Caption = "Kaydı Sil";
            this.btnButunlukDogrula.Caption = "Bütünlük Doğrula";
            this.btnYapayZekaAnaliz.Caption = "Gemini AI Risk Analizi";
            this.btnExcelAktar.Caption = "Excel Raporu";

            this.ribbonControl1.Items.AddRange(new BarItem[] {
                this.btnYeniSozlesme, this.btnKaydetGuncelle, this.btnSil,
                this.btnButunlukDogrula, this.btnYapayZekaAnaliz, this.btnExcelAktar
            });

            this.rpgIslemler.ItemLinks.Add(this.btnYeniSozlesme);
            this.rpgIslemler.ItemLinks.Add(this.btnKaydetGuncelle);
            this.rpgIslemler.ItemLinks.Add(this.btnSil);

            this.rpgAkilliAraclar.ItemLinks.Add(this.btnButunlukDogrula);
            this.rpgAkilliAraclar.ItemLinks.Add(this.btnYapayZekaAnaliz);
            this.rpgAkilliAraclar.ItemLinks.Add(this.btnExcelAktar);

            // Sol Çalışma Alanı
            this.pnlSolAlan.Dock = DockStyle.Fill;
            this.pnlSolAlan.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlSolAlan.Appearance.BackColor = renkZemin;
            this.pnlSolAlan.Appearance.Options.UseBackColor = true;
            this.pnlSolAlan.Padding = new Padding(22, 16, 18, 22);

            // Üst Başlık
            this.pnlUstBaslik.Dock = DockStyle.Top;
            this.pnlUstBaslik.Height = 56;
            this.pnlUstBaslik.BackColor = renkZemin;

            this.lblPlatformBaslik.Text = "Sözleşme Portföyü && Denetim Kayıtları";
            this.lblPlatformBaslik.Appearance.Font = new Font("Segoe UI Semibold", 14.5F, FontStyle.Bold);
            this.lblPlatformBaslik.Appearance.ForeColor = renkKoyuBaslik;
            this.lblPlatformBaslik.Location = new Point(0, 0);

            this.lblPlatformAltBaslik.Text = "Kriptografik SHA-256 bütünlük korumalı sözleşme havuzu, vade otomasyonu ve yapay zeka risk denetimi";
            this.lblPlatformAltBaslik.Appearance.Font = new Font("Segoe UI", 9.2F);
            this.lblPlatformAltBaslik.Appearance.ForeColor = renkAltMetin;
            this.lblPlatformAltBaslik.Location = new Point(2, 30);

            this.pnlUstBaslik.Controls.Add(this.lblPlatformBaslik);
            this.pnlUstBaslik.Controls.Add(this.lblPlatformAltBaslik);

            // KPI Özet Kartları (3 Sütun)
            this.tblKpiKartlar.Dock = DockStyle.Top;
            this.tblKpiKartlar.Height = 86;
            this.tblKpiKartlar.ColumnCount = 3;
            this.tblKpiKartlar.RowCount = 1;
            this.tblKpiKartlar.Padding = new Padding(0, 2, 0, 12);
            this.tblKpiKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            this.tblKpiKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            this.tblKpiKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));

            void KurKpiKarti(PanelControl kart, LabelControl lblBaslik, LabelControl lblDeger, string baslik, Color degerRengi, Padding margin)
            {
                kart.Dock = DockStyle.Fill;
                kart.Margin = margin;
                kart.Appearance.BackColor = renkYuzey;
                kart.Appearance.Options.UseBackColor = true;
                kart.Padding = new Padding(14, 10, 14, 10);

                lblBaslik.Text = baslik;
                lblBaslik.Appearance.Font = new Font("Segoe UI Semibold", 8.2F, FontStyle.Bold);
                lblBaslik.Appearance.ForeColor = renkAltMetin;
                lblBaslik.Location = new Point(14, 10);

                lblDeger.Text = "0";
                lblDeger.Appearance.Font = new Font("Segoe UI Semibold", 13.5F, FontStyle.Bold);
                lblDeger.Appearance.ForeColor = degerRengi;
                lblDeger.Location = new Point(14, 32);

                kart.Controls.Add(lblBaslik);
                kart.Controls.Add(lblDeger);
            }

            KurKpiKarti(this.pnlKpiToplam, this.lblKpiToplamBaslik, this.lblKpiToplamDeger, "TOPLAM SÖZLEŞME", renkKoyuBaslik, new Padding(0, 0, 8, 0));
            KurKpiKarti(this.pnlKpiHacim, this.lblKpiHacimBaslik, this.lblKpiHacimDeger, "PORTFÖY HACMİ", renkEmerald, new Padding(4, 0, 4, 0));
            KurKpiKarti(this.pnlKpiKritik, this.lblKpiKritikBaslik, this.lblKpiKritikDeger, "KRİTİK / YAKLAŞAN VADE", renkAmber, new Padding(8, 0, 0, 0));

            this.tblKpiKartlar.Controls.Add(this.pnlKpiToplam, 0, 0);
            this.tblKpiKartlar.Controls.Add(this.pnlKpiHacim, 1, 0);
            this.tblKpiKartlar.Controls.Add(this.pnlKpiKritik, 2, 0);

            // Tablo Kartı
            this.pnlGridKart.Dock = DockStyle.Fill;
            this.pnlGridKart.Appearance.BackColor = renkYuzey;
            this.pnlGridKart.Appearance.Options.UseBackColor = true;
            this.pnlGridKart.Padding = new Padding(1);

            this.gridSozlesmeler.Dock = DockStyle.Fill;
            this.gridSozlesmeler.MainView = this.gridView1;
            this.gridView1.GridControl = this.gridSozlesmeler;
            this.gridView1.OptionsBehavior.Editable = false;
            this.gridView1.OptionsView.ShowGroupPanel = false;
            this.gridView1.OptionsView.ShowAutoFilterRow = true;
            this.gridView1.OptionsView.ShowIndicator = false;
            this.gridView1.OptionsView.EnableAppearanceEvenRow = true;
            this.gridView1.OptionsView.ShowVerticalLines = DefaultBoolean.False;
            this.gridView1.RowHeight = 36;
            this.gridView1.ColumnPanelRowHeight = 40;
            this.gridView1.Appearance.HeaderPanel.Options.UseBackColor = true;
            this.gridView1.Appearance.HeaderPanel.Options.UseForeColor = true;
            this.gridView1.Appearance.HeaderPanel.BackColor = Color.FromArgb(248, 250, 252);
            this.gridView1.Appearance.HeaderPanel.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            this.gridView1.Appearance.HeaderPanel.ForeColor = renkEtiket;
            this.gridView1.Appearance.Row.Font = new Font("Segoe UI", 9.5F);
            this.gridView1.Appearance.EvenRow.Options.UseBackColor = true;
            this.gridView1.Appearance.EvenRow.BackColor = Color.FromArgb(248, 250, 252);

            this.pnlGridKart.Controls.Add(this.gridSozlesmeler);

            this.pnlSolAlan.Controls.Add(this.pnlGridKart);
            this.pnlSolAlan.Controls.Add(this.tblKpiKartlar);
            this.pnlSolAlan.Controls.Add(this.pnlUstBaslik);

            // Sağ Denetçi Kartı (WXI DevExpress Kontrolleri)
            this.pnlDetay.Dock = DockStyle.Right;
            this.pnlDetay.Width = 530;
            this.pnlDetay.Appearance.BackColor = renkYuzey;
            this.pnlDetay.Appearance.Options.UseBackColor = true;

            this.pnlDetayHeader.Dock = DockStyle.Top;
            this.pnlDetayHeader.Height = 48;
            this.pnlDetayHeader.BackColor = renkKoyuBaslik;
            this.pnlDetayHeader.Padding = new Padding(20, 0, 20, 0);

            this.lblDetayBaslik.Text = "SÖZLEŞME DENETÇİSİ && YAPAY ZEKA ANALİZİ";
            this.lblDetayBaslik.Appearance.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            this.lblDetayBaslik.Appearance.ForeColor = Color.White;
            this.lblDetayBaslik.AutoSizeMode = LabelAutoSizeMode.None;
            this.lblDetayBaslik.Dock = DockStyle.Fill;
            this.lblDetayBaslik.Appearance.TextOptions.VAlignment = VertAlignment.Center;
            this.pnlDetayHeader.Controls.Add(this.lblDetayBaslik);
            this.pnlDetay.Controls.Add(this.pnlDetayHeader);

            int y = 64;
            void EkleBolumBasligi(string baslik)
            {
                var lblBolum = new LabelControl
                {
                    Text = baslik,
                    Location = new Point(20, y)
                };
                lblBolum.Appearance.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold);
                lblBolum.Appearance.ForeColor = renkAltMetin;
                this.pnlDetay.Controls.Add(lblBolum);
                y += 22;
            }

            void EkleSatir(string etiket, Control ctrl, int yukseklik = 30)
            {
                var lbl = new LabelControl
                {
                    Text = etiket,
                    Location = new Point(20, y + 6)
                };
                lbl.Appearance.Font = new Font("Segoe UI", 9F);
                lbl.Appearance.ForeColor = renkEtiket;

                ctrl.Location = new Point(150, y);
                ctrl.Size = new Size(358, yukseklik);
                ctrl.Font = new Font("Segoe UI", 9.5F);
                this.pnlDetay.Controls.Add(lbl);
                this.pnlDetay.Controls.Add(ctrl);
                y += yukseklik + 8;
            }

            EkleBolumBasligi("1. SÖZLEŞME KÜNYESİ VE FİNANSAL KOŞULLAR");
            EkleSatir("Sözleşme Başlığı", this.txtBaslik);
            EkleSatir("Karşı Taraf", this.txtTarafAdi);

            this.cmbTur.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.cmbTur.Properties.Items.AddRange(new object[] { "Hizmet Sözleşmesi", "Kira Sözleşmesi", "Gizlilik (NDA)", "Yazılım Lisans", "Tedarik" });
            this.cmbTur.SelectedIndex = 0;
            EkleSatir("Sözleşme Türü", this.cmbTur);
            EkleSatir("Tutar (TL)", this.calcTutar);

            EkleSatir("Başlangıç Tarihi", this.dtBaslangic);
            EkleSatir("Bitiş Tarihi", this.dtBitis);

            y += 4;
            EkleBolumBasligi("2. METİN İÇERİĞİ VE GEMINI AI RİSK DENETİMİ");
            this.txtApiKey.Properties.PasswordChar = '•';
            this.txtApiKey.Properties.NullValuePrompt = "Gemini API Key veya çevrimdışı test için DEMO yazın...";
            this.txtApiKey.Properties.NullValuePromptShowForEmptyValue = true;
            EkleSatir("API Anahtarı", this.txtApiKey);

            EkleSatir("Sözleşme Metni", this.memoIcerik, 96);

            this.memoAiSonuc.Properties.ReadOnly = true;
            this.memoAiSonuc.Properties.Appearance.BackColor = Color.FromArgb(248, 250, 252);
            this.memoAiSonuc.Properties.Appearance.ForeColor = renkKoyuBaslik;
            EkleSatir("AI Risk && Özet", this.memoAiSonuc, 128);

            // Alt Hızlı Aksiyon Butonları
            this.btnHizliAi.Text = "Gemini AI Risk Analizi";
            this.btnHizliAi.Location = new Point(150, y + 2);
            this.btnHizliAi.Size = new Size(174, 34);
            this.btnHizliAi.Appearance.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);

            this.btnHizliKaydet.Text = "Kaydet && İmzala";
            this.btnHizliKaydet.Location = new Point(334, y + 2);
            this.btnHizliKaydet.Size = new Size(174, 34);
            this.btnHizliKaydet.Appearance.BackColor = renkEmerald;
            this.btnHizliKaydet.Appearance.ForeColor = Color.White;
            this.btnHizliKaydet.Appearance.Options.UseBackColor = true;
            this.btnHizliKaydet.Appearance.Options.UseForeColor = true;
            this.btnHizliKaydet.Appearance.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);

            this.pnlDetay.Controls.Add(this.btnHizliAi);
            this.pnlDetay.Controls.Add(this.btnHizliKaydet);

            // Form1 Ana Pencere
            this.ClientSize = new Size(1380, 780);
            this.Appearance.BackColor = renkZemin;
            this.Appearance.Options.UseBackColor = true;
            this.Controls.Add(this.pnlSolAlan);
            this.Controls.Add(this.pnlDetay);
            this.Controls.Add(this.ribbonControl1);
            this.Text = "Akıllı Kontrat Yönetim Platformu";
            this.StartPosition = FormStartPosition.CenterScreen;

            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlSolAlan)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlKpiToplam)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlKpiHacim)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlKpiKritik)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlGridKart)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridSozlesmeler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlDetay)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtBaslik.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTarafAdi.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbTur.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.calcTutar.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtBaslangic.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtBitis.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtApiKey.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.memoIcerik.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.memoAiSonuc.Properties)).EndInit();
            this.pnlSolAlan.ResumeLayout(false);
            this.pnlUstBaslik.ResumeLayout(false);
            this.pnlUstBaslik.PerformLayout();
            this.tblKpiKartlar.ResumeLayout(false);
            this.pnlKpiToplam.ResumeLayout(false);
            this.pnlKpiToplam.PerformLayout();
            this.pnlKpiHacim.ResumeLayout(false);
            this.pnlKpiHacim.PerformLayout();
            this.pnlKpiKritik.ResumeLayout(false);
            this.pnlKpiKritik.PerformLayout();
            this.pnlGridKart.ResumeLayout(false);
            this.pnlDetay.ResumeLayout(false);
            this.pnlDetay.PerformLayout();
            this.pnlDetayHeader.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}