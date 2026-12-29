namespace SpaceInvaders.Managers
{
    public class LevelManager
    {
        // Encapsulation
        private int _level;

        public int Level
        {
            get { return _level; }
        }

        // Constructor
        public LevelManager()
        {
            _level = 1;
        }

        // Menambah level permainan
        public void NaikLevel()
        {
            _level++;
        }

        // Menentukan jumlah musuh setiap level
        public int HitungJumlahMusuh()
        {
            return 5 + (_level - 1) * 2;
        }

        // Menentukan pengali kecepatan musuh
        public float HitungPengaliKecepatan()
        {
            return 1f + (_level - 1) * 0.15f;
        }

        // Mengatur ulang level
        public void Reset()
        {
            _level = 1;
        }
    }
}
