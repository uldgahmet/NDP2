using System;
using System.Collections;

namespace Proje5
{
    public class SiraliListe : IEnumerable
    {
        private object[] _anahtarlar;
        private object[] _degerler;
        private int _elemanSayisi;

        public int ElemanSayisi => _elemanSayisi;

        public ICollection Anahtarlar
        {
            get
            {
                object[] kopya = new object[_elemanSayisi];
                Array.Copy(_anahtarlar, kopya, _elemanSayisi);
                return kopya;
            }
        }

        public ICollection Degerler
        {
            get
            {
                object[] kopya = new object[_elemanSayisi];
                Array.Copy(_degerler, kopya, _elemanSayisi);
                return kopya;
            }
        }

        public SiraliListe(int kapasite = 4)
        {
            if (kapasite <= 0) throw new ArgumentOutOfRangeException(nameof(kapasite));
            _anahtarlar = new object[kapasite];
            _degerler = new object[kapasite];
            _elemanSayisi = 0;
        }

        public int HashUret(object anahtar)
        {
            if (anahtar == null)
                throw new ArgumentNullException(nameof(anahtar));
            return anahtar.GetHashCode();
        }

        public void Ekle(object anahtar, object deger)
        {
            if (anahtar == null)
                throw new ArgumentNullException(nameof(anahtar));
            if (!(anahtar is IComparable karsilastirilabilir))
                throw new ArgumentException("Anahtar IComparable arayüzünü uygulamalıdır.");

            int pozisyon = 0;
            while (pozisyon < _elemanSayisi)
            {
                int sonuc = karsilastirilabilir.CompareTo(_anahtarlar[pozisyon]);
                if (sonuc == 0)
                    throw new ArgumentException("Aynı anahtar zaten mevcut.");
                if (sonuc < 0)
                    break;
                pozisyon++;
            }

            if (_elemanSayisi == _anahtarlar.Length)
            {
                int yeniKapasite = _anahtarlar.Length * 2;
                Array.Resize(ref _anahtarlar, yeniKapasite);
                Array.Resize(ref _degerler, yeniKapasite);
            }

            for (int i = _elemanSayisi; i > pozisyon; i--)
            {
                _anahtarlar[i] = _anahtarlar[i - 1];
                _degerler[i] = _degerler[i - 1];
            }

            _anahtarlar[pozisyon] = anahtar;
            _degerler[pozisyon] = deger;
            _elemanSayisi++;
        }

        public bool Sil(object anahtar)
        {
            if (anahtar == null) return false;
            for (int i = 0; i < _elemanSayisi; i++)
            {
                if (Equals(_anahtarlar[i], anahtar))
                {
                    Sil(i);
                    return true;
                }
            }
            return false;
        }

        public void Sil(int indeks)
        {
            if (indeks < 0 || indeks >= _elemanSayisi)
                throw new ArgumentOutOfRangeException(nameof(indeks));

            for (int i = indeks; i < _elemanSayisi - 1; i++)
            {
                _anahtarlar[i] = _anahtarlar[i + 1];
                _degerler[i] = _degerler[i + 1];
            }
            _elemanSayisi--;
            _anahtarlar[_elemanSayisi] = null;
            _degerler[_elemanSayisi] = null;
        }

        public void Temizle()
        {
            Array.Clear(_anahtarlar, 0, _elemanSayisi);
            Array.Clear(_degerler, 0, _elemanSayisi);
            _elemanSayisi = 0;
        }

        public IEnumerator GetEnumerator()
        {
            for (int i = 0; i < _elemanSayisi; i++)
                yield return new DictionaryEntry(_anahtarlar[i], _degerler[i]);
        }
    }
}