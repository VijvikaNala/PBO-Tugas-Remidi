using System.Drawing;

namespace SpaceInvaders.Models
{
    public abstract class ObjekGame
    {
        // Encapsulation: properti dengan akses terbatas
        public float X { get; protected set; }
        public float Y { get; protected set; }

        public int Width { get; protected set; }
        public int Height { get; protected set; }

        public bool IsActive { get; protected set; }

        // Area objek untuk mendeteksi tabrakan
        public RectangleF Bounds
        {
            get { return new RectangleF(X, Y, Width, Height); }
        }

        public void SetTidakAktif()
        {
            IsActive = false;
        }

        // Constructor
        protected ObjekGame(float x, float y, int width, int height)
        {
            X = x;
            Y = y;
            Width = width;
            Height = height;
            IsActive = true;
        }

        // Abstraction: setiap objek wajib memiliki perilaku Update dan Draw
        public abstract void Update(float deltaTime);

        public abstract void Draw(Graphics graphics);
    }
}