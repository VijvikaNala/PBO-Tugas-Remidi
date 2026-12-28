using System.Drawing;

namespace SpaceInvaders.Models
{
    public class AlienCepat : Musuh
    {
        // Constructor
        public AlienCepat(float x, float y)
            : base(x, y, 30, 22, 150f)
        {
        }

        // Implementasi tampilan alien cepat
        public override void Draw(Graphics graphics)
        {
            if (!IsActive)
                return;

            // Tubuh alien berbentuk segitiga
            PointF[] bentukAlien =
            {
                new PointF(X + Width / 2f, Y),
                new PointF(X + Width, Y + Height),
                new PointF(X, Y + Height)
            };

            graphics.FillPolygon(
                Brushes.OrangeRed,
                bentukAlien
            );

            // Mata alien
            graphics.FillEllipse(
                Brushes.Black,
                X + 9,
                Y + 10,
                4,
                4
            );

            graphics.FillEllipse(
                Brushes.Black,
                X + 19,
                Y + 10,
                4,
                4
            );
        }
    }
}
