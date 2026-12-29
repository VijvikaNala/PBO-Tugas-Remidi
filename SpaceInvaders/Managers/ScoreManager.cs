namespace SpaceInvaders.Managers
{
    public class ScoreManager
    {
        // Encapsulation
        private int _score;

        public int Score
        {
            get { return _score; }
        }

        // Constructor
        public ScoreManager()
        {
            _score = 0;
        }

        // Menambahkan skor
        public void TambahSkor(int poin)
        {
            if (poin <= 0)
                return;

            _score += poin;
        }

        // Mengatur ulang skor
        public void Reset()
        {
            _score = 0;
        }
    }
}
