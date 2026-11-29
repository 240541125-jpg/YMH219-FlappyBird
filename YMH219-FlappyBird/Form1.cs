using System;
using System.Drawing;
using System.Windows.Forms;

namespace YMH219_FlappyBird
{
    public partial class Form1 : Form
    {
        private readonly Random _rastgele = new Random();
        private Kus _kus;
        private Engel _engel1;
        private Engel _engel2;
        private OyunYoneticisi _oyunYoneticisi;

        private const int KusX = 140;
        private const float KusBaslangicY = 220f;
        private const int BaslangicHizi = 6;

        public Form1()
        {
            InitializeComponent();
            KeyPreview = true;

            _kus = new Kus(KusBaslangicY, pbKus.Width, pbKus.Height);
            _engel1 = new Engel(520, pbUstBoru1.Width, pbZemin.Top, _rastgele);
            _engel2 = new Engel(840, pbUstBoru2.Width, pbZemin.Top, _rastgele);
            _oyunYoneticisi = new OyunYoneticisi { OyunHizi = BaslangicHizi };

            OyunuSifirla();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void tmrOyun_Tick(object sender, EventArgs e)
        {
            if (_oyunYoneticisi.OyunBittiMi)
                return;

            _kus.Guncelle();
            pbKus.Location = new Point(KusX, (int)_kus.YKonumu);

            EngeliIsle(_engel1, 840);
            EngeliIsle(_engel2, 840);
            EngelKontrolleriniGuncelle();

            if (_oyunYoneticisi.CarpismaKontrolEt(pbKus.Bounds, pbZemin.Top, _engel1, _engel2))
            {
                if (pbKus.Bottom > pbZemin.Top)
                {
                    pbKus.Top = pbZemin.Top - pbKus.Height;
                }

                OyunBittiEkraniniGoster();
            }
        }

        private void EngeliIsle(Engel engel, int yenidenBaslangicX)
        {
            engel.HareketEt(_oyunYoneticisi.OyunHizi);

            if (engel.SkorArtmaliMi(pbKus.Left))
            {
                _oyunYoneticisi.SkorArtir();
                lblSkor.Text = $"Skor: {_oyunYoneticisi.Skor}";
            }

            if (engel.EkranDisindaMi())
            {
                int hedefX = Math.Max(ClientSize.Width + 40, yenidenBaslangicX);
                engel.Sifirla(hedefX);
            }
        }

        private void EngelKontrolleriniGuncelle()
        {
            pbUstBoru1.Left = _engel1.XKonumu;
            pbUstBoru1.Height = _engel1.UstBoruYukseklik;
            pbUstBoru1.Top = 0;

            pbAltBoru1.Left = _engel1.XKonumu;
            pbAltBoru1.Top = _engel1.AltBoruYKonumu();
            pbAltBoru1.Height = _engel1.AltBoruYuksekligi();

            pbUstBoru2.Left = _engel2.XKonumu;
            pbUstBoru2.Height = _engel2.UstBoruYukseklik;
            pbUstBoru2.Top = 0;

            pbAltBoru2.Left = _engel2.XKonumu;
            pbAltBoru2.Top = _engel2.AltBoruYKonumu();
            pbAltBoru2.Height = _engel2.AltBoruYuksekligi();
        }

        private void OyunBittiEkraniniGoster()
        {
            tmrOyun.Stop();
            lblOyunBitti.BringToFront();
            btnYenidenBaslat.BringToFront();
            lblOyunBitti.Visible = true;
            btnYenidenBaslat.Visible = true;
        }

        private void OyunuSifirla()
        {
            _oyunYoneticisi.YenidenBaslat(BaslangicHizi);
            _kus.Sifirla(KusBaslangicY);
            pbKus.Location = new Point(KusX, (int)_kus.YKonumu);

            _engel1.Sifirla(520);
            _engel2.Sifirla(840);
            EngelKontrolleriniGuncelle();

            lblSkor.Text = "Skor: 0";
            lblOyunBitti.Visible = false;
            btnYenidenBaslat.Visible = false;

            this.Focus();
            tmrOyun.Start();
        }

        private void btnYenidenBaslat_Click(object sender, EventArgs e)
        {
            OyunuSifirla();
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (!_oyunYoneticisi.OyunBittiMi && (e.KeyCode == Keys.Space || e.KeyCode == Keys.Up))
            {
                _kus.Zipla();
            }
            else if (_oyunYoneticisi.OyunBittiMi && e.KeyCode == Keys.R)
            {
                OyunuSifirla();
            }
        }
    }
}