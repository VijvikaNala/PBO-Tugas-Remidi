using System.Drawing;

namespace SpaceInvaders.Models
{
    public class AlienBiasa : Musuh
    {
        // Constructor
        public AlienBiasa(float x, float y)
            : base(x, y, 35, 25, 80f)
        {
        }

        // Implementasi tampilan alien biasa
        public override void Draw(Graphics graphics)
        {
            if (!IsActive)
                return;

            graphics.FillEllipse(
                Brushes.LightGreen,
                X,
                Y,
                Width,
                Height
            );

            // Mata alien
            graphics.FillEllipse(
                Brushes.Black,
                X + 8,
                Y + 8,
                5,
                5
            );

            graphics.FillEllipse(
                Brushes.Black,
                X + 22,
                Y + 8,
                5,
                5
            );
        }
    }
}
