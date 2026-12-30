using System.Drawing;

namespace SpaceInvaders.Models
{
    public class AlienKuat : Musuh
    {
        // Encapsulation
        private int _hp;

        public int HP
        {
            get { return _hp; }
        }

        // Constructor
        public AlienKuat(float x, float y)
            : base(x, y, 40, 30, 60f)
        {
            _hp = 3;
        }

        // Mengurangi HP ketika terkena tembakan
        public override void TerimaDamage(int damage)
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

        // Implementasi tampilan alien kuat
        public override void Draw(Graphics graphics)
        {
            if (!IsActive)
                return;

            graphics.FillRectangle(
                Brushes.MediumPurple,
                X,
                Y,
                Width,
                Height
            );

            // Mata alien
            graphics.FillEllipse(
                Brushes.Yellow,
                X + 8,
                Y + 8,
                7,
                7
            );

            graphics.FillEllipse(
                Brushes.Yellow,
                X + 25,
                Y + 8,
                7,
                7
            );

            // Indikator HP
            graphics.DrawString(
                "HP: " + _hp,
                new Font("Arial", 8),
                Brushes.White,
                X,
                Y - 15
            );
        }
    }
}
