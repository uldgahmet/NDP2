using System;
using System.Collections;

namespace Proje1
{
    public class DiziListe : IEnumerable
    {
        private object[] _elemanlar;
        private int _elemanSayisi;

        public int ElemanSayisi => _elemanSayisi;

        public DiziListe(int kapasite = 4)
        {
            if (kapasite < 0) throw new ArgumentOutOfRangeException(nameof(kapasite));
            _elemanlar = new object[kapasite == 0 ? 4 : kapasite];
            _elemanSayisi = 0;
        }

        public object this[int indeks]
        {
            get
            {
                if (indeks < 0 || indeks >= _elemanSayisi)
                    throw new IndexOutOfRangeException("Geçersiz indeks.");
                return _elemanlar[indeks];
            }
            set
            {
                if (indeks < 0 || indeks >= _elemanSayisi)
                    throw new IndexOutOfRangeException("Geçersiz indeks.");
                _elemanlar[indeks] = value;
            }
        }

        private void KapasiteKontrol()
        {
            if (_elemanSayisi == _elemanlar.Length)
            {
                object[] yeniDizi = new object[_elemanlar.Length * 2];
                Array.Copy(_elemanlar, yeniDizi, _elemanSayisi);
                _elemanlar = yeniDizi;
            }
        }

        public void SonaEkle(object deger)
        {
            KapasiteKontrol();
            _elemanlar[_elemanSayisi++] = deger;
        }

        public void ArayaEkle(int indeks, object deger)
        {
            if (indeks < 0 || indeks > _elemanSayisi)
                throw new ArgumentOutOfRangeException(nameof(indeks));

            KapasiteKontrol();
            for (int i = _elemanSayisi; i > indeks; i--)
                _elemanlar[i] = _elemanlar[i - 1];

            _elemanlar[indeks] = deger;
            _elemanSayisi++;
        }

        public bool Sil(object deger)
        {
            int indeks = Bul(deger);
            if (indeks >= 0)
            {
                Sil(indeks);
                return true;
            }
            return false;
        }

        public void Sil(int indeks)
        {
            if (indeks < 0 || indeks >= _elemanSayisi)
                throw new ArgumentOutOfRangeException(nameof(indeks));

            for (int i = indeks; i < _elemanSayisi - 1; i++)
                _elemanlar[i] = _elemanlar[i + 1];

            _elemanlar[--_elemanSayisi] = null;
        }

        public int Bul(object deger)
        {
            for (int i = 0; i < _elemanSayisi; i++)
            {
                if (Equals(_elemanlar[i], deger))
                    return i;
            }
            return -1;
        }

        public bool VarMi(object deger) => Bul(deger) >= 0;

        public void Temizle()
        {
            Array.Clear(_elemanlar, 0, _elemanSayisi);
            _elemanSayisi = 0;
        }

        public void Sirala()
        {
            for (int i = 0; i < _elemanSayisi - 1; i++)
            {
                for (int j = 0; j < _elemanSayisi - i - 1; j++)
                {
                    if (_elemanlar[j] is IComparable karsilastirilabilir &&
                        karsilastirilabilir.CompareTo(_elemanlar[j + 1]) > 0)
                    {
                        object gecici = _elemanlar[j];
                        _elemanlar[j] = _elemanlar[j + 1];
                        _elemanlar[j + 1] = gecici;
                    }
                }
            }
        }

        public void TerCevir()
        {
            int sol = 0, sag = _elemanSayisi - 1;
            while (sol < sag)
            {
                object gecici = _elemanlar[sol];
                _elemanlar[sol] = _elemanlar[sag];
                _elemanlar[sag] = gecici;
                sol++;
                sag--;
            }
        }

        public IEnumerator GetEnumerator()
        {
            for (int i = 0; i < _elemanSayisi; i++)
                yield return _elemanlar[i];
        }
    }
}