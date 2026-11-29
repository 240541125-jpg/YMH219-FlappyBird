using System;
using System.Drawing;

namespace YMH219_FlappyBird
{
    public class Engel
    {
        public int XKonumu { get; private set; }
        public int Genislik { get; }
        public int UstBoruYukseklik { get; private set; }
        public int BoslukYuksekligi { get; set; } = 150;
        public bool GecildiMi { get; private set; }

        private readonly int _oyunAlaniYukseklik;
        private readonly int _baslangicX;
        private readonly Random _rastgele;

        public Engel(int baslangicX, int genislik, int oyunAlaniYukseklik, Random rastgele)
        {
            _baslangicX = baslangicX;
            Genislik = genislik;
            _oyunAlaniYukseklik = oyunAlaniYukseklik;
            _rastgele = rastgele;
            Sifirla(baslangicX);
        }

        public void HareketEt(int hiz)
        {
            XKonumu -= hiz;
        }

        public bool EkranDisindaMi()
        {
            return XKonumu + Genislik < 0;
        }

        public void Sifirla(int yeniX)
        {
            XKonumu = yeniX;
            GecildiMi = false;

            // Üst borunun yüksekliği ile alt borunun zemine taşmaması için güvenli aralık
            int minUst = 50;
            int maxUst = Math.Max(minUst + 20, _oyunAlaniYukseklik - BoslukYuksekligi - 60);
            UstBoruYukseklik = _rastgele.Next(minUst, maxUst + 1);
        }

        public int AltBoruYKonumu()
        {
            return UstBoruYukseklik + BoslukYuksekligi;
        }

        public int AltBoruYuksekligi()
        {
            int yukseklik = _oyunAlaniYukseklik - AltBoruYKonumu();
            return Math.Max(20, yukseklik);
        }

        public bool SkorArtmaliMi(int kusX)
        {
            if (!GecildiMi && XKonumu + Genislik < kusX)
            {
                GecildiMi = true;
                return true;
            }
            return false;
        }

        public Rectangle GetUstBounds()
        {
            return new Rectangle(XKonumu, 0, Genislik, UstBoruYukseklik);
        }

        public Rectangle GetAltBounds()
        {
            return new Rectangle(XKonumu, AltBoruYKonumu(), Genislik, AltBoruYuksekligi());
        }

        public void TamSifirla()
        {
            Sifirla(_baslangicX);
        }
    }
}