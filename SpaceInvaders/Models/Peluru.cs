using System.Drawing;

namespace SpaceInvaders.Models
{
    public class Peluru : ObjekGame
    {
        // Encapsulation
        private float _kecepatan;
        private int _arah;

        // Constructor
        public Peluru(
            float x,
            float y,
            int width,
            int height,
            float kecepatan,
            int arah
        ) : base(x, y, width, height)
        {
            _kecepatan = kecepatan;
            _arah = arah;
        }

        // Mengatur pergerakan peluru
        public override void Update(float deltaTime)
        {
            Y += _arah * _kecepatan * deltaTime;

            if (Y < -Height || Y > 600)
            {
                IsActive = false;
            }
        }

        // Menggambar peluru
        public override void Draw(Graphics graphics)
        {
            if (!IsActive)
                return;

            Brush warna = _arah < 0
                ? Brushes.Yellow
                : Brushes.Red;

            graphics.FillRectangle(
                warna,
                X,
                Y,
                Width,
                Height
            );
        }
    }
}
