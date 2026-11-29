using System.Drawing;

namespace YMH219_FlappyBird
{
    public class Kus
    {
        public float YKonumu { get; private set; }
        public float DikeyHiz { get; private set; }
        public float YerCekimi { get; set; } = 0.65f;
        public float ZiplaGucu { get; set; } = -9.5f;

        private readonly Rectangle _sinirlar;

        public Kus(float baslangicY, int genislik, int yukseklik)
        {
            YKonumu = baslangicY;
            DikeyHiz = 0f;
            _sinirlar = new Rectangle(0, 0, genislik, yukseklik);
        }

        public void Zipla()
        {
            DikeyHiz = ZiplaGucu;
        }

        public void Guncelle()
        {
            DikeyHiz += YerCekimi;
            YKonumu += DikeyHiz;

            // Tavan sınırını aşmasını engelle
            if (YKonumu < 0)
            {
                YKonumu = 0;
                DikeyHiz = 0;
            }
        }

        public void Sifirla(float yeniY)
        {
            YKonumu = yeniY;
            DikeyHiz = 0f;
        }

        public Rectangle GetBounds(int x, int genislik, int yukseklik)
        {
            return new Rectangle(x, (int)YKonumu, genislik, yukseklik);
        }
    }
}