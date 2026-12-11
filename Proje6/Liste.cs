using System;
using System.Collections;
using System.Collections.Generic;

namespace Proje6
{
    public class Liste<T> : IEnumerable<T>
    {
        private T[] _elemanlar;
        private int _elemanSayisi;

        public int ElemanSayisi => _elemanSayisi;

        public Liste(int kapasite = 4)
        {
            if (kapasite < 0)
                throw new ArgumentOutOfRangeException(nameof(kapasite));
            _elemanlar = new T[kapasite == 0 ? 4 : kapasite];
            _elemanSayisi = 0;
        }

        public T this[int indeks]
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
                T[] yeniDizi = new T[_elemanlar.Length * 2];
                Array.Copy(_elemanlar, yeniDizi, _elemanSayisi);
                _elemanlar = yeniDizi;
            }
        }

        public void SonaEkle(T deger)
        {
            KapasiteKontrol();
            _elemanlar[_elemanSayisi++] = deger;
        }

        public void ArayaEkle(int indeks, T deger)
        {
            if (indeks < 0 || indeks > _elemanSayisi)
                throw new ArgumentOutOfRangeException(nameof(indeks));

            KapasiteKontrol();
            for (int i = _elemanSayisi; i > indeks; i--)
                _elemanlar[i] = _elemanlar[i - 1];

            _elemanlar[indeks] = deger;
            _elemanSayisi++;
        }

        public bool Sil(T deger)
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

            _elemanlar[--_elemanSayisi] = default!;
        }

        public int Bul(T deger)
        {
            EqualityComparer<T> karsilastirici = EqualityComparer<T>.Default;
            for (int i = 0; i < _elemanSayisi; i++)
            {
                if (karsilastirici.Equals(_elemanlar[i], deger))
                    return i;
            }
            return -1;
        }

        public bool VarMi(T deger) => Bul(deger) >= 0;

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
                    if (_elemanlar[j] is IComparable<T> karsilastirici)
                    {
                        if (karsilastirici.CompareTo(_elemanlar[j + 1]) > 0)
                        {
                            T gecici = _elemanlar[j];
                            _elemanlar[j] = _elemanlar[j + 1];
                            _elemanlar[j + 1] = gecici;
                        }
                    }
                    else if (_elemanlar[j] is IComparable karsilastiriciObj)
                    {
                        if (karsilastiriciObj.CompareTo(_elemanlar[j + 1]) > 0)
                        {
                            T gecici = _elemanlar[j];
                            _elemanlar[j] = _elemanlar[j + 1];
                            _elemanlar[j + 1] = gecici;
                        }
                    }
                }
            }
        }

        public void TerCevir()
        {
            int sol = 0, sag = _elemanSayisi - 1;
            while (sol < sag)
            {
                T gecici = _elemanlar[sol];
                _elemanlar[sol] = _elemanlar[sag];
                _elemanlar[sag] = gecici;
                sol++;
                sag--;
            }
        }

        public IEnumerator<T> GetEnumerator()
        {
            for (int i = 0; i < _elemanSayisi; i++)
                yield return _elemanlar[i];
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}