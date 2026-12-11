using System;
using System.Collections;

namespace Proje4
{
    public class HashTablo : IEnumerable
    {
        private class Dugum
        {
            public object Anahtar;
            public object Deger;
            public Dugum Sonraki;

            public Dugum(object anahtar, object deger)
            {
                Anahtar = anahtar;
                Deger = deger;
            }
        }

        private Dugum[] _kovalar;
        private int _elemanSayisi;

        public int ElemanSayisi => _elemanSayisi;

        public ICollection Anahtarlar
        {
            get
            {
                ArrayList liste = new ArrayList();
                foreach (DictionaryEntry girdi in this)
                    liste.Add(girdi.Key);
                return liste;
            }
        }

        public ICollection Degerler
        {
            get
            {
                ArrayList liste = new ArrayList();
                foreach (DictionaryEntry girdi in this)
                    liste.Add(girdi.Value);
                return liste;
            }
        }

        public HashTablo(int kapasite = 16)
        {
            if (kapasite <= 0) throw new ArgumentOutOfRangeException(nameof(kapasite));
            _kovalar = new Dugum[kapasite];
            _elemanSayisi = 0;
        }

        public int HashUret(object anahtar)
        {
            if (anahtar == null)
                throw new ArgumentNullException(nameof(anahtar));
            return Math.Abs(anahtar.GetHashCode()) % _kovalar.Length;
        }

        public void Ekle(object anahtar, object deger)
        {
            int indeks = HashUret(anahtar);
            Dugum mevcut = _kovalar[indeks];

            while (mevcut != null)
            {
                if (Equals(mevcut.Anahtar, anahtar))
                    throw new ArgumentException("Aynı anahtar zaten mevcut.");
                mevcut = mevcut.Sonraki;
            }

            Dugum yeniDugum = new Dugum(anahtar, deger) { Sonraki = _kovalar[indeks] };
            _kovalar[indeks] = yeniDugum;
            _elemanSayisi++;
        }

        public bool Sil(object anahtar)
        {
            int indeks = HashUret(anahtar);
            Dugum mevcut = _kovalar[indeks];
            Dugum onceki = null;

            while (mevcut != null)
            {
                if (Equals(mevcut.Anahtar, anahtar))
                {
                    if (onceki == null)
                        _kovalar[indeks] = mevcut.Sonraki;
                    else
                        onceki.Sonraki = mevcut.Sonraki;

                    _elemanSayisi--;
                    return true;
                }
                onceki = mevcut;
                mevcut = mevcut.Sonraki;
            }
            return false;
        }

        public void Temizle()
        {
            Array.Clear(_kovalar, 0, _kovalar.Length);
            _elemanSayisi = 0;
        }

        public IEnumerator GetEnumerator()
        {
            for (int i = 0; i < _kovalar.Length; i++)
            {
                Dugum mevcut = _kovalar[i];
                while (mevcut != null)
                {
                    yield return new DictionaryEntry(mevcut.Anahtar, mevcut.Deger);
                    mevcut = mevcut.Sonraki;
                }
            }
        }
    }
}