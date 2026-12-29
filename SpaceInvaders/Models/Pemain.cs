using System.Drawing;

namespace SpaceInvaders.Models
{
    public class Pemain : ObjekGame
    {
        // Encapsulation
        private float _kecepatan;
        private int _hp;
        private int _arahGerak;

        public int HP
        {
            get { return _hp; }
        }

        public void BatasiPosisi(float lebarLayar)
        {
            if (X < 0)
            X = 0;

            if (X + Width > lebarLayar)
            X = lebarLayar - Width;
        }

        // Constructor
        public Pemain(float x, float y, int width, int height)
            : base(x, y, width, height)
        {
            _kecepatan = 300f;
            _hp = 3;
            _arahGerak = 0;
        }

        // Mengatur arah gerakan pemain
        public void AturGerakan(int arah)
        {
            if (arah < -1 || arah > 1)
                return;

            _arahGerak = arah;
        }

        // Mengurangi HP pemain
        public void TerimaDamage(int damage)
        {
            if (damage <= 0 || !IsActive)
                return;

            _hp -= damage;

            if (_hp <= 0)
            {
                _hp = 0;
                IsActive = false;
            }
        }

        // Implementasi Update dari ObjekGame
        public override void Update(float deltaTime)
        {
            X += _arahGerak * _kecepatan * deltaTime;
        }

        // Implementasi Draw dari ObjekGame
        public override void Draw(Graphics graphics)
        {
            PointF[] bentukPesawat =
            {
                new PointF(X + Width / 2f, Y),
                new PointF(X + Width, Y + Height),
                new PointF(X + Width / 2f, Y + Height * 0.75f),
                new PointF(X, Y + Height)
            };

            graphics.FillPolygon(
                Brushes.LimeGreen,
                bentukPesawat
            );
        }
    }
}
