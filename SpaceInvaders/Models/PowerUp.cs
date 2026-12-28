using System.Drawing;

namespace SpaceInvaders.Models
{
    public class PowerUp : ObjekGame
    {
        // Encapsulation
        private float _kecepatanJatuh;
        private float _durasi;

        public bool IsCollected { get; private set; }

        // Constructor
        public PowerUp(float x, float y)
            : base(x, y, 25, 25)
        {
            _kecepatanJatuh = 100f;
            _durasi = 5f;
            IsCollected = false;
        }

        // Mengaktifkan power-up
        public float Ambil()
        {
            if (IsCollected)
                return 0;

            IsCollected = true;
            IsActive = false;

            return _durasi;
        }

        // Memperbarui posisi power-up
        public override void Update(float deltaTime)
        {
            Y += _kecepatanJatuh * deltaTime;

            if (Y > 600)
            {
                IsActive = false;
            }
        }

        // Menggambar power-up
        public override void Draw(Graphics graphics)
        {
            if (!IsActive)
                return;

            graphics.FillEllipse(
                Brushes.Gold,
                X,
                Y,
                Width,
                Height
            );

            graphics.DrawString(
                "2X",
                new Font("Arial", 9, FontStyle.Bold),
                Brushes.Black,
                X + 3,
                Y + 5
            );
        }
    }
}
