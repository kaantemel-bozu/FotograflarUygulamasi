using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Fotograflar
{
    public partial class Form1 : Form
    {
        List<string> resimler = new List<string>();
        int index = 0;

        string[] uzantilar = { ".jpg", ".jpeg", ".png", ".bmp", ".gif" };

        Button butonSil = new Button();
        MenuStrip menu;
        bool tamEkran = false;

        // Listenin kaydedildiği dosya
        string kayitKlasoru = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Fotograflar");
        string kayitDosyasi;

        public Form1()
        {
            InitializeComponent();

            kayitDosyasi = Path.Combine(kayitKlasoru, "liste.txt");

            try
            {
                TasarimiUygula();

                this.KeyPreview = true;
                this.KeyDown += Form1_KeyDown;
                this.Resize += (s, e) => DuzeniAyarla();
                this.FormClosing += (s, e) => ListeyiKaydet();
                pictureBox1.LoadCompleted += PictureBox1_LoadCompleted;

                BaslangicResimleriniYukle();
            }
            catch (Exception ex)
            {
                HataGoster("Uygulama başlatılırken bir sorun oluştu.", ex);
            }
        }

        // ---------------- HATA YÖNETİMİ ----------------

        private void HataGoster(string mesaj, Exception ex)
        {
            MessageBox.Show(mesaj + "\n\nDetay: " + ex.Message,
                "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        // Bozuk veya silinmiş bir resim yüklenemezse uygulama çökmez, o resim atlanır
        private void PictureBox1_LoadCompleted(object sender, AsyncCompletedEventArgs e)
        {
            if (e.Cancelled || e.Error == null) return;

            if (index < 0 || index >= resimler.Count) return;

            string bozuk = Path.GetFileName(resimler[index]);
            resimler.RemoveAt(index);
            ListeyiKaydet();

            MessageBox.Show("Bu resim açılamadı ve listeden çıkarıldı:\n" + bozuk,
                "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);

            if (index >= resimler.Count)
                index = resimler.Count - 1;

            if (resimler.Count > 0)
            {
                ResmiGuncelle();
            }
            else
            {
                ListeBosEkrani();
            }
        }

        private void ListeBosEkrani()
        {
            pictureBox1.ImageLocation = null;
            pictureBox1.Image = null;
            index = 0;
            this.Text = "Resim yok";
        }

        // ---------------- KAYDET / YÜKLE ----------------

        private void ListeyiKaydet()
        {
            try
            {
                Directory.CreateDirectory(kayitKlasoru);
                File.WriteAllLines(kayitDosyasi, resimler);
            }
            catch
            {
                // Kaydedilemezse uygulama çökmesin, sessizce geç
            }
        }

        private bool KayitliListeyiYukle()
        {
            try
            {
                if (!File.Exists(kayitDosyasi)) return false;

                // Bilgisayarda hâlâ var olan resimleri al
                List<string> kayitli = File.ReadAllLines(kayitDosyasi)
                    .Where(x => !string.IsNullOrWhiteSpace(x) && File.Exists(x))
                    .ToList();

                if (kayitli.Count == 0) return false;

                resimler = kayitli;
                index = 0;
                ResmiGuncelle();
                return true;
            }
            catch
            {
                return false;
            }
        }

        // ---------------- TASARIM ----------------

        private void TasarimiUygula()
        {
            this.BackColor = Color.FromArgb(24, 24, 28);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(600, 450);

            pictureBox1.BackColor = Color.FromArgb(16, 16, 18);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.Anchor = AnchorStyles.None;

            butonSil.Click += button3_Click;
            this.Controls.Add(butonSil);

            ButonStili(button1, "◀  Geri", Color.FromArgb(52, 52, 62));
            ButonStili(button2, "İleri  ▶", Color.FromArgb(52, 52, 62));
            ButonStili(butonSil, "Sil", Color.FromArgb(170, 50, 50));

            button1.Anchor = AnchorStyles.None;
            button2.Anchor = AnchorStyles.None;
            butonSil.Anchor = AnchorStyles.None;

            yeniToolStripMenuItem.Text = "Klasör Aç";
            açToolStripMenuItem.Text = "Resim Ekle";

            menu = this.MainMenuStrip ?? Controls.OfType<MenuStrip>().FirstOrDefault();
            if (menu != null)
            {
                menu.BackColor = Color.FromArgb(34, 34, 40);
                menu.ForeColor = Color.White;

                foreach (ToolStripMenuItem ana in menu.Items.OfType<ToolStripMenuItem>())
                {
                    ana.ForeColor = Color.White;
                    foreach (ToolStripItem alt in ana.DropDownItems)
                    {
                        alt.BackColor = Color.FromArgb(34, 34, 40);
                        alt.ForeColor = Color.White;
                    }
                }
            }

            DuzeniAyarla();
        }

        private void ButonStili(Button btn, string yazi, Color renk)
        {
            Color hover = ControlPaint.Light(renk, 0.3f);

            btn.Text = yazi;
            btn.Size = new Size(120, 42);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = renk;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;

            btn.MouseEnter += (s, e) => btn.BackColor = hover;
            btn.MouseLeave += (s, e) => btn.BackColor = renk;
        }

        private void DuzeniAyarla()
        {
            int kenar = 15;
            int altAlan = 70;
            int ustBosluk = (menu != null) ? menu.Height : 0;

            pictureBox1.Location = new Point(kenar, ustBosluk + kenar);
            pictureBox1.Size = new Size(
                Math.Max(50, this.ClientSize.Width - 2 * kenar),
                Math.Max(50, this.ClientSize.Height - ustBosluk - altAlan - kenar));

            int y = this.ClientSize.Height - altAlan + 12;

            button1.Location = new Point(kenar, y);
            button2.Location = new Point(this.ClientSize.Width - kenar - button2.Width, y);
            butonSil.Location = new Point((this.ClientSize.Width - butonSil.Width) / 2, y);
        }

        // ---------------- RESİM YÜKLEME ----------------

        private void BaslangicResimleriniYukle()
        {
            // 1) Önce daha önce kaydedilen liste
            if (KayitliListeyiYukle()) return;

            // 2) Yoksa projedeki Resimler klasörü
            string projeKlasoru = Path.Combine(Application.StartupPath, @"..\..\Resimler");
            KlasoruYukle(projeKlasoru, false);

            // 3) Boşsa bilgisayarın Resimler klasörü
            if (resimler.Count == 0)
            {
                string resimlerKlasoru = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);
                KlasoruYukle(resimlerKlasoru, false);
            }

            if (resimler.Count == 0)
            {
                this.Text = "Resim yok - Klasör Aç menüsünden klasör seç";
            }
        }

        private void KlasoruYukle(string yol, bool mesajGoster)
        {
            try
            {
                if (!Directory.Exists(yol))
                {
                    if (mesajGoster) MessageBox.Show("Klasör bulunamadı!");
                    return;
                }

                List<string> yeniListe = new List<string>();

                foreach (string dosya in Directory.GetFiles(yol))
                {
                    if (uzantilar.Contains(Path.GetExtension(dosya).ToLower()))
                    {
                        yeniListe.Add(dosya);
                    }
                }

                if (yeniListe.Count == 0)
                {
                    if (mesajGoster) MessageBox.Show("Bu klasörde resim bulunamadı!");
                    return;
                }

                resimler = yeniListe;
                index = 0;
                ResmiGuncelle();
                ListeyiKaydet();
            }
            catch (UnauthorizedAccessException)
            {
                if (mesajGoster) MessageBox.Show("Bu klasöre erişim izni yok!");
            }
            catch (Exception ex)
            {
                if (mesajGoster) HataGoster("Klasör yüklenirken bir sorun oluştu.", ex);
            }
        }

        // ---------------- BUTONLAR ----------------

        // GERİ
        private void button1_Click(object sender, EventArgs e)
        {
            if (resimler.Count == 0) return;

            if (index > 0)
            {
                index--;
                ResmiGuncelle();
            }
            else
            {
                DialogResult cevap = MessageBox.Show(
                    "İlk resimdesiniz. Sona gitmek ister misiniz?",
                    "Bilgi",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (cevap == DialogResult.Yes)
                {
                    index = resimler.Count - 1;
                    ResmiGuncelle();
                }
            }
        }

        // İLERİ
        private void button2_Click(object sender, EventArgs e)
        {
            if (resimler.Count == 0) return;

            if (index < resimler.Count - 1)
            {
                index++;
                ResmiGuncelle();
            }
            else
            {
                DialogResult cevap = MessageBox.Show(
                    "Son resimdesiniz. Başa dönmek ister misiniz?",
                    "Bilgi",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (cevap == DialogResult.Yes)
                {
                    index = 0;
                    ResmiGuncelle();
                }
            }
        }

        // SİL (sadece listeden çıkarır, bilgisayardaki dosyayı silmez)
        private void button3_Click(object sender, EventArgs e)
        {
            if (resimler.Count == 0) return;

            DialogResult cevap = MessageBox.Show(
                "Bu resim listeden çıkarılsın mı?\n(Dosya bilgisayarından silinmez)",
                "Sil",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (cevap != DialogResult.Yes) return;

            resimler.RemoveAt(index);
            ListeyiKaydet();

            if (index >= resimler.Count)
                index = resimler.Count - 1;

            if (resimler.Count > 0)
                ResmiGuncelle();
            else
                ListeBosEkrani();
        }

        private void ResmiGuncelle()
        {
            if (index < 0 || index >= resimler.Count) return;

            try
            {
                pictureBox1.ImageLocation = resimler[index];
                this.Text = $"Resim: {index + 1} / {resimler.Count}  -  {Path.GetFileName(resimler[index])}";
            }
            catch (Exception ex)
            {
                HataGoster("Resim gösterilirken bir sorun oluştu.", ex);
            }
        }

        // ---------------- KLAVYE ----------------

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Right) button2.PerformClick();
            if (e.KeyCode == Keys.Left) button1.PerformClick();
            if (e.KeyCode == Keys.Delete) butonSil.PerformClick();
            if (e.KeyCode == Keys.F11) TamEkranDegistir();
        }

        private void TamEkranDegistir()
        {
            tamEkran = !tamEkran;

            if (tamEkran)
            {
                this.FormBorderStyle = FormBorderStyle.None;
                this.WindowState = FormWindowState.Maximized;
            }
            else
            {
                this.FormBorderStyle = FormBorderStyle.Sizable;
                this.WindowState = FormWindowState.Normal;
            }
        }

        // ---------------- MENÜ ----------------

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        // KLASÖR AÇ
        private void yeniToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                using (FolderBrowserDialog klasor = new FolderBrowserDialog())
                {
                    klasor.Description = "Resimlerin olduğu klasörü seç";
                    klasor.SelectedPath = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);

                    if (klasor.ShowDialog() == DialogResult.OK)
                    {
                        KlasoruYukle(klasor.SelectedPath, true);
                    }
                }
            }
            catch (Exception ex)
            {
                HataGoster("Klasör seçilirken bir sorun oluştu.", ex);
            }
        }

        // RESİM EKLE
        private void açToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog dosya = new OpenFileDialog())
                {
                    dosya.Filter = "Resimler|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                    dosya.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);

                    if (dosya.ShowDialog() == DialogResult.OK)
                    {
                        int mevcut = resimler.IndexOf(dosya.FileName);

                        if (mevcut >= 0)
                        {
                            index = mevcut; // zaten listede, ona git
                        }
                        else
                        {
                            resimler.Add(dosya.FileName);
                            index = resimler.Count - 1;
                            ListeyiKaydet();
                        }

                        ResmiGuncelle();
                    }
                }
            }
            catch (Exception ex)
            {
                HataGoster("Resim eklenirken bir sorun oluştu.", ex);
            }
        }
    }
}