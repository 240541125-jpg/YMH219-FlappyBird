using System.Drawing;

namespace YMH219_FlappyBird
{
    public class OyunYoneticisi
    {
        public int Skor { get; private set; }
        public int EnYuksekSkor { get; private set; }
        public int OyunHizi { get; set; } = 6;
        public bool OyunBittiMi { get; private set; }

        public void SkorArtir()
        {
            Skor++;
            if (Skor > EnYuksekSkor)
            {
                EnYuksekSkor = Skor;
            }
        }

        public bool CarpismaKontrolEt(Rectangle kusSiniri, int zeminY, params Engel[] engeller)
        {
            // Zemine veya en alt sınıra çarpma
            if (kusSiniri.Bottom >= zeminY)
            {
                OyunBittiMi = true;
                return true;
            }

            // Borulara çarpma
            foreach (Engel engel in engeller)
            {
                if (kusSiniri.IntersectsWith(engel.GetUstBounds()) ||
                    kusSiniri.IntersectsWith(engel.GetAltBounds()))
                {
                    OyunBittiMi = true;
                    return true;
                }
            }

            return false;
        }

        public void OyunuBitir()
        {
            OyunBittiMi = true;
        }

        public void YenidenBaslat(int baslangicHizi = 6)
        {
            Skor = 0;
            OyunHizi = baslangicHizi;
            OyunBittiMi = false;
        }
    }
}