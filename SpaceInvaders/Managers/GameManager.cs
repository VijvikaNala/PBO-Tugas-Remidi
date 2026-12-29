using System.Collections.Generic;
using System.Drawing;
using SpaceInvaders.Models;
using System;

namespace SpaceInvaders.Managers
{
    public class GameManager
    {
        private const int LebarLayar = 750;
        private const int TinggiLayar = 600;

        private Pemain _pemain = null!;
        private List<Musuh> _musuh;
        private List<Peluru> _peluruPemain;
        private List<Peluru> _peluruMusuh;
        private List<PowerUp> _powerUps;

        private LevelManager _levelManager;
        private ScoreManager _scoreManager;

        private float _waktuTembakMusuh;
        private float _waktuTembakPemain;
        private float _durasiDoubleShot;

        private bool _gameOver;

        public int Score => _scoreManager.Score;
        public int Level => _levelManager.Level;
        public int HP => _pemain.HP;
        public bool GameOver => _gameOver;

        // Constructor
        public GameManager()
        {
            _levelManager = new LevelManager();
            _scoreManager = new ScoreManager();

            _musuh = new List<Musuh>();
            _peluruPemain = new List<Peluru>();
            _peluruMusuh = new List<Peluru>();
            _powerUps = new List<PowerUp>();

            MulaiPermainan();
        }

        // Memulai atau mengatur ulang permainan
        public void MulaiPermainan()
        {
            _pemain = new Pemain(350, 530, 50, 35);

            _musuh.Clear();
            _peluruPemain.Clear();
            _peluruMusuh.Clear();
            _powerUps.Clear();

            _levelManager.Reset();
            _scoreManager.Reset();

            _waktuTembakMusuh = 0;
            _waktuTembakPemain = 0;
            _durasiDoubleShot = 0;

            _gameOver = false;

            BuatMusuh();
        }

        // Membuat musuh sesuai level
        private void BuatMusuh()
        {
            int jumlahMusuh = _levelManager.HitungJumlahMusuh();

            for (int i = 0; i < jumlahMusuh; i++)
            {
                float x = 50 + (i % 10) * 65;
                float y = 50 + (i / 10) * 55;

                if (_levelManager.Level >= 3 && i % 3 == 0)
                {
                    _musuh.Add(new AlienKuat(x, y));
                }
                else if (_levelManager.Level >= 2 && i % 2 == 0)
                {
                    _musuh.Add(new AlienCepat(x, y));
                }
                else
                {
                    _musuh.Add(new AlienBiasa(x, y));
                }
            }
        }

        // Mengatur arah gerakan pemain
        public void AturGerakan(int arah)
        {
            if (!_gameOver)
                _pemain.AturGerakan(arah);
        }

        // Pemain menembakkan peluru
        public void Tembak()
        {
            if (_gameOver || _waktuTembakPemain > 0)
                return;

            if (_durasiDoubleShot > 0)
            {
                _peluruPemain.Add(
                    new Peluru(
                        _pemain.X + 5,
                        _pemain.Y,
                        5,
                        12,
                        400f,
                        -1
                    )
                );

                _peluruPemain.Add(
                    new Peluru(
                        _pemain.X + _pemain.Width - 10,
                        _pemain.Y,
                        5,
                        12,
                        400f,
                        -1
                    )
                );
            }
            else
            {
                _peluruPemain.Add(
                    new Peluru(
                        _pemain.X + _pemain.Width / 2f - 2.5f,
                        _pemain.Y,
                        5,
                        12,
                        400f,
                        -1
                    )
                );
            }

            _waktuTembakPemain = 0.3f;
        }

        // Memperbarui seluruh objek permainan
        public void Update(float deltaTime)
        {
            if (_gameOver)
                return;

            _waktuTembakPemain -= deltaTime;
            _waktuTembakMusuh += deltaTime;

            if (_durasiDoubleShot > 0)
                _durasiDoubleShot -= deltaTime;

            _pemain.Update(deltaTime);

            // Membatasi gerakan pemain
            _pemain.BatasiPosisi(LebarLayar);

            foreach (Musuh musuh in _musuh)
                musuh.Update(deltaTime);

            foreach (Peluru peluru in _peluruPemain)
                peluru.Update(deltaTime);

            foreach (Peluru peluru in _peluruMusuh)
                peluru.Update(deltaTime);

            foreach (PowerUp powerUp in _powerUps)
                powerUp.Update(deltaTime);

            PeriksaBatasMusuh();
            PeriksaTembakanMusuh();
            PeriksaTabrakan();
            PeriksaLevel();

            _musuh.RemoveAll(m => !m.IsActive);
            _peluruPemain.RemoveAll(p => !p.IsActive);
            _peluruMusuh.RemoveAll(p => !p.IsActive);
            _powerUps.RemoveAll(p => !p.IsActive);
        }

        // Membalik arah musuh ketika mencapai batas layar
        private void PeriksaBatasMusuh()
        {
            foreach (Musuh musuh in _musuh)
            {
                if (musuh.IsActive &&
                    (musuh.X <= 0 ||
                     musuh.X + musuh.Width >= LebarLayar))
                {
                    foreach (Musuh semuaMusuh in _musuh)
                    {
                        if (semuaMusuh.IsActive)
                            semuaMusuh.BalikArah();
                    }

                    break;
                }

                if (musuh.IsActive &&
                    musuh.Y + musuh.Height >= _pemain.Y)
                {
                    _gameOver = true;
                    return;
                }
            }
        }

        // Musuh menembakkan peluru secara berkala
        private void PeriksaTembakanMusuh()
        {
            if (_waktuTembakMusuh < 1.5f)
                return;

            _waktuTembakMusuh = 0;

            foreach (Musuh musuh in _musuh)
            {
                if (!musuh.IsActive)
                    continue;

                _peluruMusuh.Add(
                    new Peluru(
                        musuh.X + musuh.Width / 2f,
                        musuh.Y + musuh.Height,
                        5,
                        12,
                        220f,
                        1
                    )
                );

                break;
            }
        }

        // Memeriksa tabrakan antar objek
        private void PeriksaTabrakan()
        {
            foreach (Peluru peluru in _peluruPemain)
            {
                foreach (Musuh musuh in _musuh)
                {
                    if (!peluru.IsActive || !musuh.IsActive)
                        continue;

                    if (peluru.Bounds.IntersectsWith(musuh.Bounds))
                    {
                        peluru.SetTidakAktif();

                        bool musuhMasihAktif = musuh.IsActive;

                        musuh.TerimaDamage(1);

                        if (musuhMasihAktif && !musuh.IsActive)
                        {
                            _scoreManager.TambahSkor(10);

                        if (Random.Shared.Next(100) < 20)
                            {
                                _powerUps.Add(new PowerUp(musuh.X, musuh.Y));
                            }
                        }
                    }
                }
            }

            foreach (Peluru peluru in _peluruMusuh)
            {
                if (peluru.IsActive &&
                    peluru.Bounds.IntersectsWith(_pemain.Bounds))
                {
                    peluru.SetTidakAktif();
                    _pemain.TerimaDamage(1);

                    if (!_pemain.IsActive)
                        _gameOver = true;
                }
            }

            foreach (PowerUp powerUp in _powerUps)
            {
                if (powerUp.IsActive &&
                    powerUp.Bounds.IntersectsWith(_pemain.Bounds))
                {
                    _durasiDoubleShot = powerUp.Ambil();
                }
            }
        }

        // Memeriksa apakah level sudah selesai
        private void PeriksaLevel()
        {
            if (_gameOver)
            return;
    
            if (_musuh.Count == 0)
            {
                _levelManager.NaikLevel();
                BuatMusuh();
            }
        }

        // Menggambar seluruh objek permainan
        public void Draw(Graphics graphics)
        {
            _pemain.Draw(graphics);

            foreach (Musuh musuh in _musuh)
                musuh.Draw(graphics);

            foreach (Peluru peluru in _peluruPemain)
                peluru.Draw(graphics);

            foreach (Peluru peluru in _peluruMusuh)
                peluru.Draw(graphics);

            foreach (PowerUp powerUp in _powerUps)
                powerUp.Draw(graphics);
        }
    }
}
