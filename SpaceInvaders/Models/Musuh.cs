using System.Drawing;

namespace SpaceInvaders.Models
{
    public abstract class Musuh : ObjekGame
    {
        // Encapsulation
        protected float Kecepatan;
        protected int ArahGerak;

        public virtual void TerimaDamage(int damage)
        {
            if (damage <= 0 || !IsActive)
            return;

            IsActive = false;
        }

        // Constructor
        protected Musuh(
            float x,
            float y,
            int width,
            int height,
            float kecepatan
        ) : base(x, y, width, height)
        {
            Kecepatan = kecepatan;
            ArahGerak = 1;
        }

        // Mengubah arah gerakan musuh
        public void BalikArah()
        {
            ArahGerak *= -1;
            Y += 20;
        }

        // Implementasi Update dari ObjekGame
        public override void Update(float deltaTime)
        {
            X += ArahGerak * Kecepatan * deltaTime;
        }

        // Setiap jenis musuh memiliki tampilan berbeda
        public abstract override void Draw(Graphics graphics);
    }
}
